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
	public class GroupController : ControllerBase
	{
		private readonly IGroupLogic _groupLogic;
		private readonly ILogger<GroupController> _logger;
		public GroupController(IGroupLogic groupLogic, ILogger<GroupController> logger)
		{
			_groupLogic = groupLogic;
			_logger = logger;
		}
		[Authorize]
		[HttpGet]
		public IActionResult GetAll()
		{
			_logger.LogInformation("Попытка получения списка групп");
			return Ok(_groupLogic.ReadList(null));
		}
		[Authorize]
		[HttpGet("{id}")]
		public IActionResult GetById(int id)
		{
			_logger.LogInformation($"Попытка получения группы по id{id}");
			var group = _groupLogic.ReadElement(new GroupSearchModel { Id = id });
			if (group == null)
			{
				_logger.LogWarning($"Группа по id{id} не найдена");
				return NotFound();
			}
			_logger.LogInformation($"Группа по id{id} найдена");
			return Ok(group);
		}
		[Authorize]
		[HttpGet("ByNapId/{napid}")]
		public IActionResult ByNapId(int napid)
		{
			_logger.LogInformation($"Попытка получения списка групп по id направления: {napid}");
			var groups = _groupLogic.ReadList(new GroupSearchModel { NapId = napid });
			return Ok(groups);
		}

		[HttpPost]
		[AuthorizeAdmin]
		public IActionResult Create([FromBody] GroupBindingModel model)
		{
			try
			{
				_logger.LogInformation($"Попытка создания группы c id{model.Id}");
				if (!_groupLogic.Create(model))
				{
					_logger.LogWarning($"Группа c id{model.Id} не была создана");
					return BadRequest("Ошибка при создании группы");
				}
				_logger.LogInformation($"Группа c id{model.Id} была создана");
				return Ok("Группа создана");
			}
			catch (Exception ex)
			{
				return BadRequest("Ошибка при создании группы" + ex.Message);
			}
		}

		[HttpPut]
		[AuthorizeAdmin]
		public IActionResult Update([FromBody] GroupBindingModel model)
		{
			try
			{
				if (!_groupLogic.Update(model))
				{
					_logger.LogWarning($"Группа c id{model.Id} не была обновлена");
					return BadRequest("Ошибка при обновлении группы");
				}
				_logger.LogInformation($"Группа c id{model.Id} был обновлена");
				return Ok("Группа обновлена");
			}
			catch (Exception ex)
			{
				return BadRequest("Ошибка при обновлении группы" + ex.Message);
			}
		}

		[HttpDelete("{id}")]
		[AuthorizeAdmin]
		public IActionResult Delete(int id)
		{
			if (!_groupLogic.Delete(new GroupBindingModel { Id = id }))
			{
				_logger.LogWarning($"Группа c id{id} не была удалена");
				return BadRequest("Ошибка при удалении группы");
			}
			_logger.LogInformation($"Группа c id{id} была удалена");
			return Ok("Группа удалена");
		}
	}
}
