using Contracts.BindingModels;
using Contracts.SearchModels;
using Contracts.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Contracts.BusinessLogicContracts
{
	public interface IMonthLogic
	{
		List<MonthViewModel>? ReadList(MonthSearchModel? model);
		MonthViewModel? ReadElement(MonthSearchModel model);
		bool Create(MonthBindingModel model);
		bool Update(MonthBindingModel model);
		bool Delete(MonthBindingModel model);

		MonthPdfData GetMonthData(int gphId);
	}
}
