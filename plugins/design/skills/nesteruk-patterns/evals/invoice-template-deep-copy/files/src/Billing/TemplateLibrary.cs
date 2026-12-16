namespace Billing;

public sealed class TemplateLibrary
{
    private readonly Dictionary<string, InvoiceTemplate> _templates = new();

    public void Add(InvoiceTemplate template) => _templates.Add(template.Name, template);

    public InvoiceTemplate Get(string name) => _templates[name];

    public IReadOnlyCollection<string> Names => _templates.Keys;
}
