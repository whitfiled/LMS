namespace Domain.Accessibility.Forms;

public sealed partial class CheckboxField : FormField
{
    public CheckboxField(string label, string undoText, string? value) : base(label, undoText)
    {
        Value = value;
    }

    public string? Value { get; }

    public override string FieldType =>
        "checkbox";

    public override Dictionary<string, object?> ToDictionary()
    {
        var result = base.ToDictionary();

        if (Value is not null)
        {
            result["value"] = Value;
        }

        return result;
    }
}
