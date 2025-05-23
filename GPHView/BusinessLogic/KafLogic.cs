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
	public class KafLogic : IKafLogic
	{
		private readonly ILogger _logger;
		private readonly IKafStorage _kafStorage;
		public KafLogic(ILogger<KafLogic> logger, IKafStorage kafStorage)
		{
			_logger = logger;
			_kafStorage = kafStorage;
		}
		public List<KafViewModel>? ReadList(KafSearchModel? model)
		{
			_logger.LogInformation("ReadList. Name:{Name}.Id:{ Id}", model?.Name, model?.Id);
			var list = model == null ? _kafStorage.GetFullList() : _kafStorage.GetFilteredList(model);
			if (list == null)
			{
				_logger.LogWarning("ReadList return null list");
				return null;
			}
			_logger.LogInformation("ReadList. Count:{Count}", list.Count);
			return list;
		}
		public KafViewModel? ReadElement(KafSearchModel model)
		{
			if (model == null)
			{
				throw new ArgumentNullException(nameof(model));
			}
			_logger.LogInformation("ReadElement. Name:{Name}.Id:{ Id}", model.Name, model.Id);
			var element = _kafStorage.GetElement(model);
			if (element == null)
			{
				_logger.LogWarning("ReadElement element not found");
				return null;
			}
			_logger.LogInformation("ReadElement find. Id:{Id}", element.Id);
			return element;
		}
		public bool Create(KafBindingModel model)
		{
			CheckModel(model);
			if (_kafStorage.Insert(model) == null)
			{
				_logger.LogWarning("Insert operation failed");
				return false;
			}
			return true;
		}
		public bool Update(KafBindingModel model)
		{
			CheckModel(model);
			if (_kafStorage.Update(model) == null)
			{
				_logger.LogWarning("Update operation failed");
				return false;
			}
			return true;
		}
		public bool Delete(KafBindingModel model)
		{
			CheckModel(model, false);
			_logger.LogInformation("Delete. Id:{Id}", model.Id);
			if (_kafStorage.Delete(model) == null)
			{
				_logger.LogWarning("Delete operation failed");
				return false;
			}
			return true;
		}
		private void CheckModel(KafBindingModel model, bool withParams = true)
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
				throw new ArgumentNullException("Нет названия кафедры",
			   nameof(model.Name));
			}
			_logger.LogInformation("Kaf. Name:{Name}. Id: { Id}", model.Name, model.Id);
			var element = _kafStorage.GetElement(new KafSearchModel
			{
				Name = model.Name,
				FacId = model.FacId
			});

			if (element != null && element.Id != model.Id)
			{
				throw new InvalidOperationException("Такая кафедра на факультете уже есть");
			}
		}
	}
}
