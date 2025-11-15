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
    public partial class FrmGridView : Form
    {
        public List<Personn> persones = new List<Personn>();
        public FrmGridView()
        {
            InitializeComponent();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            var frm = new frmAddPersone();
            frm.ShowDialog();
            FillDGV();
        }

        private void FrmGridView_Load(object sender, EventArgs e)
        {
            FillDGV();
        }

        private void FillDGV()
        {
            dgvPerson.DataSource = persones.ToList();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if(dgvPerson.SelectedRows.Count>0)
            {
                int index = dgvPerson.SelectedRows[0].Index;
                persones.RemoveAt(index);
                dgvPerson.DataSource = null;
                dgvPerson.DataSource = persones;
            }
        }
    }
}
