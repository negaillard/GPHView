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

		public BuhController(IBuhLogic buhLogic)
		{
			_buhLogic = buhLogic;
		}

		// 🔒 Только для админа
		[HttpGet]
		[AuthorizeAdmin]
		public IActionResult GetAll()
		{
			return Ok(_buhLogic.ReadList(null));
		}

		// 🔒 Только для админа
		[HttpGet("{id}")]
		[AuthorizeAdmin]
		public IActionResult GetById(int id)
		{
			var buh = _buhLogic.ReadElement(new BuhSearchModel { Id = id });
			return buh == null ? NotFound() : Ok(buh);
		}

		// 🔒 Только для админа
		[AuthorizeAdmin]
		[HttpPost]
		public IActionResult Create([FromBody] BuhBindingModel model)
		{
			if (!_buhLogic.Create(model))
				return BadRequest("Ошибка при создании клиента");

			return Ok("Клиент успешно создан");
		}

		// 🔒 Только для админа
		[HttpPut]
		[AuthorizeAdmin]
		public IActionResult Update([FromBody] BuhBindingModel model)
		{
			if (!_buhLogic.Update(model))
				return BadRequest("Ошибка при обновлении клиента");

			return Ok("Клиент обновлён");
		}

		// 🔒 Только для админа
		[HttpDelete("{id}")]
		[AuthorizeAdmin]
		public IActionResult Delete(int id)
		{
			if (!_buhLogic.Delete(new BuhBindingModel { Id = id }))
				return BadRequest("Ошибка при удалении клиента");

			return Ok("Клиент удалён");
		}

		[AuthorizeAdmin]
		[HttpGet("search")]
		public IActionResult Search([FromQuery] PageWorkerSearchModel model)
		{
			return Ok(_buhLogic.Search(model));
		}
	}
}
