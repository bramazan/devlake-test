import http from 'k6/http';
import { check, sleep } from 'k6';
import { config } from '../config.js';
import { logResponse, createFullPaymentRequest, generateHeaders } from '../utils.js';

export const options = {
    scenarios: {
        non_3d_payments: {
            executor: 'shared-iterations',
            vus: 1,
            iterations: 1,
        },
    },
    thresholds: {
        'checks': ['rate==1.0'], // Test fails if check success rate is less than 100%
        'http_req_failed': ['rate==0'], // Test fails if any HTTP request fails (4xx/5xx) - Optional, depends on logic
    },
};

export default function () {
    const ref = Date.now();

    // 1. Successful Non-3D Payment
    console.log('[Non-3D] Testing Success Case...');

    // Use Helper
    const successPayload = createFullPaymentRequest({
        description: 'Non-3D Success Test'
    });

    const params = { headers: generateHeaders(ref) };

    let res = http.post(`${config.baseUrl}/v1/payments`, JSON.stringify(successPayload), params);

    check(res, {
        'Payment Success (200)': (r) => r.status === 200,
        'IsSuccess is true': (r) => r.json('isSuccess') === true,
        'AuthCode present': (r) => r.json('authCode') !== null
    });

    if (res.status !== 200) logResponse(res, 'PaymentSuccessFailed');

    sleep(1);

    // 2. Failed Payment (Insufficient Funds)
    console.log('[Non-3D] Testing Insufficient Funds...');

    const failPayload = createFullPaymentRequest({
        card: config.testCards.insufficientFunds,
        externalId: `${ref}-fail`,
        description: 'Non-3D Fail Test'
    });

    const failParams = { headers: generateHeaders(ref + 1) };

    res = http.post(`${config.baseUrl}/v1/payments`, JSON.stringify(failPayload), failParams);

    const isExpectedFailure = (res.status === 400 && res.json('code') === 'INSUFFICIENT_FUNDS') ||
        (res.status === 200 && res.json('isSuccess') === false);

    check(res, {
        'Insufficient Funds handled': () => isExpectedFailure
    });

    if (!isExpectedFailure) logResponse(res, 'InsufficientFundsFailed');

    // 3. Invalid Card
    console.log('[Non-3D] Testing Invalid Card...');

    const invalidCardPayload = createFullPaymentRequest({
        card: { number: '1111', holderName: 'Invalid', expireMonth: '12', expireYear: '30', cvv: '123' },
        externalId: `${ref}-invalid`,
        description: 'Invalid Card Test'
    });

    const invalidParams = { headers: generateHeaders(ref + 2) };

    res = http.post(`${config.baseUrl}/v1/payments`, JSON.stringify(invalidCardPayload), invalidParams);

    check(res, {
        'Invalid Card handled (400)': (r) => r.status === 400
    });
}
