using VolcanionHRM.Domain.Common;
using VolcanionHRM.Domain.Enums;

namespace VolcanionHRM.Domain.Entities;

public class Contract : BaseEntity
{
    public Guid EmployeeId { get; private set; }
    public Employee Employee { get; private set; } = null!;
    
    public string ContractNumber { get; private set; }
    public ContractType Type { get; private set; }
    public DateTime StartDate { get; private set; }
    public DateTime? EndDate { get; private set; }
    public decimal BaseSalary { get; private set; }
    public string? Terms { get; private set; }
    public ContractStatus Status { get; private set; }
    public string? FilePath { get; private set; }
    public DateTime? SignedDate { get; private set; }

    private Contract() { } // EF Core

    public Contract(
        Guid employeeId,
        string contractNumber,
        ContractType type,
        DateTime startDate,
        decimal baseSalary)
    {
        EmployeeId = employeeId;
        ContractNumber = contractNumber;
        Type = type;
        StartDate = startDate;
        BaseSalary = baseSalary;
        Status = ContractStatus.Draft;
    }

    public void Activate(DateTime signedDate, string? filePath = null)
    {
        Status = ContractStatus.Active;
        SignedDate = signedDate;
        FilePath = filePath;
    }

    public void Terminate(DateTime endDate)
    {
        EndDate = endDate;
        Status = ContractStatus.Terminated;
    }

    public void Renew(string newContractNumber, DateTime newStartDate, DateTime? newEndDate, decimal newBaseSalary)
    {
        Status = ContractStatus.Renewed;
        EndDate = DateTime.UtcNow;
    }
}
