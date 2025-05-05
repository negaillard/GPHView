using Contracts.BindingModels;
using Contracts.SearchModels;
using Contracts.StorageContracts;
using Contracts.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DatabaseImplement.Implements
{
	public class WorkerStorage : IWorkerStorage
	{
		public WorkerViewModel? Delete(WorkerBindingModel model)
		{
			throw new NotImplementedException();
		}

		public WorkerViewModel? GetElement(WorkerSearchModel model)
		{
			throw new NotImplementedException();
		}

		public List<WorkerViewModel> GetFilteredList(WorkerSearchModel model)
		{
			throw new NotImplementedException();
		}

		public List<WorkerViewModel> GetFullList()
		{
			throw new NotImplementedException();
		}

		public WorkerViewModel? Insert(WorkerBindingModel model)
		{
			throw new NotImplementedException();
		}

		public WorkerViewModel? Update(WorkerBindingModel model)
		{
			throw new NotImplementedException();
		}
	}
}
