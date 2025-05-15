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
			await APIClient.PutRequest("api/workers", new WorkerBindingModel
			{
				Id = worker.Id,
				Name = txtName.Text.Trim(),
				Post = txtPost.Text.Trim(),
				Rank = txtRank.Text.Trim(),
			});

			this.Close();
		}
	}
}