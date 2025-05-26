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
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace BusinessLogic
{
	public class WorkerLogic : IWorkerLogic
	{
		private readonly ILogger _logger;
		private readonly IWorkerStorage _workerStorage;
		public WorkerLogic(ILogger<WorkerLogic> logger, IWorkerStorage workerStorage)
		{
			_logger = logger;
			_workerStorage = workerStorage;
		}
		public List<WorkerViewModel>? ReadList(WorkerSearchModel? model)
		{
			_logger.LogInformation("ReadList. Name:{Name}.Id:{ Id}", model?.Name, model?.Id);
			var list = model == null ? _workerStorage.GetFullList() : _workerStorage.GetFilteredList(model);
			if (list == null)
			{
				_logger.LogWarning("ReadList return null list");
				return null;
			}
			_logger.LogInformation("ReadList. Count:{Count}", list.Count);
			return list;
		}
		public WorkerViewModel? ReadElement(WorkerSearchModel model)
		{
			if (model == null)
			{
				throw new ArgumentNullException(nameof(model));
			}
			_logger.LogInformation("ReadElement. Name:{Name}.Id:{ Id}", model.Name, model.Id);
			var element = _workerStorage.GetElement(model);
			if (element == null)
			{
				_logger.LogWarning("ReadElement element not found");
				return null;
			}
			_logger.LogInformation("ReadElement find. Id:{Id}", element.Id);
			return element;
		}
		public bool Create(WorkerBindingModel model)
		{
			CheckModel(model);
			if (_workerStorage.Insert(model) == null)
			{
				_logger.LogWarning("Insert operation failed");
				return false;
			}
			return true;
		}
		public bool Update(WorkerBindingModel model)
		{
			CheckModel(model);
			if (_workerStorage.Update(model) == null)
			{
				_logger.LogWarning("Update operation failed");
				return false;
			}
			return true;
		}
		public bool Delete(WorkerBindingModel model)
		{
			CheckModel(model, false);
			_logger.LogInformation("Delete. Id:{Id}", model.Id);
			if (_workerStorage.Delete(model) == null)
			{
				_logger.LogWarning("Delete operation failed");
				return false;
			}
			return true;
		}
		private void CheckModel(WorkerBindingModel model, bool withParams = true)
		{
			if (model == null)
				throw new ArgumentNullException(nameof(model));

			if (!withParams)
				return;

			if (string.IsNullOrWhiteSpace(model.Name))
				throw new ArgumentNullException("Нет имени работника", nameof(model.Name));

			if (string.IsNullOrWhiteSpace(model.Rank))
				throw new ArgumentNullException("Нет звания работника", nameof(model.Rank));

			if (string.IsNullOrWhiteSpace(model.Post))
				throw new ArgumentNullException("Нет должности работника", nameof(model.Post));

			// Паспортный номер: 4 цифр
			if (!Regex.IsMatch(model.PassportSeries ?? "", @"^\d{4}$"))
				throw new ArgumentException("Паспортный номер должен содержать ровно 10 цифр");

			// Паспортный номер: 10 цифр
			if (!Regex.IsMatch(model.PassportNumber ?? "", @"^\d{6}$"))
				throw new ArgumentException("Паспортный номер должен содержать ровно 6 цифр");

			// Кем выдан паспорт
			if (string.IsNullOrWhiteSpace(model.PassportIssuedBy))
				throw new ArgumentException("Поле 'Кем выдан паспорт' не должно быть пустым");

			// Дата выдачи паспорта: не позже сегодня, не раньше 16 лет назад
			if (model.PassportIssueDate > DateTime.Now)
				throw new ArgumentException("Дата выдачи паспорта не может быть в будущем");

			if (model.PassportIssueDate < DateTime.Now.AddYears(-100))  // Условный потолок
				throw new ArgumentException("Слишком старая дата выдачи паспорта");

			// Адрес
			if (string.IsNullOrWhiteSpace(model.RegistrationAddress))
				throw new ArgumentException("Адрес не должен быть пустым");

			// ИНН: 12 цифр (для физ. лиц РФ)
			if (!Regex.IsMatch(model.INN ?? "", @"^\d{12}$"))
				throw new ArgumentException("ИНН должен содержать 12 цифр");

			// Email
			if (!string.IsNullOrWhiteSpace(model.Email) &&
				!Regex.IsMatch(model.Email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
				throw new ArgumentException("Неверный формат email");

			// Название банка
			if (string.IsNullOrWhiteSpace(model.BankName))
				throw new ArgumentException("Название банка не должно быть пустым");

			// БИК: 9 цифр
			if (!Regex.IsMatch(model.BankBik ?? "", @"^\d{9}$"))
				throw new ArgumentException("БИК должен содержать 9 цифр");

			// Расчётный счёт: 20 цифр
			if (!Regex.IsMatch(model.BankAccountNumber ?? "", @"^\d{20}$"))
				throw new ArgumentException("Расчётный счёт должен содержать 20 цифр");

			// Корреспондентский счёт: 20 цифр
			if (!Regex.IsMatch(model.BankCorrAccount ?? "", @"^\d{20}$"))
				throw new ArgumentException("Корреспондентский счёт должен содержать 20 цифр");

			_logger.LogInformation("Worker. Name:{Name}.Post:{Post}.Rank:{Rank}. Id: {Id}",
				model.Name, model.Post, model.Rank, model.Id);

			var element = _workerStorage.GetElement(new WorkerSearchModel
			{
				Name = model.Name
			});
			if (element != null && element.Id != model.Id)
				throw new InvalidOperationException("Работник с этим именем уже есть");
		}

		public PaginatedResult<WorkerViewModel> Search(PageWorkerSearchModel model)
		{
			var query = _workerStorage.GetFullList(); // получаем всех (или через IQueryable, если EF)

			if (!string.IsNullOrWhiteSpace(model.Query))
			{
				query = query.Where(w =>
					w.Name.Contains(model.Query, StringComparison.OrdinalIgnoreCase) 
				).ToList();
			}

			int total = query.Count;
			int totalPages = (int)Math.Ceiling((double)total / model.PageSize);

			var paged = query
				.Skip((model.Page - 1) * model.PageSize)
				.Take(model.PageSize)
				.ToList();

			return new PaginatedResult<WorkerViewModel>
			{
				Items = paged,
				TotalPages = totalPages,
				Page = model.Page
			};
		}
	}
}
