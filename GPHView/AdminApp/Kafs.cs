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
	public partial class Kafs : Form
	{
		private readonly int _facId;
		private List<KafViewModel> _kafs = new();

		public Kafs(int facId)
		{
			_facId = facId;
			InitializeComponent();
		}

		private void Kafs_Resize(object sender, EventArgs e)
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

		private async void LoadData()
		{
			_kafs = await APIClient.GetRequest<List<KafViewModel>>($"api/kaf/ByFacId/{_facId}");
			lstKafs.DataSource = _kafs;
			lstKafs.DisplayMember = "Name";
		}

		private void btnCreate_Click(object sender, EventArgs e)
		{
			var createForm = new KafCreate(_facId);
			createForm.ShowDialog();
			LoadData();
		}

		private void btnEdit_Click(object sender, EventArgs e)
		{
			var selected = lstKafs.SelectedItem as KafViewModel;
			if (selected != null)
			{
				var editForm = new KafEdit(selected);
				editForm.ShowDialog();
				LoadData();
			}
		}

		private async void btnDelete_Click(object sender, EventArgs e)
		{
			try
			{
				var selected = lstKafs.SelectedItem as KafViewModel;
				if (selected != null)
				{
					await APIClient.DeleteRequest($"api/kaf/{selected.Id}");
					LoadData();
				}
			}
			catch (Exception ex) { MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error); }
		}

		private void btnNaps_Click(object sender, EventArgs e)
		{
			var selected = lstKafs.SelectedItem as KafViewModel;
			if (selected != null)
			{
				var napForm = new Naps(selected.Id);
				napForm.FormClosed += (s, args) => this.Show(); // вернуться после закрытия
				napForm.Show();
				this.Hide();
			}
		}

		private void Kafs_Load(object sender, EventArgs e)
		{
			LoadData();
			originalFormSize = this.ClientSize;

			foreach (Control ctrl in Controls)
			{
				originalControlBounds[ctrl] = ctrl.Bounds;
			}
		}

		private void btnReport_Click(object sender, EventArgs e)
		{
			var selected = lstKafs.SelectedItem as KafViewModel;
			if (selected == null)
			{
				MessageBox.Show("Не выбран факультет");
				return;
			}

			new ReportDates(null, selected.Id, null).ShowDialog();
		}
	}
}
