using BezanBebinApi.ViewModel.Models.ViewModels.Global;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace BezanBebinApi.Web.startup;

public class ApiResultFilterAttribute : ActionFilterAttribute
{
	public override void OnResultExecuting(ResultExecutingContext context)
	{
		if (context.Result is OkObjectResult okObjectResult)
		{
			context.Result = new JsonResult(okObjectResult.Value) { StatusCode = okObjectResult.StatusCode };
		}
		else if (context.Result is OkResult okResult)
		{
			context.Result = new JsonResult(okResult.StatusCode) { StatusCode = okResult.StatusCode };
		}
		else if (context.Result is BadRequestResult badRequestResult)
		{
			context.Result = new JsonResult(badRequestResult.StatusCode) { StatusCode = badRequestResult.StatusCode };
		}
		else if (context.Result is BadRequestObjectResult badRequestObjectResult)
		{
			var message = badRequestObjectResult.Value.ToString();
			if (badRequestObjectResult.Value is SerializableError errors)
			{
				var errorMessages = errors.SelectMany(p => (string[])p.Value).Distinct();
				message = string.Join(" | ", errorMessages);
			}
			context.Result = new JsonResult(message) { StatusCode = badRequestObjectResult.StatusCode };
		}
		else if (context.Result is ContentResult contentResult)
		{
			context.Result = new JsonResult(contentResult.Content) { StatusCode = contentResult.StatusCode };
		}
		else if (context.Result is NotFoundResult notFoundResult)
		{
			context.Result = new JsonResult(notFoundResult.StatusCode) { StatusCode = notFoundResult.StatusCode };
		}
		else if (context.Result is NotFoundObjectResult notFoundObjectResult)
		{
			context.Result = new JsonResult(notFoundObjectResult.Value) { StatusCode = notFoundObjectResult.StatusCode };
		}
		else if (context.Result is ObjectResult objectResult && objectResult.StatusCode == null
			&& !(objectResult.Value is ResultViewModel))
		{
			context.Result = new JsonResult(objectResult.Value) { StatusCode = objectResult.StatusCode };
		}

		base.OnResultExecuting(context);
	}
}
   
