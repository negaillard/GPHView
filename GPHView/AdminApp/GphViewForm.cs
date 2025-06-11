
using Contracts.BindingModels;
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
	public partial class GphViewForm : Form
	{
		private readonly int _gphId;
		public GphViewForm(int gphId)
		{
			InitializeComponent();
			_gphId = gphId;
		}
		private void GphViewForm_Resize(object sender, EventArgs e)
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
		private async void GphViewForm_Load(object sender, EventArgs e)
		{
			LoadData();

			foreach (Control ctrl in Controls)
			{
				originalControlBounds[ctrl] = ctrl.Bounds;
			}
		}

		private async void LoadData()
		{
			var gph = await APIClient.GetRequest<GphViewModel>($"api/gph/{_gphId}");
			if (gph == null)
			{
				MessageBox.Show("Договор не найден");
				this.Close();
				return;
			}
			int gphHoursSum = gph.KonsHours
								+ gph.LecHours
								+ gph.ExamHours
								+ gph.LabHours
								+ gph.ZachHours
								+ gph.PractHours;
			var subject = await APIClient.GetRequest<SubjectViewModel>($"api/subject/{gph.SubjectId}");
			var nap = await APIClient.GetRequest<NapViewModel>($"api/nap/{subject.NapId}");
			var kaf = await APIClient.GetRequest<KafViewModel>($"api/kaf/{nap.KafId}");
			var fac = await APIClient.GetRequest<FacViewModel>($"api/fac/{kaf.FacId}");
			// Заполняем всё
			txtFac.Text = fac.Name;
			txtKaf.Text = kaf.Name;
			txtNap.Text = nap.Name;
			txtWorker.Text = gph.WorkerName;
			txtSubject.Text = gph.SubjectName;
			txtHours.Text = gphHoursSum.ToString();
			txtRate.Text = gph.SalaryPerHour.ToString("F2");
			dtStart.Value = gph.DateStart;
			dtFinish.Value = gph.DateFinish;
			lbxGroups.DataSource = gph.GroupNames;
			dtSign.Value = gph.DateSign;

			cbxStatus.Checked = gph.Status;
			originalFormSize = this.ClientSize;
		}

		private void btnToAkts_Click(object sender, EventArgs e)
		{
			
			var aktForm = new AktForm(_gphId, cbxStatus.Checked);
			aktForm.FormClosed += (s, args) => this.Show(); // вернуться после закрытия
			aktForm.Show();
			this.Hide();
		}

		private async void cbxStatus_CheckedChanged(object sender, EventArgs e)
		{
			try
			{
				await APIClient.PutRequest<object>("api/gph", new GphBindingModel
				{
					Id = _gphId,
					Status = cbxStatus.Checked,

				});
				MessageBox.Show("Статус обновлён", "Успешно", MessageBoxButtons.OK, MessageBoxIcon.Information);
				
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		private async void btnGeneratePdf_Click(object sender, EventArgs e)
		{
			try
			{
				var file = await APIClient.GetFile($"api/gph/download-contract/{_gphId}");

				var dialog = new SaveFileDialog
				{
					Filter = "PDF files (*.pdf)|*.pdf",
					FileName = $"GPH_Contract_{_gphId}.pdf"
				};

				if (dialog.ShowDialog() == DialogResult.OK)
				{
					File.WriteAllBytes(dialog.FileName, file);
					MessageBox.Show("Файл успешно сохранён", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}
		
	}
}
