using Microsoft.OpenApi.Any;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace ArtMart.API.Filters
{
    public class EnumSchemaFilter : ISchemaFilter
    {
        public void Apply(OpenApiSchema schema, SchemaFilterContext context)
        {
            if (context.Type.IsEnum)
            {
                schema.Enum.Clear();
                foreach (var enumValue in Enum.GetValues(context.Type))
                {
                    var name = enumValue.ToString()!;
                    var value = name == "PasswordReset" ? "password_reset" : name.ToLower();
                    schema.Enum.Add(new OpenApiString(value));
                }
            }
        }
    }
}