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
		private void InitializeComponent()
		{
			groupBox1 = new GroupBox();
			label4 = new Label();
			txtFinish = new TextBox();
			txtStart = new TextBox();
			label3 = new Label();
			txtWorker = new TextBox();
			label2 = new Label();
			label1 = new Label();
			txtId = new TextBox();
			dgvMonths = new DataGridView();
			groupBox1.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)dgvMonths).BeginInit();
			SuspendLayout();
			// 
			// groupBox1
			// 
			groupBox1.Controls.Add(label4);
			groupBox1.Controls.Add(txtFinish);
			groupBox1.Controls.Add(txtStart);
			groupBox1.Controls.Add(label3);
			groupBox1.Controls.Add(txtWorker);
			groupBox1.Controls.Add(label2);
			groupBox1.Controls.Add(label1);
			groupBox1.Controls.Add(txtId);
			groupBox1.Location = new Point(12, 12);
			groupBox1.Name = "groupBox1";
			groupBox1.Size = new Size(1099, 105);
			groupBox1.TabIndex = 0;
			groupBox1.TabStop = false;
			groupBox1.Text = "Данные договора";
			// 
			// label4
			// 
			label4.AutoSize = true;
			label4.Location = new Point(851, 33);
			label4.Name = "label4";
			label4.Size = new Size(125, 20);
			label4.TabIndex = 7;
			label4.Text = "Дата  окончания";
			// 
			// txtFinish
			// 
			txtFinish.Location = new Point(851, 56);
			txtFinish.Name = "txtFinish";
			txtFinish.Size = new Size(241, 27);
			txtFinish.TabIndex = 6;
			// 
			// txtStart
			// 
			txtStart.Location = new Point(569, 56);
			txtStart.Name = "txtStart";
			txtStart.Size = new Size(241, 27);
			txtStart.TabIndex = 5;
			// 
			// label3
			// 
			label3.AutoSize = true;
			label3.Location = new Point(569, 33);
			label3.Name = "label3";
			label3.Size = new Size(94, 20);
			label3.TabIndex = 4;
			label3.Text = "Дата начала";
			// 
			// txtWorker
			// 
			txtWorker.Location = new Point(287, 56);
			txtWorker.Name = "txtWorker";
			txtWorker.Size = new Size(241, 27);
			txtWorker.TabIndex = 3;
			// 
			// label2
			// 
			label2.AutoSize = true;
			label2.Location = new Point(287, 33);
			label2.Name = "label2";
			label2.Size = new Size(74, 20);
			label2.TabIndex = 2;
			label2.Text = "Работник";
			// 
			// label1
			// 
			label1.AutoSize = true;
			label1.Location = new Point(6, 33);
			label1.Name = "label1";
			label1.Size = new Size(127, 20);
			label1.TabIndex = 1;
			label1.Text = "Номер договора";
			// 
			// txtId
			// 
			txtId.Location = new Point(6, 56);
			txtId.Name = "txtId";
			txtId.Size = new Size(241, 27);
			txtId.TabIndex = 0;
			// 
			// dgvMonths
			// 
			dgvMonths.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			dgvMonths.Location = new Point(12, 123);
			dgvMonths.Name = "dgvMonths";
			dgvMonths.RowHeadersWidth = 51;
			dgvMonths.Size = new Size(1099, 315);
			dgvMonths.TabIndex = 1;
			// 
			// AktForm
			// 
			AutoScaleDimensions = new SizeF(8F, 20F);
			AutoScaleMode = AutoScaleMode.Font;
			ClientSize = new Size(1123, 450);
			Controls.Add(dgvMonths);
			Controls.Add(groupBox1);
			Name = "AktForm";
			Text = "AktForm";
			Load += AktForm_Load;
			groupBox1.ResumeLayout(false);
			groupBox1.PerformLayout();
			((System.ComponentModel.ISupportInitialize)dgvMonths).EndInit();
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
	}
}