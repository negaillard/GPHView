using Contracts.BindingModels;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AdminApp
{
	public partial class WorkerCreate : Form
	{
		public WorkerCreate()
		{
			InitializeComponent();
		}
		private async void btnSave_Click(object sender, EventArgs e)
		{
			try
			{
				var result = await APIClient.PostRequest<string>("api/worker", new WorkerBindingModel
				{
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
				MessageBox.Show(result);
				this.Close();
			}
			catch (Exception ex) {
				MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
			
		}
	}
}
