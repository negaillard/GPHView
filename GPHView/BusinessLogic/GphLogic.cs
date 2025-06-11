using BusinessLogic.Documents;
using BusinessLogic.Documents.Implements;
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
		private readonly IWorkerStorage _workerStorage;
		private readonly ISubjectStorage _subjectStorage;
		private readonly INapStorage _napStorage;
		private readonly IKafStorage _kafStorage;
		private readonly IFacStorage _facStorage;
		private readonly IAktStorage _aktStorage;

		public GphLogic(ILogger<GphLogic> logger, 
						IGphStorage gphStorage, 
						IAktLogic aktLogic, 
						IMonthLogic monthLogic, 
						IWorkerStorage workerStorage, 
						ISubjectStorage subjectStorage, 
						INapStorage napStorage, 
						IKafStorage kafStorage,
						IFacStorage facStorage,
						IAktStorage aktStorage)
		{
			_logger = logger;
			_gphStorage = gphStorage;
			_aktLogic = aktLogic;
			_monthLogic = monthLogic;
			_workerStorage = workerStorage;
			_subjectStorage = subjectStorage;
			_napStorage = napStorage;
			_kafStorage = kafStorage;
			_facStorage = facStorage;
			_aktStorage = aktStorage;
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
		public bool CreateNew(GphBindingModel model)
		{
			CheckModel(model);
			if (_gphStorage.Insert(model) == null)
			{
				_logger.LogWarning("Insert operation failed");
				return false;
			}
			return true;
		}
		public bool Create(GphBindingModel model)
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
			var aktModel = new AktBindingModel { GphId = gph.Id };
			if (!_aktLogic.Create(aktModel))
			{
				_logger.LogWarning("Failed to create Akt for GphId {GphId}", gph.Id);
				return false;
			}

			var akt = _aktLogic.ReadElement(new AktSearchModel { GphId = gph.Id });
			if (akt == null)
				throw new Exception("Не удалось получить только что созданный акт");

			// 3. Генерация месяцев (оставляем как есть)
			DateTime currentStart = model.DateStart;
			DateTime contractEnd = model.DateFinish;

			DateTime firstMonthEnd;
			if (currentStart.Day < 20)
			{
				firstMonthEnd = new DateTime(currentStart.Year, currentStart.Month, 20);
			}
			else
			{
				var nextMonth = currentStart.AddMonths(1);
				firstMonthEnd = new DateTime(nextMonth.Year, nextMonth.Month, 20);
			}
			if (firstMonthEnd > contractEnd)
				firstMonthEnd = contractEnd;

			_monthLogic.Create(new MonthBindingModel
			{
				AktId = akt.Id,
				dateStart = currentStart,
				dateFinish = firstMonthEnd,
				LecHours = 0,
				LabHours = 0,
				KonsHours = 0,
				ExamHours =	0,
				PractHours = 0,
				ZachHours = 0,
				SalaryPerMonth = 0,
				IsSigned = false,
				dateSign = null
			});

			currentStart = firstMonthEnd.AddDays(1);

			while (currentStart <= contractEnd)
			{
				DateTime nextEnd = new DateTime(currentStart.Year, currentStart.Month + 1, 20);
				if (nextEnd > contractEnd)
					nextEnd = contractEnd;

				_monthLogic.Create(new MonthBindingModel
				{
					AktId = akt.Id,
					dateStart = currentStart,
					dateFinish = nextEnd,
					LecHours = 0,
					LabHours = 0,
					KonsHours = 0,
					ExamHours = 0,
					PractHours = 0,
					ZachHours = 0,
					SalaryPerMonth = 0,
					IsSigned = false,
					dateSign = null
				});

				currentStart = nextEnd.AddDays(1);
			}

			// Получаем месяцы
			// Получаем месяцы
			var months = _monthLogic.ReadList(new MonthSearchModel { AktId = akt.Id });
			if (months == null || months.Count == 0)
				throw new Exception("Не удалось получить сгенерированные месяцы");

			int monthCount = months.Count;

			// Получаем ставку из договора
			double ratePerHour = model.SalaryPerHour;

			// Распределяем часы
			var lecDistribution = Distribute(model.LecHours, monthCount);
			var labDistribution = Distribute(model.LabHours, monthCount);
			var konsDistribution = Distribute(model.KonsHours, monthCount);
			var examDistribution = Distribute(model.ExamHours, monthCount);
			var practDistribution = Distribute(model.PractHours, monthCount);
			var zachDistribution = Distribute(model.ZachHours, monthCount);

			// Обновляем каждый месяц
			for (int i = 0; i < monthCount; i++)
			{
				int totalHours = lecDistribution[i] + labDistribution[i] + konsDistribution[i] +
								 examDistribution[i] + practDistribution[i] + zachDistribution[i];

				double salary = totalHours * ratePerHour;

				var m = months[i];
				_monthLogic.Update(new MonthBindingModel
				{
					Id = m.Id,
					AktId = m.AktId,
					dateStart = m.dateStart,
					dateFinish = m.dateFinish,
					LecHours = lecDistribution[i],
					LabHours = labDistribution[i],
					KonsHours = konsDistribution[i],
					ExamHours = examDistribution[i],
					PractHours = practDistribution[i],
					ZachHours = zachDistribution[i],
					SalaryPerMonth = salary,
					IsSigned = false,
					dateSign = null
				});
			}
			return true;
		}


		/// <summary>
		/// Равномерно распределяет часы по месяцам. Остаток кладётся в последний месяц.
		/// </summary>
		private List<int> Distribute(int total, int parts)
		{
			var result = Enumerable.Repeat(total / parts, parts).ToList();
			int remainder = total % parts;
			for (int i = 0; i < remainder; i++)
				result[i]++;
			return result;
		}


		public bool Update(GphBindingModel model)
		{
			//CheckModel(model);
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
				BankCorrAccount = worker.BankCorrAccount,
				DateSign = gph.DateSign
			};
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
				throw new ArgumentNullException("Дата окончания договора не может быть раньше даты начала договора");
			}
			if (DateTime.Now.Date > model.DateStart)
			{
				throw new ArgumentNullException("Нельзя создавать договоры задним числом");
			}
			if (model.SalaryPerHour <= 0)
			{
				throw new ArgumentNullException("Зарплата за час не может быть меньше 0", nameof(model.SalaryPerHour));
			}
			if(model.SubjectId <= 0)
			{
				throw new ArgumentNullException("Не выбран предмет", nameof(model.SubjectId));
			}
			if (model.WorkerId <= 0)
			{
				throw new ArgumentNullException("Не выбран работник", nameof(model.WorkerId));
			}
			if (model.LecHours < 0)
			{
				throw new ArgumentNullException("Не выставлены часы лекций", nameof(model.LecHours));
			}
			if (model.LabHours < 0)
			{
				throw new ArgumentNullException("Не выставлены часы лабораторных", nameof(model.LabHours));
			}
			if (model.PractHours < 0)
			{
				throw new ArgumentNullException("Не выставлены часы практических", nameof(model.PractHours));
			}
			if (model.KonsHours < 0)
			{
				throw new ArgumentNullException("Не выставлены часы консультаций", nameof(model.KonsHours));
			}
			if (model.ZachHours < 0)
			{
				throw new ArgumentNullException("Не выставлены часы зачетов", nameof(model.ZachHours));
			}
			if (model.ExamHours < 0)
			{
				throw new ArgumentNullException("Не выставлены часы экзаменов", nameof(model.ExamHours));
			}
			_logger.LogInformation("Gph. SubjectId:{SubjectId}. WorkerId: { WorkerId}. Id: { Id}", model.SubjectId, model.WorkerId, model.Id);
		}

		public PaginatedResult<GphViewModel> Search(GphSearchModel model, int page, int pageSize)
		{
			var all = _gphStorage.GetFilteredList(model);

			int totalItems = all.Count;
			int totalPages = (int)Math.Ceiling((double)totalItems / pageSize);

			var pageItems = all
				.Skip((page - 1) * pageSize)
				.Take(pageSize)
				.ToList();

			return new PaginatedResult<GphViewModel>
			{
				Items = pageItems,
				Page = page,
				TotalPages = totalPages
			};
		}
	}
}
