using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using Maintanence_Printing_Tool;
using System.IO;
namespace CRM_App.Quality
{
    public partial class Melting_QC_Approval : Form
    {
        private Panel pnlHeader;
        private Panel pnlEntryContainer;
        private Panel pnlGrid;
        private TableLayoutPanel tlpLeftFields;
        private TableLayoutPanel tlpRight;

        public Melting_QC_Approval()
        {
            InitializeComponent();
            SetupResponsiveLayout();
        }
        public bool isLoading = true;
        private void Melting_QC_Approval_Load(object sender, EventArgs e)
        {
            isLoading = true;
            getmachine();
            getMeltno();
            isLoading = false;
            UpdateResponsiveLayout();
        }
        private void getMeltno()
        {
            DataTable dt = dbFunctions.getTable("Pr_get_QC_MeltingId");
            comboBox2.DataSource = dt;
            comboBox2.DisplayMember = "Melt_GNo";
            comboBox2.ValueMember = "Melt_GNo";
            comboBox2.SelectedIndex = -1;
        }
        private void getmachine()
        {
            DataTable dt = dbFunctions.getTable("Pr_get_MachineNo");
            Machine.DataSource = dt;
            Machine.DisplayMember = "Name";
            Machine.ValueMember = "id";
            Machine.SelectedIndex = -1;
        }
        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (isLoading || comboBox2.SelectedIndex == -1)
                return;

            DataTable db = dbFunctions.getTable(
     "select * from Melting_logs where Melt_GNo='" + comboBox2.Text + "'"
 );

            if (db.Rows.Count > 0)
            {
                DataRow row = db.Rows[0];
                ID = row["id"].ToString();
                Machine.SelectedValue = row["Machine"].ToString();
                Furnace_No.Text = row["Furnace_No"].ToString();
                Date.Value = Convert.ToDateTime(row["Date"]);
                Shift.Text = row["Shift"].ToString();
                Melt_No.Text = row["Melt_No"].ToString();
                Alloy_Grade.Text = row["Alloy_Grade"].ToString();
                Heat_No.Text = row["Heat_No"].ToString();

                MF_Set_Temp_C.Text = row["MF_Set_Temp_C"].ToString();

                Melt_Time_Start.Value = DateTime.Today.Add(
                    (TimeSpan)row["Melt_Time_Start"]
                );

                Melt_Time_End.Value = DateTime.Today.Add(
                    (TimeSpan)row["Melt_Time_End"]
                );

                Metal_Mixing_Input_Ingots.Text = row["Metal_Mixing_Input_Ingots"].ToString();
                Metal_Mixing_Input_Runner.Text = row["Metal_Mixing_Input_Runner"].ToString();

                Metal_Mixing_Input_Overflows_Chill_Vents.Text =
                    row["Metal_Mixing_Input_Overflows_Chill_Vents"].ToString();

                Metal_Mixing_Input_Rejection.Text =
                    row["Metal_Mixing_Input_Rejection"].ToString();

                Metal_Temperature_C.Text = row["Metal_Temperature_C"].ToString();

                GR271_Coverall_Qty_Grams.Text =
                    row["GR271_Coverall_Qty_Grams"].ToString();

                Waiting_Time_Min.Text = row["Waiting_Time_Min"].ToString();

                Degassing_Gas_Pressure_Kg.Text =
                    row["Degassing_Gas_Pressure_Kg"].ToString();

                Degassing_Duration_Min.Text =
                    row["Degassing_Duration_Min"].ToString();

                Test_Piece_Result.Text = row["Test_Piece_Result"].ToString();

                Transfer_Temp_C.Text = row["Transfer_Temp_C"].ToString();

                Done_By.Text = row["Done_By"].ToString();
                Verified_By.Text = row["Verified_By"].ToString();

               // Meltingno.Text = row["Melt_GNo"].ToString();
            }
        }

        private void SetupResponsiveLayout()
        {
            this.SuspendLayout();
            panel6.SuspendLayout();
            panel11.SuspendLayout();
            panel5.SuspendLayout();
            panel1.SuspendLayout();

            // 1. Header Bar
            pnlHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 40,
                BackColor = SystemColors.ButtonFace,
                Padding = new Padding(6, 3, 6, 3)
            };

            TableLayoutPanel tlpHeader = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                Margin = new Padding(0)
            };
            tlpHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpHeader.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            tlpHeader.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            FlowLayoutPanel flpHeaderLeft = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                WrapContents = false,
                FlowDirection = FlowDirection.LeftToRight,
                Margin = new Padding(0),
                Padding = new Padding(0, 2, 0, 0)
            };

            panel7.Margin = new Padding(2, 7, 4, 0);
            label5.Margin = new Padding(0, 2, 18, 0);
            label12.Margin = new Padding(0, 3, 4, 0);
            Transfer_Temp_C.Width = 140;
            Transfer_Temp_C.Margin = new Padding(0, 1, 0, 0);

            flpHeaderLeft.Controls.Add(panel7);
            flpHeaderLeft.Controls.Add(label5);
            flpHeaderLeft.Controls.Add(label12);
            flpHeaderLeft.Controls.Add(Transfer_Temp_C);

            FlowLayoutPanel flpHeaderRight = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoSize = true,
                WrapContents = false,
                FlowDirection = FlowDirection.LeftToRight,
                Margin = new Padding(0),
                Padding = new Padding(0, 1, 0, 0)
            };

            label6.Margin = new Padding(0, 4, 12, 0);
            button8.Margin = new Padding(0, 0, 6, 0);
            button10.Margin = new Padding(0);

            flpHeaderRight.Controls.Add(label6);
            flpHeaderRight.Controls.Add(button8);
            flpHeaderRight.Controls.Add(button10);

            tlpHeader.Controls.Add(flpHeaderLeft, 0, 0);
            tlpHeader.Controls.Add(flpHeaderRight, 1, 0);

            panel8.Controls.Clear();
            panel8.Dock = DockStyle.Bottom;
            panel8.Height = 2;

            pnlHeader.Controls.Add(tlpHeader);
            pnlHeader.Controls.Add(panel8);
            tlpHeader.BringToFront();

            // 2. Left Entry Panel (panel11)
            panel11.Controls.Clear();
            panel11.Padding = new Padding(6);

            tlpLeftFields = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                ColumnCount = 4,
                RowCount = 5,
                Margin = new Padding(0)
            };
            tlpLeftFields.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            tlpLeftFields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpLeftFields.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            tlpLeftFields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            for (int r = 0; r < 5; r++)
                tlpLeftFields.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            Control machineLbl = WrapRequiredLabel(label64, label1);
            Control furnaceLbl = WrapRequiredLabel(label65, label3);

            AddGridControl(tlpLeftFields, label42, 0, 0, isLabel: true);
            AddGridControl(tlpLeftFields, comboBox2, 1, 0, isLabel: false);
            AddGridControl(tlpLeftFields, label2, 2, 0, isLabel: true);
            AddGridControl(tlpLeftFields, Alloy_Grade, 3, 0, isLabel: false);

            AddGridControl(tlpLeftFields, machineLbl, 0, 1, isLabel: true);
            AddGridControl(tlpLeftFields, Machine, 1, 1, isLabel: false);
            AddGridControl(tlpLeftFields, label4, 2, 1, isLabel: true);
            AddGridControl(tlpLeftFields, Heat_No, 3, 1, isLabel: false);

            AddGridControl(tlpLeftFields, furnaceLbl, 0, 2, isLabel: true);
            AddGridControl(tlpLeftFields, Furnace_No, 1, 2, isLabel: false);
            AddGridControl(tlpLeftFields, label15, 2, 2, isLabel: true);
            AddGridControl(tlpLeftFields, MF_Set_Temp_C, 3, 2, isLabel: false);

            AddGridControl(tlpLeftFields, label8, 0, 3, isLabel: true);
            AddGridControl(tlpLeftFields, Melt_No, 1, 3, isLabel: false);
            AddGridControl(tlpLeftFields, label30, 2, 3, isLabel: true);
            AddGridControl(tlpLeftFields, Metal_Temperature_C, 3, 3, isLabel: false);

            AddGridControl(tlpLeftFields, label37, 2, 4, isLabel: true);
            AddGridControl(tlpLeftFields, GR271_Coverall_Qty_Grams, 3, 4, isLabel: false);

            // Metal Mixing Input section
            label35.Dock = DockStyle.Top;
            label35.TextAlign = ContentAlignment.MiddleCenter;
            label35.AutoSize = false;
            label35.Height = 26;

            panel1.Controls.Clear();
            panel1.Dock = DockStyle.Top;
            panel1.AutoSize = true;
            panel1.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            panel1.Padding = new Padding(6, 4, 6, 6);

            TableLayoutPanel tlpMixing = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                ColumnCount = 4,
                RowCount = 3
            };
            for (int c = 0; c < 4; c++)
                tlpMixing.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            for (int r = 0; r < 3; r++)
                tlpMixing.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            label46.Anchor = AnchorStyles.None;
            label47.Anchor = AnchorStyles.None;
            tlpMixing.Controls.Add(label46, 0, 0);
            tlpMixing.Controls.Add(label47, 1, 0);
            tlpMixing.SetColumnSpan(label47, 3);

            Control[] mixLabels = { label9, label13, label11, label14 };
            Control[] mixInputs =
            {
                Metal_Mixing_Input_Ingots,
                Metal_Mixing_Input_Runner,
                Metal_Mixing_Input_Overflows_Chill_Vents,
                Metal_Mixing_Input_Rejection
            };
            for (int c = 0; c < 4; c++)
            {
                mixLabels[c].Anchor = AnchorStyles.None;
                mixLabels[c].Margin = new Padding(2, 2, 2, 2);
                tlpMixing.Controls.Add(mixLabels[c], c, 1);

                mixInputs[c].Dock = DockStyle.Fill;
                mixInputs[c].Margin = new Padding(6, 2, 6, 2);
                tlpMixing.Controls.Add(mixInputs[c], c, 2);
            }
            panel1.Controls.Add(tlpMixing);

            panel11.Controls.Add(panel1);
            panel11.Controls.Add(label35);
            panel11.Controls.Add(tlpLeftFields);
            panel1.BringToFront();

            // 3. Right Entry Panel (panel5)
            panel5.Controls.Clear();
            panel5.Padding = new Padding(6);

            tlpRight = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                ColumnCount = 4,
                RowCount = 7
            };
            tlpRight.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            tlpRight.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpRight.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            tlpRight.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            for (int r = 0; r < 7; r++)
                tlpRight.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            // Row 0: Start & End time
            AddGridControl(tlpRight, label48, 0, 0, isLabel: true);
            AddGridControl(tlpRight, Melt_Time_Start, 1, 0, isLabel: false);
            AddGridControl(tlpRight, label7, 2, 0, isLabel: true);
            AddGridControl(tlpRight, Melt_Time_End, 3, 0, isLabel: false);

            // Row 1: Shift & Date
            AddGridControl(tlpRight, label16, 0, 1, isLabel: true);
            AddGridControl(tlpRight, Shift, 1, 1, isLabel: false);
            AddGridControl(tlpRight, label10, 2, 1, isLabel: true);
            AddGridControl(tlpRight, Date, 3, 1, isLabel: false);

            // Row 2: Verified By & Done By
            AddGridControl(tlpRight, label36, 0, 2, isLabel: true);
            AddGridControl(tlpRight, Verified_By, 1, 2, isLabel: false);
            AddGridControl(tlpRight, label39, 2, 2, isLabel: true);
            AddGridControl(tlpRight, Done_By, 3, 2, isLabel: false);

            // Row 3: Waiting Time & Test Piece R
            AddGridControl(tlpRight, label38, 0, 3, isLabel: true);
            AddGridControl(tlpRight, Waiting_Time_Min, 1, 3, isLabel: false);
            AddGridControl(tlpRight, label45, 2, 3, isLabel: true);
            AddGridControl(tlpRight, Test_Piece_Result, 3, 3, isLabel: false);

            // Row 4: Degassing Gas Pressure & Duration
            FlowLayoutPanel flpDegassingLbl = new FlowLayoutPanel
            {
                AutoSize = true,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                Margin = new Padding(2, 2, 4, 2)
            };
            label40.Margin = new Padding(0);
            label43.Margin = new Padding(0);
            flpDegassingLbl.Controls.Add(label40);
            flpDegassingLbl.Controls.Add(label43);

            AddGridControl(tlpRight, flpDegassingLbl, 0, 4, isLabel: true);
            AddGridControl(tlpRight, Degassing_Gas_Pressure_Kg, 1, 4, isLabel: false);
            AddGridControl(tlpRight, label44, 2, 4, isLabel: true);
            AddGridControl(tlpRight, Degassing_Duration_Min, 3, 4, isLabel: false);

            // Row 5: Spectro Test Report upload fields
            AddGridControl(tlpRight, label17, 0, 5, isLabel: true);

            TableLayoutPanel tlpReport = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                ColumnCount = 3,
                RowCount = 1,
                Margin = new Padding(2, 3, 6, 3)
            };
            tlpReport.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65F));
            tlpReport.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            tlpReport.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35F));
            tlpReport.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            Podc_Description.Dock = DockStyle.Fill;
            Podc_Description.Margin = new Padding(0, 2, 6, 2);

            button12.Anchor = AnchorStyles.Left;
            button12.AutoSize = true;
            button12.Margin = new Padding(0, 0, 6, 0);

            Podc_FileName.AutoSize = false;
            Podc_FileName.AutoEllipsis = true;
            Podc_FileName.Dock = DockStyle.Fill;
            Podc_FileName.TextAlign = ContentAlignment.MiddleLeft;
            Podc_FileName.Margin = new Padding(0, 2, 0, 2);

            tlpReport.Controls.Add(Podc_Description, 0, 0);
            tlpReport.Controls.Add(button12, 1, 0);
            tlpReport.Controls.Add(Podc_FileName, 2, 0);

            tlpRight.Controls.Add(tlpReport, 1, 5);
            tlpRight.SetColumnSpan(tlpReport, 3);

            // Row 6: Upload, Approve & Reject buttons
            FlowLayoutPanel flpButtons = new FlowLayoutPanel
            {
                AutoSize = true,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                Anchor = AnchorStyles.Right,
                Margin = new Padding(0, 6, 0, 2)
            };
            button11.Anchor = AnchorStyles.None;
            button11.AutoSize = true;
            button11.Margin = new Padding(0, 0, 10, 0);
            btnsave.Margin = new Padding(0, 0, 10, 0);
            button3.Margin = new Padding(0);
            flpButtons.Controls.Add(button11);
            flpButtons.Controls.Add(btnsave);
            flpButtons.Controls.Add(button3);

            tlpRight.Controls.Add(flpButtons, 0, 6);
            tlpRight.SetColumnSpan(flpButtons, 4);

            panel5.Controls.Add(tlpRight);

            // 4. Entry Container (holds panel11 + panel5 responsively)
            pnlEntryContainer = new Panel
            {
                Dock = DockStyle.Top,
                AutoScroll = true,
                BackColor = SystemColors.ButtonFace,
                Padding = new Padding(4)
            };
            pnlEntryContainer.Controls.Add(panel11);
            pnlEntryContainer.Controls.Add(panel5);

            // 5. Grid Section
            pnlGrid = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = SystemColors.ButtonFace,
                Padding = new Padding(3, 2, 3, 3)
            };
            label18.Dock = DockStyle.Top;
            label18.AutoSize = false;
            label18.Height = 26;
            label18.TextAlign = ContentAlignment.MiddleCenter;

            dataGridView1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridView1.Dock = DockStyle.Fill;

            pnlGrid.Controls.Add(dataGridView1);
            pnlGrid.Controls.Add(label18);
            dataGridView1.BringToFront();

            // Rebuild panel6 hierarchy preserving hidden legacy controls
            panel6.Controls.Remove(panel11);
            panel6.Controls.Remove(panel5);
            panel6.Controls.Remove(dataGridView1);
            panel6.Controls.Remove(label18);
            panel6.Controls.Remove(Transfer_Temp_C);
            panel6.Controls.Remove(label12);
            panel6.Controls.Remove(button10);
            panel6.Controls.Remove(button8);
            panel6.Controls.Remove(panel7);
            panel6.Controls.Remove(label5);
            panel6.Controls.Remove(panel8);
            panel6.Controls.Remove(label6);

            panel6.Controls.Add(pnlGrid);
            panel6.Controls.Add(pnlEntryContainer);
            panel6.Controls.Add(pnlHeader);
            pnlHeader.SendToBack();
            pnlGrid.BringToFront();

            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel5.ResumeLayout(false);
            panel5.PerformLayout();
            panel11.ResumeLayout(false);
            panel11.PerformLayout();
            panel6.ResumeLayout(false);
            panel6.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

            this.SizeChanged += (s, e) => UpdateResponsiveLayout();
            UpdateResponsiveLayout();
        }

        private static Control WrapRequiredLabel(Label starLabel, Label textLabel)
        {
            FlowLayoutPanel flp = new FlowLayoutPanel
            {
                AutoSize = true,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                Margin = new Padding(0)
            };
            starLabel.Margin = new Padding(0, 0, 2, 0);
            textLabel.Margin = new Padding(0, 3, 0, 0);
            flp.Controls.Add(starLabel);
            flp.Controls.Add(textLabel);
            return flp;
        }

        private static void AddGridControl(TableLayoutPanel tlp, Control ctrl, int col, int row, bool isLabel)
        {
            if (isLabel)
            {
                ctrl.Anchor = AnchorStyles.Right;
                ctrl.Margin = new Padding(4, 4, 4, 4);
            }
            else
            {
                ctrl.Dock = DockStyle.Fill;
                ctrl.Margin = new Padding(2, 3, 6, 3);
            }
            tlp.Controls.Add(ctrl, col, row);
        }

        private void UpdateResponsiveLayout()
        {
            if (pnlEntryContainer == null || panel11 == null || panel5 == null || tlpLeftFields == null || tlpRight == null)
                return;

            float dpiScale = 1f;
            using (Graphics g = this.CreateGraphics())
            {
                dpiScale = g.DpiX / 96f;
            }

            int availW = Math.Max(300, panel6.ClientSize.Width - 12);
            int leftH = tlpLeftFields.PreferredSize.Height + label35.Height + panel1.PreferredSize.Height + panel11.Padding.Vertical + 4;
            int rightH = tlpRight.PreferredSize.Height + panel5.Padding.Vertical + 4;

            int sideBySideMinWidth = (int)(1020 * dpiScale);
            int gap = 8;

            if (availW >= sideBySideMinWidth)
            {
                int leftW = (int)(availW * 0.56);
                int rightW = availW - leftW - gap;
                int rowH = Math.Max(leftH, rightH);

                panel11.Bounds = new Rectangle(4, 4, leftW, rowH);
                panel5.Bounds = new Rectangle(panel11.Right + gap, 4, rightW, rowH);

                int neededH = rowH + 8;
                int maxEntryH = Math.Max(220, (int)(panel6.ClientSize.Height * 0.55));
                pnlEntryContainer.Height = Math.Min(neededH, maxEntryH);
            }
            else
            {
                int stackedW = availW - SystemInformation.VerticalScrollBarWidth - 6;
                panel11.Bounds = new Rectangle(4, 4, stackedW, leftH);
                panel5.Bounds = new Rectangle(4, panel11.Bottom + gap, stackedW, rightH);

                int neededH = panel5.Bottom + 8;
                int maxEntryH = Math.Max(220, (int)(panel6.ClientSize.Height * 0.52));
                pnlEntryContainer.Height = Math.Min(neededH, maxEntryH);
            }
        }

        private void button12_Click(object sender, EventArgs e)
        {
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                Podc_FileName.Text = openFileDialog1.FileName.ToString();

            }
        }
        public string ID = "";
        private void button11_Click(object sender, EventArgs e)
        {
            if (Podc_Description.Text.Equals(""))
            {
                MessageBox.Show("Document Name Should Not be Empty", "Message", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

           

            string fileName = openFileDialog1.SafeFileName;

            string dist = dbFunctions.Location + comboBox2.Text.Replace('/', '_') + "_" +  "_" + fileName;
            string Loc = comboBox2.Text.Replace('/', '_') + "_" +  "_" + fileName;

            try
            {
                File.Copy(Podc_FileName.Text, dist);
            }
            catch (Exception ex){
                MessageBox.Show(ex.Message, "Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }


            DataTable dd = dbFunctions.getTable("pr_Upload_Melting_Document  " + ID + ",'" + Podc_Description.Text + "','" + Loc + "'");
            MessageBox.Show("Documnet Uploaded Successfully", "Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
            Podc_Description.Text = "";
            Podc_FileName.Text = "--";
           
        }

        private void btnsave_Click(object sender, EventArgs e)
        {
            DataTable dd = dbFunctions.getTable("Update Melting_logs set Approval_Status='Approved', Test_Piece_Result='"+ Test_Piece_Result.Text + "',Status_updatedate = getdate() where id=  " + ID + "");
            MessageBox.Show("Approved Successfully", "Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
            ID = "";
            Display();
            ClearFields();
        }
        private void ClearFields()
        {
            ID = "";

            Machine.SelectedIndex = -1;
            Furnace_No.Clear();
            Date.Value = DateTime.Today;
            Shift.SelectedIndex = -1;
            Melt_No.Clear();
            Alloy_Grade.Clear();
            Heat_No.Clear();

            MF_Set_Temp_C.Clear();

            Melt_Time_Start.Value = DateTime.Today;
            Melt_Time_End.Value = DateTime.Today;

            Metal_Mixing_Input_Ingots.Clear();
            Metal_Mixing_Input_Runner.Clear();
            Metal_Mixing_Input_Overflows_Chill_Vents.Clear();
            Metal_Mixing_Input_Rejection.Clear();

            Metal_Temperature_C.Clear();

            GR271_Coverall_Qty_Grams.Clear();

            Waiting_Time_Min.Clear();

            Degassing_Gas_Pressure_Kg.Clear();
            Degassing_Duration_Min.Clear();

            Test_Piece_Result.Clear();

            Transfer_Temp_C.Clear();

            Done_By.Clear();
            Verified_By.Clear();

            // Meltingno.Clear();
        }
        public void Display()
        {
            DataTable dd = dbFunctions.getTable("  select * from Melting_Logs where Approval_Status in ('Approved','Rejected') and   convert(varchar,Status_updatedate,112)=convert(varchar,getdate(),112)");
            dataGridView1.DataSource = dd;
            dbFunctions.DGVStyle(dataGridView1);
        }
        private void button3_Click(object sender, EventArgs e)
        {
            DataTable dd = dbFunctions.getTable("Update Melting_logs set Approval_Status='Rejected',Status_updatedate = getdate() where id=  " + ID + "");
            MessageBox.Show("Rejected Successfully", "Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
            ID = "";
            Display();
            ClearFields();
        }

        private void button10_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button8_Click(object sender, EventArgs e)
        {
            Cursor.Current = Cursors.WaitCursor;
            dbFunctions.ExportExcel(dataGridView1);
            Cursor.Current = Cursors.Default;
        }
    }
}
