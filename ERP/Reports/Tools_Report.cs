using Maintanence_Printing_Tool;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CRM_App.Reports
{
    public partial class Tools_Report : Form
    {
        public Tools_Report()
        {
            InitializeComponent();
        }

        private void textBoxX1_TextChanged(object sender, EventArgs e)
        {
            try
            {

                if (string.IsNullOrEmpty(textBoxX1.Text))
                {
                    (dataGridView1.DataSource as DataTable).DefaultView.RowFilter = string.Empty;
                }
                else
                {
                    (dataGridView1.DataSource as DataTable).DefaultView.RowFilter = string.Format("[Material Name] like '%{0}%' or [Spec] like '%{0}%'", textBoxX1.Text);
                }


            }
            catch (Exception ex)
            {

            }
            // calc();
            
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string fromDate = dtpFrom.Value.ToString("yyyyMMdd");
            DataTable dt = dbFunctions.getTable("EXEC pr_Tools_Report '" + fromDate + "'");
            dataGridView1.DataSource = dt;


        }
    }
}
