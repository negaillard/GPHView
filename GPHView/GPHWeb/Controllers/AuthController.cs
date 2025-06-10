using BusinessLogic.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GPHWeb.Controllers
{
	public class AuthController : Controller
	{
		private readonly APIClient _apiClient;
		private readonly IHttpContextAccessor _context;

		public AuthController(APIClient apiClient, IHttpContextAccessor context)
		{
			_apiClient = apiClient;
			_context = context;
		}

		[HttpGet]
		public IActionResult Login() => View();

		[HttpPost]
		public async Task<IActionResult> Login(LoginRequest request)
		{
			try
			{
				var result = await _apiClient.PostAnonymousAsync<LoginResponse>("api/auth/login", request);
				_context.HttpContext!.Session.SetString("Token", result.Token);
				_context.HttpContext.Session.SetString("BuhName", result.Buh?.ToString() ?? ""); // при необходимости
				_context.HttpContext.Session.SetString("IsAdmin", result.Buh?.isAdmin.ToString() ?? "false");

				return RedirectToAction("Index", "Gph");
			}
			catch (Exception ex)
			{
				ModelState.AddModelError("", ex.Message);
				return View();
			}
		}

		[HttpPost]
		[ValidateAntiForgeryToken]
		public IActionResult Logout()
		{
			_context.HttpContext?.Session.Clear();
			return RedirectToAction("Login");
		}
	}

}
