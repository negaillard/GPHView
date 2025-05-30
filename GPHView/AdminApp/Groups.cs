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
	public partial class Groups : Form
	{
		private readonly int _napId;
		private List<GroupViewModel> _groups = new();

		public Groups(int napId)
		{
			_napId = napId;
			InitializeComponent();
		}

		private async void LoadData()
		{
			_groups = await APIClient.GetRequest<List<GroupViewModel>>($"api/group/ByNapId/{_napId}");
			lstGroups.DataSource = _groups;
			lstGroups.DisplayMember = "Name";
		}

		private void btnCreate_Click(object sender, EventArgs e)
		{
			var createForm = new GroupCreate(_napId);
			createForm.ShowDialog();
			LoadData();
		}

		private void btnEdit_Click(object sender, EventArgs e)
		{
			var selected = lstGroups.SelectedItem as GroupViewModel;
			if (selected != null)
			{
				var editForm = new GroupEdit(selected);
				editForm.ShowDialog();
				LoadData();
			}
		}

		private async void btnDelete_Click(object sender, EventArgs e)
		{
			try
			{
				var selected = lstGroups.SelectedItem as GroupViewModel;
				if (selected != null)
				{
					await APIClient.DeleteRequest($"api/group/{selected.Id}");
					LoadData();
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}
		private void Groups_Load(object sender, EventArgs e)
		{
			LoadData();
		}
	}
}
