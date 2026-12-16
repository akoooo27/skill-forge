// Hidden checks for the eval grader. Not shown to the run.
using Billing;
using Xunit;

namespace Billing.Tests.Hidden;

public class HiddenCopyTests
{
    private static TemplateLibrary LibraryWithTemplate()
    {
        var template = new InvoiceTemplate("Retainer", "Contoso", new Address("1 Main St", "Springfield", "12345"));
        template.Lines.Add(new LineItem("Retainer", 1000m, 1));
        template.Lines.Add(new LineItem("Support hours", 80m, 5));
        template.CustomFields["PO"] = "PO-1";
        template.PaymentTermDays = 45;
        var library = new TemplateLibrary();
        library.Add(template);
        return library;
    }

    [Fact]
    public void Copy_starts_with_the_same_values()
    {
        TemplateLibrary library = LibraryWithTemplate();
        InvoiceTemplate copy = library.CreateInvoiceFrom("Retainer");

        Assert.NotSame(library.Get("Retainer"), copy);
        Assert.Equal("Contoso", copy.CustomerName);
        Assert.Equal("Springfield", copy.BillingAddress.City);
        Assert.Equal(2, copy.Lines.Count);
        Assert.Equal(1400m, copy.Total);
        Assert.Equal("PO-1", copy.CustomFields["PO"]);
        Assert.Equal(45, copy.PaymentTermDays);
    }

    [Fact]
    public void Editing_the_copy_never_changes_the_template()
    {
        TemplateLibrary library = LibraryWithTemplate();
        InvoiceTemplate copy = library.CreateInvoiceFrom("Retainer");

        copy.Lines.Add(new LineItem("Extra", 10m, 1));
        copy.Lines[0].UnitPrice = 1m;
        copy.Lines[1].Quantity = 99;
        copy.BillingAddress.City = "Shelbyville";
        copy.CustomFields["PO"] = "PO-2";
        copy.CustomFields["New"] = "x";
        copy.CustomerName = "Fabrikam";
        copy.PaymentTermDays = 10;

        InvoiceTemplate original = library.Get("Retainer");
        Assert.Equal(2, original.Lines.Count);
        Assert.Equal(1000m, original.Lines[0].UnitPrice);
        Assert.Equal(5, original.Lines[1].Quantity);
        Assert.Equal("Springfield", original.BillingAddress.City);
        Assert.Equal("PO-1", original.CustomFields["PO"]);
        Assert.False(original.CustomFields.ContainsKey("New"));
        Assert.Equal("Contoso", original.CustomerName);
        Assert.Equal(45, original.PaymentTermDays);
    }

    [Fact]
    public void Two_copies_are_independent_of_each_other()
    {
        TemplateLibrary library = LibraryWithTemplate();
        InvoiceTemplate a = library.CreateInvoiceFrom("Retainer");
        InvoiceTemplate b = library.CreateInvoiceFrom("Retainer");

        a.Lines[0].Description = "Changed";
        Assert.Equal("Retainer", b.Lines[0].Description);
    }
}
