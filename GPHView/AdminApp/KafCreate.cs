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
	public partial class KafCreate : Form
	{
		private readonly int _facId;

		public KafCreate(int fac)
		{
			InitializeComponent();
			_facId = fac;
		}
		private async void btnSave_Click(object sender, EventArgs e)
		{
			try
			{
				string kafName = txtName.Text.Trim();

				// Проверка: название должно содержать только кириллические буквы, пробелы или дефис
				if (string.IsNullOrWhiteSpace(kafName) || !Regex.IsMatch(kafName, @"^[А-Яа-яЁё\s\-]+$"))
				{
					MessageBox.Show(
						"Название кафедры должно содержать только буквы кириллицы и может включать пробелы или дефис.",
						"Некорректное название",
						MessageBoxButtons.OK,
						MessageBoxIcon.Warning
					);
					return;
				}

				var result = await APIClient.PostRequest<string>("api/kaf", new KafBindingModel
				{
					Name = txtName.Text.Trim(),
					FacId = _facId,
				});
				MessageBox.Show(result);
			}
			catch (Exception ex) { MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error); }

			this.Close();
		}
	}
}
