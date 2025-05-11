namespace AdminApp
{
	partial class Naps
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
			lstNaps = new ListBox();
			btnCreate = new Button();
			btnEdit = new Button();
			btnDelete = new Button();
			btnSubjects = new Button();
			btnGroups = new Button();
			SuspendLayout();
			// 
			// lstNaps
			// 
			lstNaps.Font = new Font("Segoe UI", 15F, FontStyle.Regular, GraphicsUnit.Point);
			lstNaps.FormattingEnabled = true;
			lstNaps.ItemHeight = 35;
			lstNaps.Location = new Point(12, 12);
			lstNaps.Name = "lstNaps";
			lstNaps.Size = new Size(486, 424);
			lstNaps.TabIndex = 0;
			// 
			// btnCreate
			// 
			btnCreate.Font = new Font("Segoe UI", 15F, FontStyle.Regular, GraphicsUnit.Point);
			btnCreate.Location = new Point(520, 12);
			btnCreate.Name = "btnCreate";
			btnCreate.Size = new Size(268, 64);
			btnCreate.TabIndex = 1;
			btnCreate.Text = "Создать ";
			btnCreate.UseVisualStyleBackColor = true;
			btnCreate.Click += btnCreate_Click;
			// 
			// btnEdit
			// 
			btnEdit.Font = new Font("Segoe UI", 15F, FontStyle.Regular, GraphicsUnit.Point);
			btnEdit.Location = new Point(520, 91);
			btnEdit.Name = "btnEdit";
			btnEdit.Size = new Size(268, 65);
			btnEdit.TabIndex = 2;
			btnEdit.Text = "Изменить ";
			btnEdit.UseVisualStyleBackColor = true;
			btnEdit.Click += btnEdit_Click;
			// 
			// btnDelete
			// 
			btnDelete.Font = new Font("Segoe UI", 15F, FontStyle.Regular, GraphicsUnit.Point);
			btnDelete.Location = new Point(520, 174);
			btnDelete.Name = "btnDelete";
			btnDelete.Size = new Size(268, 66);
			btnDelete.TabIndex = 3;
			btnDelete.Text = "Удалить";
			btnDelete.UseVisualStyleBackColor = true;
			btnDelete.Click += btnDelete_Click;
			// 
			// btnSubjects
			// 
			btnSubjects.Font = new Font("Segoe UI", 15F, FontStyle.Regular, GraphicsUnit.Point);
			btnSubjects.Location = new Point(520, 258);
			btnSubjects.Name = "btnSubjects";
			btnSubjects.Size = new Size(268, 66);
			btnSubjects.TabIndex = 4;
			btnSubjects.Text = "Предметы";
			btnSubjects.UseVisualStyleBackColor = true;
			btnSubjects.Click += btnSubjects_Click;
			// 
			// btnGroups
			// 
			btnGroups.Font = new Font("Segoe UI", 15F, FontStyle.Regular, GraphicsUnit.Point);
			btnGroups.Location = new Point(520, 343);
			btnGroups.Name = "btnGroups";
			btnGroups.Size = new Size(268, 66);
			btnGroups.TabIndex = 5;
			btnGroups.Text = "Группы";
			btnGroups.UseVisualStyleBackColor = true;
			btnGroups.Click += btnGroups_Click;
			// 
			// Naps
			// 
			AutoScaleDimensions = new SizeF(8F, 20F);
			AutoScaleMode = AutoScaleMode.Font;
			ClientSize = new Size(800, 450);
			Controls.Add(btnGroups);
			Controls.Add(btnSubjects);
			Controls.Add(btnDelete);
			Controls.Add(btnEdit);
			Controls.Add(btnCreate);
			Controls.Add(lstNaps);
			Name = "Naps";
			Text = "Направления";
			ResumeLayout(false);
		}

		#endregion

		private ListBox lstNaps;
		private Button btnCreate;
		private Button btnEdit;
		private Button btnDelete;
		private Button btnSubjects;
		private Button btnGroups;
	}
}