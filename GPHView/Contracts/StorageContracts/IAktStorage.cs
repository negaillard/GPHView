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
	public interface IAktStorage
	{
		List<AktViewModel> GetFullList();
		List<AktViewModel> GetFilteredList(AktSearchModel model);
		AktViewModel? GetElement(AktSearchModel model);
		AktViewModel? Insert(AktBindingModel model);
		//AktViewModel? Update(AktBindingModel model);
		AktViewModel? Delete(AktBindingModel model);
	}
}
