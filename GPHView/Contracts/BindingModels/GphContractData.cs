using Contracts.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Contracts.BindingModels
{
	public class GphContractData
	{
		public int GphId { get; set; }
		public string FacultyName { get; set; } = string.Empty;
		public string KafName { get; set; } = string.Empty;
		public string NapName { get; set; } = string.Empty;
		public string WorkerName { get; set; } = string.Empty;
		public string WorkerPost { get; set; } = string.Empty;
		public string WorkerRank { get; set; } = string.Empty;
		public string SubjectName { get; set; } = string.Empty;
		public string WorkerRegistrationAddress { get; set; } = string.Empty;

		public List<string> GroupNames { get; set; } = new();
		public DateTime DateStart { get; set; }
		public DateTime DateSign { get; set; }
		public DateTime DateFinish { get; set; }
		public List<MonthViewModel> Months { get; set; } = new();
		public double SalaryPerHour { get; set; }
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
