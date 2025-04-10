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
	public interface IFacLogic
	{
		List<FacViewModel>? ReadList(FacSearchModel? model);
		FacViewModel? ReadElement(FacSearchModel model);
		bool Create(FacBindingModel model);
		bool Update(FacBindingModel model);
		bool Delete(FacBindingModel model);
	}
}
