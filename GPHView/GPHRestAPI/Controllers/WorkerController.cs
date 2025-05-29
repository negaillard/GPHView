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
	public class WorkerController : ControllerBase
	{
		private readonly IWorkerLogic _workerLogic;

		public WorkerController(IWorkerLogic workerLogic)
		{
			_workerLogic = workerLogic;
		}
		[Authorize]
		[HttpGet]
		public IActionResult GetAll()
		{
			return Ok(_workerLogic.ReadList(null));
		}
		[Authorize]
		[HttpGet("{id}")]
		public IActionResult GetById(int id)
		{
			var worker = _workerLogic.ReadElement(new WorkerSearchModel { Id = id });
			return worker == null ? NotFound() : Ok(worker);
		}

		[Authorize]
		[HttpGet("getbyname")]
		public IActionResult GetByName([FromQuery] string name)
		{
			var worker = _workerLogic.ReadElement(new WorkerSearchModel { Name = name });
			return worker == null ? NotFound() : Ok(worker);
		}

		[HttpPost]
		[AuthorizeAdmin]
		public IActionResult Create([FromBody] WorkerBindingModel model)
		{
			try
			{
				var created = _workerLogic.Create(model);
				if (!created)
					return StatusCode(500, "Обновление не удалось");
				return Ok("Работник создан");
			}
			catch (Exception ex)
			{
				return BadRequest(ex.Message);
			}
		}

		[HttpPut]
		[AuthorizeAdmin]
		public IActionResult Update([FromBody] WorkerBindingModel model)
		{
			try
			{
				var updated = _workerLogic.Update(model);
				if (!updated)
					return StatusCode(500, "Обновление не удалось");
				return Ok("Работник создан");
			}
			catch (Exception ex)
			{
				return BadRequest(ex.Message);
			}
		}

		[HttpDelete("{id}")]
		[AuthorizeAdmin]
		public IActionResult Delete(int id)
		{
			if (!_workerLogic.Delete(new WorkerBindingModel { Id = id }))
				return BadRequest("Ошибка при удалении группы");

			return Ok("Группа удалена");
		}
		[Authorize]
		[HttpGet("search")]
		public IActionResult Search([FromQuery] PageWorkerSearchModel model)
		{
			return Ok(_workerLogic.Search(model));
		}
	}
}
