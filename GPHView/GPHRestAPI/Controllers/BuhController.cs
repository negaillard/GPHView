using BusinessLogic;
using Contracts.BindingModels;
using Contracts.BusinessLogicContracts;
using Contracts.SearchModels;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace GPHRestAPI.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class BuhController : ControllerBase
	{
		private readonly IBuhLogic _buhLogic;
		private readonly ILogger<BuhController> _logger;

		public BuhController(IBuhLogic buhLogic, ILogger<BuhController> logger)
		{
			_buhLogic = buhLogic;
			_logger = logger;
		}

		// 🔒 Только для админа
		[HttpGet]
		[AuthorizeAdmin]
		public IActionResult GetAll()
		{
			_logger.LogInformation("Попытка получения списка бухгалтеров");
			return Ok(_buhLogic.ReadList(null));
		}

		// 🔒 Только для админа
		[HttpGet("{id}")]
		[AuthorizeAdmin]
		public IActionResult GetById(int id)
		{
			_logger.LogInformation($"Попытка получения бухгалтера по id{id}");
			var buh = _buhLogic.ReadElement(new BuhSearchModel { Id = id });
			if (buh == null)
			{
				_logger.LogWarning($"Бухгалтер по id{id} не найден");
				return NotFound();
			}
			_logger.LogInformation($"Бухгалтер по id{id} найден");
			return Ok(buh);
		}

		// 🔒 Только для админа
		[AuthorizeAdmin]
		[HttpPost]
		public IActionResult Create([FromBody] BuhBindingModel model)
		{
			try
			{
				_logger.LogInformation($"Попытка создания бухгалтера c id{model.Id}");
				if (!_buhLogic.Create(model))
				{
					_logger.LogWarning($"Бухгалтер c id{model.Id} не был создан");
					return BadRequest("Ошибка при создании бухгалтера");
				}
				_logger.LogInformation($"Бухгалтер c id{model.Id} был создан");
				return Ok("Клиент успешно создан");
			}
			catch (Exception ex)
			{
				return BadRequest("Ошибка при создании бухгатера" + ex.Message);
			}
		}

		// 🔒 Только для админа
		[HttpPut]
		[AuthorizeAdmin]
		public IActionResult Update([FromBody] BuhBindingModel model)
		{
			try
			{
				if (!_buhLogic.Update(model))
				{
					_logger.LogWarning($"Бухгалтер c id{model.Id} не был обновлен");
					return BadRequest("Ошибка при обновлении бухгалтер");
				}
				_logger.LogInformation($"Бухгалтер c id{model.Id} был обновлен");
				return Ok("Бухгалтер обновлён");
			}
			catch (Exception ex)
			{
				return BadRequest("Ошибка при обновлении бухгалтера" + ex.Message);
			}
		}

		// 🔒 Только для админа
		[HttpDelete("{id}")]
		[AuthorizeAdmin]
		public IActionResult Delete(int id)
		{
			if (!_buhLogic.Delete(new BuhBindingModel { Id = id }))
			{
				_logger.LogWarning($"Бухгалтер c id{id} не был удален");
				return BadRequest("Ошибка при удалении бухгалтер");
			}
			_logger.LogInformation($"Бухгалтер c id{id} был удален");
			return Ok("Бухгалтер удалён");
		}

		[AuthorizeAdmin]
		[HttpGet("search")]
		public IActionResult Search([FromQuery] PageWorkerSearchModel model)
		{
			_logger.LogInformation($"Попытка поиска бухгалтера");
			return Ok(_buhLogic.Search(model));
		}
	}
}
