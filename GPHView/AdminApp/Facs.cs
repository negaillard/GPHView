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
	public partial class Facs : Form
	{
		private List<FacViewModel> faculties;

		public Facs()
		{
			InitializeComponent();
			LoadData();
		}

		private async void LoadData()
		{
			faculties = await APIClient.GetRequest<List<FacViewModel>>("api/faculties");
			lstFacs.DataSource = faculties;
			lstFacs.DisplayMember = "Name";
		}

		private void btnCreate_Click(object sender, EventArgs e)
		{
			new FacCreate().ShowDialog();
			LoadData();
		}

		private void btnEdit_Click(object sender, EventArgs e)
		{
			var selected = lstFacs.SelectedItem as FacViewModel;
			if (selected != null)
			{
				new FacEdit(selected).ShowDialog();
				LoadData();
			}
		}

		private async void btnDelete_Click(object sender, EventArgs e)
		{
			var selected = lstFacs.SelectedItem as FacViewModel;
			if (selected != null)
			{
				await APIClient.DeleteRequest($"api/faculties/{selected.Id}");
				LoadData();
			}
		}

		private void btnDepartments_Click(object sender, EventArgs e)
		{
			var selected = lstFacs.SelectedItem as FacViewModel;
			if (selected != null)
			{
				var kafForm = new Kafs(selected.Id);
				kafForm.FormClosed += (s, args) => this.Show(); // вернуться после закрытия
				kafForm.Show();
				this.Hide();
			}
		}
	}
}
