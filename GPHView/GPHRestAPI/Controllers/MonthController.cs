using Contracts.BindingModels;
using Contracts.BusinessLogicContracts;
using Contracts.SearchModels;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace GPHRestAPI.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class MonthController : ControllerBase
	{
		private readonly IMonthLogic _monthLogic;

		public MonthController(IMonthLogic monthLogic)
		{
			_monthLogic = monthLogic;
		}

		[HttpGet]
		public IActionResult GetAll()
		{
			return Ok(_monthLogic.ReadList(null));
		}

		[HttpGet("{id}")]
		public IActionResult GetById(int id)
		{
			var month = _monthLogic.ReadElement(new MonthSearchModel { Id = id });
			return month == null ? NotFound() : Ok(month);
		}

		[HttpPost]
		public IActionResult Create([FromBody] MonthBindingModel model)
		{
			if (!_monthLogic.Create(model))
				return BadRequest("Ошибка при создании договора");

			return Ok("Договор создан");
		}

		[HttpPut]
		public IActionResult Update([FromBody] MonthBindingModel model)
		{
			if (!_monthLogic.Update(model))
				return BadRequest("Ошибка при обновлении договора");

			return Ok("Договор обновлён");
		}

		[HttpDelete("{id}")]
		public IActionResult Delete(int id)
		{
			if (!_monthLogic.Delete(new MonthBindingModel { Id = id }))
				return BadRequest("Ошибка при удалении договора");

			return Ok("Договор удалён");
		}
	}
}
