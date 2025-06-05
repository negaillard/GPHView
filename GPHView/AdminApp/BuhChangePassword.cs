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
	public partial class BuhChangePassword : Form
	{
		private readonly BuhViewModel buh;
		public BuhChangePassword(BuhViewModel buh)
		{
			InitializeComponent();
			this.buh = buh;
		}

		private async void btnSave_Click(object sender, EventArgs e)
		{
			try
			{
				string password = txtPassword.Text.Trim();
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
				await APIClient.PutRequest("api/buhs", new BuhBindingModel
				{
					Id = buh.Id,
					Password = txtPassword.Text.Trim(),
				});
			}
			catch (Exception ex) { MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error); }

			this.Close();
		}
	}
}
