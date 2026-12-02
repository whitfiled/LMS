namespace Domain.Accessibility.Forms;

public sealed class RadioInputGroupField : FormField
{
    public List<string> Options { get; set; } = [];

    public string? Value { get; }

    public string? Action { get; set; }

    public RadioInputGroupField(string label, string undoText, List<string> options, string? value = null, string? action = null) : base(label, undoText)
    {
        Options = options;
        Value = value;
        Action = action;
    }

    public override string FieldType => "radio_input_group";

    public override Dictionary<string, object?> ToDictionary()
    {
        var result = base.ToDictionary();

        result["options"] = Options;

        if (Value is not null)
            result["value"] = Value;

        if (Action is not null)
            result["action"] = Action;

        return result;
    }
}