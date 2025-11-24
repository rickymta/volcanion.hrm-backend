using VolcanionHRM.Domain.Common;

namespace VolcanionHRM.Domain.Entities;

/// <summary>
/// Payroll record for employee salary
/// </summary>
public class Payroll : BaseEntity
{
    public Guid EmployeeId { get; private set; }
    public int Month { get; private set; }
    public int Year { get; private set; }
    public decimal BasicSalary { get; private set; }
    public decimal Allowances { get; private set; }
    public decimal Deductions { get; private set; }
    public decimal GrossSalary { get; private set; }
    public decimal NetSalary { get; private set; }
    public bool IsPaid { get; private set; }
    public DateTime? PaidAt { get; private set; }
    public string? PaymentReference { get; private set; }
    
    // Navigation
    public Employee Employee { get; private set; } = null!;

    private Payroll() { } // For EF Core

    public Payroll(
        Guid employeeId,
        int month,
        int year,
        decimal basicSalary,
        decimal allowances,
        decimal deductions)
    {
        Id = Guid.NewGuid();
        EmployeeId = employeeId;
        Month = month;
        Year = year;
        BasicSalary = basicSalary;
        Allowances = allowances;
        Deductions = deductions;
        
        CalculateSalary();
        IsPaid = false;
        CreatedAt = DateTime.UtcNow;
    }

    private void CalculateSalary()
    {
        GrossSalary = BasicSalary + Allowances;
        NetSalary = GrossSalary - Deductions;
    }

    public void UpdateComponents(decimal basicSalary, decimal allowances, decimal deductions)
    {
        BasicSalary = basicSalary;
        Allowances = allowances;
        Deductions = deductions;
        CalculateSalary();
        UpdatedAt = DateTime.UtcNow;
    }

    public void MarkAsPaid(string paymentReference)
    {
        IsPaid = true;
        PaidAt = DateTime.UtcNow;
        PaymentReference = paymentReference;
        UpdatedAt = DateTime.UtcNow;
    }
}
