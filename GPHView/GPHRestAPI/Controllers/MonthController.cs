using BusinessLogic;
using BusinessLogic.Documents.Implements;
using Contracts.BindingModels;
using Contracts.BusinessLogicContracts;
using Contracts.SearchModels;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MigraDoc.Rendering;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace GPHRestAPI.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class MonthController : ControllerBase
	{
		private readonly IMonthLogic _monthLogic;
		private readonly ILogger<MonthController> _logger;

		public MonthController(IMonthLogic monthLogic, ILogger<MonthController> logger)
		{
			_monthLogic = monthLogic;
			_logger = logger;
		}

		[Authorize]
		[HttpGet]
		public IActionResult GetAll()
		{
			_logger.LogInformation("Попытка получения списка месяцев");
			return Ok(_monthLogic.ReadList(null));
		}

		[Authorize]
		[HttpGet("{id}")]
		public IActionResult GetById(int id)
		{
			_logger.LogInformation($"Попытка получения месяца по id{id}");
			var month = _monthLogic.ReadElement(new MonthSearchModel { Id = id });
			if(month == null ) {
				_logger.LogWarning($"Месяц по id{id} не найден");
				return NotFound(); 
			}
			_logger.LogInformation($"Месяц по id{id} найден");
			return Ok(month);
		}

		[Authorize]
		[HttpPost]
		public IActionResult Create([FromBody] MonthBindingModel model)
		{
			try
			{
				_logger.LogInformation($"Попытка создания месяц c id{model.Id}");
				if (!_monthLogic.Create(model))
				{
					_logger.LogWarning($"Месяц c id{model.Id} не был создан");
					return BadRequest("Ошибка при создании месяца");
				}
				_logger.LogInformation($"Месяц c id{model.Id} был создан");
				return Ok("Месяц создан");
			}
			catch (Exception ex)
			{
				return BadRequest("Ошибка при создании месяца" + ex.Message);
			}
		}

		[Authorize]
		[HttpPut]
		public IActionResult Update([FromBody] MonthBindingModel model)
		{
			try
			{
				var updated = _monthLogic.Update(model);
				if (!updated)
				{
					_logger.LogWarning($"Месяц c id{model.Id} не был обновлен");
					return StatusCode(500, "Обновление не удалось");
				}
				_logger.LogInformation($"Месяц c id{model.Id} был обновлен");
				return Ok("Месяц обновлён");
			}
			catch (Exception ex) {
				return BadRequest(ex.Message);
			}
		}

		[Authorize]
		[HttpDelete("{id}")]
		public IActionResult Delete(int id)
		{
			if (!_monthLogic.Delete(new MonthBindingModel { Id = id }))
			{

				_logger.LogWarning($"Месяц c id{id} не был удален");
				return BadRequest("Ошибка при удалении месяца");
			}
			_logger.LogInformation($"Месяц c id{id} был удален");
			return Ok("Месяц удалён");
		}

		[Authorize]
		[HttpGet("download-month/{id}")]
		public IActionResult DownloadContract(int id)
		{
			try
			{
				_logger.LogInformation($"Формирование акта, выгрузка документа по номеру: {id}");
				var data = _monthLogic.GetMonthData(id); 
				var generator = new MonthPdfGenerator();

				using var stream = new MemoryStream();
				var document = generator.CreateDocument(data);
				var renderer = new PdfDocumentRenderer(true) { Document = document };
				renderer.RenderDocument();
				renderer.PdfDocument.Save(stream, false);
				stream.Position = 0;

				string filename = $"Akt_{id}.pdf";
				return File(stream.ToArray(), "application/pdf", filename);
			}
			catch (Exception ex)
			{
				_logger.LogWarning($"Акт c id{id} не был сформирован");
				return BadRequest("Не удалось сформировать акт" + ex.Message);
			}
		}
	}
}
