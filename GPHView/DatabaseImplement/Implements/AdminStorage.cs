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
	public class AdminStorage : IAdminStorage
	{
		public AdminViewModel? Delete(AdminBindingModel model)
		{
			throw new NotImplementedException();
		}

		public AdminViewModel? GetElement(AdminSearchModel model)
		{
			throw new NotImplementedException();
		}

		public List<AdminViewModel> GetFilteredList(AdminSearchModel model)
		{
			throw new NotImplementedException();
		}

		public List<AdminViewModel> GetFullList()
		{
			throw new NotImplementedException();
		}

		public AdminViewModel? Insert(AdminBindingModel model)
		{
			throw new NotImplementedException();
		}

		public AdminViewModel? Update(AdminBindingModel model)
		{
			throw new NotImplementedException();
		}
	}
}
