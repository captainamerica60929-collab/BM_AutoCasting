using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Maintanence_Printing_Tool;
using System.Data.SqlClient;
using Shasun_Printing_Toll.Masters;

namespace CRM_App.Production
{
    public partial class Production_Data_Entry : Form
    {
        string LabelBarCodeID = "SMFAA00000";
        public string ErrorMessage = "";
        public string ID = "";
        private bool isPopulatingFromGrid = false;
        private string editingShift = "";
        private string editingHour = "";
        public Production_Data_Entry()
        {
            InitializeComponent();
        }

        private void button10_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Production_Data_Entry_Load(object sender, EventArgs e)
        {
            panel5.Visible = false;
            panel14.Visible = false;
            panel2.Visible = false;
            AdjustMainGridBounds();
            Shift.Enabled = true;
            comboBox1.Enabled = true;
            Shift.SelectedIndexChanged -= ShiftOrHour_SelectedIndexChanged;
            Shift.SelectedIndexChanged += ShiftOrHour_SelectedIndexChanged;
            comboBox1.SelectedIndexChanged -= ShiftOrHour_SelectedIndexChanged;
            comboBox1.SelectedIndexChanged += ShiftOrHour_SelectedIndexChanged;
            loadrej();



            PD_Date.Text = System.DateTime.Now.ToString("dd-MMM-yyyy");
            PD_CreatedBy.Text = dbFunctions.username;
            Shift.Text = "Shift I";
            try
            {
                DataTable dt = dbFunctions.getTable("pr_get_Production_Request  '" + dbFunctions.Route_Card_ID + "'");
                //ID = dt.Rows[0]["Pq_iid"].ToString();

                txtRCNo.Text = dt.Rows[0]["Pq_Route_Card_No"].ToString();
                txtPartNo.Text = dt.Rows[0]["Pq_vPart_No"].ToString();
                txtPartName.Text = dt.Rows[0]["Pq_vPart_Name"].ToString();
                txtModel.Text = dt.Rows[0]["Pq_vModel"].ToString();
                txtxplanQty.Text = dt.Rows[0]["Pq_RM_Plan_Qty"].ToString();
                txtStartDate.Text = dt.Rows[0]["StartDate"].ToString();

                PD_Date.MinDate = DateTime.Parse(dt.Rows[0]["StartDate"].ToString());
            }
            catch { }
            // loademployee();

            Barcodeqty();
            idle();
        }

        private void Barcodeqty()
        {
            DataTable a = dbFunctions.getTable("select SUM(CASE  WHEN ISNUMERIC(PROD_nQty) = 1 THEN CAST(PROD_nQty AS INT) ELSE 0  END) AS qty  FROM PROD_Barcode_Details WHERE PROD_Rej_Qty ='" + txtRCNo.Text + "' ");
            if (a.Rows.Count > 0)
            {
                Production_time.Text = a.Rows[0]["qty"].ToString();
            }
        }

        private void idle()
        {
            DataTable a = dbFunctions.getTable("select Rej_iid, Rej_vDescription from Rejection_Method_Master where Rej_cStatus = 'A' and Rej_Type='Idle' order by Rej_vDescription asc ");
            comboBox2.DataSource = a;
            comboBox2.DisplayMember = "Rej_vDescription";
            comboBox2.ValueMember = "Rej_iid";
            comboBox2.SelectedIndex = -1;
        }
        private void loademployee()
        {
            DataTable a = dbFunctions.getTable("select EM_iid,EM_EmployeeName from Employee_Master where EM_Status='A' AND EM_Designation = 'Operator'");
            //Employee_Name.DataSource = a;
            //Employee_Name.DisplayMember = "EM_EmployeeName";
            //Employee_Name.ValueMember = "EM_iid";
            //Employee_Name.SelectedIndex = -1;

        }

        public bool Validate()
        {
            if ((string.IsNullOrEmpty(PD_OK_Qty.Text.Trim())))
            {
                ErrorMessage = "OK Qty Should Not be Empty";
                PD_OK_Qty.Focus();
                return true;
            }
            if ((string.IsNullOrEmpty(PD_Reject_Qty.Text.Trim())))
            {
                ErrorMessage = "Reject Qty Should Not be Empty";
                PD_Reject_Qty.Focus();
                return true;
            }
            if ((string.IsNullOrEmpty(pd_lumps.Text.Trim())))
            {
                ErrorMessage = "lumps Should Not be Empty";
                pd_lumps.Focus();
                return true;
            }
          


            //if ((decimal.Parse(PD_OK_Qty.Text) + decimal.Parse(PD_Reject_Qty.Text) + decimal.Parse(label28.Text)) > decimal.Parse(txtxplanQty.Text))
            //{
            //    ErrorMessage = "Production Qty is more than Plan Qty";
            //    PD_Reject_Qty.Focus();
            //    return true;
            //}

            return false;
        }


        private void insert()
        {
            if (string.IsNullOrEmpty(comboBox1.Text))
            {
                MessageBox.Show("Please select Hour from Hours dropdown", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                comboBox1.Focus();
                return;
            }

            SqlConnection con = new SqlConnection(dbFunctions.connectionstring);
            try
            {
                con.Open();
                SqlCommand com = new SqlCommand();
                com.Connection = con;
                com.CommandType = CommandType.StoredProcedure;
                com.CommandText = "pr_Insert_Production_Details";

                int producedQty = 0;
                if (!string.IsNullOrWhiteSpace(textBox1.Text)) int.TryParse(textBox1.Text, out producedQty);
                else if (!string.IsNullOrWhiteSpace(textBox4.Text)) int.TryParse(textBox4.Text, out producedQty);

                int rejectQty = 0;
                if (!string.IsNullOrWhiteSpace(textBox5.Text)) int.TryParse(textBox5.Text, out rejectQty);
                else if (!string.IsNullOrWhiteSpace(PD_Reject_Qty.Text)) int.TryParse(PD_Reject_Qty.Text, out rejectQty);

                int okQty = 0;
                if (!string.IsNullOrWhiteSpace(PD_OK_Qty.Text)) int.TryParse(PD_OK_Qty.Text, out okQty);
                else okQty = producedQty - rejectQty;

                int cavity = 1;
                if (!string.IsNullOrWhiteSpace(textBox6.Text)) int.TryParse(textBox6.Text, out cavity);

                com.Parameters.Add("@PD_Route_Card_ID", SqlDbType.VarChar).Value = dbFunctions.Route_Card_ID;
                com.Parameters.Add("@PD_Date", SqlDbType.DateTime).Value = PD_Date.Value.ToString("dd-MMM-yyyy");
                com.Parameters.Add("@PD_Shift", SqlDbType.VarChar).Value = Shift.Text.ToString();
                com.Parameters.Add("@PD_Hour", SqlDbType.VarChar).Value = comboBox1.Text.ToString();
                com.Parameters.Add("@PD_Produced_Qty", SqlDbType.Int).Value = producedQty;
                com.Parameters.Add("@PD_OK_Qty", SqlDbType.Int).Value = okQty;
                com.Parameters.Add("@PD_Reject_Qty", SqlDbType.Int).Value = rejectQty;
                com.Parameters.Add("@PD_Rej_Code", SqlDbType.VarChar).Value = PD_Reject_Qty.Text.ToString();
                com.Parameters.Add("@PD_CreatedBy", SqlDbType.VarChar).Value = PD_CreatedBy.Text.ToString();
                com.Parameters.Add("@PD_EM_name", SqlDbType.VarChar).Value = Employee_Name.Text.ToString();
                com.Parameters.Add("@pd_time1", SqlDbType.DateTime).Value = pdtime12.Value;
                com.Parameters.Add("@pd_time2", SqlDbType.DateTime).Value = pdtime13.Value;
                com.Parameters.Add("@pd_lumps", SqlDbType.VarChar).Value = pd_lumps.Text.ToString();

                com.Parameters.Add("@MachiningFeed", SqlDbType.VarChar).Value = MachiningFeed.Text.ToString();
                com.Parameters.Add("@ProductionStatus", SqlDbType.VarChar).Value = ProductionStatus.Text.ToString();
                com.Parameters.Add("@DIE_charge", SqlDbType.VarChar).Value = DIE.Text.ToString();

                com.Parameters.Add("@Tip_Size", SqlDbType.VarChar).Value = tipsize.Text.ToString();
                com.Parameters.Add("@StartDate", SqlDbType.DateTime).Value = start_date.Value;
                com.Parameters.Add("@EndDate", SqlDbType.DateTime).Value = End_date.Value;

                com.Parameters.Add("@TIPUSAGE", SqlDbType.VarChar).Value = Overalltip.Text.ToString();

                com.Parameters.Add("@pd_cavity", SqlDbType.Int).Value = cavity;

                com.ExecuteNonQuery();
                com.Connection.Close();
                MessageBox.Show("Details Saved Successfully ", "Sucess", MessageBoxButtons.OK, MessageBoxIcon.Information);
                idl = false;
                Clear();
                display();
                textBox4.Enabled = false;
                textBox5.Enabled = true;

            }
            catch (Exception Ex)
            {
                dbFunctions.Logs(Ex.Message, dbFunctions.username);
                MessageBox.Show(Ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void Clear()
        {
            ID = "";
            editingShift = "";
            editingHour = "";
            btnsave.Text = "&Save";
            Shift.Enabled = true;
            comboBox1.Enabled = true;
            textBox1.Text = "";
            PD_OK_Qty.Text = "";
            PD_Reject_Qty.Text = "";
            pd_lumps.Text = "";
            Employee_Name.Text = "";
            textBox6.Text = "";
            textBox5.Text = "";
            textBox4.Text = "";
            MachiningFeed.Text = "";
            ProductionStatus.SelectedIndex = -1;
            DIE.SelectedIndex = -1;
            tipsize.Text = "";
            start_date.Value = DateTime.Now;
            End_date.Value = DateTime.Now;
            Overalltip.Text = "";

            // Production_time.Text = "";
        }

        public void display()
        {
            DataTable dt = dbFunctions.getTable("pr_Display_Production_Route_Card  " + dbFunctions.Route_Card_ID);
            if (dt != null && dt.Columns.Count >= 13 && dt.Rows.Count > 0)
            {
                int[] totalCols = new int[] { 1, 2, 3, 5, 6, 7, 9, 10, 11 };
                DataRow totalRow = dt.NewRow();
                totalRow[0] = "Total";

                foreach (int c in totalCols)
                {
                    decimal colSum = 0;
                    for (int r = 0; r < dt.Rows.Count; r++)
                    {
                        decimal v = 0;
                        if (decimal.TryParse(Convert.ToString(dt.Rows[r][c]), out v))
                            colSum += v;
                    }

                    if (dt.Columns[c].DataType == typeof(string))
                        totalRow[c] = colSum.ToString("0");
                    else
                        totalRow[c] = Convert.ChangeType(colSum, dt.Columns[c].DataType);
                }

                dt.Rows.Add(totalRow);
            }

            dataGridView1.DataSource = dt;
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.ReadOnly = true;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.CellSelect;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.EnableHeadersVisualStyles = false;
            dataGridView1.ColumnHeadersVisible = true;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridView1.ColumnHeadersHeight = 60;
            dataGridView1.CellBorderStyle = DataGridViewCellBorderStyle.Single;
            dataGridView1.GridColor = Color.Black;
            dataGridView1.DefaultCellStyle.Font = new Font("Verdana", 9.5f, FontStyle.Regular);

            for (int r = 0; r < dataGridView1.Rows.Count; r++)
            {
                dataGridView1.Rows[r].Height = 25;
                if (string.Equals(Convert.ToString(dataGridView1.Rows[r].Cells[0].Value).Trim(), "Total", StringComparison.OrdinalIgnoreCase))
                {
                    dataGridView1.Rows[r].DefaultCellStyle.Font = new Font("Verdana", 9.5f, FontStyle.Bold);
                }
            }

            if (dataGridView1.Columns.Count >= 13)
            {
                dataGridView1.Columns[0].HeaderText = "Output at";
                dataGridView1.Columns[0].FillWeight = 95;
                dataGridView1.Columns[0].DefaultCellStyle.Font = new Font("Verdana", 9.5f, FontStyle.Bold);
                dataGridView1.Columns[0].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

                // Shift I
                dataGridView1.Columns[1].HeaderText = "Produced";
                dataGridView1.Columns[2].HeaderText = "Ok Qty";
                dataGridView1.Columns[3].HeaderText = "Qty";
                dataGridView1.Columns[4].HeaderText = "Code";

                // Shift II
                dataGridView1.Columns[5].HeaderText = "Produced";
                dataGridView1.Columns[6].HeaderText = "Ok Qty";
                dataGridView1.Columns[7].HeaderText = "Qty";
                dataGridView1.Columns[8].HeaderText = "Code";

                // Shift III
                dataGridView1.Columns[9].HeaderText = "Produced";
                dataGridView1.Columns[10].HeaderText = "Ok Qty";
                dataGridView1.Columns[11].HeaderText = "Qty";
                dataGridView1.Columns[12].HeaderText = "Code";

                // Color styling
                dataGridView1.Columns[2].DefaultCellStyle.ForeColor = Color.Green;
                dataGridView1.Columns[3].DefaultCellStyle.ForeColor = Color.Red;
                dataGridView1.Columns[6].DefaultCellStyle.ForeColor = Color.Green;
                dataGridView1.Columns[7].DefaultCellStyle.ForeColor = Color.Red;
                dataGridView1.Columns[10].DefaultCellStyle.ForeColor = Color.Green;
                dataGridView1.Columns[11].DefaultCellStyle.ForeColor = Color.Red;

                for (int c = 1; c < 13; c++)
                {
                    dataGridView1.Columns[c].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                }
            }

            dataGridView1.Paint -= DataGridView1_PaintGroupedHeaders;
            dataGridView1.Paint += DataGridView1_PaintGroupedHeaders;

            dataGridView1.CellClick -= dataGridView1_CellClick;
            dataGridView1.CellClick += dataGridView1_CellClick;

            decimal OK = 0.0m;
            decimal Rejection = 0.0m;

            for (int i = 0; i < dataGridView1.Rows.Count; i++)
            {
                if (string.Equals(Convert.ToString(dataGridView1.Rows[i].Cells[0].Value).Trim(), "Total", StringComparison.OrdinalIgnoreCase))
                    continue;

                for (int c = 2; c <= 10; c += 4)
                {
                    decimal v = 0;
                    if (decimal.TryParse(Convert.ToString(dataGridView1.Rows[i].Cells[c].Value), out v))
                        OK += v;
                }
                for (int c = 3; c <= 11; c += 4)
                {
                    decimal v = 0;
                    if (decimal.TryParse(Convert.ToString(dataGridView1.Rows[i].Cells[c].Value), out v))
                        Rejection += v;
                }
            }

            label26.Text = (OK).ToString("0");
            label27.Text = (Rejection).ToString("0");
            label28.Text = (OK + Rejection).ToString("0");

            decimal planQty = 0;
            if (decimal.TryParse(txtxplanQty.Text, out planQty))
            {
                label33.Text = (planQty - (OK + Rejection)).ToString("0");
                label31.Text = planQty.ToString("0");
            }
        }

        private void DataGridView1_PaintGroupedHeaders(object sender, PaintEventArgs e)
        {
            if (dataGridView1.Columns.Count < 13) return;

            Graphics g = e.Graphics;
            using (SolidBrush headerBg = new SolidBrush(Color.White))
            using (Pen borderPen = new Pen(Color.Black, 1f))
            using (Font titleFont = new Font("Verdana", 9.5f, FontStyle.Bold))
            using (Font subTitleFont = new Font("Verdana", 8.5f, FontStyle.Bold))
            using (StringFormat sf = new StringFormat() { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
            {
                Rectangle r0 = dataGridView1.GetCellDisplayRectangle(0, -1, true);
                if (r0.Width > 0 && r0.Height > 0)
                {
                    // Col 0: Tier 1 (blank), Tier 2 ("Time"), Tier 3 ("Output at")
                    Rectangle r0T1 = new Rectangle(r0.Left, r0.Top, r0.Width, 20);
                    Rectangle r0T2 = new Rectangle(r0.Left, r0.Top + 20, r0.Width, 20);
                    Rectangle r0T3 = new Rectangle(r0.Left, r0.Top + 40, r0.Width, r0.Height - 40);
                    g.FillRectangle(headerBg, r0T1);
                    g.DrawRectangle(borderPen, r0T1);
                    g.FillRectangle(headerBg, r0T2);
                    g.DrawRectangle(borderPen, r0T2);
                    g.DrawString("Time", subTitleFont, Brushes.Black, r0T2, sf);
                    g.FillRectangle(headerBg, r0T3);
                    g.DrawRectangle(borderPen, r0T3);
                    g.DrawString("Output at", subTitleFont, Brushes.Black, r0T3, sf);
                }

                DrawShiftGroup(g, headerBg, borderPen, titleFont, subTitleFont, sf, 1, "Shift I");
                DrawShiftGroup(g, headerBg, borderPen, titleFont, subTitleFont, sf, 5, "Shift II");
                DrawShiftGroup(g, headerBg, borderPen, titleFont, subTitleFont, sf, 9, "Shift III");
            }
        }

        private void DrawShiftGroup(Graphics g, Brush headerBg, Pen borderPen, Font titleFont, Font subTitleFont, StringFormat sf, int startCol, string shiftTitle)
        {
            Rectangle rStart = dataGridView1.GetCellDisplayRectangle(startCol, -1, true);
            Rectangle rEnd = dataGridView1.GetCellDisplayRectangle(startCol + 3, -1, true);
            if (rStart.Width <= 0 || rEnd.Width <= 0) return;

            int totalW = rEnd.Right - rStart.Left;

            // Level 1: Shift Title
            Rectangle rShift = new Rectangle(rStart.Left, rStart.Top, totalW, 20);
            g.FillRectangle(headerBg, rShift);
            g.DrawRectangle(borderPen, rShift);
            g.DrawString(shiftTitle, titleFont, Brushes.Black, rShift, sf);

            // Level 2: Production (Produced + Ok Qty)
            Rectangle rProdEnd = dataGridView1.GetCellDisplayRectangle(startCol + 1, -1, true);
            int prodW = rProdEnd.Right - rStart.Left;
            Rectangle rProd = new Rectangle(rStart.Left, rStart.Top + 20, prodW, 20);
            g.FillRectangle(headerBg, rProd);
            g.DrawRectangle(borderPen, rProd);
            g.DrawString("Production", subTitleFont, Brushes.Black, rProd, sf);

            // Level 2: Rejection (Qty + Code)
            Rectangle rRejStart = dataGridView1.GetCellDisplayRectangle(startCol + 2, -1, true);
            int rejW = rEnd.Right - rRejStart.Left;
            Rectangle rRej = new Rectangle(rRejStart.Left, rStart.Top + 20, rejW, 20);
            g.FillRectangle(headerBg, rRej);
            g.DrawRectangle(borderPen, rRej);
            g.DrawString("Rejection", subTitleFont, Brushes.Black, rRej, sf);

            // Level 3: Sub-column headers
            string[] subHeaders = new string[] { "Produced", "Ok Qty", "Qty", "Code" };
            for (int offset = 0; offset < 4; offset++)
            {
                Rectangle rSub = dataGridView1.GetCellDisplayRectangle(startCol + offset, -1, true);
                if (rSub.Width > 0)
                {
                    Rectangle rCell = new Rectangle(rSub.Left, rSub.Top + 40, rSub.Width, rSub.Height - 40);
                    g.FillRectangle(headerBg, rCell);
                    g.DrawRectangle(borderPen, rCell);
                    g.DrawString(subHeaders[offset], subTitleFont, Brushes.Black, rCell, sf);
                }
            }
        }

        private void ShiftOrHour_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (isPopulatingFromGrid)
                return;

            // In Update mode, do not allow changing to another Shift/Hour or switching to Insert
            if (btnsave.Text.ToString().Equals("&Update") && !string.IsNullOrEmpty(editingShift))
            {
                if (!string.Equals(Shift.Text.Trim(), editingShift, StringComparison.OrdinalIgnoreCase) ||
                    !string.Equals(comboBox1.Text.Trim(), editingHour, StringComparison.OrdinalIgnoreCase))
                {
                    MessageBox.Show("Wrongly shift/hour selected! Only " + editingShift + " (" + editingHour + ") can be updated.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void LoadEntryForShiftAndHour(string shift, string hour, bool clearWhenNotFound)
        {
            textBox4.Enabled = true;
            textBox5.Enabled = true;

            if (string.IsNullOrWhiteSpace(shift) || string.IsNullOrWhiteSpace(hour))
            {
                ID = "";
                editingShift = "";
                editingHour = "";
                btnsave.Text = "&Save";
                return;
            }

            string q = "SELECT TOP 1 PD_iid, PD_Date, PD_OK_Qty, PD_Reject_Qty, PD_Produced_Qty, PD_Rej_Code, pd_cavity, pd_lumps, " +
                       "ProductionStatus, MachiningFeed, DIE_charge, Tip_Size, StartDate, EndDate, TIPUSAGE " +
                       "FROM Production_Details " +
                       "WHERE PD_Route_Card_ID = '" + dbFunctions.Route_Card_ID + "' " +
                       "AND LTRIM(RTRIM(PD_Shift)) = '" + shift.Trim().Replace("'", "''") + "' " +
                       "AND LTRIM(RTRIM(ISNULL(PD_Hour, ''))) = '" + hour.Trim().Replace("'", "''") + "' " +
                       "AND PD_Status = 'A' " +
                       "ORDER BY CASE WHEN CONVERT(varchar, PD_Date, 112) = '" + PD_Date.Value.ToString("yyyyMMdd") + "' THEN 0 ELSE 1 END, PD_Date DESC, PD_iid DESC";
            DataTable dtCheck = dbFunctions.getTable(q);

            if (dtCheck.Rows.Count > 0)
            {
                ID = dtCheck.Rows[0]["PD_iid"].ToString();
                editingShift = shift.Trim();
                editingHour = hour.Trim();
                btnsave.Text = "&Update";

                try
                {
                    if (dtCheck.Rows[0]["PD_Date"] != DBNull.Value)
                    {
                        DateTime rowDate = Convert.ToDateTime(dtCheck.Rows[0]["PD_Date"]);
                        if (rowDate >= PD_Date.MinDate && rowDate <= PD_Date.MaxDate)
                            PD_Date.Value = rowDate;
                    }
                }
                catch { }

                int cavity = 0;
                if (dtCheck.Rows[0]["pd_cavity"] != DBNull.Value)
                {
                    textBox6.Text = dtCheck.Rows[0]["pd_cavity"].ToString();
                    int.TryParse(textBox6.Text, out cavity);
                }
                else
                {
                    textBox6.Text = "";
                }

                if (dtCheck.Rows[0]["pd_lumps"] != DBNull.Value)
                    pd_lumps.Text = dtCheck.Rows[0]["pd_lumps"].ToString();
                else
                    pd_lumps.Text = "";

                MachiningFeed.Text = dtCheck.Rows[0]["MachiningFeed"] != DBNull.Value ? dtCheck.Rows[0]["MachiningFeed"].ToString() : "";
                string prodStatus = dtCheck.Rows[0]["ProductionStatus"] != DBNull.Value ? dtCheck.Rows[0]["ProductionStatus"].ToString().Trim() : "";
                if (!string.IsNullOrEmpty(prodStatus)) ProductionStatus.Text = prodStatus;
                else ProductionStatus.SelectedIndex = -1;

                string dieCharge = dtCheck.Rows[0]["DIE_charge"] != DBNull.Value ? dtCheck.Rows[0]["DIE_charge"].ToString().Trim() : "";
                if (!string.IsNullOrEmpty(dieCharge)) DIE.Text = dieCharge;
                else DIE.SelectedIndex = -1;

                tipsize.Text = dtCheck.Rows[0]["Tip_Size"] != DBNull.Value ? dtCheck.Rows[0]["Tip_Size"].ToString() : "";
                Overalltip.Text = dtCheck.Rows[0]["TIPUSAGE"] != DBNull.Value ? dtCheck.Rows[0]["TIPUSAGE"].ToString() : "";

                try
                {
                    if (dtCheck.Rows[0]["StartDate"] != DBNull.Value)
                        start_date.Value = Convert.ToDateTime(dtCheck.Rows[0]["StartDate"]);
                    if (dtCheck.Rows[0]["EndDate"] != DBNull.Value)
                        End_date.Value = Convert.ToDateTime(dtCheck.Rows[0]["EndDate"]);
                }
                catch { }

                string producedVal = dtCheck.Rows[0]["PD_Produced_Qty"] != DBNull.Value ? dtCheck.Rows[0]["PD_Produced_Qty"].ToString() : "";
                string okVal = dtCheck.Rows[0]["PD_OK_Qty"] != DBNull.Value ? dtCheck.Rows[0]["PD_OK_Qty"].ToString() : "";
                string rejVal = dtCheck.Rows[0]["PD_Reject_Qty"] != DBNull.Value ? dtCheck.Rows[0]["PD_Reject_Qty"].ToString() : "";
                string rejCodeVal = dtCheck.Rows[0]["PD_Rej_Code"] != DBNull.Value ? dtCheck.Rows[0]["PD_Rej_Code"].ToString() : "";

                int produced = 0;
                int.TryParse(producedVal, out produced);
                if (cavity > 0 && produced > 0 && (produced % cavity == 0))
                    textBox4.Text = (produced / cavity).ToString();
                else
                    textBox4.Text = "";

                textBox1.Text = producedVal;
                textBox5.Text = rejVal;
                PD_Reject_Qty.Text = !string.IsNullOrEmpty(rejCodeVal) ? rejCodeVal : rejVal;
                PD_OK_Qty.Text = okVal;
            }
            else
            {
                ID = "";
                editingShift = "";
                editingHour = "";
                btnsave.Text = "&Save";
                if (clearWhenNotFound)
                {
                    textBox4.Text = "";
                    textBox1.Text = "";
                    PD_OK_Qty.Text = "";
                    textBox5.Text = "";
                    PD_Reject_Qty.Text = "";
                    textBox6.Text = "";
                    pd_lumps.Text = "";
                    MachiningFeed.Text = "";
                    ProductionStatus.SelectedIndex = -1;
                    DIE.SelectedIndex = -1;
                    tipsize.Text = "";
                    Overalltip.Text = "";
                    start_date.Value = DateTime.Now;
                    End_date.Value = DateTime.Now;
                }
            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= dataGridView1.Rows.Count) return;

            isPopulatingFromGrid = true;
            try
            {
                string hour = Convert.ToString(dataGridView1.Rows[e.RowIndex].Cells[0].Value).Trim();
                if (string.Equals(hour, "Total", StringComparison.OrdinalIgnoreCase)) return;

                if (!string.IsNullOrEmpty(hour))
                {
                    comboBox1.SelectedItem = hour;
                    if (comboBox1.Text != hour)
                        comboBox1.Text = hour;
                }

                string selectedShift = Shift.Text;
                if (e.ColumnIndex >= 1 && e.ColumnIndex <= 4)
                    selectedShift = "Shift I";
                else if (e.ColumnIndex >= 5 && e.ColumnIndex <= 8)
                    selectedShift = "Shift II";
                else if (e.ColumnIndex >= 9 && e.ColumnIndex <= 12)
                    selectedShift = "Shift III";

                if (!string.IsNullOrEmpty(selectedShift))
                {
                    Shift.SelectedItem = selectedShift;
                    if (Shift.Text != selectedShift)
                        Shift.Text = selectedShift;
                }

                LoadEntryForShiftAndHour(selectedShift, hour, true);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                isPopulatingFromGrid = false;
            }
        }

        private void Update()
        {
            // Block Update if user changed Shift or Hour dropdown away from the selected grid entry
            if (!string.IsNullOrEmpty(editingShift) &&
                (!string.Equals(Shift.Text.Trim(), editingShift, StringComparison.OrdinalIgnoreCase) ||
                 !string.Equals(comboBox1.Text.Trim(), editingHour, StringComparison.OrdinalIgnoreCase)))
            {
                MessageBox.Show("Wrongly shift/hour selected! Cannot update " + editingShift + " (" + editingHour + ") when " + Shift.Text + " (" + comboBox1.Text + ") is selected.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Verify ID belongs to the currently selected Shift & Hour
            int currentId = 0;
            int.TryParse(ID, out currentId);
            string verifyQuery = "SELECT TOP 1 PD_iid FROM Production_Details " +
                                 "WHERE PD_Route_Card_ID = '" + dbFunctions.Route_Card_ID + "' " +
                                 "AND LTRIM(RTRIM(PD_Shift)) = '" + Shift.Text.Trim().Replace("'", "''") + "' " +
                                 "AND LTRIM(RTRIM(ISNULL(PD_Hour, ''))) = '" + comboBox1.Text.Trim().Replace("'", "''") + "' " +
                                 "AND PD_Status = 'A' " +
                                 "ORDER BY CASE WHEN PD_iid = " + currentId + " THEN 0 ELSE 1 END, PD_Date DESC, PD_iid DESC";
            DataTable dtVerify = dbFunctions.getTable(verifyQuery);
            if (dtVerify.Rows.Count == 0)
            {
                MessageBox.Show("No existing entry found for " + Shift.Text + " (" + comboBox1.Text + ") to update. Use Save for new entry.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                ID = "";
                btnsave.Text = "&Save";
                return;
            }
            ID = dtVerify.Rows[0]["PD_iid"].ToString();

            SqlConnection con = new SqlConnection(dbFunctions.connectionstring);
            try
            {
                con.Open();
                SqlCommand com = new SqlCommand();
                com.Connection = con;
                com.CommandType = CommandType.StoredProcedure;
                com.CommandText = "pr_Update_Production_Details";

                int producedQty = 0;
                if (!string.IsNullOrWhiteSpace(textBox1.Text)) int.TryParse(textBox1.Text, out producedQty);
                else if (!string.IsNullOrWhiteSpace(textBox4.Text)) int.TryParse(textBox4.Text, out producedQty);

                int rejectQty = 0;
                if (!string.IsNullOrWhiteSpace(textBox5.Text)) int.TryParse(textBox5.Text, out rejectQty);
                else if (!string.IsNullOrWhiteSpace(PD_Reject_Qty.Text)) int.TryParse(PD_Reject_Qty.Text, out rejectQty);

                int okQty = 0;
                if (!string.IsNullOrWhiteSpace(PD_OK_Qty.Text)) int.TryParse(PD_OK_Qty.Text, out okQty);
                else okQty = producedQty - rejectQty;

                int cavity = 1;
                if (!string.IsNullOrWhiteSpace(textBox6.Text)) int.TryParse(textBox6.Text, out cavity);

                com.Parameters.Add("@PD_iid", SqlDbType.Int).Value = string.IsNullOrWhiteSpace(ID) ? 0 : Convert.ToInt32(ID);
                com.Parameters.Add("@PD_Date", SqlDbType.VarChar).Value = PD_Date.Value.ToString("dd-MMM-yyyy");
                com.Parameters.Add("@PD_Shift", SqlDbType.VarChar).Value = Shift.Text.ToString();
                com.Parameters.Add("@PD_Hour", SqlDbType.VarChar).Value = comboBox1.Text.ToString();
                com.Parameters.Add("@PD_Produced_Qty", SqlDbType.Int).Value = producedQty;
                com.Parameters.Add("@PD_OK_Qty", SqlDbType.Int).Value = okQty;
                com.Parameters.Add("@PD_Reject_Qty", SqlDbType.Int).Value = rejectQty;
                com.Parameters.Add("@PD_Rej_Code", SqlDbType.VarChar).Value = PD_Reject_Qty.Text.ToString();
                com.Parameters.Add("@User", SqlDbType.VarChar).Value = dbFunctions.username;
                com.Parameters.Add("@pd_time1", SqlDbType.VarChar).Value = pdtime12.Value.ToString("dd-MM-yyyy HH:mm:ss");
                com.Parameters.Add("@pd_time2", SqlDbType.VarChar).Value = pdtime13.Value.ToString("dd-MM-yyyy HH:mm:ss");
                com.Parameters.Add("@pd_cavity", SqlDbType.Int).Value = cavity;
                com.Parameters.Add("@pd_lumps", SqlDbType.VarChar).Value = pd_lumps.Text.ToString();

                com.Parameters.Add("@MachiningFeed", SqlDbType.VarChar).Value = MachiningFeed.Text.ToString();
                com.Parameters.Add("@ProductionStatus", SqlDbType.VarChar).Value = ProductionStatus.Text.ToString();
                com.Parameters.Add("@DIE_charge", SqlDbType.VarChar).Value = DIE.Text.ToString();

                com.Parameters.Add("@Tip_Size", SqlDbType.VarChar).Value = tipsize.Text.ToString();
                com.Parameters.Add("@StartDate", SqlDbType.DateTime).Value = start_date.Value;
                com.Parameters.Add("@EndDate", SqlDbType.DateTime).Value = End_date.Value;

                com.Parameters.Add("@TIPUSAGE", SqlDbType.VarChar).Value = Overalltip.Text.ToString();
                

                com.ExecuteNonQuery();
                com.Connection.Close();
                MessageBox.Show("Details Updated Successfully ", "Sucess", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ID = "";
                Clear();
                display();

            }
            catch (Exception Ex)
            {
                dbFunctions.Logs(Ex.Message, dbFunctions.username);
                MessageBox.Show(Ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            btnsave.Text = "&Save";
        }

        private void PD_OK_Qty_KeyPress(object sender, KeyPressEventArgs e)
        {
            char keypress = e.KeyChar;
            if (char.IsDigit(keypress) || e.KeyChar == Convert.ToChar(Keys.Back))
            {
            }
            else
            {
                MessageBox.Show("Numbers Only Allowed", "Error", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                e.Handled = true;
            }
        }

        private void PD_Reject_Qty_KeyPress(object sender, KeyPressEventArgs e)
        {
            char keypress = e.KeyChar;
            if (char.IsDigit(keypress) || e.KeyChar == Convert.ToChar(Keys.Back))
            {
            }
            else
            {
                MessageBox.Show("Numbers Only Allowed", "Error", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                e.Handled = true;
            }
        }
        Boolean idl = false;
        private void btnsave_Click(object sender, EventArgs e)
        {
            if (Validate())
            {
                MessageBox.Show(ErrorMessage, "Error", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }
            if (btnsave.Text.ToString().Equals("&Update"))
            {
                Update();
            }
            else
            {
                //if (idl)
                //{
                    insert();
                //}
                //else
                //{
                //    MessageBox.Show("Please enter the IDL reason", "Error", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                //}

            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            Edit();
        }

        public void Edit()
        {

            if (dataGridView1.SelectedRows.Count > 0)
            {
                DataTable dt = dbFunctions.getTable("pr_Edit_Production_Details  " + dataGridView1.SelectedRows[0].Cells[0].Value.ToString());
                ID = dt.Rows[0]["PD_iid"].ToString();
                PD_Date.Text = dt.Rows[0]["Date"].ToString();
                PD_CreatedBy.Text = dt.Rows[0]["PD_CreatedBy"].ToString();
                Shift.Text = dt.Rows[0]["PD_Shift"].ToString();
                PD_OK_Qty.Text = dt.Rows[0]["PD_OK_Qty"].ToString();
                PD_Reject_Qty.Text = dt.Rows[0]["PD_Reject_Qty"].ToString();

                btnsave.Text = "&Update";

            }
            else
            {
                MessageBox.Show("Please Select Row", "Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            Delete();
        }

        public void Delete()
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                DialogResult result = MessageBox.Show("Are You Sure Want to Delete Press YES", "Message", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                if (result == DialogResult.Yes)
                {
                    DataTable dt = dbFunctions.getTable("pr_Delete_Production_Details " + dataGridView1.SelectedRows[0].Cells[0].Value.ToString());
                    MessageBox.Show("Deleted Successfully", "Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    display();
                    Clear();
                }
            }
            else
            {
                MessageBox.Show("Please Select Row", "Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            Clear();
        }

        private void AdjustMainGridBounds()
        {
            int gridTop = panel1.Bottom + 2;
            int gridHeight = Math.Max(100, label25.Top - gridTop - 6);
            dataGridView1.Location = new Point(3, gridTop);
            dataGridView1.Size = new Size(Math.Max(100, panel6.ClientSize.Width - 6), gridHeight);
        }

        private void Production_Data_Entry_Shown(object sender, EventArgs e)
        {
            AdjustMainGridBounds();
            display();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == 13)
            {
                getdata();
            }
        }


        //public void getdata()
        //{
        //    panel3.Visible = true;
        //    try
        //    {
        //        dataGridView2.Columns.RemoveAt(6);
        //    }
        //    catch { }
        //    dataGridView2.DataSource = null;
        //    DataTable dt = dbFunctions.getTable("pr_edit_Production_Detail  " + dbFunctions.Route_Card_ID);
        //    dataGridView2.DataSource = dt;
        //    dbFunctions.DGVStyleAutoSizeColumn(dataGridView2);
        //    dataGridView2.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;

        //    //dataGridView2.Columns[1].ReadOnly = true;
        //    //dataGridView2.Columns[2].ReadOnly = true;
        //    dataGridView2.Columns[1].Width = 100;
        //    dataGridView2.Columns[2].Width = 100;
        //    dataGridView2.Columns[5].Width = 100;
        //    dataGridView2.Columns[3].Width = 100;
        //    dataGridView2.Columns[4].Width = 100;
        //    //dataGridView2.Columns["Time1"].DefaultCellStyle.Format = "yyyy-MM-dd HH:mm:ss";
        //    //dataGridView2.Columns["Time2"].DefaultCellStyle.Format = "yyyy-MM-dd HH:mm:ss";
        //    dataGridView2.Columns["Time1"].DefaultCellStyle.Format = "dd-MM-yyyy hh:mm tt";
        //    dataGridView2.Columns["Time2"].DefaultCellStyle.Format = "dd-MM-yyyy hh:mm tt";


        //    DataGridViewButtonColumn doWork = new DataGridViewButtonColumn();
        //    doWork.HeaderText = " ";
        //    doWork.Text = "Update";
        //    dataGridView2.Columns.Insert(8, doWork);
        //    dataGridView2.Columns[8].Width = 93;
        //    for (int i = 0; i < dataGridView2.Rows.Count; i++)
        //    {
        //        dataGridView2.Rows[i].Cells[8].Value = "Update";
        //    }
        //}

        public void getdata()
        {
            panel3.Visible = true;

            try
            {
                dataGridView2.DataSource = null;
                dataGridView2.Columns.Clear();

                DataTable dt = dbFunctions.getTable(
                    "pr_edit_Production_Detail " + dbFunctions.Route_Card_ID
                );

                dataGridView2.DataSource = dt;

                dbFunctions.DGVStyleAutoSizeColumn(dataGridView2);

                dataGridView2.AutoSizeColumnsMode =
                    DataGridViewAutoSizeColumnsMode.None;

                // Set column widths safely
                if (dataGridView2.Columns.Count > 1)
                    dataGridView2.Columns[1].Width = 100;

                if (dataGridView2.Columns.Count > 2)
                    dataGridView2.Columns[2].Width = 100;

                if (dataGridView2.Columns.Count > 3)
                    dataGridView2.Columns[3].Width = 100;

                if (dataGridView2.Columns.Count > 4)
                    dataGridView2.Columns[4].Width = 100;

                if (dataGridView2.Columns.Count > 5)
                    dataGridView2.Columns[5].Width = 100;

                // Format time columns only if they exist
                if (dataGridView2.Columns.Contains("Time1"))
                {
                    dataGridView2.Columns["Time1"]
                        .DefaultCellStyle.Format = "dd-MM-yyyy hh:mm tt";
                }

                if (dataGridView2.Columns.Contains("Time2"))
                {
                    dataGridView2.Columns["Time2"]
                        .DefaultCellStyle.Format = "dd-MM-yyyy hh:mm tt";
                }

                // Add Update button
                // Update button
                DataGridViewButtonColumn doWork = new DataGridViewButtonColumn();
                doWork.Name = "Update";
                doWork.HeaderText = "";
                doWork.Text = "Update";
                doWork.UseColumnTextForButtonValue = true;
                doWork.Width = 93;

                // Delete button
                DataGridViewButtonColumn doDelete = new DataGridViewButtonColumn();
                doDelete.Name = "Delete";
                doDelete.HeaderText = "";
                doDelete.Text = "Delete";
                doDelete.UseColumnTextForButtonValue = true;
                doDelete.Width = 93;

                // Add buttons at the end
                dataGridView2.Columns.Add(doWork);
                dataGridView2.Columns.Add(doDelete);
            }
            catch (Exception Ex)
            {
                dbFunctions.Logs(Ex.Message, dbFunctions.username);

                MessageBox.Show(
                    Ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            panel3.Visible = false;
            display();
        }

        private void dataGridView2_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == 8)
            {
                DataTable dt = dbFunctions.getTable(
                "pr_Update_Production_Details '"
                + dataGridView2.Rows[e.RowIndex].Cells["ID"].Value.ToString() + "','"
                + dataGridView2.Rows[e.RowIndex].Cells["Date"].Value.ToString() + "','"
                + dataGridView2.Rows[e.RowIndex].Cells["Shift"].Value.ToString() + "','"
                + dataGridView2.Rows[e.RowIndex].Cells["OK"].Value.ToString() + "','"
                + dataGridView2.Rows[e.RowIndex].Cells["Rejection"].Value.ToString() + "','"
                + dbFunctions.username + "','"
                + Convert.ToDateTime(dataGridView2.Rows[e.RowIndex].Cells["Time1"].Value).ToString("dd-MM-yyyy HH:mm:ss") + "','"
                + Convert.ToDateTime(dataGridView2.Rows[e.RowIndex].Cells["Time2"].Value).ToString("dd-MM-yyyy HH:mm:ss") + "'"
            );

                //DataTable dt = dbFunctions.getTable("pr_Update_Production_Details '" + dataGridView2.Rows[e.RowIndex].Cells[0].Value.ToString() + "','" + dataGridView2.Rows[e.RowIndex].Cells[4].Value.ToString() + "','" + dataGridView2.Rows[e.RowIndex].Cells[5].Value.ToString() + "','" + dbFunctions.username + "','" + dataGridView2.Rows[e.RowIndex].Cells["Time1"].Value.ToString() + "','" + dataGridView2.Rows[e.RowIndex].Cells["Time2"].Value.ToString() + "'");
                //DataTable dt = dbFunctions.getTable("pr_Update_Production_Details '" + dataGridView2.Rows[e.RowIndex].Cells[0].Value.ToString() + "','" + dataGridView2.Rows[e.RowIndex].Cells[4].Value.ToString() + "','" + dataGridView2.Rows[e.RowIndex].Cells[5].Value.ToString() + "','" + dbFunctions.username + "','" + Convert.ToDateTime(dataGridView2.Rows[e.RowIndex].Cells["Time1"].Value):yyyy - MM - dd HH: mm: ss + "','" + Convert.ToDateTime(dataGridView2.Rows[e.RowIndex].Cells["Time2"].Value):yyyy - MM - dd HH: mm: ss + "'");
                //DataTable dt = dbFunctions.getTable($"EXEC pr_Update_Production_Details {dataGridView2.Rows[e.RowIndex].Cells[0].Value}, {dataGridView2.Rows[e.RowIndex].Cells[4].Value}, {dataGridView2.Rows[e.RowIndex].Cells[5].Value}, '{Convert.ToDateTime(dataGridView2.Rows[e.RowIndex].Cells["Time1"].Value):yyyy-MM-dd HH:mm:ss}', '{Convert.ToDateTime(dataGridView2.Rows[e.RowIndex].Cells["Time2"].Value):yyyy-MM-dd HH:mm:ss}', '{dbFunctions.username}'");
                //DataTable dt = dbFunctions.getTable($"EXEC pr_Update_Production_Details {dataGridView2.Rows[e.RowIndex].Cells[0].Value}, {dataGridView2.Rows[e.RowIndex].Cells[4].Value}, {dataGridView2.Rows[e.RowIndex].Cells[5].Value}, '{dataGridView2.Rows[e.RowIndex].Cells["Time1"].Value}', '{dataGridView2.Rows[e.RowIndex].Cells["Time2"].Value}', '{dbFunctions.username}'");

                MessageBox.Show("Updated Successfully", "Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
                getdata();
            } if (e.ColumnIndex == 9)
            {
                DataTable dt = dbFunctions.getTable(
                "pr_delete_Production_Details1 '"
                + dataGridView2.Rows[e.RowIndex].Cells["ID"].Value.ToString() + "','"
                + dataGridView2.Rows[e.RowIndex].Cells["Date"].Value.ToString() + "','"
                + dataGridView2.Rows[e.RowIndex].Cells["Shift"].Value.ToString() + "','"
                + dataGridView2.Rows[e.RowIndex].Cells["OK"].Value.ToString() + "','"
                + dataGridView2.Rows[e.RowIndex].Cells["Rejection"].Value.ToString() + "','"
                + dbFunctions.username + "','"
                + Convert.ToDateTime(dataGridView2.Rows[e.RowIndex].Cells["Time1"].Value).ToString("dd-MM-yyyy HH:mm:ss") + "','"
                + Convert.ToDateTime(dataGridView2.Rows[e.RowIndex].Cells["Time2"].Value).ToString("dd-MM-yyyy HH:mm:ss") + "'"
            );

                //DataTable dt = dbFunctions.getTable("pr_Update_Production_Details '" + dataGridView2.Rows[e.RowIndex].Cells[0].Value.ToString() + "','" + dataGridView2.Rows[e.RowIndex].Cells[4].Value.ToString() + "','" + dataGridView2.Rows[e.RowIndex].Cells[5].Value.ToString() + "','" + dbFunctions.username + "','" + dataGridView2.Rows[e.RowIndex].Cells["Time1"].Value.ToString() + "','" + dataGridView2.Rows[e.RowIndex].Cells["Time2"].Value.ToString() + "'");
                //DataTable dt = dbFunctions.getTable("pr_Update_Production_Details '" + dataGridView2.Rows[e.RowIndex].Cells[0].Value.ToString() + "','" + dataGridView2.Rows[e.RowIndex].Cells[4].Value.ToString() + "','" + dataGridView2.Rows[e.RowIndex].Cells[5].Value.ToString() + "','" + dbFunctions.username + "','" + Convert.ToDateTime(dataGridView2.Rows[e.RowIndex].Cells["Time1"].Value):yyyy - MM - dd HH: mm: ss + "','" + Convert.ToDateTime(dataGridView2.Rows[e.RowIndex].Cells["Time2"].Value):yyyy - MM - dd HH: mm: ss + "'");
                //DataTable dt = dbFunctions.getTable($"EXEC pr_Update_Production_Details {dataGridView2.Rows[e.RowIndex].Cells[0].Value}, {dataGridView2.Rows[e.RowIndex].Cells[4].Value}, {dataGridView2.Rows[e.RowIndex].Cells[5].Value}, '{Convert.ToDateTime(dataGridView2.Rows[e.RowIndex].Cells["Time1"].Value):yyyy-MM-dd HH:mm:ss}', '{Convert.ToDateTime(dataGridView2.Rows[e.RowIndex].Cells["Time2"].Value):yyyy-MM-dd HH:mm:ss}', '{dbFunctions.username}'");
                //DataTable dt = dbFunctions.getTable($"EXEC pr_Update_Production_Details {dataGridView2.Rows[e.RowIndex].Cells[0].Value}, {dataGridView2.Rows[e.RowIndex].Cells[4].Value}, {dataGridView2.Rows[e.RowIndex].Cells[5].Value}, '{dataGridView2.Rows[e.RowIndex].Cells["Time1"].Value}', '{dataGridView2.Rows[e.RowIndex].Cells["Time2"].Value}', '{dbFunctions.username}'");

                MessageBox.Show("Entry Deleted Successfully", "Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
                getdata();
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            try
            {
                PD_OK_Qty.Text = (decimal.Parse(textBox1.Text) - decimal.Parse(PD_Reject_Qty.Text)).ToString("0");
               
            }

            catch { }
        }

        private void PD_Reject_Qty_TextChanged(object sender, EventArgs e)
        {
            try
            {
                PD_OK_Qty.Text = (decimal.Parse(textBox1.Text) - decimal.Parse(PD_Reject_Qty.Text)).ToString("0");
 
            }

            catch { }

            if (isPopulatingFromGrid)
                return;

            try
            {
                int A = Int32.Parse(PD_Reject_Qty.Text);
                if (A >= 1)
                {
                    panel5.Visible = true;
                    display1();
                }
                else if (A == 0)
                {
                    panel5.Visible = false;
                }
            }
            catch
            {
            }
        }


        private void Employee_Name_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
        string ID1 = "0";
        private void Button9_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(comboBox1.Text))
            {
                MessageBox.Show("Hours should not be empty", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            SqlConnection con = new SqlConnection(dbFunctions.connectionstring);
            try
            {
                con.Open();
                SqlCommand com = new SqlCommand();
                com.Connection = con;
                com.CommandType = CommandType.Text;
                if (ID1 == "0")
                {
                    DataTable dd = dbFunctions.getTable("select isnull(max(prej_id),0)+1 from Production_Rejection");
                    if (dd.Rows.Count > 0)
                    {
                        ID1 = dd.Rows[0][0].ToString();
                    }
                    com.CommandText = "insert into Production_Rejection (prej_id,prej_rid,prej_rejection,prej_name,prej_qty,pjrej_status,prej_darstatus,prej_date,prej_shift,prej_prodate,prej_Hour) Values (@prej_id,@prej_rid,@prej_rejection,@prej_name,@prej_qty,@pjrej_status,@prej_darstatus,getdate(),@prej_shift,@prej_prodate,@prej_Hour)";
                    //Type = "NEW";
                }
                else
                {
                    com.CommandText = "update  Production_Rejection Set prej_rid=@prej_rid,prej_rejection=@prej_rejection,prej_name=@prej_name,prej_qty=@prej_qty,pjrej_status=@pjrej_status,prej_darstatus=@prej_darstatus,prej_date=getdate(),prej_shift=@prej_shift,prej_prodate=@prej_prodate,prej_Hour=@prej_Hour where prej_id=@prej_id ";
                    //Type = "EDIT";

                }

                com.Parameters.Add("@prej_id", SqlDbType.VarChar).Value = ID1.ToString();
                com.Parameters.Add("@prej_rid", SqlDbType.VarChar).Value = dbFunctions.Route_Card_ID;
                com.Parameters.Add("@prej_rejection", SqlDbType.Int).Value = Rejection.SelectedValue.ToString();
                com.Parameters.Add("@prej_name", SqlDbType.VarChar).Value = Rejection.Text;
                com.Parameters.Add("@prej_qty", SqlDbType.VarChar).Value = textBox2.Text;
                com.Parameters.Add("@prej_shift", SqlDbType.VarChar).Value = Shift.Text; 
                com.Parameters.Add("@prej_prodate", SqlDbType.DateTime).Value = PD_Date.Text.ToString(); 
                // com.Parameters.Add("@prej_date", SqlDbType.VarChar).Value = DateTime.Now;
                com.Parameters.Add("@pjrej_status", SqlDbType.VarChar).Value = "A"; 
                com.Parameters.Add("@prej_darstatus", SqlDbType.VarChar).Value = "p";
                com.Parameters.Add("@prej_Hour", SqlDbType.VarChar).Value = comboBox1.Text;



                com.ExecuteNonQuery();
                com.Connection.Close();
                MessageBox.Show("Details Saved Successfully ", "Sucess", MessageBoxButtons.OK, MessageBoxIcon.Information);


            }
            catch (Exception Ex)
            {
                //dbFunctions.Logs(Ex.Message, dbFunctions.username);
                MessageBox.Show(Ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            display1();
            clear1();
        }
        private void display1()
        {
            //DataTable dis = dbFunctions.getTable("Select prej_id as [ID],PD_Shift as [Shft],format(PD_Date,'dd-mm-yyyyy') as [Date], prej_name as [Rejection Name],prej_qty as [Qty] from Production_Rejection left outer join Production_Details on PD_Route_Card_ID=prej_id where prej_rid='" + dbFunctions.Route_Card_ID + "' AND  pjrej_status='A' and prej_darstatus='p'");
            DataTable dis = dbFunctions.getTable(@"
                        SELECT
                            prej_id AS[ID],
                            prej_shift AS[Shft],
                            prej_Hour as [Hrs],
                            FORMAT(prej_prodate, 'dd-MM-yyyy') AS[Date],
                            prej_name AS[Rejection Name],
                            prej_qty AS[Qty]
                        FROM
                            Production_Rejection PR
                  
                        WHERE
                            prej_rid = '" + dbFunctions.Route_Card_ID + @"'
                            AND pjrej_status = 'A'
                            AND prej_darstatus = 'p' order by prej_prodate asc
                        ");
            dataGridView3.DataSource = dis;
            dataGridView3.Columns["ID"].Visible = false;
        }

        private void clear1()
        {
            ID1 = "0";
            Rejection.Text = "";
            textBox2.Text = "";
        }

        private void Button3_Click(object sender, EventArgs e)
        {
            panel5.Visible = false;
        }

        private void Button4_Click(object sender, EventArgs e)
        {
            LarchERP.Master.RejectionMethod new1 = new LarchERP.Master.RejectionMethod();
            new1.Show();
        }
        private void loadrej()
        {
            DataTable a = dbFunctions.getTable("select Rej_iid, Rej_vDescription from Rejection_Method_Master where Rej_cStatus = 'A' and Rej_Type='Rejection' order by Rej_vDescription asc ");
            Rejection.DataSource = a;
            Rejection.DisplayMember = "Rej_vDescription";
            Rejection.ValueMember = "Rej_iid";
            Rejection.SelectedIndex = -1;
        }
        private void Rejection_SelectedIndexChanged(object sender, EventArgs e)
        {
            //try
            //{
            //    DataTable dt = dbFunctions.getTable("Pr_Rej_CheckPointRefresh");
            //    Rejection.DataSource = dt;
            //    Rejection.DisplayMember = "Rej_vDescription";
            //    Rejection.ValueMember = "Rej_iid";
            //    Rejection.SelectedIndex = 0;

            //}
            //catch
            //{
            //}
        }

        private void Button2_Click(object sender, EventArgs e)
        {

        }

        private void Button11_Click(object sender, EventArgs e)
        {
            try
            {
                DataTable dt = dbFunctions.getTable("Pr_Rej_CheckPointRefresh1");
                Rejection.DataSource = dt;
                Rejection.DisplayMember = "Rej_vDescription";    
                Rejection.ValueMember = "Rej_iid";
                Rejection.SelectedIndex = 0;

            }
            catch
            {
            }
        }

        private void Button16_Click(object sender, EventArgs e)
        {
            save1();

        }
        public string ID2 = "0";
        private void save1()
        {

            SqlConnection con = new SqlConnection(dbFunctions.connectionstring);
            try
            {
                con.Open();
                SqlCommand com = new SqlCommand();
                com.Connection = con;
                com.CommandType = CommandType.Text;

                if (ID2 == "0")
                {
                    // Generate a new idl_id
                    DataTable dd = dbFunctions.getTable("SELECT ISNULL(MAX(idl_id), 0) + 1 FROM Production_idl_resons");
                    if (dd.Rows.Count > 0)
                    {
                        ID2 = dd.Rows[0][0].ToString();
                    }

                    com.CommandText = "INSERT INTO Production_idl_resons (idl_id, idl_rcard, idl_fromtime, idl_totime, idl_createddate, idl_status, idl_createdname, idl_resons, idl_resonname, idl_shift,pro_date) " +
                                      "VALUES (@idl_id, @idl_rcard, @idl_fromtime, @idl_totime, @idl_createddate, @idl_status, @idl_createdname, @idl_resons, @idl_resonname, @idl_shift,@pro_date)";
                    // Type = "NEW";
                }
                else
                {
                    com.CommandText = "UPDATE Production_idl_resons SET idl_rcard=@idl_rcard, idl_fromtime=@idl_fromtime, idl_totime=@idl_totime, idl_createddate=@idl_createddate, " +
                                      "idl_status=@idl_status, idl_createdname=@idl_createdname, idl_resons=@idl_resons, idl_resonname=@idl_resonname, idl_shift=@idl_shift,pro_date=@pro_date " +
                                      "WHERE idl_id=@idl_id";
                    button16.Text = "&SAVE";
                    // Type = "EDIT";
                }

                // Add parameters
                com.Parameters.Add("@idl_id", SqlDbType.VarChar).Value = ID2.ToString();
                com.Parameters.Add("@idl_rcard", SqlDbType.VarChar).Value = dbFunctions.Route_Card_ID;
                com.Parameters.Add("@idl_shift", SqlDbType.VarChar).Value = Shift.Text;
                com.Parameters.Add("@idl_fromtime", SqlDbType.DateTime).Value = dateTimePicker3.Value.ToString("dd/MM/yyyy h:mm tt");
                com.Parameters.Add("@idl_totime", SqlDbType.DateTime).Value = dateTimePicker4.Value.ToString("dd/MM/yyyy h:mm tt");
                com.Parameters.Add("@idl_createddate", SqlDbType.DateTime).Value = DateTime.Now.ToString("dd/MM/yyyy h:mm tt");
                com.Parameters.Add("@idl_status", SqlDbType.VarChar).Value = "A";
                com.Parameters.Add("@idl_createdname", SqlDbType.VarChar).Value = dbFunctions.username;
                com.Parameters.Add("@idl_resons", SqlDbType.Int).Value = int.Parse(comboBox2.SelectedValue.ToString());
                com.Parameters.Add("@idl_resonname", SqlDbType.VarChar).Value = comboBox2.Text;
                com.Parameters.Add("@pro_date", SqlDbType.DateTime).Value = PD_Date.Value.ToString("dd/MM/yyyy h:mm tt");



                // Execute the query
                com.ExecuteNonQuery();
                con.Close();
                idl = true;
                MessageBox.Show("Details Saved Successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                dateTimePicker4.Value = DateTime.Now;
                dateTimePicker3.Value = DateTime.Now;

            }
            catch (Exception Ex)
            {
                MessageBox.Show(Ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }


            display2();
            clear2();


        }

        private void display2()
        {
           // DataTable dis = dbFunctions.getTable("Select idl_id as [ID],idl_shift as [Shft],format(idl_fromtime,'dd-mm-yyyyy') as [Date], idl_resonname as [Rejection Name],idl_fromtime as [From Time],idl_totime as [To Time] from Production_idl_resons left outer join Production_Details on PD_Route_Card_ID=idl_rcard where idl_rcard='" + dbFunctions.Route_Card_ID + "' AND  idl_status='A'");
            DataTable dis = dbFunctions.getTable(@"
                        SELECT
                           idl_id as [ID], idl_shift as [Shft], format(pro_date, 'dd-MM-yyyy') as [Date], idl_resonname as [Rejection Name], idl_fromtime as [From Time],
                        idl_totime as [To Time]
                        FROM
                            Production_idl_resons PR
                        
                        WHERE
                            idl_rcard ='" + dbFunctions.Route_Card_ID + @"'
                            AND idl_status = 'A' order by pro_date asc ");
            dataGridView4.DataSource = dis;
            dataGridView4.Columns["ID"].Visible = false;
        }

        private void clear2()
        {
            ID2 = "0";
        }
        public string as1 = "";
        private void Button14_Click(object sender, EventArgs e)
        {
            DataTable a = dbFunctions.getTable("select * from Production_idl_resons where idl_id='" + dataGridView4.SelectedRows[0].Cells[0].Value.ToString() + "'");
            as1 = a.Rows[0]["idl_id"].ToString();
            comboBox2.Text = a.Rows[0]["idl_resonname"].ToString();
            dateTimePicker3.Text = a.Rows[0]["idl_fromtime"].ToString();
            dateTimePicker4.Text = a.Rows[0]["idl_totime"].ToString();

            button16.Text = "&Update";
            ID2 = dataGridView4.SelectedRows[0].Cells[0].Value.ToString();
        }

        private void Button13_Click(object sender, EventArgs e)
        {
            if (dataGridView4.SelectedRows.Count > 0)
            {
                DialogResult result = MessageBox.Show("Are You Sure Want to Delete Press YES", "Message", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                if (result == DialogResult.Yes)
                {
                    DataTable dt = dbFunctions.getTable("update Production_idl_resons set idl_status='D' where idl_id='" + dataGridView4.SelectedRows[0].Cells[0].Value.ToString() + "'");
                    MessageBox.Show("Deleted Successfully", "Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    display2();
                    //clear1();

                }
            }
            else
            {
                MessageBox.Show("Please Select Row", "Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Button17_Click(object sender, EventArgs e)
        {
            panel14.Visible = false;
        }

        private void Button15_Click(object sender, EventArgs e)
        {
            panel14.Visible = true;
        }

        private void Button19_Click(object sender, EventArgs e)
        {
            LarchERP.Master.RejectionMethod new1 = new LarchERP.Master.RejectionMethod();
            new1.Show();
        }

        private void Button18_Click(object sender, EventArgs e)
        {
            try
            {
                DataTable dt = dbFunctions.getTable("Pr_Rej_CheckPointRefresh2");
                comboBox2.DataSource = dt;
                comboBox2.DisplayMember = "Rej_vDescription";
                comboBox2.ValueMember = "Rej_iid";
                comboBox2.SelectedIndex = 0;

            }
            catch
            {
            }
        }

        private void Panel6_Paint(object sender, PaintEventArgs e)
        {

        }

        private void Button6_Click(object sender, EventArgs e)
        {

            Edit1();
            button9.Text = "&Update";
            ID1 = dataGridView3.SelectedRows[0].Cells[0].Value.ToString();
        }
        private void Edit1()
        {

            DataTable a = dbFunctions.getTable("select * from Production_Rejection where prej_id='" + dataGridView3.SelectedRows[0].Cells[0].Value.ToString() + "'");
            as1 = a.Rows[0]["prej_id"].ToString();
            Rejection.Text = a.Rows[0]["prej_name"].ToString();
            textBox2.Text = a.Rows[0]["prej_qty"].ToString();


        }

        private void Button5_Click(object sender, EventArgs e)
        {
            if (dataGridView3.SelectedRows.Count > 0)
            {
                DialogResult result = MessageBox.Show("Are You Sure Want to Delete Press YES", "Message", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                if (result == DialogResult.Yes)
                {
                    DataTable dt = dbFunctions.getTable("update Production_Rejection set pjrej_status='D'   where prej_id='" + dataGridView3.SelectedRows[0].Cells[0].Value.ToString() + "'");
                    MessageBox.Show("Deleted Successfully", "Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    display1();
                    clear1();

                }
            }
            else
            {
                MessageBox.Show("Please Select Row", "Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Panel5_Paint(object sender, PaintEventArgs e)
        {

        }

        private void Button20_Click(object sender, EventArgs e)
        {
            // Checkvalidaction();
            int a = 0; // Default value if input is empty or invalid
            if (!string.IsNullOrWhiteSpace(Production_time.Text))
            {
                int.TryParse(Production_time.Text, out a);
            }
            int Count = Convert.ToInt32(txtCount.Text);
            int qty = Convert.ToInt32(pr_nQty.Text);

            int counttotal = (Count * qty);

            int total = ( counttotal);

            // int okqty = int.Parse(dataGridView1.SelectedRows[0].Cells["OK QTY"].Value.ToString());

            int okqty = 0;
            DataTable A1 = dbFunctions.getTable("SELECT SUM(PD_OK_Qty) AS [QTY] FROM Production_Details WHERE  PD_Route_Card_ID='" + txtRCNo.Text + "'");
            if (A1.Rows.Count > 0)
            {
                
                okqty = Convert.ToInt32(A1.Rows[0]["QTY"]);
            }

            if (okqty < total)
            {
                MessageBox.Show("OK QTY IS MORE THAN YOUR PRINT QTY", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;


            }
            else 
            {





                for (int i = 0; i < int.Parse(txtCount.Text.ToString()); i++)
                {

                    string sqlText = "pr_Fetch_PROD_Top_Barcode";
                    DataTable dtLabelDetails = dbFunctions.getTable(sqlText);
                    if ((dtLabelDetails.Rows.Count > 0))
                    {
                        LabelBarCodeID = dtLabelDetails.Rows[0]["PROD_vBarcodeId"].ToString();
                    }
                    LabelBarCodeID = NextCode(LabelBarCodeID);

                    SqlConnection con = new SqlConnection(dbFunctions.connectionstring);
                    try
                    {
                        con.Open();
                        SqlCommand com = new SqlCommand();
                        com.Connection = con;
                        com.CommandType = CommandType.StoredProcedure;
                        com.CommandText = "pr_InsertPROD_PrintedDetails";
                        com.Parameters.Add("@PROD_vBarcodeId", SqlDbType.VarChar).Value = LabelBarCodeID.ToString();
                        com.Parameters.Add("@PROD_iItemId", SqlDbType.VarChar).Value = txtPartName.Text.ToString();
                        com.Parameters.Add("@PROD_vLotNo", SqlDbType.VarChar).Value = txtPartNo.Text.ToString();
                        com.Parameters.Add("@PROD_nQty", SqlDbType.VarChar).Value = pr_nQty.Text.ToString();

                        com.Parameters.Add("@PROD_vShift", SqlDbType.VarChar).Value = txtModel.Text.ToString();
                        com.Parameters.Add("@PROD_Rej_Qty", SqlDbType.VarChar).Value = txtRCNo.Text.ToString();   // ROUTE CARD NUMBER
                        com.Parameters.Add("@PROD_Sheet_Thickness", SqlDbType.VarChar).Value = txtStartDate.Text.ToString();
                        com.Parameters.Add("@PROD_Sheet_Length", SqlDbType.VarChar).Value = txtxplanQty.Text.ToString();
                        com.Parameters.Add("@PROD_Shift", SqlDbType.VarChar).Value = Shift.Text.ToString();
                        com.Parameters.Add("@PROD_date", SqlDbType.VarChar).Value = PD_Date.Text.ToString();
                        com.Parameters.Add("@prod_produqty", SqlDbType.VarChar).Value = label28.Text.ToString();

                        com.ExecuteNonQuery();
                        com.Connection.Close();


                        string text = System.IO.File.ReadAllText(@"" + dbFunctions.FMB);

                        string ReplaceText1 = text.Replace("@Partname@", txtModel.Text.ToString());
                        string ReplaceText2 = ReplaceText1.Replace("@model@", txtPartName.Text.ToString());
                        string ReplaceText3 = ReplaceText2.Replace("@PartNo@", txtPartNo.Text.ToString());
                        //string ReplaceText4 = ReplaceText3.Replace("@Invoice No@", DateTime.Now.ToString("ddMMyy") + dbFunctions.ntnShift);
                        string ReplaceText4 = ReplaceText3.Replace("@Quantity@", pr_nQty.Text.ToString());
                        //string ReplaceText6 = ReplaceText5.Replace("@ReceivedDate@", txtModel.Value.ToString("dd/MM/yyyy"));
                        //string ReplaceText7 = ReplaceText6.Replace("@Exp. Date@", cmb_dExpieryDate.Value.ToString("dd/MM/yyyy"));
                        string ReplaceText5 = ReplaceText4.Replace("@barcode@", LabelBarCodeID.ToString());
                        string ReplaceText6 = ReplaceText5.Replace("@Shift@", Shift.Text.ToString());
                        string ReplaceText7 = ReplaceText6.Replace("@PD_Date@", PD_Date.Text.ToString()); 
                        string ReplaceText8 = ReplaceText7.Replace("@R.no@", dbFunctions.Route_Card_ID); 
                        //string ReplaceText9 = ReplaceText8.Replace("@Date & Time@", DateTime.Now.ToString("dd/MM/yy hh:mm:ss tt"));
                        //string ReplaceText10 = ReplaceText9.Replace("@Manf. Date@", fmb_MfgDate.Value.ToString("dd/MM/yyyy"));
                        //string ReplaceText11 = ReplaceText10.Replace("@barcode@", LabelBarCodeID.ToString());
                        //string ReplaceText12 = ReplaceText11.Replace("@Shift@", cbShift.Text.ToString());
                        //string ReplaceText13 = ReplaceText12.Replace("@Thick@", cmb_Sheet_Thickness.Text.ToString());
                        //string ReplaceText14 = ReplaceText13.Replace("@Length@", cmb_Sheet_Length.Text.ToString());
                        //string ReplaceText15 = ReplaceText14.Replace("@SuLot@", cmb_Supplier_Lot.Text.ToString());
                        //string ReplaceText16 = ReplaceText15.Replace("@Timing@", cmb_Batch_Timing.Text.ToString());
                        //string ReplaceText17 = ReplaceText16.Replace("@PartName@", txtDescription2.Text.ToString());

                        //string ReplaceText10 = ReplaceText9.Replace("@Supplier@", dataGridView1.Rows[i].Cells["Heat Code"].Value.ToString());

                        RawPrinterHelper.SendStringToPrinter(dbFunctions.Printer_Name, ReplaceText8);
                    }
                    catch (Exception Ex)
                    {
                        dbFunctions.Logs(Ex.Message, dbFunctions.username);
                        MessageBox.Show(Ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void Checkvalidaction()
        {
            int a = Convert.ToInt32(Production_time.Text);
            int Count = Convert.ToInt32(txtCount.Text);
            int qty = Convert.ToInt32(pr_nQty.Text);

            int counttotal = (Count * qty);

            int total = (a + counttotal);

            // int okqty = int.Parse(dataGridView1.SelectedRows[0].Cells["OK QTY"].Value.ToString());

            int okqty = 0;
            DataTable A1 = dbFunctions.getTable("SELECT SUM(PD_OK_Qty) AS [QTY] FROM Production_Details WHERE  PD_Route_Card_ID='"+ txtRCNo.Text+"' ");
            if (A1.Rows.Count > 0)
            {
                //okqty = A1.Rows[0]["QTY"].ToString();
                okqty = Convert.ToInt32(A1.Rows[0]["QTY"]);
            }            

            if (okqty < total)
            {
                MessageBox.Show("OK QTY IS MORE THAN YOUR PRINT QTY", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;


            }

          

        }

        private string NextCode(string LabelBarCodeID)
        {
            int barN0 = int.Parse(LabelBarCodeID.Substring(6));
            string barAlfa = LabelBarCodeID.Substring(3, 3);
            string alfabets = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
            barN0 = (barN0 + 1);
            char[] alfa = barAlfa.ToCharArray();
            if ((barN0 == 10000))
            {
                barN0 = 0;
                if ((alfa[2] == 'Z'))
                {
                    alfa[2] = 'A';
                    if ((alfa[1] == 'Z'))
                    {
                        alfa[1] = 'A';
                        if ((alfa[0] == 'Z'))
                        {
                            alfa[0] = 'A';
                        }
                        else
                        {
                            alfa[0] = Convert.ToChar(alfabets.Substring(alfabets.IndexOf(alfa[0].ToString()) + 1, 1));
                        }
                    }
                    else
                    {
                        alfa[1] = Convert.ToChar(alfabets.Substring(alfabets.IndexOf(alfa[1].ToString()) + 1, 1));
                    }
                }
                else
                {
                    alfa[2] = Convert.ToChar(alfabets.Substring(alfabets.IndexOf(alfa[2].ToString()) + 1, 1));
                }

            }

            return "SMF" + (alfa[0].ToString() + alfa[1].ToString() + alfa[2].ToString() + barN0.ToString("0000"));

        }

        private void textBox6_TextChanged(object sender, EventArgs e)
        {
            textBox4.Enabled = true;
            textBox5.Enabled = true;
            if (!isPopulatingFromGrid)
                cal();
        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {
            if (!isPopulatingFromGrid)
                cal();
        }

        private void cal()
        {
            int value4 = 0;
            int value6 = 0;
            int value5 = 0;
            int.TryParse(textBox4.Text, out value4);
            int.TryParse(textBox6.Text, out value6);
            int.TryParse(textBox5.Text, out value5);

            textBox1.Text = (value4 * value6).ToString();
            PD_Reject_Qty.Text = value5.ToString();
        }

        private void textBox5_TextChanged(object sender, EventArgs e)
        {
            if (isPopulatingFromGrid)
                return;

            int value5 = 0;
            int.TryParse(textBox5.Text, out value5);
            PD_Reject_Qty.Text = value5.ToString();
        }

        private void label21_Click(object sender, EventArgs e)
        {

        }

        private void txtPartName_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtPartNo_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtModel_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label64_Click(object sender, EventArgs e)
        {

        }

        private void panel14_Paint(object sender, PaintEventArgs e)
        {

        }

        private void textBox7_KeyDown(object sender, KeyEventArgs e)
        {

        }

        private void textBox7_KeyPress(object sender, KeyPressEventArgs e)
        {
           
        }

        private void textBox7_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                try
                {
                    DataTable dt = dbFunctions.getTable("select * from Rejection_Method_Master where Rej_cStatus = 'A' and Rej_Type='Rejection' and  Rej_Code=  '" + textBox7.Text + "' ");
                    if (dt.Rows.Count > 0)
                    {
                        Rejection.SelectedValue = int.Parse(dt.Rows[0]["Rej_iid"].ToString());
                    }


                }
                catch
                {
                    MessageBox.Show("Code Doesn't Exist", "Error", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);



                }
            }

        }

        private void textBox8_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                try
                {
                    DataTable dt = dbFunctions.getTable("select * from Rejection_Method_Master where Rej_cStatus = 'A' and Rej_Type='idle' and  Rej_Code=  '" + textBox8.Text + "' ");
                    if (dt.Rows.Count > 0)
                    {
                        comboBox2.SelectedValue = int.Parse(dt.Rows[0]["Rej_iid"].ToString());
                    }


                }
                catch
                {
                    MessageBox.Show("Code Doesn't Exist", "Error", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);



                }
            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void button8_Click(object sender, EventArgs e)
        {
            Cursor.Current = Cursors.WaitCursor;
            dbFunctions.ExportExcel(dataGridView1);
            Cursor.Current = Cursors.Default;
        }
    }
}
