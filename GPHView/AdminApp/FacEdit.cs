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
using System.Xml.Linq;

namespace AdminApp
{
	public partial class FacEdit : Form
	{
		private readonly FacViewModel faculty;

		public FacEdit(FacViewModel fac)
		{
			InitializeComponent();
			this.faculty = fac;
			txtName.Text = fac.Name;
		}

		private async void btnSave_Click(object sender, EventArgs e)
		{
			try
			{
				string facultyName = txtName.Text.Trim();

				// Проверка: название должно содержать только кириллические буквы, пробелы или дефис
				if (string.IsNullOrWhiteSpace(facultyName) || !Regex.IsMatch(facultyName, @"^[А-Яа-яЁё\s\-]+$"))
				{
					MessageBox.Show(
						"Название факультета должно содержать только буквы кириллицы и может включать пробелы или дефис.",
						"Некорректное название",
						MessageBoxButtons.OK,
						MessageBoxIcon.Warning
					);
					return;
				}

				await APIClient.PutRequest("api/fac", new FacBindingModel
				{
					Id = faculty.Id,
					Name = facultyName
				});

				this.Close();
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}
	}
}
