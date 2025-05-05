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
	public class GphStorage : IGphStorage
	{
		public GphViewModel? Delete(GphBindingModel model)
		{
			throw new NotImplementedException();
		}

		public GphViewModel? GetElement(GphSearchModel model)
		{
			throw new NotImplementedException();
		}

		public List<GphViewModel> GetFilteredList(GphSearchModel model)
		{
			throw new NotImplementedException();
		}

		public List<GphViewModel> GetFullList()
		{
			throw new NotImplementedException();
		}

		public GphViewModel? Insert(GphBindingModel model)
		{
			throw new NotImplementedException();
		}

		public GphViewModel? Update(GphBindingModel model)
		{
			throw new NotImplementedException();
		}
	}
}
