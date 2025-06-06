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
	public class GphController : ControllerBase
	{
		private readonly IGphLogic _gphLogic;
		private readonly ILogger<GphController> _logger;
		public GphController(IGphLogic gphLogic, ILogger<GphController> logger)
		{
			_gphLogic = gphLogic;
			_logger = logger;
		}

		[Authorize]
		[HttpGet]
		public IActionResult GetAll()
		{
			_logger.LogInformation("Попытка получения списка договоров");
			return Ok(_gphLogic.ReadList(null));
		}

		[Authorize]
		[HttpGet("{id}")]
		public IActionResult GetById(int id)
		{
			try
			{
				_logger.LogInformation($"Попытка получения договора по id{id}");
				var gph = _gphLogic.ReadElement(new GphSearchModel { Id = id });
				if (gph == null)
				{
					_logger.LogWarning($"Договор по id{id} не найден");
					return NotFound();
				}
				_logger.LogInformation($"Договор по id{id} найден");
				return Ok(gph);
			}
			catch (Exception ex)
			{
				return BadRequest("Ошибка получения договора" + ex.Message);
			}

		}

		[Authorize]
		[HttpPost]
		public IActionResult Create([FromBody] GphBindingModel model)
		{
			try
			{
				_logger.LogInformation($"Попытка создания Договора c id{model.Id}");
				Console.WriteLine(model);
				if (!_gphLogic.Create(model))
				{
					_logger.LogWarning($"Договор c id{model.Id} не был создан");
					return BadRequest("Ошибка при создании договора");
				}
				_logger.LogInformation($"Договор c id{model.Id} был создан");
				return Ok("Договор создан");
			}
			catch (Exception ex)
			{
				return BadRequest("Ошибка при создании договора" + ex.Message);
			}
		}

		[Authorize]
		[HttpPut]
		public IActionResult Update([FromBody] GphBindingModel model)
		{
			try
			{
				if (!_gphLogic.Update(model))
				{
					_logger.LogWarning($"Договор c id{model.Id} не был обновлен");
					return BadRequest("Ошибка при обновлении договора");
				}
				_logger.LogInformation($"Договор c id{model.Id} был обновлен");
				return Ok("Договор обновлён");
			}
			catch (Exception ex)
			{
				return BadRequest("Ошибка при обновлении  договора" + ex.Message);
			}
		}
		[Authorize]
		[HttpDelete("{id}")]
		public IActionResult Delete(int id)
		{
			try
			{
							
			if (!_gphLogic.Delete(new GphBindingModel { Id = id }))
			{
				_logger.LogWarning($"Договор c id{id} не был удален");
				return BadRequest("Ошибка при удалении договора");
			}
			_logger.LogInformation($"Договор	 c id{id} был удален");
			return Ok("Договор удалён");
			}
			catch (Exception ex)
			{
				return BadRequest("Ошибка при удалении договора" + ex.Message);
			}
		}

		[Authorize]
		[HttpGet("search")]
		public IActionResult Search(
			[FromQuery] int? id,
			[FromQuery] string? generalQuery,
			[FromQuery] bool? status,
			[FromQuery] int page = 1,
			[FromQuery] int pageSize = 20)
		{
			_logger.LogInformation($"Поиск по договорам");
			var result = _gphLogic.Search(new GphSearchModel
			{
				Id = id,
				GeneralQuery = generalQuery,
				Status = status
			}, page, pageSize);

			return Ok(result);
		}

		[Authorize]
		[HttpGet("download-contract/{id}")]
		public IActionResult DownloadContract(int id)
		{
			try
			{
				_logger.LogInformation($"Формирование договора, выгрузка документа по номеру: {id}");
				var data = _gphLogic.GetContractData(id); // собираем GphContractData
				var generator = new NewGphPdfGenerator();

				using var stream = new MemoryStream();
				var document = generator.CreateDocument(data);
				var renderer = new PdfDocumentRenderer(true) { Document = document };
				renderer.RenderDocument();
				renderer.PdfDocument.Save(stream, false);
				stream.Position = 0;

				string filename = $"GPH_Contract_{id}.pdf";
				return File(stream.ToArray(), "application/pdf", filename);
			}
			catch (Exception ex)
			{
				_logger.LogWarning($"Договор c id{id} не был сформирован");
				return BadRequest("Не удалось сформировать договор" + ex.Message);
			}
		}
	}
}
