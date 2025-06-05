using Contracts.SearchModels;
using Contracts.ViewModels;
using DatabaseImplement.Models;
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
		private readonly int? _workerId;

		public ReportDates(int? facId, int? kafId, int? workerId)
		{
			InitializeComponent();
			_facId = facId;
			_kafId = kafId;
			_workerId = workerId;
		}

		private async void btnToPdf_Click(object sender, EventArgs e)
		{
			var dateFrom = dtStart.Value.Date;
			var dateTo = dtFinish.Value.Date;

			if (dateFrom > dateTo)
			{
				MessageBox.Show("Дата начала не может быть позже даты окончания.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}

			if (_facId.HasValue)
			{
				var fac = await APIClient.GetRequest<FacViewModel>($"api/fac/{_facId}");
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
							new FacSearchModel { Id = _facId, DateFrom = dateFrom, DateTo = dateTo, Name = fac.Name }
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
				var kaf = await APIClient.GetRequest<KafViewModel>($"api/kaf/{_kafId}");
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
							new KafSearchModel { Id = _kafId, DateFrom = dateFrom, DateTo = dateTo, Name = kaf.Name }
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

			if (_workerId.HasValue)
			{
				var worker = await APIClient.GetRequest<WorkerViewModel>($"api/worker/{_workerId}");
				using var dialog = new SaveFileDialog
				{
					Filter = "PDF файлы (*.pdf)|*.pdf",
					FileName = $"Отчет_по_работнику_{dateFrom:yyyyMMdd}_{dateTo:yyyyMMdd}.pdf"
				};

				if (dialog.ShowDialog() == DialogResult.OK)
				{
					try
					{
						var pdfBytes = await APIClient.PostForFileAsync(
							"api/report/byWorker",
							new WorkerReportSearchModel { WorkerId = _workerId, StartDate = dateFrom, EndDate = dateTo, WorkerName = worker.Name }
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
