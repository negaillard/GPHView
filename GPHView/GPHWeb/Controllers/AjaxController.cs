using Contracts.ViewModels;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace GPHWeb.Controllers
{
	public class AjaxController : Controller
	{
		private readonly APIClient _apiClient;

		public AjaxController(APIClient apiClient)
		{
			_apiClient = apiClient;
		}

		[HttpGet]
		public async Task<IActionResult> KafByFacId(int id)
		{
			var list = await _apiClient.GetAsync<List<KafViewModel>>($"api/kaf/byFacId/{id}");
			return Json(list);
		}

		[HttpGet]
		public async Task<IActionResult> NapByKafId(int id)
		{
			var list = await _apiClient.GetAsync<List<NapViewModel>>($"api/nap/byKafId/{id}");
			return Json(list);
		}

		[HttpGet]
		public async Task<IActionResult> SubjectsByNapId(int id)
		{
			var list = await _apiClient.GetAsync<List<SubjectViewModel>>($"api/subject/byNapId/{id}");
			return Json(list);
		}

		[HttpGet]
		public async Task<IActionResult> GroupsByNapId(int id)
		{
			var list = await _apiClient.GetAsync<List<GroupViewModel>>($"api/group/byNapId/{id}");
			return Json(list);
		}

		[HttpGet]
		public async Task<IActionResult> Workers(string term)
		{
			var data = await _apiClient.GetAsync<List<WorkerViewModel>>($"api/worker/search?Name={term}&Page=1&PageSize=10");
			return Json(data);
		}
	}
}
