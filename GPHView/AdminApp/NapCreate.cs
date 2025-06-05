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

namespace AdminApp
{
	public partial class NapCreate : Form
	{
		private readonly int _kafId;

		public NapCreate(int _kaf)
		{
			InitializeComponent();
			_kafId = _kaf;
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
				var result = await APIClient.PostRequest<string>("api/nap", new NapBindingModel
				{
					Name = txtName.Text.Trim(),
					KafId = _kafId
				});
				MessageBox.Show(result);
			}
			catch (Exception ex) { MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error); }
			this.Close();
		}
	}
}
