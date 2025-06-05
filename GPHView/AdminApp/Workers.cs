using Contracts.SearchModels;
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
	public partial class Workers : Form
	{
		private int _page = 1;
		private const int PageSize = 20;
		private int _totalPages = 1;
		private string _currentQuery = string.Empty;
		public Workers()
		{
			InitializeComponent();
			ConfigureGrid();
			LoadData();
		}

		private void Workers_Load(object sender, EventArgs e)
		{
			originalFormSize = this.ClientSize;

			foreach (Control ctrl in Controls)
			{
				originalControlBounds[ctrl] = ctrl.Bounds;
			}
		}

		private void Workers_Resize(object sender, EventArgs e)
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
			var result = await APIClient.GetRequest<PaginatedResult<WorkerViewModel>>(
				$"api/worker/search?query={_currentQuery}&page={_page}&pageSize={PageSize}");
			if (result == null)
				_totalPages = 0;

			_totalPages = result.TotalPages;
			dgvWorkers.DataSource = result.Items;
			lblPageInfo.Text = $"Страница {_page} из {_totalPages}";
			btnPrevPage.Enabled = _page > 1;
			btnNextPage.Enabled = _page < _totalPages;
		}

		private void btnSearch_Click(object sender, EventArgs e)
		{
			_currentQuery = txtSearch.Text.Trim();
			_page = 1;
			LoadData();
		}

		private void btnPrevPage_Click(object sender, EventArgs e)
		{
			if (_page > 1)
			{
				_page--;
				LoadData();
			}
		}

		private void btnNextPage_Click(object sender, EventArgs e)
		{
			if (_page < _totalPages)
			{
				_page++;
				LoadData();
			}
		}

		private void dgvWorkers_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
		{
			if (e.RowIndex >= 0)
			{
				var worker = dgvWorkers.Rows[e.RowIndex].DataBoundItem as WorkerViewModel;
				if (worker != null)
				{
					new WorkerEdit(worker).ShowDialog();
					LoadData();
				}
			}
		}

		private void btnCreate_Click(object sender, EventArgs e)
		{
			new WorkerCreate().ShowDialog();
			LoadData();
		}

		private void ConfigureGrid()
		{
			dgvWorkers.AutoGenerateColumns = false;
			dgvWorkers.Columns.Clear();

			dgvWorkers.Columns.Add(new DataGridViewTextBoxColumn
			{
				DataPropertyName = "Name",
				HeaderText = "ФИО",
				Width = 250
			});
			dgvWorkers.Columns.Add(new DataGridViewTextBoxColumn
			{
				DataPropertyName = "Post",
				HeaderText = "Должность",
				Width = 150
			});
			dgvWorkers.Columns.Add(new DataGridViewTextBoxColumn
			{
				DataPropertyName = "Rank",
				HeaderText = "Звание",
				Width = 150
			});
		}
	}
}
