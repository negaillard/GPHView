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
	public class MonthLogic : IMonthLogic
	{
		private readonly ILogger _logger;
		private readonly IMonthStorage _subjectStorage;
		public MonthLogic(ILogger<MonthLogic> logger, IMonthStorage subjectStorage)
		{
			_logger = logger;
			_subjectStorage = subjectStorage;
		}
		public List<MonthViewModel>? ReadList(MonthSearchModel? model)
		{
			_logger.LogInformation("ReadList. Id:{ Id}",  model?.Id);
			var list = model == null ? _subjectStorage.GetFullList() : _subjectStorage.GetFilteredList(model);
			if (list == null)
			{
				_logger.LogWarning("ReadList return null list");
				return null;
			}
			_logger.LogInformation("ReadList. Count:{Count}", list.Count);
			return list;
		}
		public MonthViewModel? ReadElement(MonthSearchModel model)
		{
			if (model == null)
			{
				throw new ArgumentNullException(nameof(model));
			}
			_logger.LogInformation("ReadElement. Id:{ Id}", model.Id);
			var element = _subjectStorage.GetElement(model);
			if (element == null)
			{
				_logger.LogWarning("ReadElement element not found");
				return null;
			}
			_logger.LogInformation("ReadElement find. Id:{Id}", element.Id);
			return element;
		}
		public bool Create(MonthBindingModel model)
		{
			CheckModel(model);
			if (_subjectStorage.Insert(model) == null)
			{
				_logger.LogWarning("Insert operation failed");
				return false;
			}
			return true;
		}
		public bool Update(MonthBindingModel model)
		{
			CheckModel(model);
			if (_subjectStorage.Update(model) == null)
			{
				_logger.LogWarning("Update operation failed");
				return false;
			}
			return true;
		}
		public bool Delete(MonthBindingModel model)
		{
			CheckModel(model, false);
			_logger.LogInformation("Delete. Id:{Id}", model.Id);
			if (_subjectStorage.Delete(model) == null)
			{
				_logger.LogWarning("Delete operation failed");
				return false;
			}
			return true;
		}
		private void CheckModel(MonthBindingModel model, bool withParams = true)
		{
			if (model == null)
			{
				throw new ArgumentNullException(nameof(model));
			}
			if (!withParams)
			{
				return;
			}
			if (model.Number <=0)
			{
				throw new ArgumentNullException("Номер месяца не может быть меньше или равен нулю",
			   nameof(model.Number));
			}

			if (model.SalaryPerHour <= 0)
			{
				throw new ArgumentNullException("Зарплата за час не может быть меньше 0", nameof(model.SalaryPerHour));
			}

			_logger.LogInformation("Month. Number:{Number}. Id: { Id}", model.Number, model.Id);
			var element = _subjectStorage.GetElement(new MonthSearchModel
			{
				Number = model.Number,
			});

			if (element != null && element.Id != model.Id)
			{
				throw new InvalidOperationException("Такой факультет уже есть");
			}
		}
	}
}
