using Contracts.BindingModels;
using Contracts.BusinessLogicContracts;
using Contracts.SearchModels;
using Contracts.StorageContracts;
using Contracts.ViewModels;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogic
{
	// с философской точки зрения, логика создания акта одновременно с гпх должна быть реализована в этом классе
	// с другой стороны, это позволит нам использовать данные договора, чтобы заполнять данные месяцев
	public class GphLogic : IGphLogic
	{
		private readonly ILogger _logger;
		private readonly IGphStorage _gphStorage;
		private readonly IAktLogic _aktLogic;
		private readonly IMonthLogic _monthLogic;
		public GphLogic(ILogger<GphLogic> logger, IGphStorage gphStorage, IAktLogic aktLogic, IMonthLogic monthLogic)
		{
			_logger = logger;
			_gphStorage = gphStorage;
			_aktLogic = aktLogic;
			_monthLogic = monthLogic;
		}
		public List<GphViewModel>? ReadList(GphSearchModel? model)
		{
			_logger.LogInformation("ReadList .Id:{ Id}", model?.Id);
			var list = model == null ? _gphStorage.GetFullList() : _gphStorage.GetFilteredList(model);
			if (list == null)
			{
				_logger.LogWarning("ReadList return null list");
				return null;
			}
			_logger.LogInformation("ReadList. Count:{Count}", list.Count);
			return list;
		}
		public GphViewModel? ReadElement(GphSearchModel model)
		{
			if (model == null)
			{
				throw new ArgumentNullException(nameof(model));
			}
			_logger.LogInformation("ReadElement. Id:{ Id}", model.Id);
			var element = _gphStorage.GetElement(model);
			if (element == null)
			{
				_logger.LogWarning("ReadElement element not found");
				return null;
			}
			_logger.LogInformation("ReadElement find. Id:{Id}", element.Id);
			return element;
		}
		public bool Create(GphBindingModel model)
		{
			CheckModel(model);
			if (_gphStorage.Insert(model) == null)
			{
				_logger.LogWarning("Insert operation failed");
				return false;
			}
			return true;
		}
		public bool CreateNew(GphBindingModel model)
		{
			CheckModel(model);

			// 1. Создание самого договора
			var gph = _gphStorage.Insert(model);
			if (gph == null)
			{
				_logger.LogWarning("Insert operation failed (GPH)");
				return false;
			}

			// 2. Создание акта
			var aktModel = new AktBindingModel
			{
				GphId = gph.Id
			};

			if (!_aktLogic.Create(aktModel))
			{
				_logger.LogWarning("Failed to create Akt for GphId {GphId}", gph.Id);
				return false;
			}

			var akt = _aktLogic.ReadElement(new AktSearchModel { GphId = gph.Id });
			if (akt == null)
				throw new Exception("Не удалось получить только что созданный акт");

			// 3. Генерация месяцев
			DateTime currentStart = model.DateStart;
			int monthNumber = 1;

			while (currentStart < model.DateFinish)
			{
				// Определяем конец месяца
				DateTime currentEnd = new DateTime(currentStart.Year, currentStart.Month, 20);
				if (currentStart.Day > 20)
				{
					// Если старт позже 20-го, берём 20 след. месяца
					currentEnd = new DateTime(currentStart.Year, currentStart.Month, 1).AddMonths(1).AddDays(19);
				}

				// Ограничим диапазон дат по дате окончания договора
				if (currentEnd > model.DateFinish)
				{
					currentEnd = model.DateFinish;
				}

				// Создаём месяц
				var month = new MonthBindingModel
				{
					Number = monthNumber,
					HoursNum = 0,
					SalaryPerHour = model.SalaryPerHour,
					SalaryPerMonth = 0,
					AktId = akt.Id
				};

				_monthLogic.Create(month);

				monthNumber++;
				currentStart = currentEnd.AddDays(1);
			}

			return true;
		}
		public bool Update(GphBindingModel model)
		{
			CheckModel(model);
			if (_gphStorage.Update(model) == null)
			{
				_logger.LogWarning("Update operation failed");
				return false;
			}
			return true;
		}
		public bool Delete(GphBindingModel model)
		{
			CheckModel(model, false);
			_logger.LogInformation("Delete. Id:{Id}", model.Id);
			if (_gphStorage.Delete(model) == null)
			{
				_logger.LogWarning("Delete operation failed");
				return false;
			}
			return true;
		}
		private void CheckModel(GphBindingModel model, bool withParams = true)
		{
			if (model == null)
			{
				throw new ArgumentNullException(nameof(model));
			}
			if (!withParams)
			{
				return;
			}
			if (model.DateFinish<model.DateStart)
			{
				throw new ArgumentNullException("дата окончания договора не может быть раньше даты начала договора");
			}
			if (model.SalaryPerHour <= 0)
			{
				throw new ArgumentNullException("Зарплата за час не может быть меньше 0", nameof(model.SalaryPerHour));
			}
			_logger.LogInformation("Gph. SubjectId:{SubjectId}. WorkerId: { WorkerId}. Id: { Id}", model.SubjectId, model.WorkerId, model.Id);
			//var element = _gphStorage.GetElement(new GphSearchModel
			//{
			//	Name = model.Name,
			//	NapId = model.NapId
			//});

			//if (element != null && element.Id != model.Id)
			//{
			//	throw new InvalidOperationException("Такой предмет на направлении уже есть");
			//}
		}

		public PaginatedResult<GphViewModel> Search(PageWorkerSearchModel model)
		{
			var query = _gphStorage.GetFullList(); // получаем всех (или через IQueryable, если EF)

			if (!string.IsNullOrWhiteSpace(model.Query))
			{
				query = query.Where(w =>
					w.Login.Contains(model.Query, StringComparison.OrdinalIgnoreCase)
				).ToList();
			}

			int total = query.Count;
			int totalPages = (int)Math.Ceiling((double)total / model.PageSize);

			var paged = query
				.Skip((model.Page - 1) * model.PageSize)
				.Take(model.PageSize)
				.ToList();

			return new PaginatedResult<GphViewModel>
			{
				Items = paged,
				TotalPages = totalPages,
				Page = model.Page
			};
		}
	}
}
