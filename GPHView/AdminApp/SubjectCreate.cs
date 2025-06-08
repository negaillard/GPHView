using Contracts.BindingModels;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace AdminApp
{
	public partial class SubjectCreate : Form
	{
		private readonly int _napId;

		public SubjectCreate(int _nap)
		{
			InitializeComponent();
			_napId = _nap;
		}
		private async void btnSave_Click(object sender, EventArgs e)
		{
			try
			{
				string subjectName = txtName.Text.Trim();

				if (string.IsNullOrWhiteSpace(subjectName) || !Regex.IsMatch(subjectName, @"^[А-Яа-яЁё\s\-]+$"))
				{
					MessageBox.Show(
						"Название предмета должно содержать только буквы кириллицы и может включать пробелы или дефис.",
						"Некорректное название",
						MessageBoxButtons.OK,
						MessageBoxIcon.Warning
					);
					return;
				}

				// Считаем часы
				if (!int.TryParse(txtLectureHours.Text, out int lecture) ||
					!int.TryParse(txtLabHours.Text, out int lab) ||
					!int.TryParse(txtPracticeHours.Text, out int practice) ||
					!int.TryParse(txtExamHours.Text, out int exam) ||
					!int.TryParse(txtCreditHours.Text, out int credit) ||
					!int.TryParse(txtConsultHours.Text, out int consult))
				{
					MessageBox.Show("Введите корректные числовые значения часов по всем полям", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
					return;
				}

				int totalHours = lecture + lab + practice + exam + credit + consult;

				var result = await APIClient.PostRequest<string>("api/subject", new SubjectBindingModel
				{
					Name = subjectName,
					LecHours = lecture,
					LabHours = lab,
					PractHours = practice,
					ExamHours = exam,
					ZachHours = credit,
					KonsHours = consult,
					NapId = _napId
				});

				MessageBox.Show(result);
				this.Close();
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}
	}
}
