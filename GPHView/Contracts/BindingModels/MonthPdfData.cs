using Contracts.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Contracts.BindingModels
{
	public class MonthPdfData
	{
		public int MonthId { get; set; }
		public int GphId { get; set; }
		public double SalaryPerMonth { get; set; }
		public string WorkerName { get; set; } = string.Empty;
		public string WorkerRegistrationAddress { get; set; } = string.Empty;

		public DateTime gphDateStart { get; set; }
		public DateTime dateStart { get; set; }
		public DateTime dateFinish { get; set; }
		public DateTime dateSign { get; set; }

		public string Inn { get; set; } = string.Empty;
		public string PassportSeries { get; set; } = string.Empty;
		public string PassportNumber { get; set; } = string.Empty;
		public string PassportIssuedBy { get; set; } = string.Empty;
		public DateTime PassportIssueDate { get; set; }
		public string BankName { get; set; } = string.Empty;
		public string BankBik { get; set; } = string.Empty;
		public string BankAccountNumber { get; set; } = string.Empty;
		public string BankCorrAccount { get; set; } = string.Empty;
	}
}
