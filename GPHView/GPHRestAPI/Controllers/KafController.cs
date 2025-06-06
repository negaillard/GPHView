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
		private readonly ILogger<KafController> _logger;


		public KafController(IKafLogic kafLogic, ILogger<KafController> logger)
		{
			_kafLogic = kafLogic;
			_logger = logger;
		}

		[Authorize]
		// 👤 Доступен всем
		[HttpGet]
		public IActionResult GetAll()
		{
			_logger.LogInformation("Попытка получения списка кафедр");
			return Ok(_kafLogic.ReadList(null));
		}

		// 👤 Доступен всем
		[Authorize]
		[HttpGet("{id}")]
		public IActionResult GetById(int id)
		{
			_logger.LogInformation($"Попытка получения кафедры по id{id}");
			var kaf = _kafLogic.ReadElement(new KafSearchModel { Id = id });
			if (kaf == null) {
				_logger.LogWarning($"Кафедра по id{id} не найдена");
				return NotFound();
			}
			_logger.LogInformation($"Кафедра по id{id} найдена");
			return Ok(kaf);
		}

		[Authorize]
		[HttpGet("ByFacId/{facid}")]
		public IActionResult ByFacId(int facid)
		{ 
			_logger.LogInformation($"Попытка получения списка кафедр по id факультета: {facid}");
			var kafs = _kafLogic.ReadList(new KafSearchModel { FacId = facid });
			return Ok(kafs);
		}

		// 🔒 Только для админа
		[HttpPost]
		[AuthorizeAdmin]
		public IActionResult Create([FromBody] KafBindingModel model)
		{
			try
			{
				_logger.LogInformation($"Попытка создания кафедры c id{model.Id}");
				if (!_kafLogic.Create(model))
				{
					_logger.LogWarning($"Кафедра c id{model.Id} не была создана");
					return BadRequest("Ошибка при создании кафедры");
				}
				_logger.LogInformation($"Кафедра c id{model.Id} была создана");
				return Ok("Кафедра успешно создана");
			}
			catch (Exception ex)
			{
				return BadRequest("Ошибка при создании кафедры" + ex.Message);
			}
		}

		// 🔒 Только для админа
		[HttpPut]
		[AuthorizeAdmin]
		public IActionResult Update([FromBody] KafBindingModel model)
		{
			try
			{
				if (!_kafLogic.Update(model))
				{
					_logger.LogWarning($"Кафедра c id{model.Id} не была обновлена");
					return BadRequest("Ошибка при обновлении кафедры");
				}
				_logger.LogInformation($"Кафедра c id{model.Id} была обновлена");
				return Ok("Кафедра успешно обновлена");
			}
			catch (Exception ex)
			{
				return BadRequest("Ошибка при обновлении кафедры" + ex.Message);
			}
		}

		// 🔒 Только для админа
		[HttpDelete("{id}")]
		[AuthorizeAdmin]
		public IActionResult Delete(int id)
		{
			if (!_kafLogic.Delete(new KafBindingModel { Id = id }))
			{
				_logger.LogWarning($"Кафедра c id{id} не была удалена");
				return BadRequest("Ошибка при удалении кафедры");
			}
			_logger.LogInformation($"Кафедра c id{id} был удалена");
			return Ok("Кафедра успешно удалена");
		}
	}
}
