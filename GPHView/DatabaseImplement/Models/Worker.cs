using Contracts.BindingModels;
using Contracts.ViewModels;
using DataModels;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DatabaseImplement.Models
{
	public class Worker : IWorkerModel
	{
		public int Id { get; private set; }
		[Required]
		public string Name { get; set; } = string.Empty;
		[Required]
		public string Post { get; set; } = string.Empty;
		[Required]
		public string Rank { get; set; } = string.Empty;

		[Required]
		public string PassportSeries { get; set; } = string.Empty;
		[Required]
		public string PassportNumber { get; set; } = string.Empty;
		[Required]
		public string PassportIssuedBy { get; set; } = string.Empty;
		[Required]
		public DateTime PassportIssueDate { get; set; }
		[Required]
		public string RegistrationAddress { get; set; } = string.Empty;
		[Required]
		public string INN { get; set; } = string.Empty;
		[Required]
		public string Email { get; set; } = string.Empty;

		[Required]
		public string BankName { get; set; } = string.Empty;
		[Required]
		public string BankBik { get; set; } = string.Empty;
		[Required]
		public string BankAccountNumber { get; set; } = string.Empty;
		[Required]
		public string BankCorrAccount { get; set; } = string.Empty;



		[ForeignKey("WorkerId")]
		public virtual List<Gph> Gphs { get; set; } = new();

		public static Worker? Create(WorkerBindingModel model)
		{
			if (model == null)
			{
				return null;
			}
			return new Worker()
			{
				Id = model.Id,
				Name = model.Name,
				Post = model.Post,
				Rank = model.Rank,
				PassportSeries = model.PassportSeries,
				PassportNumber = model.PassportNumber,
				PassportIssueDate = model.PassportIssueDate,
				PassportIssuedBy = model.PassportIssuedBy,
				RegistrationAddress = model.RegistrationAddress,
				INN = model.INN,
				Email = model.Email,
				BankName = model.BankName,
				BankBik = model.BankBik,
				BankAccountNumber = model.BankAccountNumber,
				BankCorrAccount = model.BankCorrAccount,
			};
		}
		public static Worker Create(WorkerViewModel model)
		{
			return new Worker
			{
				Id = model.Id,
				Name = model.Name,
				Post = model.Post,
				Rank = model.Rank,
				PassportSeries = model.PassportSeries,
				PassportNumber = model.PassportNumber,
				PassportIssueDate = model.PassportIssueDate,
				PassportIssuedBy = model.PassportIssuedBy,
				RegistrationAddress = model.RegistrationAddress,
				INN = model.INN,
				Email = model.Email,
				BankName = model.BankName,
				BankBik = model.BankBik,
				BankAccountNumber = model.BankAccountNumber,
				BankCorrAccount = model.BankCorrAccount,
			};
		}
		public void Update(WorkerBindingModel model)
		{
			if (model == null)
			{
				return;
			}
			Name = model.Name;
			Post = model.Post;
			Rank = model.Rank;
			PassportSeries = model.PassportSeries;
			PassportNumber = model.PassportNumber;
			PassportIssueDate = model.PassportIssueDate;
			PassportIssuedBy = model.PassportIssuedBy;
			RegistrationAddress = model.RegistrationAddress;
			INN = model.INN;
			Email = model.Email;
			BankName = model.BankName;
			BankBik = model.BankBik;
			BankAccountNumber = model.BankAccountNumber;
			BankCorrAccount = model.BankCorrAccount;
		}
		public WorkerViewModel GetViewModel => new()
		{
			Id = Id,
			Name = Name,
			Post = Post,
			Rank = Rank,
			PassportSeries = PassportSeries,
			PassportNumber = PassportNumber,
			PassportIssueDate = PassportIssueDate,
			PassportIssuedBy= PassportIssuedBy,
			RegistrationAddress = RegistrationAddress,
			INN = INN,
			Email = Email,
			BankName = BankName,
			BankBik = BankBik,
			BankAccountNumber= BankAccountNumber,
			BankCorrAccount= BankCorrAccount,
		};
	}
}
