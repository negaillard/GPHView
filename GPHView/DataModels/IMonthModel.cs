using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataModels
{
	public interface IMonthModel : IId
	{
		int Number { get; }
		int HoursNum { get; }
		double SalaryPerMonth { get; }
		double SalaryPerHour { get; }
		int AktId { get; }
	}
}
