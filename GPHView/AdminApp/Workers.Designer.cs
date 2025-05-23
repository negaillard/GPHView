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
		private void InitializeComponent()
		{
			txtSearch = new TextBox();
			btnSearch = new Button();
			dgvWorkers = new DataGridView();
			btnPrevPage = new Button();
			btnNextPage = new Button();
			lblPageInfo = new Label();
			btnCreate = new Button();
			btnEdit = new Button();
			((System.ComponentModel.ISupportInitialize)dgvWorkers).BeginInit();
			SuspendLayout();
			// 
			// txtSearch
			// 
			txtSearch.Location = new Point(12, 12);
			txtSearch.Name = "txtSearch";
			txtSearch.Size = new Size(432, 27);
			txtSearch.TabIndex = 0;
			// 
			// btnSearch
			// 
			btnSearch.Location = new Point(450, 12);
			btnSearch.Name = "btnSearch";
			btnSearch.Size = new Size(94, 29);
			btnSearch.TabIndex = 1;
			btnSearch.Text = "Поиск";
			btnSearch.UseVisualStyleBackColor = true;
			btnSearch.Click += btnSearch_Click;
			// 
			// dgvWorkers
			// 
			dgvWorkers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			dgvWorkers.Location = new Point(12, 70);
			dgvWorkers.Name = "dgvWorkers";
			dgvWorkers.RowHeadersWidth = 51;
			dgvWorkers.Size = new Size(753, 338);
			dgvWorkers.TabIndex = 2;
			dgvWorkers.CellDoubleClick += dgvWorkers_CellDoubleClick;
			// 
			// btnPrevPage
			// 
			btnPrevPage.Location = new Point(12, 412);
			btnPrevPage.Name = "btnPrevPage";
			btnPrevPage.Size = new Size(263, 29);
			btnPrevPage.TabIndex = 3;
			btnPrevPage.Text = "<--";
			btnPrevPage.UseVisualStyleBackColor = true;
			btnPrevPage.Click += btnPrevPage_Click;
			// 
			// btnNextPage
			// 
			btnNextPage.Location = new Point(502, 414);
			btnNextPage.Name = "btnNextPage";
			btnNextPage.Size = new Size(263, 29);
			btnNextPage.TabIndex = 4;
			btnNextPage.Text = "-->";
			btnNextPage.UseVisualStyleBackColor = true;
			btnNextPage.Click += btnNextPage_Click;
			// 
			// lblPageInfo
			// 
			lblPageInfo.AutoSize = true;
			lblPageInfo.Location = new Point(12, 42);
			lblPageInfo.Name = "lblPageInfo";
			lblPageInfo.Size = new Size(50, 20);
			lblPageInfo.TabIndex = 5;
			lblPageInfo.Text = "label1";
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
			// btnEdit
			// 
			btnEdit.Font = new Font("Segoe UI", 12F);
			btnEdit.Location = new Point(771, 131);
			btnEdit.Name = "btnEdit";
			btnEdit.Size = new Size(266, 50);
			btnEdit.TabIndex = 7;
			btnEdit.Text = "Изменить";
			btnEdit.UseVisualStyleBackColor = true;
			// 
			// Workers
			// 
			AutoScaleDimensions = new SizeF(8F, 20F);
			AutoScaleMode = AutoScaleMode.Font;
			ClientSize = new Size(1049, 460);
			Controls.Add(btnEdit);
			Controls.Add(btnCreate);
			Controls.Add(lblPageInfo);
			Controls.Add(btnNextPage);
			Controls.Add(btnPrevPage);
			Controls.Add(dgvWorkers);
			Controls.Add(btnSearch);
			Controls.Add(txtSearch);
			Name = "Workers";
			Text = "Работники";
			((System.ComponentModel.ISupportInitialize)dgvWorkers).EndInit();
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
		private Button btnEdit;
	}
}