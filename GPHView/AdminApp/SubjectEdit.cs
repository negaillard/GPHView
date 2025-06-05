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
		}

		private async void btnSave_Click(object sender, EventArgs e)
		{
			try
			{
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
					Name = txtName.Text.Trim()
				});
			}
			catch (Exception ex) {
				MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}

			this.Close();
		}
	}
}
