using Contracts.BindingModels;
using Contracts.ViewModels;
using DatabaseImplement.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace AdminApp
{
	public partial class WorkerEdit : Form
	{
		private readonly WorkerViewModel worker;
		public WorkerEdit(WorkerViewModel worker)
		{
			InitializeComponent();
			this.worker = worker;
			txtName.Text = worker.Name;
			txtPost.Text = worker.Post;
			txtRank.Text = worker.Rank;
			txtPassportSeries.Text = worker.PassportSeries;
			txtPassportNumber.Text = worker.PassportNumber;
			txtPassportIssuedBy.Text = worker.PassportIssuedBy;
			dtPassportIssueDate.Value = worker.PassportIssueDate;
			txtAddress.Text = worker.RegistrationAddress;
			txtINN.Text = worker.INN;
			txtBank.Text = worker.BankName;
			txtBik.Text = worker.BankBik;
			txtBankAccount.Text = worker.BankAccountNumber;
			txtCorrAccount.Text = worker.BankCorrAccount;
			txtEmail.Text = worker.Email;
		}

		private async void btnSave_Click(object sender, EventArgs e)
		{
			try
			{
				await APIClient.PutRequest("api/worker", new WorkerBindingModel
				{
					Id = worker.Id,
					Name = txtName.Text.Trim(),
					Post = txtPost.Text.Trim(),
					Rank = txtRank.Text.Trim(),
					PassportSeries = txtPassportSeries.Text.Trim(),
					PassportNumber = txtPassportNumber.Text.Trim(),
					PassportIssuedBy = txtPassportIssuedBy.Text.Trim(),
					PassportIssueDate = dtPassportIssueDate.Value.Date,
					RegistrationAddress = txtAddress.Text.Trim(),
					INN = txtINN.Text.Trim(),
					Email = txtEmail.Text.Trim(),
					BankName = txtBank.Text.Trim(),
					BankBik = txtBik.Text.Trim(),
					BankAccountNumber = txtBankAccount.Text.Trim(),
					BankCorrAccount = txtCorrAccount.Text.Trim()
				});
				MessageBox.Show("Изменения применены");
				this.Close();
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		private void btnReport_Click(object sender, EventArgs e)
		{
			new ReportDates( null, null, worker.Id).ShowDialog();
		}
	}
}