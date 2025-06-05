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
	public partial class FacCreate : Form
	{
		public FacCreate()
		{
			InitializeComponent();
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

				var result = await APIClient.PostRequest<string>("api/fac", new FacBindingModel
				{
					Name = facultyName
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
