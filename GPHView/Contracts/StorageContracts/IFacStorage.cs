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
	public interface IFacStorage
	{
		List<FacViewModel> GetFullList();
		List<FacViewModel> GetFilteredList(FacSearchModel model);
		FacViewModel? GetElement(FacSearchModel model);
		FacViewModel? Insert(FacBindingModel model);
		FacViewModel? Update(FacBindingModel model);
		FacViewModel? Delete(FacBindingModel model);
	}
}
