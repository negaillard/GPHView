using BusinessLogic;
using Contracts.BindingModels;
using Contracts.BusinessLogicContracts;
using Contracts.SearchModels;
using DatabaseImplement.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace GPHRestAPI.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class NapController : ControllerBase
	{
		private readonly INapLogic _napLogic;
		private readonly ILogger<NapController> _logger;

		public NapController(INapLogic directionLogic, ILogger<NapController> logger)
		{
			_napLogic = directionLogic;
			_logger = logger;
		}
		[Authorize]
		[HttpGet]
		public IActionResult GetAll()
		{
			_logger.LogInformation("Попытка получения списка направлений");
			return Ok(_napLogic.ReadList(null));
		}
		[Authorize]
		[HttpGet("{id}")]
		public IActionResult GetById(int id)
		{
			_logger.LogInformation($"Попытка получения направления по id{id}");
			var dir = _napLogic.ReadElement(new NapSearchModel { Id = id });
			if (dir == null)
			{
				_logger.LogWarning($"Направление по id{id} не найдено");
				return NotFound();
			}
			_logger.LogInformation($"Направление по id{id} найдено");
			return Ok(dir);
		}

		[Authorize]
		[HttpGet("ByKafId/{kafid}")]
		public IActionResult ByKafId(int kafid)
		{
			_logger.LogInformation($"Попытка получения списка направлений по id кафедры: {kafid}");
			var naps = _napLogic.ReadList(new NapSearchModel { KafId = kafid });
			return Ok(naps);
		}

		[HttpPost]
		[AuthorizeAdmin]
		public IActionResult Create([FromBody] NapBindingModel model)
		{
			try
			{
				_logger.LogInformation($"Попытка создания направления c id{model.Id}");
				if (!_napLogic.Create(model))
				{
					_logger.LogWarning($"Направление c id{model.Id} не было создано");
					return BadRequest("Ошибка при создании направления");
				}
				_logger.LogInformation($"Направление c id{model.Id} было создано");
				return Ok("Направление создано");
			}
			catch (Exception ex)
			{
				return BadRequest("Ошибка при создании направления" + ex.Message);
			}
		}

		[HttpPut]
		[AuthorizeAdmin]
		public IActionResult Update([FromBody] NapBindingModel model)
		{
			try
			{
				if (!_napLogic.Update(model))
				{
					_logger.LogWarning($"Направление c id{model.Id} не было обновлено");
					return BadRequest("Ошибка при обновлении направления");
				}
				_logger.LogInformation($"Напрвление c id{model.Id} было обновлено");
				return Ok("Направление обновлено");
			}
			catch (Exception ex)
			{
				return BadRequest("Ошибка при обновлении направления" + ex.Message);
			}
		}

		[HttpDelete("{id}")]
		[AuthorizeAdmin]
		public IActionResult Delete(int id)
		{
			if (!_napLogic.Delete(new NapBindingModel { Id = id }))
			{
				_logger.LogWarning($"Направление c id{id} не было удалено");
				return BadRequest("Ошибка при удалении направления");
			}
			_logger.LogInformation($"Направление c id{id} было удалено");
			return Ok("Направление удалено");
		}
	}
}
