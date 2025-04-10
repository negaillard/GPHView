using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataModels
{
	public interface IMonthModel
	{
		int HoursNum { get; }
		int SalaryPerMonth { get; }
		int SalaryPerHour { get; }
	}
}
