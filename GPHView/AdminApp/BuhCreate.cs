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
	public partial class BuhCreate : Form
	{
		public BuhCreate()
		{
			InitializeComponent();
		}

		private async void btnSave_Click(object sender, EventArgs e)
		{
			try
			{
				string login = txtLogin.Text.Trim();
				string password = txtPassword.Text.Trim();

				// Проверка логина: только латинские буквы, цифры и спецсимволы, без пробелов и кириллицы
				if (string.IsNullOrWhiteSpace(login) || !Regex.IsMatch(login, @"^[\x21-\x7E]+$"))
				{
					MessageBox.Show(
						"Логин должен содержать только латинские буквы, цифры и специальные символы. Пробелы и кириллица запрещены.",
						"Некорректный логин",
						MessageBoxButtons.OK,
						MessageBoxIcon.Warning
					);
					return;
				}

				// Пример простой проверки пароля (не обязательно, но можешь дополнить при желании)
				if (string.IsNullOrWhiteSpace(password) || !Regex.IsMatch(password, @"^[\x21-\x7E]+$"))
				{
					MessageBox.Show(
						"Пароль должен содержать только латинские буквы, цифры и специальные символы. Пробелы и кириллица запрещены.",
						"Некорректный Пароль",
						MessageBoxButtons.OK,
						MessageBoxIcon.Warning
					);
					return;
				}

				var result = await APIClient.PostRequest<string>("api/buh", new BuhBindingModel
				{
					Login = login,
					Password = password,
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
