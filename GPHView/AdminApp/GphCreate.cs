using Contracts.BindingModels;
using Contracts.SearchModels;
using Contracts.ViewModels;
using DatabaseImplement.Models;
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

		private void GphCreate_Resize(object sender, EventArgs e)
		{
			if (WindowState == FormWindowState.Maximized)
			{
				ScaleControls();
			}
			else if (WindowState == FormWindowState.Normal)
			{
				ResetControlSizes();
			}
		}

		private void ScaleControls()
		{
			float xRatio = (float)ClientSize.Width / originalFormSize.Width;
			float yRatio = (float)ClientSize.Height / originalFormSize.Height;

			foreach (var pair in originalControlBounds)
			{
				var ctrl = pair.Key;
				var bounds = pair.Value;

				ctrl.SetBounds(
					(int)(bounds.X * xRatio),
					(int)(bounds.Y * yRatio),
					(int)(bounds.Width * xRatio),
					(int)(bounds.Height * yRatio)
				);
			}
		}

		private void ResetControlSizes()
		{
			foreach (var pair in originalControlBounds)
			{
				pair.Key.Bounds = pair.Value;
			}
		}

		private async void GphCreate_Load(object sender, EventArgs e)
		{
			try
			{
				var facs = await APIClient.GetRequest<List<FacViewModel>>("api/fac");

				cbFac.DataSource = facs;
				cbFac.DisplayMember = "Name";
				cbFac.ValueMember = "Id";
			}
			catch (Exception ex)
			{
				MessageBox.Show($"Ошибка при загрузке факультетов:\n{ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}

			var workers = await APIClient.GetRequest<List<WorkerViewModel>>("api/worker");
			cbWorker.DataSource = workers;
			cbWorker.DisplayMember = "Name";
			cbWorker.ValueMember = "Id";
			cbWorker.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
			cbWorker.AutoCompleteSource = AutoCompleteSource.CustomSource;

			originalFormSize = this.ClientSize;

			foreach (Control ctrl in Controls)
			{
				originalControlBounds[ctrl] = ctrl.Bounds;
			}
		}

		private async void cbFac_SelectedIndexChanged(object sender, EventArgs e)
		{
			cbKaf.DataSource = null;
			cbNap.DataSource = null;
			clbGroups.DataSource = null;
			cbSubject.DataSource = null;

			if (cbFac.SelectedValue is not int facId)
				return;

			var kafs = await APIClient.GetRequest<List<KafViewModel>>($"api/kaf/byfacId/{facId}");

			if (kafs.Count == 0)
				return;

			cbKaf.DataSource = kafs;
			cbKaf.DisplayMember = "Name";
			cbKaf.ValueMember = "Id";
		}

		private async void cbKaf_SelectedIndexChanged(object sender, EventArgs e)
		{
			cbNap.DataSource = null;
			clbGroups.DataSource = null;
			cbSubject.DataSource = null;

			if (cbKaf.SelectedValue is not int kafId)
				return;

			var naps = await APIClient.GetRequest<List<NapViewModel>>($"api/nap/bykafId/{kafId}");

			if (naps.Count == 0)
				return;

			cbNap.DataSource = naps;
			cbNap.DisplayMember = "Name";
			cbNap.ValueMember = "Id";
		}

		private async void cbNap_SelectedIndexChanged(object sender, EventArgs e)
		{
			clbGroups.DataSource = null;
			cbSubject.DataSource = null;

			if (cbNap.SelectedValue is not int napId)
				return;

			var groups = await APIClient.GetRequest<List<GroupViewModel>>($"api/group/bynapId/{napId}");
			var subjects = await APIClient.GetRequest<List<SubjectViewModel>>($"api/subject/bynapId/{napId}");

			if (groups.Count > 0)
			{
				clbGroups.DataSource = groups;
				clbGroups.DisplayMember = "Name";
				clbGroups.ValueMember = "Id";
			}

			if (subjects.Count > 0)
			{
				cbSubject.DataSource = subjects;
				cbSubject.DisplayMember = "Name";
				cbSubject.ValueMember = "Id";
			}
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

			if (!double.TryParse(txtRate.Text, out double rate))
			{
				MessageBox.Show("Введите корректные часы и ставку");
				return;
			}
			int subjectHoursSum = 0;
			int lecHours = 0;
			int konsHours = 0;
			int examHours = 0;
			int labHours = 0;
			int zachHours = 0;
			int practHours = 0;
			try
			{
				var subjectId = (int)cbSubject.SelectedValue;

				var subject = await APIClient.GetRequest<SubjectViewModel>($"api/subject/{subjectId}");
				subjectHoursSum = subject.KonsHours
									+ subject.LecHours
									+ subject.ExamHours
									+ subject.LabHours
									+ subject.ZachHours
									+ subject.PractHours;
				lecHours = subject.LecHours;
				konsHours = subject.KonsHours;
				examHours = subject.ExamHours;
				labHours = subject.LabHours;
				zachHours = subject.ZachHours;
				practHours = subject.PractHours;
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message, "Не удалось получить часы предмета", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}

			txtHours.Text = subjectHoursSum.ToString();
			var model = new GphBindingModel
			{
				WorkerId = (int)cbWorker.SelectedValue,
				SubjectId = (int)cbSubject.SelectedValue,
				GroupIds = groupIds,
				DateStart = dtStart.Value.Date,
				DateFinish = dtFinish.Value.Date,
				SalaryPerHour = rate,
				LecHours = lecHours,
				ExamHours = examHours,
				LabHours = labHours,
				ZachHours = zachHours,
				PractHours = practHours,
				KonsHours = konsHours,
				Status = true,
				DateSign = DateTime.Now,
			};

			try
			{
				await APIClient.PostRequest<object>("api/gph", model);

				MessageBox.Show("Договор успешно создан!", "Успешно", MessageBoxButtons.OK, MessageBoxIcon.Information);
				this.Close();
			}
			catch (Exception ex){
				MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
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
