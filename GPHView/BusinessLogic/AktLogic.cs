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
		public AktLogic(ILogger<AktLogic> logger, IAktStorage aktStorage)
		{
			_logger = logger;
			_aktStorage = aktStorage;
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
		//public bool Update(AktBindingModel model)
		//{
		//	CheckModel(model);
		//	if (_aktStorage.Update(model) == null)
		//	{
		//		_logger.LogWarning("Update operation failed");
		//		return false;
		//	}
		//	return true;
		//}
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
