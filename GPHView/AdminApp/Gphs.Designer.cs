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
		private void InitializeComponent()
		{
			txtSearch = new TextBox();
			btnSearch = new Button();
			dgvGphs = new DataGridView();
			GphId = new DataGridViewTextBoxColumn();
			Worker = new DataGridViewTextBoxColumn();
			Subject = new DataGridViewTextBoxColumn();
			Groups = new DataGridViewTextBoxColumn();
			DateStart = new DataGridViewTextBoxColumn();
			DateFinish = new DataGridViewTextBoxColumn();
			btnPrevPage = new Button();
			btnNextPage = new Button();
			lblPageInfo = new Label();
			btnCreate = new Button();
			btnEdit = new Button();
			cbOnlyActive = new CheckBox();
			((System.ComponentModel.ISupportInitialize)dgvGphs).BeginInit();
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
			btnSearch.Location = new Point(621, 12);
			btnSearch.Name = "btnSearch";
			btnSearch.Size = new Size(94, 29);
			btnSearch.TabIndex = 1;
			btnSearch.Text = "Поиск";
			btnSearch.UseVisualStyleBackColor = true;
			btnSearch.Click += btnSearch_Click;
			// 
			// dgvGphs
			// 
			dgvGphs.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			dgvGphs.Columns.AddRange(new DataGridViewColumn[] { GphId, Worker, Subject, Groups, DateStart, DateFinish });
			dgvGphs.Location = new Point(12, 70);
			dgvGphs.Name = "dgvGphs";
			dgvGphs.RowHeadersWidth = 51;
			dgvGphs.Size = new Size(868, 338);
			dgvGphs.TabIndex = 2;
			dgvGphs.CellDoubleClick += dgvGphs_CellDoubleClick;
			// 
			// GphId
			// 
			GphId.HeaderText = "Номер договора";
			GphId.MinimumWidth = 6;
			GphId.Name = "Id";
			GphId.Width = 125;
			// 
			// WorkerName
			// 
			Worker.HeaderText = "Работник";
			Worker.MinimumWidth = 6;
			Worker.Name = "WorkerName";
			Worker.Width = 125;
			// 
			// Subject
			// 
			Subject.HeaderText = "Предмет";
			Subject.MinimumWidth = 6;
			Subject.Name = "Subject";
			Subject.Width = 125;
			// 
			// Groups
			// 
			Groups.HeaderText = "Группы";
			Groups.MinimumWidth = 6;
			Groups.Name = "Groups";
			Groups.Width = 125;
			// 
			// DateStart
			// 
			DateStart.HeaderText = "Дата начала";
			DateStart.MinimumWidth = 6;
			DateStart.Name = "DateStart";
			DateStart.Width = 125;
			// 
			// DateFinish
			// 
			DateFinish.HeaderText = "Дата окончания";
			DateFinish.MinimumWidth = 6;
			DateFinish.Name = "DateFinish";
			DateFinish.Width = 125;
			// 
			// btnPrevPage
			// 
			btnPrevPage.Location = new Point(171, 409);
			btnPrevPage.Name = "btnPrevPage";
			btnPrevPage.Size = new Size(263, 29);
			btnPrevPage.TabIndex = 3;
			btnPrevPage.Text = "<--";
			btnPrevPage.UseVisualStyleBackColor = true;
			btnPrevPage.Click += btnPrevPage_Click;
			// 
			// btnNextPage
			// 
			btnNextPage.Location = new Point(440, 409);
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
			btnCreate.Location = new Point(886, 70);
			btnCreate.Name = "btnCreate";
			btnCreate.Size = new Size(238, 29);
			btnCreate.TabIndex = 6;
			btnCreate.Text = "Создать";
			btnCreate.UseVisualStyleBackColor = true;
			btnCreate.Click += btnCreate_Click;
			// 
			// btnEdit
			// 
			btnEdit.Location = new Point(886, 105);
			btnEdit.Name = "btnEdit";
			btnEdit.Size = new Size(238, 29);
			btnEdit.TabIndex = 7;
			btnEdit.Text = "Изменить";
			btnEdit.UseVisualStyleBackColor = true;
			// 
			// cbOnlyActive
			// 
			cbOnlyActive.AutoSize = true;
			cbOnlyActive.Location = new Point(450, 14);
			cbOnlyActive.Name = "cbOnlyActive";
			cbOnlyActive.Size = new Size(150, 24);
			cbOnlyActive.TabIndex = 8;
			cbOnlyActive.Text = "Только активные";
			cbOnlyActive.UseVisualStyleBackColor = true;
			// 
			// Gphs
			// 
			AutoScaleDimensions = new SizeF(8F, 20F);
			AutoScaleMode = AutoScaleMode.Font;
			ClientSize = new Size(1136, 450);
			Controls.Add(cbOnlyActive);
			Controls.Add(btnEdit);
			Controls.Add(btnCreate);
			Controls.Add(lblPageInfo);
			Controls.Add(btnNextPage);
			Controls.Add(btnPrevPage);
			Controls.Add(dgvGphs);
			Controls.Add(btnSearch);
			Controls.Add(txtSearch);
			Name = "Gphs";
			Text = "Договора ГПХ";
			((System.ComponentModel.ISupportInitialize)dgvGphs).EndInit();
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
		private Button btnEdit;
		private DataGridViewTextBoxColumn Worker;
		private DataGridViewTextBoxColumn Subject;
		private DataGridViewTextBoxColumn Groups;
		private DataGridViewTextBoxColumn DateStart;
		private DataGridViewTextBoxColumn DateFinish;
		private DataGridViewTextBoxColumn GphId;
		private CheckBox cbOnlyActive;
	}
}