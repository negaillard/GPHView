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
	public partial class MonthDetailsForm : Form
	{
		private readonly MonthViewModel _month;
		private readonly bool _gphIsActive;

		public MonthDetailsForm(MonthViewModel month, bool gphIsActive)
		{
			InitializeComponent();
			_month = month;
			_gphIsActive = gphIsActive;
		}

		private void MonthDetailsForm_Load(object sender, EventArgs e)
		{
			LoadData();
		}

		private async void btnSign_Click(object sender, EventArgs e)
		{
			if (btnSign.Enabled)
			{
				if (!_gphIsActive)
				{
					MessageBox.Show("Нельзя подписать акт, так как договор неактивен.");
					return;
				}
				if (_month.dateFinish > DateTime.Now)
				{
					MessageBox.Show("Акт нельзя подписать до окончания его срока");
					return;
				}

				try
				{
					// Блокируем кнопку сразу, чтобы пользователь не нажал повторно
					btnSign.Enabled = false;

					await APIClient.PutRequest("api/month", new MonthBindingModel
					{
						Id = _month.Id,
						dateStart = _month.dateStart,
						dateFinish = _month.dateFinish,
						LecHours = _month.LecHours,
						LabHours = _month.LabHours,
						KonsHours = _month.KonsHours,
						ExamHours = _month.ExamHours,
						PractHours = _month.PractHours,
						ZachHours = _month.ZachHours,
						SalaryPerMonth = _month.SalaryPerMonth,
						IsSigned = true,
						dateSign = DateTime.Now,
					});

					// Обновляем состояние модели
					_month.IsSigned = true;

					// Разрешаем генерацию PDF
					btnGeneratePdf.Enabled = true;

					MessageBox.Show("Акт подписан");
				}
				catch (Exception ex)
				{
					MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);

					// Если ошибка — возвращаем кнопку обратно
					btnSign.Enabled = true;
				}

				LoadData(); // если он нужен, но он сам по себе выключает btnGeneratePdf при _month.IsSigned == false
			}
		}

		private void LoadData()
		{
			btnSign.Enabled = !_month.IsSigned && _gphIsActive;
			btnGeneratePdf.Enabled = _month.IsSigned;

			txtStart.Text = _month.dateStart.ToShortDateString();
			txtFinish.Text = _month.dateFinish.ToShortDateString();

			txtLec.Text = _month.LecHours.ToString();
			txtLab.Text = _month.LabHours.ToString();
			txtKons.Text = _month.KonsHours.ToString();
			txtExam.Text = _month.ExamHours.ToString();
			txtPract.Text = _month.PractHours.ToString();
			txtZach.Text = _month.ZachHours.ToString();

			txtSalary.Text = _month.SalaryPerMonth.ToString("F2");
		}

		private async void btnGeneratePdf_Click(object sender, EventArgs e)
		{
			try
			{
				var file = await APIClient.GetFile($"api/month/download-month/{_month.Id}");

				var dialog = new SaveFileDialog
				{
					Filter = "PDF files (*.pdf)|*.pdf",
					FileName = $"Akt_{_month.Id}.pdf"
				};

				if (dialog.ShowDialog() == DialogResult.OK)
				{
					File.WriteAllBytes(dialog.FileName, file);
					MessageBox.Show("Файл успешно сохранён", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}
	}

}
