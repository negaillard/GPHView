using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.ComponentModel.Design.ObjectSelectorEditor;

namespace AdminApp
{
	public partial class MainForm : Form
	{
		public MainForm()
		{
			InitializeComponent();
		}
		private void MainForm_Load(object sender, EventArgs e)
		{
			// Сохраняем исходный размер формы и положения всех контролов
			originalFormSize = this.ClientSize;

			foreach (Control ctrl in Controls)
			{
				originalControlBounds[ctrl] = ctrl.Bounds;
			}
		}

		private void MainForm_Resize(object sender, EventArgs e)
		{
			// При развороте — масштабируем кнопки
			// При возврате — восстанавливаем оригинальные размеры
			if (WindowState == FormWindowState.Maximized)
			{
				ScaleControls();
			}
			else if (WindowState == FormWindowState.Normal)
			{
				ResetControlSizes();
			}
		}

		private void ScaleControls()
		{
			float xRatio = (float)ClientSize.Width / originalFormSize.Width;
			float yRatio = (float)ClientSize.Height / originalFormSize.Height;

			foreach (var pair in originalControlBounds)
			{
				Control ctrl = pair.Key;
				Rectangle original = pair.Value;

				ctrl.SetBounds(
					(int)(original.X * xRatio),
					(int)(original.Y * yRatio),
					(int)(original.Width * xRatio),
					(int)(original.Height * yRatio)
				);
			}
		}

		private void ResetControlSizes()
		{
			foreach (var pair in originalControlBounds)
			{
				pair.Key.Bounds = pair.Value;
			}
		}

		private void btnFacs_Click(object sender, EventArgs e)
		{
			var facForm = new Facs();
			facForm.FormClosed += (s, args) => this.Show(); // вернуться после закрытия
			facForm.Show();
			this.Hide();
		}

		private void btnWorkers_Click(object sender, EventArgs e)
		{
			var workerForm = new Workers();
			workerForm.FormClosed += (s, args) => this.Show(); // вернуться после закрытия
			workerForm.Show();
			this.Hide();
		}

		private void btnLogout_Click(object sender, EventArgs e)
		{
			APIClient.Token = null;
			APIClient.Buh = null;

			new LoginForm().Show();
			this.Close();
		}

		private void btnBuhs_Click(object sender, EventArgs e)
		{
			var buhForm = new Buhs();
			buhForm.FormClosed += (s, args) => this.Show(); // вернуться после закрытия
			buhForm.Show();
			this.Hide();
		}

		private void btnGph_Click(object sender, EventArgs e)
		{
			var gphForm = new Gphs();
			gphForm.FormClosed += (s, args) => this.Show(); // вернуться после закрытия
			gphForm.Show();
			this.Hide();
		}
	}
}
