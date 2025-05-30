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
	public partial class BuhCreate : Form
	{
		public BuhCreate()
		{
			InitializeComponent();
		}

		private async void btnSave_Click(object sender, EventArgs e)
		{
			try
			{
				var result = await APIClient.PostRequest<string>("api/buh", new BuhBindingModel
				{
					Login = txtLogin.Text.Trim(),
					Password = txtPassword.Text.Trim(),
				});
				MessageBox.Show(result);
			}
			catch (Exception ex) { MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error); }

			this.Close();
		}
	}
}
