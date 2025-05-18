namespace AdminApp
{
	partial class WorkerCreate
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
			txtPost = new TextBox();
			txtRank = new TextBox();
			label2 = new Label();
			label = new Label();
			SuspendLayout();
			// 
			// txtName
			// 
			txtName.Font = new Font("Segoe UI", 15F);
			txtName.Location = new Point(27, 67);
			txtName.Name = "txtName";
			txtName.Size = new Size(290, 41);
			txtName.TabIndex = 0;
			// 
			// label1
			// 
			label1.AutoSize = true;
			label1.Font = new Font("Segoe UI", 15F);
			label1.Location = new Point(27, 20);
			label1.Name = "label1";
			label1.Size = new Size(71, 35);
			label1.TabIndex = 1;
			label1.Text = "ФИО";
			// 
			// btnSave
			// 
			btnSave.Font = new Font("Segoe UI", 15F);
			btnSave.Location = new Point(27, 365);
			btnSave.Name = "btnSave";
			btnSave.Size = new Size(290, 57);
			btnSave.TabIndex = 2;
			btnSave.Text = "Сохранить";
			btnSave.UseVisualStyleBackColor = true;
			btnSave.Click += btnSave_Click;
			// 
			// txtPost
			// 
			txtPost.Font = new Font("Segoe UI", 15F);
			txtPost.Location = new Point(27, 172);
			txtPost.Name = "txtPost";
			txtPost.Size = new Size(290, 41);
			txtPost.TabIndex = 3;
			// 
			// txtRank
			// 
			txtRank.Font = new Font("Segoe UI", 15F);
			txtRank.Location = new Point(27, 276);
			txtRank.Name = "txtRank";
			txtRank.Size = new Size(290, 41);
			txtRank.TabIndex = 4;
			// 
			// label2
			// 
			label2.AutoSize = true;
			label2.Font = new Font("Segoe UI", 15F);
			label2.Location = new Point(27, 124);
			label2.Name = "label2";
			label2.Size = new Size(143, 35);
			label2.TabIndex = 5;
			label2.Text = "Должность";
			// 
			// label
			// 
			label.AutoSize = true;
			label.Font = new Font("Segoe UI", 15F);
			label.Location = new Point(27, 228);
			label.Name = "label";
			label.Size = new Size(97, 35);
			label.TabIndex = 6;
			label.Text = "Звание";
			// 
			// WorkerCreate
			// 
			AutoScaleDimensions = new SizeF(8F, 20F);
			AutoScaleMode = AutoScaleMode.Font;
			ClientSize = new Size(800, 450);
			Controls.Add(label);
			Controls.Add(label2);
			Controls.Add(txtRank);
			Controls.Add(txtPost);
			Controls.Add(btnSave);
			Controls.Add(label1);
			Controls.Add(txtName);
			Name = "WorkerCreate";
			Text = "Создание работника";
			ResumeLayout(false);
			PerformLayout();
		}

		#endregion

		private TextBox txtName;
		private Label label1;
		private Button btnSave;
		private TextBox txtPost;
		private TextBox txtRank;
		private Label label2;
		private Label label;
	}
}