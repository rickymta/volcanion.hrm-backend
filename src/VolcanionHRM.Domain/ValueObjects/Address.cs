using VolcanionHRM.Domain.Common;

namespace VolcanionHRM.Domain.ValueObjects;

public class Address : ValueObject
{
    public string Street { get; private set; }
    public string City { get; private set; }
    public string? District { get; private set; }
    public string? Province { get; private set; }
    public string? Country { get; private set; }
    public string? PostalCode { get; private set; }

    private Address() { } // EF Core

    public Address(
        string street,
        string city,
        string? district = null,
        string? province = null,
        string? country = null,
        string? postalCode = null)
    {
        Street = street;
        City = city;
        District = district;
        Province = province;
        Country = country;
        PostalCode = postalCode;
    }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Street;
        yield return City;
        yield return District ?? string.Empty;
        yield return Province ?? string.Empty;
        yield return Country ?? string.Empty;
        yield return PostalCode ?? string.Empty;
    }

    public override string ToString()
    {
        var parts = new List<string> { Street, District, City, Province, Country }
            .Where(p => !string.IsNullOrWhiteSpace(p));
        return string.Join(", ", parts);
    }
}
