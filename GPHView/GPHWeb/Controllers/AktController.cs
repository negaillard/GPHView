using Contracts.BindingModels;
using Contracts.ViewModels;
using GPHWeb.Models;
using Microsoft.AspNetCore.Mvc;

namespace GPHWeb.Controllers
{
	public class AktController : Controller
	{
		private readonly APIClient _apiClient;
		private readonly IHttpContextAccessor _context;
		private readonly int _gphId;

		public AktController(APIClient apiClient, IHttpContextAccessor context)
		{
			_apiClient = apiClient;
			_context = context;
		}

		[HttpGet]
		public async Task<IActionResult> AktView(int gphId)
		{
			var token = _context.HttpContext?.Session.GetString("Token");
			if (string.IsNullOrEmpty(token))
				return RedirectToAction("Login", "Auth");

			try
			{
				var gph = await _apiClient.GetAsync<GphViewModel>($"api/gph/{gphId}");
				var akt = await _apiClient.GetAsync<AktViewModel>($"api/akt/byGph/{gphId}");

				if (gph == null || akt == null)
					return NotFound("Договор или акт не найдены");

				var aktViewModel = new WebAktViewModel
				{
					GphId = gphId,
					WorkerName = gph.WorkerName,
					DateStart = gph.DateStart,
					DateFinish = gph.DateFinish,
					Months = akt.Months,
				};

				return View(aktViewModel);
			}
			catch (Exception ex)
			{
				TempData["Error"] = "Ошибка при получении данных акта: " + ex.Message;
				return View("Error");
			}
		}

		[HttpGet]
		public async Task<IActionResult> MonthView(int id)
		{
			var token = _context.HttpContext?.Session.GetString("Token");
			if (string.IsNullOrEmpty(token))
				return RedirectToAction("Login", "Auth");

			try
			{
				var month = await _apiClient.GetAsync<MonthViewModel>($"api/month/{id}");
				if (month == null)
					return NotFound();

				return View(month);
			}
			catch (Exception ex)
			{
				TempData["Error"] = "Ошибка при загрузке договора: " + ex.Message;
				return RedirectToAction("Index");
			}
		}

		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> DownloadMonth(int id)
		{
			var token = _context.HttpContext?.Session.GetString("Token");
			if (string.IsNullOrEmpty(token))
				return RedirectToAction("Login", "Auth");

			try
			{
				var fileBytes = await _apiClient.GetFileAsync($"api/month/download-month/{id}");
				var fileName = $"Akt_{id}.pdf";

				return File(fileBytes, "application/pdf", fileName);
			}
			catch (Exception ex)
			{
				TempData["Error"] = "Ошибка при скачивании акта: " + ex.Message;
				return RedirectToAction("MonthView", new { id });
			}
		}
	}
}
