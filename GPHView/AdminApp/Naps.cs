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

		private void Naps_Resize(object sender, EventArgs e)
		{
			if (WindowState == FormWindowState.Maximized)
			{
				ScaleControls();
			}
			else if (WindowState == FormWindowState.Normal)
			{
				ResetControlSizes();
			}
		}

		private void ScaleControls()
		{
			float xRatio = (float)ClientSize.Width / originalFormSize.Width;
			float yRatio = (float)ClientSize.Height / originalFormSize.Height;

			foreach (var pair in originalControlBounds)
			{
				var ctrl = pair.Key;
				var bounds = pair.Value;

				ctrl.SetBounds(
					(int)(bounds.X * xRatio),
					(int)(bounds.Y * yRatio),
					(int)(bounds.Width * xRatio),
					(int)(bounds.Height * yRatio)
				);
			}
		}

		private void ResetControlSizes()
		{
			foreach (var pair in originalControlBounds)
			{
				pair.Key.Bounds = pair.Value;
			}
		}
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
			originalFormSize = this.ClientSize;

			foreach (Control ctrl in Controls)
			{
				originalControlBounds[ctrl] = ctrl.Bounds;
			}
		}
	}
}
