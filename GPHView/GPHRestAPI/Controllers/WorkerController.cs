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
	public class WorkerController : ControllerBase
	{
		private readonly IWorkerLogic _workerLogic;
		private readonly ILogger<WorkerController> _logger;

		public WorkerController(IWorkerLogic workerLogic, ILogger<WorkerController> logger)
		{
			_workerLogic = workerLogic;
			_logger = logger;
		}
		[Authorize]
		[HttpGet]
		public IActionResult GetAll()
		{
			_logger.LogInformation("Попытка получения списка работников");
			return Ok(_workerLogic.ReadList(null));
		}
		[Authorize]
		[HttpGet("{id}")]
		public IActionResult GetById(int id)
		{
			_logger.LogInformation($"Попытка получения работника по id{id}");
			var worker = _workerLogic.ReadElement(new WorkerSearchModel { Id = id });
			if (worker == null)
			{
				_logger.LogWarning($"Работник по id{id} не найден");
				return NotFound();
			}
			_logger.LogInformation($"Работник по id{id} найден");
			return Ok(worker);
		}

		[Authorize]
		[HttpGet("getbyname")]
		public IActionResult GetByName([FromQuery] string name)
		{
			_logger.LogInformation($"Попытка получения работника по имени: {name}");
			var worker = _workerLogic.ReadElement(new WorkerSearchModel { Name = name });
			if (worker == null)
			{
				_logger.LogWarning($"Работник по имени{name} не найден");
				return NotFound();
			}
			_logger.LogInformation($"Работник по имени{name} найден");
			return Ok(worker);
		}

		[HttpPost]
		[AuthorizeAdmin]
		public IActionResult Create([FromBody] WorkerBindingModel model)
		{
			_logger.LogInformation($"Попытка создания работника c id{model.Id}");
			try
			{
				var created = _workerLogic.Create(model);
				if (!created)
				{
					_logger.LogWarning($"Работник c id{model.Id} не был создан");
					return BadRequest("Ошибка при создании работника");
				}
				_logger.LogInformation($"Работник c id{model.Id} был создан");
				return Ok("Работник создан");
			}
			catch (Exception ex)
			{
				return BadRequest(ex.Message);
			}
		}

		[HttpPut]
		[AuthorizeAdmin]
		public IActionResult Update([FromBody] WorkerBindingModel model)
		{

			try
			{
				var updated = _workerLogic.Update(model);
				if (!updated)
				{
					_logger.LogWarning($"Работник c id{model.Id} не был обновлен");
					return BadRequest("Ошибка при обновлении работника");
				}
				_logger.LogInformation($"Работник c id{model.Id} был обновлен");
				return Ok("Работник создан");
			}
			catch (Exception ex)
			{
				return BadRequest(ex.Message);
			}
		}

		[HttpDelete("{id}")]
		[AuthorizeAdmin]
		public IActionResult Delete(int id)
		{
			if (!_workerLogic.Delete(new WorkerBindingModel { Id = id }))
			{
				_logger.LogWarning($"Работник c id{id} не был удален");
				return BadRequest("Ошибка при удалении работника");
			}
			_logger.LogInformation($"Работник c id{id} был удален");
			return Ok("Работник удален");
		}
		[Authorize]
		[HttpGet("search")]
		public IActionResult Search([FromQuery] PageWorkerSearchModel model)
		{
			_logger.LogInformation($"Попытка поиска работника");
			return Ok(_workerLogic.Search(model));
		}
	}
}
