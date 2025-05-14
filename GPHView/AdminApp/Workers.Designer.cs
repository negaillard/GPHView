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
			WorkerName = new DataGridViewTextBoxColumn();
			Post = new DataGridViewTextBoxColumn();
			Rank = new DataGridViewTextBoxColumn();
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
			dgvWorkers.Columns.AddRange(new DataGridViewColumn[] { WorkerName, Post, Rank });
			dgvWorkers.Location = new Point(12, 70);
			dgvWorkers.Name = "dgvWorkers";
			dgvWorkers.RowHeadersWidth = 51;
			dgvWorkers.RowTemplate.Height = 29;
			dgvWorkers.Size = new Size(532, 338);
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
			btnNextPage.Location = new Point(281, 412);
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
			btnCreate.Location = new Point(550, 70);
			btnCreate.Name = "btnCreate";
			btnCreate.Size = new Size(238, 29);
			btnCreate.TabIndex = 6;
			btnCreate.Text = "Создать";
			btnCreate.UseVisualStyleBackColor = true;
			btnCreate.Click += btnCreate_Click;
			// 
			// btnEdit
			// 
			btnEdit.Location = new Point(550, 105);
			btnEdit.Name = "btnEdit";
			btnEdit.Size = new Size(238, 29);
			btnEdit.TabIndex = 7;
			btnEdit.Text = "Изменить";
			btnEdit.UseVisualStyleBackColor = true;
			// 
			// WorkerName
			// 
			WorkerName.HeaderText = "ФИО";
			WorkerName.MinimumWidth = 6;
			WorkerName.Name = "Name";
			WorkerName.Width = 125;
			// 
			// Post
			// 
			Post.HeaderText = "Должность";
			Post.MinimumWidth = 6;
			Post.Name = "Post";
			Post.Width = 125;
			// 
			// Rank
			// 
			Rank.HeaderText = "Звание";
			Rank.MinimumWidth = 6;
			Rank.Name = "Rank";
			Rank.Width = 125;
			// 
			// Workers
			// 
			AutoScaleDimensions = new SizeF(8F, 20F);
			AutoScaleMode = AutoScaleMode.Font;
			ClientSize = new Size(800, 450);
			Controls.Add(btnEdit);
			Controls.Add(btnCreate);
			Controls.Add(lblPageInfo);
			Controls.Add(btnNextPage);
			Controls.Add(btnPrevPage);
			Controls.Add(dgvWorkers);
			Controls.Add(btnSearch);
			Controls.Add(txtSearch);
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
		private DataGridViewTextBoxColumn WorkerName;
		private DataGridViewTextBoxColumn Post;
		private DataGridViewTextBoxColumn Rank;
	}
}