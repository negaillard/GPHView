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
			var result = await APIClient.PostRequest<string>("api/workers", new WorkerBindingModel
			{
				Name = txtName.Text.Trim(),
				Post = txtName.Text.Trim(),
				Rank = txtName.Text.Trim(),
			});

			MessageBox.Show(result);

			this.Close();
		}
	}
}
