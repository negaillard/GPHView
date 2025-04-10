using Contracts.BindingModels;
using Contracts.BusinessLogicContracts;
using Contracts.SearchModels;
using Contracts.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogic
{
	public class KafLogic : IKafLogic
	{
		public bool Create(KafBindingModel model)
		{
			throw new NotImplementedException();
		}

		public bool Delete(KafBindingModel model)
		{
			throw new NotImplementedException();
		}

		public KafViewModel? ReadElement(KafSearchModel model)
		{
			throw new NotImplementedException();
		}

		public List<KafViewModel>? ReadList(KafSearchModel? model)
		{
			throw new NotImplementedException();
		}

		public bool Update(KafBindingModel model)
		{
			throw new NotImplementedException();
		}
	}
}
