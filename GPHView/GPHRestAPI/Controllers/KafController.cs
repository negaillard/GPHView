using Contracts.BindingModels;
using Contracts.BusinessLogicContracts;
using Contracts.SearchModels;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace GPHRestAPI.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class KafController : ControllerBase
	{
		private readonly IKafLogic _kafLogic;

		public KafController(IKafLogic kafLogic)
		{
			_kafLogic = kafLogic;
		}

		[Authorize]
		// 👤 Доступен всем
		[HttpGet]
		public IActionResult GetAll()
		{
			return Ok(_kafLogic.ReadList(null));
		}

		// 👤 Доступен всем
		[Authorize]
		[HttpGet("{id}")]
		public IActionResult GetById(int id)
		{
			var kaf = _kafLogic.ReadElement(new KafSearchModel { Id = id });
			return kaf == null ? NotFound() : Ok(kaf);
		}
		[Authorize]
		[HttpGet("ByFacId/{facid}")]
		public IActionResult ByFacId(int facid)
		{
			var kafs = _kafLogic.ReadList(new KafSearchModel { FacId = facid });
			return Ok(kafs);
		}

		// 🔒 Только для админа
		[HttpPost]
		[AuthorizeAdmin]
		public IActionResult Create([FromBody] KafBindingModel model)
		{
			if (!_kafLogic.Create(model))
				return BadRequest("Ошибка при создании кафедры");

			return Ok("Кафедра успешно создана");
		}

		// 🔒 Только для админа
		[HttpPut]
		[AuthorizeAdmin]
		public IActionResult Update([FromBody] KafBindingModel model)
		{
			if (!_kafLogic.Update(model))
				return BadRequest("Ошибка при обновлении кафедры");

			return Ok("Кафедра успешно обновлена");
		}

		// 🔒 Только для админа
		[HttpDelete("{id}")]
		[AuthorizeAdmin]
		public IActionResult Delete(int id)
		{
			if (!_kafLogic.Delete(new KafBindingModel { Id = id }))
				return BadRequest("Ошибка при удалении кафедры");

			return Ok("Кафедра успешно удалена");
		}
	}
}
