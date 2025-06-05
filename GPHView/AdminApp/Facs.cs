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
		private List<FacViewModel>? facs;

		public Facs()
		{
			InitializeComponent();
			LoadData();
		}
		private void Facs_Load(object sender, EventArgs e)
		{
			originalFormSize = this.ClientSize;

			foreach (Control ctrl in Controls)
			{
				originalControlBounds[ctrl] = ctrl.Bounds;
			}
		}

		private void Facs_Resize(object sender, EventArgs e)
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
			facs = await APIClient.GetRequest<List<FacViewModel>>("api/fac");
			lstFacs.DataSource = facs;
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
			try
			{
				var selected = lstFacs.SelectedItem as FacViewModel;
				if (selected != null)
				{
					await APIClient.DeleteRequest($"api/fac/{selected.Id}");
					LoadData();
				}
			}
			catch (Exception ex){
				MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		private void btnKafs_Click(object sender, EventArgs e)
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

		private void btnReport_Click(object sender, EventArgs e)
		{
			var selected = lstFacs.SelectedItem as FacViewModel;
			if (selected == null)
			{
				MessageBox.Show("Не выбран факультет");
				return;
			}

			new ReportDates(selected.Id, null, null).ShowDialog();
		}
	}
}
