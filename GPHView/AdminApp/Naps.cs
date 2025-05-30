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
	public partial class Naps : Form
	{
		private readonly int _kafId;
		private List<NapViewModel> _naps = new();

		public Naps(int kafId)
		{
			_kafId = kafId;
			InitializeComponent();
		}

		private async void LoadData()
		{
			_naps = await APIClient.GetRequest<List<NapViewModel>>($"api/nap/ByKafId/{_kafId}");
			lstNaps.DataSource = _naps;
			lstNaps.DisplayMember = "Name";
		}

		private void btnCreate_Click(object sender, EventArgs e)
		{
			var createForm = new NapCreate(_kafId);
			createForm.ShowDialog();
			LoadData();
		}

		private void btnEdit_Click(object sender, EventArgs e)
		{
			var selected = lstNaps.SelectedItem as NapViewModel;
			if (selected != null)
			{
				var editForm = new NapEdit(selected);
				editForm.ShowDialog();
				LoadData();
			}
		}

		private async void btnDelete_Click(object sender, EventArgs e)
		{
			try
			{
				var selected = lstNaps.SelectedItem as NapViewModel;
				if (selected != null)
				{
					await APIClient.DeleteRequest($"api/nap/{selected.Id}");
					LoadData();
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		private void btnSubjects_Click(object sender, EventArgs e)
		{
			var selected = lstNaps.SelectedItem as NapViewModel;
			if (selected != null)
			{
				var subjectForm = new Subjects(selected.Id);
				subjectForm.FormClosed += (s, args) => this.Show(); // вернуться после закрытия
				subjectForm.Show();
				this.Hide();
			}
		}

		private void btnGroups_Click(object sender, EventArgs e)
		{
			var selected = lstNaps.SelectedItem as NapViewModel;
			if (selected != null)
			{
				var groupForm = new Groups(selected.Id);
				groupForm.FormClosed += (s, args) => this.Show(); // вернуться после закрытия
				groupForm.Show();
				this.Hide();
			}
		}

		private void Naps_Load(object sender, EventArgs e)
		{
			LoadData();
		}
	}
}
