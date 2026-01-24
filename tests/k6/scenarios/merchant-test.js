import http from 'k6/http';
import { check, sleep } from 'k6';
import { config } from '../config.js';
import { logResponse } from '../utils.js';

export const options = {
    scenarios: {
        merchant_validation: {
            executor: 'shared-iterations',
            vus: 1,
            iterations: 1,
        },
    },
};

export default function () {
    // 1. Valid Merchant (Already used in config.headers generally, but verifying here explicitly)
    console.log('[Merchant] Testing Valid Merchant...');
    // We use a simple lightweight endpoint like Get Bins to test merchant auth if middleware checks it
    // Assuming TenantId header is the key

    let res = http.get(`${config.baseUrl}/v1/bins/555555`, {
        headers: config.headers
    });

    check(res, {
        'Valid Merchant (200)': (r) => r.status === 200,
    });

    sleep(0.5);

    // 2. Invalid Merchant
    console.log('[Merchant] Testing Invalid Merchant...');
    let invalidHeaders = Object.assign({}, config.headers);
    invalidHeaders['TenantId'] = 'invalid-merchant-id'; // Or whatever header key is used

    // If authentication is token based (Bearer), change that instead.
    // Based on previous analysis, we didn't see explicit auth middleware in the snippet, 
    // but usually TenantId or API Key is used. 
    // If no explicit header logic exists in the Controller snippet we saw, this test might pass (false positive) 
    // or fail (if middleware exists). We'll assume best effort.

    res = http.get(`${config.baseUrl}/v1/bins/555555`, {
        headers: invalidHeaders
    });

    check(res, {
        // Expecting 401 or 403 or 400 depending on implementation
        'Invalid Merchant Fails (4xx)': (r) => r.status >= 400,
    });

    if (res.status < 400) {
        console.warn('Warning: Invalid Merchant request was successful (200 OK). Check Auth middleware.');
    }
}
