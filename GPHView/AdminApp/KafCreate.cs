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
		private readonly int _facId;

		public KafCreate(int fac)
		{
			InitializeComponent();
			_facId = fac;
		}
		private async void btnSave_Click(object sender, EventArgs e)
		{
			try
			{
				var result = await APIClient.PostRequest<string>("api/kaf", new KafBindingModel
				{
					Name = txtName.Text.Trim(),
					FacId = _facId,
				});
				MessageBox.Show(result);
			}
			catch (Exception ex) { MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error); }

			this.Close();
		}
	}
}
