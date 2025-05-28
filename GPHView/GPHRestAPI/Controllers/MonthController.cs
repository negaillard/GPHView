using Contracts.BindingModels;
using Contracts.BusinessLogicContracts;
using Contracts.SearchModels;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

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
		[Authorize]
		[HttpGet]
		public IActionResult GetAll()
		{
			return Ok(_monthLogic.ReadList(null));
		}
		[Authorize]
		[HttpGet("{id}")]
		public IActionResult GetById(int id)
		{
			var month = _monthLogic.ReadElement(new MonthSearchModel { Id = id });
			return month == null ? NotFound() : Ok(month);
		}
		[Authorize]
		[HttpPost]
		public IActionResult Create([FromBody] MonthBindingModel model)
		{
			if (!_monthLogic.Create(model))
				return BadRequest("Ошибка при создании договора");

			return Ok("Договор создан");
		}
		[Authorize]
		[HttpPut]
		public IActionResult Update([FromBody] MonthBindingModel model)
		{
			try
			{
				var updated = _monthLogic.Update(model);
				if (!updated)
					return StatusCode(500, "Обновление не удалось");
				return Ok("Договор обновлён");
			}
			catch (Exception ex) {
				return BadRequest(ex.Message);
			}
		}
		[Authorize]
		[HttpDelete("{id}")]
		public IActionResult Delete(int id)
		{
			if (!_monthLogic.Delete(new MonthBindingModel { Id = id }))
				return BadRequest("Ошибка при удалении договора");

			return Ok("Договор удалён");
		}
	}
}
