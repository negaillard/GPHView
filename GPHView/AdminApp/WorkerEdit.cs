using Contracts.BindingModels;
using Contracts.ViewModels;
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
		}

		private async void btnSave_Click(object sender, EventArgs e)
		{
			await APIClient.PutRequest("api/worker", new WorkerBindingModel
			{
				Id = worker.Id,
				Name = txtName.Text.Trim(),
				Post = txtPost.Text.Trim(),
				Rank = txtRank.Text.Trim(),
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

			this.Close();
		}
	}
}