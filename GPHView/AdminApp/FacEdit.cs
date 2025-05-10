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
using System.Xml.Linq;

namespace AdminApp
{
	public partial class FacEdit : Form
	{
		private readonly FacViewModel faculty;

		public FacEdit(FacViewModel fac)
		{
			InitializeComponent();
			this.faculty = fac;
			txtName.Text = fac.Name;
		}

		private async void btnSave_Click(object sender, EventArgs e)
		{
			await APIClient.PutRequest("api/faculties", new FacBindingModel
			{
				Id = faculty.Id,
				Name = txtName.Text.Trim()
			});

			this.Close();
		}
	}
}
