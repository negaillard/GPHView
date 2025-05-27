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

		public GphController(IGphLogic gphLogic)
		{
			_gphLogic = gphLogic;
		}

		[HttpGet]
		public IActionResult GetAll()
		{
			return Ok(_gphLogic.ReadList(null));
		}

		[HttpGet("{id}")]
		public IActionResult GetById(int id)
		{
			var gph = _gphLogic.ReadElement(new GphSearchModel { Id = id });
			return gph == null ? NotFound() : Ok(gph);
		}

		[HttpPost]
		public IActionResult Create([FromBody] GphBindingModel model)
		{
			Console.WriteLine(model);
			if (!_gphLogic.Create(model))
				return BadRequest("Ошибка при создании договора");

			return Ok("Договор создан");
		}

		[HttpPut]
		public IActionResult Update([FromBody] GphBindingModel model)
		{
			if (!_gphLogic.Update(model))
				return BadRequest("Ошибка при обновлении договора");

			return Ok("Договор обновлён");
		}

		[HttpDelete("{id}")]
		public IActionResult Delete(int id)
		{
			if (!_gphLogic.Delete(new GphBindingModel { Id = id }))
				return BadRequest("Ошибка при удалении договора");

			return Ok("Договор удалён");
		}

		[HttpGet("search")]
		public IActionResult Search(
			[FromQuery] int? id,
			[FromQuery] string? workerFullName,
			[FromQuery] string? subjectName,
			[FromQuery] bool? status,
			[FromQuery] int page = 1,
			[FromQuery] int pageSize = 20)
		{
			var result = _gphLogic.Search(new GphSearchModel
			{
				Id = id,
				WorkerName = workerFullName,
				SubjectName = subjectName,
				Status = status
			}, page, pageSize);

			return Ok(result);
		}

		[HttpGet("generate-pdf/{id}")]
		public IActionResult GeneratePdf(int id)
		{
			try
			{
				string tempPath = Path.GetTempFileName().Replace(".tmp", ".pdf");
				_gphLogic.GenerateContractPdf(id, tempPath);

				var fileBytes = System.IO.File.ReadAllBytes(tempPath);
				System.IO.File.Delete(tempPath); // Удалим после использования

				return File(fileBytes, "application/pdf", $"Договор_{id}.pdf");
			}
			catch (Exception ex)
			{
				return BadRequest("Не удалось сформировать договор");
			}
		}

		[HttpGet("download-contract/{id}")]
		public IActionResult DownloadContract(int id)
		{
			try
			{
				var data = _gphLogic.GetContractData(id); // собираем GphContractData
				var generator = new GphContractPdfGenerator();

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
				_logger.LogError(ex, "Ошибка при генерации PDF");
				return BadRequest("Не удалось сформировать договор");
			}
		}
	}
}
