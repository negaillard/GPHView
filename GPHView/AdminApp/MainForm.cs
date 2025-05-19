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
