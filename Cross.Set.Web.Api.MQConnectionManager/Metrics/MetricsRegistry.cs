namespace Cross.Set.Web.Api.MQConnectionManager.Metrics
{
    using App.Metrics;
    using App.Metrics.Counter;

    public class MetricsRegistry
    {
        public static CounterOptions CreatedApplicationsCounter => new CounterOptions
        {
            Name = "Created Applications",
            Context = "Cross.Set.Web.Api.MQConnectionManager.Controller",
            MeasurementUnit = Unit.Calls
        };
    }
}

