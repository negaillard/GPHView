using Contracts.BindingModels;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace AdminApp
{
	public partial class FacCreate : Form
	{
		public FacCreate()
		{
			InitializeComponent();
		}
		private async void btnSave_Click(object sender, EventArgs e)
		{
			var result = await APIClient.PostRequest<string>("api/faculties", new FacBindingModel
			{
				Name = txtName.Text.Trim()
			});

			MessageBox.Show(result);

			this.Close();
		}
	}
}
