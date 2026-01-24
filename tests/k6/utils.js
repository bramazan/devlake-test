import { config } from './config.js';

export function logResponse(res, tag) {
    if (res.status >= 400) {
        console.error(`[${tag}] Failed with status ${res.status}`);
        console.error(`[${tag}] Body: ${res.body}`);
    } else {
        console.log(`[${tag}] Success: ${res.status}`);
    }
}

export function getRandomArbitrary(min, max) {
    return Math.random() * (max - min) + min;
}

// Safely attempts to parse JSON from response
// Returns null if body is empty or status is 0 (connection error)
export function safeJson(res, selector) {
    if (!res || res.status === 0 || !res.body || res.body.length === 0) {
        return null; // Return null safely instead of crashing
    }
    try {
        return res.json(selector);
    } catch (e) {
        console.error(`Failed to parse JSON for ${res.url}: ${e}`);
        return null;
    }
}

/**
 * Creates a full payment request object with all optional fields populated.
 * @param {Object} overrides - Fields to override (e.g. amount, card)
 */
export function createFullPaymentRequest(overrides = {}) {
    const ref = Date.now();
    const externalId = overrides.externalId || `${ref}`;

    // Base object matched to User's Curl Request defaults
    const base = {
        merchantId: config.data.merchantId,
        externalId: externalId,
        basketId: config.data.basketId,
        amount: {
            amount: 1.18,
            currency: 'TRY'
        },
        installment: 4,
        card: config.testCards.success,
        description: '3D Secure Test',
        callbackUrl: 'https://sizin-siteniz.com/3d-success',
        buyer: {
            id: "buyer_001",
            name: "Ahmet",
            surname: "Yılmaz",
            email: "ahmet@example.com",
            phone: "+905551234567",
            ipAddress: "127.0.0.1",
            identityNumber: "11111111111"
        },
        billingAddress: {
            contactName: "Ahmet Yılmaz",
            city: "34",
            country: "TUR",
            address: "No:4",
            postalCode: "34000"
        },
        shippingAddress: {
            contactName: "Ahmet Yılmaz",
            city: "34",
            country: "TUR",
            address: "Atatürk Cad. No:1",
            postalCode: "34000"
        },
        basketItems: [
            {
                id: "item_001",
                name: "Test Ürün",
                price: 100.50,
                quantity: 1
            }
        ],
        metadata: {
            source: 'api',
            campaign: 'test-3d'
        }
    };

    if (overrides.amount) base.amount = overrides.amount;
    if (overrides.card) base.card = overrides.card;
    if (overrides.installment) base.installment = overrides.installment;
    if (overrides.description) base.description = overrides.description;

    return base;
}

export function generateHeaders(refId) {
    const ref = refId || Date.now();
    return Object.assign({}, config.headers, {
        'X-Idempotency-Key': `IDEM-${ref}`,
        'X-Correlation-Id': `CORR-${ref % 1000}`
    });
}
