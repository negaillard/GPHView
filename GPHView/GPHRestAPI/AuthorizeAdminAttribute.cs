using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc;
using Contracts.ViewModels;

namespace GPHRestAPI
{
	[AttributeUsage(AttributeTargets.Method | AttributeTargets.Class)]
	public class AuthorizeAdminAttribute : Attribute, IAuthorizationFilter
	{
		public void OnAuthorization(AuthorizationFilterContext context)
		{
			var buh = context.HttpContext.Items["Buh"] as BuhViewModel;

			if (buh == null || buh.isAdmin == false)
			{
				context.Result = new ForbidResult(); // 403
			}
		}
	}
}
