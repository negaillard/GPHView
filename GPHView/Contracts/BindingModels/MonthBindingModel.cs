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
		public DateTime dateStart { get; set; }

		public DateTime dateFinish { get; set; }

		public int HoursNum {  get; set; }

		public double SalaryPerMonth {  get; set; }	

		public int Id { get; set; }

		public int AktId { get; set; }
	}
}
