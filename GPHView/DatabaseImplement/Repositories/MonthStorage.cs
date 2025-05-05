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
	public class MonthStorage : IMonthStorage
	{
		public MonthViewModel? Delete(MonthBindingModel model)
		{
			throw new NotImplementedException();
		}

		public MonthViewModel? GetElement(MonthSearchModel model)
		{
			throw new NotImplementedException();
		}

		public List<MonthViewModel> GetFilteredList(MonthSearchModel model)
		{
			throw new NotImplementedException();
		}

		public List<MonthViewModel> GetFullList()
		{
			throw new NotImplementedException();
		}

		public MonthViewModel? Insert(MonthBindingModel model)
		{
			throw new NotImplementedException();
		}

		public MonthViewModel? Update(MonthBindingModel model)
		{
			throw new NotImplementedException();
		}
	}
}
