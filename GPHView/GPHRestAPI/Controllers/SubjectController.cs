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
	public class SubjectController : ControllerBase
	{
		private readonly ISubjectLogic _subjectLogic;
		private readonly ILogger<SubjectController> _logger;

		public SubjectController(ISubjectLogic subjectLogic, ILogger<SubjectController> logger)
		{
			_subjectLogic = subjectLogic;
			_logger = logger;
		}
		[Authorize]
		[HttpGet]
		public IActionResult GetAll()
		{
			_logger.LogInformation("Попытка получения списка предметов");
			return Ok(_subjectLogic.ReadList(null));
		}

		[Authorize]
		[HttpGet("{id}")]
		public IActionResult GetById(int id)
		{
			_logger.LogInformation($"Попытка получения предмета по id{id}");
			var subject = _subjectLogic.ReadElement(new SubjectSearchModel { Id = id });
			if (subject == null)
			{
				_logger.LogWarning($"Предмет по id{id} не найден");
				return NotFound();
			}
			_logger.LogInformation($"Предмет по id{id} найден");
			return Ok(subject);
		}
		[Authorize]
		[HttpGet("ByNapId/{napid}")]
		public IActionResult ByNapId(int napid)
		{
			_logger.LogInformation($"Попытка получения списка предметов по id направления: {napid}");
			var subjects = _subjectLogic.ReadList(new SubjectSearchModel { NapId = napid });
			return Ok(subjects);
		}

		[HttpPost]
		[AuthorizeAdmin]
		public IActionResult Create([FromBody] SubjectBindingModel model)
		{
			try
			{
				_logger.LogInformation($"Попытка создания предмета c id{model.Id}");
				if (!_subjectLogic.Create(model))
				{
					_logger.LogWarning($"Предмет c id{model.Id} не был создан");
					return BadRequest("Ошибка при создании предмета");
				}
				_logger.LogInformation($"Предмет c id{model.Id} был создан");
				return Ok("Предмет создан");
			}
			catch (Exception ex)
			{
				return BadRequest("Ошибка при создании предмета" + ex.Message);
			}
		}

		[HttpPut]
		[AuthorizeAdmin]
		public IActionResult Update([FromBody] SubjectBindingModel model)
		{
			try
			{
				if (!_subjectLogic.Update(model))
				{
					_logger.LogWarning($"Предмет c id{model.Id} не был обновлен");
					return BadRequest("Ошибка при обновлении предмета");
				}
				_logger.LogInformation($"Предмет c id{model.Id} был обновлен");
				return Ok("Предмет обновлен");
			}
			catch (Exception ex)
			{
				return BadRequest("Ошибка при обновлении предмета" + ex.Message);
			}
		}

		[HttpDelete("{id}")]
		[AuthorizeAdmin]
		public IActionResult Delete(int id)
		{
			if (!_subjectLogic.Delete(new SubjectBindingModel { Id = id }))
			{
				_logger.LogWarning($"Предмет c id{id} не был удален");
				return BadRequest("Ошибка при удалении предмета");
			}
			_logger.LogInformation($"Предмет c id{id} был удален");
			return Ok("Предмет удален");
		}
	}
}
