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
			var result = await APIClient.GetRequest<PaginatedResult<GphViewModel>>(
				$"api/gph/search?query={_currentQuery}&page={_page}&pageSize={PageSize}");
			if (result == null)
				_totalPages = 0;

			_totalPages = result.TotalPages;
			dgvGphs.DataSource = result.Items;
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

		private void dgvGphs_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
		{
			if (e.RowIndex >= 0)
			{
				var gph = dgvGphs.Rows[e.RowIndex].DataBoundItem as GphViewModel;
				if (gph != null)
				{
					new GphEdit(gph).ShowDialog();
					LoadData();
				}
			}
		}

		private void btnCreate_Click(object sender, EventArgs e)
		{
			new GphCreate().ShowDialog();
			LoadData();
		}

	}
}
