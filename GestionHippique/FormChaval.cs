using GestionHippiqueBLL;
using GestionHippiqueBO;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GestionHippique
{
    public partial class FormChaval : Form
    {
        public FormChaval()
        {
            InitializeComponent();
            GestionCheval.SetchaineConnexion(ConfigurationManager.ConnectionStrings["Hippodrome"]);

            dataGridView1.AutoGenerateColumns = false;

            DataGridViewTextBoxColumn IdColumn = new DataGridViewTextBoxColumn();
            IdColumn.DataPropertyName = "Id";
            IdColumn.HeaderText = "Identifiant";

            DataGridViewTextBoxColumn NameColum = new DataGridViewTextBoxColumn();
            IdColumn.DataPropertyName = "Nom";
            IdColumn.HeaderText = "Name";

            dataGridView1.Columns.Add(IdColumn);
            dataGridView1.Columns.Add(NameColum);

            dataGridView1.ColumnHeadersVisible = true;
            DataGridViewCellStyle columnHeaderStyle = new DataGridViewCellStyle();
            columnHeaderStyle.BackColor = Color.Beige;
            columnHeaderStyle.Font = new Font("Verdana", 10, FontStyle.Bold);
            dataGridView1.ColumnHeadersDefaultCellStyle = columnHeaderStyle;

            List<Cheval> liste = new List<Cheval>();
            liste = GestionCheval.GetChevaux();

            dataGridView1.DataSource = liste;
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
