namespace AdminApp
{
	partial class GphCreate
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
			clbGroups = new CheckedListBox();
			label4 = new Label();
			cbWorker = new ComboBox();
			label5 = new Label();
			dtStart = new DateTimePicker();
			label6 = new Label();
			label7 = new Label();
			dtFinish = new DateTimePicker();
			label8 = new Label();
			txtHours = new TextBox();
			label9 = new Label();
			txtRate = new TextBox();
			btnSave = new Button();
			cbFac = new ComboBox();
			cbKaf = new ComboBox();
			cbNap = new ComboBox();
			label10 = new Label();
			cbSubject = new ComboBox();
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
			// clbGroups
			// 
			clbGroups.FormattingEnabled = true;
			clbGroups.Location = new Point(293, 113);
			clbGroups.Name = "clbGroups";
			clbGroups.Size = new Size(250, 290);
			clbGroups.TabIndex = 3;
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
			// cbWorker
			// 
			cbWorker.FormattingEnabled = true;
			cbWorker.Location = new Point(16, 259);
			cbWorker.Name = "cbWorker";
			cbWorker.Size = new Size(151, 28);
			cbWorker.TabIndex = 5;
			cbWorker.DisplayMember = "Name";   // то, что пользователь видит
			cbWorker.ValueMember = "Id";
			cbWorker.TextChanged += cbWorker_TextChanged;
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
			txtRate.Size = new Size(151, 27);
			txtRate.TabIndex = 14;
			// 
			// btnSave
			// 
			btnSave.Location = new Point(926, 409);
			btnSave.Name = "btnSave";
			btnSave.Size = new Size(151, 29);
			btnSave.TabIndex = 15;
			btnSave.Text = "Сохранить";
			btnSave.UseVisualStyleBackColor = true;
			btnSave.Click += btnSave_Click;
			// 
			// cbFac
			// 
			cbFac.FormattingEnabled = true;
			cbFac.Location = new Point(16, 35);
			cbFac.Name = "cbFac";
			cbFac.Size = new Size(151, 28);
			cbFac.TabIndex = 16;
			cbFac.DisplayMember = "Name";   // то, что пользователь видит
			cbFac.ValueMember = "Id";
			cbFac.SelectedIndexChanged += cbFac_SelectedIndexChanged;
			// 
			// cbKaf
			// 
			cbKaf.FormattingEnabled = true;
			cbKaf.Location = new Point(16, 105);
			cbKaf.Name = "cbKaf";
			cbKaf.Size = new Size(151, 28);
			cbKaf.TabIndex = 17;
			cbKaf.DisplayMember = "Name";   // то, что пользователь видит
			cbKaf.ValueMember = "Id";
			cbKaf.SelectedIndexChanged += cbKaf_SelectedIndexChanged;
			// 
			// cbNap
			// 
			cbNap.FormattingEnabled = true;
			cbNap.Location = new Point(16, 176);
			cbNap.Name = "cbNap";
			cbNap.Size = new Size(151, 28);
			cbNap.TabIndex = 18;
			cbNap.DisplayMember = "Name";   // то, что пользователь видит
			cbNap.ValueMember = "Id";
			cbNap.SelectedIndexChanged += cbNap_SelectedIndexChanged;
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
			// cbSubject
			// 
			cbSubject.FormattingEnabled = true;
			cbSubject.Location = new Point(714, 120);
			cbSubject.Name = "cbSubject";
			cbSubject.Size = new Size(151, 28);
			cbSubject.DisplayMember = "Name";   // то, что пользователь видит
			cbSubject.ValueMember = "Id";
			cbSubject.TabIndex = 20;
			// 
			// GphCreate
			// 
			AutoScaleDimensions = new SizeF(8F, 20F);
			AutoScaleMode = AutoScaleMode.Font;
			ClientSize = new Size(1089, 450);
			Controls.Add(cbSubject);
			Controls.Add(label10);
			Controls.Add(cbNap);
			Controls.Add(cbKaf);
			Controls.Add(cbFac);
			Controls.Add(btnSave);
			Controls.Add(txtRate);
			Controls.Add(label9);
			Controls.Add(txtHours);
			Controls.Add(label8);
			Controls.Add(dtFinish);
			Controls.Add(label7);
			Controls.Add(label6);
			Controls.Add(dtStart);
			Controls.Add(label5);
			Controls.Add(cbWorker);
			Controls.Add(label4);
			Controls.Add(clbGroups);
			Controls.Add(label3);
			Controls.Add(label2);
			Controls.Add(label1);
			Name = "GphCreate";
			Text = "Создание договора";
			Load += GphCreate_Load;
			ResumeLayout(false);
			PerformLayout();
		}

		#endregion

		private Label label1;
		private Label label2;
		private Label label3;
		private CheckedListBox clbGroups;
		private Label label4;
		private ComboBox cbWorker;
		private Label label5;
		private DateTimePicker dtStart;
		private Label label6;
		private Label label7;
		private DateTimePicker dtFinish;
		private Label label8;
		private TextBox txtHours;
		private Label label9;
		private TextBox txtRate;
		private Button btnSave;
		private ComboBox cbFac;
		private ComboBox cbKaf;
		private ComboBox cbNap;
		private Label label10;
		private ComboBox cbSubject;
	}
}