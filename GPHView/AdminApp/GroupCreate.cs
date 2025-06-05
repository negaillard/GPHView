using Contracts.BindingModels;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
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
			try
			{
				string groupName = txtName.Text.Trim();

				// Разрешены: кириллица, цифры, дефис, пробел
				if (string.IsNullOrWhiteSpace(groupName) || !Regex.IsMatch(groupName, @"^[А-Яа-яЁё0-9\- ]+$"))
				{
					MessageBox.Show(
						"Название группы может содержать только буквы кириллицы, цифры, пробелы и дефис.",
						"Некорректное название",
						MessageBoxButtons.OK,
						MessageBoxIcon.Warning
					);
					return;
				}

				var result = await APIClient.PostRequest<string>("api/group", new GroupBindingModel
				{
					Name = groupName,
					NapId = _napId
				});

				MessageBox.Show(result);
				this.Close();
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}
	}
}
