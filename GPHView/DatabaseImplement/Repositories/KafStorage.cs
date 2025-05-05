using Contracts.BindingModels;
using Contracts.SearchModels;
using Contracts.StorageContracts;
using Contracts.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DatabaseImplement.Implements
{
	public class KafStorage : IKafStorage
	{
		public KafViewModel? Delete(KafBindingModel model)
		{
			throw new NotImplementedException();
		}

		public KafViewModel? GetElement(KafSearchModel model)
		{
			throw new NotImplementedException();
		}

		public List<KafViewModel> GetFilteredList(KafSearchModel model)
		{
			throw new NotImplementedException();
		}

		public List<KafViewModel> GetFullList()
		{
			throw new NotImplementedException();
		}

		public KafViewModel? Insert(KafBindingModel model)
		{
			throw new NotImplementedException();
		}

		public KafViewModel? Update(KafBindingModel model)
		{
			throw new NotImplementedException();
		}
	}
}
