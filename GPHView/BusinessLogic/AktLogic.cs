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
	public class AktLogic : IAktLogic
	{
		private readonly ILogger _logger;
		private readonly IAktStorage _aktStorage;
		private readonly IGphStorage _gphStorage;
		private readonly IWorkerStorage _workerStorage;


		public AktLogic(ILogger<AktLogic> logger, IAktStorage aktStorage, IGphStorage gphStorage, IWorkerStorage workerStorage)
		{
			_logger = logger;
			_aktStorage = aktStorage;
			_gphStorage = gphStorage;
			_workerStorage = workerStorage;
		}
		public List<AktViewModel>? ReadList(AktSearchModel? model)
		{
			_logger.LogInformation("ReadList. GphId:{GphId}.Id:{ Id}", model?.GphId, model?.Id);
			var list = model == null ? _aktStorage.GetFullList() : _aktStorage.GetFilteredList(model);
			if (list == null)
			{
				_logger.LogWarning("ReadList return null list");
				return null;
			}
			_logger.LogInformation("ReadList. Count:{Count}", list.Count);
			return list;
		}
		public AktViewModel? ReadElement(AktSearchModel model)
		{
			if (model == null)
			{
				throw new ArgumentNullException(nameof(model));
			}
			_logger.LogInformation("ReadElement. GphId:{GphId}.Id:{ Id}", model.GphId, model.Id);
			var element = _aktStorage.GetElement(model);
			if (element == null)
			{
				_logger.LogWarning("ReadElement element not found");
				return null;
			}
			_logger.LogInformation("ReadElement find. Id:{Id}", element.Id);
			return element;
		}
		public bool Create(AktBindingModel model)
		{
			CheckModel(model);
			if (_aktStorage.Insert(model) == null)
			{
				_logger.LogWarning("Insert operation failed");
				return false;
			}
			return true;
		}
		public AktPdfData GetAktContractData(int gphId)
		{
			var gph = _gphStorage.GetElement(new GphSearchModel { Id = gphId })
				?? throw new Exception("GPH договор не найден");

			var worker = _workerStorage.GetElement(new WorkerSearchModel { Id = gph.WorkerId })
				?? throw new Exception("Работник не найден");

			var akt = _aktStorage.GetElement(new AktSearchModel { GphId = gph.Id })
				?? throw new Exception("Акт не найден");

			return new AktPdfData
			{
				GphId = gph.Id,
				WorkerName = worker.Name,
				WorkerPost = worker.Post,
				WorkerRank = worker.Rank,
				DateStart = gph.DateStart,
				DateFinish = gph.DateFinish,
				Hours = gph.LecHours,
				SalaryPerHour = gph.SalaryPerHour,
				Months = akt.Months
			};
		}
		public bool Delete(AktBindingModel model)
		{
			CheckModel(model, false);
			_logger.LogInformation("Delete. Id:{Id}", model.Id);
			if (_aktStorage.Delete(model) == null)
			{
				_logger.LogWarning("Delete operation failed");
				return false;
			}
			return true;
		}
		private void CheckModel(AktBindingModel model, bool withParams = true)
		{
			if (model == null)
			{
				throw new ArgumentNullException(nameof(model));
			}
			if (!withParams)
			{
				return;
			}
			_logger.LogInformation("Akt. GphId:{GphId}. Id: { Id}", model.GphId, model.Id);
			var element = _aktStorage.GetElement(new AktSearchModel
			{
				GphId = model.GphId,
			});

			if (element != null && element.Id != model.Id)
			{
				throw new InvalidOperationException("Акт по данному договору уже создан. Не знаю как так произошло");
			}
		}
	}
}
