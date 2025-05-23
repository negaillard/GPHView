namespace AdminApp
{
	partial class LoginForm
	{
		/// <summary>
		///  Required designer variable.
		/// </summary>
		private System.ComponentModel.IContainer components = null;

		/// <summary>
		///  Clean up any resources being used.
		/// </summary>
		/// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
		protected override void Dispose(bool disposing)
		{
			if (disposing && (components != null))
			{
				components.Dispose();
			}
			base.Dispose(disposing);
		}

		#region Windows Form Designer generated code

		/// <summary>
		///  Required method for Designer support - do not modify
		///  the contents of this method with the code editor.
		/// </summary>
		private void InitializeComponent()
		{
			label1 = new Label();
			label2 = new Label();
			txtLogin = new TextBox();
			txtPassword = new TextBox();
			btnLogin = new Button();
			lblError = new Label();
			label = new Label();
			SuspendLayout();
			// 
			// label1
			// 
			label1.AutoSize = true;
			label1.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
			label1.Location = new Point(30, 30);
			label1.Name = "label1";
			label1.Size = new Size(60, 23);
			label1.TabIndex = 6;
			label1.Text = "Логин";
			// 
			// label2
			// 
			label2.AutoSize = true;
			label2.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
			label2.Location = new Point(30, 100);
			label2.Name = "label2";
			label2.Size = new Size(73, 23);
			label2.TabIndex = 5;
			label2.Text = "Пароль";
			// 
			// txtLogin
			// 
			txtLogin.Font = new Font("Segoe UI", 10F);
			txtLogin.Location = new Point(30, 60);
			txtLogin.Name = "txtLogin";
			txtLogin.Size = new Size(350, 30);
			txtLogin.TabIndex = 4;
			// 
			// txtPassword
			// 
			txtPassword.Font = new Font("Segoe UI", 10F);
			txtPassword.Location = new Point(30, 130);
			txtPassword.Name = "txtPassword";
			txtPassword.PasswordChar = '•';
			txtPassword.Size = new Size(350, 30);
			txtPassword.TabIndex = 3;
			// 
			// btnLogin
			// 
			btnLogin.BackColor = Color.DodgerBlue;
			btnLogin.FlatAppearance.BorderSize = 0;
			btnLogin.FlatStyle = FlatStyle.Flat;
			btnLogin.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
			btnLogin.ForeColor = Color.White;
			btnLogin.Location = new Point(400, 130);
			btnLogin.Name = "btnLogin";
			btnLogin.Size = new Size(120, 40);
			btnLogin.TabIndex = 2;
			btnLogin.Text = "Войти";
			btnLogin.UseVisualStyleBackColor = false;
			btnLogin.Click += btnLogin_Click;
			// 
			// lblError
			// 
			lblError.AutoSize = true;
			lblError.Font = new Font("Segoe UI", 9F, FontStyle.Italic);
			lblError.ForeColor = Color.Red;
			lblError.Location = new Point(30, 170);
			lblError.Name = "lblError";
			lblError.Size = new Size(0, 20);
			lblError.TabIndex = 1;
			// 
			// label
			// 
			label.AutoSize = true;
			label.Location = new Point(468, 28);
			label.Name = "label";
			label.Size = new Size(0, 20);
			label.TabIndex = 0;
			// 
			// LoginForm
			// 
			AutoScaleDimensions = new SizeF(8F, 20F);
			AutoScaleMode = AutoScaleMode.Font;
			ClientSize = new Size(550, 220);
			Controls.Add(label);
			Controls.Add(lblError);
			Controls.Add(btnLogin);
			Controls.Add(txtPassword);
			Controls.Add(txtLogin);
			Controls.Add(label2);
			Controls.Add(label1);
			FormBorderStyle = FormBorderStyle.FixedDialog;
			MaximizeBox = false;
			Name = "LoginForm";
			StartPosition = FormStartPosition.CenterScreen;
			Text = "Вход";
			ResumeLayout(false);
			PerformLayout();
		}

		#endregion

		private Label label1;
		private Label label2;
		private TextBox txtLogin;
		private TextBox txtPassword;
		private Button btnLogin;
		private Label lblError;
		private Label label;
	}
}