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
	public partial class GroupCreate : Form
	{
		private readonly int _napId;

		public GroupCreate(int _nap)
		{
			InitializeComponent();
			_napId = _nap;
		}
		private async void btnSave_Click(object sender, EventArgs e)
		{
			var result = await APIClient.PostRequest<string>("api/groups", new GroupBindingModel
			{
				Name = txtName.Text.Trim(),
				NapId = _napId
			});

			MessageBox.Show(result);

			this.Close();
		}
	}
}
