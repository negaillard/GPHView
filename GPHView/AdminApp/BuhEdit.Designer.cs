namespace AdminApp
{
	partial class BuhEdit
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
			btnChangePassword = new Button();
			SuspendLayout();
			// 
			// txtLogin
			// 
			txtLogin.Font = new Font("Segoe UI", 15F);
			txtLogin.Location = new Point(27, 56);
			txtLogin.Name = "txtLogin";
			txtLogin.Size = new Size(290, 41);
			txtLogin.TabIndex = 0;
			// 
			// label1
			// 
			label1.AutoSize = true;
			label1.Font = new Font("Segoe UI", 15F);
			label1.Location = new Point(27, 18);
			label1.Name = "label1";
			label1.Size = new Size(86, 35);
			label1.TabIndex = 1;
			label1.Text = "Логин";
			// 
			// btnSave
			// 
			btnSave.Font = new Font("Segoe UI", 15F);
			btnSave.Location = new Point(27, 361);
			btnSave.Name = "btnSave";
			btnSave.Size = new Size(290, 57);
			btnSave.TabIndex = 2;
			btnSave.Text = "Сохранить";
			btnSave.UseVisualStyleBackColor = true;
			btnSave.Click += btnSave_Click;
			// 
			// btnChangePassword
			// 
			btnChangePassword.Font = new Font("Segoe UI", 15F);
			btnChangePassword.Location = new Point(27, 168);
			btnChangePassword.Name = "btnChangePassword";
			btnChangePassword.Size = new Size(290, 57);
			btnChangePassword.TabIndex = 3;
			btnChangePassword.Text = "Изменить пароль";
			btnChangePassword.UseVisualStyleBackColor = true;
			btnChangePassword.Click += btnChangePassword_Click;
			// 
			// BuhEdit
			// 
			AutoScaleDimensions = new SizeF(8F, 20F);
			AutoScaleMode = AutoScaleMode.Font;
			ClientSize = new Size(800, 450);
			Controls.Add(btnChangePassword);
			Controls.Add(btnSave);
			Controls.Add(label1);
			Controls.Add(txtLogin);
			Name = "BuhEdit";
			Text = "Редактирование предмета";
			ResumeLayout(false);
			PerformLayout();
		}

		#endregion

		private TextBox txtLogin;
		private Label label1;
		private Button btnSave;
		private Button btnChangePassword;
	}
}