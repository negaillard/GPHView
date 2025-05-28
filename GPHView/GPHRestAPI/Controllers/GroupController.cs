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

		public GroupController(IGroupLogic groupLogic)
		{
			_groupLogic = groupLogic;
		}
		[Authorize]
		[HttpGet]
		public IActionResult GetAll()
		{
			return Ok(_groupLogic.ReadList(null));
		}
		[Authorize]
		[HttpGet("{id}")]
		public IActionResult GetById(int id)
		{
			var group = _groupLogic.ReadElement(new GroupSearchModel { Id = id });
			return group == null ? NotFound() : Ok(group);
		}
		[Authorize]
		[HttpGet("ByNapId/{napid}")]
		public IActionResult ByNapId(int napid)
		{
			var groups = _groupLogic.ReadList(new GroupSearchModel { NapId = napid });
			return Ok(groups);
		}

		[HttpPost]
		[AuthorizeAdmin]
		public IActionResult Create([FromBody] GroupBindingModel model)
		{
			if (!_groupLogic.Create(model))
				return BadRequest("Ошибка при создании группы");

			return Ok("Группа создана");
		}

		[HttpPut]
		[AuthorizeAdmin]
		public IActionResult Update([FromBody] GroupBindingModel model)
		{
			if (!_groupLogic.Update(model))
				return BadRequest("Ошибка при обновлении группы");

			return Ok("Группа обновлена");
		}

		[HttpDelete("{id}")]
		[AuthorizeAdmin]
		public IActionResult Delete(int id)
		{
			if (!_groupLogic.Delete(new GroupBindingModel { Id = id }))
				return BadRequest("Ошибка при удалении группы");

			return Ok("Группа удалена");
		}
	}
}
