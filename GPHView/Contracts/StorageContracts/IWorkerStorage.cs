using Contracts.BindingModels;
using Contracts.SearchModels;
using Contracts.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Contracts.StorageContracts
{
	public interface IWorkerStorage
	{
		List<WorkerViewModel> GetFullList();
		List<WorkerViewModel> GetFilteredList(WorkerSearchModel model);
		WorkerViewModel? GetElement(WorkerSearchModel model);
		WorkerViewModel? Insert(WorkerBindingModel model);
		WorkerViewModel? Update(WorkerBindingModel model);
		WorkerViewModel? Delete(WorkerBindingModel model);
	}
}
