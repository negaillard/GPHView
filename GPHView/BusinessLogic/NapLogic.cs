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
	public class NapLogic : INapLogic
	{
		private readonly ILogger _logger;
		private readonly INapStorage _napStorage;
		public NapLogic(ILogger<NapLogic> logger, INapStorage napStorage)
		{
			_logger = logger;
			_napStorage = napStorage;
		}
		public List<NapViewModel>? ReadList(NapSearchModel? model)
		{
			_logger.LogInformation("ReadList. Name:{Name}.Id:{ Id}", model?.Name, model?.Id);
			var list = model == null ? _napStorage.GetFullList() : _napStorage.GetFilteredList(model);
			if (list == null)
			{
				_logger.LogWarning("ReadList return null list");
				return null;
			}
			_logger.LogInformation("ReadList. Count:{Count}", list.Count);
			return list;
		}
		public NapViewModel? ReadElement(NapSearchModel model)
		{
			if (model == null)
			{
				throw new ArgumentNullException(nameof(model));
			}
			_logger.LogInformation("ReadElement. Name:{Name}.Id:{ Id}", model.Name, model.Id);
			var element = _napStorage.GetElement(model);
			if (element == null)
			{
				_logger.LogWarning("ReadElement element not found");
				return null;
			}
			_logger.LogInformation("ReadElement find. Id:{Id}", element.Id);
			return element;
		}
		public bool Create(NapBindingModel model)
		{
			CheckModel(model);
			if (_napStorage.Insert(model) == null)
			{
				_logger.LogWarning("Insert operation failed");
				return false;
			}
			return true;
		}
		public bool Update(NapBindingModel model)
		{
			CheckModel(model);
			if (_napStorage.Update(model) == null)
			{
				_logger.LogWarning("Update operation failed");
				return false;
			}
			return true;
		}
		public bool Delete(NapBindingModel model)
		{
			CheckModel(model, false);
			_logger.LogInformation("Delete. Id:{Id}", model.Id);
			if (_napStorage.Delete(model) == null)
			{
				_logger.LogWarning("Delete operation failed");
				return false;
			}
			return true;
		}
		private void CheckModel(NapBindingModel model, bool withParams = true)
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
				throw new ArgumentNullException("Нет названия направления",
			   nameof(model.Name));
			}
			_logger.LogInformation("Nap. Name:{Name}. Id: { Id}", model.Name, model.Id);
			var element = _napStorage.GetElement(new NapSearchModel
			{
				Name = model.Name,
				KafId = model.KafId
			});

			if (element != null && element.Id != model.Id)
			{
				throw new InvalidOperationException("Такое направление на кафедре уже есть");
			}
		}
	}
}
