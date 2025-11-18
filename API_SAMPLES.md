# Fee Service API - Sample Requests

## 1. Get All Fee Rules
```http
GET http://localhost:5000/api/fee-rules
```

## 2. Get Active Fee Rules
```http
GET http://localhost:5000/api/fee-rules/active
```

## 3. Calculate Fee - P2P Transfer (Regular User)
```http
POST http://localhost:5000/api/fees/calculate
Content-Type: application/json

{
  "transactionId": "11111111-1111-1111-1111-111111111111",
  "transactionType": "P2PTransfer",
  "amount": 500000,
  "currency": "VND",
  "channel": "MOBILE",
  "userTier": "SILVER"
}
```

Expected: 1,000 VND fixed fee

## 4. Calculate Fee - P2P Transfer (VIP User)
```http
POST http://localhost:5000/api/fees/calculate
Content-Type: application/json

{
  "transactionId": "22222222-2222-2222-2222-222222222222",
  "transactionType": "P2PTransfer",
  "amount": 500000,
  "currency": "VND",
  "channel": "MOBILE",
  "userTier": "GOLD"
}
```

Expected: 500 VND fixed fee (VIP discount)

## 5. Calculate Fee - Payment (Percentage)
```http
POST http://localhost:5000/api/fees/calculate
Content-Type: application/json

{
  "transactionId": "33333333-3333-3333-3333-333333333333",
  "transactionType": "Payment",
  "amount": 200000,
  "currency": "VND",
  "channel": "WEB"
}
```

Expected: 2,000 VND (1% of 200,000)

## 6. Calculate Fee - Withdrawal (Tiered)
```http
POST http://localhost:5000/api/fees/calculate
Content-Type: application/json

{
  "transactionId": "44444444-4444-4444-4444-444444444444",
  "transactionType": "Withdrawal",
  "amount": 3000000,
  "currency": "VND",
  "channel": "ATM"
}
```

Expected: 9,000 VND (0.3% of 3,000,000 - tier 2)

## 7. Calculate Fee - TopUp (Mixed)
```http
POST http://localhost:5000/api/fees/calculate
Content-Type: application/json

{
  "transactionId": "55555555-5555-5555-5555-555555555555",
  "transactionType": "TopUp",
  "amount": 100000,
  "currency": "VND",
  "channel": "MOBILE"
}
```

Expected: 1,000 VND (500 fixed + 500 percentage = 1,000, meets minFee)

## 8. Create Custom Fee Rule - Fixed
```http
POST http://localhost:5000/api/fee-rules
Content-Type: application/json

{
  "name": "Custom Fixed Fee",
  "description": "Test fixed fee rule",
  "ruleType": "Fixed",
  "targetEntity": "P2PTransfer",
  "conditions": {
    "minAmount": 100000,
    "maxAmount": 5000000,
    "allowedChannels": ["WEB"]
  },
  "calculationLogic": {
    "type": "fixed",
    "fixedAmount": 2000
  },
  "effectiveFrom": "2025-01-01T00:00:00Z",
  "priority": 1
}
```

## 9. Create Custom Fee Rule - Percentage
```http
POST http://localhost:5000/api/fee-rules
Content-Type: application/json

{
  "name": "Custom Percentage Fee",
  "description": "2% fee with constraints",
  "ruleType": "Percentage",
  "targetEntity": "Payment",
  "conditions": {
    "minAmount": 50000,
    "allowedChannels": ["MOBILE", "WEB"]
  },
  "calculationLogic": {
    "type": "percentage",
    "percentageRate": 0.02,
    "minFee": 2000,
    "maxFee": 100000
  },
  "effectiveFrom": "2025-01-01T00:00:00Z",
  "priority": 5
}
```

## 10. Create Custom Fee Rule - Tiered
```http
POST http://localhost:5000/api/fee-rules
Content-Type: application/json

{
  "name": "Custom Tiered Fee",
  "description": "Progressive fee based on amount",
  "ruleType": "Tiered",
  "targetEntity": "Withdrawal",
  "conditions": {
    "minAmount": 0
  },
  "calculationLogic": {
    "type": "tiered",
    "tiers": [
      {
        "min": 0,
        "max": 500000,
        "rate": 0.01
      },
      {
        "min": 500001,
        "max": 2000000,
        "rate": 0.007
      },
      {
        "min": 2000001,
        "max": null,
        "rate": 0.005
      }
    ]
  },
  "effectiveFrom": "2025-01-01T00:00:00Z",
  "priority": 3
}
```

## 11. Update Fee Rule
```http
PUT http://localhost:5000/api/fee-rules/{ruleId}
Content-Type: application/json

{
  "ruleId": "{ruleId}",
  "name": "Updated Rule Name",
  "description": "Updated description",
  "priority": 15
}
```

## 12. Activate Fee Rule
```http
PUT http://localhost:5000/api/fee-rules/{ruleId}/activate
```

## 13. Deactivate Fee Rule
```http
PUT http://localhost:5000/api/fee-rules/{ruleId}/deactivate
```

## 14. Delete Fee Rule
```http
DELETE http://localhost:5000/api/fee-rules/{ruleId}
```

## 15. Get Fee Calculation by Transaction ID
```http
GET http://localhost:5000/api/fees/transactions/{transactionId}
```

## 16. Get Fee Calculations by Date Range
```http
GET http://localhost:5000/api/fees/calculations?from=2025-01-01&to=2025-12-31
```

## 17. Health Check
```http
GET http://localhost:5000/health
```

---

## Notes

### Fee Calculation Priority
1. VIP P2P Transfer Fee (Priority 20)
2. Weekend Payment Discount (Priority 15)
3. P2P Transfer Fixed Fee (Priority 10)
4. Withdrawal Tiered Fee (Priority 8)
5. TopUp Mixed Fee (Priority 7)
6. Payment Percentage Fee (Priority 5)

### Testing Different Scenarios

**Scenario 1: Regular user P2P transfer**
- User Tier: SILVER
- Amount: 500,000 VND
- Expected Fee: 1,000 VND (Regular fixed fee)

**Scenario 2: VIP user P2P transfer**
- User Tier: GOLD/PLATINUM
- Amount: 500,000 VND
- Expected Fee: 500 VND (VIP discount)

**Scenario 3: Weekend payment**
- Day: Saturday or Sunday
- Type: Payment
- Expected Fee: 0.5% instead of 1%

**Scenario 4: Large withdrawal**
- Amount: 10,000,000 VND
- Expected Fee: 10,000 VND (0.1% - highest tier)
