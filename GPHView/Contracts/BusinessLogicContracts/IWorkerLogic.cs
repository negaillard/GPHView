using Contracts.BindingModels;
using Contracts.SearchModels;
using Contracts.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Contracts.BusinessLogicContracts
{
	public interface IWorkerLogic
	{
		List<WorkerViewModel>? ReadList(WorkerSearchModel? model);
		WorkerViewModel? ReadElement(WorkerSearchModel model);
		bool Create(WorkerBindingModel model);
		bool Update(WorkerBindingModel model);
		bool Delete(WorkerBindingModel model);

		PaginatedResult<WorkerViewModel> Search(PageWorkerSearchModel model);
	}
}
