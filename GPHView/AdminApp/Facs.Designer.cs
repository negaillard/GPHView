namespace AdminApp
{
	partial class Facs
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
		/// 
		private Size originalFormSize;
		private Dictionary<Control, Rectangle> originalControlBounds = new();
		private void InitializeComponent()
		{
			lstFacs = new ListBox();
			btnCreate = new Button();
			btnEdit = new Button();
			btnDelete = new Button();
			btnKafs = new Button();
			btnReport = new Button();
			SuspendLayout();
			// 
			// lstFacs
			// 
			lstFacs.BackColor = Color.WhiteSmoke;
			lstFacs.Font = new Font("Segoe UI", 13F);
			lstFacs.ForeColor = Color.Black;
			lstFacs.FormattingEnabled = true;
			lstFacs.ItemHeight = 30;
			lstFacs.Location = new Point(20, 20);
			lstFacs.Name = "lstFacs";
			lstFacs.Size = new Size(460, 394);
			lstFacs.TabIndex = 4;
			// 
			// btnCreate
			// 
			btnCreate.BackColor = Color.DodgerBlue;
			btnCreate.FlatAppearance.BorderSize = 0;
			btnCreate.FlatStyle = FlatStyle.Flat;
			btnCreate.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
			btnCreate.ForeColor = Color.White;
			btnCreate.Location = new Point(500, 20);
			btnCreate.Name = "btnCreate";
			btnCreate.Size = new Size(270, 55);
			btnCreate.TabIndex = 3;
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
			btnEdit.Location = new Point(500, 90);
			btnEdit.Name = "btnEdit";
			btnEdit.Size = new Size(270, 55);
			btnEdit.TabIndex = 2;
			btnEdit.Text = "Изменить";
			btnEdit.UseVisualStyleBackColor = false;
			btnEdit.Click += btnEdit_Click;
			// 
			// btnDelete
			// 
			btnDelete.BackColor = Color.Firebrick;
			btnDelete.FlatAppearance.BorderSize = 0;
			btnDelete.FlatStyle = FlatStyle.Flat;
			btnDelete.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
			btnDelete.ForeColor = Color.White;
			btnDelete.Location = new Point(500, 160);
			btnDelete.Name = "btnDelete";
			btnDelete.Size = new Size(270, 55);
			btnDelete.TabIndex = 1;
			btnDelete.Text = "Удалить";
			btnDelete.UseVisualStyleBackColor = false;
			btnDelete.Click += btnDelete_Click;
			// 
			// btnKafs
			// 
			btnKafs.BackColor = Color.MediumPurple;
			btnKafs.FlatAppearance.BorderSize = 0;
			btnKafs.FlatStyle = FlatStyle.Flat;
			btnKafs.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
			btnKafs.ForeColor = Color.White;
			btnKafs.Location = new Point(500, 230);
			btnKafs.Name = "btnKafs";
			btnKafs.Size = new Size(270, 55);
			btnKafs.TabIndex = 0;
			btnKafs.Text = "Кафедры";
			btnKafs.UseVisualStyleBackColor = false;
			btnKafs.Click += btnKafs_Click;
			// 
			// btnReport
			// 
			btnReport.BackColor = Color.FromArgb(0, 192, 192);
			btnReport.FlatAppearance.BorderSize = 0;
			btnReport.FlatStyle = FlatStyle.Flat;
			btnReport.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
			btnReport.ForeColor = Color.White;
			btnReport.Location = new Point(500, 302);
			btnReport.Name = "btnReport";
			btnReport.Size = new Size(270, 55);
			btnReport.TabIndex = 5;
			btnReport.Text = "Отчет по кафедрам";
			btnReport.UseVisualStyleBackColor = false;
			btnReport.Click += btnReport_Click;
			// 
			// Facs
			// 
			AutoScaleDimensions = new SizeF(8F, 20F);
			AutoScaleMode = AutoScaleMode.Font;
			BackColor = Color.WhiteSmoke;
			ClientSize = new Size(800, 450);
			Controls.Add(btnReport);
			Controls.Add(btnKafs);
			Controls.Add(btnDelete);
			Controls.Add(btnEdit);
			Controls.Add(btnCreate);
			Controls.Add(lstFacs);
			FormBorderStyle = FormBorderStyle.FixedSingle;
			MaximizeBox = true;
			Name = "Facs";
			StartPosition = FormStartPosition.CenterScreen;
			Text = "Факультеты";
			Load += Facs_Load;
			Resize += Facs_Resize;
			ResumeLayout(false);
		}

		#endregion

		private ListBox lstFacs;
		private Button btnCreate;
		private Button btnEdit;
		private Button btnDelete;
		private Button btnKafs;
		private Button btnReport;
	}
}