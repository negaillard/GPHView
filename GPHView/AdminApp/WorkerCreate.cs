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
	public partial class WorkerCreate : Form
	{
		public WorkerCreate()
		{
			InitializeComponent();
		}
		private async void btnSave_Click(object sender, EventArgs e)
		{
			try
			{
				// Сбор данных
				var model = new WorkerBindingModel
				{
					Name = txtName.Text.Trim(),
					Post = txtPost.Text.Trim(),
					Rank = txtRank.Text.Trim(),
					PassportSeries = txtPassportSeries.Text.Trim(),
					PassportNumber = txtPassportNumber.Text.Trim(),
					PassportIssuedBy = txtPassportIssuedBy.Text.Trim(),
					PassportIssueDate = dtPassportIssueDate.Value.Date,
					RegistrationAddress = txtAddress.Text.Trim(),
					INN = txtINN.Text.Trim(),
					Email = txtEmail.Text.Trim(),
					BankName = txtBank.Text.Trim(),
					BankBik = txtBik.Text.Trim(),
					BankAccountNumber = txtBankAccount.Text.Trim(),
					BankCorrAccount = txtCorrAccount.Text.Trim()
				};

				// Валидация на клиенте с MessageBox и return
				if (string.IsNullOrWhiteSpace(model.Name))
				{
					MessageBox.Show("Нет имени работника", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
					return;
				}

				if (string.IsNullOrWhiteSpace(model.Rank))
				{
					MessageBox.Show("Нет звания работника", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
					return;
				}

				if (string.IsNullOrWhiteSpace(model.Post))
				{
					MessageBox.Show("Нет должности работника", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
					return;
				}

				if (!Regex.IsMatch(model.PassportSeries ?? "", @"^\d{4}$"))
				{
					MessageBox.Show("Серия паспорта должна содержать ровно 4 цифры", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
					return;
				}

				if (!Regex.IsMatch(model.PassportNumber ?? "", @"^\d{6}$"))
				{
					MessageBox.Show("Номер паспорта должен содержать ровно 6 цифр", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
					return;
				}

				if (string.IsNullOrWhiteSpace(model.PassportIssuedBy))
				{
					MessageBox.Show("Поле 'Кем выдан паспорт' не должно быть пустым", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
					return;
				}

				if (model.PassportIssueDate > DateTime.Now)
				{
					MessageBox.Show("Дата выдачи паспорта не может быть в будущем", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
					return;
				}

				if (model.PassportIssueDate < DateTime.Now.AddYears(-100))
				{
					MessageBox.Show("Слишком старая дата выдачи паспорта", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
					return;
				}

				if (string.IsNullOrWhiteSpace(model.RegistrationAddress))
				{
					MessageBox.Show("Адрес не должен быть пустым", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
					return;
				}

				if (!Regex.IsMatch(model.INN ?? "", @"^\d{12}$"))
				{
					MessageBox.Show("ИНН должен содержать 12 цифр", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
					return;
				}

				if (!string.IsNullOrWhiteSpace(model.Email) &&
					!Regex.IsMatch(model.Email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
				{
					MessageBox.Show("Неверный формат email", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
					return;
				}

				if (string.IsNullOrWhiteSpace(model.BankName))
				{
					MessageBox.Show("Название банка не должно быть пустым", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
					return;
				}

				if (!Regex.IsMatch(model.BankBik ?? "", @"^\d{9}$"))
				{
					MessageBox.Show("БИК должен содержать 9 цифр", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
					return;
				}

				if (!Regex.IsMatch(model.BankAccountNumber ?? "", @"^\d{20}$"))
				{
					MessageBox.Show("Расчётный счёт должен содержать 20 цифр", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
					return;
				}

				if (!Regex.IsMatch(model.BankCorrAccount ?? "", @"^\d{20}$"))
				{
					MessageBox.Show("Корреспондентский счёт должен содержать 20 цифр", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
					return;
				}

				// Если всё валидно — отправляем
				var result = await APIClient.PostRequest<string>("api/worker", model);
				MessageBox.Show(result);
				this.Close();
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
			}
		}
	}
}
