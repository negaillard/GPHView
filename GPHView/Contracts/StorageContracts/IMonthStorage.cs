using Contracts.BindingModels;
using Contracts.SearchModels;
using Contracts.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Contracts.StorageContracts
{
	public interface IMonthStorage
	{
		List<MonthViewModel> GetFullList();
		List<MonthViewModel> GetFilteredList(MonthSearchModel model);
		MonthViewModel? GetElement(MonthSearchModel model);
		MonthViewModel? Insert(MonthBindingModel model);
		MonthViewModel? Update(MonthBindingModel model);
		MonthViewModel? Delete(MonthBindingModel model);
	}
}
