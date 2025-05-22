using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Options;
using System.Security.Claims;
using System.Text.Encodings.Web;

namespace GPHRestAPI
{
	public class DummyAuthHandler : AuthenticationHandler<AuthenticationSchemeOptions>
	{
		public DummyAuthHandler(
			IOptionsMonitor<AuthenticationSchemeOptions> options,
			ILoggerFactory logger,
			UrlEncoder encoder,
			ISystemClock clock)
			: base(options, logger, encoder, clock)
		{
		}

		protected override Task<AuthenticateResult> HandleAuthenticateAsync()
		{
			// Возвращаем "успешную" аутентификацию — ты всё проверяешь сам
			var principal = new ClaimsPrincipal(); // пустой
			var ticket = new AuthenticationTicket(principal, "DefaultScheme");

			return Task.FromResult(AuthenticateResult.Success(ticket));
		}
	}
}
