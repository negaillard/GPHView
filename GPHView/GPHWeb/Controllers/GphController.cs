using Contracts.BindingModels;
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
				result.CurrentPage = page;
				return View(result);
			}
			catch (Exception ex)
			{
				ViewBag.Error = ex.Message;
				return View(new GphSearchResult());
			}
		}

		public async Task<IActionResult> GphCreate()
		{
			var token = _context.HttpContext?.Session.GetString("Token");
			if (string.IsNullOrEmpty(token))
				return RedirectToAction("Login", "Auth");

			var faculties = await _apiClient.GetAsync<List<FacViewModel>>("api/fac");
			ViewBag.Faculties = faculties;
			var model = new GphCreateModel
			{
				DateStart = DateTime.Today,
				DateFinish = DateTime.Today
			};

			return View(model); // пустая форма
		}

		[HttpPost]
		public async Task<IActionResult> GphCreate(GphCreateModel model)
		{
			var token = _context.HttpContext?.Session.GetString("Token");
			if (string.IsNullOrEmpty(token))
				return RedirectToAction("Login", "Auth");

			if (!ModelState.IsValid)
			{
				var faculties = await _apiClient.GetAsync<List<FacViewModel>>("api/fac");
				ViewBag.Faculties = faculties;
				return View(model);
			}

			try
			{
				var binding = new GphBindingModel
				{
					WorkerId = model.WorkerId,
					SubjectId = model.SubjectId,
					GroupIds = model.GroupIds,
					DateStart = model.DateStart,
					DateFinish = model.DateFinish,
					Hours = model.Hours,
					SalaryPerHour = model.SalaryPerHour,
					Status = true
				};

				await _apiClient.PostAsync<string>("api/gph", binding);
				return RedirectToAction("Index");
			}
			catch (Exception ex)
			{
				ModelState.AddModelError("", ex.Message);
				var faculties = await _apiClient.GetAsync<List<FacViewModel>>("api/fac");
				ViewBag.Faculties = faculties;
				return View(model);
			}
		}

		[HttpGet]
		public async Task<IActionResult> GetKafs(int facId)
		{
			var kafs = await _apiClient.GetAsync<List<KafViewModel>>($"api/kaf/byFacId/{facId}");
			return Json(kafs);
		}

		[HttpGet]
		public async Task<IActionResult> GetNaps(int kafId)
		{
			var token = _context.HttpContext?.Session.GetString("Token");
			if (string.IsNullOrEmpty(token))
				return RedirectToAction("Login", "Auth");

			var naps = await _apiClient.GetAsync<List<NapViewModel>>($"api/nap/byKafId/{kafId}");
			return Json(naps);
		}

		[HttpGet]
		public async Task<IActionResult> GetSubjects(int napId)
		{
			var token = _context.HttpContext?.Session.GetString("Token");
			if (string.IsNullOrEmpty(token))
				return RedirectToAction("Login", "Auth");

			var subjects = await _apiClient.GetAsync<List<SubjectViewModel>>($"api/subject/byNapId/{napId}");
			return Json(subjects);
		}

		[HttpGet]
		public async Task<IActionResult> GetGroups(int napId)
		{
			var token = _context.HttpContext?.Session.GetString("Token");
			if (string.IsNullOrEmpty(token))
				return RedirectToAction("Login", "Auth");

			var groups = await _apiClient.GetAsync<List<GroupViewModel>>($"api/group/byNapId/{napId}");
			return Json(groups);
		}

		[HttpGet]
		public async Task<IActionResult> Workers(string term)
		{
			var token = _context.HttpContext?.Session.GetString("Token");
			if (string.IsNullOrEmpty(token))
				return RedirectToAction("Login", "Auth");

			var data = await _apiClient.GetAsync<List<WorkerViewModel>>($"api/worker/search?Name={term}&Page=1&PageSize=10");
			return Json(data);
		}

		[HttpGet]
		public async Task<IActionResult> SearchWorkers(string term)
		{
			var token = _context.HttpContext?.Session.GetString("Token");
			if (string.IsNullOrEmpty(token))
				return RedirectToAction("Login", "Auth");

			var data = await _apiClient.GetAsync<PaginatedResult<WorkerViewModel>>(
				$"api/worker/search?query={WebUtility.UrlEncode(term)}&Page=1&PageSize=10");

			var result = data.Items.Select(w => new
			{
				id = w.Id,
				text = w.Name
			});

			return Json(result);
		}

		[HttpGet]
		public async Task<IActionResult> GphView(int id)
		{
			var token = _context.HttpContext?.Session.GetString("Token");
			if (string.IsNullOrEmpty(token))
				return RedirectToAction("Login", "Auth");

			// Загрузить данные договора по id из базы или API
			var gph = await _apiClient.GetAsync<GphViewModel>($"api/gph/{id}");
			var subject = await _apiClient.GetAsync<SubjectViewModel>($"api/subject/{gph.SubjectId}");
			var nap = await _apiClient.GetAsync<NapViewModel>($"api/nap/{subject.NapId}");
			var kaf = await _apiClient.GetAsync<KafViewModel>($"api/kaf/{nap.KafId}");
			var fac = await _apiClient.GetAsync<FacViewModel>($"api/fac/{kaf.FacId}");

			if (gph == null)
				return NotFound();

			// Подготовить модель для представления (ViewModel), например GphViewModel
			var model = new ContractViewModel
			{
				Id = gph.Id,
				FacName = fac.Name,
				KafName = kaf.Name,
				NapName = nap.Name,
				Hours = gph.Hours,
				SalaryPerHour = gph.SalaryPerHour,

				SubjectName= gph.SubjectName,
				WorkerName =gph.WorkerName,

				DateStart = gph.DateStart,
				DateFinish = gph.DateFinish,
				Status = gph.Status,
				GroupNames = gph.GroupNames,
			};

			return View(model); // Вернуть форму с заблокированными полями
		}

		[HttpPost]
		public async Task<IActionResult> GphView(int id, bool Status)
		{
			var token = _context.HttpContext?.Session.GetString("Token");
			if (string.IsNullOrEmpty(token))
				return RedirectToAction("Login", "Auth");

			// Получаем договор по id (пример, зависит от твоей реализации)
			var contract = await _apiClient.GetAsync<GphViewModel>($"api/gph/{id}");
			if (contract == null)
			{
				return NotFound();
			}

			// Обновляем статус (например, 1 = активен, 0 = неактивен)
			contract.Status = Status ? true : false;

			// Сохраняем изменения
			await _apiClient.PutAsync<object>("api/gph", new GphBindingModel
			{
				Id = id,
				Status = contract.Status,
			});

			// Перенаправляем на страницу просмотра договора
			return RedirectToAction("GphView", new { id });
		}

		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> DownloadContract(int id)
		{
			var token = _context.HttpContext?.Session.GetString("Token");
			if (string.IsNullOrEmpty(token))
				return RedirectToAction("Login", "Auth");

			try
			{
				var fileBytes = await _apiClient.GetFileAsync($"api/gph/download-contract/{id}");
				var fileName = $"GPH_Contract_{id}.pdf";

				return File(fileBytes, "application/pdf", fileName);
			}
			catch (Exception ex)
			{
				TempData["Error"] = "Ошибка при скачивании договора: " + ex.Message;
				return RedirectToAction("View", new { id });
			}
		}
	}
}
