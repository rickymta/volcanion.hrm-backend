# Volcanion HRM - Human Resource Management System

[![.NET](https://img.shields.io/badge/.NET-9.0-512BD4)](https://dotnet.microsoft.com/)
[![License](https://img.shields.io/badge/license-MIT-blue.svg)](LICENSE)
[![Build Status](https://img.shields.io/badge/build-passing-brightgreen)](https://github.com/rickymta/volcanion.hrm-backend)

A comprehensive Human Resource Management System built with .NET 9, implementing Clean Architecture, CQRS pattern, and modern best practices.

## 🚀 Features

### Core HR Modules
- **Employee Management** - Complete employee lifecycle management
- **Department & Position** - Organizational structure management
- **Attendance Tracking** - Integration with biometric devices (ZKTeco, Hikvision)
- **Leave Management** - Leave requests and approval workflow
- **Payroll Processing** - Salary calculations with configurable components

### Advanced Features (New)
- **Shift Management** - Multiple shift types and assignments
- **Overtime Tracking** - Automatic calculation with approval workflow
- **Contract Management** - Digital contract lifecycle with expiry notifications
- **Document Management** - Employee documents with verification and expiry tracking
- **Recruitment** - Candidate tracking and interview scheduling
- **Performance Reviews** - Period-based reviews with scoring (1-5 scale)
- **KPI Management** - Goal setting and achievement tracking
- **Employee History** - Track transfers, promotions, salary changes
- **Audit Logging** - Complete audit trail for all changes

## 🏗️ Architecture

This project follows **Clean Architecture** principles with clear separation of concerns:

```
├── Domain Layer          # Business entities, enums, value objects, domain events
├── Application Layer     # CQRS handlers, interfaces, DTOs, validators
├── Infrastructure Layer  # EF Core, repositories, external services
└── API Layer            # Controllers, middleware, configuration
```

### Key Patterns & Technologies

- **CQRS** (Command Query Responsibility Segregation) with MediatR
- **Repository Pattern** with Unit of Work
- **Domain Events** for cross-cutting concerns
- **Specification Pattern** for complex queries
- **FluentValidation** for input validation
- **AutoMapper** for object mapping
- **Redis** for caching
- **Hangfire** for background jobs
- **JWT** for authentication
- **Swagger/OpenAPI** for API documentation

## 📋 Prerequisites

- [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- [PostgreSQL 15+](https://www.postgresql.org/download/)
- [Redis](https://redis.io/download) (optional, for caching)
- [Visual Studio 2022](https://visualstudio.microsoft.com/) or [VS Code](https://code.visualstudio.com/)

## 🛠️ Getting Started

### 1. Clone the repository
```bash
git clone https://github.com/rickymta/volcanion.hrm-backend.git
cd volcanion.hrm-backend/backend
```

### 2. Configure Database
Update `appsettings.Development.json`:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Database=VolcanionHRM;Username=postgres;Password=yourpassword"
  }
}
```

### 3. Run Migrations
```bash
dotnet ef database update --project src/VolcanionHRM.Infrastructure
```

### 4. Run the Application
```bash
dotnet run --project src/VolcanionHRM.WebApi
```

The API will be available at:
- HTTPS: `https://localhost:7001`
- HTTP: `http://localhost:5001`
- Swagger: `https://localhost:7001/swagger`

### 5. Configure Hangfire (Optional)
For background jobs, add Hangfire configuration in `Program.cs`:
```csharp
builder.Services.AddHangfire(config => config
    .UseSqlServerStorage(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddHangfireServer();

app.UseHangfireDashboard("/hangfire");
JobScheduler.ConfigureRecurringJobs();
```

Access Hangfire Dashboard at: `https://localhost:7001/hangfire`

## 📦 Project Structure

```
backend/
├── src/
│   ├── VolcanionHRM.Domain/              # Domain entities, enums, events
│   ├── VolcanionHRM.Application/         # CQRS handlers, interfaces
│   ├── VolcanionHRM.Infrastructure/      # Data access, external services
│   ├── VolcanionHRM.WebApi/             # API controllers, middleware
│   └── VolcanionHRM.API/                # New API controllers
├── tests/
│   ├── VolcanionHRM.Application.Tests/
│   └── VolcanionHRM.IntegrationTests/
├── docs/
│   ├── ARCHITECTURE.md
│   └── API.md
└── README.md
```

## 🔐 Authentication

The API uses JWT Bearer authentication. Obtain a token via:

```http
POST /api/auth/login
Content-Type: application/json

{
  "username": "admin",
  "password": "your_password"
}
```

Use the token in subsequent requests:
```http
Authorization: Bearer {your_token}
```

## 📚 API Documentation

### Swagger/OpenAPI
Interactive API documentation available at `/swagger` when running in Development mode.

### Postman Collection
Import the Postman collection from `docs/VolcanionHRM.postman_collection.json`

### Key Endpoints

#### Shifts Management
- `GET /api/shifts` - List all shifts
- `POST /api/shifts` - Create new shift
- `PUT /api/shifts/{id}` - Update shift
- `DELETE /api/shifts/{id}` - Delete shift

#### Overtime Management
- `GET /api/overtime/pending` - Get pending approvals
- `POST /api/overtime` - Submit overtime record
- `POST /api/overtime/{id}/approve` - Approve overtime
- `POST /api/overtime/{id}/reject` - Reject overtime

#### Recruitment
- `GET /api/recruitment/candidates` - List candidates (paginated)
- `POST /api/recruitment/candidates` - Create candidate
- `POST /api/recruitment/interviews` - Schedule interview
- `POST /api/recruitment/interviews/{id}/complete` - Complete interview

#### Performance Management
- `GET /api/performance/reviews/employee/{id}` - Get employee reviews
- `POST /api/performance/reviews` - Create review
- `POST /api/performance/reviews/{id}/submit` - Submit with scores
- `GET /api/performance/kpis/employee/{id}` - Get employee KPIs
- `POST /api/performance/kpis` - Create KPI
- `PATCH /api/performance/kpis/{id}/progress` - Update progress

#### Contracts
- `GET /api/contracts/employee/{id}` - Get employee contracts
- `POST /api/contracts` - Create contract
- `POST /api/contracts/{id}/terminate` - Terminate contract

#### Documents
- `GET /api/documents/employee/{id}` - Get employee documents
- `POST /api/documents` - Upload document
- `POST /api/documents/{id}/verify` - Verify document

#### Audit Logs
- `GET /api/auditlogs` - Get audit logs (paginated, filtered)

## 🔄 Background Jobs

Scheduled jobs run automatically via Hangfire:

| Job | Schedule | Description |
|-----|----------|-------------|
| Document Expiry Check | Daily 2:00 AM | Notify expired documents |
| Contract Expiry Check | Daily 3:00 AM | Notify contracts expiring within 30 days |
| KPI Status Update | Daily 4:00 AM | Auto-complete KPIs past end date |
| Attendance Sync | Every 15 minutes | Sync from biometric devices |

## 🧪 Testing

```bash
# Run all tests
dotnet test

# Run with coverage
dotnet test /p:CollectCoverage=true /p:CoverageReportFormat=opencover
```

## 🔧 Configuration

### appsettings.json
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Database=VolcanionHRM;...",
    "Redis": "localhost:6379"
  },
  "JWT": {
    "Secret": "your-secret-key-min-32-characters",
    "Issuer": "VolcanionHRM",
    "Audience": "VolcanionHRM-Client",
    "ExpiryMinutes": 60
  },
  "Hangfire": {
    "ConnectionString": "Host=localhost;Database=VolcanionHRM;..."
  }
}
```

## 📊 Database Schema

Total Tables: **23**
- Core: 11 tables (User, Employee, Department, Position, etc.)
- Advanced: 12 tables (Shift, Contract, Document, Candidate, Interview, PerformanceReview, KPI, etc.)

See `docs/ARCHITECTURE.md` for detailed schema.

## 🚀 Deployment

### Docker (Coming Soon)
```bash
docker-compose up -d
```

### Azure/AWS
The application is ready for deployment to:
- Azure App Service
- AWS Elastic Beanstalk
- Kubernetes clusters

## 🤝 Contributing

1. Fork the repository
2. Create a feature branch (`git checkout -b feature/AmazingFeature`)
3. Commit your changes (`git commit -m 'Add some AmazingFeature'`)
4. Push to the branch (`git push origin feature/AmazingFeature`)
5. Open a Pull Request

## 📝 License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

## 👥 Authors

- **Ricky** - *Initial work* - [rickymta](https://github.com/rickymta)

## 🙏 Acknowledgments

- Clean Architecture by Jason Taylor
- CQRS pattern inspiration from various .NET projects
- Community contributions and feedback

## 📞 Support

For support, email support@volcanionhrm.com or open an issue on GitHub.

---

**Built with ❤️ using .NET 9**
