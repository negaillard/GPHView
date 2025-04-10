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
		public bool Create(WorkerBindingModel model)
		{
			throw new NotImplementedException();
		}
		
		public bool Delete(WorkerBindingModel model)
		{
			throw new NotImplementedException();
		}

		public WorkerViewModel? ReadElement(WorkerSearchModel model)
		{
			throw new NotImplementedException();
		}

		public List<WorkerViewModel>? ReadList(WorkerSearchModel? model)
		{
			throw new NotImplementedException();
		}

		public bool Update(WorkerBindingModel model)
		{
			throw new NotImplementedException();
		}
	}
}
