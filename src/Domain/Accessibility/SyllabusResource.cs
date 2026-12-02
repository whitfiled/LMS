namespace Domain.Accessibility;

public sealed class SyllabusResource
{
    public SyllabusResource(object course, string content = "", string title = "Syllabus") { Course = course; ScannableContent = content; Title = title; }
    public object Course { get; }
    public string ScannableContent { get; set; }
    public string Title { get; set; }
    public string ScannableWorkflowState => "active";
    public string ScannableResourceTag => "syllabus";
    public string ResourceClassName => "SyllabusResource";
}

