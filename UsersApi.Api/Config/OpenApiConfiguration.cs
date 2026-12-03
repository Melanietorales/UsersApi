using Microsoft.OpenApi;

namespace UsersApi.Api.Config;

public static class OpenApiConfiguration
{
        public static IServiceCollection AddOpenApiConfiguration(
            this IServiceCollection services)
        {
            services.AddOpenApi(options =>
            {
                options.AddDocumentTransformer((document, context, cancellationToken) =>
                {
                    document.Components ??= new OpenApiComponents();

                    document.Components.SecuritySchemes ??=
                        new Dictionary<string, IOpenApiSecurityScheme>();

                    document.Components.SecuritySchemes.Add("ApiKey",
                        new OpenApiSecurityScheme
                        {
                            Type = SecuritySchemeType.ApiKey,
                            Name = "X-API-KEY",
                            In = ParameterLocation.Header,
                            Description = "Ingrese su API Key"
                        });

                    document.Security =
                    [
                        new OpenApiSecurityRequirement
                        {
                            [new OpenApiSecuritySchemeReference("ApiKey", document)] = []
                        }
                    ];

                    return Task.CompletedTask;
                });
            });

            return services;
        }
}