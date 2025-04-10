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
	public interface IAdminStorage
	{
		List<AdminViewModel> GetFullList();
		List<AdminViewModel> GetFilteredList(AdminSearchModel model);
		AdminViewModel? GetElement(AdminSearchModel model);
		AdminViewModel? Insert(AdminBindingModel model);
		AdminViewModel? Update(AdminBindingModel model);
		AdminViewModel? Delete(AdminBindingModel model);
	}
}
