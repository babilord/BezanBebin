using BezanBebinApi.ViewModel.Models.Enums.GlobalEnum;
using BezanBebinApi.ViewModel.Models.ViewModels.Global;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authorization.Policy;
using System.Text.Json;

public class CustomAuthorizationMiddlewareResultHandler : IAuthorizationMiddlewareResultHandler
{
	private readonly ILogger<CustomAuthorizationMiddlewareResultHandler> _logger;

	public CustomAuthorizationMiddlewareResultHandler(ILogger<CustomAuthorizationMiddlewareResultHandler> logger)
	{
		_logger = logger;
	}

	public async Task HandleAsync(RequestDelegate next, HttpContext context, AuthorizationPolicy policy, PolicyAuthorizationResult authorizeResult)
	{
		if (authorizeResult.Challenged)
		{
			await HandleChallengeAsync(context);
		}
		else if (authorizeResult.Forbidden)
		{
			await HandleForbiddenAsync(context);
		}
		else
		{
			await next(context);
		}
	}

	private async Task HandleChallengeAsync(HttpContext context)
	{
		context.Response.ContentType = "application/json";
		context.Response.StatusCode = StatusCodes.Status401Unauthorized;

		var response = new
		{
			message = "Unauthorized",
			details = "You are not authorized to access this resource."
		};

		ResultViewModel res = new ResultViewModel()
		{
			Status = ResultStatusEnum.Unauthorized,
			Message = "Unauthorized",
			MessageList = response
		};

		await context.Response.WriteAsync(JsonSerializer.Serialize(res));
	}

	private async Task HandleForbiddenAsync(HttpContext context)
	{
		context.Response.ContentType = "application/json";
		context.Response.StatusCode = StatusCodes.Status403Forbidden;

		var response = new
		{
			message = "Forbidden",
			details = "You do not have permission to perform this action."
		};

		ResultViewModel res = new ResultViewModel()
		{
			Status = ResultStatusEnum.Forbidden,
			Message = "Forbidden",
			MessageList = response
		};

		await context.Response.WriteAsync(JsonSerializer.Serialize(res));
	}
}