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
		private async void LoadData()
		{
			ConfigureGrid();
			string searchText = txtSearch.Text.Trim();
			bool? status = cbOnlyActive.Checked ? true : null;

			var result = await APIClient.GetRequest<PaginatedResult<GphViewModel>>(
				$"api/gph/search?" +
				$"workerName={searchText}" +
				$"&subjectName={searchText}" +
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
			this.Hide();
			LoadData();
		}
		// запасной метод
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
