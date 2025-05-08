using Contracts.BusinessLogicContracts;
using Contracts.SearchModels;
using Microsoft.AspNetCore.Session;

namespace GPHRestAPI
{
	public class AuthMiddleware
	{
		private readonly RequestDelegate _next;

		public AuthMiddleware(RequestDelegate next)
		{
			_next = next;
		}

		public async Task Invoke(HttpContext context, ISessionService sessionService, IBuhLogic buhLogic)
		{
			if (context.Request.Headers.TryGetValue("Authorization", out var authHeader))
			{
				var token = authHeader.ToString().Replace("Bearer ", "");

				var session = sessionService.GetSession(token);
				if (session != null && session.Expiration > DateTime.UtcNow)
				{
					var buh = buhLogic.ReadElement(new BuhSearchModel { Id = session.BuhId });
					if (buh != null)
					{
						context.Items["Buh"] = buh;
					}
				}
			}

			await _next(context);
		}
	}
}
