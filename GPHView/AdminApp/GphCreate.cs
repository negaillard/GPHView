using Contracts.BindingModels;
using Contracts.SearchModels;
using Contracts.ViewModels;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AdminApp
{
	public partial class GphCreate : Form
	{
		public GphCreate()
		{
			InitializeComponent();
		}

		private async void GphCreate_Load(object sender, EventArgs e)
		{
			var facs = await APIClient.GetRequest<List<FacViewModel>>("api/facs");
			cbFac.DataSource = facs;
			cbFac.DisplayMember = "Name";
			cbFac.ValueMember = "Id";

			var workers = await APIClient.GetRequest<List<WorkerViewModel>>("api/worker");
			cbWorker.DataSource = workers;
			cbWorker.DisplayMember = "FullName";
			cbWorker.ValueMember = "Id";
			cbWorker.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
			cbWorker.AutoCompleteSource = AutoCompleteSource.CustomSource;
		}

		private async void cbFac_SelectedIndexChanged(object sender, EventArgs e)
		{
			var facId = (int)cbFac.SelectedValue;
			var kafs = await APIClient.GetRequest<List<KafViewModel>>($"api/kaf?facId={facId}");
			cbKaf.DataSource = kafs;
			cbKaf.DisplayMember = "Name";
			cbKaf.ValueMember = "Id";
		}

		private async void cbKaf_SelectedIndexChanged(object sender, EventArgs e)
		{
			var kafId = (int)cbKaf.SelectedValue;
			var dirs = await APIClient.GetRequest<List<NapViewModel>>($"api/nap?kafId={kafId}");
			cbNap.DataSource = dirs;
			cbNap.DisplayMember = "Name";
			cbNap.ValueMember = "Id";
		}

		private async void cbNap_SelectedIndexChanged(object sender, EventArgs e)
		{
			var napId = (int)cbNap.SelectedValue;

			var groups = await APIClient.GetRequest<List<GroupViewModel>>($"api/group?napId={napId}");
			clbGroups.DataSource = groups;
			clbGroups.DisplayMember = "Name";
			clbGroups.ValueMember = "Id";

			var subjects = await APIClient.GetRequest<List<SubjectViewModel>>($"api/group?napId= {napId}");
			cbSubject.DataSource = subjects;
			cbSubject.DisplayMember = "Name";
			cbSubject.ValueMember = "Id";
		}

		private async void btnSave_Click(object sender, EventArgs e)
		{
			var groupIds = clbGroups.CheckedItems
			   .Cast<GroupViewModel>()
			   .Select(g => g.Id)
			   .ToList();

			if (groupIds.Count == 0)
			{
				MessageBox.Show("Выберите хотя бы одну группу");
				return;
			}

			if (!int.TryParse(txtHours.Text, out int hours) || !double.TryParse(txtRate.Text, out double rate))
			{
				MessageBox.Show("Введите корректные часы и ставку");
				return;
			}

			var model = new GphBindingModel
			{
				WorkerId = (int)cbWorker.SelectedValue,
				SubjectId = (int)cbSubject.SelectedValue,
				GroupIds = groupIds,
				DateStart = dtStart.Value.Date,
				DateFinish = dtFinish.Value.Date,
				SalaryPerHour = rate,
				Hours = hours,
				Status = true
			};

			await APIClient.PostRequest<object>("api/gph", model);

			MessageBox.Show("Договор успешно создан!", "Успешно", MessageBoxButtons.OK, MessageBoxIcon.Information);
			this.Close();
		}

		private async void cbWorker_TextChanged(object sender, EventArgs e)
		{
			string text = cbWorker.Text.Trim();

			// Не спамим при коротком вводе
			if (text.Length < 2)
				return;

			var result = await APIClient.GetRequest<PaginatedResult<WorkerViewModel>>(
				$"api/worker/search?query={text}&page=1&pageSize=10");

			var autoSource = new AutoCompleteStringCollection();
			autoSource.AddRange(result.Items.Select(x => x.Name).ToArray());

			cbWorker.AutoCompleteCustomSource = autoSource;

			cbWorker.DataSource = result.Items;
			cbWorker.DisplayMember = "Name";
			cbWorker.ValueMember = "Id";

			cbWorker.DroppedDown = true;
			cbWorker.Select(cbWorker.Text.Length, 0);
		}
	}
}
