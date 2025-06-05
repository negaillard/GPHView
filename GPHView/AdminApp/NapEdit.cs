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
	public partial class NapEdit : Form
	{
		private readonly NapViewModel nap;
		public NapEdit(NapViewModel nap)
		{
			InitializeComponent();
			this.nap = nap;
			txtName.Text = nap.Name;
		}

		private async void btnSave_Click(object sender, EventArgs e)
		{
			try
			{
				string napName = txtName.Text.Trim();

				// Проверка: название должно содержать только кириллические буквы, пробелы или дефис
				if (string.IsNullOrWhiteSpace(napName) || !Regex.IsMatch(napName, @"^[А-Яа-яЁё\s\-]+$"))
				{
					MessageBox.Show(
						"Название направления должно содержать только буквы кириллицы и может включать пробелы или дефис.",
						"Некорректное название",
						MessageBoxButtons.OK,
						MessageBoxIcon.Warning
					);
					return;
				}
				await APIClient.PutRequest("api/nap", new NapBindingModel
				{
					Id = nap.Id,
					Name = txtName.Text.Trim()
				});
			}
			catch(Exception ex) {
				MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}

			this.Close();
		}
	}
}
