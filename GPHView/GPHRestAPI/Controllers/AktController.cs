using BusinessLogic;
using BusinessLogic.Documents.Implements;
using Contracts.BindingModels;
using Contracts.BusinessLogicContracts;
using Contracts.SearchModels;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MigraDoc.Rendering;

namespace GPHRestAPI.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class AktController : ControllerBase
	{
		private readonly IAktLogic _aktLogic;
		private readonly ILogger<AktController> _logger;

		public AktController(IAktLogic aktLogic, ILogger<AktController> logger)
		{
			_aktLogic = aktLogic;
			_logger = logger;
		}

		[Authorize]
		[HttpGet]
		public IActionResult GetAll()
		{
			try
			{
				_logger.LogInformation("Попытка получения списка актов");
				return Ok(_aktLogic.ReadList(null));
			}
			catch (Exception ex)
			{
				return BadRequest("Ошибка при получении списка актов" + ex.Message);
			}
		}

		[Authorize]
		[HttpGet("{id}")]
		public IActionResult GetById(int id)
		{
			_logger.LogInformation($"Попытка получения акта по id{id}");
			var akt = _aktLogic.ReadElement(new AktSearchModel { Id = id });
			if (akt == null) {
				_logger.LogWarning($"Акт по id{id} не найден");
				return NotFound();
			}
			_logger.LogInformation($"Акт по id{id} найден");
			return Ok(akt);	
		}

		[Authorize]
		[HttpGet("byGph/{gphid}")]
		public IActionResult GetByGph(int gphid)
		{
			_logger.LogInformation($"Попытка получения акта  по id договора : {gphid}");
			var akt = _aktLogic.ReadElement(new AktSearchModel { GphId = gphid });
			if (akt == null) {
				_logger.LogWarning($"Акт по id договора: {gphid} не найден");
				return NotFound(); 
			}
			_logger.LogInformation($"Акт по id договора: {gphid} найден");
			return Ok(akt);
		}

		[Authorize]
		[HttpPost]
		public IActionResult Create([FromBody] AktBindingModel model)
		{
			try
			{
				_logger.LogInformation($"Попытка создания акта c id{model.Id} по договору {model.GphId}");
				if (!_aktLogic.Create(model))
				{
					_logger.LogWarning($"Акт c id{model.Id} по договору {model.GphId} не был создан");
					return BadRequest("Ошибка при создании акта");
				}
				_logger.LogInformation($"Акт c id{model.Id} по договору {model.GphId} был создан");
				return Ok("Акт создан");
			}
			catch (Exception ex)
			{
				return BadRequest("Ошибка при создании акта" + ex.Message);
			}
		}

		[Authorize]
		[HttpDelete("{id}")]
		public IActionResult Delete(int id)
		{
			if (!_aktLogic.Delete(new AktBindingModel { Id = id }))
			{
				_logger.LogWarning($"Акт c id{id} не был удален");
				return BadRequest("Ошибка при удалении акта");
			}
			_logger.LogInformation($"Акт c id{id} был удален");
			return Ok("Акт удалён");
		}

		[Authorize]
		[HttpGet("download-akt/{gphid}")]
		public IActionResult DownloadContract(int gphid)
		{
			try
			{
				_logger.LogInformation($"Формирование акта, выгрузка документа по номеру договора: {gphid}");
				var data = _aktLogic.GetAktContractData(gphid); // собираем AktContractData
				var generator = new AktPdfGenerator();

				using var stream = new MemoryStream();
				var document = generator.CreateDocument(data);
				var renderer = new PdfDocumentRenderer(true) { Document = document };
				renderer.RenderDocument();
				renderer.PdfDocument.Save(stream, false);
				stream.Position = 0;

				string filename = $"Akt_Contract_{gphid}.pdf";
				return File(stream.ToArray(), "application/pdf", filename);
			}
			catch (Exception ex)
			{
				_logger.LogWarning($"Акт по договору id{gphid} не был сформирован");
				return BadRequest("Не удалось сформировать акт" + ex.Message);
			}
		}
	}
}
