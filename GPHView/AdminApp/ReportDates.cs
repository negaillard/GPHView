using Contracts.SearchModels;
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
	public partial class ReportDates : Form
	{
		private readonly int? _facId;
		private readonly int? _kafId;
		public ReportDates(int? facId, int? kafId)
		{
			InitializeComponent();
			_facId = facId;
			_kafId = kafId;
		}

		private async void btnToPdf_Click(object sender, EventArgs e)
		{
			var dateFrom = dtStart.Value.Date;
			var dateTo = dtFinish.Value.Date;
			if (_facId.HasValue)
			{
				using var dialog = new SaveFileDialog
				{
					Filter = "PDF файлы (*.pdf)|*.pdf",
					FileName = $"Отчет_по_кафедрам_{dateFrom:yyyyMMdd}_{dateTo:yyyyMMdd}.pdf"
				};

				if (dialog.ShowDialog() == DialogResult.OK)
				{
					try
					{
						var pdfBytes = await APIClient.PostForFileAsync(
							"api/report/byKaf",
							new FacSearchModel { Id = _facId, DateFrom = dateFrom, DateTo = dateTo }
						);

						await File.WriteAllBytesAsync(dialog.FileName, pdfBytes);

						MessageBox.Show("Файл успешно сохранён", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
					}
					catch (Exception ex)
					{
						MessageBox.Show($"Ошибка при получении отчёта:\n{ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
					}
				}
			}

			if (_kafId.HasValue)
			{
				using var dialog = new SaveFileDialog
				{
					Filter = "PDF файлы (*.pdf)|*.pdf",
					FileName = $"Отчет_по_направлениям_{dateFrom:yyyyMMdd}_{dateTo:yyyyMMdd}.pdf"
				};

				if (dialog.ShowDialog() == DialogResult.OK)
				{
					try
					{
						var pdfBytes = await APIClient.PostForFileAsync(
							"api/report/byNap",
							new FacSearchModel { Id = _kafId, DateFrom = dateFrom, DateTo = dateTo }
						);

						await File.WriteAllBytesAsync(dialog.FileName, pdfBytes);

						MessageBox.Show("Файл успешно сохранён", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
					}
					catch (Exception ex)
					{
						MessageBox.Show($"Ошибка при получении отчёта:\n{ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
					}
				}
			}
		}
	}
}
