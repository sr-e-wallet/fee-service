# Fee Service - Quick Start Guide

## 🚀 Chạy Service

### Option 1: Chạy với Docker Compose (Khuyến nghị)

```bash
# 1. Clone repository
git clone <repository-url>
cd fee-service

# 2. Start tất cả services (PostgreSQL, Redis, Kafka, Elasticsearch, API)
docker-compose up -d

# 3. Xem logs
docker-compose logs -f fee-service

# 4. Truy cập Swagger UI
# http://localhost:5000/swagger

# 5. Stop services
docker-compose down
```

### Option 2: Chạy Local (Development)

**Prerequisites:**
- .NET 8 SDK
- PostgreSQL (localhost:5432)
- Redis (localhost:6379)

```bash
# 1. Update connection strings trong appsettings.Development.json
cd src/FeeService.API

# 2. Restore packages
dotnet restore

# 3. Run migrations
cd ../FeeService.Infrastructure
dotnet ef database update --startup-project ../FeeService.API

# 4. Run API
cd ../FeeService.API
dotnet run

# 5. Access Swagger
# https://localhost:5001/swagger
```

## 📊 Sample Data

Service tự động seed 6 fee rules khi chạy lần đầu:

1. **P2P Transfer Fixed Fee** - 1,000 VND (Priority 10)
2. **VIP P2P Transfer Fee** - 500 VND for GOLD/PLATINUM (Priority 20)
3. **Payment Percentage Fee** - 1% (min 1,000, max 50,000) (Priority 5)
4. **Weekend Payment Discount** - 0.5% on weekends (Priority 15)
5. **Withdrawal Tiered Fee** - 0.5%/0.3%/0.1% based on amount (Priority 8)
6. **TopUp Mixed Fee** - 500 VND + 0.5% (Priority 7)

## 🧪 Test API

### 1. Get Active Rules
```bash
curl http://localhost:5000/api/fee-rules/active
```

### 2. Calculate Fee - Regular User
```bash
curl -X POST http://localhost:5000/api/fees/calculate \
  -H "Content-Type: application/json" \
  -d '{
    "transactionId": "11111111-1111-1111-1111-111111111111",
    "transactionType": "P2PTransfer",
    "amount": 500000,
    "currency": "VND",
    "channel": "MOBILE",
    "userTier": "SILVER"
  }'
```

Expected: 1,000 VND fee

### 3. Calculate Fee - VIP User
```bash
curl -X POST http://localhost:5000/api/fees/calculate \
  -H "Content-Type: application/json" \
  -d '{
    "transactionId": "22222222-2222-2222-2222-222222222222",
    "transactionType": "P2PTransfer",
    "amount": 500000,
    "currency": "VND",
    "channel": "MOBILE",
    "userTier": "GOLD"
  }'
```

Expected: 500 VND fee (VIP discount)

### 4. Create Custom Rule
```bash
curl -X POST http://localhost:5000/api/fee-rules \
  -H "Content-Type: application/json" \
  -d '{
    "name": "My Custom Fee",
    "description": "Test rule",
    "ruleType": "Fixed",
    "targetEntity": "Payment",
    "conditions": {
      "minAmount": 10000
    },
    "calculationLogic": {
      "type": "fixed",
      "fixedAmount": 5000
    },
    "effectiveFrom": "2025-01-01T00:00:00Z",
    "priority": 1
  }'
```

## 🔍 Endpoints

### Fee Calculation
- `POST /api/fees/calculate` - Calculate fee
- `GET /api/fees/transactions/{id}` - Get fee by transaction
- `GET /api/fees/calculations?from=...&to=...` - Get fees by date range

### Fee Rule Management
- `GET /api/fee-rules` - List all rules
- `GET /api/fee-rules/active` - List active rules
- `GET /api/fee-rules/{id}` - Get rule by ID
- `POST /api/fee-rules` - Create rule
- `PUT /api/fee-rules/{id}` - Update rule
- `PUT /api/fee-rules/{id}/activate` - Activate rule
- `PUT /api/fee-rules/{id}/deactivate` - Deactivate rule
- `DELETE /api/fee-rules/{id}` - Delete rule

### Health & Monitoring
- `GET /health` - Health check
- `GET /swagger` - API documentation

## 💡 Tips

### Rule Priority
- Higher priority number = higher priority
- VIP rules should have priority > 15
- Regular rules: priority 5-10
- Special promotions: priority 15-20

### Fee Calculation Logic

**Fixed:**
```json
{
  "type": "fixed",
  "fixedAmount": 1000
}
```

**Percentage:**
```json
{
  "type": "percentage",
  "percentageRate": 0.01,
  "minFee": 1000,
  "maxFee": 50000
}
```

**Tiered:**
```json
{
  "type": "tiered",
  "tiers": [
    { "min": 0, "max": 1000000, "rate": 0.005 },
    { "min": 1000001, "max": null, "rate": 0.001 }
  ]
}
```

**Mixed:**
```json
{
  "type": "mixed",
  "fixedAmount": 500,
  "percentageRate": 0.005,
  "minFee": 1000,
  "maxFee": 20000
}
```

### Conditions
```json
{
  "minAmount": 1000,
  "maxAmount": 1000000,
  "allowedChannels": ["WEB", "MOBILE"],
  "allowedUserTiers": ["GOLD", "PLATINUM"],
  "specificMerchants": ["guid-1", "guid-2"],
  "timeRestrictions": {
    "dayOfWeek": [1, 2, 3, 4, 5],
    "startTime": "09:00",
    "endTime": "17:00"
  }
}
```

## 🐛 Troubleshooting

### Database connection error
```bash
# Check PostgreSQL is running
docker ps | grep postgres

# Check connection string in appsettings.json
```

### Redis connection error
```bash
# Check Redis is running
docker ps | grep redis

# Test Redis connection
redis-cli ping
```

### Migration error
```bash
# Drop database and recreate
cd src/FeeService.Infrastructure
dotnet ef database drop --startup-project ../FeeService.API --force
dotnet ef database update --startup-project ../FeeService.API
```

## 📚 More Information

- See `README.md` for detailed documentation
- See `API_SAMPLES.md` for more API examples
- See `docker-compose.yml` for infrastructure setup
