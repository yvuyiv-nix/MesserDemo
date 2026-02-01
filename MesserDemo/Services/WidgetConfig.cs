namespace MesserDemo.Services;

public class WidgetConfig
{
    public string WidgetType { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public Dictionary<string, object> Parameters { get; set; } = new();
}