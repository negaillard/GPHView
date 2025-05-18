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
			var result = await APIClient.PostRequest<string>("api/buhs", new BuhBindingModel
			{
				Login = txtLogin.Text.Trim(),
				Password = txtPassword.Text.Trim(),
			});

			MessageBox.Show(result);

			this.Close();
		}
	}
}
