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
	public interface IAdminLogic
	{
		List<AdminViewModel>? ReadList(AdminSearchModel? model);
		AdminViewModel? ReadElement(AdminSearchModel model);
		bool Create(AdminBindingModel model);
		bool Update(AdminBindingModel model);
		bool Delete(AdminBindingModel model);
	}
}
