namespace Domain.Accessibility.Forms;

public partial class Button : FormField
{
    public Button(string label, string undoText, string? value) : base(label, undoText)
    {
        Value = value;
    }

    public string? Value { get; }

    public override string FieldType => "button";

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
