using Contracts.SearchModels;
using Contracts.ViewModels;
using GPHWeb.Models;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace GPHWeb.Controllers
{
	public class GphController : Controller
	{
		private readonly APIClient _apiClient;
		private readonly IHttpContextAccessor _context;

		public GphController(APIClient apiClient, IHttpContextAccessor context)
		{
			_apiClient = apiClient;
			_context = context;
		}

		public async Task<IActionResult> Index(string? search, bool onlyActive = false, int page = 1)
		{
			var token = _context.HttpContext?.Session.GetString("Token");
			if (string.IsNullOrEmpty(token))
				return RedirectToAction("Login", "Auth");

			var url = $"api/gph/search?" +
					  $"workerFullName={WebUtility.UrlEncode(search ?? "")}" +
					  $"&subjectName={WebUtility.UrlEncode(search ?? "")}" +
					  $"&status={(onlyActive ? "true" : "")}" +
					  $"&page={page}&pageSize=20";

			try
			{
				var result = await _apiClient.GetAsync<GphSearchResult>(url);
				result.SearchQuery = search;
				result.OnlyActive = onlyActive;
				result.Page = page;
				return View(result);
			}
			catch (Exception ex)
			{
				ViewBag.Error = ex.Message;
				return View(new GphSearchResult());
			}
		}
	}
}
