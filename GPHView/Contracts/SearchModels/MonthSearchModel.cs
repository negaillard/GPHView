using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Contracts.SearchModels
{
	public class MonthSearchModel
	{
		public int? Number {  get; set; }
		public int? HoursNum { get; set; }

		public double? SalaryPerMonth { get; set; }

		public double? SalaryPerHour { get; set; }

		public int? Id { get; set; }
		public int? AktId { get; set; }
	}
}
