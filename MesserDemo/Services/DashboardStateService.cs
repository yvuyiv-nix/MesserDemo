namespace MesserDemo.Services;

public class DashboardStateService
{
    private readonly List<WidgetConfig> _widgets = new();
    private readonly List<Action> _subscribers = new();

    public DashboardStateService()
    {
        InitializeDefaultWidgets();
    }

    public IReadOnlyList<WidgetConfig> Widgets => _widgets.AsReadOnly();

    public void Subscribe(Action callback)
    {
        _subscribers.Add(callback);
    }

    public void Unsubscribe(Action callback)
    {
        _subscribers.Remove(callback);
    }

    private void NotifySubscribers()
    {
        foreach (var subscriber in _subscribers)
        {
            subscriber?.Invoke();
        }
    }

    private void InitializeDefaultWidgets()
    {
        _widgets.Add(new WidgetConfig
        {
            WidgetType = "CounterWidget",
            Title = "Counter Dashboard",
            Parameters = new Dictionary<string, object>
            {
                { "InitialValue", 0 },
                { "IncrementBy", 1 }
            }
        });

        _widgets.Add(new WidgetConfig
        {
            WidgetType = "WeatherWidget",
            Title = "Weather Overview",
            Parameters = new Dictionary<string, object>
            {
                { "Location", "San Francisco" }
            }
        });

        NotifySubscribers();
    }

    public void AddWidget(WidgetConfig config)
    {
        _widgets.Add(config);
        NotifySubscribers();
    }

    public void RemoveWidget(string widgetType)
    {
        _widgets.RemoveAll(w => w.WidgetType == widgetType);
        NotifySubscribers();
    }

    public void ClearWidgets()
    {
        _widgets.Clear();
        NotifySubscribers();
    }
}