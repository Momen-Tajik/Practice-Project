using Microsoft.AspNetCore.Mvc.ApiExplorer;
using Microsoft.Extensions.Options;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace Clean_arch.Api
{
    public class ConfigureSwaggerOptions : IConfigureNamedOptions<SwaggerGenOptions>
    {
        private readonly IApiVersionDescriptionProvider _provider;

        public ConfigureSwaggerOptions(
            IApiVersionDescriptionProvider provider)
        {
            _provider = provider;
        }

        public void Configure(SwaggerGenOptions options)
        {
            Configure(null, options);
        }

        public void Configure(string? name, SwaggerGenOptions options)
        {
            foreach (var description in _provider.ApiVersionDescriptions)
            {
                options.SwaggerDoc(
                    description.GroupName,
                    CreateApiInfo(description)
                );
            }
        }

        private static OpenApiInfo CreateApiInfo(
            ApiVersionDescription description)
        {
            var info = new OpenApiInfo
            {
                Title = "Clean Architecture API",
                Version = description.ApiVersion.ToString(),
                Description = "API Documentation"
            };

            if (description.IsDeprecated)
            {
                info.Description += " - This API version is deprecated.";
            }

            return info;
        }
    }
}