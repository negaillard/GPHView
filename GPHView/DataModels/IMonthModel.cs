using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataModels
{
	public interface IMonthModel : IId
	{
		DateTime dateStart { get; }
		DateTime dateFinish { get; }
		int HoursNum { get; }
		double SalaryPerMonth { get; }
		int AktId { get; }
	}
}
