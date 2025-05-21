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
	public partial class AktForm : Form
	{
		private readonly int _gphId;
		public AktForm(int gphId)
		{
			InitializeComponent();
			_gphId = gphId;
		}

		private async void AktForm_Load(object sender, EventArgs e)
		{
			ConfigureGrid();
			var gph = await APIClient.GetRequest<GphViewModel>($"api/gph/{_gphId}");
			if (gph == null)
			{
				MessageBox.Show("ГПХ договор не найден");
				Close();
				return;
			}

			txtId.Text = gph.Id.ToString();
			txtWorker.Text = gph.WorkerName;
			txtStart.Text = gph.DateStart.ToShortDateString();
			txtFinish.Text = gph.DateFinish.ToShortDateString();

			// 2. Получаем список месяцев акта
			var akt = await APIClient.GetRequest<AktViewModel>($"api/akt/byGph/{gph.Id}");
			if (akt == null)
			{
				MessageBox.Show("Акт не найден");
				Close();
				return;
			}

			dgvMonths.DataSource = akt.Months;
		}

		private void ConfigureGrid()
		{
			dgvMonths.AutoGenerateColumns = false;
			dgvMonths.Columns.Clear();

			dgvMonths.Columns.Add(new DataGridViewTextBoxColumn
			{
				DataPropertyName = "dateStart",
				HeaderText = "Начало месяца"
			});

			dgvMonths.Columns.Add(new DataGridViewTextBoxColumn
			{
				DataPropertyName = "dateFinish",
				HeaderText = "Конец месяца"
			});

			dgvMonths.Columns.Add(new DataGridViewTextBoxColumn
			{
				DataPropertyName = "HoursNum",
				HeaderText = "Часы"
			});

			dgvMonths.Columns.Add(new DataGridViewTextBoxColumn
			{
				DataPropertyName = "SalaryPerMonth",
				HeaderText = "Зарплата"
			});
		}
	}
}
