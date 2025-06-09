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
		private readonly IMonthStorage _monthStorage;
		private readonly IAktStorage _aktStorage;
		private readonly IGphStorage _gphStorage;
		private readonly IWorkerStorage _workerStorage;

		public MonthLogic(ILogger<MonthLogic> logger, IMonthStorage monthStorage, IAktStorage aktStorage, IGphStorage gphStorage, IWorkerStorage workerStorage)
		{
			_logger = logger;
			_monthStorage = monthStorage;
			_aktStorage = aktStorage;
			_gphStorage = gphStorage;
			_workerStorage = workerStorage;
		}
		public List<MonthViewModel>? ReadList(MonthSearchModel? model)
		{
			_logger.LogInformation("ReadList. Id:{ Id}",  model?.Id);
			var list = model == null ? _monthStorage.GetFullList() : _monthStorage.GetFilteredList(model);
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
			var element = _monthStorage.GetElement(model);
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
			if (_monthStorage.Insert(model) == null)
			{
				_logger.LogWarning("Insert operation failed");
				return false;
			}
			return true;
		}


		public bool Update(MonthBindingModel model)
		{
			if (_monthStorage.Update(model) == null)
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
			if (_monthStorage.Delete(model) == null)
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
			if (model.dateStart > model.dateFinish)
			{
				throw new ArgumentNullException("Дата окончания не может быть раньше даты начала месяца",
			   nameof(model.dateFinish));
			}
			_logger.LogInformation("Month. DateStart:{dateStart}. DateFinish:{dateFinish}. Id: { Id}",model.dateStart, model.dateFinish, model.Id);
			var element = _monthStorage.GetElement(new MonthSearchModel
			{
				Id = model.Id,
			});

			if (element != null && element.Id != model.Id)
			{
				throw new InvalidOperationException("Такой месяц уже есть");
			}
		}


		public MonthPdfData GetMonthData(int monthId)
		{
			var month = _monthStorage.GetElement(new MonthSearchModel { Id = monthId });
			if (month == null)
				throw new Exception("Акт не найден");

			var akt = _aktStorage.GetElement(new AktSearchModel { Id = month.AktId });
			if (akt == null)
				throw new Exception("Список актов не найден");

			var gph = _gphStorage.GetElement(new GphSearchModel { Id = akt.GphId });
			if (gph == null)
				throw new Exception("Договор не найден");

			var worker = _workerStorage.GetElement(new WorkerSearchModel { Id = gph.WorkerId });
			if (worker == null)
				throw new Exception("Работник не найден");
			

			return new MonthPdfData
			{
				MonthId = month.Id,
				GphId = month.Id,// поменять

				WorkerName = worker.Name,
				WorkerRegistrationAddress = worker.RegistrationAddress,

				dateStart = month.dateStart,
				dateFinish = month.dateFinish,
				dateSign = month.dateSign ?? DateTime.MinValue,// так делать лучше не стоит
				gphDateStart = gph.DateStart,

				SalaryPerMonth = month.SalaryPerMonth,

				Inn = worker.INN,
				PassportSeries = worker.PassportSeries,
				PassportNumber = worker.PassportNumber,
				PassportIssuedBy = worker.PassportIssuedBy,
				PassportIssueDate = worker.PassportIssueDate,
				BankBik = worker.BankBik,
				BankName = worker.BankName,
				BankAccountNumber = worker.BankAccountNumber,
				BankCorrAccount = worker.BankCorrAccount
			};
		}
	}
}
