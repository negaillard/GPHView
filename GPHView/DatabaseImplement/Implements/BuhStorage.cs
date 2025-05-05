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
	public class BuhStorage : IBuhStorage
	{
		public BuhViewModel? Delete(BuhBindingModel model)
		{
			throw new NotImplementedException();
		}

		public BuhViewModel? GetElement(BuhSearchModel model)
		{
			throw new NotImplementedException();
		}

		public List<BuhViewModel> GetFilteredList(BuhSearchModel model)
		{
			throw new NotImplementedException();
		}

		public List<BuhViewModel> GetFullList()
		{
			throw new NotImplementedException();
		}

		public BuhViewModel? Insert(BuhBindingModel model)
		{
			throw new NotImplementedException();
		}

		public BuhViewModel? Update(BuhBindingModel model)
		{
			throw new NotImplementedException();
		}
	}
}
