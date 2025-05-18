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

namespace AdminApp
{
	public partial class BuhEdit : Form
	{
		private readonly BuhViewModel buh;
		public BuhEdit(BuhViewModel buh)
		{
			InitializeComponent();
			this.buh = buh;
			txtLogin.Text = buh.Login;
		}

		private async void btnSave_Click(object sender, EventArgs e)
		{
			await APIClient.PutRequest("api/buhs", new BuhBindingModel
			{
				Id = buh.Id,
				Login = txtLogin.Text.Trim(),
			});

			this.Close();
		}

		private void btnChangePassword_Click(object sender, EventArgs e)
		{
			new BuhChangePassword(buh).ShowDialog();
		}
	}
}
