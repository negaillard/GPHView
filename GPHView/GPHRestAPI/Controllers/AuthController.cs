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
		private readonly ILogger<AuthController> _logger;

		public AuthController(IAuthService authService, ISessionService sessionService, ILogger<AuthController> logger)
		{
			_authService = authService;
			_sessionService = sessionService;
			_logger = logger;
		}

		[HttpPost("login")]
		public IActionResult Login([FromBody] LoginRequest request)
		{
			_logger.LogInformation("Попытка входа по логину и паролю");
			if (string.IsNullOrWhiteSpace(request.Login) || string.IsNullOrWhiteSpace(request.Password))
			{
				_logger.LogWarning("Вход не выполнен. Логин и пароль обязательны");
				return BadRequest("Логин и пароль обязательны.");
			}

			var token = _authService.Login(request.Login, request.Password);
			if (token == null)
			{
				_logger.LogWarning("Вход не выполнен. Неверный логин или пароль");
				return Unauthorized("Неверный логин или пароль.");
			}
			var session = _sessionService.GetSession(token);
			if (session == null)
			{
				_logger.LogWarning("Вход не выполнен. Сессия не найдена после входа");
				return StatusCode(500, "Сессия не найдена после логина");
			}
			_logger.LogInformation("Вход выполнен");
			return Ok(new LoginResponse
			{
				Token = token,
				Buh = new BuhViewModel
				{
					Id = session.BuhId,
					isAdmin = session.isAdmin
				}
			});
		}

		[HttpPost("logout")]
		public IActionResult Logout()
		{
			_logger.LogInformation("Попытка выхода");
			if (!Request.Headers.TryGetValue("Authorization", out var authHeader))
			{
				_logger.LogWarning("Выход не выполнен. Нет заголовка авторизации");
				return BadRequest("Нет заголовка авторизации");
			}
			var token = authHeader.ToString().Replace("Bearer ", "");
			_authService.Logout(token);
			_logger.LogInformation("Выход выполнен");
			return Ok("Выход выполнен");
		}
	}
}
