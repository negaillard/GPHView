using DataModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Contracts.BindingModels
{
	public class MonthBindingModel : IMonthModel
	{
		public int HoursNum {  get; set; }

		public int SalaryPerMonth {  get; set; }	

		public int SalaryPerHour {get; set; }

		public int Number {get; set; }

		public int Id { get; set; }

		public int AktId { get; set; }
	}
}
