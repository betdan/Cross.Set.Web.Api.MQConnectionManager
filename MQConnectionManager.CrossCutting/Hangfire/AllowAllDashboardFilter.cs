namespace CrossCutting.Hangfire
{
    using global::Hangfire.Dashboard;

    public class AllowAllDashboardFilter : IDashboardAuthorizationFilter
    {
        public bool Authorize(DashboardContext context)
        {
            return true;
        }
    }
}