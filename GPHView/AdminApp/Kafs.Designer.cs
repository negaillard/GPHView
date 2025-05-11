namespace AdminApp
{
	partial class Kafs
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
			lstKafs = new ListBox();
			btnCreate = new Button();
			btnEdit = new Button();
			btnDelete = new Button();
			btnNaps = new Button();
			SuspendLayout();
			// 
			// lstKafs
			// 
			lstKafs.Font = new Font("Segoe UI", 15F, FontStyle.Regular, GraphicsUnit.Point);
			lstKafs.FormattingEnabled = true;
			lstKafs.ItemHeight = 35;
			lstKafs.Location = new Point(12, 12);
			lstKafs.Name = "lstKafs";
			lstKafs.Size = new Size(486, 424);
			lstKafs.TabIndex = 0;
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
			// btnNaps
			// 
			btnNaps.Font = new Font("Segoe UI", 15F, FontStyle.Regular, GraphicsUnit.Point);
			btnNaps.Location = new Point(520, 257);
			btnNaps.Name = "btnNaps";
			btnNaps.Size = new Size(268, 66);
			btnNaps.TabIndex = 4;
			btnNaps.Text = "Направления";
			btnNaps.UseVisualStyleBackColor = true;
			btnNaps.Click += btnNaps_Click;
			// 
			// Kafs
			// 
			AutoScaleDimensions = new SizeF(8F, 20F);
			AutoScaleMode = AutoScaleMode.Font;
			ClientSize = new Size(800, 450);
			Controls.Add(btnNaps);
			Controls.Add(btnDelete);
			Controls.Add(btnEdit);
			Controls.Add(btnCreate);
			Controls.Add(lstKafs);
			Name = "Kafs";
			Text = "Кафедры";
			ResumeLayout(false);
		}

		#endregion

		private ListBox lstKafs;
		private Button btnCreate;
		private Button btnEdit;
		private Button btnDelete;
		private Button btnNaps;
	}
}