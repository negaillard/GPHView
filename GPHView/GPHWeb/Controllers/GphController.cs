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
					  $"generalQuery={WebUtility.UrlEncode(search ?? "")}" +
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
				ViewBag.Error = "Ошибка при загрузке списка договоров: " + ex.Message;
				return View(new GphSearchResult());
			}
		}

		public async Task<IActionResult> GphCreate()
		{
			var token = _context.HttpContext?.Session.GetString("Token");
			if (string.IsNullOrEmpty(token))
				return RedirectToAction("Login", "Auth");

			try
			{
				var faculties = await _apiClient.GetAsync<List<FacViewModel>>("api/fac");
				ViewBag.Faculties = faculties;
			}
			catch (Exception ex)
			{
				TempData["Error"] = "Ошибка при загрузке факультетов: " + ex.Message;
				ViewBag.Faculties = new List<FacViewModel>();
			}

			return View(new GphCreateModel
			{
				DateStart = DateTime.Today,
				DateFinish = DateTime.Today
			});
		}

		[HttpPost]
		public async Task<IActionResult> GphCreate(GphCreateModel model)
		{
			var token = _context.HttpContext?.Session.GetString("Token");
			if (string.IsNullOrEmpty(token))
				return RedirectToAction("Login", "Auth");

			if (!ModelState.IsValid)
			{
				try
				{
					var faculties = await _apiClient.GetAsync<List<FacViewModel>>("api/fac");
					ViewBag.Faculties = faculties;
				}
				catch
				{
					ViewBag.Faculties = new List<FacViewModel>();
				}
				foreach (var state in ModelState)
				{
					foreach (var error in state.Value.Errors)
					{
						Console.WriteLine($"Field: {state.Key}, Error: {error.ErrorMessage}");
					}
				}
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
					LecHours = model.LecHours,
					LabHours = model.LabHours,
					PractHours = model.PractHours,
					KonsHours = model.KonsHours,
					ZachHours = model.ZachHours,
					ExamHours = model.ExamHours,
					SalaryPerHour = model.SalaryPerHour,
					Status = true,
					DateSign = DateTime.Now,
				};

				await _apiClient.PostAsync<string>("api/gph", binding);
				return RedirectToAction("Index");
			}
			catch (Exception ex)
			{
				ModelState.AddModelError("", "Ошибка при создании договора: " + ex.Message);
				try
				{
					ViewBag.Faculties = await _apiClient.GetAsync<List<FacViewModel>>("api/fac");
				}
				catch
				{
					ViewBag.Faculties = new List<FacViewModel>();
				}
				return View(model);
			}
		}

		[HttpGet]
		public async Task<IActionResult> GetKafs(int facId)
		{
			try
			{
				var kafs = await _apiClient.GetAsync<List<KafViewModel>>($"api/kaf/byFacId/{facId}");
				return Json(kafs);
			}
			catch
			{
				return Json(new List<KafViewModel>());
			}
		}

		[HttpGet]
		public async Task<IActionResult> GetNaps(int kafId)
		{
			var token = _context.HttpContext?.Session.GetString("Token");
			if (string.IsNullOrEmpty(token))
				return RedirectToAction("Login", "Auth");

			try
			{
				var naps = await _apiClient.GetAsync<List<NapViewModel>>($"api/nap/byKafId/{kafId}");
				return Json(naps);
			}
			catch
			{
				return Json(new List<NapViewModel>());
			}
		}

		[HttpGet]
		public async Task<IActionResult> GetSubjects(int napId)
		{
			var token = _context.HttpContext?.Session.GetString("Token");
			if (string.IsNullOrEmpty(token))
				return RedirectToAction("Login", "Auth");

			try
			{
				var subjects = await _apiClient.GetAsync<List<SubjectViewModel>>($"api/subject/byNapId/{napId}");
				return Json(subjects);
			}
			catch
			{
				return Json(new List<SubjectViewModel>());
			}
		}

		[HttpGet]
		public async Task<IActionResult> GetSubjectById(int id)
		{
			var token = _context.HttpContext?.Session.GetString("Token");
			if (string.IsNullOrEmpty(token))
				return Unauthorized();

			try
			{
				var subject = await _apiClient.GetAsync<SubjectViewModel>($"api/subject/{id}");
				return Json(subject);
			}
			catch
			{
				return Json(null);
			}
		}

		[HttpGet]
		public async Task<IActionResult> GetGroups(int napId)
		{
			var token = _context.HttpContext?.Session.GetString("Token");
			if (string.IsNullOrEmpty(token))
				return RedirectToAction("Login", "Auth");

			try
			{
				var groups = await _apiClient.GetAsync<List<GroupViewModel>>($"api/group/byNapId/{napId}");
				return Json(groups);
			}
			catch
			{
				return Json(new List<GroupViewModel>());
			}
		}

		[HttpGet]
		public async Task<IActionResult> Workers(string term)
		{
			var token = _context.HttpContext?.Session.GetString("Token");
			if (string.IsNullOrEmpty(token))
				return RedirectToAction("Login", "Auth");

			try
			{
				var data = await _apiClient.GetAsync<List<WorkerViewModel>>(
					$"api/worker/search?Name={term}&Page=1&PageSize=10");
				return Json(data);
			}
			catch
			{
				return Json(new List<WorkerViewModel>());
			}
		}

		[HttpGet]
		public async Task<IActionResult> SearchWorkers(string term)
		{
			var token = _context.HttpContext?.Session.GetString("Token");
			if (string.IsNullOrEmpty(token))
				return RedirectToAction("Login", "Auth");

			try
			{
				var data = await _apiClient.GetAsync<PaginatedResult<WorkerViewModel>>(
					$"api/worker/search?query={WebUtility.UrlEncode(term)}&Page=1&PageSize=10");

				var result = data.Items.Select(w => new { id = w.Id, text = w.Name });
				return Json(result);
			}
			catch
			{
				return Json(new List<object>());
			}
		}

		[HttpGet]
		public async Task<IActionResult> GphView(int id)
		{
			var token = _context.HttpContext?.Session.GetString("Token");
			if (string.IsNullOrEmpty(token))
				return RedirectToAction("Login", "Auth");

			try
			{
				var gph = await _apiClient.GetAsync<GphViewModel>($"api/gph/{id}");
				if (gph == null)
					return NotFound();

				var subject = await _apiClient.GetAsync<SubjectViewModel>($"api/subject/{gph.SubjectId}");
				var nap = await _apiClient.GetAsync<NapViewModel>($"api/nap/{subject.NapId}");
				var kaf = await _apiClient.GetAsync<KafViewModel>($"api/kaf/{nap.KafId}");
				var fac = await _apiClient.GetAsync<FacViewModel>($"api/fac/{kaf.FacId}");

				var model = new ContractViewModel
				{
					Id = gph.Id,
					FacName = fac.Name,
					KafName = kaf.Name,
					NapName = nap.Name,
					Hours = gph.LecHours,
					SalaryPerHour = gph.SalaryPerHour,
					SubjectName = gph.SubjectName,
					WorkerName = gph.WorkerName,
					DateStart = gph.DateStart,
					DateFinish = gph.DateFinish,
					Status = gph.Status,
					GroupNames = gph.GroupNames,
					DateSign = gph.DateSign,
				};

				return View(model);
			}
			catch (Exception ex)
			{
				TempData["Error"] = "Ошибка при загрузке договора: " + ex.Message;
				return RedirectToAction("Index");
			}
		}

		[HttpPost]
		public async Task<IActionResult> GphView(int id, bool Status)
		{
			var token = _context.HttpContext?.Session.GetString("Token");
			if (string.IsNullOrEmpty(token))
				return RedirectToAction("Login", "Auth");

			try
			{
				var contract = await _apiClient.GetAsync<GphViewModel>($"api/gph/{id}");
				if (contract == null)
					return NotFound();

				contract.Status = Status;

				await _apiClient.PutAsync<object>("api/gph", new GphBindingModel
				{
					Id = id,
					Status = contract.Status,
				});

				return RedirectToAction("GphView", new { id });
			}
			catch (Exception ex)
			{
				TempData["Error"] = "Ошибка при изменении статуса договора: " + ex.Message;
				return RedirectToAction("GphView", new { id });
			}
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
				return RedirectToAction("GphView", new { id });
			}
		}
	}

}
