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
	public partial class KafEdit : Form
	{
		private readonly KafViewModel kaf;
		public KafEdit(KafViewModel kaf)
		{
			InitializeComponent();
			this.kaf = kaf;
			txtName.Text = kaf.Name;
		}

		private async void btnSave_Click(object sender, EventArgs e)
		{
			await APIClient.PutRequest("api/kafs", new KafBindingModel
			{
				Id = kaf.Id,
				Name = txtName.Text.Trim()
			});

			this.Close();
		}
	}
}
