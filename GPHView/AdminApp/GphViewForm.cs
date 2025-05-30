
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

		private async void GphViewForm_Load(object sender, EventArgs e)
		{
			var gph = await APIClient.GetRequest<GphViewModel>($"api/gph/{_gphId}");
			if (gph == null)
			{
				MessageBox.Show("Договор не найден");
				this.Close();
				return;
			}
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
			txtHours.Text = gph.Hours.ToString();
			txtRate.Text = gph.SalaryPerHour.ToString("F2");
			dtStart.Value = gph.DateStart;
			dtFinish.Value = gph.DateFinish;
			lbxGroups.DataSource = gph.GroupNames;

			cbxStatus.Checked = gph.Status;
		}

		private void btnToAkts_Click(object sender, EventArgs e)
		{
			var aktForm = new AktForm(_gphId);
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
