using Contracts.BindingModels;
using Contracts.BusinessLogicContracts;
using Contracts.SearchModels;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace GPHRestAPI.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class WorkerController : ControllerBase
	{
		private readonly IWorkerLogic _workerLogic;

		public WorkerController(IWorkerLogic workerLogic)
		{
			_workerLogic = workerLogic;
		}

		[HttpGet]
		public IActionResult GetAll()
		{
			return Ok(_workerLogic.ReadList(null));
		}

		[HttpGet("{id}")]
		public IActionResult GetById(int id)
		{
			var worker = _workerLogic.ReadElement(new WorkerSearchModel { Id = id });
			return worker == null ? NotFound() : Ok(worker);
		}

		[HttpPost]
		[AuthorizeAdmin]
		public IActionResult Create([FromBody] WorkerBindingModel model)
		{
			if (!_workerLogic.Create(model))
				return BadRequest("Ошибка при создании группы");

			return Ok("Группа создана");
		}

		[HttpPut]
		[AuthorizeAdmin]
		public IActionResult Update([FromBody] WorkerBindingModel model)
		{
			if (!_workerLogic.Update(model))
				return BadRequest("Ошибка при обновлении группы");

			return Ok("Группа обновлена");
		}

		[HttpDelete("{id}")]
		[AuthorizeAdmin]
		public IActionResult Delete(int id)
		{
			if (!_workerLogic.Delete(new WorkerBindingModel { Id = id }))
				return BadRequest("Ошибка при удалении группы");

			return Ok("Группа удалена");
		}

		[HttpGet("search")]
		public IActionResult Search([FromQuery] PageWorkerSearchModel model)
		{
			return Ok(_workerLogic.Search(model));
		}
	}
}
