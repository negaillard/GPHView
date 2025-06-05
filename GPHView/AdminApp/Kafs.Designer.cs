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
		private Size originalFormSize;
		private Dictionary<Control, Rectangle> originalControlBounds = new();
		private void InitializeComponent()
		{
			lstKafs = new ListBox();
			btnCreate = new Button();
			btnEdit = new Button();
			btnDelete = new Button();
			btnNaps = new Button();
			btnReport = new Button();
			SuspendLayout();
			// 
			// lstKafs
			// 
			lstKafs.BackColor = Color.WhiteSmoke;
			lstKafs.BorderStyle = BorderStyle.FixedSingle;
			lstKafs.Font = new Font("Segoe UI", 13F);
			lstKafs.ForeColor = Color.Black;
			lstKafs.FormattingEnabled = true;
			lstKafs.ItemHeight = 30;
			lstKafs.Location = new Point(20, 20);
			lstKafs.Name = "lstKafs";
			lstKafs.Size = new Size(470, 392);
			lstKafs.TabIndex = 0;
			// 
			// btnCreate
			// 
			btnCreate.BackColor = Color.DodgerBlue;
			btnCreate.FlatAppearance.BorderSize = 0;
			btnCreate.FlatStyle = FlatStyle.Flat;
			btnCreate.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
			btnCreate.ForeColor = Color.White;
			btnCreate.Location = new Point(510, 20);
			btnCreate.Name = "btnCreate";
			btnCreate.Size = new Size(260, 55);
			btnCreate.TabIndex = 1;
			btnCreate.Text = "Создать";
			btnCreate.UseVisualStyleBackColor = false;
			btnCreate.Click += btnCreate_Click;
			// 
			// btnEdit
			// 
			btnEdit.BackColor = Color.MediumSeaGreen;
			btnEdit.FlatAppearance.BorderSize = 0;
			btnEdit.FlatStyle = FlatStyle.Flat;
			btnEdit.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
			btnEdit.ForeColor = Color.White;
			btnEdit.Location = new Point(510, 90);
			btnEdit.Name = "btnEdit";
			btnEdit.Size = new Size(260, 55);
			btnEdit.TabIndex = 2;
			btnEdit.Text = "Изменить";
			btnEdit.UseVisualStyleBackColor = false;
			btnEdit.Click += btnEdit_Click;
			// 
			// btnDelete
			// 
			btnDelete.BackColor = Color.IndianRed;
			btnDelete.FlatAppearance.BorderSize = 0;
			btnDelete.FlatStyle = FlatStyle.Flat;
			btnDelete.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
			btnDelete.ForeColor = Color.White;
			btnDelete.Location = new Point(510, 160);
			btnDelete.Name = "btnDelete";
			btnDelete.Size = new Size(260, 55);
			btnDelete.TabIndex = 3;
			btnDelete.Text = "Удалить";
			btnDelete.UseVisualStyleBackColor = false;
			btnDelete.Click += btnDelete_Click;
			// 
			// btnNaps
			// 
			btnNaps.BackColor = Color.MediumPurple;
			btnNaps.FlatAppearance.BorderSize = 0;
			btnNaps.FlatStyle = FlatStyle.Flat;
			btnNaps.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
			btnNaps.ForeColor = Color.White;
			btnNaps.Location = new Point(510, 230);
			btnNaps.Name = "btnNaps";
			btnNaps.Size = new Size(260, 55);
			btnNaps.TabIndex = 4;
			btnNaps.Text = "Направления";
			btnNaps.UseVisualStyleBackColor = false;
			btnNaps.Click += btnNaps_Click;
			// 
			// btnReport
			// 
			btnReport.BackColor = Color.FromArgb(0, 192, 192);
			btnReport.FlatAppearance.BorderSize = 0;
			btnReport.FlatStyle = FlatStyle.Flat;
			btnReport.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
			btnReport.ForeColor = Color.White;
			btnReport.Location = new Point(510, 302);
			btnReport.Name = "btnReport";
			btnReport.Size = new Size(260, 76);
			btnReport.TabIndex = 6;
			btnReport.Text = "Отчет по направлениям";
			btnReport.UseVisualStyleBackColor = false;
			btnReport.Click += btnReport_Click;
			// 
			// Kafs
			// 
			AutoScaleDimensions = new SizeF(8F, 20F);
			AutoScaleMode = AutoScaleMode.Font;
			BackColor = Color.WhiteSmoke;
			ClientSize = new Size(800, 450);
			Controls.Add(btnReport);
			Controls.Add(btnNaps);
			Controls.Add(btnDelete);
			Controls.Add(btnEdit);
			Controls.Add(btnCreate);
			Controls.Add(lstKafs);
			FormBorderStyle = FormBorderStyle.FixedSingle;
			MaximizeBox = true;
			Name = "Kafs";
			StartPosition = FormStartPosition.CenterScreen;
			Text = "Кафедры";
			Load += Kafs_Load;
			Resize += Kafs_Resize;

			ResumeLayout(false);
		}

		#endregion

		private ListBox lstKafs;
		private Button btnCreate;
		private Button btnEdit;
		private Button btnDelete;
		private Button btnNaps;
		private Button btnReport;
	}
}