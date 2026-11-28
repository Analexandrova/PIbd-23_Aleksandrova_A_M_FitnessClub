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
using FitnessClub.Reports;

namespace FitnessClub.Forms
{
    public partial class FormDirectoryReport : Form
    {
        private readonly IUnityContainer _container;

        public FormDirectoryReport(IUnityContainer container)
        {
            InitializeComponent();
            _container = container ?? throw new ArgumentNullException(nameof(container));
        }

        private void ButtonSave_Click(object sender, EventArgs e)
        {
            var sfd = new SaveFileDialog { Filter = "Word Files|*.docx" };
            if (sfd.ShowDialog() != DialogResult.OK) return;

            if (_container.Resolve<DirectoryReport>().CreateDoc(sfd.FileName, checkBoxClients.Checked, checkBoxTrainers.Checked, checkBoxTypes.Checked))
                MessageBox.Show("Отчет сформирован!");
            else
                MessageBox.Show("Ошибка. Смотрите логи.");
        }

        private void ButtonCancel_Click(object sender, EventArgs e) => Close();
    }
}