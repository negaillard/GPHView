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

		public AktController(IAktLogic aktLogic)
		{
			_aktLogic = aktLogic;
		}

		[HttpGet]
		public IActionResult GetAll()
		{
			return Ok(_aktLogic.ReadList(null));
		}
		
		[HttpGet("{id}")]
		public IActionResult GetById(int id)
		{
			var akt = _aktLogic.ReadElement(new AktSearchModel { Id = id });
			return akt == null ? NotFound() : Ok(akt);
		}

		[HttpGet("byGph/{gphid}")]
		public IActionResult GetByGph(int gphid)
		{
			var akt = _aktLogic.ReadElement(new AktSearchModel { GphId = gphid });
			return akt == null ? NotFound() : Ok(akt);
		}

		[HttpPost]
		public IActionResult Create([FromBody] AktBindingModel model)
		{
			if (!_aktLogic.Create(model))
				return BadRequest("Ошибка при создании договора");

			return Ok("Договор создан");
		}

		//[HttpPut]
		//public IActionResult Update([FromBody] AktBindingModel model)
		//{
		//	if (!_aktLogic.Update(model))
		//		return BadRequest("Ошибка при обновлении договора");

		//	return Ok("Договор обновлён");
		//}

		[HttpDelete("{id}")]
		public IActionResult Delete(int id)
		{
			if (!_aktLogic.Delete(new AktBindingModel { Id = id }))
				return BadRequest("Ошибка при удалении договора");

			return Ok("Договор удалён");
		}

		[HttpGet("download-akt/{gphid}")]
		public IActionResult DownloadContract(int gphid)
		{
			try
			{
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
				return BadRequest("Не удалось сформировать акт");
			}
		}
	}
}
