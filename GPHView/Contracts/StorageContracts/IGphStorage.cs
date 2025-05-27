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
	public interface IGphStorage
	{
		List<GphViewModel> GetFullList();
		List<GphViewModel> GetFilteredList(GphSearchModel model);
		GphViewModel? GetElement(GphSearchModel model);
		GphViewModel? Insert(GphBindingModel model);
		GphViewModel? Update(GphBindingModel model);
		GphViewModel? Delete(GphBindingModel model);

		List<GphViewModel> GetListByKafId(int kafId);
		List<GphViewModel> GetListByNapId(int napId);
	}
}
