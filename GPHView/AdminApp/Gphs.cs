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
	public partial class Gphs : Form
	{
		private int _page = 1;
		private const int PageSize = 20;
		private int _totalPages = 1;
		private string _currentQuery = string.Empty;
		public Gphs()
		{
			InitializeComponent();
			LoadData();
		}

		private void Gphs_Load(object sender, EventArgs e)
		{
			originalFormSize = this.ClientSize;

			foreach (Control ctrl in Controls)
			{
				originalControlBounds[ctrl] = ctrl.Bounds;
			}
		}

		private void Gphs_Resize(object sender, EventArgs e)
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
			ConfigureGrid();
			string searchText = txtSearch.Text.Trim();
			bool? status = cbOnlyActive.Checked ? true : null;

			var result = await APIClient.GetRequest<PaginatedResult<GphViewModel>>(
				$"api/gph/search?" +
				$"generalQuery={searchText}" +
				$"&status={(status.HasValue ? status.ToString() : "")}" +
				$"&page={_page}" +
				$"&pageSize={PageSize}");

			dgvGphs.DataSource = result.Items;

			_totalPages = result.TotalPages;
			lblPageInfo.Text = $"Страница {_page} из {_totalPages}";
			btnPrevPage.Enabled = _page > 1;
			btnNextPage.Enabled = _page < _totalPages;
		}

		private void btnSearch_Click(object sender, EventArgs e)
		{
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

		private void dgvGphs_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
		{
			if (e.RowIndex >= 0)
			{
				var gph = dgvGphs.Rows[e.RowIndex].DataBoundItem as GphViewModel;
				if (gph != null)
				{
					var gphViewForm = new GphViewForm(gph.Id);
					gphViewForm.FormClosed += (s, args) => this.Show(); // вернуться после закрытия
					gphViewForm.Show();
					this.Hide();
					LoadData();
				}
			}
		}

		private void btnCreate_Click(object sender, EventArgs e)
		{
			var gphCreateForm = new GphCreate();
			gphCreateForm.FormClosed += (s, args) => this.Show(); // вернуться после закрытия
			gphCreateForm.Show();
			gphCreateForm.FormClosed += (s, args) =>
			{
				// Тут обновляем данные на текущей форме
				LoadData(); // или любой твой метод обновления UI
			};
			this.Hide();
			LoadData();
		}

		private void ConfigureGrid()
		{
			dgvGphs.AutoGenerateColumns = false;
			dgvGphs.Columns.Clear();

			dgvGphs.Columns.Add(new DataGridViewTextBoxColumn
			{
				DataPropertyName = "Id",
				HeaderText = "Номер договора"
			});
			dgvGphs.Columns.Add(new DataGridViewTextBoxColumn
			{
				DataPropertyName = "WorkerName",
				HeaderText = "Работник"
			});
			dgvGphs.Columns.Add(new DataGridViewTextBoxColumn
			{
				DataPropertyName = "SubjectName",
				HeaderText = "Предмет"
			});
			dgvGphs.Columns.Add(new DataGridViewTextBoxColumn
			{
				DataPropertyName = "GroupNamesDisplay",
				HeaderText = "Группы"
			});
			dgvGphs.Columns.Add(new DataGridViewTextBoxColumn
			{
				DataPropertyName = "DateStart",
				HeaderText = "Начало"
			});
			dgvGphs.Columns.Add(new DataGridViewTextBoxColumn
			{
				DataPropertyName = "DateFinish",
				HeaderText = "Окончание"
			});
		}
	}
}
