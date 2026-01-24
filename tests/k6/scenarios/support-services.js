import http from 'k6/http';
import { check, sleep } from 'k6';
import { config } from '../config.js';
import { logResponse } from '../utils.js';

export const options = {
    scenarios: {
        support_services: {
            executor: 'shared-iterations',
            vus: 1,
            iterations: 1,
        },
    },
};

export default function () {
    // 1. BIN Lookup
    const bin = '555555'; // Example BIN
    console.log(`[Support] Checking BIN ${bin}...`);

    let res = http.get(`${config.baseUrl}/v1/bins/${bin}`, { headers: config.headers });

    check(res, {
        'BIN Lookup Status 200': (r) => r.status === 200,
        'BIN Code Matches': (r) => r.json('binCode') === bin,
    });

    if (res.status !== 200) logResponse(res, 'BinFailed');

    sleep(0.5);

    // 2. Installments
    const amount = 1000;
    console.log(`[Support] Checking Installments for ${amount}...`);

    res = http.get(`${config.baseUrl}/api/v1/installments?binNumber=${bin}&price=${amount}&currency=TRY`, { headers: config.headers });

    check(res, {
        'Installment Status 200': (r) => r.status === 200,
        'Has Options': (r) => r.json('installmentOptions').length > 0,
    });

    if (res.status !== 200) logResponse(res, 'InstallmentFailed');

    sleep(0.5);

    // 3. Negative Tests
    console.log('[Support] Negative Tests...');

    // Invalid BIN
    res = http.get(`${config.baseUrl}/v1/bins/11`, { headers: config.headers });
    check(res, {
        'Invalid BIN (400)': (r) => r.status === 400
    });

    // Unknown BIN (Random)
    res = http.get(`${config.baseUrl}/v1/bins/000000`, { headers: config.headers });
    check(res, {
        'Unknown BIN (404)': (r) => r.status === 404
    });
}
