using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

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
			new Facs().ShowDialog();
		}

		private void btnWorkers_Click(object sender, EventArgs e)
		{
			// реализация позже
		}

		private void btnLogout_Click(object sender, EventArgs e)
		{
			APIClient.Token = null;
			APIClient.Buh = null;

			new LoginForm().Show();
			this.Close();
		}
	}
}
