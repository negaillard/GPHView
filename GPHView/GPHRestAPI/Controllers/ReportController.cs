using Contracts.BusinessLogicContracts;
using Contracts.SearchModels;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace GPHRestAPI.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class ReportController : ControllerBase
	{
		private readonly IReportLogic _reportLogic;

		public ReportController(IReportLogic reportLogic)
		{
			_reportLogic = reportLogic;
		}

		[HttpGet("byKaf/{facId}")]
		public IActionResult DownloadKafedraReport(int facId)
		{
			var data = _reportLogic.GenerateKafReport(new FacSearchModel { Id = facId });
			if (data == null)
				return NotFound("Нет данных для отчёта");

			return File(data, "application/pdf", $"Report_Fac_{facId}.pdf");
		}

		[HttpGet("byNap/{facId}/{kafId}")]
		public IActionResult DownloadNapReport(int facId, int kafId)
		{
			var data = _reportLogic.GenerateNapReport(new KafSearchModel { Id = kafId });
			if (data == null)
				return NotFound("Нет данных");

			return File(data, "application/pdf", $"Report_{facId}_{kafId}.pdf");
		}
	}
}
