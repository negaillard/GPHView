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

			Font font = new Font("Segoe UI", 13F, FontStyle.Bold);
			Color blue = Color.DodgerBlue;
			Color green = Color.MediumSeaGreen;
			Color red = Color.Firebrick;
			Color purple = Color.MediumPurple;

			// 
			// lstKafs
			// 
			lstKafs.Font = new Font("Segoe UI", 13F); 
			lstKafs.FormattingEnabled = true;
			lstKafs.ItemHeight = 30;
			lstKafs.Location = new Point(20, 20);
			lstKafs.Name = "lstKafs";
			lstKafs.Size = new Size(470, 400);
			lstKafs.TabIndex = 0;
			lstKafs.BackColor = Color.WhiteSmoke;
			lstKafs.ForeColor = Color.Black;
			lstKafs.BorderStyle = BorderStyle.FixedSingle;

			// 
			// btnCreate
			// 
			btnCreate.Font = font;
			btnCreate.Location = new Point(510, 20);
			btnCreate.Name = "btnCreate";
			btnCreate.Size = new Size(260, 55);
			btnCreate.TabIndex = 1;
			btnCreate.Text = "Создать";
			btnCreate.FlatStyle = FlatStyle.Flat;
			btnCreate.FlatAppearance.BorderSize = 0;
			btnCreate.BackColor = blue;
			btnCreate.ForeColor = Color.White;
			btnCreate.UseVisualStyleBackColor = false;
			btnCreate.Click += btnCreate_Click;

			// 
			// btnEdit
			// 
			btnEdit.Font = font;
			btnEdit.Location = new Point(510, 90);
			btnEdit.Name = "btnEdit";
			btnEdit.Size = new Size(260, 55);
			btnEdit.TabIndex = 2;
			btnEdit.Text = "Изменить";
			btnEdit.FlatStyle = FlatStyle.Flat;
			btnEdit.FlatAppearance.BorderSize = 0;
			btnEdit.BackColor = green;
			btnEdit.ForeColor = Color.White;
			btnEdit.UseVisualStyleBackColor = false;
			btnEdit.Click += btnEdit_Click;

			// 
			// btnDelete
			// 
			btnDelete.Font = font;
			btnDelete.Location = new Point(510, 160);
			btnDelete.Name = "btnDelete";
			btnDelete.Size = new Size(260, 55);
			btnDelete.TabIndex = 3;
			btnDelete.Text = "Удалить";
			btnDelete.FlatStyle = FlatStyle.Flat;
			btnDelete.FlatAppearance.BorderSize = 0;
			btnDelete.BackColor = Color.IndianRed;
			btnDelete.ForeColor = Color.White;
			btnDelete.UseVisualStyleBackColor = false;
			btnDelete.Click += btnDelete_Click;

			// 
			// btnNaps
			// 
			btnNaps.Font = font;
			btnNaps.Location = new Point(510, 230);
			btnNaps.Name = "btnNaps";
			btnNaps.Size = new Size(260, 55);
			btnNaps.TabIndex = 4;
			btnNaps.Text = "Направления";
			btnNaps.FlatStyle = FlatStyle.Flat;
			btnNaps.FlatAppearance.BorderSize = 0;
			btnNaps.BackColor = purple;
			btnNaps.ForeColor = Color.White;
			btnNaps.UseVisualStyleBackColor = false;
			btnNaps.Click += btnNaps_Click;

			// 
			// Kafs
			// 
			AutoScaleDimensions = new SizeF(8F, 20F);
			AutoScaleMode = AutoScaleMode.Font;
			ClientSize = new Size(800, 450);
			BackColor = Color.WhiteSmoke;
			Controls.Add(btnNaps);
			Controls.Add(btnDelete);
			Controls.Add(btnEdit);
			Controls.Add(btnCreate);
			Controls.Add(lstKafs);
			Name = "Kafs";
			Text = "Кафедры";
			StartPosition = FormStartPosition.CenterScreen;
			FormBorderStyle = FormBorderStyle.FixedDialog;
			MaximizeBox = false;
			Load += Kafs_Load;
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