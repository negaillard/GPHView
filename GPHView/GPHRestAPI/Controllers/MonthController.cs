using Contracts.BindingModels;
using Contracts.BusinessLogicContracts;
using Contracts.SearchModels;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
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
	}
}
