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
		private void InitializeComponent()
		{
			lstFacs = new ListBox();
			btnCreate = new Button();
			btnEdit = new Button();
			btnDelete = new Button();
			btnKafs = new Button();
			SuspendLayout();

			Font buttonFont = new Font("Segoe UI", 13F, FontStyle.Bold);
			Color blue = Color.DodgerBlue;
			Color green = Color.MediumSeaGreen;
			Color red = Color.Firebrick;
			Color purple = Color.MediumPurple;

			// 
			// lstFacs
			// 
			lstFacs.Font = new Font("Segoe UI", 13F);
			lstFacs.FormattingEnabled = true;
			lstFacs.ItemHeight = 30;
			lstFacs.Location = new Point(20, 20);
			lstFacs.Name = "lstFacs";
			lstFacs.Size = new Size(460, 400);
			lstFacs.BackColor = Color.WhiteSmoke;
			lstFacs.ForeColor = Color.Black;

			// 
			// btnCreate
			// 
			btnCreate.Font = buttonFont;
			btnCreate.Location = new Point(500, 20);
			btnCreate.Size = new Size(270, 55);
			btnCreate.Text = "Создать";
			btnCreate.FlatStyle = FlatStyle.Flat;
			btnCreate.FlatAppearance.BorderSize = 0;
			btnCreate.BackColor = blue;
			btnCreate.ForeColor = Color.White;
			btnCreate.Click += btnCreate_Click;

			// 
			// btnEdit
			// 
			btnEdit.Font = buttonFont;
			btnEdit.Location = new Point(500, 90);
			btnEdit.Size = new Size(270, 55);
			btnEdit.Text = "Изменить";
			btnEdit.FlatStyle = FlatStyle.Flat;
			btnEdit.FlatAppearance.BorderSize = 0;
			btnEdit.BackColor = green;
			btnEdit.ForeColor = Color.White;
			btnEdit.Click += btnEdit_Click;

			// 
			// btnDelete
			// 
			btnDelete.Font = buttonFont;
			btnDelete.Location = new Point(500, 160);
			btnDelete.Size = new Size(270, 55);
			btnDelete.Text = "Удалить";
			btnDelete.FlatStyle = FlatStyle.Flat;
			btnDelete.FlatAppearance.BorderSize = 0;
			btnDelete.BackColor = red;
			btnDelete.ForeColor = Color.White;
			btnDelete.Click += btnDelete_Click;

			// 
			// btnKafs
			// 
			btnKafs.Font = buttonFont;
			btnKafs.Location = new Point(500, 230);
			btnKafs.Size = new Size(270, 55);
			btnKafs.Text = "Кафедры";
			btnKafs.FlatStyle = FlatStyle.Flat;
			btnKafs.FlatAppearance.BorderSize = 0;
			btnKafs.BackColor = purple;
			btnKafs.ForeColor = Color.White;
			btnKafs.Click += btnKafs_Click;

			// 
			// Facs
			// 
			AutoScaleDimensions = new SizeF(8F, 20F);
			AutoScaleMode = AutoScaleMode.Font;
			ClientSize = new Size(800, 450);
			BackColor = Color.WhiteSmoke;
			Controls.Add(btnKafs);
			Controls.Add(btnDelete);
			Controls.Add(btnEdit);
			Controls.Add(btnCreate);
			Controls.Add(lstFacs);
			Name = "Facs";
			Text = "Факультеты";
			StartPosition = FormStartPosition.CenterScreen;
			FormBorderStyle = FormBorderStyle.FixedDialog;
			MaximizeBox = false;
			ResumeLayout(false);
		}

		#endregion

		private ListBox lstFacs;
		private Button btnCreate;
		private Button btnEdit;
		private Button btnDelete;
		private Button btnKafs;
	}
}