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
		private FormWindowState previousWindowState;
		private FormBorderStyle previousFormBorderStyle;
		private Rectangle previousBounds;
		private bool isFullscreen = false;
		private Size originalFormSize;
		private Dictionary<Control, Rectangle> originalControlBounds = new();

		private void InitializeComponent()
		{
			btnFacs = new Button();
			btnWorkers = new Button();
			btnLogout = new Button();
			btnBuhs = new Button();
			btnGph = new Button();
			SuspendLayout();

			Color primaryColor = Color.DodgerBlue;
			Font buttonFont = new Font("Segoe UI", 14F, FontStyle.Bold);

			// --- Кнопки (оставлены без изменений, как у тебя) ---

			btnFacs.Font = buttonFont;
			btnFacs.Location = new Point(20, 20);
			btnFacs.Name = "btnFacs";
			btnFacs.Size = new Size(360, 180);
			btnFacs.Text = "Факультеты";
			btnFacs.FlatStyle = FlatStyle.Flat;
			btnFacs.FlatAppearance.BorderSize = 0;
			btnFacs.BackColor = primaryColor;
			btnFacs.ForeColor = Color.White;
			btnFacs.Click += btnFacs_Click;

			btnWorkers.Font = buttonFont;
			btnWorkers.Location = new Point(400, 20);
			btnWorkers.Name = "btnWorkers";
			btnWorkers.Size = new Size(360, 300);
			btnWorkers.Text = "Работники";
			btnWorkers.FlatStyle = FlatStyle.Flat;
			btnWorkers.FlatAppearance.BorderSize = 0;
			btnWorkers.BackColor = Color.MediumSeaGreen;
			btnWorkers.ForeColor = Color.White;
			btnWorkers.Click += btnWorkers_Click;

			btnLogout.Font = buttonFont;
			btnLogout.Location = new Point(400, 330);
			btnLogout.Name = "btnLogout";
			btnLogout.Size = new Size(360, 60);
			btnLogout.Text = "Выйти";
			btnLogout.FlatStyle = FlatStyle.Flat;
			btnLogout.FlatAppearance.BorderSize = 0;
			btnLogout.BackColor = Color.Firebrick;
			btnLogout.ForeColor = Color.White;
			btnLogout.Click += btnLogout_Click;

			btnBuhs.Font = buttonFont;
			btnBuhs.Location = new Point(20, 210);
			btnBuhs.Name = "btnBuhs";
			btnBuhs.Size = new Size(360, 180);
			btnBuhs.Text = "Бухгалтеры";
			btnBuhs.FlatStyle = FlatStyle.Flat;
			btnBuhs.FlatAppearance.BorderSize = 0;
			btnBuhs.BackColor = Color.SteelBlue;
			btnBuhs.ForeColor = Color.White;
			btnBuhs.Click += btnBuhs_Click;

			btnGph.Font = buttonFont;
			btnGph.Location = new Point(780, 20);
			btnGph.Name = "btnGph";
			btnGph.Size = new Size(340, 370);
			btnGph.Text = "Договора ГПХ";
			btnGph.FlatStyle = FlatStyle.Flat;
			btnGph.FlatAppearance.BorderSize = 0;
			btnGph.BackColor = Color.DarkSlateBlue;
			btnGph.ForeColor = Color.White;
			btnGph.Click += btnGph_Click;


			// --- MainForm ---
			AutoScaleDimensions = new SizeF(8F, 20F);
			AutoScaleMode = AutoScaleMode.Font;
			ClientSize = new Size(1140, 450);
			BackColor = Color.WhiteSmoke;
			Controls.Add(btnGph);
			Controls.Add(btnBuhs);
			Controls.Add(btnLogout);
			Controls.Add(btnWorkers);
			Controls.Add(btnFacs);
			Name = "MainForm";
			Text = "Главная форма";
			StartPosition = FormStartPosition.CenterScreen;
			FormBorderStyle = FormBorderStyle.FixedSingle;
			MaximizeBox = true;
			Load += MainForm_Load;
			Resize += MainForm_Resize;
			ResumeLayout(false);
		}

		#endregion

		private Button btnFacs;
		private Button btnWorkers;
		private Button btnLogout;
		private Button btnBuhs;
		private Button btnGph;
	}
}