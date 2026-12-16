namespace Billing;

public sealed class Address
{
    public Address(string street, string city, string postalCode)
    {
        Street = street;
        City = city;
        PostalCode = postalCode;
    }

    public string Street { get; set; }

    public string City { get; set; }

    public string PostalCode { get; set; }
}
