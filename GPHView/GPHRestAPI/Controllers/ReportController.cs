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
		[Authorize]
		[HttpPost("byKaf")]
		public IActionResult DownloadKafReport([FromBody] FacSearchModel model)
		{
			try
			{
				var data = _reportLogic.GenerateKafReport(model);
				if (data == null)
					return NotFound("Нет данных для отчёта");

				return File(data, "application/pdf", $"Report_Kafs_{model.Id}.pdf");
			}
			catch (Exception ex)
			{
				return BadRequest("Ошибка при загрузке отчета" + ex.Message);
			}
		}
		[Authorize]
		[HttpPost("byNap")]
		public IActionResult DownloadNapReport([FromBody] KafSearchModel model)
		{
			try
			{
				var data = _reportLogic.GenerateNapReport(model);
				if (data == null)
					return NotFound("Нет данных для отчёта");

				return File(data, "application/pdf", $"Report_Naps_{model.Id}.pdf");
			}
			catch (Exception ex)
			{
				return BadRequest("Ошибка при загрузке отчета" + ex.Message);
			}
		}
		[Authorize]
		[HttpPost("byWorker")]
		public IActionResult DownloadWorkerReport([FromBody] WorkerReportSearchModel model)
		{
			try
			{
				var data = _reportLogic.GenerateWorkerReport(model);
				if (data == null)
					return NotFound("Нет данных для отчёта");

				return File(data, "application/pdf", $"Report_Worker_{model.WorkerName}.pdf");
			}
			catch (Exception ex)
			{
				return BadRequest("Ошибка при загрузке отчета" + ex.Message);
			}
		}
	}
}
