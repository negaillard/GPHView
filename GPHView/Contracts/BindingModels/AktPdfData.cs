using Contracts.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Contracts.BindingModels
{
	public class AktPdfData
	{
		public int GphId { get; set; }
		public string WorkerName { get; set; } = string.Empty;
		public string WorkerPost { get; set; } = string.Empty;
		public string WorkerRank { get; set; } = string.Empty;
		public DateTime DateStart { get; set; }
		public DateTime DateFinish { get; set; }
		public int Hours { get; set; }
		public double SalaryPerHour { get; set; }
		public List<MonthViewModel> Months { get; set; } = new();
	}
}
