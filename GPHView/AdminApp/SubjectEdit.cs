using Contracts.BindingModels;
using Contracts.ViewModels;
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

namespace AdminApp
{
	public partial class SubjectEdit : Form
	{
		private readonly SubjectViewModel subject;
		public SubjectEdit(SubjectViewModel subject)
		{
			InitializeComponent();
			this.subject = subject;
			txtName.Text = subject.Name;
			txtLectureHours.Text = subject.LecHours.ToString();
			txtLabHours.Text = subject.LabHours.ToString();
			txtCreditHours.Text = subject.ZachHours.ToString();
			txtExamHours.Text = subject.ExamHours.ToString();
			txtConsultHours.Text = subject.KonsHours.ToString();
			txtPracticeHours.Text = subject.PractHours.ToString();
		}

		private async void btnSave_Click(object sender, EventArgs e)
		{
			try
			{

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
				string subjectName = txtName.Text.Trim();

				// Проверка: название должно содержать только кириллические буквы, пробелы или дефис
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

				await APIClient.PutRequest("api/subject", new SubjectBindingModel
				{
					Id = subject.Id,
					Name = txtName.Text.Trim(),
					LecHours = lecture,
					LabHours = lab,
					ZachHours = credit,
					ExamHours = exam,
					PractHours = practice,
					KonsHours =consult,
				});
			}
			catch (Exception ex) {
				MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}

			this.Close();
		}
	}
}
