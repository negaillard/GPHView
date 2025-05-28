namespace AdminApp
{
	partial class ReportDates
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
			dtStart = new DateTimePicker();
			dtFinish = new DateTimePicker();
			btnToPdf = new Button();
			SuspendLayout();
			// 
			// dtStart
			// 
			dtStart.Font = new Font("Segoe UI", 12F);
			dtStart.Location = new Point(12, 12);
			dtStart.Name = "dtStart";
			dtStart.Size = new Size(250, 34);
			dtStart.TabIndex = 0;
			// 
			// dtFinish
			// 
			dtFinish.Font = new Font("Segoe UI", 12F);
			dtFinish.Location = new Point(341, 12);
			dtFinish.Name = "dtFinish";
			dtFinish.Size = new Size(250, 34);
			dtFinish.TabIndex = 1;
			// 
			// btnToPdf
			// 
			btnToPdf.Font = new Font("Segoe UI", 12F);
			btnToPdf.Location = new Point(214, 77);
			btnToPdf.Name = "btnToPdf";
			btnToPdf.Size = new Size(168, 46);
			btnToPdf.TabIndex = 2;
			btnToPdf.Text = "Сформировать отчет";
			btnToPdf.UseVisualStyleBackColor = true;
			btnToPdf.Click += btnToPdf_Click;
			// 
			// ReportDates
			// 
			AutoScaleDimensions = new SizeF(8F, 20F);
			AutoScaleMode = AutoScaleMode.Font;
			ClientSize = new Size(618, 135);
			Controls.Add(btnToPdf);
			Controls.Add(dtFinish);
			Controls.Add(dtStart);
			StartPosition = FormStartPosition.CenterScreen;
			Name = "ReportDates";
			Text = "Отчет";
			ResumeLayout(false);
		}

		#endregion

		private DateTimePicker dtStart;
		private DateTimePicker dtFinish;
		private Button btnToPdf;
	}
}