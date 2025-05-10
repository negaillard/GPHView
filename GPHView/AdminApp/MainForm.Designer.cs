namespace AdminApp
{
	partial class MainForm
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
			btnFacs = new Button();
			btnWorkers = new Button();
			btnLogout = new Button();
			SuspendLayout();
			// 
			// btnFacs
			// 
			btnFacs.Font = new Font("Segoe UI", 15F, FontStyle.Regular, GraphicsUnit.Point);
			btnFacs.Location = new Point(12, 12);
			btnFacs.Name = "btnFacs";
			btnFacs.Size = new Size(378, 415);
			btnFacs.TabIndex = 0;
			btnFacs.Text = "Факультеты";
			btnFacs.UseVisualStyleBackColor = true;
			// 
			// btnWorkers
			// 
			btnWorkers.Font = new Font("Segoe UI", 15F, FontStyle.Regular, GraphicsUnit.Point);
			btnWorkers.Location = new Point(396, 12);
			btnWorkers.Name = "btnWorkers";
			btnWorkers.Size = new Size(392, 351);
			btnWorkers.TabIndex = 1;
			btnWorkers.Text = "Работники";
			btnWorkers.UseVisualStyleBackColor = true;
			btnWorkers.Click += btnWorkers_Click;
			// 
			// btnLogout
			// 
			btnLogout.Font = new Font("Segoe UI", 15F, FontStyle.Regular, GraphicsUnit.Point);
			btnLogout.Location = new Point(396, 369);
			btnLogout.Name = "btnLogout";
			btnLogout.Size = new Size(392, 58);
			btnLogout.TabIndex = 2;
			btnLogout.Text = "Выйти";
			btnLogout.UseVisualStyleBackColor = true;
			// 
			// MainForm
			// 
			AutoScaleDimensions = new SizeF(8F, 20F);
			AutoScaleMode = AutoScaleMode.Font;
			ClientSize = new Size(800, 439);
			Controls.Add(btnLogout);
			Controls.Add(btnWorkers);
			Controls.Add(btnFacs);
			Name = "MainForm";
			Text = "MainForm";
			ResumeLayout(false);
		}

		#endregion

		private Button btnFacs;
		private Button btnWorkers;
		private Button btnLogout;
	}
}