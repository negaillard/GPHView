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
	public partial class SubjectCreate : Form
	{
		private readonly int _napId;

		public SubjectCreate(int _nap)
		{
			InitializeComponent();
			_napId = _nap;
		}
		private async void btnSave_Click(object sender, EventArgs e)
		{
			try
			{
				var result = await APIClient.PostRequest<string>("api/subject", new SubjectBindingModel
				{
					Name = txtName.Text.Trim(),
					NapId = _napId
				});
				MessageBox.Show(result);
			} 
			catch(Exception ex)
			{
				MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}

			this.Close();
		}
	}
}
