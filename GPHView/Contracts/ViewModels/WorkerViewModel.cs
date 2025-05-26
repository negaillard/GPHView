using DataModels;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Contracts.ViewModels
{
	public class WorkerViewModel : IWorkerModel
	{
		[DisplayName("Имя работника")]
		public string Name { get; set; } = string.Empty;
		[DisplayName("Должность")]
		public string Post {get; set; } = string.Empty;
		[DisplayName("Звание")]
		public string Rank {get; set; } = string.Empty;



		[DisplayName("Серия паспорта")]
		public string PassportSeries { get; set; } = string.Empty;
		[DisplayName("Номер Паспорта")]
		public string PassportNumber { get; set; } = string.Empty;
		[DisplayName("Паспорт Выдан")]
		public string PassportIssuedBy { get; set; } = string.Empty;
		[DisplayName("Дата выдачи")]
		public DateTime PassportIssueDate { get; set; }
		[DisplayName("Адрес регистрации")]
		public string RegistrationAddress { get; set; } = string.Empty;
		[DisplayName("ИНН")]
		public string INN { get; set; } = string.Empty;
		[DisplayName("Email")]
		public string Email { get; set; } = string.Empty;
		[DisplayName("Банк")]
		public string BankName { get; set; } = string.Empty;
		[DisplayName("БИК")]
		public string BankBik { get; set; } = string.Empty;
		[DisplayName("Расчётный счёт (Р/С)")]
		public string BankAccountNumber { get; set; } = string.Empty;
		[DisplayName("Корреспондентский счёт (К/С)")]
		public string BankCorrAccount { get; set; } = string.Empty;


		public int Id {get; set; }
	}
}
