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
	public partial class GroupEdit : Form
	{
		private readonly GroupViewModel group;
		public GroupEdit(GroupViewModel group)
		{
			InitializeComponent();
			this.group = group;
			txtName.Text = group.Name;
		}

		private async void btnSave_Click(object sender, EventArgs e)
		{
			try
			{
				await APIClient.PutRequest("api/group", new GroupBindingModel
				{
					Id = group.Id,
					Name = txtName.Text.Trim()
				});
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}

			this.Close();
		}
	}
}
