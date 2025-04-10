using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataModels
{
	public interface IAktModel : IId
	{
		int GphId { get; }
		List<IMonthModel> Months { get; }
	}
}
