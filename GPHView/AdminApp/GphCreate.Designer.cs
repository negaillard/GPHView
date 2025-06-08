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
		/// 
		private Size originalFormSize;
		private Dictionary<Control, Rectangle> originalControlBounds = new();
		private void InitializeComponent()
		{
			label1 = new Label();
			cbFac = new ComboBox();
			label2 = new Label();
			cbKaf = new ComboBox();
			label3 = new Label();
			cbNap = new ComboBox();
			label5 = new Label();
			cbWorker = new ComboBox();
			label6 = new Label();
			dtStart = new DateTimePicker();
			label4 = new Label();
			clbGroups = new CheckedListBox();
			label7 = new Label();
			dtFinish = new DateTimePicker();
			label10 = new Label();
			cbSubject = new ComboBox();
			label8 = new Label();
			txtHours = new TextBox();
			label9 = new Label();
			txtRate = new TextBox();
			btnSave = new Button();
			SuspendLayout();
			// 
			// label1
			// 
			label1.AutoSize = true;
			label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
			label1.Location = new Point(12, 10);
			label1.Name = "label1";
			label1.Size = new Size(112, 28);
			label1.TabIndex = 0;
			label1.Text = "Факультет";
			// 
			// cbFac
			// 
			cbFac.DisplayMember = "Name";
			cbFac.DropDownStyle = ComboBoxStyle.DropDownList;
			cbFac.Font = new Font("Segoe UI", 12F);
			cbFac.Location = new Point(16, 41);
			cbFac.Name = "cbFac";
			cbFac.Size = new Size(347, 36);
			cbFac.TabIndex = 1;
			cbFac.ValueMember = "Id";
			cbFac.SelectedIndexChanged += cbFac_SelectedIndexChanged;
			// 
			// label2
			// 
			label2.AutoSize = true;
			label2.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
			label2.Location = new Point(12, 80);
			label2.Name = "label2";
			label2.Size = new Size(98, 28);
			label2.TabIndex = 2;
			label2.Text = "Кафедра";
			// 
			// cbKaf
			// 
			cbKaf.DisplayMember = "Name";
			cbKaf.DropDownStyle = ComboBoxStyle.DropDownList;
			cbKaf.Font = new Font("Segoe UI", 12F);
			cbKaf.Location = new Point(16, 111);
			cbKaf.Name = "cbKaf";
			cbKaf.Size = new Size(347, 36);
			cbKaf.TabIndex = 3;
			cbKaf.ValueMember = "Id";
			cbKaf.SelectedIndexChanged += cbKaf_SelectedIndexChanged;
			// 
			// label3
			// 
			label3.AutoSize = true;
			label3.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
			label3.Location = new Point(12, 153);
			label3.Name = "label3";
			label3.Size = new Size(144, 28);
			label3.TabIndex = 4;
			label3.Text = "Направление";
			// 
			// cbNap
			// 
			cbNap.DisplayMember = "Name";
			cbNap.DropDownStyle = ComboBoxStyle.DropDownList;
			cbNap.Font = new Font("Segoe UI", 12F);
			cbNap.Location = new Point(16, 184);
			cbNap.Name = "cbNap";
			cbNap.Size = new Size(347, 36);
			cbNap.TabIndex = 5;
			cbNap.ValueMember = "Id";
			cbNap.SelectedIndexChanged += cbNap_SelectedIndexChanged;
			// 
			// label5
			// 
			label5.AutoSize = true;
			label5.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
			label5.Location = new Point(12, 236);
			label5.Name = "label5";
			label5.Size = new Size(103, 28);
			label5.TabIndex = 6;
			label5.Text = "Работник";
			// 
			// cbWorker
			// 
			cbWorker.DisplayMember = "Name";
			cbWorker.Font = new Font("Segoe UI", 12F);
			cbWorker.FormattingEnabled = true;
			cbWorker.Location = new Point(16, 267);
			cbWorker.Name = "cbWorker";
			cbWorker.Size = new Size(347, 36);
			cbWorker.TabIndex = 5;
			cbWorker.ValueMember = "Id";
			cbWorker.TextChanged += cbWorker_TextChanged;
			// 
			// label6
			// 
			label6.AutoSize = true;
			label6.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
			label6.Location = new Point(397, 7);
			label6.Name = "label6";
			label6.Size = new Size(134, 28);
			label6.TabIndex = 8;
			label6.Text = "Дата начала";
			// 
			// dtStart
			// 
			dtStart.Font = new Font("Segoe UI", 12F);
			dtStart.Location = new Point(397, 37);
			dtStart.Name = "dtStart";
			dtStart.Size = new Size(250, 34);
			dtStart.TabIndex = 9;
			// 
			// label4
			// 
			label4.AutoSize = true;
			label4.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
			label4.Location = new Point(397, 88);
			label4.Name = "label4";
			label4.Size = new Size(84, 28);
			label4.TabIndex = 10;
			label4.Text = "Группы";
			// 
			// clbGroups
			// 
			clbGroups.Font = new Font("Segoe UI", 12F);
			clbGroups.Location = new Point(397, 120);
			clbGroups.Name = "clbGroups";
			clbGroups.Size = new Size(250, 265);
			clbGroups.TabIndex = 11;
			// 
			// label7
			// 
			label7.AutoSize = true;
			label7.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
			label7.Location = new Point(714, 10);
			label7.Name = "label7";
			label7.Size = new Size(185, 28);
			label7.TabIndex = 12;
			label7.Text = "Дата завершения";
			// 
			// dtFinish
			// 
			dtFinish.Font = new Font("Segoe UI", 12F);
			dtFinish.Location = new Point(714, 39);
			dtFinish.Name = "dtFinish";
			dtFinish.Size = new Size(250, 34);
			dtFinish.TabIndex = 13;
			// 
			// label10
			// 
			label10.AutoSize = true;
			label10.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
			label10.Location = new Point(714, 90);
			label10.Name = "label10";
			label10.Size = new Size(98, 28);
			label10.TabIndex = 14;
			label10.Text = "Предмет";
			// 
			// cbSubject
			// 
			cbSubject.DisplayMember = "Name";
			cbSubject.DropDownStyle = ComboBoxStyle.DropDownList;
			cbSubject.Font = new Font("Segoe UI", 12F);
			cbSubject.Location = new Point(714, 120);
			cbSubject.Name = "cbSubject";
			cbSubject.Size = new Size(363, 36);
			cbSubject.TabIndex = 15;
			cbSubject.ValueMember = "Id";
			// 
			// label8
			// 
			label8.AutoSize = true;
			label8.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
			label8.Location = new Point(714, 173);
			label8.Name = "label8";
			label8.Size = new Size(144, 28);
			label8.TabIndex = 16;
			label8.Text = "Кол-во часов";
			// 
			// txtHours
			// 
			txtHours.Font = new Font("Segoe UI", 12F);
			txtHours.Location = new Point(714, 204);
			txtHours.Name = "txtHours";
			txtHours.ReadOnly = true;
			txtHours.Size = new Size(151, 34);
			txtHours.TabIndex = 17;
			// 
			// label9
			// 
			label9.AutoSize = true;
			label9.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
			label9.Location = new Point(714, 263);
			label9.Name = "label9";
			label9.Size = new Size(104, 28);
			label9.TabIndex = 18;
			label9.Text = "ЗП за час";
			// 
			// txtRate
			// 
			txtRate.Font = new Font("Segoe UI", 12F);
			txtRate.Location = new Point(714, 294);
			txtRate.Name = "txtRate";
			txtRate.Size = new Size(151, 34);
			txtRate.TabIndex = 19;
			// 
			// btnSave
			// 
			btnSave.BackColor = Color.FromArgb(0, 120, 215);
			btnSave.FlatAppearance.BorderSize = 0;
			btnSave.FlatStyle = FlatStyle.Flat;
			btnSave.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
			btnSave.ForeColor = Color.White;
			btnSave.Location = new Point(926, 409);
			btnSave.Name = "btnSave";
			btnSave.Size = new Size(151, 40);
			btnSave.TabIndex = 20;
			btnSave.Text = "Сохранить";
			btnSave.UseVisualStyleBackColor = false;
			btnSave.Click += btnSave_Click;
			// 
			// GphCreate
			// 
			AutoScaleDimensions = new SizeF(8F, 20F);
			AutoScaleMode = AutoScaleMode.Font;
			ClientSize = new Size(1100, 470);
			Controls.Add(label1);
			Controls.Add(cbFac);
			Controls.Add(label2);
			Controls.Add(cbKaf);
			Controls.Add(label3);
			Controls.Add(cbNap);
			Controls.Add(label5);
			Controls.Add(cbWorker);
			Controls.Add(label6);
			Controls.Add(dtStart);
			Controls.Add(label4);
			Controls.Add(clbGroups);
			Controls.Add(label7);
			Controls.Add(dtFinish);
			Controls.Add(label10);
			Controls.Add(cbSubject);
			Controls.Add(label8);
			Controls.Add(txtHours);
			Controls.Add(label9);
			Controls.Add(txtRate);
			Controls.Add(btnSave);
			FormBorderStyle = FormBorderStyle.FixedSingle;
			Name = "GphCreate";
			StartPosition = FormStartPosition.CenterScreen;
			Text = "Создание договора";
			Load += GphCreate_Load;
			Resize += GphCreate_Resize;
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