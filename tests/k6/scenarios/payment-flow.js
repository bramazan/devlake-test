import http from 'k6/http';
import { check, sleep } from 'k6';
import { config } from '../config.js';
import { logResponse, createFullPaymentRequest, generateHeaders } from '../utils.js';

export const options = {
    scenarios: {
        payment_flow: {
            executor: 'shared-iterations',
            vus: 1,
            iterations: 1,
            maxDuration: '30s',
        },
    },
};

export default function () {
    const callbackUrl = 'http://localhost:5001/mock-callback';
    const ref = Date.now();

    // 1. Initialize 3D Payment
    console.log(`[Step 1] Initializing 3D Payment...`);

    const requestData = createFullPaymentRequest();

    // Override callbackUrl to point to local mock for automation
    requestData.callbackUrl = callbackUrl;

    // Convert to JSON
    const initPayload = JSON.stringify(requestData);
    const params = { headers: generateHeaders(ref) };

    let res = http.post(`${config.baseUrl}/v1/payments/3d-init`, initPayload, params);

    check(res, {
        'Init status is 200': (r) => r.status === 200,
        'Init ID present': (r) => r.json('threeDSessionId') !== undefined,
        'HTML content present': (r) => r.json('htmlContent').length > 0,
    });

    if (res.status !== 200) {
        logResponse(res, 'InitFailed');
        return;
    }

    const sessionId = res.json('threeDSessionId');
    console.log(`[Step 1] Initialized. SessionId: ${sessionId}`);

    sleep(1);

    // 2. Simulate Bank Callback (3DS Verification)
    // Nestpay Callback Payload Mock - Form Data
    // Note: The controller expects [FromForm], so we must send x-www-form-urlencoded
    const callbackPayload = {
        mdStatus: '1', // 1=Success
        oid: sessionId,
        clientid: '500100000', // Updated to match seeded Halkbank StoreId
        md: 'MOCK_MD_TOKEN',
        xid: 'MOCK_XID',
        eci: '05',
        cavv: 'MOCK_CAVV',
        Response: 'Approved',
        ProcReturnCode: '00'
    };

    // Convert object to form-urlencoded string
    const formBody = Object.keys(callbackPayload).map(key => encodeURIComponent(key) + '=' + encodeURIComponent(callbackPayload[key])).join('&');

    console.log(`[Step 2] Simulating Bank Callback for ${sessionId}...`);

    // Prepare headers: Correct Content-Type for Form (Idempotency no longer needed for callback)
    const headers = {
        'Content-Type': 'application/x-www-form-urlencoded'
    };

    // Callback endpoint
    res = http.post(`${config.baseUrl}/v1/3ds/callback/${sessionId}`, formBody, { headers: headers });

    check(res, {
        'Callback handled (status < 400)': (r) => r.status < 400,
    });

    if (res.status >= 400) {
        logResponse(res, 'CallbackFailed');
        console.log('Full Response Body:', res.body); // Force print body
        return;
    }

    sleep(1);

    // 3. Complete 3D Secure
    console.log(`[Step 3] Completing 3D Secure...`);
    // Complete endpoint might need headers too
    res = http.post(`${config.baseUrl}/v1/payments/${sessionId}/3ds/complete`, {}, { headers: generateHeaders(Date.now()) });

    check(res, {
        'Complete status is 200': (r) => r.status === 200,
        'Payment Success': (r) => r.json('isSuccess') === true,
        'AuthCode Present': (r) => r.json('authCode') !== null,
    });

    if (res.status !== 200) {
        logResponse(res, 'CompleteFailed');
        return;
    }

    sleep(1);

    // 4. Query Final Status
    console.log(`[Step 4] Querying final status...`);
    res = http.get(`${config.baseUrl}/v1/payments/${sessionId}`, { headers: config.headers });

    check(res, {
        'Query status is 200': (r) => r.status === 200,
        'Transaction returned': (r) => r.json('id') === sessionId,
        'Status is Success': (r) => r.json('isSuccess') === true
    });

    console.log('Test Scenario Completed.');
}
