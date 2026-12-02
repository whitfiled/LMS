namespace Domain.Accessibility.Forms;

public sealed class ColorPickerField : FormField
{

    public string? DefaultColor { get; set; }

    public string InputLabel { get; }

    public string TitleLabel { get; }

    public Dictionary<string, object?> Options { get; }

    public string? BackgroundColor { get; }

    public string? Value { get; }

    public string? ContrastRatio { get; }

    public object? Action { get; }

    public override string FieldType =>
        "colorpicker";

    public ColorPickerField(
       string label,
       string inputLabel,
       string titleLabel,
       string undoText,
       string? backgroundColor, string? value, string? contrastRatio, object? action, Dictionary<string, object?>? options = null) : base(label, undoText)
    {
        InputLabel = inputLabel;
        TitleLabel = titleLabel;
        Options = options ?? new Dictionary<string, object?>();
        BackgroundColor = backgroundColor;
        Value = value;
        ContrastRatio = contrastRatio;
        Action = action;
    }

    public override Dictionary<string, object?> ToDictionary()
    {
        var result = base.ToDictionary();

        result["options"] = Options;
        result["input_label"] = InputLabel;
        result["title_label"] = TitleLabel;

        if (BackgroundColor is not null)
            result["background_color"] = BackgroundColor;

        if (Value is not null)
            result["value"] = Value;

        if (ContrastRatio is not null)
            result["contrast_ratio"] = ContrastRatio;

        if (Action is not null)
            result["action"] = Action;

        return result;
    }
}