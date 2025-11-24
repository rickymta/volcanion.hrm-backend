using FluentAssertions;
using Moq;
using VolcanionHRM.Application.Common.Interfaces;
using VolcanionHRM.Application.Common.Interfaces.Repositories;
using VolcanionHRM.Application.Features.Employees.Commands.CreateEmployee;
using VolcanionHRM.Domain.Entities;
using VolcanionHRM.Domain.Enums;

namespace VolcanionHRM.Application.Tests.Employees;

public class CreateEmployeeCommandHandlerTests
{
    private readonly Mock<IEmployeeRepository> _employeeRepositoryMock;
    private readonly Mock<IUserRepository> _userRepositoryMock;
    private readonly Mock<IDepartmentRepository> _departmentRepositoryMock;
    private readonly Mock<IUnitOfWork> _unitOfWorkMock;
    private readonly Mock<ICacheService> _cacheServiceMock;
    private readonly CreateEmployeeCommandHandler _handler;

    public CreateEmployeeCommandHandlerTests()
    {
        _employeeRepositoryMock = new Mock<IEmployeeRepository>();
        _userRepositoryMock = new Mock<IUserRepository>();
        _departmentRepositoryMock = new Mock<IDepartmentRepository>();
        _unitOfWorkMock = new Mock<IUnitOfWork>();
        _cacheServiceMock = new Mock<ICacheService>();

        _handler = new CreateEmployeeCommandHandler(
            _employeeRepositoryMock.Object,
            _userRepositoryMock.Object,
            _departmentRepositoryMock.Object,
            _unitOfWorkMock.Object,
            _cacheServiceMock.Object
        );
    }

    [Fact]
    public async Task Handle_ValidCommand_ShouldCreateEmployee()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var departmentId = Guid.NewGuid();
        var user = new User("test@test.com", "hash", "Test User", UserRole.Employee);
        var department = new Department("IT", "IT", "IT Department");

        _employeeRepositoryMock
            .Setup(x => x.GetByCodeAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Employee?)null);

        _employeeRepositoryMock
            .Setup(x => x.GetByUserIdAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Employee?)null);

        _userRepositoryMock
            .Setup(x => x.GetByIdAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);

        _departmentRepositoryMock
            .Setup(x => x.GetByIdAsync(departmentId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(department);

        var command = new CreateEmployeeCommand(
            "EMP001",
            userId,
            departmentId,
            "Software Engineer",
            DateTime.UtcNow,
            "123 Main St",
            "+1234567890",
            new DateTime(1990, 1, 1)
        );

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Data.Should().NotBeNull();
        result.Data!.EmployeeCode.Should().Be("EMP001");
        
        _employeeRepositoryMock.Verify(
            x => x.AddAsync(It.IsAny<Employee>(), It.IsAny<CancellationToken>()),
            Times.Once
        );
        
        _unitOfWorkMock.Verify(
            x => x.SaveChangesAsync(It.IsAny<CancellationToken>()),
            Times.Once
        );
    }

    [Fact]
    public async Task Handle_EmployeeCodeExists_ShouldReturnFailure()
    {
        // Arrange
        var existingEmployee = new Employee(
            "EMP001",
            Guid.NewGuid(),
            null,
            "Existing Position",
            DateTime.UtcNow
        );

        _employeeRepositoryMock
            .Setup(x => x.GetByCodeAsync("EMP001", It.IsAny<CancellationToken>()))
            .ReturnsAsync(existingEmployee);

        var command = new CreateEmployeeCommand(
            "EMP001",
            Guid.NewGuid(),
            null,
            "Software Engineer",
            DateTime.UtcNow,
            null,
            null,
            null
        );

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be("Employee code already exists");
    }

    [Fact]
    public async Task Handle_UserNotFound_ShouldReturnFailure()
    {
        // Arrange
        _employeeRepositoryMock
            .Setup(x => x.GetByCodeAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Employee?)null);

        _userRepositoryMock
            .Setup(x => x.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((User?)null);

        var command = new CreateEmployeeCommand(
            "EMP001",
            Guid.NewGuid(),
            null,
            "Software Engineer",
            DateTime.UtcNow,
            null,
            null,
            null
        );

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be("User not found");
    }
}
