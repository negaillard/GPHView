namespace AdminApp
{
	partial class BuhCreate
	{
		/// <summary>
		/// Required designer variable.
		/// </summary>
		private System.ComponentModel.IContainer components = null;

		/// <summary>
		/// Clean up any resources being used.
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
		/// Required method for Designer support - do not modify
		/// the contents of this method with the code editor.
		/// </summary>
		private void InitializeComponent()
		{
			txtLogin = new TextBox();
			label1 = new Label();
			btnSave = new Button();
			txtPassword = new TextBox();
			label2 = new Label();
			SuspendLayout();

			// 
			// txtLogin
			// 
			txtLogin.Font = new Font("Segoe UI", 15F);
			txtLogin.Location = new Point(27, 67);
			txtLogin.Name = "txtLogin";
			txtLogin.Size = new Size(400, 41); // увеличенная ширина
			txtLogin.TabIndex = 0;

			// 
			// label1
			// 
			label1.AutoSize = true;
			label1.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
			label1.Location = new Point(27, 20);
			label1.Name = "label1";
			label1.Size = new Size(86, 35);
			label1.TabIndex = 1;
			label1.Text = "Логин";

			// 
			// btnSave
			// 
			btnSave.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
			btnSave.Location = new Point(27, 365);
			btnSave.Name = "btnSave";
			btnSave.Size = new Size(290, 57);
			btnSave.TabIndex = 2;
			btnSave.Text = "Сохранить";
			btnSave.BackColor = Color.FromArgb(0, 120, 215);
			btnSave.ForeColor = Color.White;
			btnSave.FlatStyle = FlatStyle.Flat;
			btnSave.FlatAppearance.BorderSize = 0;
			btnSave.UseVisualStyleBackColor = false;
			btnSave.Click += btnSave_Click;

			// 
			// txtPassword
			// 
			txtPassword.Font = new Font("Segoe UI", 15F);
			txtPassword.Location = new Point(27, 172);
			txtPassword.Name = "txtPassword";
			txtPassword.Size = new Size(400, 41); // тоже шире
			txtPassword.TabIndex = 3;
			txtPassword.UseSystemPasswordChar = true;

			// 
			// label2
			// 
			label2.AutoSize = true;
			label2.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
			label2.Location = new Point(27, 124);
			label2.Name = "label2";
			label2.Size = new Size(102, 35);
			label2.TabIndex = 5;
			label2.Text = "Пароль";

			// 
			// BuhCreate
			// 
			AutoScaleDimensions = new SizeF(8F, 20F);
			AutoScaleMode = AutoScaleMode.Font;
			ClientSize = new Size(800, 450);
			Controls.Add(label2);
			Controls.Add(txtPassword);
			Controls.Add(btnSave);
			Controls.Add(label1);
			Controls.Add(txtLogin);
			StartPosition = FormStartPosition.CenterScreen;
			Name = "BuhCreate";
			Text = "Создание бухгалтера";
			ResumeLayout(false);
			PerformLayout();
		}

		#endregion

		private TextBox txtLogin;
		private Label label1;
		private Button btnSave;
		private TextBox txtPassword;
		private Label label2;
	}
}