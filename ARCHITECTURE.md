# Architecture Documentation

## Overview

Volcanion HRM follows **Clean Architecture** principles, ensuring maintainability, testability, and independence from frameworks and external agencies.

## Architectural Layers

### 1. Domain Layer (Core)
**Location**: `src/VolcanionHRM.Domain`

The innermost layer containing business logic and entities. Has **no dependencies** on other layers.

#### Components:

**Entities** (23 total)
- `User` - System users with authentication
- `Employee` - Employee master data
- `Department` - Organizational departments
- `Position` - Job positions
- `Attendance` - Daily attendance records
- `LeaveRequest` - Leave management
- `Payroll` - Salary processing
- `Shift` ⭐ - Work shift definitions
- `ShiftAssignment` ⭐ - Employee shift assignments
- `OvertimeRecord` ⭐ - Overtime tracking with auto-calculation
- `Contract` ⭐ - Employment contracts
- `Document` ⭐ - Employee documents with expiry
- `Candidate` ⭐ - Recruitment candidates
- `Interview` ⭐ - Interview scheduling
- `PerformanceReview` ⭐ - Period-based reviews
- `KPI` ⭐ - Key Performance Indicators
- `PayrollComponent` ⭐ - Salary components (earnings/deductions)
- `EmployeeHistory` ⭐ - Track employee changes
- `AuditLog` ⭐ - Complete audit trail

*⭐ = New advanced features*

**Enums** (30+)
- `AttendanceStatus`, `LeaveType`, `ShiftType`
- `OvertimeType`, `ContractType`, `ContractStatus`
- `CandidateStatus`, `InterviewType`, `InterviewResult`
- `ReviewPeriod`, `ReviewStatus`, `KPICategory`, `KPIStatus`
- `ComponentType`, `CalculationType`, `HistoryType`, `AuditType`

**Value Objects**
- `Address` - Composite address with validation
- `PhoneNumber` - Phone number with country code
- `Salary` - Money value object

**Domain Events**
- `EmployeeCreatedEvent`
- `AttendanceMarkedEvent`
- `LeaveApprovedEvent`
- `OvertimeApprovedEvent` ⭐
- `ContractCreatedEvent` ⭐
- `InterviewScheduledEvent` ⭐
- `PerformanceReviewCompletedEvent` ⭐
- `KPICompletedEvent` ⭐

### 2. Application Layer
**Location**: `src/VolcanionHRM.Application`

Contains application business logic, orchestration, and contracts.

#### Components:

**CQRS Handlers** (80 files)
- **Commands** - Write operations (Create, Update, Delete)
- **Queries** - Read operations with caching
- **Validators** - FluentValidation rules

Example structure:
```
Features/
├── Shifts/
│   ├── Commands/
│   │   ├── CreateShift/
│   │   │   ├── CreateShiftCommand.cs
│   │   │   ├── CreateShiftCommandHandler.cs
│   │   │   └── CreateShiftCommandValidator.cs
│   │   ├── UpdateShift/
│   │   └── DeleteShift/
│   └── Queries/
│       ├── GetShift/
│       └── GetAllShifts/
```

**Interfaces**
- `IRepository<T>` - Generic repository
- `IUnitOfWork` - Transaction management
- `ICacheService` - Redis caching
- `ICurrentUserService` - User context
- `INotificationService` - Email/SMS
- `IDeviceIntegrationService` - Biometric devices

**DTOs & Responses**
- Command responses with `Result<T>` pattern
- Query responses with projection
- Pagination support via `PagedResult<T>`

### 3. Infrastructure Layer
**Location**: `src/VolcanionHRM.Infrastructure`

Implements interfaces from Application layer and contains framework-specific code.

#### Components:

**Data Access** (EF Core)
- `ApplicationDbContext` - Main DbContext
- **23 Configurations** - EntityTypeConfiguration for each entity
- **23 Repositories** - Repository implementations
- Snake_case naming convention
- 40+ indexes for performance

**Persistence**
```
Persistence/
├── Configurations/         # 23 EF Core configs
├── Interceptors/
│   └── AuditLogInterceptor.cs  # Auto audit logging
└── Migrations/
    └── 20251124095128_AddAdvancedHRMFeatures.cs
```

**Repositories**
```
Repositories/
├── EmployeeRepository.cs
├── ShiftRepository.cs
├── ContractRepository.cs
├── DocumentRepository.cs
├── CandidateRepository.cs
├── PerformanceReviewRepository.cs
├── KPIRepository.cs
└── ... (23 total)
```

**Background Jobs** (Hangfire)
```
Jobs/
├── BackgroundJobs.cs
│   ├── DocumentExpiryJob
│   ├── ContractExpiryJob
│   ├── KPIProgressJob
│   └── AttendanceSyncJob
└── JobScheduler.cs
```

**External Services**
```
Services/
├── NotificationService.cs      # Email/SMS
├── DeviceIntegrationService.cs # Biometric devices
├── CacheService.cs             # Redis
└── CurrentUserService.cs       # User context
```

**Caching Strategy**
- Redis for distributed caching
- 30-minute TTL for queries
- Cache invalidation on mutations
- Prefix-based cache keys (`shifts:`, `employees:`, etc.)

### 4. API Layer
**Location**: `src/VolcanionHRM.WebApi` and `src/VolcanionHRM.API`

Exposes HTTP endpoints and handles HTTP concerns.

#### Controllers (8 new)
```
Controllers/
├── ShiftsController.cs
├── OvertimeController.cs
├── RecruitmentController.cs
├── PerformanceController.cs
├── ContractsController.cs
├── DocumentsController.cs
├── PayrollController.cs
└── AuditLogsController.cs
```

**Middleware**
- Exception handling
- Request/response logging
- JWT authentication
- CORS configuration

**Configuration**
- Swagger/OpenAPI
- Dependency injection
- Health checks
- Rate limiting

## Design Patterns

### 1. CQRS (Command Query Responsibility Segregation)
**Commands** modify state:
```csharp
public record CreateShiftCommand(
    string Name,
    string Code,
    ShiftType Type,
    TimeSpan StartTime,
    TimeSpan EndTime
) : IRequest<Result<ShiftResponse>>;
```

**Queries** read state:
```csharp
public record GetShiftQuery(Guid Id) : IRequest<Result<ShiftResponse>>;
```

### 2. Repository Pattern
```csharp
public interface IRepository<T> where T : BaseEntity
{
    Task<T?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IEnumerable<T>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<T> AddAsync(T entity, CancellationToken cancellationToken = default);
    void Update(T entity);
    void Delete(T entity);
}
```

### 3. Unit of Work
```csharp
public interface IUnitOfWork
{
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    Task BeginTransactionAsync();
    Task CommitTransactionAsync();
    Task RollbackTransactionAsync();
}
```

### 4. Result Pattern
```csharp
public class Result<T>
{
    public bool IsSuccess { get; }
    public T? Data { get; }
    public string? ErrorMessage { get; }
    
    public static Result<T> Success(T data) => new(true, data, null);
    public static Result<T> Failure(string error) => new(false, default, error);
}
```

### 5. Specification Pattern
```csharp
public class ActiveEmployeesSpec : Specification<Employee>
{
    public override Expression<Func<Employee, bool>> ToExpression()
        => e => e.Status == EmployeeStatus.Active;
}
```

## Data Flow

### Command Flow
```
Controller
    ↓ (HTTP Request)
MediatR
    ↓ (Dispatch Command)
Validator
    ↓ (Validate)
CommandHandler
    ↓ (Business Logic)
Repository
    ↓ (Persistence)
UnitOfWork
    ↓ (SaveChanges)
AuditLogInterceptor
    ↓ (Auto Audit)
Database
```

### Query Flow
```
Controller
    ↓ (HTTP Request)
MediatR
    ↓ (Dispatch Query)
QueryHandler
    ↓ (Check Cache)
CacheService
    ↓ (If miss)
Repository
    ↓ (Read)
Database
    ↓ (Return)
CacheService
    ↓ (Store)
AutoMapper
    ↓ (Map to DTO)
Controller
    ↓ (HTTP Response)
```

## Database Schema

### Core Tables (11)
- `users`, `employees`, `departments`, `positions`
- `attendances`, `leave_requests`, `payrolls`
- `refresh_tokens`, `user_roles`, `roles`, `permissions`

### Advanced Tables (12) ⭐
- `shifts`, `shift_assignments`, `overtime_records`
- `contracts`, `documents`
- `candidates`, `interviews`
- `performance_reviews`, `kpis`
- `payroll_components`, `employee_histories`, `audit_logs`

### Key Relationships
```
User 1---1 Employee
Employee *---1 Department
Employee *---1 Position
Employee 1---* Attendance
Employee 1---* LeaveRequest
Employee 1---* ShiftAssignment
Employee 1---* OvertimeRecord
Employee 1---* Contract
Employee 1---* Document
Employee 1---* PerformanceReview
Employee 1---* KPI
Employee 1---* EmployeeHistory
Candidate 1---* Interview
PerformanceReview 1---* KPI
```

### Indexes (40+)
Performance-optimized indexes on:
- Foreign keys
- Status fields
- Date ranges
- Composite keys for frequent queries

## Security

### Authentication
- JWT Bearer tokens
- Refresh token rotation
- Token expiration: 60 minutes (configurable)

### Authorization
- Role-based access control (RBAC)
- Permission-based authorization
- Claims-based identity

### Data Protection
- Encrypted sensitive data
- Audit logging for all changes
- Soft deletes for data retention

## Scalability

### Horizontal Scaling
- Stateless API design
- Redis for distributed caching
- Hangfire for distributed jobs

### Performance Optimization
- Async/await throughout
- EF Core query optimization
- Response caching
- Database indexing
- Connection pooling

### Monitoring
- Structured logging (Serilog)
- Health checks
- Application Insights ready
- Hangfire dashboard

## Testing Strategy

### Unit Tests
- Domain logic testing
- Handler testing with mocks
- Validator testing

### Integration Tests
- API endpoint testing
- Database integration
- Full request/response cycle

### Test Coverage
- Domain: 90%+
- Application: 80%+
- Infrastructure: 70%+

## Deployment

### Environments
- **Development** - Local development
- **Staging** - Pre-production testing
- **Production** - Live environment

### CI/CD Pipeline
```
GitHub Actions
    ↓
Build & Test
    ↓
Docker Image
    ↓
Container Registry
    ↓
Kubernetes/Azure App Service
```

### Configuration Management
- Environment variables
- Azure Key Vault for secrets
- appsettings per environment

## Best Practices

1. **Dependency Rule** - Dependencies point inward (Domain ← Application ← Infrastructure ← API)
2. **Single Responsibility** - Each class has one reason to change
3. **Interface Segregation** - Small, focused interfaces
4. **Dependency Injection** - All dependencies injected via constructor
5. **Async All The Way** - Async methods throughout the stack
6. **Immutability** - Records for DTOs, private setters in entities
7. **Explicit Error Handling** - Result pattern instead of exceptions for business logic
8. **Validation** - FluentValidation for all commands
9. **Logging** - Structured logging with correlation IDs
10. **Documentation** - XML comments on public APIs

## Technology Stack

- **.NET 9** - Latest LTS framework
- **EF Core 9** - ORM
- **PostgreSQL** - Primary database
- **Redis** - Distributed cache
- **MediatR** - CQRS mediator
- **FluentValidation** - Input validation
- **AutoMapper** - Object mapping
- **Hangfire** - Background jobs
- **Serilog** - Structured logging
- **Swagger** - API documentation
- **xUnit** - Testing framework

## Future Enhancements

- [ ] GraphQL endpoint
- [ ] Real-time notifications (SignalR)
- [ ] File storage (Azure Blob/S3)
- [ ] Multi-tenancy support
- [ ] Mobile app integration
- [ ] Advanced reporting (Power BI)
- [ ] Machine learning for predictions
- [ ] Blockchain for document verification

---

**Last Updated**: November 24, 2025
