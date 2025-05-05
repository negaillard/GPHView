using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Contracts.SearchModels
{
	public class MonthSearchModel
	{
		public int? HoursNum { get; set; }

		public int? SalaryPerMonth { get; set; }

		public int? SalaryPerHour { get; set; }

		public int? Id { get; set; }
		public int? AktId { get; set; }
	}
}
