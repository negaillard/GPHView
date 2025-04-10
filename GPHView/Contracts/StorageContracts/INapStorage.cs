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
	public interface INapStorage
	{
		List<NapViewModel> GetFullList();
		List<NapViewModel> GetFilteredList(NapSearchModel model);
		NapViewModel? GetElement(NapSearchModel model);
		NapViewModel? Insert(NapBindingModel model);
		NapViewModel? Update(NapBindingModel model);
		NapViewModel? Delete(NapBindingModel model);
	}
}
