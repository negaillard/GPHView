using DatabaseImplement.Models;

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

		private Size originalFormSize;
		private Dictionary<Control, Rectangle> originalControlBounds = new();
		private void InitializeComponent()
		{
			label1 = new Label();
			txtFac = new TextBox();
			label2 = new Label();
			txtKaf = new TextBox();
			label3 = new Label();
			txtNap = new TextBox();
			label5 = new Label();
			txtWorker = new TextBox();
			label6 = new Label();
			dtStart = new DateTimePicker();
			label4 = new Label();
			label7 = new Label();
			dtFinish = new DateTimePicker();
			label10 = new Label();
			txtSubject = new TextBox();
			label8 = new Label();
			txtHours = new TextBox();
			label9 = new Label();
			txtRate = new TextBox();
			btnToAkts = new Button();
			lbxGroups = new ListBox();
			cbxStatus = new CheckBox();
			btnGeneratePdf = new Button();
			label12 = new Label();
			dtSign = new DateTimePicker();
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
			// txtFac
			// 
			txtFac.Font = new Font("Segoe UI", 12F);
			txtFac.Location = new Point(16, 41);
			txtFac.Name = "txtFac";
			txtFac.ReadOnly = true;
			txtFac.Size = new Size(347, 34);
			txtFac.TabIndex = 1;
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
			// txtKaf
			// 
			txtKaf.Font = new Font("Segoe UI", 12F);
			txtKaf.Location = new Point(16, 111);
			txtKaf.Name = "txtKaf";
			txtKaf.ReadOnly = true;
			txtKaf.Size = new Size(347, 34);
			txtKaf.TabIndex = 3;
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
			// txtNap
			// 
			txtNap.Font = new Font("Segoe UI", 12F);
			txtNap.Location = new Point(16, 184);
			txtNap.Name = "txtNap";
			txtNap.ReadOnly = true;
			txtNap.Size = new Size(347, 34);
			txtNap.TabIndex = 5;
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
			// txtWorker
			// 
			txtWorker.Font = new Font("Segoe UI", 12F);
			txtWorker.Location = new Point(16, 267);
			txtWorker.Name = "txtWorker";
			txtWorker.ReadOnly = true;
			txtWorker.Size = new Size(347, 34);
			txtWorker.TabIndex = 5;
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
			dtStart.Enabled = false;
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
			dtFinish.Enabled = false;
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
			// txtSubject
			// 
			txtSubject.Font = new Font("Segoe UI", 12F);
			txtSubject.Location = new Point(714, 120);
			txtSubject.Name = "txtSubject";
			txtSubject.ReadOnly = true;
			txtSubject.Size = new Size(363, 34);
			txtSubject.TabIndex = 15;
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
			txtRate.ReadOnly = true;
			txtRate.Size = new Size(151, 34);
			txtRate.TabIndex = 19;
			// 
			// btnToAkts
			// 
			btnToAkts.BackColor = Color.DodgerBlue;
			btnToAkts.FlatAppearance.BorderSize = 0;
			btnToAkts.FlatStyle = FlatStyle.Flat;
			btnToAkts.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
			btnToAkts.ForeColor = Color.White;
			btnToAkts.Location = new Point(796, 409);
			btnToAkts.Name = "btnToAkts";
			btnToAkts.Size = new Size(281, 40);
			btnToAkts.TabIndex = 20;
			btnToAkts.Text = "Перейти к просмотру акта";
			btnToAkts.UseVisualStyleBackColor = false;
			btnToAkts.Click += btnToAkts_Click;
			// 
			// lbxGroups
			// 
			lbxGroups.Font = new Font("Segoe UI", 12F);
			lbxGroups.FormattingEnabled = true;
			lbxGroups.ItemHeight = 28;
			lbxGroups.Location = new Point(397, 134);
			lbxGroups.Name = "lbxGroups";
			lbxGroups.SelectionMode = SelectionMode.None;
			lbxGroups.Size = new Size(250, 228);
			lbxGroups.TabIndex = 21;
			// 
			// cbxStatus
			// 
			cbxStatus.AutoSize = true;
			cbxStatus.Checked = true;
			cbxStatus.CheckState = CheckState.Checked;
			cbxStatus.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 204);
			cbxStatus.Location = new Point(16, 325);
			cbxStatus.Name = "cbxStatus";
			cbxStatus.Size = new Size(116, 32);
			cbxStatus.TabIndex = 22;
			cbxStatus.Text = "Активен";
			cbxStatus.UseVisualStyleBackColor = true;
			cbxStatus.CheckedChanged += cbxStatus_CheckedChanged;
			// 
			// btnGeneratePdf
			// 
			btnGeneratePdf.BackColor = Color.DodgerBlue;
			btnGeneratePdf.FlatAppearance.BorderSize = 0;
			btnGeneratePdf.FlatStyle = FlatStyle.Flat;
			btnGeneratePdf.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
			btnGeneratePdf.ForeColor = Color.White;
			btnGeneratePdf.Location = new Point(397, 409);
			btnGeneratePdf.Name = "btnGeneratePdf";
			btnGeneratePdf.Size = new Size(250, 40);
			btnGeneratePdf.TabIndex = 23;
			btnGeneratePdf.Text = "Экспорт в PDF";
			btnGeneratePdf.UseVisualStyleBackColor = false;
			btnGeneratePdf.Click += btnGeneratePdf_Click;
			// 
			// label12
			// 
			label12.AutoSize = true;
			label12.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
			label12.Location = new Point(16, 385);
			label12.Name = "label12";
			label12.Size = new Size(183, 28);
			label12.TabIndex = 24;
			label12.Text = "Дата подписания";
			// 
			// dtSign
			// 
			dtSign.Enabled = false;
			dtSign.Font = new Font("Segoe UI", 12F);
			dtSign.Location = new Point(16, 415);
			dtSign.Name = "dtSign";
			dtSign.Size = new Size(250, 34);
			dtSign.TabIndex = 25;
			// 
			// GphViewForm
			// 
			AutoScaleDimensions = new SizeF(8F, 20F);
			AutoScaleMode = AutoScaleMode.Font;
			ClientSize = new Size(1100, 470);
			Controls.Add(label12);
			Controls.Add(dtSign);
			Controls.Add(btnGeneratePdf);
			Controls.Add(cbxStatus);
			Controls.Add(lbxGroups);
			Controls.Add(label1);
			Controls.Add(txtFac);
			Controls.Add(label2);
			Controls.Add(txtKaf);
			Controls.Add(label3);
			Controls.Add(txtNap);
			Controls.Add(label5);
			Controls.Add(txtWorker);
			Controls.Add(label6);
			Controls.Add(dtStart);
			Controls.Add(label4);
			Controls.Add(label7);
			Controls.Add(dtFinish);
			Controls.Add(label10);
			Controls.Add(txtSubject);
			Controls.Add(label8);
			Controls.Add(txtHours);
			Controls.Add(label9);
			Controls.Add(txtRate);
			Controls.Add(btnToAkts);
			FormBorderStyle = FormBorderStyle.FixedSingle;
			Name = "GphViewForm";
			StartPosition = FormStartPosition.CenterScreen;
			Text = "Просмотр договора";
			Load += GphViewForm_Load;
			Resize += GphViewForm_Resize;
			ResumeLayout(false);
			PerformLayout();
		}


		#endregion

		private Label label1;
		private Label label2;
		private Label label3;
		private ListBox lbGroups;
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
		//private ListBox lbGroups;
		private Button btnToAkts;
		private ListBox lbxGroups;
		private CheckBox cbxStatus;
		private Button btnGeneratePdf;
		private Label label12;
		private DateTimePicker dtSign;
	}
}
