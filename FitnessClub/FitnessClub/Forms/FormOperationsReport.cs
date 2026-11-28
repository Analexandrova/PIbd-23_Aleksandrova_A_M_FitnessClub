using FitnessClub.Reports;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System;
using System.Windows.Forms;
using Unity;

namespace FitnessClub.Forms
{
    public partial class FormOperationsReport : Form
    {
        private readonly IUnityContainer _container;

        public FormOperationsReport(IUnityContainer container)
        {
            InitializeComponent();
            _container = container ?? throw new ArgumentNullException(nameof(container));
        }

        private void ButtonSave_Click(object sender, EventArgs e)
        {
            var sfd = new SaveFileDialog { Filter = "Excel Files|*.xlsx" };
            if (sfd.ShowDialog() != DialogResult.OK) return;

            if (_container.Resolve<OperationsReport>().CreateTable(sfd.FileName, dateTimePickerStart.Value, dateTimePickerEnd.Value))
                MessageBox.Show("Отчет сформирован!");
            else
                MessageBox.Show("Ошибка. Смотрите логи.");
        }

        private void ButtonCancel_Click(object sender, EventArgs e) => Close();
    }
}