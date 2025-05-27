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
	public interface IGphLogic
	{
		List<GphViewModel>? ReadList(GphSearchModel? model);
		GphViewModel? ReadElement(GphSearchModel model);
		bool Create(GphBindingModel model);
		bool Update(GphBindingModel model);
		bool Delete(GphBindingModel model);
		PaginatedResult<GphViewModel> Search(GphSearchModel model, int page, int pageSize);
		GphContractData GenerateContractPdf(int gphId);
	}
}
