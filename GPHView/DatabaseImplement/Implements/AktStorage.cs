using Contracts.BindingModels;
using Contracts.BusinessLogicContracts;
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
	public class AktStorage : IAktStorage
	{
		public AktViewModel? Delete(AktBindingModel model)
		{
			throw new NotImplementedException();
		}

		public AktViewModel? GetElement(AktSearchModel model)
		{
			throw new NotImplementedException();
		}

		public List<AktViewModel> GetFilteredList(AktSearchModel model)
		{
			throw new NotImplementedException();
		}

		public List<AktViewModel> GetFullList()
		{
			throw new NotImplementedException();
		}

		public AktViewModel? Insert(AktBindingModel model)
		{
			throw new NotImplementedException();
		}

		public AktViewModel? Update(AktBindingModel model)
		{
			throw new NotImplementedException();
		}
	}
}
