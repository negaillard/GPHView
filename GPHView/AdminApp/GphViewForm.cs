
using Contracts.BindingModels;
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

			// Группы
			//foreach (GroupViewModel item in lbGroups.Items)
			//{
			//	if (gph.GroupNames.Contains(item.Name))
			//		lbGroups.SetItemChecked(clbGroups.Items.IndexOf(item), true);
			//}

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
			await APIClient.PutRequest<object>("api/gph", new GphBindingModel
			{
				Id = _gphId,
				Status = cbxStatus.Checked,

			});

			// Можно дать уведомление или просто молча принять
			MessageBox.Show("Статус обновлён", "Успешно", MessageBoxButtons.OK, MessageBoxIcon.Information);
		}

		private async void btnGeneratePdf_Click(object sender, EventArgs e)
		{
			var gph = await APIClient.GetRequest<GphViewModel>($"api/gph/{_gphId}");
			if (gph == null)
			{
				MessageBox.Show("Не удалось загрузить данные договора");
				return;
			}

			// Загрузим Subject, Worker, Groups и другие нужные данные:
			try
			{
				var subject = await APIClient.GetRequest<SubjectViewModel>($"api/subject/{gph.SubjectId}");
				var worker = await APIClient.GetRequest<WorkerViewModel>($"api/worker/{gph.WorkerId}");

				var data = new GphContractData
				{
					GphId = gph.Id,
					WorkerName = worker.Name,
					WorkerPost = worker.Post,
					WorkerRank = worker.Rank,
					SubjectName = gph.SubjectName,
					GroupNames = gph.GroupNames,
					DateStart = gph.DateStart,
					DateFinish = gph.DateFinish,
					Hours = gph.Hours,
					SalaryPerHour = gph.SalaryPerHour,
					Inn = worker.INN,
					PassportSeries = worker.PassportSeries,
					PassportNumber = worker.PassportNumber,
					PassportIssuedBy = worker.PassportIssuedBy,
					PassportIssueDate = worker.PassportIssueDate,
					BankBik = worker.BankBik,
					BankName = worker.BankName,
					BankAccountNumber = worker.BankAccountNumber,
					BankCorrAccount = worker.BankCorrAccount
				};

				using var dialog = new SaveFileDialog();
				dialog.Filter = "PDF files (*.pdf)|*.pdf";
				dialog.FileName = $"GPH_Contract_{gph.Id}.pdf";

				if (dialog.ShowDialog() == DialogResult.OK)
				{
					var generator = new GphContractPdfGenerator();
					generator.SavePdf(data, dialog.FileName);
					MessageBox.Show("Файл успешно сохранён", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
				}
			}
			catch (Exception ex) {
				MessageBox.Show("Невозможно загрузить данные о работнике или предмете");
			}
			

			//using var dialog = new SaveFileDialog();
			//dialog.Filter = "PDF files (*.pdf)|*.pdf";
			//dialog.FileName = $"GPH_Contract_{gph.Id}.pdf";

			//if (dialog.ShowDialog() == DialogResult.OK)
			//{
			//	var generator = new GphContractPdfGenerator();
			//	generator.SavePdf(data, dialog.FileName);
			//	MessageBox.Show("Файл успешно сохранён", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
			//}
		}
	}
}
