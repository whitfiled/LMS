namespace Domain.Accessibility.Forms;

public sealed class TextInputField : FormField
{
    public string? Value { get; set; }

    public string? Placeholder { get; set; }

    public string? Action { get; set; }

    public string GenerateButtonLabel { get; }

    public TextInputField(string label, string undoText, string? value, string generateButtonLabel, bool canGenerateFix = false, string? placeholder = null, string? action = null) : base(label, undoText, canGenerateFix)
    {
        Value = value;
        Placeholder = placeholder;
        Action = action;
        GenerateButtonLabel = generateButtonLabel;
    }

    public override string FieldType => "textinput";

    public override Dictionary<string, object?> ToDictionary()
    {
        var result = base.ToDictionary();

        if (Value is not null)
            result["value"] = Value;

        if (Placeholder is not null)
            result["placeholder"] = Placeholder;

        if (Action is not null)
            result["action"] = Action;

        result["generate_button_label"] = GenerateButtonLabel;

        return result;
    }
}