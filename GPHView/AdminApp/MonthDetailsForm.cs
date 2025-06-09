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
	public partial class MonthDetailsForm : Form
	{
		private readonly MonthViewModel _month;

		public MonthDetailsForm(MonthViewModel month)
		{
			InitializeComponent();
			_month = month;
		}

		private void MonthDetailsForm_Load(object sender, EventArgs e)
		{
			txtStart.Text = _month.dateStart.ToShortDateString();
			txtFinish.Text = _month.dateFinish.ToShortDateString();

			txtLec.Text = _month.LecHours.ToString();
			txtLab.Text = _month.LabHours.ToString();
			txtKons.Text = _month.KonsHours.ToString();
			txtExam.Text = _month.ExamHours.ToString();
			txtPract.Text = _month.PractHours.ToString();
			txtZach.Text = _month.ZachHours.ToString();

			txtSalary.Text = _month.SalaryPerMonth.ToString("F2");
		}

	}

}
