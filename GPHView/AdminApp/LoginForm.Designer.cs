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
			label1.Location = new Point(12, 20);
			label1.Name = "label1";
			label1.Size = new Size(52, 20);
			label1.TabIndex = 0;
			label1.Text = "Логин";
			// 
			// label2
			// 
			label2.AutoSize = true;
			label2.Location = new Point(12, 73);
			label2.Name = "label2";
			label2.Size = new Size(62, 20);
			label2.TabIndex = 1;
			label2.Text = "Пароль";
			// 
			// txtLogin
			// 
			txtLogin.Location = new Point(12, 43);
			txtLogin.Name = "txtLogin";
			txtLogin.Size = new Size(237, 27);
			txtLogin.TabIndex = 2;
			// 
			// txtPassword
			// 
			txtPassword.Location = new Point(12, 96);
			txtPassword.Name = "txtPassword";
			txtPassword.PasswordChar = '*';
			txtPassword.Size = new Size(237, 27);
			txtPassword.TabIndex = 3;
			// 
			// btnLogin
			// 
			btnLogin.Location = new Point(12, 176);
			btnLogin.Name = "btnLogin";
			btnLogin.Size = new Size(94, 29);
			btnLogin.TabIndex = 4;
			btnLogin.Text = "Войти";
			btnLogin.UseVisualStyleBackColor = true;
			btnLogin.Click += btnLogin_Click;
			// 
			// lblError
			// 
			lblError.AutoSize = true;
			lblError.Location = new Point(12, 141);
			lblError.Name = "lblError";
			lblError.Size = new Size(50, 20);
			lblError.TabIndex = 5;
			lblError.Text = "label3";
			lblError.Visible = false;
			// 
			// label
			// 
			label.AutoSize = true;
			label.Location = new Point(468, 28);
			label.Name = "label";
			label.Size = new Size(0, 20);
			label.TabIndex = 6;
			// 
			// LoginForm
			// 
			AutoScaleDimensions = new SizeF(8F, 20F);
			AutoScaleMode = AutoScaleMode.Font;
			ClientSize = new Size(1025, 225);
			Controls.Add(label);
			Controls.Add(lblError);
			Controls.Add(btnLogin);
			Controls.Add(txtPassword);
			Controls.Add(txtLogin);
			Controls.Add(label2);
			Controls.Add(label1);
			Name = "LoginForm";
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