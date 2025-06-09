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

		public MonthLogic(ILogger<MonthLogic> logger, IMonthStorage monthStorage, IAktStorage aktStorage, IGphStorage gphStorage)
		{
			_logger = logger;
			_monthStorage = monthStorage;
			_aktStorage = aktStorage;
			_gphStorage = gphStorage;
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


		public GphContractData GetContractData(int gphId)
		{
			var gph = _gphStorage.GetElement(new GphSearchModel { Id = gphId });
			if (gph == null)
				throw new Exception("Договор не найден");

			var akt = _aktStorage.GetElement(new AktSearchModel { GphId = gphId });
			if (akt == null)
				throw new Exception("Список актов не найден");

			var months = _monthLogic.ReadList(new MonthSearchModel { AktId = akt.Id });
			if (months == null || months.Count == 0)
				throw new Exception("Не удалось получить сгенерированные месяцы");

			var worker = _workerStorage.GetElement(new WorkerSearchModel { Id = gph.WorkerId });
			if (worker == null)
				throw new Exception("Работник не найден");

			var subject = _subjectStorage.GetElement(new SubjectSearchModel { Id = gph.SubjectId });
			if (subject == null)
				throw new Exception("Предмет не найден");

			var nap = _napStorage.GetElement(new NapSearchModel { Id = subject.NapId });
			if (nap == null)
				throw new Exception("Направление не найдено");

			var kaf = _kafStorage.GetElement(new KafSearchModel { Id = nap.KafId });
			if (kaf == null)
				throw new Exception("Кафедра не найдена");

			var fac = _facStorage.GetElement(new FacSearchModel { Id = kaf.FacId });
			if (kaf == null)
				throw new Exception("Факультет не найден");

			return new GphContractData
			{
				GphId = gph.Id,
				FacultyName = fac.Name,
				KafName = kaf.Name,
				NapName = nap.Name,
				WorkerName = worker.Name,
				WorkerPost = worker.Post,
				WorkerRank = worker.Rank,
				WorkerRegistrationAddress = worker.RegistrationAddress,
				SubjectName = subject.Name,
				GroupNames = gph.GroupNames,
				DateStart = gph.DateStart,
				DateFinish = gph.DateFinish,
				Months = months,
				SalaryPerHour = gph.SalaryPerHour,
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
