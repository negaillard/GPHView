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
	public interface IKafLogic
	{
		List<KafViewModel>? ReadList(KafSearchModel? model);
		KafViewModel? ReadElement(KafSearchModel model);
		bool Create(KafBindingModel model);
		bool Update(KafBindingModel model);
		bool Delete(KafBindingModel model);
	}
}
