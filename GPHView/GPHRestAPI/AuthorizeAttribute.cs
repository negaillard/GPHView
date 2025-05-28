using Contracts.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace GPHRestAPI
{
	[AttributeUsage(AttributeTargets.Method | AttributeTargets.Class)]
	public class AuthorizeAttribute : Attribute, IAuthorizationFilter
	{
		public void OnAuthorization(AuthorizationFilterContext context)
		{
			var buh = context.HttpContext.Items["Buh"] as BuhViewModel;

			if (buh == null)
			{
				context.Result = new ForbidResult(); // 403
			}
		}
	}
}
