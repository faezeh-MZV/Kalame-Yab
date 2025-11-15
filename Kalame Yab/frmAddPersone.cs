using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Kalame_Yab
{
    public partial class frmAddPersone : Form
    {
        public frmAddPersone()
        {
            InitializeComponent();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            var person = new Personn();
            person.fristName = txtFristName.Text;
            person.lastName = txtLastName.Text;
            person.nationalCode = txtNationalCode.Text;
            person.gender = txtGender.Text;
            var frmGridView= Application.OpenForms[nameof(FrmGridView)]as FrmGridView;
            frmGridView.persones.Add(person);

        }
    }
}
