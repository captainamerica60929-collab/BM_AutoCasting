using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Maintanence_Printing_Tool;

namespace CRM_App.Reports
{
    public partial class Others_Stock : Form
    {
        public Others_Stock()
        {
            InitializeComponent();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
        private void getdata1()
        {
            //  DataTable dt = dbFunctions.getTable("Pr_Fetch_day_RM_Currentoutward_Stock  '" + todate.Value.ToString("yyyyMMdd") + "' ");//  '" + dtpFrom.Value.ToString("yyyyMMdd") + "','" + todate.Value.ToString("yyyyMMdd") + "'");
            DataTable dt = dbFunctions.getTable("Pr_Get_Others_Stock ");//  '" + dtpFrom.Value.ToString("yyyyMMdd") + "','" + todate.Value.ToString("yyyyMMdd") + "'");
            dataGridView1.DataSource = dt;
            dbFunctions.DGVStyle(dataGridView1);
        }
        private void button1_Click(object sender, EventArgs e)
        {
            getdata1();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            getdata1();
        }

        private void button10_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
