using System.Text.Json;

namespace Domain.Accessibility;

public abstract class FormField
{
    protected FormField(string label, string undoText, bool canGenerateFix = false)
    {
        Label = label;
        UndoText = undoText;
        CanGenerateFix = canGenerateFix;
    }

    public string Label { get; }

    public string UndoText { get; }

    public bool CanGenerateFix { get; }

    public string ToJson(JsonSerializerOptions? options = null)
    {
        return JsonSerializer.Serialize(ToDictionary(), options);
    }

    public virtual Dictionary<string, object?> ToDictionary()
    {
        return new Dictionary<string, object?>
        {
            ["type"] = FieldType,
            ["undo_text"] = UndoText,
            ["label"] = Label,
            ["can_generate_fix"] = CanGenerateFix
        };
    }

    public abstract string FieldType { get; }
}