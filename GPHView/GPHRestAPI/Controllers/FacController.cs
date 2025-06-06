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
			_logger.LogInformation("Попытка получения списка факультетов");
			return Ok(_facLogic.ReadList(null));
		}

		// Доступен всем
		[Authorize]
		[HttpGet("{id}")]
		public IActionResult GetById(int id)
		{
			_logger.LogInformation($"Попытка получения факультета по id{id}");
			var faculty = _facLogic.ReadElement(new FacSearchModel { Id = id });
			if (faculty == null) {
				_logger.LogWarning($"Факультет по id{id} не найден");
				return NotFound();
			}
			_logger.LogInformation($"Факультет по id{id} найден");
			return Ok(faculty);
		}

		// Только для админа
		[HttpPost]
		[AuthorizeAdmin]
		public IActionResult Create([FromBody] FacBindingModel model)
		{
			try
			{
				_logger.LogInformation($"Попытка создания факультета c id{model.Id}");
				if (!_facLogic.Create(model))
				{
					_logger.LogWarning($"Факультет c id{model.Id} не был создан");
					return BadRequest("Ошибка при создании факультета");
				}
				_logger.LogInformation($"Факультет c id{model.Id} был создан");
				return Ok("Факультет успешно создан");
			}
			catch (Exception ex)
			{
				return BadRequest("Ошибка при создании факультета" + ex.Message);
			}
		}

		// Только для админа
		[HttpPut]
		[AuthorizeAdmin]
		public IActionResult Update([FromBody] FacBindingModel model)
		{
			try
			{
				if (!_facLogic.Update(model))
				{
					_logger.LogWarning($"Факультет c id{model.Id} не был обновлен");
					return BadRequest("Ошибка при обновлении факультета");
				}
				_logger.LogInformation($"Факультет c id{model.Id} был обновлен");
				return Ok("Факультет успешно обновлён");
			}
			catch (Exception ex)
			{
				return BadRequest("Ошибка при обновлении факультета" + ex.Message);
			}
		}

		// Только для админа
		[HttpDelete("{id}")]
		[AuthorizeAdmin]
		public IActionResult Delete(int id)
		{
			if (!_facLogic.Delete(new FacBindingModel { Id = id }))
			{
				_logger.LogWarning($"Факультет c id{id} не был удален");
				return BadRequest("Ошибка при удалении факультета");
			}
			_logger.LogInformation($"Факультет c id{id} был удален");
			return Ok("Факультет успешно удалён");
		}
	}
}
