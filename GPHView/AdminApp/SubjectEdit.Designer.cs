namespace AdminApp
{
	partial class SubjectEdit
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
			txtName = new TextBox();
			label1 = new Label();
			btnSave = new Button();
			SuspendLayout();

			Font font = new Font("Segoe UI", 13F);
			Color blue = Color.DodgerBlue;

			// 
			// txtName
			// 
			txtName.Font = font;
			txtName.Location = new Point(30, 65);
			txtName.Name = "txtName";
			txtName.Size = new Size(320, 36);
			txtName.TabIndex = 0;
			txtName.BackColor = Color.WhiteSmoke;
			txtName.ForeColor = Color.Black;
			txtName.BorderStyle = BorderStyle.FixedSingle;

			// 
			// label1
			// 
			label1.AutoSize = true;
			label1.Font = font;
			label1.Location = new Point(30, 25);
			label1.Name = "label1";
			label1.Size = new Size(100, 30);
			label1.TabIndex = 1;
			label1.Text = "Название";

			// 
			// btnSave
			// 
			btnSave.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
			btnSave.Location = new Point(30, 120);
			btnSave.Name = "btnSave";
			btnSave.Size = new Size(320, 50);
			btnSave.TabIndex = 2;
			btnSave.Text = "Сохранить";
			btnSave.FlatStyle = FlatStyle.Flat;
			btnSave.FlatAppearance.BorderSize = 0;
			btnSave.BackColor = blue;
			btnSave.ForeColor = Color.White;
			btnSave.Click += btnSave_Click;

			// 
			// FacCreate
			// 
			AutoScaleDimensions = new SizeF(8F, 20F);
			AutoScaleMode = AutoScaleMode.Font;
			ClientSize = new Size(390, 200);
			BackColor = Color.WhiteSmoke;
			Controls.Add(btnSave);
			Controls.Add(label1);
			Controls.Add(txtName);
			Name = "SubjectEdit";
			Text = "Редактирование предмета";
			StartPosition = FormStartPosition.CenterScreen;
			FormBorderStyle = FormBorderStyle.FixedDialog;
			MaximizeBox = false;
			ResumeLayout(false);
			PerformLayout();
		}

		#endregion

		private TextBox txtName;
		private Label label1;
		private Button btnSave;
	}
}