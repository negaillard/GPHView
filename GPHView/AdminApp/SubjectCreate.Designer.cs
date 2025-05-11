namespace AdminApp
{
	partial class SubjectCreate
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
			// 
			// txtName
			// 
			txtName.Font = new Font("Segoe UI", 15F, FontStyle.Regular, GraphicsUnit.Point);
			txtName.Location = new Point(27, 67);
			txtName.Name = "txtName";
			txtName.Size = new Size(290, 41);
			txtName.TabIndex = 0;
			// 
			// label1
			// 
			label1.AutoSize = true;
			label1.Font = new Font("Segoe UI", 15F, FontStyle.Regular, GraphicsUnit.Point);
			label1.Location = new Point(27, 18);
			label1.Name = "label1";
			label1.Size = new Size(125, 35);
			label1.TabIndex = 1;
			label1.Text = "Название";
			// 
			// btnSave
			// 
			btnSave.Font = new Font("Segoe UI", 15F, FontStyle.Regular, GraphicsUnit.Point);
			btnSave.Location = new Point(27, 130);
			btnSave.Name = "btnSave";
			btnSave.Size = new Size(290, 57);
			btnSave.TabIndex = 2;
			btnSave.Text = "Сохранить";
			btnSave.UseVisualStyleBackColor = true;
			btnSave.Click += btnSave_Click;
			// 
			// SubjectCreate
			// 
			AutoScaleDimensions = new SizeF(8F, 20F);
			AutoScaleMode = AutoScaleMode.Font;
			ClientSize = new Size(800, 450);
			Controls.Add(btnSave);
			Controls.Add(label1);
			Controls.Add(txtName);
			Name = "SubjectCreate";
			Text = "Создание предмета";
			ResumeLayout(false);
			PerformLayout();
		}

		#endregion

		private TextBox txtName;
		private Label label1;
		private Button btnSave;
	}
}