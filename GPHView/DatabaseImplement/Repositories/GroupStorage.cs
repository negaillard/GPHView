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
	public class GroupStorage : IGroupStorage
	{
		public GroupViewModel? Delete(GroupBindingModel model)
		{
			throw new NotImplementedException();
		}

		public GroupViewModel? GetElement(GroupSearchModel model)
		{
			throw new NotImplementedException();
		}

		public List<GroupViewModel> GetFilteredList(GroupSearchModel model)
		{
			throw new NotImplementedException();
		}

		public List<GroupViewModel> GetFullList()
		{
			throw new NotImplementedException();
		}

		public GroupViewModel? Insert(GroupBindingModel model)
		{
			throw new NotImplementedException();
		}

		public GroupViewModel? Update(GroupBindingModel model)
		{
			throw new NotImplementedException();
		}
	}
}
