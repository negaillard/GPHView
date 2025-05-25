namespace AdminApp
{
	partial class WorkerEdit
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
			label2 = new Label();
			txtPost = new TextBox();
			txtRank = new TextBox();
			label3 = new Label();
			SuspendLayout();

			// 
			// txtName
			// 
			txtName.Font = new Font("Segoe UI", 15F);
			txtName.Location = new Point(27, 56);
			txtName.Name = "txtName";
			txtName.Size = new Size(500, 41); // Удлинённый
			txtName.TabIndex = 0;

			// 
			// label1
			// 
			label1.AutoSize = true;
			label1.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
			label1.Location = new Point(27, 18);
			label1.Name = "label1";
			label1.Size = new Size(71, 35);
			label1.TabIndex = 1;
			label1.Text = "ФИО";

			// 
			// btnSave
			// 
			btnSave.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
			btnSave.Location = new Point(27, 361);
			btnSave.Name = "btnSave";
			btnSave.Size = new Size(290, 57);
			btnSave.TabIndex = 2;
			btnSave.Text = "Сохранить";
			btnSave.BackColor = Color.FromArgb(0, 120, 215); // Синий цвет
			btnSave.ForeColor = Color.White;
			btnSave.FlatStyle = FlatStyle.Flat;
			btnSave.FlatAppearance.BorderSize = 0;
			btnSave.UseVisualStyleBackColor = false;
			btnSave.Click += btnSave_Click;

			// 
			// label2
			// 
			label2.AutoSize = true;
			label2.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
			label2.Location = new Point(27, 114);
			label2.Name = "label2";
			label2.Size = new Size(143, 35);
			label2.TabIndex = 3;
			label2.Text = "Должность";

			// 
			// txtPost
			// 
			txtPost.Font = new Font("Segoe UI", 15F);
			txtPost.Location = new Point(27, 152);
			txtPost.Name = "txtPost";
			txtPost.Size = new Size(290, 41);
			txtPost.TabIndex = 4;

			// 
			// txtRank
			// 
			txtRank.Font = new Font("Segoe UI", 15F);
			txtRank.Location = new Point(27, 253);
			txtRank.Name = "txtRank";
			txtRank.Size = new Size(290, 41);
			txtRank.TabIndex = 5;

			// 
			// label3
			// 
			label3.AutoSize = true;
			label3.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
			label3.Location = new Point(27, 215);
			label3.Name = "label3";
			label3.Size = new Size(97, 35);
			label3.TabIndex = 6;
			label3.Text = "Звание";

			// 
			// WorkerEdit
			// 
			AutoScaleDimensions = new SizeF(8F, 20F);
			AutoScaleMode = AutoScaleMode.Font;
			ClientSize = new Size(800, 450);
			Controls.Add(label3);
			Controls.Add(txtRank);
			Controls.Add(txtPost);
			Controls.Add(label2);
			Controls.Add(btnSave);
			Controls.Add(label1);
			Controls.Add(txtName);
			StartPosition = FormStartPosition.CenterScreen;
			Name = "WorkerEdit";
			Text = "Редактирование сотрудника";
			ResumeLayout(false);
			PerformLayout();
		}

		#endregion

		private TextBox txtName;
		private Label label1;
		private Button btnSave;
		private Label label2;
		private TextBox txtPost;
		private TextBox txtRank;
		private Label label3;
	}
}