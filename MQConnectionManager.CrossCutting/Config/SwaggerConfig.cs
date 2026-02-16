namespace API.CrossCutting.Config
{
    using Microsoft.AspNetCore.Builder;

    /// <summary>
    /// Permite realizar al configuración del Punto Final de Swagger.  
    /// Contiene la configuración de seguridad por default utilizada por Swagger UI para realizar pruebas desde el navegador.
    /// </summary>
    public static class SwaggerConfig
    {
        public static IApplicationBuilder AddRegistration(this IApplicationBuilder app)
        {
            // Enable middleware to serve swagger - ui(HTML, JS, CSS, etc.),
            // specifying the Swagger JSON endpoint.
            app.UseSwagger();
            app.UseSwaggerUI(options =>
            {
                options.SwaggerEndpoint(url: "/swagger/v1/swagger.json", "Cross.Set.Web.Api.MQConnectionManager v1");
                options.DefaultModelsExpandDepth(depth: -1);
            });
            return app;
        }
    }
}
