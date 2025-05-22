
using BusinessLogic;
using BusinessLogic.Authorization;
using Microsoft.Extensions.Logging;

namespace AdminApp
{
	public partial class LoginForm : Form
	{
		public LoginForm()
		{
			InitializeComponent();		
		}

		private async void btnLogin_Click(object sender, EventArgs e)
		{
			var login = txtLogin.Text.Trim();
			var password = txtPassword.Text.Trim();

			try
			{
				var response = await APIClient.PostAnonymousRequest<LoginResponse>("api/auth/login", new LoginRequest
				{
					Login = login,
					Password = password
				});
				if (response == null)
				{
					label.Text = "response is null";
				}
				if (response != null)
				{

					if (!response.Buh.isAdmin)
					{
						lblError.Text = "Доступ только для администратора.";
						lblError.ForeColor = Color.DarkRed;
						return;
					}

					APIClient.Token = response.Token;
					APIClient.Buh = response.Buh;

					var mainForm = new MainForm();
					mainForm.Show();
					this.Hide();
				}
			}
			catch (Exception ex)
			{
				lblError.Text = "Ошибка авторизации: " + ex.Message;
				lblError.ForeColor = Color.Red;
			}
			lblError.ForeColor = Color.Red;
		}
	}
}