namespace Domain.Accessibility.Forms;

public sealed class TextInputWithCheckboxField : FormField
{
    public string CheckboxLabel { get; set; }

    public string? InputLabel { get; set; }

    public string? CheckboxSubtext { get; set; }

    public string? InputDescription { get; set; }

    public int? InputMaxLength { get; set; }

    public bool? Checked { get; set; }

    public string? Value { get; set; }

    public bool? IsCanvasImage { get; set; }

    public string GenerateButtonLabel { get; }

    public TextInputWithCheckboxField(string checkboxLabel, string inputLabel, string undoText, bool canGenerateFix, string generateButtonLabel, string? checkboxSubtext = null, string? inputDescription = null, int? inputMaxLength = null, string? value = null, bool? isCanvasImage = null) : base(inputLabel, undoText, canGenerateFix)
    {
        CheckboxLabel = checkboxLabel;
        CheckboxSubtext = checkboxSubtext;
        InputDescription = inputDescription;
        InputMaxLength = inputMaxLength;
        Value = value;
        GenerateButtonLabel = generateButtonLabel;
        IsCanvasImage = isCanvasImage;
    }

    public override string FieldType => "checkbox_text_input";

    public override Dictionary<string, object?> ToDictionary()
    {
        var result = base.ToDictionary();

        result["checkbox_label"] = CheckboxLabel;

        if (CheckboxSubtext is not null)
            result["checkbox_subtext"] = CheckboxSubtext;

        if (InputDescription is not null)
            result["input_description"] = InputDescription;

        if (InputMaxLength is not null)
            result["input_max_length"] = InputMaxLength;

        if (Value is not null)
            result["value"] = Value;

        result["generate_button_label"] = GenerateButtonLabel;

        if (IsCanvasImage is not null)
            result["is_canvas_image"] = IsCanvasImage;

        return result;
    }
}