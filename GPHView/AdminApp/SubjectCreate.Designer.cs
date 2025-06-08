namespace AdminApp
{
	partial class SubjectCreate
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
			txtName = new TextBox();
			label1 = new Label();
			btnSave = new Button();
			label2 = new Label();
			txtLectureHours = new TextBox();
			lblLecture = new Label();
			txtLabHours = new TextBox();
			lblLab = new Label();
			txtPracticeHours = new TextBox();
			lblPractice = new Label();
			txtExamHours = new TextBox();
			lblExam = new Label();
			txtCreditHours = new TextBox();
			lblCredit = new Label();
			txtConsultHours = new TextBox();
			lblConsult = new Label();

			SuspendLayout();
			// 
			// txtName
			// 
			txtName.BackColor = Color.WhiteSmoke;
			txtName.BorderStyle = BorderStyle.FixedSingle;
			txtName.Font = new Font("Segoe UI", 13F);
			txtName.ForeColor = Color.Black;
			txtName.Location = new Point(30, 65);
			txtName.Name = "txtName";
			txtName.Size = new Size(320, 36);
			txtName.TabIndex = 0;
			// 
			// label1
			// 
			label1.AutoSize = true;
			label1.Font = new Font("Segoe UI", 13F);
			label1.Location = new Point(30, 25);
			label1.Name = "label1";
			label1.Size = new Size(111, 30);
			label1.TabIndex = 1;
			label1.Text = "Название";
			// 
			// lblLecture
			// 
			lblLecture.AutoSize = true;
			lblLecture.Font = new Font("Segoe UI", 13F);
			lblLecture.Location = new Point(30, 120);
			lblLecture.Name = "lblLecture";
			lblLecture.Size = new Size(130, 30);
			lblLecture.TabIndex = 2;
			lblLecture.Text = "Часы лекций";
			// 
			// txtLectureHours
			// 
			txtLectureHours.BackColor = Color.WhiteSmoke;
			txtLectureHours.BorderStyle = BorderStyle.FixedSingle;
			txtLectureHours.Font = new Font("Segoe UI", 13F);
			txtLectureHours.ForeColor = Color.Black;
			txtLectureHours.Location = new Point(30, 153);
			txtLectureHours.Name = "txtLectureHours";
			txtLectureHours.Size = new Size(320, 36);
			txtLectureHours.TabIndex = 3;
			txtLectureHours.Text = "0";
			// 
			// lblLab
			// 
			lblLab.AutoSize = true;
			lblLab.Font = new Font("Segoe UI", 13F);
			lblLab.Location = new Point(30, 200);
			lblLab.Name = "lblLab";
			lblLab.Size = new Size(217, 30);
			lblLab.TabIndex = 4;
			lblLab.Text = "Часы лабораторных";
			// 
			// txtLabHours
			// 
			txtLabHours.BackColor = Color.WhiteSmoke;
			txtLabHours.BorderStyle = BorderStyle.FixedSingle;
			txtLabHours.Font = new Font("Segoe UI", 13F);
			txtLabHours.ForeColor = Color.Black;
			txtLabHours.Location = new Point(30, 233);
			txtLabHours.Name = "txtLabHours";
			txtLabHours.Size = new Size(320, 36);
			txtLabHours.TabIndex = 5;
			txtLabHours.Text = "0";
			// 
			// lblPractice
			// 
			lblPractice.AutoSize = true;
			lblPractice.Font = new Font("Segoe UI", 13F);
			lblPractice.Location = new Point(30, 280);
			lblPractice.Name = "lblPractice";
			lblPractice.Size = new Size(143, 30);
			lblPractice.TabIndex = 6;
			lblPractice.Text = "Часы практик";
			// 
			// txtPracticeHours
			// 
			txtPracticeHours.BackColor = Color.WhiteSmoke;
			txtPracticeHours.BorderStyle = BorderStyle.FixedSingle;
			txtPracticeHours.Font = new Font("Segoe UI", 13F);
			txtPracticeHours.ForeColor = Color.Black;
			txtPracticeHours.Location = new Point(30, 313);
			txtPracticeHours.Name = "txtPracticeHours";
			txtPracticeHours.Size = new Size(320, 36);
			txtPracticeHours.TabIndex = 7;
			txtPracticeHours.Text = "0";
			// 
			// lblExam
			// 
			lblExam.AutoSize = true;
			lblExam.Font = new Font("Segoe UI", 13F);
			lblExam.Location = new Point(30, 360);
			lblExam.Name = "lblExam";
			lblExam.Size = new Size(165, 30);
			lblExam.TabIndex = 8;
			lblExam.Text = "Часы экзаменов";
			// 
			// txtExamHours
			// 
			txtExamHours.BackColor = Color.WhiteSmoke;
			txtExamHours.BorderStyle = BorderStyle.FixedSingle;
			txtExamHours.Font = new Font("Segoe UI", 13F);
			txtExamHours.ForeColor = Color.Black;
			txtExamHours.Location = new Point(30, 393);
			txtExamHours.Name = "txtExamHours";
			txtExamHours.Size = new Size(320, 36);
			txtExamHours.TabIndex = 9;
			txtExamHours.Text = "0";
			// 
			// lblCredit
			// 
			lblCredit.AutoSize = true;
			lblCredit.Font = new Font("Segoe UI", 13F);
			lblCredit.Location = new Point(30, 440);
			lblCredit.Name = "lblCredit";
			lblCredit.Size = new Size(149, 30);
			lblCredit.TabIndex = 10;
			lblCredit.Text = "Часы зачётов";
			// 
			// txtCreditHours
			// 
			txtCreditHours.BackColor = Color.WhiteSmoke;
			txtCreditHours.BorderStyle = BorderStyle.FixedSingle;
			txtCreditHours.Font = new Font("Segoe UI", 13F);
			txtCreditHours.ForeColor = Color.Black;
			txtCreditHours.Location = new Point(30, 473);
			txtCreditHours.Name = "txtCreditHours";
			txtCreditHours.Size = new Size(320, 36);
			txtCreditHours.TabIndex = 11;
			txtCreditHours.Text = "0";
			// 
			// lblConsult
			// 
			lblConsult.AutoSize = true;
			lblConsult.Font = new Font("Segoe UI", 13F);
			lblConsult.Location = new Point(30, 520);
			lblConsult.Name = "lblConsult";
			lblConsult.Size = new Size(200, 30);
			lblConsult.TabIndex = 12;
			lblConsult.Text = "Часы консультаций";
			// 
			// txtConsultHours
			// 
			txtConsultHours.BackColor = Color.WhiteSmoke;
			txtConsultHours.BorderStyle = BorderStyle.FixedSingle;
			txtConsultHours.Font = new Font("Segoe UI", 13F);
			txtConsultHours.ForeColor = Color.Black;
			txtConsultHours.Location = new Point(30, 553);
			txtConsultHours.Name = "txtConsultHours";
			txtConsultHours.Size = new Size(320, 36);
			txtConsultHours.TabIndex = 13;
			txtConsultHours.Text = "0";
			// 
			// btnSave
			// 
			btnSave.BackColor = Color.DodgerBlue;
			btnSave.FlatAppearance.BorderSize = 0;
			btnSave.FlatStyle = FlatStyle.Flat;
			btnSave.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
			btnSave.ForeColor = Color.White;
			btnSave.Location = new Point(30, 610);
			btnSave.Name = "btnSave";
			btnSave.Size = new Size(320, 50);
			btnSave.TabIndex = 14;
			btnSave.Text = "Сохранить";
			btnSave.UseVisualStyleBackColor = false;
			btnSave.Click += btnSave_Click;
			// 
			// SubjectCreate
			// 
			AutoScaleDimensions = new SizeF(8F, 20F);
			AutoScaleMode = AutoScaleMode.Font;
			BackColor = Color.WhiteSmoke;
			ClientSize = new Size(390, 685);
			Controls.Add(label1);
			Controls.Add(txtName);
			Controls.Add(lblLecture);
			Controls.Add(txtLectureHours);
			Controls.Add(lblLab);
			Controls.Add(txtLabHours);
			Controls.Add(lblPractice);
			Controls.Add(txtPracticeHours);
			Controls.Add(lblExam);
			Controls.Add(txtExamHours);
			Controls.Add(lblCredit);
			Controls.Add(txtCreditHours);
			Controls.Add(lblConsult);
			Controls.Add(txtConsultHours);
			Controls.Add(btnSave);
			FormBorderStyle = FormBorderStyle.FixedDialog;
			MaximizeBox = false;
			Name = "SubjectCreate";
			StartPosition = FormStartPosition.CenterScreen;
			Text = "Создание предмета";
			ResumeLayout(false);
			PerformLayout();
		}


		#endregion

		private TextBox txtName;
		private Label label1;
		private Button btnSave;
		private TextBox txtHours;
		private Label label2;
		private TextBox txtLectureHours, txtLabHours, txtPracticeHours, txtExamHours, txtCreditHours, txtConsultHours;
		private Label lblLecture, lblLab, lblPractice, lblExam, lblCredit, lblConsult;
	}
}