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
	public interface INapLogic
	{
		List<NapViewModel>? ReadList(NapSearchModel? model);
		NapViewModel? ReadElement(NapSearchModel model);
		bool Create(NapBindingModel model);
		bool Update(NapBindingModel model);
		bool Delete(NapBindingModel model);
	}
}
