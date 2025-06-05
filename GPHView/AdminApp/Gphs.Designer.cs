namespace AdminApp
{
	partial class Gphs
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
			dgvGphs = new DataGridView();
			btnPrevPage = new Button();
			btnNextPage = new Button();
			lblPageInfo = new Label();
			btnCreate = new Button();
			cbOnlyActiveb = new CheckBox();
			cbOnlyActive = new CheckBox();
			((System.ComponentModel.ISupportInitialize)dgvGphs).BeginInit();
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
			// dgvGphs
			// 
			dgvGphs.AllowUserToAddRows = false;
			dgvGphs.AllowUserToDeleteRows = false;
			dgvGphs.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
			dgvGphs.BackgroundColor = SystemColors.Window;
			dgvGphs.BorderStyle = BorderStyle.Fixed3D;
			dgvGphs.ColumnHeadersHeight = 29;
			dgvGphs.Font = new Font("Segoe UI", 11F);
			dgvGphs.Location = new Point(20, 99);
			dgvGphs.Name = "dgvGphs";
			dgvGphs.ReadOnly = true;
			dgvGphs.RowHeadersWidth = 51;
			dgvGphs.RowTemplate.Height = 30;
			dgvGphs.Size = new Size(978, 291);
			dgvGphs.TabIndex = 3;
			dgvGphs.CellDoubleClick += dgvGphs_CellDoubleClick;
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
			btnPrevPage.Size = new Size(484, 40);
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
			btnNextPage.Location = new Point(510, 400);
			btnNextPage.Name = "btnNextPage";
			btnNextPage.Size = new Size(488, 40);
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
			btnCreate.Location = new Point(1014, 99);
			btnCreate.Name = "btnCreate";
			btnCreate.Size = new Size(260, 55);
			btnCreate.TabIndex = 1;
			btnCreate.Text = "Создать";
			btnCreate.UseVisualStyleBackColor = false;
			btnCreate.Click += btnCreate_Click;
			// 
			// cbOnlyActiveb
			// 
			cbOnlyActiveb.AutoSize = true;
			cbOnlyActiveb.Font = new Font("Segoe UI", 12F);
			cbOnlyActiveb.Location = new Point(100, 100);
			cbOnlyActiveb.Name = "cbOnlyActiveb";
			cbOnlyActiveb.Size = new Size(191, 32);
			cbOnlyActiveb.TabIndex = 1;
			cbOnlyActiveb.Text = "Только активные";
			cbOnlyActiveb.UseVisualStyleBackColor = true;
			// 
			// cbOnlyActive
			// 
			cbOnlyActive.AutoSize = true;
			cbOnlyActive.Font = new Font("Segoe UI", 12F);
			cbOnlyActive.Location = new Point(20, 60);
			cbOnlyActive.Name = "cbOnlyActive";
			cbOnlyActive.Size = new Size(191, 32);
			cbOnlyActive.TabIndex = 8;
			cbOnlyActive.Text = "Только активные";
			cbOnlyActive.UseVisualStyleBackColor = true;
			// 
			// Gphs
			// 
			AutoScaleDimensions = new SizeF(8F, 20F);
			AutoScaleMode = AutoScaleMode.Font;
			ClientSize = new Size(1286, 460);
			Controls.Add(cbOnlyActive);
			Controls.Add(btnCreate);
			Controls.Add(lblPageInfo);
			Controls.Add(btnNextPage);
			Controls.Add(btnPrevPage);
			Controls.Add(dgvGphs);
			Controls.Add(btnSearch);
			Controls.Add(txtSearch);
			Name = "Gphs";
			StartPosition = FormStartPosition.CenterScreen;
			Text = "Работники";
			((System.ComponentModel.ISupportInitialize)dgvGphs).EndInit();
			FormBorderStyle = FormBorderStyle.FixedSingle;
			MaximizeBox = true;
			Load += Gphs_Load;
			Resize += Gphs_Resize;
			ResumeLayout(false);
			PerformLayout();
		}

		#endregion

		private TextBox txtSearch;
		private Button btnSearch;
		private DataGridView dgvGphs;
		private Button btnPrevPage;
		private Button btnNextPage;
		private Label lblPageInfo;
		private Button btnCreate;
		private CheckBox cbOnlyActiveb;
		private CheckBox cbOnlyActive;
	}
}