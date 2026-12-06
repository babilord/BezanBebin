using Microsoft.OpenApi.Any;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;
using System.Linq;

public class SwaggerDefaultValues : IOperationFilter
{
	public void Apply(OpenApiOperation operation, OperationFilterContext context)
	{
		if (operation.RequestBody?.Content?.ContainsKey("application/json") == true)
		{
			var schema = operation.RequestBody.Content["application/json"].Schema;
			var properties = schema?.Properties;

			if (properties == null) return;

			foreach (var property in properties)
			{
				var propertySchema = property.Value;
				if (propertySchema.Default == null)
				{
					switch (property.Key)
					{
						case "userName":
							propertySchema.Default = new OpenApiString("Admin");
							break;
						case "password":
							propertySchema.Default = new OpenApiString("Admin@12");
							break;
					}
				}
			}
		}
	}
}

// Add this script in your project to set the authorization header
public static class SwaggerExtensions { public static void SwaggerUiApiKeyAuth(this IApplicationBuilder app, string keyName, string keyValue) { app.Use(async (context, next) => { if (context.Request.Path.StartsWithSegments("/swagger")) { context.Response.Headers.Add(keyName, keyValue); } await next(); }); } }