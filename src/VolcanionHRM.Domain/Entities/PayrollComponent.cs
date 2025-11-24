using VolcanionHRM.Domain.Common;
using VolcanionHRM.Domain.Enums;

namespace VolcanionHRM.Domain.Entities;

public class PayrollComponent : BaseEntity
{
    public string Name { get; private set; }
    public string Code { get; private set; }
    public ComponentType Type { get; private set; }
    public CalculationType CalculationType { get; private set; }
    public decimal Value { get; private set; }
    public bool IsActive { get; private set; }
    public bool IsTaxable { get; private set; }
    public bool IsStatutory { get; private set; } // Mandatory by law
    public string? Formula { get; private set; }
    public string? Description { get; private set; }
    
    // For conditional components
    public string? Condition { get; private set; }

    private PayrollComponent() { } // EF Core

    public PayrollComponent(
        string name,
        string code,
        ComponentType type,
        CalculationType calculationType,
        decimal value)
    {
        Name = name;
        Code = code;
        Type = type;
        CalculationType = calculationType;
        Value = value;
        IsActive = true;
        IsTaxable = false;
        IsStatutory = false;
    }

    public void SetTaxable(bool isTaxable)
    {
        IsTaxable = isTaxable;
    }

    public void SetStatutory(bool isStatutory)
    {
        IsStatutory = isStatutory;
    }

    public void UpdateValue(decimal newValue)
    {
        Value = newValue;
    }

    public void Deactivate()
    {
        IsActive = false;
    }

    public decimal Calculate(decimal baseSalary, decimal? customValue = null)
    {
        return CalculationType switch
        {
            CalculationType.Fixed => Value,
            CalculationType.Percentage => baseSalary * (Value / 100),
            CalculationType.Custom => customValue ?? 0,
            _ => 0
        };
    }
}
