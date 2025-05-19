namespace AdminApp
{
	partial class GphViewForm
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
			label1 = new Label();
			label2 = new Label();
			label3 = new Label();
			label4 = new Label();
			label5 = new Label();
			dtStart = new DateTimePicker();
			label6 = new Label();
			label7 = new Label();
			dtFinish = new DateTimePicker();
			label8 = new Label();
			txtHours = new TextBox();
			label9 = new Label();
			txtRate = new TextBox();
			label10 = new Label();
			label11 = new Label();
			cbStatus = new CheckBox();
			txtFac = new TextBox();
			txtKaf = new TextBox();
			txtNap = new TextBox();
			txtWorker = new TextBox();
			txtSubject = new TextBox();
			lbGroups = new ListBox();
			btnToAkts = new Button();
			SuspendLayout();
			// 
			// label1
			// 
			label1.AutoSize = true;
			label1.Location = new Point(12, 10);
			label1.Name = "label1";
			label1.Size = new Size(78, 20);
			label1.TabIndex = 0;
			label1.Text = "Факультет";
			// 
			// label2
			// 
			label2.AutoSize = true;
			label2.Location = new Point(12, 80);
			label2.Name = "label2";
			label2.Size = new Size(69, 20);
			label2.TabIndex = 1;
			label2.Text = "Кафедра";
			// 
			// label3
			// 
			label3.AutoSize = true;
			label3.Location = new Point(12, 153);
			label3.Name = "label3";
			label3.Size = new Size(104, 20);
			label3.TabIndex = 2;
			label3.Text = "Направление";
			// 
			// label4
			// 
			label4.AutoSize = true;
			label4.Location = new Point(293, 90);
			label4.Name = "label4";
			label4.Size = new Size(61, 20);
			label4.TabIndex = 4;
			label4.Text = "Группы";
			// 
			// label5
			// 
			label5.AutoSize = true;
			label5.Location = new Point(12, 236);
			label5.Name = "label5";
			label5.Size = new Size(74, 20);
			label5.TabIndex = 6;
			label5.Text = "Работник";
			// 
			// dtStart
			// 
			dtStart.Enabled = false;
			dtStart.Location = new Point(293, 32);
			dtStart.Name = "dtStart";
			dtStart.Size = new Size(250, 27);
			dtStart.TabIndex = 7;
			// 
			// label6
			// 
			label6.AutoSize = true;
			label6.Location = new Point(293, 9);
			label6.Name = "label6";
			label6.Size = new Size(94, 20);
			label6.TabIndex = 8;
			label6.Text = "Дата начала";
			// 
			// label7
			// 
			label7.AutoSize = true;
			label7.Location = new Point(714, 10);
			label7.Name = "label7";
			label7.Size = new Size(131, 20);
			label7.TabIndex = 9;
			label7.Text = "Дата завершения";
			// 
			// dtFinish
			// 
			dtFinish.Enabled = false;
			dtFinish.Location = new Point(714, 33);
			dtFinish.Name = "dtFinish";
			dtFinish.Size = new Size(250, 27);
			dtFinish.TabIndex = 10;
			// 
			// label8
			// 
			label8.AutoSize = true;
			label8.Location = new Point(714, 173);
			label8.Name = "label8";
			label8.Size = new Size(96, 20);
			label8.TabIndex = 11;
			label8.Text = "Колво часов";
			// 
			// txtHours
			// 
			txtHours.Location = new Point(714, 196);
			txtHours.Name = "txtHours";
			txtHours.ReadOnly = true;
			txtHours.Size = new Size(151, 27);
			txtHours.TabIndex = 12;
			// 
			// label9
			// 
			label9.AutoSize = true;
			label9.Location = new Point(714, 263);
			label9.Name = "label9";
			label9.Size = new Size(74, 20);
			label9.TabIndex = 13;
			label9.Text = "ЗП за час";
			// 
			// txtRate
			// 
			txtRate.Location = new Point(714, 289);
			txtRate.Name = "txtRate";
			txtRate.ReadOnly = true;
			txtRate.Size = new Size(151, 27);
			txtRate.TabIndex = 14;
			// 
			// label10
			// 
			label10.AutoSize = true;
			label10.Location = new Point(714, 90);
			label10.Name = "label10";
			label10.Size = new Size(70, 20);
			label10.TabIndex = 19;
			label10.Text = "Предмет";
			// 
			// label11
			// 
			label11.AutoSize = true;
			label11.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
			label11.Location = new Point(16, 332);
			label11.Name = "label11";
			label11.Size = new Size(55, 20);
			label11.TabIndex = 21;
			label11.Text = "Статус";
			// 
			// cbStatus
			// 
			cbStatus.AutoSize = true;
			cbStatus.Location = new Point(16, 355);
			cbStatus.Name = "cbStatus";
			cbStatus.Size = new Size(88, 24);
			cbStatus.TabIndex = 22;
			cbStatus.Text = "Активен";
			cbStatus.UseVisualStyleBackColor = true;
			cbStatus.CheckedChanged += cbStatus_CheckedChanged;
			// 
			// txtFac
			// 
			txtFac.Location = new Point(16, 32);
			txtFac.Name = "txtFac";
			txtFac.ReadOnly = true;
			txtFac.Size = new Size(202, 27);
			txtFac.TabIndex = 23;
			// 
			// txtKaf
			// 
			txtKaf.Location = new Point(16, 103);
			txtKaf.Name = "txtKaf";
			txtKaf.ReadOnly = true;
			txtKaf.Size = new Size(202, 27);
			txtKaf.TabIndex = 24;
			// 
			// txtNap
			// 
			txtNap.Location = new Point(16, 176);
			txtNap.Name = "txtNap";
			txtNap.ReadOnly = true;
			txtNap.Size = new Size(202, 27);
			txtNap.TabIndex = 25;
			// 
			// txtWorker
			// 
			txtWorker.Location = new Point(16, 256);
			txtWorker.Name = "txtWorker";
			txtWorker.ReadOnly = true;
			txtWorker.Size = new Size(202, 27);
			txtWorker.TabIndex = 26;
			// 
			// txtSubject
			// 
			txtSubject.Location = new Point(714, 113);
			txtSubject.Name = "txtSubject";
			txtSubject.ReadOnly = true;
			txtSubject.Size = new Size(202, 27);
			txtSubject.TabIndex = 27;
			// 
			// lbGroups
			// 
			lbGroups.FormattingEnabled = true;
			lbGroups.Location = new Point(293, 113);
			lbGroups.Name = "lbGroups";
			lbGroups.SelectionMode = SelectionMode.None;
			lbGroups.Size = new Size(250, 244);
			lbGroups.TabIndex = 29;
			// 
			// btnToAkts
			// 
			btnToAkts.Font = new Font("Segoe UI", 15F);
			btnToAkts.Location = new Point(714, 352);
			btnToAkts.Name = "btnToAkts";
			btnToAkts.Size = new Size(363, 86);
			btnToAkts.TabIndex = 30;
			btnToAkts.Text = "Перейти к акту о выполненных работах";
			btnToAkts.UseVisualStyleBackColor = true;
			btnToAkts.Click += btnToAkts_Click;
			// 
			// GphViewForm
			// 
			AutoScaleDimensions = new SizeF(8F, 20F);
			AutoScaleMode = AutoScaleMode.Font;
			ClientSize = new Size(1089, 450);
			Controls.Add(btnToAkts);
			Controls.Add(lbGroups);
			Controls.Add(txtSubject);
			Controls.Add(txtWorker);
			Controls.Add(txtNap);
			Controls.Add(txtKaf);
			Controls.Add(txtFac);
			Controls.Add(cbStatus);
			Controls.Add(label11);
			Controls.Add(label10);
			Controls.Add(txtRate);
			Controls.Add(label9);
			Controls.Add(txtHours);
			Controls.Add(label8);
			Controls.Add(dtFinish);
			Controls.Add(label7);
			Controls.Add(label6);
			Controls.Add(dtStart);
			Controls.Add(label5);
			Controls.Add(label4);
			Controls.Add(label3);
			Controls.Add(label2);
			Controls.Add(label1);
			Name = "GphViewForm";
			Text = "Просмотр договора";
			Load += GphViewForm_Load;
			ResumeLayout(false);
			PerformLayout();
		}

		#endregion

		private Label label1;
		private Label label2;
		private Label label3;
		private CheckedListBox clbGroups;
		private Label label4;
		private Label label5;
		private DateTimePicker dtStart;
		private Label label6;
		private Label label7;
		private DateTimePicker dtFinish;
		private Label label8;
		private TextBox txtHours;
		private Label label9;
		private TextBox txtRate;
		private Label label10;
		private Label label11;
		private CheckBox cbStatus;
		private TextBox txtFac;
		private TextBox txtKaf;
		private TextBox txtWorker;
		private TextBox txtNap;
		private TextBox txtSubject;
		private ListBox lbGroups;
		private Button btnToAkts;
	}
}
