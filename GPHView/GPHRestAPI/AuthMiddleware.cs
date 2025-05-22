using BusinessLogic;
using Contracts.BusinessLogicContracts;
using Contracts.SearchModels;
using Microsoft.AspNetCore.Session;

namespace GPHRestAPI
{
	public class AuthMiddleware
	{
		private readonly RequestDelegate _next;
		private readonly ILogger _logger;

		public AuthMiddleware(ILogger<AuthMiddleware> logger, RequestDelegate next)
		{
			_logger = logger;
			_next = next;
		}

		public async Task Invoke(HttpContext context, ISessionService sessionService, IBuhLogic buhLogic)
		{
			_logger.LogInformation("AUTH HEADER: {Header}", context.Request.Headers["Authorization"]);

			if (context.Request.Headers.TryGetValue("Authorization", out var authHeader))
			{
				var token = authHeader.ToString().Replace("Bearer ", "");
				_logger.LogInformation(">>> TOKEN: {Token}", token);

				var session = sessionService.GetSession(token);

				if (session != null && session.Expiration > DateTime.UtcNow)
				{
					var buh = buhLogic.ReadElement(new BuhSearchModel { Id = session.BuhId });
					_logger.LogInformation("BUH FOUND: {Found} | IsAdmin: {IsAdmin}", buh != null, buh?.isAdmin);
					//_logger.LogInformation(">>> BUH IS ADMIN: {Admin}", buh?.isAdmin);
					if (buh != null)
					{
						context.Items["Buh"] = buh;
						_logger.LogInformation("BUH PLACED IN CONTEXT");
					}
				}
			}

			await _next(context);
		}
	}
}
