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
	public class NapController : ControllerBase
	{
		private readonly INapLogic _napLogic;

		public NapController(INapLogic directionLogic)
		{
			_napLogic = directionLogic;
		}
		[Authorize]
		[HttpGet]
		public IActionResult GetAll()
		{
			return Ok(_napLogic.ReadList(null));
		}
		[Authorize]
		[HttpGet("{id}")]
		public IActionResult GetById(int id)
		{
			var dir = _napLogic.ReadElement(new NapSearchModel { Id = id });
			return dir == null ? NotFound() : Ok(dir);
		}
		[Authorize]
		[HttpGet("ByKafId/{kafid}")]
		public IActionResult ByKafId(int kafid)
		{
			var naps = _napLogic.ReadList(new NapSearchModel { KafId = kafid });
			return Ok(naps);
		}

		[HttpPost]
		[AuthorizeAdmin]
		public IActionResult Create([FromBody] NapBindingModel model)
		{
			if (!_napLogic.Create(model))
				return BadRequest("Ошибка при создании направления");

			return Ok("Направление создано");
		}

		[HttpPut]
		[AuthorizeAdmin]
		public IActionResult Update([FromBody] NapBindingModel model)
		{
			if (!_napLogic.Update(model))
				return BadRequest("Ошибка при обновлении направления");

			return Ok("Направление обновлено");
		}

		[HttpDelete("{id}")]
		[AuthorizeAdmin]
		public IActionResult Delete(int id)
		{
			if (!_napLogic.Delete(new NapBindingModel { Id = id }))
				return BadRequest("Ошибка при удалении направления");

			return Ok("Направление удалено");
		}
	}
}
