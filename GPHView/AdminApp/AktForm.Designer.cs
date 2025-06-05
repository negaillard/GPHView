namespace AdminApp
{
	partial class AktForm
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
			groupBox1 = new GroupBox();
			label1 = new Label();
			txtId = new TextBox();
			label2 = new Label();
			txtWorker = new TextBox();
			label3 = new Label();
			txtStart = new TextBox();
			label4 = new Label();
			txtFinish = new TextBox();
			dgvMonths = new DataGridView();
			btnGeneratePdf = new Button();
			groupBox1.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)dgvMonths).BeginInit();
			SuspendLayout();
			// 
			// groupBox1
			// 
			groupBox1.Controls.Add(label1);
			groupBox1.Controls.Add(txtId);
			groupBox1.Controls.Add(label2);
			groupBox1.Controls.Add(txtWorker);
			groupBox1.Controls.Add(label3);
			groupBox1.Controls.Add(txtStart);
			groupBox1.Controls.Add(label4);
			groupBox1.Controls.Add(txtFinish);
			groupBox1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 204);
			groupBox1.Location = new Point(12, 12);
			groupBox1.Name = "groupBox1";
			groupBox1.Size = new Size(1099, 119);
			groupBox1.TabIndex = 0;
			groupBox1.TabStop = false;
			groupBox1.Text = "Данные договора";
			// 
			// label1
			// 
			label1.AutoSize = true;
			label1.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
			label1.Location = new Point(15, 33);
			label1.Name = "label1";
			label1.Size = new Size(167, 28);
			label1.TabIndex = 0;
			label1.Text = "Номер договора";
			// 
			// txtId
			// 
			txtId.Location = new Point(15, 64);
			txtId.Name = "txtId";
			txtId.ReadOnly = true;
			txtId.Size = new Size(240, 34);
			txtId.TabIndex = 1;
			// 
			// label2
			// 
			label2.AutoSize = true;
			label2.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
			label2.Location = new Point(280, 33);
			label2.Name = "label2";
			label2.Size = new Size(99, 28);
			label2.TabIndex = 2;
			label2.Text = "Работник";
			// 
			// txtWorker
			// 
			txtWorker.Location = new Point(280, 64);
			txtWorker.Name = "txtWorker";
			txtWorker.ReadOnly = true;
			txtWorker.Size = new Size(270, 34);
			txtWorker.TabIndex = 3;
			// 
			// label3
			// 
			label3.AutoSize = true;
			label3.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
			label3.Location = new Point(574, 33);
			label3.Name = "label3";
			label3.Size = new Size(123, 28);
			label3.TabIndex = 4;
			label3.Text = "Дата начала";
			// 
			// txtStart
			// 
			txtStart.Location = new Point(574, 64);
			txtStart.Name = "txtStart";
			txtStart.ReadOnly = true;
			txtStart.Size = new Size(240, 34);
			txtStart.TabIndex = 5;
			// 
			// label4
			// 
			label4.AutoSize = true;
			label4.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
			label4.Location = new Point(839, 33);
			label4.Name = "label4";
			label4.Size = new Size(160, 28);
			label4.TabIndex = 6;
			label4.Text = "Дата окончания";
			// 
			// txtFinish
			// 
			txtFinish.Location = new Point(839, 64);
			txtFinish.Name = "txtFinish";
			txtFinish.ReadOnly = true;
			txtFinish.Size = new Size(240, 34);
			txtFinish.TabIndex = 7;
			// 
			// dgvMonths
			// 
			dgvMonths.BackgroundColor = Color.White;
			dgvMonths.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			dgvMonths.Location = new Point(12, 137);
			dgvMonths.Name = "dgvMonths";
			dgvMonths.RowHeadersWidth = 51;
			dgvMonths.Size = new Size(1099, 343);
			dgvMonths.TabIndex = 1;
			dgvMonths.CellEndEdit += dgvMonths_CellEndEdit;
			dgvMonths.DataError += dgvMonths_DataError;
			// 
			// btnGeneratePdf
			// 
			btnGeneratePdf.BackColor = Color.DodgerBlue;
			btnGeneratePdf.FlatAppearance.BorderSize = 0;
			btnGeneratePdf.FlatStyle = FlatStyle.Flat;
			btnGeneratePdf.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
			btnGeneratePdf.ForeColor = Color.White;
			btnGeneratePdf.Location = new Point(861, 486);
			btnGeneratePdf.Name = "btnGeneratePdf";
			btnGeneratePdf.Size = new Size(250, 40);
			btnGeneratePdf.TabIndex = 24;
			btnGeneratePdf.Text = "Экспорт в PDF";
			btnGeneratePdf.UseVisualStyleBackColor = false;
			btnGeneratePdf.Click += btnGeneratePdf_Click;
			// 
			// AktForm
			// 
			AutoScaleDimensions = new SizeF(8F, 20F);
			AutoScaleMode = AutoScaleMode.Font;
			ClientSize = new Size(1123, 533);
			Controls.Add(btnGeneratePdf);
			Controls.Add(dgvMonths);
			Controls.Add(groupBox1);
			Name = "AktForm";
			StartPosition = FormStartPosition.CenterScreen;
			Text = "Акт по договору";
			Load += AktForm_Load;
			groupBox1.ResumeLayout(false);
			groupBox1.PerformLayout();
			((System.ComponentModel.ISupportInitialize)dgvMonths).EndInit();
			FormBorderStyle = FormBorderStyle.FixedSingle;
			MaximizeBox = true;
			Resize += AktForm_Resize;
			ResumeLayout(false);
		}

		#endregion

		private GroupBox groupBox1;
		private Label label4;
		private TextBox txtFinish;
		private TextBox txtStart;
		private Label label3;
		private TextBox txtWorker;
		private Label label2;
		private Label label1;
		private TextBox txtId;
		private DataGridView dgvMonths;
		private Button btnGeneratePdf;
	}
}