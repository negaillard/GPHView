using Contracts.BindingModels;
using Contracts.ViewModels;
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
	public partial class KafCreate : Form
	{
		private readonly int _fac;

		public KafCreate(int _fac)
		{
			InitializeComponent();
		}
		private async void btnSave_Click(object sender, EventArgs e)
		{
			var result = await APIClient.PostRequest<string>("api/kafs", new KafBindingModel
			{
				Name = txtName.Text.Trim(),
				FacId = _fac
			});

			MessageBox.Show(result);

			this.Close();
		}
	}
}
