namespace AdminApp
{
	partial class BuhChangePassword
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
			label1 = new Label();
			btnSave = new Button();
			txtPassword = new TextBox();
			SuspendLayout();

			// 
			// label1
			// 
			label1.AutoSize = true;
			label1.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
			label1.Location = new Point(12, 26);
			label1.Name = "label1";
			label1.Size = new Size(289, 35);
			label1.TabIndex = 0;
			label1.Text = "Введите новый пароль";

			// 
			// btnSave
			// 
			btnSave.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
			btnSave.Location = new Point(12, 172);
			btnSave.Name = "btnSave";
			btnSave.Size = new Size(280, 53);
			btnSave.TabIndex = 1;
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
			txtPassword.Location = new Point(12, 94);
			txtPassword.Name = "txtPassword";
			txtPassword.Size = new Size(280, 41);
			txtPassword.TabIndex = 2;
			txtPassword.UseSystemPasswordChar = true;

			// 
			// BuhChangePassword
			// 
			AutoScaleDimensions = new SizeF(8F, 20F);
			AutoScaleMode = AutoScaleMode.Font;
			ClientSize = new Size(310, 250);
			Controls.Add(txtPassword);
			Controls.Add(btnSave);
			Controls.Add(label1);
			Name = "BuhChangePassword";
			Text = "Изменение пароля";
			StartPosition = FormStartPosition.CenterScreen;
			FormBorderStyle = FormBorderStyle.FixedDialog;
			MaximizeBox = false;
			ResumeLayout(false);
			PerformLayout();
		}

		#endregion

		private Label label1;
		private Button btnSave;
		private TextBox txtPassword;
	}
}