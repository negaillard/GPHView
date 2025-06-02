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

		[HttpPost]
		public async Task<IActionResult> UpdateMonthHours(int id, int newHours, int gphId)
		{
			var token = _context.HttpContext?.Session.GetString("Token");
			if (string.IsNullOrEmpty(token))
				return RedirectToAction("Login", "Auth");

			try
			{
				var month = await _apiClient.GetAsync<MonthViewModel>($"api/month/{id}");
				if (month == null)
					return NotFound("Месяц не найден");

				var today = DateTime.Today;
				if (today < month.dateStart || today > month.dateFinish)
					return BadRequest("Изменение количества часов запрещено вне диапазона текущего месяца");

				var gph = await _apiClient.GetAsync<GphViewModel>($"api/gph/{gphId}");
				if (gph == null)
					return BadRequest("Ошибка получения договора");

				await _apiClient.PutAsync<object>("api/month", new MonthBindingModel
				{
					Id = month.Id,
					HoursNum = newHours,
					SalaryPerMonth = newHours * gph.SalaryPerHour,
					AktId = month.AktId,
					dateStart = month.dateStart,
					dateFinish = month.dateFinish
				});

				return Ok(new { salary = newHours * gph.SalaryPerHour });
			}
			catch (Exception ex)
			{
				return BadRequest($"Ошибка обновления: {ex.Message}");
			}
		}

		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> DownloadAkt(int gphid)
		{
			var token = _context.HttpContext?.Session.GetString("Token");
			if (string.IsNullOrEmpty(token))
				return RedirectToAction("Login", "Auth");

			try
			{
				var fileBytes = await _apiClient.GetFileAsync($"api/akt/download-akt/{gphid}");
				var fileName = $"Akt_{gphid}.pdf";

				return File(fileBytes, "application/pdf", fileName);
			}
			catch (Exception ex)
			{
				TempData["Error"] = "Ошибка при скачивании акта: " + ex.Message;
				return RedirectToAction(nameof(AktView), new { gphId = gphid });
			}
		}
	}
}
