namespace Billing;

/// <summary>A reusable invoice layout: who is billed, the default lines, and payment terms.</summary>
public sealed class InvoiceTemplate
{
    public InvoiceTemplate(string name, string customerName, Address billingAddress)
    {
        Name = name;
        CustomerName = customerName;
        BillingAddress = billingAddress;
    }

    public string Name { get; set; }

    public string CustomerName { get; set; }

    public Address BillingAddress { get; set; }

    public List<LineItem> Lines { get; } = new();

    public Dictionary<string, string> CustomFields { get; } = new();

    public int PaymentTermDays { get; set; } = 30;

    public decimal Total => Lines.Sum(l => l.Total);
}
