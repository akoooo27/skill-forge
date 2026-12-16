using Billing;

namespace Billing.Tests;

public class InvoiceTemplateTests
{
    [Fact]
    public void Total_is_the_sum_of_the_lines()
    {
        var template = new InvoiceTemplate("Monthly retainer", "Contoso", new Address("1 Main St", "Springfield", "12345"));
        template.Lines.Add(new LineItem("Retainer", 1000m, 1));
        template.Lines.Add(new LineItem("Support hours", 80m, 5));

        Assert.Equal(1400m, template.Total);
    }

    [Fact]
    public void The_library_finds_templates_by_name()
    {
        var library = new TemplateLibrary();
        library.Add(new InvoiceTemplate("A", "Contoso", new Address("1 Main St", "Springfield", "12345")));

        Assert.Equal("Contoso", library.Get("A").CustomerName);
    }
}
