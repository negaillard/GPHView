namespace AdminApp
{
	partial class Workers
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
			txtSearch = new TextBox();
			btnSearch = new Button();
			dgvWorkers = new DataGridView();
			btnPrevPage = new Button();
			btnNextPage = new Button();
			lblPageInfo = new Label();
			btnCreate = new Button();
			((System.ComponentModel.ISupportInitialize)dgvWorkers).BeginInit();
			SuspendLayout();
			// 
			// txtSearch
			// 
			txtSearch.Font = new Font("Segoe UI", 12F);
			txtSearch.Location = new Point(20, 20);
			txtSearch.Name = "txtSearch";
			txtSearch.Size = new Size(746, 34);
			txtSearch.TabIndex = 0;
			// 
			// btnSearch
			// 
			btnSearch.BackColor = Color.DodgerBlue;
			btnSearch.FlatAppearance.BorderSize = 0;
			btnSearch.FlatStyle = FlatStyle.Flat;
			btnSearch.Font = new Font("Segoe UI", 12F);
			btnSearch.ForeColor = Color.White;
			btnSearch.Location = new Point(772, 20);
			btnSearch.Name = "btnSearch";
			btnSearch.Size = new Size(120, 34);
			btnSearch.TabIndex = 1;
			btnSearch.Text = "🔍";
			btnSearch.UseVisualStyleBackColor = false;
			btnSearch.Click += btnSearch_Click;
			// 
			// dgvWorkers
			// 
			dgvWorkers.AllowUserToAddRows = false;
			dgvWorkers.AllowUserToDeleteRows = false;
			dgvWorkers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
			dgvWorkers.BackgroundColor = SystemColors.Window;
			dgvWorkers.BorderStyle = BorderStyle.Fixed3D;
			dgvWorkers.ColumnHeadersHeight = 29;
			dgvWorkers.Font = new Font("Segoe UI", 11F);
			dgvWorkers.Location = new Point(20, 70);
			dgvWorkers.Name = "dgvWorkers";
			dgvWorkers.ReadOnly = true;
			dgvWorkers.RowHeadersWidth = 51;
			dgvWorkers.RowTemplate.Height = 30;
			dgvWorkers.Size = new Size(746, 320);
			dgvWorkers.TabIndex = 3;
			dgvWorkers.CellDoubleClick += dgvWorkers_CellDoubleClick;
			// 
			// btnPrevPage
			// 
			btnPrevPage.BackColor = Color.DodgerBlue;
			btnPrevPage.FlatAppearance.BorderSize = 0;
			btnPrevPage.FlatStyle = FlatStyle.Flat;
			btnPrevPage.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
			btnPrevPage.ForeColor = Color.White;
			btnPrevPage.Location = new Point(20, 400);
			btnPrevPage.Name = "btnPrevPage";
			btnPrevPage.Size = new Size(371, 40);
			btnPrevPage.TabIndex = 6;
			btnPrevPage.Text = "<-- Назад";
			btnPrevPage.UseVisualStyleBackColor = true;
			btnPrevPage.Click += btnPrevPage_Click;
			// 
			// btnNextPage
			// 
			btnNextPage.BackColor = Color.DodgerBlue;
			btnNextPage.FlatAppearance.BorderSize = 0;
			btnNextPage.FlatStyle = FlatStyle.Flat;
			btnNextPage.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
			btnNextPage.ForeColor = Color.White;
			btnNextPage.Location = new Point(397, 400);
			btnNextPage.Name = "btnNextPage";
			btnNextPage.Size = new Size(371, 40);
			btnNextPage.TabIndex = 7;
			btnNextPage.Text = "Вперёд -->";
			btnNextPage.UseVisualStyleBackColor = true;
			btnNextPage.Click += btnNextPage_Click;
			// 
			// lblPageInfo
			// 
			lblPageInfo.AutoSize = true;
			lblPageInfo.Font = new Font("Segoe UI", 10F);
			lblPageInfo.Location = new Point(898, 28);
			lblPageInfo.Name = "lblPageInfo";
			lblPageInfo.Size = new Size(100, 23);
			lblPageInfo.TabIndex = 2;
			lblPageInfo.Text = "Страница 1";
			// 
			// btnCreate
			// 
			btnCreate.BackColor = Color.DodgerBlue;
			btnCreate.FlatAppearance.BorderSize = 0;
			btnCreate.FlatStyle = FlatStyle.Flat;
			btnCreate.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
			btnCreate.ForeColor = Color.White;
			btnCreate.Location = new Point(771, 70);
			btnCreate.Name = "btnCreate";
			btnCreate.Size = new Size(260, 55);
			btnCreate.TabIndex = 1;
			btnCreate.Text = "Создать";
			btnCreate.UseVisualStyleBackColor = false;
			btnCreate.Click += btnCreate_Click;
			// 
			// Workers
			// 
			AutoScaleDimensions = new SizeF(8F, 20F);
			AutoScaleMode = AutoScaleMode.Font;
			ClientSize = new Size(1049, 460);
			Controls.Add(btnCreate);
			Controls.Add(lblPageInfo);
			Controls.Add(btnNextPage);
			Controls.Add(btnPrevPage);
			Controls.Add(dgvWorkers);
			Controls.Add(btnSearch);
			Controls.Add(txtSearch);
			Name = "Workers";
			StartPosition = FormStartPosition.CenterScreen;
			Text = "Работники";
			((System.ComponentModel.ISupportInitialize)dgvWorkers).EndInit();
			FormBorderStyle = FormBorderStyle.FixedSingle;
			MaximizeBox = true;
			Load += Workers_Load;
			Resize += Workers_Resize;
			ResumeLayout(false);
			PerformLayout();
		}

		#endregion

		private TextBox txtSearch;
		private Button btnSearch;
		private DataGridView dgvWorkers;
		private Button btnPrevPage;
		private Button btnNextPage;
		private Label lblPageInfo;
		private Button btnCreate;
	}
}