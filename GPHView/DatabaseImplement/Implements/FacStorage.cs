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
	public class FacStorage : IFacStorage
	{
		public FacViewModel? Delete(FacBindingModel model)
		{
			throw new NotImplementedException();
		}

		public FacViewModel? GetElement(FacSearchModel model)
		{
			throw new NotImplementedException();
		}

		public List<FacViewModel> GetFilteredList(FacSearchModel model)
		{
			throw new NotImplementedException();
		}

		public List<FacViewModel> GetFullList()
		{
			throw new NotImplementedException();
		}

		public FacViewModel? Insert(FacBindingModel model)
		{
			throw new NotImplementedException();
		}

		public FacViewModel? Update(FacBindingModel model)
		{
			throw new NotImplementedException();
		}
	}
}
