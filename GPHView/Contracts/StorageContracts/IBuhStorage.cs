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
	public interface IBuhStorage
	{
		List<BuhViewModel> GetFullList();
		List<BuhViewModel> GetFilteredList(BuhSearchModel model);
		BuhViewModel? GetElement(BuhSearchModel model);
		BuhViewModel? Insert(BuhBindingModel model);
		BuhViewModel? Update(BuhBindingModel model);
		BuhViewModel? Delete(BuhBindingModel model);
	}
}
