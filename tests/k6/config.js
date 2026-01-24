
export const config = {
    baseUrl: 'http://localhost:5238', // Updated from 5001
    headers: {
        'Content-Type': 'application/json',
        'Accept': 'application/json',
    },
    // Data matched to User's Curl Request
    data: {
        merchantId: '1b832067-ac5a-4828-ab67-2a6c9353528c',
        basketId: '2',
        buyer: {
            id: 'buyer_001',
            name: 'Ahmet',
            surname: 'Yılmaz',
            email: 'ahmet@example.com',
            identityNumber: '11111111111',
            ipAddress: '127.0.0.1',
            phone: '+905551234567'
        },
        address: { // Used for both Billing and Shipping in utils defaults unless overridden
            contactName: 'Ahmet Test',
            city: '34',
            country: 'TUR',
            address: 'No:4',
            postalCode: '34000'
        },
        shippingAddress: { // specific for shipping if needed
            contactName: 'Ahmet Yılmaz',
            city: '34',
            country: 'TUR',
            address: 'Atatürk Cad. No:1',
            postalCode: '34000'
        }
    },
    testCards: {
        success: {
            holderName: 'Burak Ramazan',
            number: '4507990000000010', // Halkbank BIN
            expireMonth: '12',
            expireYear: '2030',
            cvv: '000'
        },
        insufficientFunds: {
            holderName: 'Fail User',
            number: '4507990000000099', // Same BIN (Halkbank) to ensure routing works, but different number
            expireMonth: '12',
            expireYear: '2030',
            cvv: '123'
        }
    }
};
