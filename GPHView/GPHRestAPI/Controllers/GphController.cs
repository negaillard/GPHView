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
	public class GphController : ControllerBase
	{
		private readonly IGphLogic _gphLogic;

		public GphController(IGphLogic gphLogic)
		{
			_gphLogic = gphLogic;
		}

		[HttpGet]
		public IActionResult GetAll()
		{
			return Ok(_gphLogic.ReadList(null));
		}

		[HttpGet("{id}")]
		public IActionResult GetById(int id)
		{
			var gph = _gphLogic.ReadElement(new GphSearchModel { Id = id });
			return gph == null ? NotFound() : Ok(gph);
		}

		[HttpPost]
		public IActionResult Create([FromBody] GphBindingModel model)
		{
			if (!_gphLogic.Create(model))
				return BadRequest("Ошибка при создании договора");

			return Ok("Договор создан");
		}

		[HttpPut]
		public IActionResult Update([FromBody] GphBindingModel model)
		{
			if (!_gphLogic.Update(model))
				return BadRequest("Ошибка при обновлении договора");

			return Ok("Договор обновлён");
		}

		[HttpDelete("{id}")]
		public IActionResult Delete(int id)
		{
			if (!_gphLogic.Delete(new GphBindingModel { Id = id }))
				return BadRequest("Ошибка при удалении договора");

			return Ok("Договор удалён");
		}

		[AuthorizeAdmin]
		[HttpGet("search")]
		public IActionResult Search([FromQuery] PageWorkerSearchModel model)
		{
			return Ok(_gphLogic.Search(model));
		}
	}
}
