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

namespace AdminApp
{
	public partial class NapCreate : Form
	{
		private readonly int _kafId;

		public NapCreate(int _kaf)
		{
			InitializeComponent();
			_kafId = _kaf;
		}
		private async void btnSave_Click(object sender, EventArgs e)
		{
			try
			{
				var result = await APIClient.PostRequest<string>("api/nap", new NapBindingModel
				{
					Name = txtName.Text.Trim(),
					KafId = _kafId
				});
				MessageBox.Show(result);
			}
			catch (Exception ex) { MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error); }
			this.Close();
		}
	}
}
