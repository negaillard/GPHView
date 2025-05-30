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
	public partial class Subjects : Form
	{
		private readonly int _napId;
		private List<SubjectViewModel> _subjects = new();

		public Subjects(int napId)
		{
			_napId = napId;
			InitializeComponent();
		}

		private async void LoadData()
		{
			_subjects = await APIClient.GetRequest<List<SubjectViewModel>>($"api/subject/ByNapId/{_napId}");
			lstSubjects.DataSource = _subjects;
			lstSubjects.DisplayMember = "Name";
		}

		private void btnCreate_Click(object sender, EventArgs e)
		{
			var createForm = new SubjectCreate(_napId);
			createForm.ShowDialog();
			LoadData();
		}

		private void btnEdit_Click(object sender, EventArgs e)
		{
			var selected = lstSubjects.SelectedItem as SubjectViewModel;
			if (selected != null)
			{
				var editForm = new SubjectEdit(selected);
				editForm.ShowDialog();
				LoadData();
			}
		}

		private async void btnDelete_Click(object sender, EventArgs e)
		{
			try
			{
				var selected = lstSubjects.SelectedItem as SubjectViewModel;
				if (selected != null)
				{
					await APIClient.DeleteRequest($"api/subject/{selected.Id}");
					LoadData();
				}
			}
			catch (Exception ex) {
				MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		private void Subjects_Load(object sender, EventArgs e)
		{
			LoadData();
		}
	}
}
