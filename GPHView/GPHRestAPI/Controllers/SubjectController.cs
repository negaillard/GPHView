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
	public class SubjectController : ControllerBase
	{
		private readonly ISubjectLogic _subjectLogic;

		public SubjectController(ISubjectLogic subjectLogic)
		{
			_subjectLogic = subjectLogic;
		}
		[Authorize]
		[HttpGet]
		public IActionResult GetAll()
		{
			return Ok(_subjectLogic.ReadList(null));
		}
		[Authorize]
		[HttpGet("{id}")]
		public IActionResult GetById(int id)
		{
			var subject = _subjectLogic.ReadElement(new SubjectSearchModel { Id = id });
			return subject == null ? NotFound() : Ok(subject);
		}
		[Authorize]
		[HttpGet("ByNapId/{napid}")]
		public IActionResult ByNapId(int napid)
		{
			var subjects = _subjectLogic.ReadList(new SubjectSearchModel { NapId = napid });
			return Ok(subjects);
		}

		[HttpPost]
		[AuthorizeAdmin]
		public IActionResult Create([FromBody] SubjectBindingModel model)
		{
			if (!_subjectLogic.Create(model))
				return BadRequest("Ошибка при создании группы");

			return Ok("Группа создана");
		}

		[HttpPut]
		[AuthorizeAdmin]
		public IActionResult Update([FromBody] SubjectBindingModel model)
		{
			if (!_subjectLogic.Update(model))
				return BadRequest("Ошибка при обновлении группы");

			return Ok("Группа обновлена");
		}

		[HttpDelete("{id}")]
		[AuthorizeAdmin]
		public IActionResult Delete(int id)
		{
			if (!_subjectLogic.Delete(new SubjectBindingModel { Id = id }))
				return BadRequest("Ошибка при удалении группы");

			return Ok("Группа удалена");
		}
	}
}
