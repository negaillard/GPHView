using Contracts.BindingModels;
using Contracts.BusinessLogicContracts;
using Contracts.SearchModels;
using Contracts.ViewModels;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace GPHRestAPI.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class FacController : ControllerBase
	{
		private readonly IFacLogic _facLogic;
		private readonly ILogger<FacController> _logger;

		public FacController(IFacLogic facLogic, ILogger<FacController> logger)
		{
			_facLogic = facLogic;
			_logger = logger;
		}

		// Доступен всем
		[Authorize]
		[HttpGet]
		public IActionResult GetAll()
		{
			_logger.LogInformation("Тестовое логирование в Serilog");
			return Ok(_facLogic.ReadList(null));
		}

		// Доступен всем
		[Authorize]
		[HttpGet("{id}")]
		public IActionResult GetById(int id)
		{
			var faculty = _facLogic.ReadElement(new FacSearchModel { Id = id });
			return faculty == null ? NotFound() : Ok(faculty);
		}

		// Только для админа
		[HttpPost]
		[AuthorizeAdmin]
		public IActionResult Create([FromBody] FacBindingModel model)
		{
			if (!_facLogic.Create(model))
				return BadRequest("Ошибка при создании факультета");

			return Ok("Факультет успешно создан");
		}

		// Только для админа
		[HttpPut]
		[AuthorizeAdmin]
		public IActionResult Update([FromBody] FacBindingModel model)
		{
			if (!_facLogic.Update(model))
				return BadRequest("Ошибка при обновлении факультета");

			return Ok("Факультет успешно обновлён");
		}

		// Только для админа
		[HttpDelete("{id}")]
		[AuthorizeAdmin]
		public IActionResult Delete(int id)
		{
			if (!_facLogic.Delete(new FacBindingModel { Id = id }))
				return BadRequest("Ошибка при удалении факультета");

			return Ok("Факультет успешно удалён");
		}
	}
}
