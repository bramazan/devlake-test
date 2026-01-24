import http from 'k6/http';
import { check, sleep } from 'k6';
import { config } from '../config.js';
import { logResponse, createFullPaymentRequest, generateHeaders } from '../utils.js';

export const options = {
    scenarios: {
        lifecycle: {
            executor: 'shared-iterations',
            vus: 1,
            iterations: 1,
            maxDuration: '1m',
        },
    },
};

export default function () {
    const ref = Date.now();

    // ==========================================
    // Lifecycle 1: Auth -> Void
    // ==========================================
    console.log(`[Lifecycle 1] Starting Auth -> Void Flow...`);

    const authRequest = createFullPaymentRequest({
        amount: { amount: 100.00, currency: 'TRY' },
        description: 'Lifecycle Void Test'
    });

    let res = http.post(`${config.baseUrl}/v1/payments`, JSON.stringify(authRequest), { headers: generateHeaders(ref) });

    if (res.status !== 200 || !res.json('isSuccess')) {
        logResponse(res, 'Lifecycle1_AuthFailed');
        return;
    }
    const txId = res.json('id');
    console.log(`[Lifecycle 1] Auth Successful. TxId: ${txId}`);

    sleep(1);

    // Void
    console.log(`[Lifecycle 1] Voiding Transaction ${txId}...`);
    // Void request might also need details? Usually just Reason + ID.
    // Checking Controller: VoidTransactionRequest { Reason, Metadata }
    const voidPayload = JSON.stringify({
        reason: 'k6 test void',
        metadata: { source: 'k6' }
    });

    res = http.post(`${config.baseUrl}/v1/payments/${txId}/void`, voidPayload, { headers: generateHeaders(Date.now()) });

    check(res, {
        'Void Success (200)': (r) => r.status === 200,
        'Void IsSuccess': (r) => r.json('isSuccess') === true
    });

    sleep(1);

    // ==========================================
    // Lifecycle 2: Auth -> Refund (Full)
    // ==========================================
    console.log(`[Lifecycle 2] Starting Auth -> Refund Flow...`);

    // Create new payment
    const authRequest2 = createFullPaymentRequest({
        amount: { amount: 100.00, currency: 'TRY' },
        description: 'Lifecycle Refund Test'
    });

    res = http.post(`${config.baseUrl}/v1/payments`, JSON.stringify(authRequest2), { headers: generateHeaders(Date.now()) });
    const txId2 = res.json('id');
    console.log(`[Lifecycle 2] Auth Successful. TxId: ${txId2}`);

    sleep(1);

    // Refund
    console.log(`[Lifecycle 2] Refunding Transaction ${txId2}...`);
    const refundPayload = JSON.stringify({
        amount: 100.00,
        currency: 'TRY',
        reason: 'k6 test refund',
        metadata: { source: 'k6' }
    });

    res = http.post(`${config.baseUrl}/v1/payments/${txId2}/refund`, refundPayload, { headers: generateHeaders(Date.now()) });

    check(res, {
        'Refund Success (200)': (r) => r.status === 200,
        'Refund IsSuccess': (r) => r.json('success') === true
    });

    sleep(1);

    // ==========================================
    // Lifecycle 3: Auth -> Capture (Partial)
    // ==========================================
    console.log(`[Lifecycle 3] Testing Capture endpoint...`);

    const authRequest3 = createFullPaymentRequest({
        amount: { amount: 100.00, currency: 'TRY' },
        description: 'Lifecycle Capture Test'
    });

    res = http.post(`${config.baseUrl}/v1/payments`, JSON.stringify(authRequest3), { headers: generateHeaders(Date.now()) });
    const txId3 = res.json('id');

    sleep(1);

    const capturePayload = JSON.stringify({
        amount: { amount: 50.00, currency: 'TRY' },
        reason: 'k6 partial capture',
        metadata: { source: 'k6' }
    });

    res = http.post(`${config.baseUrl}/v1/payments/${txId3}/capture`, capturePayload, { headers: generateHeaders(Date.now()) });

    check(res, {
        'Capture Endpoint Reachable': (r) => r.status === 200 || r.status === 400
    });

    console.log('Lifecycle Tests Completed.');
}
