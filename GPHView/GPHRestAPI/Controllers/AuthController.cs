using BusinessLogic.Authorization;
using Contracts.BusinessLogicContracts;
using Contracts.ViewModels;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Session;

namespace GPHRestAPI.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class AuthController : ControllerBase
	{
		private readonly IAuthService _authService;
		private readonly ISessionService _sessionService;

		public AuthController(IAuthService authService, ISessionService sessionStorage)
		{
			_authService = authService;
			_sessionService = sessionStorage;
		}

		[HttpPost("login")]
		public IActionResult Login([FromBody] LoginRequest request)
		{
			if (string.IsNullOrWhiteSpace(request.Login) || string.IsNullOrWhiteSpace(request.Password))
				return BadRequest("Логин и пароль обязательны.");

			var token = _authService.Login(request.Login, request.Password);
			if (token == null)
				return Unauthorized("Неверный логин или пароль.");

			var session = _sessionService.GetSession(token);
			if (session == null)
				return StatusCode(500, "Сессия не найдена после логина");

			return Ok(new LoginResponse
			{
				Token = token,
				Buh = new BuhViewModel
				{
					Id = session.BuhId,
					isAdmin = session.isAdmin
					// можешь добавить Email и т.п.
				}
			});
		}

		[HttpPost("logout")]
		public IActionResult Logout()
		{
			if (!Request.Headers.TryGetValue("Authorization", out var authHeader))
				return BadRequest("Нет заголовка авторизации");

			var token = authHeader.ToString().Replace("Bearer ", "");
			_authService.Logout(token);

			return Ok("Выход выполнен");
		}
	}
}
