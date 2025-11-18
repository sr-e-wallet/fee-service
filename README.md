# Fee Service - Microservice Tính Phí và Hoa Hồng

Fee Service là microservice chịu trách nhiệm tính toán phí giao dịch theo các rule linh hoạt, quản lý cấu hình phí, và xử lý phân chia hoa hồng.

## 🏗️ Kiến trúc

- **Architecture Pattern**: Clean Architecture, DDD (Domain-Driven Design)
- **Design Patterns**: CQRS, Mediator, Repository, Strategy, Specification
- **Framework**: .NET 8 Web API
- **Database**: PostgreSQL với Entity Framework Core
- **Cache**: Redis
- **Message Broker**: Kafka
- **Search**: Elasticsearch

## 📁 Cấu trúc Project

```
FeeService/
├── src/
│   ├── FeeService.Domain/          # Domain layer - Business logic, entities, value objects
│   │   ├── Aggregates/             # FeeRule, FeeCalculation, CommissionRule
│   │   ├── ValueObjects/           # FeeConditions, FeeCalculationLogic, FeeTier
│   │   ├── Enums/                  # FeeRuleType, FeeTargetEntity, TransactionType
│   │   ├── Events/                 # Domain events
│   │   └── Repositories/           # Repository interfaces
│   │
│   ├── FeeService.Application/     # Application layer - Use cases, CQRS
│   │   ├── Commands/               # CalculateFeeCommand, CreateFeeRuleCommand
│   │   ├── Queries/                # GetFeeRuleByIdQuery, GetActiveFeeRulesQuery
│   │   └── Handlers/               # Command & Query handlers
│   │
│   ├── FeeService.Infrastructure/  # Infrastructure layer - External concerns
│   │   ├── Persistence/            # DbContext, Entity configurations
│   │   ├── Repositories/           # Repository implementations
│   │   └── Caching/                # Redis cache service
│   │
│   └── FeeService.API/             # API layer - Controllers, middleware
│       └── Controllers/            # FeeController, FeeRuleController
```

## 🚀 Tính năng chính

### 1. Fee Calculation
- Tính phí tự động dựa trên transaction data
- Hỗ trợ nhiều loại phí:
  - **Fixed Fee**: Phí cố định
  - **Percentage Fee**: Phí theo % với min/max
  - **Tiered Fee**: Phí theo bậc thang
  - **Mixed Fee**: Kết hợp fixed + percentage
- Rule matching thông minh với priority
- Cache active rules để tối ưu performance

### 2. Fee Rule Management
- CRUD operations cho fee rules
- Activate/Deactivate rules
- Effective date range support
- Flexible conditions:
  - Amount range (min/max)
  - Allowed channels (WEB, MOBILE, etc.)
  - User tiers (SILVER, GOLD, PLATINUM)
  - Specific merchants
  - Time restrictions (day of week, time range)

### 3. Commission Distribution
- Phân chia hoa hồng cho các stakeholders
- Hỗ trợ nhiều loại stakeholder: System, Partner, Agent, Merchant
- Validation tổng phần trăm = 100%

## 📊 Database Schema

### fee_rules
```sql
id UUID PRIMARY KEY
name VARCHAR(255)
description TEXT
rule_type VARCHAR(50) -- Fixed, Percentage, Tiered, Mixed
target_entity VARCHAR(50) -- Transaction, P2PTransfer, TopUp, Withdrawal, Payment
conditions JSONB -- Rule matching criteria
calculation_logic JSONB -- Fee calculation formula
effective_from TIMESTAMP
effective_to TIMESTAMP
priority INTEGER
is_active BOOLEAN
created_at TIMESTAMP
updated_at TIMESTAMP
```

### fee_calculations
```sql
id UUID PRIMARY KEY
transaction_id UUID UNIQUE
transaction_type VARCHAR(50)
transaction_amount DECIMAL(18,4)
calculated_fee DECIMAL(18,4)
currency VARCHAR(3)
fee_breakdown JSONB
applied_rule_id UUID REFERENCES fee_rules(id)
calculation_timestamp TIMESTAMP
```

### commission_rules
```sql
id UUID PRIMARY KEY
name VARCHAR(255)
stakeholders JSONB
distribution_formula JSONB
effective_from TIMESTAMP
effective_to TIMESTAMP
is_active BOOLEAN
created_at TIMESTAMP
updated_at TIMESTAMP
```

## 🔌 API Endpoints

### Fee Calculation
```
POST   /api/fees/calculate              # Calculate fee for transaction
GET    /api/fees/transactions/{id}      # Get fee calculation details
GET    /api/fees/calculations            # Get fee calculations by date range
```

### Fee Rule Management
```
GET    /api/fee-rules                   # List all fee rules
GET    /api/fee-rules/active            # List active fee rules
GET    /api/fee-rules/{id}              # Get fee rule by ID
POST   /api/fee-rules                   # Create new fee rule
PUT    /api/fee-rules/{id}              # Update fee rule
PUT    /api/fee-rules/{id}/activate     # Activate fee rule
PUT    /api/fee-rules/{id}/deactivate   # Deactivate fee rule
DELETE /api/fee-rules/{id}              # Delete fee rule
```

## 🛠️ Cài đặt và Chạy

### Prerequisites
- .NET 8 SDK
- PostgreSQL
- Redis
- Docker & Docker Compose (optional)

### Chạy với Docker Compose

```bash
# Clone repository
git clone <repository-url>
cd fee-service

# Start all services
docker-compose up -d

# Check logs
docker-compose logs -f fee-service
```

### Chạy Local

1. **Cấu hình Database**
```bash
# Update connection string in appsettings.Development.json
"ConnectionStrings": {
  "DefaultConnection": "Host=localhost;Port=5432;Database=feeservice_dev_db;Username=postgres;Password=postgres",
  "Redis": "localhost:6379"
}
```

2. **Run Migrations**
```bash
cd src/FeeService.Infrastructure
dotnet ef database update --startup-project ../FeeService.API
```

3. **Run Application**
```bash
cd src/FeeService.API
dotnet run
```

4. **Access Swagger UI**
```
https://localhost:5001/swagger
```

## 📝 Ví dụ Usage

### 1. Create Fixed Fee Rule
```json
POST /api/fee-rules
{
  "name": "P2P Transfer Fixed Fee",
  "description": "Fixed fee for P2P transfers",
  "ruleType": "Fixed",
  "targetEntity": "P2PTransfer",
  "conditions": {
    "minAmount": 1000,
    "maxAmount": 1000000,
    "allowedChannels": ["WEB", "MOBILE"]
  },
  "calculationLogic": {
    "type": "fixed",
    "fixedAmount": 1000
  },
  "effectiveFrom": "2025-01-01T00:00:00Z",
  "priority": 10
}
```

### 2. Create Percentage Fee Rule
```json
POST /api/fee-rules
{
  "name": "Payment Percentage Fee",
  "description": "1% fee for payments",
  "ruleType": "Percentage",
  "targetEntity": "Payment",
  "conditions": {
    "minAmount": 10000
  },
  "calculationLogic": {
    "type": "percentage",
    "percentageRate": 0.01,
    "minFee": 1000,
    "maxFee": 50000
  },
  "effectiveFrom": "2025-01-01T00:00:00Z"
}
```

### 3. Create Tiered Fee Rule
```json
POST /api/fee-rules
{
  "name": "Withdrawal Tiered Fee",
  "description": "Tiered fee based on amount",
  "ruleType": "Tiered",
  "targetEntity": "Withdrawal",
  "conditions": {},
  "calculationLogic": {
    "type": "tiered",
    "tiers": [
      { "min": 0, "max": 1000000, "rate": 0.005 },
      { "min": 1000001, "max": 5000000, "rate": 0.003 },
      { "min": 5000001, "max": null, "rate": 0.001 }
    ]
  },
  "effectiveFrom": "2025-01-01T00:00:00Z"
}
```

### 4. Calculate Fee
```json
POST /api/fees/calculate
{
  "transactionId": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
  "transactionType": "P2PTransfer",
  "amount": 500000,
  "currency": "VND",
  "channel": "MOBILE",
  "userTier": "GOLD"
}
```

Response:
```json
{
  "calculationId": "7b8e9f10-6828-4673-c4ed-3d074g77bgb7",
  "calculatedFee": 1000,
  "currency": "VND",
  "appliedRuleId": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
  "ruleName": "P2P Transfer Fixed Fee",
  "calculationDetails": {
    "calculatedFee": 1000,
    "breakdown": {
      "fixedAmount": 1000,
      "transactionAmount": 500000
    },
    "calculationMethod": "Fixed"
  }
}
```

## 🔍 Monitoring & Health Checks

```bash
# Health check endpoint
GET /health

# Prometheus metrics (if configured)
GET /metrics
```

## 🧪 Testing

```bash
# Run unit tests
dotnet test

# Run integration tests
dotnet test --filter Category=Integration
```

## 📚 Domain Concepts

### Fee Rule Types
- **Fixed**: Phí cố định, không phụ thuộc vào số tiền
- **Percentage**: Phí theo % của transaction amount, có thể có min/max
- **Tiered**: Phí theo bậc thang, mỗi bậc có % khác nhau
- **Mixed**: Kết hợp fixed + percentage

### Target Entities
- **Transaction**: Áp dụng cho tất cả loại giao dịch
- **P2PTransfer**: Chuyển tiền peer-to-peer
- **TopUp**: Nạp tiền
- **Withdrawal**: Rút tiền
- **Payment**: Thanh toán

### Rule Priority
- Rules với priority cao hơn được áp dụng trước
- Nếu nhiều rules match, rule đầu tiên (priority cao nhất) được chọn

## 🔐 Security Considerations

- Validate all input data
- Use parameterized queries (EF Core handles this)
- Implement rate limiting
- Add authentication/authorization
- Encrypt sensitive data in JSONB fields

## 📈 Performance Optimization

- **Redis Caching**: Active rules được cache 5 phút
- **Database Indexes**: Trên rule_type, target_entity, is_active, effective dates
- **JSONB Indexing**: PostgreSQL JSONB indexes cho fast queries
- **Connection Pooling**: EF Core connection pooling enabled

## 🚧 Future Enhancements

- [ ] Kafka integration for event publishing
- [ ] Elasticsearch for fee analytics
- [ ] Rule versioning và A/B testing
- [ ] Fee simulation endpoints
- [ ] Advanced reporting dashboards
- [ ] Multi-currency support
- [ ] Scheduled rule activation/deactivation
- [ ] Rule conflict detection
- [ ] Audit log for all fee calculations

## 📄 License

MIT License

## 👥 Contributors

- Your Team Name

## 📞 Support

For support, email support@yourcompany.com
