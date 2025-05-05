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
	public class FacLogic : IFacLogic
	{
		private readonly ILogger _logger;
		private readonly IFacStorage _subjectStorage;
		public FacLogic(ILogger<FacLogic> logger, IFacStorage subjectStorage)
		{
			_logger = logger;
			_subjectStorage = subjectStorage;
		}
		public List<FacViewModel>? ReadList(FacSearchModel? model)
		{
			_logger.LogInformation("ReadList. Name:{Name}.Id:{ Id}", model?.Name, model?.Id);
			var list = model == null ? _subjectStorage.GetFullList() : _subjectStorage.GetFilteredList(model);
			if (list == null)
			{
				_logger.LogWarning("ReadList return null list");
				return null;
			}
			_logger.LogInformation("ReadList. Count:{Count}", list.Count);
			return list;
		}
		public FacViewModel? ReadElement(FacSearchModel model)
		{
			if (model == null)
			{
				throw new ArgumentNullException(nameof(model));
			}
			_logger.LogInformation("ReadElement. Name:{Name}.Id:{ Id}", model.Name, model.Id);
			var element = _subjectStorage.GetElement(model);
			if (element == null)
			{
				_logger.LogWarning("ReadElement element not found");
				return null;
			}
			_logger.LogInformation("ReadElement find. Id:{Id}", element.Id);
			return element;
		}
		public bool Create(FacBindingModel model)
		{
			CheckModel(model);
			if (_subjectStorage.Insert(model) == null)
			{
				_logger.LogWarning("Insert operation failed");
				return false;
			}
			return true;
		}
		public bool Update(FacBindingModel model)
		{
			CheckModel(model);
			if (_subjectStorage.Update(model) == null)
			{
				_logger.LogWarning("Update operation failed");
				return false;
			}
			return true;
		}
		public bool Delete(FacBindingModel model)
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
		private void CheckModel(FacBindingModel model, bool withParams = true)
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
				throw new ArgumentNullException("Нет названия факультета",
			   nameof(model.Name));
			}
			_logger.LogInformation("Fac. Name:{Name}. Id: { Id}", model.Name, model.Id);
			var element = _subjectStorage.GetElement(new FacSearchModel
			{
				Name = model.Name,
			});

			if (element != null && element.Id != model.Id)
			{
				throw new InvalidOperationException("Такой факультет уже есть");
			}
		}
	}
}
