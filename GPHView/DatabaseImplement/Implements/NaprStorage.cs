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
	public class NaprStorage : INapStorage
	{
		public NapViewModel? Delete(NapBindingModel model)
		{
			throw new NotImplementedException();
		}

		public NapViewModel? GetElement(NapSearchModel model)
		{
			throw new NotImplementedException();
		}

		public List<NapViewModel> GetFilteredList(NapSearchModel model)
		{
			throw new NotImplementedException();
		}

		public List<NapViewModel> GetFullList()
		{
			throw new NotImplementedException();
		}

		public NapViewModel? Insert(NapBindingModel model)
		{
			throw new NotImplementedException();
		}

		public NapViewModel? Update(NapBindingModel model)
		{
			throw new NotImplementedException();
		}
	}
}
