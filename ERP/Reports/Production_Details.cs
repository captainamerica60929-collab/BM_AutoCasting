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
using CRM_App.Crystal;
using Excel = Microsoft.Office.Interop.Excel;

namespace CRM_App.Reports
{
    public partial class Production_Details : Form
    {
        private string selectedRouteCardId = "";
        private string hdrPartNo = "";
        private string hdrPartName = "";
        private string hdrModel = "";
        private string hdrRouteCardNo = "";
        private string hdrStartDate = "";
        private string hdrPlanQty = "";
        private string hdrOperatorName = "";
        private string hdrLumps = "";
        private string hdrMachiningFeedback = "";
        private string hdrProductionStatus = "";
        private string hdrDieChangeOver = "";
        private string hdrTipSize = "";
        private string hdrTipStartDate = "";
        private string hdrTipEndDate = "";
        private string hdrOverallTipUsage = "";

        public Production_Details()
        {
            InitializeComponent();
            button2.Click += (s, e) => { panel1.Visible = false; };
            button8.Click += (s, e) => { dbFunctions.ExportExcel(dataGridView1); };
            dataGridView1.CellDoubleClick += dataGridView1_CellContentDoubleClick;
        }

        private void button10_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnDisplay_Click(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {
            ExportRouteCardToExcel();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            getdata();
        }
        void getdata()
        {
            DataTable dt = dbFunctions.getTable("pr_Production_Details_Report '" + dtpFrom.Value.ToString("yyyyMMdd")  +"','"+todate.Value.ToString("yyyyMMdd") + "'");//  '" + dtpFrom.Value.ToString("yyyyMMdd") + "','" + todate.Value.ToString("yyyyMMdd") + "'");
            dataGridView1.DataSource = dt;
            dbFunctions.DGVStyle(dataGridView1);
            
            //dataGridView1.Columns[0].Visible = true;
            //dataGridView1.Columns[0].Width = 150;
            //txt_Rows.Text = dbFunctions.getRows(dataGridView1);




            txt_Rows.Text = "Total Rows Count :" + (dataGridView1.Rows.Count).ToString();

            //calc();
            //dataGridView1.Refresh();
            

        }

        private void Production_Details_Load(object sender, EventArgs e)
        {
            getdata();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dataGridView1_CellContentDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= dataGridView1.Rows.Count)
                return;

            object idObj = dataGridView1.Rows[e.RowIndex].Cells["ID"].Value;
            if (idObj == null || idObj == DBNull.Value)
                return;

            selectedRouteCardId = idObj.ToString();
            LoadSelectedRouteCardHeader(e.RowIndex, selectedRouteCardId);
            DisplayRouteCardDetails(selectedRouteCardId);
            panel1.Visible = true;
            panel1.BringToFront();
        }

        private void LoadSelectedRouteCardHeader(int rowIndex, string routeCardId)
        {
            DataGridViewRow row = dataGridView1.Rows[rowIndex];
            hdrRouteCardNo = GetGridCellText(row, "Route Card No");
            hdrStartDate = FormatDateCell(row, "Start Date");
            hdrPlanQty = GetGridCellText(row, "Plan Qty");
            hdrModel = GetGridCellText(row, "Model");
            hdrPartNo = GetGridCellText(row, "Part No");
            hdrPartName = GetGridCellText(row, "Part Name");

            hdrOperatorName = "";
            hdrLumps = "";
            hdrMachiningFeedback = "";
            hdrProductionStatus = "";
            hdrDieChangeOver = "";
            hdrTipSize = "";
            hdrTipStartDate = "";
            hdrTipEndDate = "";
            hdrOverallTipUsage = "";

            try
            {
                DataTable req = dbFunctions.getTable("pr_get_Production_Request '" + routeCardId.Replace("'", "''") + "'");
                if (req != null && req.Rows.Count > 0)
                {
                    if (req.Columns.Contains("Pq_vPart_No"))
                        hdrPartNo = Convert.ToString(req.Rows[0]["Pq_vPart_No"]);
                    if (req.Columns.Contains("Pq_vPart_Name"))
                        hdrPartName = Convert.ToString(req.Rows[0]["Pq_vPart_Name"]);
                    if (req.Columns.Contains("Pq_vModel"))
                        hdrModel = Convert.ToString(req.Rows[0]["Pq_vModel"]);
                    if (req.Columns.Contains("Pq_Route_Card_No"))
                        hdrRouteCardNo = Convert.ToString(req.Rows[0]["Pq_Route_Card_No"]);
                    if (req.Columns.Contains("StartDate"))
                        hdrStartDate = Convert.ToString(req.Rows[0]["StartDate"]);
                    if (req.Columns.Contains("Pq_RM_Plan_Qty"))
                        hdrPlanQty = Convert.ToString(req.Rows[0]["Pq_RM_Plan_Qty"]);
                }
            }
            catch { }

            try
            {
                DataTable pd = dbFunctions.getTable(
                    "SELECT TOP 1 * FROM Production_Details WHERE PD_Route_Card_ID = '" + routeCardId.Replace("'", "''") + "' AND PD_Status = 'A' ORDER BY PD_Date DESC, PD_iid DESC");
                if (pd != null && pd.Rows.Count > 0)
                {
                    DataRow r = pd.Rows[0];
                    if (pd.Columns.Contains("PD_EM_name")) hdrOperatorName = Convert.ToString(r["PD_EM_name"]);
                    if (pd.Columns.Contains("pd_lumps")) hdrLumps = Convert.ToString(r["pd_lumps"]);
                    if (pd.Columns.Contains("MachiningFeed")) hdrMachiningFeedback = Convert.ToString(r["MachiningFeed"]);
                    if (pd.Columns.Contains("ProductionStatus")) hdrProductionStatus = Convert.ToString(r["ProductionStatus"]);
                    if (pd.Columns.Contains("DIE_charge")) hdrDieChangeOver = Convert.ToString(r["DIE_charge"]);
                    if (pd.Columns.Contains("Tip_Size")) hdrTipSize = Convert.ToString(r["Tip_Size"]);
                    if (pd.Columns.Contains("StartDate") && r["StartDate"] != DBNull.Value)
                        hdrTipStartDate = Convert.ToDateTime(r["StartDate"]).ToString("dd/MM/yyyy");
                    if (pd.Columns.Contains("EndDate") && r["EndDate"] != DBNull.Value)
                        hdrTipEndDate = Convert.ToDateTime(r["EndDate"]).ToString("dd/MM/yyyy");
                    if (pd.Columns.Contains("TIPUSAGE")) hdrOverallTipUsage = Convert.ToString(r["TIPUSAGE"]);
                }
            }
            catch { }
        }

        private static string GetGridCellText(DataGridViewRow row, string colName)
        {
            if (row.DataGridView != null && row.DataGridView.Columns.Contains(colName))
                return Convert.ToString(row.Cells[colName].Value);
            return "";
        }

        private static string FormatDateCell(DataGridViewRow row, string colName)
        {
            if (row.DataGridView != null && row.DataGridView.Columns.Contains(colName))
            {
                object val = row.Cells[colName].Value;
                if (val != null && val != DBNull.Value)
                {
                    DateTime d;
                    if (DateTime.TryParse(val.ToString(), out d))
                        return d.ToString("dd-MM-yyyy");
                    return val.ToString();
                }
            }
            return "";
        }

        private void DisplayRouteCardDetails(string routeCardId)
        {
            DataTable dt = dbFunctions.getTable("pr_Display_Production_Route_Card '" + routeCardId.Replace("'", "''") + "'");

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

            dataGridView2.DataSource = dt;
            dataGridView2.RowHeadersVisible = false;
            dataGridView2.AllowUserToAddRows = false;
            dataGridView2.ReadOnly = true;
            dataGridView2.SelectionMode = DataGridViewSelectionMode.CellSelect;
            dataGridView2.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView2.EnableHeadersVisualStyles = false;
            dataGridView2.ColumnHeadersVisible = true;
            dataGridView2.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridView2.ColumnHeadersHeight = 60;
            dataGridView2.CellBorderStyle = DataGridViewCellBorderStyle.Single;
            dataGridView2.GridColor = Color.Black;
            dataGridView2.DefaultCellStyle.Font = new Font("Verdana", 9.5f, FontStyle.Regular);

            for (int r = 0; r < dataGridView2.Rows.Count; r++)
            {
                dataGridView2.Rows[r].Height = 25;
                if (string.Equals(Convert.ToString(dataGridView2.Rows[r].Cells[0].Value).Trim(), "Total", StringComparison.OrdinalIgnoreCase))
                {
                    dataGridView2.Rows[r].DefaultCellStyle.Font = new Font("Verdana", 9.5f, FontStyle.Bold);
                }
            }

            if (dataGridView2.Columns.Count >= 13)
            {
                dataGridView2.Columns[0].HeaderText = "Output at";
                dataGridView2.Columns[0].FillWeight = 95;
                dataGridView2.Columns[0].DefaultCellStyle.Font = new Font("Verdana", 9.5f, FontStyle.Bold);
                dataGridView2.Columns[0].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

                dataGridView2.Columns[1].HeaderText = "Produced";
                dataGridView2.Columns[2].HeaderText = "Ok Qty";
                dataGridView2.Columns[3].HeaderText = "Qty";
                dataGridView2.Columns[4].HeaderText = "Code";

                dataGridView2.Columns[5].HeaderText = "Produced";
                dataGridView2.Columns[6].HeaderText = "Ok Qty";
                dataGridView2.Columns[7].HeaderText = "Qty";
                dataGridView2.Columns[8].HeaderText = "Code";

                dataGridView2.Columns[9].HeaderText = "Produced";
                dataGridView2.Columns[10].HeaderText = "Ok Qty";
                dataGridView2.Columns[11].HeaderText = "Qty";
                dataGridView2.Columns[12].HeaderText = "Code";

                dataGridView2.Columns[2].DefaultCellStyle.ForeColor = Color.Green;
                dataGridView2.Columns[3].DefaultCellStyle.ForeColor = Color.Red;
                dataGridView2.Columns[6].DefaultCellStyle.ForeColor = Color.Green;
                dataGridView2.Columns[7].DefaultCellStyle.ForeColor = Color.Red;
                dataGridView2.Columns[10].DefaultCellStyle.ForeColor = Color.Green;
                dataGridView2.Columns[11].DefaultCellStyle.ForeColor = Color.Red;

                for (int c = 1; c < 13; c++)
                {
                    dataGridView2.Columns[c].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                }
            }

            dataGridView2.Paint -= DataGridView2_PaintGroupedHeaders;
            dataGridView2.Paint += DataGridView2_PaintGroupedHeaders;
        }

        private void DataGridView2_PaintGroupedHeaders(object sender, PaintEventArgs e)
        {
            if (dataGridView2.Columns.Count < 13) return;

            Graphics g = e.Graphics;
            using (SolidBrush headerBg = new SolidBrush(Color.White))
            using (Pen borderPen = new Pen(Color.Black, 1f))
            using (Font titleFont = new Font("Verdana", 9.5f, FontStyle.Bold))
            using (Font subTitleFont = new Font("Verdana", 8.5f, FontStyle.Bold))
            using (StringFormat sf = new StringFormat() { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
            {
                Rectangle r0 = dataGridView2.GetCellDisplayRectangle(0, -1, true);
                if (r0.Width > 0 && r0.Height > 0)
                {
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
            Rectangle rStart = dataGridView2.GetCellDisplayRectangle(startCol, -1, true);
            Rectangle rEnd = dataGridView2.GetCellDisplayRectangle(startCol + 3, -1, true);
            if (rStart.Width <= 0 || rEnd.Width <= 0) return;

            int totalW = rEnd.Right - rStart.Left;

            Rectangle rShift = new Rectangle(rStart.Left, rStart.Top, totalW, 20);
            g.FillRectangle(headerBg, rShift);
            g.DrawRectangle(borderPen, rShift);
            g.DrawString(shiftTitle, titleFont, Brushes.Black, rShift, sf);

            Rectangle rProdEnd = dataGridView2.GetCellDisplayRectangle(startCol + 1, -1, true);
            int prodW = rProdEnd.Right - rStart.Left;
            Rectangle rProd = new Rectangle(rStart.Left, rStart.Top + 20, prodW, 20);
            g.FillRectangle(headerBg, rProd);
            g.DrawRectangle(borderPen, rProd);
            g.DrawString("Production", subTitleFont, Brushes.Black, rProd, sf);

            Rectangle rRejStart = dataGridView2.GetCellDisplayRectangle(startCol + 2, -1, true);
            int rejW = rEnd.Right - rRejStart.Left;
            Rectangle rRej = new Rectangle(rRejStart.Left, rStart.Top + 20, rejW, 20);
            g.FillRectangle(headerBg, rRej);
            g.DrawRectangle(borderPen, rRej);
            g.DrawString("Rejection", subTitleFont, Brushes.Black, rRej, sf);

            string[] subHeaders = new string[] { "Produced", "Ok Qty", "Qty", "Code" };
            for (int offset = 0; offset < 4; offset++)
            {
                Rectangle rSub = dataGridView2.GetCellDisplayRectangle(startCol + offset, -1, true);
                if (rSub.Width > 0)
                {
                    Rectangle rCell = new Rectangle(rSub.Left, rSub.Top + 40, rSub.Width, rSub.Height - 40);
                    g.FillRectangle(headerBg, rCell);
                    g.DrawRectangle(borderPen, rCell);
                    g.DrawString(subHeaders[offset], subTitleFont, Brushes.Black, rCell, sf);
                }
            }
        }

        private void ExportRouteCardToExcel()
        {
            if (dataGridView2.Rows.Count == 0 || dataGridView2.Columns.Count < 13)
            {
                MessageBox.Show("No production details available to export.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                Excel._Application app = new Excel.Application();
                Excel._Workbook workbook = app.Workbooks.Add(Type.Missing);
                Excel._Worksheet ws = (Excel._Worksheet)workbook.ActiveSheet;
                ws.Name = "Production Details";

                // Title & Header Block matching Production Details form
                ws.Cells[1, 1] = "Production Details";
                Excel.Range titleRange = ws.Range["A1", "D1"];
                titleRange.Merge();
                titleRange.Font.Bold = true;
                titleRange.Font.Size = 12;

                // Left block: Part No, Part Name, Model
                ws.Cells[2, 1] = "Part No :";
                ws.Cells[2, 2] = hdrPartNo;
                ws.Range["B2", "C2"].Merge();

                ws.Cells[3, 1] = "Part Name :";
                ws.Cells[3, 2] = hdrPartName;
                ws.Range["B3", "C3"].Merge();

                ws.Cells[4, 1] = "Model :";
                ws.Cells[4, 2] = hdrModel;
                ws.Range["B4", "C4"].Merge();

                // Second block: Route Card No, Start Date, Plan Qty
                ws.Cells[2, 4] = "Route Card No :";
                ws.Cells[2, 5] = hdrRouteCardNo;

                ws.Cells[3, 4] = "Start Date :";
                ws.Cells[3, 5] = hdrStartDate;

                ws.Cells[4, 4] = "Plan Qty :";
                ws.Cells[4, 5] = hdrPlanQty;

                // Third block: Doc No, Rev No, Rev Date
                ws.Cells[1, 6] = "Doc No :";
                ws.Cells[1, 7] = "F/PRD/07";
                ws.Cells[2, 6] = "Rev No :";
                ws.Cells[2, 7] = "01";
                ws.Cells[3, 6] = "Rev Date :";
                ws.Cells[3, 7] = "02.01.2016";

                // Fourth block: Operator Name, Lumps, Machining Feedback, Production Status, Die change Over
                ws.Cells[1, 8] = "Operator Name :";
                ws.Cells[2, 8] = hdrOperatorName;
                ws.Cells[1, 9] = "Lumps :";
                ws.Cells[2, 9] = hdrLumps;
                ws.Cells[1, 10] = "Machining Feedback :";
                ws.Cells[2, 10] = hdrMachiningFeedback;
                ws.Range["J1", "K1"].Merge();
                ws.Range["J2", "K2"].Merge();

                ws.Cells[3, 8] = "Production Status :";
                ws.Cells[3, 9] = hdrProductionStatus;
                ws.Range["I3", "K3"].Merge();

                ws.Cells[4, 8] = "Die change Over :";
                ws.Cells[4, 9] = hdrDieChangeOver;
                ws.Range["I4", "K4"].Merge();

                // Fifth block: Plunger Tip Life
                ws.Cells[1, 12] = "Plunger Tip Life";
                ws.Range["L1", "M1"].Merge();
                ws.Range["L1", "M1"].HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter;

                ws.Cells[2, 12] = "Tip Size :";
                ws.Cells[2, 13] = hdrTipSize;
                ws.Cells[3, 12] = "Start Date :";
                ws.Cells[3, 13] = hdrTipStartDate;
                ws.Cells[4, 12] = "End Date :";
                ws.Cells[4, 13] = hdrTipEndDate;
                ws.Cells[5, 12] = "Overall tip usage :";
                ws.Cells[5, 13] = hdrOverallTipUsage;

                Excel.Range hdrLabels = ws.Range["A2", "M5"];
                hdrLabels.Font.Size = 10;
                ws.Range["A2", "A4"].Font.Bold = true;
                ws.Range["D2", "D4"].Font.Bold = true;
                ws.Range["F1", "F3"].Font.Bold = true;
                ws.Range["H1", "J1"].Font.Bold = true;
                ws.Range["H3", "H4"].Font.Bold = true;
                ws.Range["L1", "L5"].Font.Bold = true;
                ws.Range["A1", "M5"].Borders.LineStyle = Excel.XlLineStyle.xlContinuous;

                // 3-Tier Shift Table Headers (Rows 7-9)
                int rTier1 = 7;
                int rTier2 = 8;
                int rTier3 = 9;

                ws.Cells[rTier1, 1] = "";
                ws.Cells[rTier1, 2] = "Shift I";
                ws.Range[ws.Cells[rTier1, 2], ws.Cells[rTier1, 5]].Merge();
                ws.Cells[rTier1, 6] = "Shift II";
                ws.Range[ws.Cells[rTier1, 6], ws.Cells[rTier1, 9]].Merge();
                ws.Cells[rTier1, 10] = "Shift III";
                ws.Range[ws.Cells[rTier1, 10], ws.Cells[rTier1, 13]].Merge();

                ws.Cells[rTier2, 1] = "Time";
                ws.Cells[rTier2, 2] = "Production";
                ws.Range[ws.Cells[rTier2, 2], ws.Cells[rTier2, 3]].Merge();
                ws.Cells[rTier2, 4] = "Rejection";
                ws.Range[ws.Cells[rTier2, 4], ws.Cells[rTier2, 5]].Merge();
                ws.Cells[rTier2, 6] = "Production";
                ws.Range[ws.Cells[rTier2, 6], ws.Cells[rTier2, 7]].Merge();
                ws.Cells[rTier2, 8] = "Rejection";
                ws.Range[ws.Cells[rTier2, 8], ws.Cells[rTier2, 9]].Merge();
                ws.Cells[rTier2, 10] = "Production";
                ws.Range[ws.Cells[rTier2, 10], ws.Cells[rTier2, 11]].Merge();
                ws.Cells[rTier2, 12] = "Rejection";
                ws.Range[ws.Cells[rTier2, 12], ws.Cells[rTier2, 13]].Merge();

                ws.Cells[rTier3, 1] = "Output at";
                string[] subHeaders = new string[] { "Produced", "Ok Qty", "Qty", "Code" };
                for (int s = 0; s < 3; s++)
                {
                    for (int k = 0; k < 4; k++)
                    {
                        ws.Cells[rTier3, 2 + (s * 4) + k] = subHeaders[k];
                    }
                }

                Excel.Range tableHdrRange = ws.Range[ws.Cells[rTier1, 1], ws.Cells[rTier3, 13]];
                tableHdrRange.Font.Bold = true;
                tableHdrRange.HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter;
                tableHdrRange.VerticalAlignment = Excel.XlVAlign.xlVAlignCenter;

                // Data rows + Total row
                int dataStartRow = 10;
                for (int i = 0; i < dataGridView2.Rows.Count; i++)
                {
                    int excelRow = dataStartRow + i;
                    bool isTotalRow = string.Equals(Convert.ToString(dataGridView2.Rows[i].Cells[0].Value).Trim(), "Total", StringComparison.OrdinalIgnoreCase);

                    for (int c = 0; c < 13; c++)
                    {
                        object cellVal = dataGridView2.Rows[i].Cells[c].Value;
                        Excel.Range cell = (Excel.Range)ws.Cells[excelRow, c + 1];
                        cell.Value2 = cellVal == null || cellVal == DBNull.Value ? "" : cellVal.ToString();

                        if (c == 0 || isTotalRow)
                            cell.Font.Bold = true;

                        if (c == 2 || c == 6 || c == 10)
                            cell.Font.Color = ColorTranslator.ToOle(Color.Green);
                        else if (c == 3 || c == 7 || c == 11)
                            cell.Font.Color = ColorTranslator.ToOle(Color.Red);
                    }
                }

                int lastRow = dataStartRow + dataGridView2.Rows.Count - 1;
                Excel.Range fullTable = ws.Range[ws.Cells[rTier1, 1], ws.Cells[lastRow, 13]];
                fullTable.HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter;
                fullTable.VerticalAlignment = Excel.XlVAlign.xlVAlignCenter;
                fullTable.Borders.LineStyle = Excel.XlLineStyle.xlContinuous;

                ws.Columns.AutoFit();
                app.Visible = true;
            }
            catch (Exception ex)
            {
                dbFunctions.Logs(ex.Message, dbFunctions.username);
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button8_Click(object sender, EventArgs e)
        {
            Cursor.Current = Cursors.WaitCursor;
            dbFunctions.ExportExcel(dataGridView1);
            Cursor.Current = Cursors.Default;
        }
    }
}
