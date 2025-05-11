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
			{
				throw new ArgumentNullException(nameof(model));
			}
			if (!withParams)
			{
				return;
			}
			if (string.IsNullOrEmpty(model.Name))
			{
				throw new ArgumentNullException("Нет имени работника",
			   nameof(model.Name));
			}
			if (string.IsNullOrEmpty(model.Rank))
			{
				throw new ArgumentNullException("Нет звания работника",
			   nameof(model.Name));
			}
			if (string.IsNullOrEmpty(model.Post))
			{
				throw new ArgumentNullException("Нет должности работника",
			   nameof(model.Name));
			}
			_logger.LogInformation("Worker. Name:{Name}.Post:{Post}.Rank:{Rank}. Id: { Id}", model.Name, model.Post, model.Rank, model.Id);
			var element = _workerStorage.GetElement(new WorkerSearchModel
			{
				Name = model.Name
			});
			if (element != null && element.Id != model.Id)
			{
				throw new InvalidOperationException("Работник с этим именем уже есть");
			}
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
