using Contracts.BindingModels;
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
		private void AktForm_Resize(object sender, EventArgs e)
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

			var akt = await APIClient.GetRequest<AktViewModel>($"api/akt/byGph/{gph.Id}");
			if (akt == null)
			{
				MessageBox.Show("Акт не найден");
				Close();
				return;
			}

			

			// Привязка данных
			dgvMonths.DataSource = akt.Months;

			// Сохраняем размеры
			originalFormSize = this.ClientSize;
			foreach (Control ctrl in Controls)
			{
				originalControlBounds[ctrl] = ctrl.Bounds;
			}
		}

		private void ConfigureGrid()
		{
			dgvMonths.AutoGenerateColumns = false;
			dgvMonths.Columns.Clear();
			dgvMonths.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

			dgvMonths.Columns.Add(new DataGridViewTextBoxColumn
			{
				DataPropertyName = "dateStart",
				HeaderText = "Начало месяца",
				DefaultCellStyle = new DataGridViewCellStyle { Format = "dd.MM.yyyy" },
				Name = "dateStart",
				ReadOnly = true
			});

			dgvMonths.Columns.Add(new DataGridViewTextBoxColumn
			{
				DataPropertyName = "dateFinish",
				HeaderText = "Конец месяца",
				DefaultCellStyle = new DataGridViewCellStyle { Format = "dd.MM.yyyy" },
				Name = "dateFinish",
				ReadOnly = true
			});

			dgvMonths.Columns.Add(new DataGridViewTextBoxColumn
			{
				DataPropertyName = "SalaryPerMonth",
				HeaderText = "Зарплата",
				DefaultCellStyle = new DataGridViewCellStyle { Format = "N2" }, // 2 знака после запятой
				Name = "SalaryPerMonth",
				ReadOnly = true
			});
		}

		private void dgvMonths_DataError(object sender, DataGridViewDataErrorEventArgs e)
		{
			// подавляем ошибку привязки данных
			if (e.Exception is ArgumentException && e.Context == DataGridViewDataErrorContexts.Commit)
			{
				MessageBox.Show("Пожалуйста, введите целое число в поле 'Часы'.");
				e.ThrowException = false;
				e.Cancel = true;
			}
		}

		private async void btnGeneratePdf_Click(object sender, EventArgs e)
		{
			var file = await APIClient.GetFile($"api/akt/download-akt/{_gphId}");

			var dialog = new SaveFileDialog
			{
				Filter = "PDF files (*.pdf)|*.pdf",
				FileName = $"Akt_{_gphId}.pdf"
			};

			if (dialog.ShowDialog() == DialogResult.OK)
			{
				File.WriteAllBytes(dialog.FileName, file);
				MessageBox.Show("Файл успешно сохранён", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
			}
		}

		private void dgvMonths_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
		{
			if (e.RowIndex < 0)
				return;

			var month = dgvMonths.Rows[e.RowIndex].DataBoundItem as MonthViewModel;
			if (month == null)
			{
				MessageBox.Show("Месяц не найден");
				return;
			}
			var form = new MonthDetailsForm(month);
			form.ShowDialog(); // модальное окно
		}
	}
}
