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
	public interface IBuhLogic
	{
		List<BuhViewModel>? ReadList(BuhSearchModel? model);
		BuhViewModel? ReadElement(BuhSearchModel model);
		bool Create(BuhBindingModel model);
		bool Update(BuhBindingModel model);
		bool Delete(BuhBindingModel model);

		PaginatedResult<BuhViewModel> Search(PageWorkerSearchModel model);
	}
}
