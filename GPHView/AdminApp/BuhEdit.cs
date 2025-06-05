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
	public partial class BuhEdit : Form
	{
		private readonly BuhViewModel buh;
		public BuhEdit(BuhViewModel buh)
		{
			InitializeComponent();
			this.buh = buh;
			txtLogin.Text = buh.Login;
		}

		private async void btnSave_Click(object sender, EventArgs e)
		{
			try
			{
				string login = txtLogin.Text.Trim();
				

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
				await APIClient.PutRequest("api/buh", new BuhBindingModel
				{
					Id = buh.Id,
					Login = txtLogin.Text.Trim(),
				});
			}
			catch (Exception ex) { MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error); }
			this.Close();
		}

		private void btnChangePassword_Click(object sender, EventArgs e)
		{
			new BuhChangePassword(buh).ShowDialog();
		}
	}
}
