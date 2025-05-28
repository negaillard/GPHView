namespace AdminApp
{
	partial class WorkerEdit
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
			txtPost = new TextBox();
			txtRank = new TextBox();
			label3 = new Label();
			label4 = new Label();
			txtPassportNumber = new TextBox();
			txtPassportIssuedBy = new TextBox();
			label5 = new Label();
			dtPassportIssueDate = new DateTimePicker();
			label6 = new Label();
			txtAddress = new TextBox();
			label7 = new Label();
			txtINN = new TextBox();
			label8 = new Label();
			txtEmail = new TextBox();
			label10 = new Label();
			txtBank = new TextBox();
			label11 = new Label();
			txtBik = new TextBox();
			label12 = new Label();
			txtBankAccount = new TextBox();
			label13 = new Label();
			txtCorrAccount = new TextBox();
			groupBox1 = new GroupBox();
			txtPassportSeries = new TextBox();
			label14 = new Label();
			btnReport = new Button();
			groupBox1.SuspendLayout();
			SuspendLayout();
			// 
			// txtName
			// 
			txtName.Font = new Font("Segoe UI", 15F);
			txtName.Location = new Point(27, 56);
			txtName.Name = "txtName";
			txtName.Size = new Size(500, 41);
			txtName.TabIndex = 1;
			// 
			// label1
			// 
			label1.AutoSize = true;
			label1.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
			label1.Location = new Point(27, 18);
			label1.Name = "label1";
			label1.Size = new Size(75, 35);
			label1.TabIndex = 0;
			label1.Text = "ФИО";
			// 
			// btnSave
			// 
			btnSave.BackColor = Color.FromArgb(0, 120, 215);
			btnSave.FlatStyle = FlatStyle.Flat;
			btnSave.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 204);
			btnSave.ForeColor = Color.White;
			btnSave.Location = new Point(27, 713);
			btnSave.Name = "btnSave";
			btnSave.Size = new Size(290, 57);
			btnSave.TabIndex = 27;
			btnSave.Text = "Сохранить";
			btnSave.UseVisualStyleBackColor = false;
			btnSave.Click += btnSave_Click;
			// 
			// label2
			// 
			label2.AutoSize = true;
			label2.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
			label2.Location = new Point(27, 114);
			label2.Name = "label2";
			label2.Size = new Size(152, 35);
			label2.TabIndex = 2;
			label2.Text = "Должность";
			// 
			// txtPost
			// 
			txtPost.Font = new Font("Segoe UI", 15F);
			txtPost.Location = new Point(27, 152);
			txtPost.Name = "txtPost";
			txtPost.Size = new Size(290, 41);
			txtPost.TabIndex = 3;
			// 
			// txtRank
			// 
			txtRank.Font = new Font("Segoe UI", 15F);
			txtRank.Location = new Point(360, 152);
			txtRank.Name = "txtRank";
			txtRank.Size = new Size(290, 41);
			txtRank.TabIndex = 5;
			// 
			// label3
			// 
			label3.AutoSize = true;
			label3.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
			label3.Location = new Point(360, 114);
			label3.Name = "label3";
			label3.Size = new Size(101, 35);
			label3.TabIndex = 4;
			label3.Text = "Звание";
			// 
			// label4
			// 
			label4.Location = new Point(14, 14);
			label4.Name = "label4";
			label4.Size = new Size(100, 23);
			label4.TabIndex = 6;
			label4.Text = "Паспорт (серия и номер)";
			// 
			// txtPassportNumber
			// 
			txtPassportNumber.Location = new Point(130, 39);
			txtPassportNumber.Name = "txtPassportNumber";
			txtPassportNumber.Size = new Size(174, 27);
			txtPassportNumber.TabIndex = 7;
			// 
			// txtPassportIssuedBy
			// 
			txtPassportIssuedBy.Location = new Point(337, 39);
			txtPassportIssuedBy.Name = "txtPassportIssuedBy";
			txtPassportIssuedBy.Size = new Size(400, 27);
			txtPassportIssuedBy.TabIndex = 9;
			// 
			// label5
			// 
			label5.Location = new Point(337, 14);
			label5.Name = "label5";
			label5.Size = new Size(100, 23);
			label5.TabIndex = 8;
			label5.Text = "Кем выдан";
			// 
			// dtPassportIssueDate
			// 
			dtPassportIssueDate.Location = new Point(14, 104);
			dtPassportIssueDate.Name = "dtPassportIssueDate";
			dtPassportIssueDate.Size = new Size(200, 27);
			dtPassportIssueDate.TabIndex = 11;
			// 
			// label6
			// 
			label6.Location = new Point(14, 79);
			label6.Name = "label6";
			label6.Size = new Size(100, 23);
			label6.TabIndex = 10;
			label6.Text = "Дата выдачи";
			// 
			// txtAddress
			// 
			txtAddress.Location = new Point(14, 169);
			txtAddress.Name = "txtAddress";
			txtAddress.Size = new Size(500, 27);
			txtAddress.TabIndex = 13;
			// 
			// label7
			// 
			label7.Location = new Point(14, 144);
			label7.Name = "label7";
			label7.Size = new Size(100, 23);
			label7.TabIndex = 12;
			label7.Text = "Адрес регистрации";
			// 
			// txtINN
			// 
			txtINN.Location = new Point(14, 234);
			txtINN.Name = "txtINN";
			txtINN.Size = new Size(300, 27);
			txtINN.TabIndex = 15;
			// 
			// label8
			// 
			label8.Location = new Point(14, 209);
			label8.Name = "label8";
			label8.Size = new Size(100, 23);
			label8.TabIndex = 14;
			label8.Text = "ИНН";
			// 
			// txtEmail
			// 
			txtEmail.Location = new Point(337, 234);
			txtEmail.Name = "txtEmail";
			txtEmail.Size = new Size(300, 27);
			txtEmail.TabIndex = 19;
			// 
			// label10
			// 
			label10.Location = new Point(337, 209);
			label10.Name = "label10";
			label10.Size = new Size(100, 23);
			label10.TabIndex = 18;
			label10.Text = "Email";
			// 
			// txtBank
			// 
			txtBank.Location = new Point(14, 364);
			txtBank.Name = "txtBank";
			txtBank.Size = new Size(300, 27);
			txtBank.TabIndex = 21;
			// 
			// label11
			// 
			label11.Location = new Point(14, 339);
			label11.Name = "label11";
			label11.Size = new Size(100, 23);
			label11.TabIndex = 20;
			label11.Text = "Банк";
			// 
			// txtBik
			// 
			txtBik.Location = new Point(337, 364);
			txtBik.Name = "txtBik";
			txtBik.Size = new Size(200, 27);
			txtBik.TabIndex = 23;
			// 
			// label12
			// 
			label12.Location = new Point(337, 339);
			label12.Name = "label12";
			label12.Size = new Size(100, 23);
			label12.TabIndex = 22;
			label12.Text = "БИК";
			// 
			// txtBankAccount
			// 
			txtBankAccount.Location = new Point(14, 429);
			txtBankAccount.Name = "txtBankAccount";
			txtBankAccount.Size = new Size(300, 27);
			txtBankAccount.TabIndex = 25;
			// 
			// label13
			// 
			label13.Location = new Point(337, 404);
			label13.Name = "label13";
			label13.Size = new Size(100, 23);
			label13.TabIndex = 24;
			label13.Text = "К/С";
			// 
			// txtCorrAccount
			// 
			txtCorrAccount.Location = new Point(337, 429);
			txtCorrAccount.Name = "txtCorrAccount";
			txtCorrAccount.Size = new Size(300, 27);
			txtCorrAccount.TabIndex = 26;
			// 
			// groupBox1
			// 
			groupBox1.Controls.Add(txtPassportSeries);
			groupBox1.Controls.Add(label14);
			groupBox1.Controls.Add(label4);
			groupBox1.Controls.Add(txtPassportNumber);
			groupBox1.Controls.Add(label5);
			groupBox1.Controls.Add(txtPassportIssuedBy);
			groupBox1.Controls.Add(label6);
			groupBox1.Controls.Add(dtPassportIssueDate);
			groupBox1.Controls.Add(label7);
			groupBox1.Controls.Add(txtAddress);
			groupBox1.Controls.Add(label8);
			groupBox1.Controls.Add(txtINN);
			groupBox1.Controls.Add(label10);
			groupBox1.Controls.Add(txtEmail);
			groupBox1.Controls.Add(label11);
			groupBox1.Controls.Add(txtBank);
			groupBox1.Controls.Add(label12);
			groupBox1.Controls.Add(txtBik);
			groupBox1.Controls.Add(label13);
			groupBox1.Controls.Add(txtBankAccount);
			groupBox1.Controls.Add(txtCorrAccount);
			groupBox1.Location = new Point(13, 208);
			groupBox1.Name = "groupBox1";
			groupBox1.Size = new Size(770, 493);
			groupBox1.TabIndex = 28;
			groupBox1.TabStop = false;
			// 
			// txtPassportSeries
			// 
			txtPassportSeries.Location = new Point(14, 39);
			txtPassportSeries.Name = "txtPassportSeries";
			txtPassportSeries.Size = new Size(100, 27);
			txtPassportSeries.TabIndex = 28;
			// 
			// label14
			// 
			label14.AutoSize = true;
			label14.Location = new Point(14, 404);
			label14.Name = "label14";
			label14.Size = new Size(32, 20);
			label14.TabIndex = 27;
			label14.Text = "Р/С";
			// 
			// btnReport
			// 
			btnReport.BackColor = Color.FromArgb(0, 120, 215);
			btnReport.FlatStyle = FlatStyle.Flat;
			btnReport.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 204);
			btnReport.ForeColor = Color.White;
			btnReport.Location = new Point(455, 713);
			btnReport.Name = "btnReport";
			btnReport.Size = new Size(328, 57);
			btnReport.TabIndex = 29;
			btnReport.Text = "Получить отчет по работнику";
			btnReport.UseVisualStyleBackColor = false;
			btnReport.Click += btnReport_Click;
			// 
			// WorkerEdit
			// 
			ClientSize = new Size(800, 795);
			Controls.Add(btnReport);
			Controls.Add(groupBox1);
			Controls.Add(label1);
			Controls.Add(txtName);
			Controls.Add(label2);
			Controls.Add(txtPost);
			Controls.Add(label3);
			Controls.Add(txtRank);
			Controls.Add(btnSave);
			Name = "WorkerEdit";
			StartPosition = FormStartPosition.CenterScreen;
			Text = "Редактирование сотрудника";
			groupBox1.ResumeLayout(false);
			groupBox1.PerformLayout();
			ResumeLayout(false);
			PerformLayout();
		}

		#endregion

		private TextBox txtName;
		private Label label1;
		private Button btnSave;
		private Label label2;
		private TextBox txtPost;
		private TextBox txtRank;
		private Label label3;
		private Label label4;
		private TextBox txtPassportNumber;
		private TextBox txtPassportIssuedBy;
		private Label label5;
		private DateTimePicker dtPassportIssueDate;
		private Label label6;
		private TextBox txtAddress;
		private Label label7;
		private TextBox txtINN;
		private Label label8;
		private TextBox txtEmail;
		private Label label10;
		private TextBox txtBank;
		private Label label11;
		private TextBox txtBik;
		private Label label12;
		private TextBox txtBankAccount;
		private Label label13;
		private TextBox txtCorrAccount;
		private GroupBox groupBox1;
		private Label label14;
		private TextBox txtPassportSeries;
		private Button btnReport;
	}
}