namespace MesserDemo.Services;

public static class WidgetFactory
{
    public static Type? GetWidgetType(string widgetTypeName)
    {
        return widgetTypeName switch
        {
            "CounterWidget" => typeof(Components.Widgets.CounterWidget),
            "WeatherWidget" => typeof(Components.Widgets.WeatherWidget),
            _ => null
        };
    }
}