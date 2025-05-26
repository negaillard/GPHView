using DataModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Contracts.BindingModels
{
	public class WorkerBindingModel : IWorkerModel
	{
		public string Name { get; set; } = string.Empty;

		public string Post {get; set;} = string.Empty;

		public string Rank { get; set; } = string.Empty;

		public string PassportSeries { get; set; } = string.Empty;
		public string PassportNumber { get; set; } = string.Empty;
		public string PassportIssuedBy { get; set; } = string.Empty;
		public DateTime PassportIssueDate { get; set; }
		public string RegistrationAddress { get; set; } = string.Empty;
		public string INN { get; set; } = string.Empty;
		public string Email { get; set; } = string.Empty;

		public string BankName { get; set; } = string.Empty;
		public string BankBik { get; set; } = string.Empty;
		public string BankAccountNumber { get; set; } = string.Empty;
		public string BankCorrAccount { get; set; } = string.Empty;

		public int Id {get; set;}
	}
}
