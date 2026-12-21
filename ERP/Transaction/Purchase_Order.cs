using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;

using System.Text;
using System.Windows.Forms;
using Maintanence_Printing_Tool;
using System.Data.SqlClient;

namespace CRM_App.Transaction
{
    public partial class Purchase_Order : Form
    {
        int rowid = 0;
        string POD_PO_No;
        public bool isSupplierLoad = false;
        public bool isLoadItem = false;
        public bool isEditingPO = false;
        public int editRowIndex = -1;
        string ErrorMessage = "";

        public Purchase_Order()
        {
            InitializeComponent();

        }

        private void button10_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private string getSelectedPoId()
        {
            if (Edit_POno.SelectedIndex < 0)
            {
                return null;
            }
            if (Edit_POno.SelectedValue != null && !(Edit_POno.SelectedValue is DataRowView) && !string.IsNullOrEmpty(Edit_POno.SelectedValue.ToString()))
            {
                return Edit_POno.SelectedValue.ToString();
            }
            if (Edit_POno.SelectedItem is DataRowView drv)
            {
                return drv["PO_iID"].ToString();
            }
            if (!string.IsNullOrEmpty(Edit_POno.Text))
            {
                DataTable dt = dbFunctions.getTable("SELECT PO_iID FROM Purchase_Order WHERE PO_vPO_NO = '" + Edit_POno.Text.Trim().Replace("'", "''") + "'");
                if (dt.Rows.Count > 0 && dt.Rows[0]["PO_iID"] != DBNull.Value)
                {
                    return dt.Rows[0]["PO_iID"].ToString();
                }
            }
            return null;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (Validate())
            {
                MessageBox.Show(ErrorMessage, "Error", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }
            else
            {
                string poId = getSelectedPoId();
                if ((button1.Text == "&Update" || isEditingPO) && !string.IsNullOrEmpty(poId))
                {
                    update_summary(poId);
                   
                }
                else
                {
                    isEditingPO = false;
                    LoadPo_No();
                    save_summary();
                     
                }
            } 
        }



        public void save_summary()
        {
            SqlConnection con = new SqlConnection(dbFunctions.connectionstring);
            try
            {
                con.Open();
                SqlCommand com = new SqlCommand();
                com.Connection = con;
                com.CommandType = CommandType.StoredProcedure;
                com.CommandText = "pr_Insert_Purchase_Order";

                string supplierId = "1";
                if (PO_vSupplier_Name.SelectedValue != null && !string.IsNullOrEmpty(PO_vSupplier_Name.SelectedValue.ToString()))
                {
                    supplierId = PO_vSupplier_Name.SelectedValue.ToString();
                }
                else if (!string.IsNullOrEmpty(PO_vSupplier_Name.Text))
                {
                    DataTable dtSup = dbFunctions.getTable("SELECT SM_ID FROM Supplier_Master WHERE SM_Name = '" + PO_vSupplier_Name.Text.Replace("'", "''") + "'");
                    if (dtSup.Rows.Count > 0 && dtSup.Rows[0]["SM_ID"] != DBNull.Value)
                    {
                        supplierId = dtSup.Rows[0]["SM_ID"].ToString();
                    }
                }

                com.Parameters.Add("@PO_vPO_NO", SqlDbType.VarChar).Value = PO_vPO_NO.Text ?? "";
                com.Parameters.Add("@PO_dPO_Date", SqlDbType.DateTime).Value = PO_dPO_Date.Value.ToString("dd-MMM-yyyy");
                com.Parameters.Add("@PO_iSupplierID", SqlDbType.VarChar).Value = supplierId;
                com.Parameters.Add("@PO_vSupplier_Name", SqlDbType.VarChar).Value = PO_vSupplier_Name.Text ?? "";
                com.Parameters.Add("@PO_vSupplier_Address", SqlDbType.VarChar).Value = PO_vSupplier_Address.Text ?? "";
                com.Parameters.Add("@PO_vSupplier_Qtn_Ref", SqlDbType.VarChar).Value = PO_vSupplier_Qtn_Ref.Text ?? "";
                com.Parameters.Add("@PO_vSupplier_Qtn_Date", SqlDbType.DateTime).Value = PO_vSupplier_Qtn_Date.Value.ToString("dd-MMM-yyyy");
                com.Parameters.Add("@PO_dSub_Total", SqlDbType.Decimal).Value = string.IsNullOrEmpty(PO_dSub_Total.Text) ? "0" : PO_dSub_Total.Text;
                com.Parameters.Add("@PO_dFreight_Charge_Percentage", SqlDbType.Decimal).Value = string.IsNullOrEmpty(PO_dFreight_Charge_Percentage.Text) ? "0" : PO_dFreight_Charge_Percentage.Text;
                com.Parameters.Add("@PO_dFreight_Charge", SqlDbType.Decimal).Value = string.IsNullOrEmpty(PO_dFreight_Charge.Text) ? "0" : PO_dFreight_Charge.Text;
                com.Parameters.Add("@PO_dInsurence_Charge_Percentage", SqlDbType.Decimal).Value = string.IsNullOrEmpty(PO_dInsurence_Charge_Percentage.Text) ? "0" : PO_dInsurence_Charge_Percentage.Text;
                com.Parameters.Add("@PO_dInsurence_Charge", SqlDbType.Decimal).Value = string.IsNullOrEmpty(PO_dInsurence_Charge.Text) ? "0" : PO_dInsurence_Charge.Text;
                com.Parameters.Add("@PO_vGST_Type1", SqlDbType.VarChar).Value = PO_vGST_Type1.Text ?? "";
                com.Parameters.Add("@PO_dExcise_Duty_Percent", SqlDbType.Decimal).Value = string.IsNullOrEmpty(PO_dExcise_Duty_Percent.Text) ? "0" : PO_dExcise_Duty_Percent.Text;
                com.Parameters.Add("@PO_dExcise_Duty_Amount", SqlDbType.Decimal).Value = string.IsNullOrEmpty(PO_dExcise_Duty_Amount.Text) ? "0" : PO_dExcise_Duty_Amount.Text;
                com.Parameters.Add("@PO_vGST_Type2", SqlDbType.VarChar).Value = PO_vGST_Type2.Text ?? "";
                com.Parameters.Add("@PO_dVAT_CST_Percentage", SqlDbType.Decimal).Value = string.IsNullOrEmpty(PO_dVAT_CST_Percentage.Text) ? "0" : PO_dVAT_CST_Percentage.Text;
                com.Parameters.Add("@PO_dVAR_CST_Amount", SqlDbType.Decimal).Value = string.IsNullOrEmpty(PO_dVAR_CST_Amount.Text) ? "0" : PO_dVAR_CST_Amount.Text;
                com.Parameters.Add("@PO_dGrand_Total", SqlDbType.Decimal).Value = string.IsNullOrEmpty(PO_dGrand_Total.Text) ? "0" : PO_dGrand_Total.Text;
                com.Parameters.Add("@PO_vFreight", SqlDbType.VarChar).Value = PO_vFreight.Text ?? "";
                com.Parameters.Add("@PO_vMode_Of_Despatch", SqlDbType.VarChar).Value = PO_vMode_Of_Despatch.Text ?? "";
                com.Parameters.Add("@PO_vDelivery", SqlDbType.VarChar).Value = PO_vDelivery.Text ?? "";
                com.Parameters.Add("@PO_vPayment_Terms", SqlDbType.VarChar).Value = PO_vPayment_Terms.Text ?? "";
                com.Parameters.Add("@PO_vInspection", SqlDbType.VarChar).Value = PO_vInspection.Text ?? "";
                com.Parameters.Add("@PO_vWarrenty_Class", SqlDbType.VarChar).Value = PO_vWarrenty_Class.Text ?? "";
                com.Parameters.Add("@PO_Warranty", SqlDbType.VarChar).Value = Warranty.Text ?? "";
                com.Parameters.Add("@PO_Advance", SqlDbType.VarChar).Value = Advance.Text ?? "";
                com.Parameters.Add("@PO_TestReport", SqlDbType.VarChar).Value = TestReport.Text ?? "";
                com.Parameters.Add("@PO_Insurance", SqlDbType.VarChar).Value = Insurance.Text ?? "";
                com.Parameters.Add("@PO_Applicable", SqlDbType.VarChar).Value = Applicable.Text ?? "";
                com.Parameters.Add("@Qdate", SqlDbType.VarChar).Value = Qdate.Text ?? "";

                com.Parameters.Add("@PO_vCreatedby", SqlDbType.VarChar).Value = dbFunctions.username ?? "";
                com.Parameters.Add("@PO_type", SqlDbType.VarChar).Value = PO_NO.Text ?? "";
                com.Parameters.Add("@PO_Currency_Type", SqlDbType.VarChar).Value = Currency.Text ?? "";
                decimal discount = 0;

                decimal.TryParse(Discount.Text, out discount);

                com.Parameters.Add("@PO_Discount", SqlDbType.Decimal).Value = discount;

                com.Parameters.Add("@ID", SqlDbType.Int);
                com.Parameters["@ID"].Direction = ParameterDirection.Output;
                com.ExecuteNonQuery();
                con.Close();

                if (com.Parameters["@ID"].Value != null && com.Parameters["@ID"].Value != DBNull.Value)
                {
                    POD_PO_No = com.Parameters["@ID"].Value.ToString();
                }
                else
                {
                    DataTable dtLatest = dbFunctions.getTable("SELECT MAX(PO_iID) FROM Purchase_Order WHERE PO_vPO_NO = '" + PO_vPO_NO.Text + "'");
                    if (dtLatest.Rows.Count > 0 && dtLatest.Rows[0][0] != DBNull.Value)
                    {
                        POD_PO_No = dtLatest.Rows[0][0].ToString();
                    }
                }

                save();
                MessageBox.Show("Purchase Order Saved Successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                try
                {
                    PurchaseSupplier();
                    ResetAllFields();
                }
                catch { }
            }
            catch (Exception Ex)
            {
                dbFunctions.Logs(Ex.Message, dbFunctions.username);
                MessageBox.Show(Ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void update_summary(string poId = null)
        {
            SqlConnection con = new SqlConnection(dbFunctions.connectionstring);
            try
            {
                if (string.IsNullOrEmpty(poId))
                {
                    poId = getSelectedPoId();
                }

                if (string.IsNullOrEmpty(poId))
                {
                    MessageBox.Show("Please select an existing PO to update.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                con.Open();
                SqlCommand com = new SqlCommand();
                com.Connection = con;
                com.CommandType = CommandType.Text;
                decimal discount = 0;

                decimal.TryParse(Discount.Text, out discount);

                
                com.CommandText = @"UPDATE Purchase_Order SET 
                    PO_dPO_Date = @PO_dPO_Date,
                    PO_iSupplierID = @PO_iSupplierID,
                    PO_vSupplier_Name = @PO_vSupplier_Name,
                    PO_vSupplier_Address = @PO_vSupplier_Address,
                    PO_vSupplier_Qtn_Ref = @PO_vSupplier_Qtn_Ref,
                    PO_vSupplier_Qtn_Date = @PO_vSupplier_Qtn_Date,
                    PO_dSub_Total = @PO_dSub_Total,
                    PO_dFreight_Charge_Percentage = @PO_dFreight_Charge_Percentage,
                    PO_dFreight_Charge = @PO_dFreight_Charge,
                    PO_dInsurence_Charge_Percentage = @PO_dInsurence_Charge_Percentage,
                    PO_dInsurence_Charge = @PO_dInsurence_Charge,
                    PO_vGST_Type1 = @PO_vGST_Type1,
                    PO_dExcise_Duty_Percent = @PO_dExcise_Duty_Percent,
                    PO_dExcise_Duty_Amount = @PO_dExcise_Duty_Amount,
                    PO_vGST_Type2 = @PO_vGST_Type2,
                    PO_dVAT_CST_Percentage = @PO_dVAT_CST_Percentage,
                    PO_dVAR_CST_Amount = @PO_dVAR_CST_Amount,
                    PO_dGrand_Total = @PO_dGrand_Total,
                    PO_vFreight = @PO_vFreight,
                    PO_vMode_Of_Despatch = @PO_vMode_Of_Despatch,
                    PO_vDelivery = @PO_vDelivery,
                    PO_vPayment_Terms = @PO_vPayment_Terms,
                    PO_vInspection = @PO_vInspection,
                    PO_vWarrenty_Class = @PO_vWarrenty_Class,
                    PO_Warranty = @PO_Warranty,
                    PO_Advance = @PO_Advance,
                    PO_TestReport = @PO_TestReport,
                    PO_Insurance = @PO_Insurance,
                    PO_Applicable = @PO_Applicable,
                    Qdate = @Qdate,
                    PO_Potype = @PO_type,
                    PO_vRemarks = @PO_vRemarks,
                    PO_Discount = @PO_Discount,
PO_Currency_Type=@PO_Currency_Type
                WHERE PO_iID = @PO_iID";

                string supplierId = "1";
                if (PO_vSupplier_Name.SelectedValue != null && !string.IsNullOrEmpty(PO_vSupplier_Name.SelectedValue.ToString()))
                {
                    supplierId = PO_vSupplier_Name.SelectedValue.ToString();
                }
                else if (!string.IsNullOrEmpty(PO_vSupplier_Name.Text))
                {
                    DataTable dtSup = dbFunctions.getTable("SELECT SM_ID FROM Supplier_Master WHERE SM_Name = '" + PO_vSupplier_Name.Text.Replace("'", "''") + "'");
                    if (dtSup.Rows.Count > 0 && dtSup.Rows[0]["SM_ID"] != DBNull.Value)
                    {
                        supplierId = dtSup.Rows[0]["SM_ID"].ToString();
                    }
                }

                com.Parameters.Add("@PO_iID", SqlDbType.Int).Value = poId;
                com.Parameters.Add("@PO_dPO_Date", SqlDbType.DateTime).Value = PO_dPO_Date.Value.ToString("dd-MMM-yyyy");
                com.Parameters.Add("@PO_iSupplierID", SqlDbType.VarChar).Value = supplierId;
                com.Parameters.Add("@PO_vSupplier_Name", SqlDbType.VarChar).Value = PO_vSupplier_Name.Text ?? "";
                com.Parameters.Add("@PO_vSupplier_Address", SqlDbType.VarChar).Value = PO_vSupplier_Address.Text ?? "";
                com.Parameters.Add("@PO_vSupplier_Qtn_Ref", SqlDbType.VarChar).Value = PO_vSupplier_Qtn_Ref.Text ?? "";
                com.Parameters.Add("@PO_vSupplier_Qtn_Date", SqlDbType.DateTime).Value = PO_vSupplier_Qtn_Date.Value.ToString("dd-MMM-yyyy");
                com.Parameters.Add("@PO_dSub_Total", SqlDbType.Decimal).Value = string.IsNullOrEmpty(PO_dSub_Total.Text) ? "0" : PO_dSub_Total.Text;
                com.Parameters.Add("@PO_dFreight_Charge_Percentage", SqlDbType.Decimal).Value = string.IsNullOrEmpty(PO_dFreight_Charge_Percentage.Text) ? "0" : PO_dFreight_Charge_Percentage.Text;
                com.Parameters.Add("@PO_dFreight_Charge", SqlDbType.Decimal).Value = string.IsNullOrEmpty(PO_dFreight_Charge.Text) ? "0" : PO_dFreight_Charge.Text;
                com.Parameters.Add("@PO_dInsurence_Charge_Percentage", SqlDbType.Decimal).Value = string.IsNullOrEmpty(PO_dInsurence_Charge_Percentage.Text) ? "0" : PO_dInsurence_Charge_Percentage.Text;
                com.Parameters.Add("@PO_dInsurence_Charge", SqlDbType.Decimal).Value = string.IsNullOrEmpty(PO_dInsurence_Charge.Text) ? "0" : PO_dInsurence_Charge.Text;
                com.Parameters.Add("@PO_vGST_Type1", SqlDbType.VarChar).Value = PO_vGST_Type1.Text ?? "";
                com.Parameters.Add("@PO_dExcise_Duty_Percent", SqlDbType.Decimal).Value = string.IsNullOrEmpty(PO_dExcise_Duty_Percent.Text) ? "0" : PO_dExcise_Duty_Percent.Text;
                com.Parameters.Add("@PO_dExcise_Duty_Amount", SqlDbType.Decimal).Value = string.IsNullOrEmpty(PO_dExcise_Duty_Amount.Text) ? "0" : PO_dExcise_Duty_Amount.Text;
                com.Parameters.Add("@PO_vGST_Type2", SqlDbType.VarChar).Value = PO_vGST_Type2.Text ?? "";
                com.Parameters.Add("@PO_dVAT_CST_Percentage", SqlDbType.Decimal).Value = string.IsNullOrEmpty(PO_dVAT_CST_Percentage.Text) ? "0" : PO_dVAT_CST_Percentage.Text;
                com.Parameters.Add("@PO_dVAR_CST_Amount", SqlDbType.Decimal).Value = string.IsNullOrEmpty(PO_dVAR_CST_Amount.Text) ? "0" : PO_dVAR_CST_Amount.Text;
                com.Parameters.Add("@PO_dGrand_Total", SqlDbType.Decimal).Value = string.IsNullOrEmpty(PO_dGrand_Total.Text) ? "0" : PO_dGrand_Total.Text;
                com.Parameters.Add("@PO_vFreight", SqlDbType.VarChar).Value = PO_vFreight.Text ?? "";
                com.Parameters.Add("@PO_vMode_Of_Despatch", SqlDbType.VarChar).Value = PO_vMode_Of_Despatch.Text ?? "";
                com.Parameters.Add("@PO_vDelivery", SqlDbType.VarChar).Value = PO_vDelivery.Text ?? "";
                com.Parameters.Add("@PO_vPayment_Terms", SqlDbType.VarChar).Value = PO_vPayment_Terms.Text ?? "";
                com.Parameters.Add("@PO_vInspection", SqlDbType.VarChar).Value = PO_vInspection.Text ?? "";
                com.Parameters.Add("@PO_vWarrenty_Class", SqlDbType.VarChar).Value = PO_vWarrenty_Class.Text ?? "";
                com.Parameters.Add("@PO_Warranty", SqlDbType.VarChar).Value = Warranty.Text ?? "";
                com.Parameters.Add("@PO_Advance", SqlDbType.VarChar).Value = Advance.Text ?? "";
                com.Parameters.Add("@PO_TestReport", SqlDbType.VarChar).Value = TestReport.Text ?? "";
                com.Parameters.Add("@PO_Insurance", SqlDbType.VarChar).Value = Insurance.Text ?? "";
                com.Parameters.Add("@PO_Applicable", SqlDbType.VarChar).Value = Applicable.Text ?? "";
                com.Parameters.Add("@Qdate", SqlDbType.VarChar).Value = Qdate.Text ?? "";
                com.Parameters.Add("@PO_type", SqlDbType.VarChar).Value = PO_NO.Text ?? "";
                com.Parameters.Add("@PO_vRemarks", SqlDbType.VarChar).Value = PO_vWarrenty_Class.Text ?? "";
                com.Parameters.Add("@PO_Currency_Type", SqlDbType.VarChar).Value = Currency.Text ?? "";
                com.Parameters.Add("@PO_Discount", SqlDbType.Decimal).Value = discount;
                com.ExecuteNonQuery();
                con.Close();

                POD_PO_No = poId;
                dbFunctions.getTable("DELETE FROM Purchase_Order_Details WHERE POD_PO_No = '" + POD_PO_No + "'");
                if (dataGridView1.Rows.Count > 0)
                {
                    save();
                }

                MessageBox.Show("Purchase Order Updated Successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                try
                {
                    PurchaseSupplier();
                    ResetAllFields();
                }
                catch { }
            }
            catch (Exception Ex)
            {
                dbFunctions.Logs(Ex.Message, dbFunctions.username);
                MessageBox.Show(Ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        } 

        decimal total = 0m;
        public void LocalGrid()
        {
            int n = dataGridView1.Rows.Add();
            dataGridView1["POD_vItem_ID", n].Value = POD_vPart_No.SelectedValue;
            dataGridView1["POD_vPart_Number", n].Value = POD_vPart_No.Text;
            dataGridView1["POD_vPartName", n].Value = txtGrade.Text;
            dataGridView1["POD_iType", n].Value = IM_Type.Text;
            dataGridView1["POD_vSource1", n].Value = POD_vSource.Text;
            dataGridView1["POD_iUOM1", n].Value = UOM.Text;
            dataGridView1["POD_dQty1", n].Value = POD_dQty.Text;
            dataGridView1["POD_vPacking_Std1", n].Value = POD_vPacking_Std.Text;
            dataGridView1["POD_dUnit_Price1", n].Value = POD_dUnit_Price.Text;
            dataGridView1["txtTotalPrice1", n].Value = POD_vTotal_Price.Text;
            dataGridView1["Note", n].Value = richTextBox1.Text;
            dataGridView1["HSN Code", n].Value = textBox1.Text;
            rowid = dataGridView1.Rows.Count;

            clearItemBoxes();
        }

        public void clearItemBoxes()
        {
            IM_Type.SelectedIndex = -1;
            IM_Type.Text = "";
            POD_vPart_No.SelectedIndex = -1;
            POD_vPart_No.Text = "";
            txtGrade.Text = "";
            POD_vSource.Text = "";
            UOM.SelectedIndex = -1;
            UOM.Text = "";
            textBox1.Text = "";
            POD_vPacking_Std.Text = "";
            POD_dUnit_Price.Text = "";
            POD_dQty.Text = "";
            txtTotalPrice.Text = "";
            POD_vTotal_Price.Text = "";
            richTextBox1.Clear();
        }

        
        private void button3_Click(object sender, EventArgs e)
        {
            if (Validate2())
            {
                MessageBox.Show(ErrorMessage, "Error", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

            if (button3.Text == "UPDATE" && editRowIndex >= 0 && editRowIndex < dataGridView1.Rows.Count)
            {
                if (POD_vPart_No.SelectedValue != null)
                {
                    dataGridView1["POD_vItem_ID", editRowIndex].Value = POD_vPart_No.SelectedValue;
                }
                dataGridView1["POD_vPart_Number", editRowIndex].Value = POD_vPart_No.Text;
                dataGridView1["POD_vPartName", editRowIndex].Value = txtGrade.Text;
                dataGridView1["POD_iType", editRowIndex].Value = IM_Type.Text;
                dataGridView1["POD_vSource1", editRowIndex].Value = POD_vSource.Text;
                dataGridView1["POD_iUOM1", editRowIndex].Value = UOM.Text;
                dataGridView1["POD_vPacking_Std1", editRowIndex].Value = POD_vPacking_Std.Text;
                dataGridView1["POD_dUnit_Price1", editRowIndex].Value = POD_dUnit_Price.Text;
                dataGridView1["POD_dQty1", editRowIndex].Value = POD_dQty.Text;
                dataGridView1["txtTotalPrice1", editRowIndex].Value = POD_vTotal_Price.Text;
                dataGridView1["Note", editRowIndex].Value = richTextBox1.Text;
                dataGridView1["HSN Code", editRowIndex].Value = textBox1.Text;
               

                button3.Text = "ADD";
                editRowIndex = -1;
                clearItemBoxes();
                calulate();
            }
            else
            {
                LocalGrid();
                calulate();
            }

            button1.Enabled = true;
        }

        public bool Validate2()
        {
            if ((string.IsNullOrEmpty(POD_vPart_No.Text.Trim())))
            {
                ErrorMessage = "Name Should Not be Empty";
                POD_vPart_No.Focus();
                return true;
            }
            if ((string.IsNullOrEmpty(IM_Type.Text.Trim())))
            {

                ErrorMessage = "Type Should Not be Empty";
                IM_Type.Focus();
                return true;
            }
            if ((string.IsNullOrEmpty(POD_dQty.Text.Trim())))
            {
               
                    ErrorMessage = "Qty Should Not be Empty";
                    POD_dQty.Focus();
                    return true;
            }
            return false;
        }


        //void calulate()
        //{
        //    try
        //    {
        //        decimal Gross_tot = 0m;
        //        for (int i = 0; i < dataGridView1.Rows.Count; i++)
        //        {
        //            Gross_tot += decimal.Parse(dataGridView1.Rows[i].Cells["txtTotalPrice1"].Value.ToString());

        //        }
        //        PO_dSub_Total.Text = Gross_tot.ToString("0.00");

        //        PO_dFreight_Charge.Text = (((Decimal.Parse(PO_dSub_Total.Text) * (Decimal.Parse((PO_dFreight_Charge_Percentage.Text)) / 100)))).ToString("0.00");
        //        PO_dInsurence_Charge.Text = (((Decimal.Parse(PO_dSub_Total.Text) * (Decimal.Parse((PO_dInsurence_Charge_Percentage.Text)) / 100)))).ToString("0.00");
        //        PO_dExcise_Duty_Amount.Text = (((Decimal.Parse(PO_dSub_Total.Text) * (Decimal.Parse((PO_dExcise_Duty_Percent.Text)) / 100)))).ToString("0.00");
        //        PO_dVAR_CST_Amount.Text = (((Decimal.Parse(PO_dSub_Total.Text) * (Decimal.Parse((PO_dVAT_CST_Percentage.Text)) / 100)))).ToString("0.00");
        //        POD_vTotal_Price.Text = (Decimal.Parse(POD_dQty.Text) * Decimal.Parse(POD_dUnit_Price.Text)).ToString("0.00");



        //        PO_dGrand_Total.Text = (Decimal.Parse(PO_dSub_Total.Text) + ((Decimal.Parse(PO_dFreight_Charge.Text) + ((Decimal.Parse(PO_dInsurence_Charge.Text) + ((Decimal.Parse(PO_dExcise_Duty_Amount.Text) + Decimal.Parse(PO_dVAR_CST_Amount.Text)))))))).ToString("0.00");

        //    }
        //    catch (Exception ex)
        //    {
        //    }
        //}

        private decimal GetDecimal(string value)
        {
            decimal result;
            return decimal.TryParse(value, out result) ? result : 0m;
        }

        //void calulate()
        //{
        //    try
        //    {
        //        decimal Gross_tot = 0m;

        //        for (int i = 0; i < dataGridView1.Rows.Count; i++)
        //        {
        //            if (dataGridView1.Rows[i].IsNewRow)
        //                continue;

        //            object cellValue =
        //                dataGridView1.Rows[i].Cells["txtTotalPrice1"].Value;

        //            Gross_tot += GetDecimal(
        //                cellValue == null ? "0" : cellValue.ToString()
        //            );
        //        }

        //        PO_dSub_Total.Text = Gross_tot.ToString("0.00");

        //        decimal subtotal = Gross_tot;

        //        decimal freightPercent =
        //            GetDecimal(PO_dFreight_Charge_Percentage.Text);

        //        decimal insurancePercent =
        //            GetDecimal(PO_dInsurence_Charge_Percentage.Text);

        //        decimal excisePercent =
        //            GetDecimal(PO_dExcise_Duty_Percent.Text);

        //        decimal vatPercent =
        //            GetDecimal(PO_dVAT_CST_Percentage.Text);

        //        decimal qty = GetDecimal(POD_dQty.Text);
        //        decimal unitPrice = GetDecimal(POD_dUnit_Price.Text);

        //        decimal freight = subtotal * freightPercent / 100m;
        //        decimal insurance = subtotal * insurancePercent / 100m;
        //        decimal excise = subtotal * excisePercent / 100m;
        //        decimal vat = subtotal * vatPercent / 100m;

        //        PO_dFreight_Charge.Text = freight.ToString("0.00");
        //        PO_dInsurence_Charge.Text = insurance.ToString("0.00");
        //        PO_dExcise_Duty_Amount.Text = excise.ToString("0.00");
        //        PO_dVAR_CST_Amount.Text = vat.ToString("0.00");

        //        POD_vTotal_Price.Text = (qty * unitPrice).ToString("0.00");
        //        txtTotalPrice.Text = (qty * unitPrice).ToString("0.00");

        //        decimal grandTotal = subtotal + freight + insurance + excise + vat;

        //        PO_dGrand_Total.Text = grandTotal.ToString("0.00");
        //    }
        //    catch
        //    {
        //    }
        //}


        void calulate()
        {
            try
            {
                decimal Gross_tot = 0m;

                for (int i = 0; i < dataGridView1.Rows.Count; i++)
                {
                    if (dataGridView1.Rows[i].IsNewRow)
                        continue;

                    object cellValue =
                        dataGridView1.Rows[i].Cells["txtTotalPrice1"].Value;

                    Gross_tot += GetDecimal(
                        cellValue == null ? "0" : cellValue.ToString()
                    );
                }

                // Original Subtotal
                decimal originalSubtotal = Gross_tot;

                // Discount Percentage
                decimal discountPercent = GetDecimal(Discount.Text);

                // Calculate Discount Amount
                decimal discountAmount =
                    originalSubtotal * discountPercent / 100m;

                // Subtotal after Discount
                decimal subtotal = originalSubtotal - discountAmount;

                PO_dSub_Total.Text = subtotal.ToString("0.00");

                // Other Percentage Calculations
                decimal freightPercent =
                    GetDecimal(PO_dFreight_Charge_Percentage.Text);

                decimal insurancePercent =
                    GetDecimal(PO_dInsurence_Charge_Percentage.Text);

                decimal excisePercent =
                    GetDecimal(PO_dExcise_Duty_Percent.Text);

                decimal vatPercent =
                    GetDecimal(PO_dVAT_CST_Percentage.Text);

                decimal qty = GetDecimal(POD_dQty.Text);
                decimal unitPrice = GetDecimal(POD_dUnit_Price.Text);

                // Calculate Charges on Discounted Subtotal
                decimal freight = subtotal * freightPercent / 100m;
                decimal insurance = subtotal * insurancePercent / 100m;
                decimal excise = subtotal * excisePercent / 100m;
                decimal vat = subtotal * vatPercent / 100m;

                PO_dFreight_Charge.Text = freight.ToString("0.00");
                PO_dInsurence_Charge.Text = insurance.ToString("0.00");
                PO_dExcise_Duty_Amount.Text = excise.ToString("0.00");
                PO_dVAR_CST_Amount.Text = vat.ToString("0.00");

                POD_vTotal_Price.Text = (qty * unitPrice).ToString("0.00");
                txtTotalPrice.Text = (qty * unitPrice).ToString("0.00");

                // Grand Total
                decimal grandTotal =
                    subtotal + freight + insurance + excise + vat;

                PO_dGrand_Total.Text = grandTotal.ToString("0.00");
            }
            catch
            {
            }
        }


        private void CalculateItemTotalPrice()
        {
            try
            {
                decimal qty = GetDecimal(POD_dQty.Text);
                decimal unitPrice = GetDecimal(POD_dUnit_Price.Text);
                decimal total = qty * unitPrice;
                POD_vTotal_Price.Text = total.ToString("0.00");
                txtTotalPrice.Text = total.ToString("0.00");
            }
            catch
            {
                POD_vTotal_Price.Text = "0.00";
                txtTotalPrice.Text = "0.00";
            }
        }

        void calulate_Qty()
        {
            CalculateItemTotalPrice();
            calulate();
        }



        void save()
        {
            for (int i = 0; i < dataGridView1.Rows.Count; i++)
            {
                if (dataGridView1.Rows[i].IsNewRow) continue;

                SqlConnection con = new SqlConnection(dbFunctions.connectionstring);
                try
                {
                    con.Open();
                    SqlCommand com = new SqlCommand();
                    com.Connection = con;
                    com.CommandType = CommandType.StoredProcedure;
                    com.CommandText = "pr_insert_Purchase_Order_Details";

                    DataGridViewRow row = dataGridView1.Rows[i];

                    string itemType = row.Cells["POD_iType"].Value != null ? row.Cells["POD_iType"].Value.ToString() : "";
                    string itemId = (row.Cells["POD_vItem_ID"].Value != null && !string.IsNullOrEmpty(row.Cells["POD_vItem_ID"].Value.ToString()))
                        ? row.Cells["POD_vItem_ID"].Value.ToString() : "0";
                    string partName = row.Cells["POD_vPartName"].Value != null ? row.Cells["POD_vPartName"].Value.ToString() : "";
                    string partNo = row.Cells["POD_vPart_Number"].Value != null ? row.Cells["POD_vPart_Number"].Value.ToString() : "";
                    string source = row.Cells["POD_vSource1"].Value != null ? row.Cells["POD_vSource1"].Value.ToString() : "";
                    string packingStd = row.Cells["POD_vPacking_Std1"].Value != null ? row.Cells["POD_vPacking_Std1"].Value.ToString() : "";
                    string uom = row.Cells["POD_iUOM1"].Value != null ? row.Cells["POD_iUOM1"].Value.ToString() : "";
                    string qty = (row.Cells["POD_dQty1"].Value != null && !string.IsNullOrEmpty(row.Cells["POD_dQty1"].Value.ToString()))
                        ? row.Cells["POD_dQty1"].Value.ToString() : "0";
                    string unitPrice = (row.Cells["POD_dUnit_Price1"].Value != null && !string.IsNullOrEmpty(row.Cells["POD_dUnit_Price1"].Value.ToString()))
                        ? row.Cells["POD_dUnit_Price1"].Value.ToString() : "0";
                    string totalAmount = (row.Cells["txtTotalPrice1"].Value != null && !string.IsNullOrEmpty(row.Cells["txtTotalPrice1"].Value.ToString()))
                        ? row.Cells["txtTotalPrice1"].Value.ToString() : "0";
                    string note = row.Cells["Note"].Value != null ? row.Cells["Note"].Value.ToString() : "";
                    string HSN_Code = row.Cells["HSN Code"].Value != null ? row.Cells["HSN Code"].Value.ToString() : "";

                    com.Parameters.Add("@POD_PO_No", SqlDbType.VarChar).Value = POD_PO_No;
                    com.Parameters.Add("@POD_iType", SqlDbType.VarChar).Value = itemType;
                    com.Parameters.Add("@POD_vItem_ID", SqlDbType.Int).Value = itemId;
                    com.Parameters.Add("@POD_vPart_Number", SqlDbType.VarChar).Value = partName;
                    com.Parameters.Add("@POD_vSpec", SqlDbType.VarChar).Value = partNo;
                    com.Parameters.Add("@POD_vSource", SqlDbType.VarChar).Value = source;
                    com.Parameters.Add("@POD_vPacking_Std", SqlDbType.VarChar).Value = packingStd;
                    com.Parameters.Add("@POD_iUOM", SqlDbType.VarChar).Value = uom;
                    com.Parameters.Add("@POD_dQty", SqlDbType.Decimal).Value = qty;
                    com.Parameters.Add("@POD_dUnit_Price", SqlDbType.Decimal).Value = unitPrice;
                    com.Parameters.Add("@POD_dTotal_Amount", SqlDbType.Decimal).Value = totalAmount;
                    com.Parameters.Add("@POD_Note", SqlDbType.VarChar).Value = note;
                    com.Parameters.Add("@POD_vCreatedBy", SqlDbType.VarChar).Value = dbFunctions.username ?? "";
                    com.Parameters.Add("@POD_vHSNCode", SqlDbType.VarChar).Value = HSN_Code?? "";

                    com.ExecuteNonQuery();
                    con.Close();
                }
                catch (Exception ex)
                {
                    if (con.State == ConnectionState.Open) con.Close();
                    MessageBox.Show("Error saving item: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                } 
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            ResetAllFields();
        }

        public void PurchaseSupplier()
        {
            try
            {
                Edit_POno.SelectedIndexChanged -= comboBox1_SelectedIndexChanged_1;
                DataTable dt = dbFunctions.getTable("pr_Fetch_Purchase_Order_No");
                Edit_POno.DataSource = dt;
                Edit_POno.DisplayMember = "PO_vPO_NO";
                Edit_POno.ValueMember = "PO_iID";
                Edit_POno.SelectedIndex = -1;
                Edit_POno.Text = "";
            }
            catch
            {
            }
            finally
            {
                Edit_POno.SelectedIndexChanged += comboBox1_SelectedIndexChanged_1;
            }
        }

        private void Purchase_Order_Load(object sender, EventArgs e)
        {
            if (!dataGridView1.Columns.Contains("HSN Code"))
            {
                DataGridViewTextBoxColumn hsnCol = new DataGridViewTextBoxColumn();
                hsnCol.Name = "HSN Code";
                hsnCol.HeaderText = "HSN Code";
                hsnCol.Visible = false;
                dataGridView1.Columns.Add(hsnCol);
            }

           // dbFunctions.DGVStyleAutoSizeColumn(dataGridView1);
            dataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.CellClick += new DataGridViewCellEventHandler(dataGridView1_CellClick);

            Load_UOM();
            LoadSupplier();
            LoadItemType();
            LoadPOItemType();
            PurchaseSupplier();
            Load_Currency();
            ResetAllFields();
        }
        public void Load_UOM()
        {
            try
            {
                DataTable dt = dbFunctions.getTable("pr_LoadUOM_Nos");
                UOM.DataSource = dt;
                UOM.DisplayMember = "UM_UOM";
                UOM.ValueMember = "UM_UOM";
                UOM.SelectedIndex = 0;
            }
            catch
            {
            }
        }

        public void LoadItemType()
        {
            try
            {
                DataTable dt = dbFunctions.getTable("pr_LoadItemType");
                IM_Type.DataSource = dt;
                IM_Type.DisplayMember = "Ty_TypeName";
                IM_Type.ValueMember = "Ty_ID";
                IM_Type.SelectedIndex = -1;
            }
            catch
            {
            }
        }  public void LoadPOItemType()
        {
            try
            {
                DataTable dt = dbFunctions.getTable("pr_LoadItemType");
                PO_NO.DataSource = dt;
                PO_NO.DisplayMember = "Ty_TypeName";
                PO_NO.ValueMember = "Ty_ID";
                PO_NO.SelectedIndex = -1;
            }
            catch
            {
            }
        }
        private void LoadPo_No()
        {
            if (isEditingPO) return;
            try
            {
                DataTable dt = dbFunctions.getTable("pr_GetPo_Number1 '" + PO_NO.Text+ "','"+ PO_dPO_Date.Value.ToString("yyyy-MM-dd HH:mm:ss") + "'");
                PO_vPO_NO.Text=dt.Rows[0][0].ToString();
               
                          
            }
            catch
            {
            }
        }

        public void LoadSupplier()
        {
            try
            {
                DataTable dt = dbFunctions.getTable("pr_LoadSupplier");
                PO_vSupplier_Name.DataSource = dt;
                PO_vSupplier_Name.DisplayMember = "SM_Name";
                PO_vSupplier_Name.ValueMember = "SM_ID";
                PO_vSupplier_Name.SelectedIndex = -1;
                isSupplierLoad = true;
            }
            catch
            {
            }
        }
        public void Load_Currency()
        {
            try
            {
                DataTable dt = dbFunctions.getTable("select CM_Currency from Currency_Master  where CM_Status='A'");
                Currency.DataSource = dt;
                Currency.DisplayMember = "CM_Currency";
                Currency.ValueMember = "CM_Currency";
                Currency.SelectedIndex = 0;
                isSupplierLoad = true;
            }
            catch
            {
            }
        }

        public void LoadItem()
        {
            try
            {
                //DataTable dt = dbFunctions.getTable("pr_GetMetireal_PartNo '" + PO_vSupplier_Name.SelectedValue.ToString() + "'");
                DataTable dt = dbFunctions.getTable("pr_GetMetireal_PartNo '" + PO_vSupplier_Name.SelectedValue.ToString() + "','"+ IM_Type.SelectedValue.ToString() + "'");
                POD_vPart_No.DataSource = dt;
                POD_vPart_No.DisplayMember = "IM_PartNo";
                POD_vPart_No.ValueMember = "IM_ID";
                POD_vPart_No.SelectedIndex = -1;
                isLoadItem = true;
            }
            catch
            {
            }
        }

        public bool Validate()
        {
            if (string.IsNullOrEmpty(PO_vSupplier_Name.Text.Trim()))
            {
                ErrorMessage = "Supplier Name Should Not be Empty";
                PO_vSupplier_Name.Focus();
                return true;
            }

            return false;
        }

        private void panel4_Paint(object sender, PaintEventArgs e)
        {

        }

        private void POD_dQty_TextChanged(object sender, EventArgs e)
        {
            CalculateItemTotalPrice();
        }

       
        public void ResetAllFields()
        {
            isEditingPO = false;
            button1.Text = "Submit For Approval";
            button1.Enabled = true;
            button3.Text = "ADD";
            editRowIndex = -1;

            try
            {
                Edit_POno.SelectedIndexChanged -= comboBox1_SelectedIndexChanged_1;
                Edit_POno.SelectedIndex = -1;
                Edit_POno.Text = "";
            }
            catch { }
            finally
            {
                Edit_POno.SelectedIndexChanged += comboBox1_SelectedIndexChanged_1;
            }

            try
            {
                PO_vSupplier_Name.SelectedIndexChanged -= PO_vSupplier_Name_SelectedIndexChanged;
                PO_vSupplier_Name.SelectedIndex = -1;
                PO_vSupplier_Name.Text = "";
            }
            catch { }
            finally
            {
                PO_vSupplier_Name.SelectedIndexChanged += PO_vSupplier_Name_SelectedIndexChanged;
            }

            PO_vSupplier_Address.Text = "";
            PO_vSupplier_Qtn_Ref.Text = "";
            PO_dPO_Date.Value = DateTime.Now;
            PO_vSupplier_Qtn_Date.Value = DateTime.Now;
            Qdate.Text = "";

          //  PO_vFreight.Text = "";
           // PO_vMode_Of_Despatch.Text = "";
           // PO_vDelivery.Text = "";
           // PO_vPayment_Terms.Text = "";
          //  PO_vInspection.Text = "";
           // PO_vWarrenty_Class.Text = "";
            Warranty.Text = "";
            Advance.Text = "";
            TestReport.Text = "";
            Insurance.Text = "";
            Applicable.Text = "";

            PO_dSub_Total.Text = "";
            PO_dFreight_Charge_Percentage.Text = "";
            PO_dFreight_Charge.Text = "";
            PO_dInsurence_Charge_Percentage.Text = "";
            PO_dInsurence_Charge.Text = "";
            PO_dExcise_Duty_Percent.Text = "";
            PO_dExcise_Duty_Amount.Text = "";
            PO_dVAT_CST_Percentage.Text = "";
            PO_dVAR_CST_Amount.Text = "";
            PO_dGrand_Total.Text = "";

            clearItemBoxes();
            dataGridView1.Rows.Clear();

            IM_Type.Text = "RM";
            PO_NO.Text = "RM";
            LoadPo_No();
        }

        public void Clear()
        {
            ResetAllFields();
        }

        
        private void button4_Click(object sender, EventArgs e)
        {
            if (this.dataGridView1.SelectedRows.Count > 0)
            {
                dataGridView1.Rows.RemoveAt(this.dataGridView1.SelectedRows[0].Index);
                rowid--;
                calulate();
            } 
     
        }

        private void PO_dFreight_Charge_Percentage_TextChanged(object sender, EventArgs e)
        {
            calulate();
        }

        private void PO_dInsurence_Charge_Percentage_TextChanged(object sender, EventArgs e)
        {
            calulate();
        }

        private void PO_dGrand_Total_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void PO_dSub_Total_TextChanged(object sender, EventArgs e)
        {
            calulate();
        }

        private void PO_dFreight_Charge_TextChanged(object sender, EventArgs e)
        {
            calulate();
        }

        private void PO_dInsurence_Charge_TextChanged(object sender, EventArgs e)
        {
            calulate();
        }

        private void PO_dExcise_Duty_Amount_TextChanged(object sender, EventArgs e)
        {
            calulate();
        }

        private void PO_dVAR_CST_Amount_TextChanged(object sender, EventArgs e)
        {
            calulate();
        }

        private void PO_vSupplier_Name_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (isSupplierLoad && PO_vSupplier_Name.SelectedValue != null && !(PO_vSupplier_Name.SelectedValue is DataRowView) && !string.IsNullOrEmpty(PO_vSupplier_Name.SelectedValue.ToString()))
            {
                try
                {
                    DataTable dt = dbFunctions.getTable("pr_GetSupplier_Details '" + PO_vSupplier_Name.SelectedValue.ToString() + "'");
                    if (dt.Rows.Count > 0)
                    {
                        PO_vSupplier_Address.Text = dt.Rows[0]["SM_PlantAddr"].ToString();
                        PO_dExcise_Duty_Percent.Text = dt.Rows[0]["ED"].ToString();
                        PO_dVAT_CST_Percentage.Text = dt.Rows[0]["TT"].ToString();

                        POD_vPart_No.Text = "";
                        POD_vSource.Text = "";
                        POD_iUOM.Text = "";
                        POD_dUnit_Price.Text = "";
                        POD_vSpec.Text = "";
                        POD_vPacking_Std.Text = "";
                        textBox1.Text = "";
                        txtGrade.Text = "";
                        POD_dQty.Text = "";
                        txtTotalPrice.Text = "";
                        isLoadItem = false;
                        LoadItem();
                    }
                }
                catch { }
            }
        }

        private void POD_vPart_No_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (isLoadItem && POD_vPart_No.SelectedValue != null && !(POD_vPart_No.SelectedValue is DataRowView) && !string.IsNullOrEmpty(POD_vPart_No.SelectedValue.ToString()))
            {
                try
                {
                    DataTable dt = dbFunctions.getTable("pr_Get_PartNo_Details '" + POD_vPart_No.SelectedValue.ToString() + "'");
                    if (dt.Rows.Count > 0)
                    {
                        //POD_vSpec.Text = dt.Rows[0]["IM_PartName"].ToString();
                        POD_vSource.Text = dt.Rows[0]["IM_RMSource"].ToString();
                        txtGrade.Text = dt.Rows[0]["IM_PartName"].ToString();
                        UOM.Text = dt.Rows[0]["UM_UOM"].ToString();
                        textBox1.Text = dt.Rows[0]["IM_HSNCode"].ToString();
                        POD_vPacking_Std.Text = dt.Rows[0]["IM_PackingStandard"].ToString();
                        POD_dUnit_Price.Text = dt.Rows[0]["IM_Purchase_Price"].ToString();
                        PO_dExcise_Duty_Percent.Text = dt.Rows[0]["IM_GST_Percentage"].ToString();
                        PO_dVAT_CST_Percentage.Text = dt.Rows[0]["IM_GST_Percentage"].ToString();
                    }
                }
                catch { }
            }
        }

        private void POD_dQty_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = dbFunctions.Numeric_DecimalOnly(e.KeyChar, (TextBox)sender);
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button8_Click(object sender, EventArgs e)
        {
            Cursor.Current = Cursors.WaitCursor;
            dbFunctions.ExportExcel(dataGridView1);
            Cursor.Current = Cursors.Default;
        }

        private void PO_dExcise_Duty_Percent_TextChanged(object sender, EventArgs e)
        {
            calulate();
        }

        private void PO_dVAT_CST_Percentage_TextChanged(object sender, EventArgs e)
        {
            calulate();
        }

        private void label30_Click(object sender, EventArgs e)
        {

        }

        private void IM_Type_SelectedIndexChanged(object sender, EventArgs e)
        {
            //POD_dUnit_Price.Enabled = false;
            //POD_dUnit_Price.ReadOnly = true;

            POD_vSource.Enabled = false;
            POD_vSource.ReadOnly = true;



            txtGrade.Enabled = false;
            txtGrade.ReadOnly = true;



            if (IM_Type.Text.ToUpper().Equals("RM"))
            {
                //label21.Text = "Spec :";
                //label19.Text = "Grade :";
                label21.Text = "Part No :";
                label19.Text = "Part Name :";

            }

            if (IM_Type.Text.ToUpper().Equals("OTHERS"))
            {

                label21.Text = "Part :";
                label19.Text = "Name :";
                POD_dUnit_Price.Enabled = true;
                POD_dUnit_Price.ReadOnly = false;
                POD_vSource.Enabled = true;
                POD_vSource.ReadOnly = false;



                txtGrade.Enabled = true;
                txtGrade.ReadOnly = false;


                try
                {
                    DataTable dt = dbFunctions.getTable("pr_Get_Ohter_Metireals '" + PO_vSupplier_Name.SelectedValue.ToString() + "'");
                    POD_vPart_No.DataSource = dt;
                    POD_vPart_No.DisplayMember = "IM_PartNo";
                    POD_vPart_No.ValueMember = "IM_ID";
                    POD_vPart_No.SelectedIndex = -1;
                    isLoadItem = true;
                }
                catch
                {
                }



            }
            else
            {
                if (!IM_Type.Text.ToUpper().Equals("RM"))
                {
                    label21.Text = "Part :";
                    label19.Text = "Name :";
                }
                LoadItem();
                Get_Material_section();
            }
        }

            //POD_dUnit_Price.Enabled = false;
            //POD_dUnit_Price.ReadOnly = true;

            //POD_vSource.Enabled = false;
            //POD_vSource.ReadOnly = true;



            //txtGrade.Enabled = false;
            //txtGrade.ReadOnly = true;



            //if (IM_Type.Text.ToUpper().Equals("RM"))
            //{
            //    label21.Text = "Spec :";
            //    label19.Text = "Grade :";
            //    POD_dUnit_Price.Enabled = true;
            //    POD_dUnit_Price.ReadOnly = false;
            //    POD_vSource.Enabled = true;
            //    POD_vSource.ReadOnly = false;



            //    txtGrade.Enabled = true;
            //    txtGrade.ReadOnly = false;


            //    try
            //    {
            //        DataTable dt = dbFunctions.getTable("pr_Get_Ohter_Metireals '" + PO_vSupplier_Name.SelectedValue.ToString() + "','"+ IM_Type.SelectedValue.ToString() + "'");
            //        POD_vPart_No.DataSource = dt;
            //        POD_vPart_No.DisplayMember = "IM_PartNo";
            //        POD_vPart_No.ValueMember = "IM_ID";
            //        POD_vPart_No.SelectedIndex = -1;
            //        isLoadItem = true;
            //    }
            //    catch
            //    {
            //    }

            //}
            //if (IM_Type.Text.ToUpper().Equals("B/O"))
            //{
            //    label21.Text = "Part :";
            //    label19.Text = "Name :";
            //    POD_dUnit_Price.Enabled = true;
            //    POD_dUnit_Price.ReadOnly = false;
            //    POD_vSource.Enabled = true;
            //    POD_vSource.ReadOnly = false;



            //    txtGrade.Enabled = true;
            //    txtGrade.ReadOnly = false;


            //    try
            //    {
            //        DataTable dt = dbFunctions.getTable("pr_Get_Ohter_Metireals '" + PO_vSupplier_Name.SelectedValue.ToString() + "','" + IM_Type.SelectedValue.ToString() + "'");
            //        //DataTable dt = dbFunctions.getTable("pr_Get_Ohter_Metireals '" + PO_vSupplier_Name.SelectedValue.ToString() + "'");
            //        POD_vPart_No.DataSource = dt;
            //        POD_vPart_No.DisplayMember = "IM_PartNo";
            //        POD_vPart_No.ValueMember = "IM_ID";
            //        POD_vPart_No.SelectedIndex = -1;
            //        isLoadItem = true;
            //    }
            //    catch
            //    {
            //    }

            //}
            //if (IM_Type.Text.ToUpper().Equals("FG "))
            //{
            //    label21.Text = "Part :";
            //    label19.Text = "Name :";
            //    POD_dUnit_Price.Enabled = true;
            //    POD_dUnit_Price.ReadOnly = false;
            //    POD_vSource.Enabled = true;
            //    POD_vSource.ReadOnly = false;



            //    txtGrade.Enabled = true;
            //    txtGrade.ReadOnly = false;


            //    try
            //    {
            //        DataTable dt = dbFunctions.getTable("pr_Get_Ohter_Metireals '" + PO_vSupplier_Name.SelectedValue.ToString() + "','" + IM_Type.SelectedValue.ToString() + "'");
            //        //DataTable dt = dbFunctions.getTable("pr_Get_Ohter_Metireals '" + PO_vSupplier_Name.SelectedValue.ToString() + "'");
            //        POD_vPart_No.DataSource = dt;
            //        POD_vPart_No.DisplayMember = "IM_PartNo";
            //        POD_vPart_No.ValueMember = "IM_ID";
            //        POD_vPart_No.SelectedIndex = -1;
            //        isLoadItem = true;
            //    }
            //    catch
            //    {
            //    }

            //}
            //if (IM_Type.Text.ToUpper().Equals("SubPart"))
            //{
            //    label21.Text = "Spec :";
            //    label19.Text = "Grade :";
            //    POD_dUnit_Price.Enabled = true;
            //    POD_dUnit_Price.ReadOnly = false;
            //    POD_vSource.Enabled = true;
            //    POD_vSource.ReadOnly = false;



            //    txtGrade.Enabled = true;
            //    txtGrade.ReadOnly = false;


            //    try
            //    {

            //        DataTable dt = dbFunctions.getTable("pr_Get_Ohter_Metireals '" + PO_vSupplier_Name.SelectedValue.ToString() + "','" + IM_Type.SelectedValue.ToString() + "'");
            //       // DataTable dt = dbFunctions.getTable("pr_Get_Ohter_Metireals '" + PO_vSupplier_Name.SelectedValue.ToString() + "'");
            //        POD_vPart_No.DataSource = dt;
            //        POD_vPart_No.DisplayMember = "IM_PartNo";
            //        POD_vPart_No.ValueMember = "IM_ID";
            //        POD_vPart_No.SelectedIndex = -1;
            //        isLoadItem = true;
            //    }
            //    catch
            //    {
            //    }

            //}

            //if (IM_Type.Text.ToUpper().Equals("OTHERS"))
            //{

            //    label21.Text = "Part :";
            //    label19.Text = "Name :";
            //    POD_dUnit_Price.Enabled = true;
            //    POD_dUnit_Price.ReadOnly = false;
            //    POD_vSource.Enabled = true;
            //    POD_vSource.ReadOnly = false;



            //    txtGrade.Enabled = true;
            //    txtGrade.ReadOnly = false;


            //    try
            //    {
            //          DataTable dt = dbFunctions.getTable("pr_Get_Ohter_Metireals '" + PO_vSupplier_Name.SelectedValue.ToString() + "','"+ IM_Type.SelectedValue.ToString() + "'");
            //        //DataTable dt = dbFunctions.getTable("pr_Get_Ohter_Metireals '" + PO_vSupplier_Name.SelectedValue.ToString() + "'");
            //        POD_vPart_No.DataSource = dt;
            //        POD_vPart_No.DisplayMember = "IM_PartNo";
            //        POD_vPart_No.ValueMember = "IM_ID";
            //        POD_vPart_No.SelectedIndex = -1;
            //        isLoadItem = true;
            //    }
            //    catch
            //    {
            //    }



            //}
            //else 
            //{
            // label21.Text = "Part :";
            // label19.Text = "Name :";
            //}

            //try
            //{

            //    DataTable dt = dbFunctions.getTable("pr_Get_Ohter_Metireals '" + PO_vSupplier_Name.SelectedValue.ToString() + "','" + IM_Type.SelectedValue.ToString() + "'");
            //    // DataTable dt = dbFunctions.getTable("pr_Get_Ohter_Metireals '" + PO_vSupplier_Name.SelectedValue.ToString() + "'");
            //    POD_vPart_No.DataSource = dt;
            //    POD_vPart_No.DisplayMember = "IM_PartNo";
            //    POD_vPart_No.ValueMember = "IM_ID";
            //    POD_vPart_No.SelectedIndex = -1;
            //    isLoadItem = true;
            //}
            //catch
            //{
            //}
        

        private void button9_Click(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadPo_No();
        }

        private void PO_vPayment_Terms_TextChanged(object sender, EventArgs e)
        {

        }

        private void PO_dPO_Date_ValueChanged(object sender, EventArgs e)
        {
            if (isEditingPO) return;
            LoadPo_No();
            PO_vDelivery.Text = "Immediately";
               // "At our Factory located at Ayyanambakkam on or Before " + PO_dPO_Date.Value.AddDays(15).ToString("dd-MMM-yyyy");
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
           
            if (checkBox1.Checked == true)
            {
                try
                {
                    DataTable dt = dbFunctions.getTable("pr_GetMetireal_PartNoall '" + PO_vSupplier_Name.SelectedValue.ToString() + "', '"+ IM_Type.SelectedValue.ToString()+ "'");
                    POD_vPart_No.DataSource = dt;
                    POD_vPart_No.DisplayMember = "IM_PartNo";
                    POD_vPart_No.ValueMember = "IM_ID";
                    POD_vPart_No.SelectedIndex = -1;
                    isLoadItem = true;
                }
                catch
                {
                }
            }
            else
            {
                try
                {
                    DataTable dt = dbFunctions.getTable("pr_GetMetireal_PartNo '" + PO_vSupplier_Name.SelectedValue.ToString() + "'");
                    POD_vPart_No.DataSource = dt;
                    POD_vPart_No.DisplayMember = "IM_PartNo";
                    POD_vPart_No.ValueMember = "IM_ID";
                    POD_vPart_No.SelectedIndex = -1;
                    isLoadItem = true;
                }
                catch
                {
                }
            }
        }
        public void Get_Material_section()
        {

            if (checkBox1.Checked == true)
            {
                try
                {
                    DataTable dt = dbFunctions.getTable("pr_GetMetireal_PartNoall '" + PO_vSupplier_Name.SelectedValue.ToString() + "', '" + IM_Type.SelectedValue.ToString() + "'");
                    POD_vPart_No.DataSource = dt;
                    POD_vPart_No.DisplayMember = "IM_PartNo";
                    POD_vPart_No.ValueMember = "IM_ID";
                    POD_vPart_No.SelectedIndex = -1;
                    isLoadItem = true;
                }
                catch
                {
                }
            }
            else
            {
                try
                {
                    DataTable dt = dbFunctions.getTable("pr_GetMetireal_PartNo '" + PO_vSupplier_Name.SelectedValue.ToString() + "'");
                    POD_vPart_No.DataSource = dt;
                    POD_vPart_No.DisplayMember = "IM_PartNo";
                    POD_vPart_No.ValueMember = "IM_ID";
                    POD_vPart_No.SelectedIndex = -1;
                    isLoadItem = true;
                }
                catch
                {
                }
            }
        }
        private void PO_vPO_NO_TextChanged(object sender, EventArgs e)
        {

        }

        private void Label24_Click(object sender, EventArgs e)
        {

        }

        private void Label21_Click(object sender, EventArgs e)
        {

        }

        private void POD_vPacking_Std_TextChanged(object sender, EventArgs e)
        {
            //calulate();
        }

        private void POD_dUnit_Price_TextChanged(object sender, EventArgs e)
        {
            CalculateItemTotalPrice();
        }

        private void panel9_Paint(object sender, PaintEventArgs e)
        {

        }

        private void UOM_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox2.Checked)
            {
                if (IM_Type.Text.Trim().Equals("Out Source", StringComparison.OrdinalIgnoreCase))
                {
                    DataTable dt = dbFunctions.getTable(
                        "SELECT IM_ID, IM_PartNo " +
                        "FROM Item_Master " +
                        "WHERE IM_ApprovalStatus = 'Approved' " +
                        "AND IM_Type IN (1, 2) " +
                        "AND IM_Status = 'A'"
                    );

                    POD_vPart_No.DataSource = dt;
                    POD_vPart_No.DisplayMember = "IM_PartNo";
                    POD_vPart_No.ValueMember = "IM_ID";

                    isLoadItem = true;
                }
            }
        }
        public void clear()
        {
            ResetAllFields();
        }

        private string GetColVal(DataTable table, string colName)
        {
            if (table != null && table.Rows.Count > 0 && table.Columns.Contains(colName) && table.Rows[0][colName] != DBNull.Value)
            {
                return table.Rows[0][colName].ToString();
            }
            return "";
        }

        private string GetRowVal(DataRow row, string colName)
        {
            if (row != null && row.Table != null && row.Table.Columns.Contains(colName) && row[colName] != DBNull.Value)
            {
                return row[colName].ToString().Trim();
            }
            return "";
        }

        private void SelectComboValueOrText(ComboBox combo, string value, string idValue = null)
        {
            if (combo == null) return;

            string trimmedId = idValue != null ? idValue.ToString().Trim() : "";
            if (!string.IsNullOrEmpty(trimmedId) && trimmedId != "0" && combo.DataSource != null && !string.IsNullOrEmpty(combo.ValueMember))
            {
                try
                {
                    if (int.TryParse(trimmedId, out int intId))
                    {
                        combo.SelectedValue = intId;
                        if (combo.SelectedIndex >= 0) return;
                    }
                    combo.SelectedValue = trimmedId;
                    if (combo.SelectedIndex >= 0) return;
                }
                catch { }
            }

            string trimmedVal = value != null ? value.Trim() : "";
            if (!string.IsNullOrEmpty(trimmedVal))
            {
                int idx = combo.FindStringExact(trimmedVal);
                if (idx >= 0)
                {
                    combo.SelectedIndex = idx;
                    return;
                }

                if (combo.DataSource != null && !string.IsNullOrEmpty(combo.ValueMember))
                {
                    try
                    {
                        combo.SelectedValue = trimmedVal;
                        if (combo.SelectedIndex >= 0) return;
                    }
                    catch { }
                }

                combo.SelectedIndex = -1;
                combo.Text = trimmedVal;
            }
            else
            {
                combo.SelectedIndex = -1;
                combo.Text = "";
            }
        }

        private void comboBox1_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            
            try
            {
                if (Edit_POno.SelectedIndex < 0) return;
                string poId = getSelectedPoId();
                if (!string.IsNullOrEmpty(poId))
                {
                    isEditingPO = true;
                    DataTable dt = dbFunctions.getTable(
                        "SELECT PO_iID, PO_vPO_NO, PO_dPO_Date, PO_iSupplierID, PO_vSupplier_Name, PO_vSupplier_Address, " +
                        "PO_iAmendment_No, PO_dAmendment_Date, PO_vSupplier_Qtn_Ref, PO_vSupplier_Qtn_Date, " +
                        "PO_dSub_Total, PO_dFreight_Charge_Percentage, PO_dFreight_Charge, " +
                        "PO_dInsurence_Charge_Percentage, PO_dInsurence_Charge, PO_vGST_Type1, " +
                        "PO_dExcise_Duty_Percent, PO_dExcise_Duty_Amount, PO_vGST_Type2, " +
                        "PO_dVAT_CST_Percentage, PO_dVAR_CST_Amount, PO_dGrand_Total, " +
                        "PO_vFreight, PO_vMode_Of_Despatch, PO_vDelivery, PO_vPayment_Terms, " +
                        "PO_vInspection, PO_vWarrenty_Class, PO_Warranty, PO_Advance,PO_Discount " +
                        "PO_TestReport, PO_Insurance, PO_Applicable, PO_Potype, Qdate,PO_Currency_Type " +
                        "FROM Purchase_Order WHERE PO_iID = '" + poId.Replace("'", "''") + "' AND PO_vStatus = 'A'");
                    if (dt.Rows.Count > 0)
                    {
                        string poType = GetColVal(dt, "PO_Potype");
                        if (string.IsNullOrEmpty(poType))
                        {
                            poType = GetColVal(dt, "PO_type");
                        }
                        if (string.IsNullOrEmpty(poType))
                        {
                            string poNum = GetColVal(dt, "PO_vPO_NO");
                            if (poNum.Contains("_RM_")) poType = "RM";
                            else if (poNum.Contains("_PO_")) poType = "Others";
                        }
                        if (!string.IsNullOrEmpty(poType))
                        {
                            SelectComboValueOrText(PO_NO, poType);
                        }

                        string supplierId = GetColVal(dt, "PO_iSupplierID");
                        string supplierName = GetColVal(dt, "PO_vSupplier_Name");
                        SelectComboValueOrText(PO_vSupplier_Name, supplierName, supplierId);

                        string poAddress = GetColVal(dt, "PO_vSupplier_Address");
                        if (!string.IsNullOrEmpty(poAddress))
                        {
                            PO_vSupplier_Address.Text = poAddress;
                        }
                        PO_iAmendment_No.Text = GetColVal(dt, "PO_iAmendment_No");
                        PO_dAmendment_Date.Text = GetColVal(dt, "PO_dAmendment_Date");

                        string poDateStr = GetColVal(dt, "PO_dPO_Date");
                        if (DateTime.TryParse(poDateStr, out DateTime poDate))
                            PO_dPO_Date.Value = poDate;

                        PO_vPO_NO.Text = GetColVal(dt, "PO_vPO_NO");

                        PO_vSupplier_Qtn_Ref.Text = GetColVal(dt, "PO_vSupplier_Qtn_Ref");
                        string qtnDateStr = GetColVal(dt, "PO_vSupplier_Qtn_Date");
                        if (DateTime.TryParse(qtnDateStr, out DateTime qtnDate))
                            PO_vSupplier_Qtn_Date.Value = qtnDate;

                        Qdate.Text = GetColVal(dt, "Qdate");

                        PO_vFreight.Text = GetColVal(dt, "PO_vFreight");
                        PO_vMode_Of_Despatch.Text = GetColVal(dt, "PO_vMode_Of_Despatch");
                        PO_vDelivery.Text = GetColVal(dt, "PO_vDelivery");
                        PO_vPayment_Terms.Text = GetColVal(dt, "PO_vPayment_Terms");
                        PO_vInspection.Text = GetColVal(dt, "PO_vInspection");
                        PO_vWarrenty_Class.Text = GetColVal(dt, "PO_vWarrenty_Class");
                        Applicable.Text = GetColVal(dt, "PO_Applicable");
                        Warranty.Text = GetColVal(dt, "PO_Warranty");
                        TestReport.Text = GetColVal(dt, "PO_TestReport");
                        Insurance.Text = GetColVal(dt, "PO_Insurance");
                        Advance.Text = GetColVal(dt, "PO_Advance");
                        Currency.SelectedValue = GetColVal(dt, "PO_Currency_Type");
                        Discount.Text = GetColVal(dt, "PO_Discount");
                        string gstType1 = GetColVal(dt, "PO_vGST_Type1");
                        if (!string.IsNullOrEmpty(gstType1)) SelectComboValueOrText(PO_vGST_Type1, gstType1);
                        string gstType2 = GetColVal(dt, "PO_vGST_Type2");
                        if (!string.IsNullOrEmpty(gstType2)) SelectComboValueOrText(PO_vGST_Type2, gstType2);

                        // 1. Populate line items into the DataGridView first so TextChanged calculations use the loaded rows
                        dataGridView1.Rows.Clear();
                        DataTable dtItems = dbFunctions.getTable("SELECT POD.POD_vItem_ID, POD.POD_iType, POD.POD_vPart_Number, POD.POD_vPartName, POD.POD_vSpec, POD.POD_vSource, POD.POD_iUOM, POD.POD_vPacking_Std, POD.POD_dQty, POD.POD_dUnit_Price, POD.POD_dTotal_Amount, POD.POD_vHSNCode,POD.POD_Note, IM.IM_HSNCode, IM.IM_PartNo, IM.IM_PartName FROM Purchase_Order_Details POD LEFT OUTER JOIN Item_Master IM ON POD.POD_vItem_ID = IM.IM_ID WHERE POD.POD_PO_No = '" + poId.Replace("'", "''") + "' AND POD.POD_vStatus = 'A'");
                        for (int i = 0; i < dtItems.Rows.Count; i++)
                        {
                            DataRow itemRow = dtItems.Rows[i];
                            string dbPartNumber = GetRowVal(itemRow, "POD_vPart_Number");
                            string dbPartName = GetRowVal(itemRow, "POD_vPartName");
                            string dbSpec = GetRowVal(itemRow, "POD_vSpec");
                            string imPartNo = GetRowVal(itemRow, "IM_PartNo");
                            string imPartName = GetRowVal(itemRow, "IM_PartName");
                            string HSN_code = GetRowVal(itemRow, "POD_vHSNCode");

                            // pr_insert_Purchase_Order_Details writes @POD_vPart_Number into both POD_vPart_Number and POD_vPartName,
                            // and @POD_vSpec into POD_vSpec.
                            // Standard save() passes partName -> @POD_vPart_Number and partNo -> @POD_vSpec.
                            // If a row already has PartNo in POD_vPart_Number and PartName in POD_vSpec (matching Item_Master), keep it direct.
                            bool matchesDirectMaster = !string.IsNullOrEmpty(imPartNo)
                                && !string.IsNullOrEmpty(imPartName)
                                && !string.Equals(imPartNo, imPartName, StringComparison.OrdinalIgnoreCase)
                                && string.Equals(dbPartNumber, imPartNo, StringComparison.OrdinalIgnoreCase)
                                && string.Equals(dbSpec, imPartName, StringComparison.OrdinalIgnoreCase);

                            string displayPartNo;
                            string displayPartName;
                            if (matchesDirectMaster)
                            {
                                displayPartNo = dbPartNumber;
                                displayPartName = dbSpec;
                            }
                            else
                            {
                                displayPartNo = !string.IsNullOrEmpty(dbSpec)
                                    ? dbSpec
                                    : (!string.IsNullOrEmpty(imPartNo) ? imPartNo : dbPartNumber);

                                displayPartName = !string.IsNullOrEmpty(dbPartNumber)
                                    ? dbPartNumber
                                    : (!string.IsNullOrEmpty(dbPartName) ? dbPartName : imPartName);
                            }

                            int n = dataGridView1.Rows.Add();
                            dataGridView1["POD_vItem_ID", n].Value = itemRow["POD_vItem_ID"];
                            dataGridView1["POD_iType", n].Value = itemRow["POD_iType"];
                            dataGridView1["POD_vPart_Number", n].Value = displayPartNo;
                            dataGridView1["POD_vPartName", n].Value = displayPartName;
                            dataGridView1["POD_dQty1", n].Value = itemRow["POD_dQty"];
                            dataGridView1["POD_vSource1", n].Value = itemRow["POD_vSource"];
                            dataGridView1["POD_iUOM1", n].Value = itemRow["POD_iUOM"];
                            dataGridView1["POD_vPacking_Std1", n].Value = itemRow["POD_vPacking_Std"];
                            dataGridView1["POD_dUnit_Price1", n].Value = itemRow["POD_dUnit_Price"];
                            dataGridView1["txtTotalPrice1", n].Value = itemRow["POD_dTotal_Amount"];
                            dataGridView1["HSN Code", n].Value = itemRow["POD_vHSNCode"];
                            dataGridView1["Note", n].Value = itemRow["POD_Note"];
                        }

                        PO_dSub_Total.Text = GetColVal(dt, "PO_dSub_Total");
                        PO_dFreight_Charge_Percentage.Text = GetColVal(dt, "PO_dFreight_Charge_Percentage");
                        PO_dFreight_Charge.Text = GetColVal(dt, "PO_dFreight_Charge");
                        PO_dInsurence_Charge_Percentage.Text = GetColVal(dt, "PO_dInsurence_Charge_Percentage");
                        PO_dInsurence_Charge.Text = GetColVal(dt, "PO_dInsurence_Charge");
                        PO_dExcise_Duty_Percent.Text = GetColVal(dt, "PO_dExcise_Duty_Percent");
                        PO_dExcise_Duty_Amount.Text = GetColVal(dt, "PO_dExcise_Duty_Amount");
                        PO_dVAT_CST_Percentage.Text = GetColVal(dt, "PO_dVAT_CST_Percentage");
                        PO_dVAR_CST_Amount.Text = GetColVal(dt, "PO_dVAR_CST_Amount");
                        PO_dGrand_Total.Text = GetColVal(dt, "PO_dGrand_Total");

                        // Do NOT fetch line item into textboxes on load; show in grid only.
                        clearItemBoxes();
                        editRowIndex = -1;
                        button3.Text = "ADD";

                        button1.Text = "&Update";
                        button1.Enabled = true;
                    }
                }
                else
                {
                    isEditingPO = false;
                    button1.Text = "Submit For Approval";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error " + ex.Message);
            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Row selection is handled when user clicks EDIT button (button6)
        }

        private void button6_Click(object sender, EventArgs e)
        {
            try
            {
                int rowIndex = -1;
                if (dataGridView1.SelectedRows.Count > 0)
                {
                    rowIndex = dataGridView1.SelectedRows[0].Index;
                }
                else if (dataGridView1.CurrentRow != null)
                {
                    rowIndex = dataGridView1.CurrentRow.Index;
                }

                if (rowIndex >= 0 && rowIndex < dataGridView1.Rows.Count)
                {
                    DataGridViewRow row = dataGridView1.Rows[rowIndex];
                    if (row.Cells["POD_vPart_Number"].Value != null && !string.IsNullOrEmpty(row.Cells["POD_vPart_Number"].Value.ToString()))
                    {
                        editRowIndex = rowIndex;
                        bool prevLoadItem = isLoadItem;
                        try
                        {
                            isLoadItem = false;
                            string rowType = row.Cells["POD_iType"].Value != null ? row.Cells["POD_iType"].Value.ToString() : "";
                            bool typeChanged = !string.Equals(IM_Type.Text.Trim(), rowType.Trim(), StringComparison.OrdinalIgnoreCase);
                            SelectComboValueOrText(IM_Type, rowType);
                            if (!typeChanged || POD_vPart_No.DataSource == null)
                            {
                                IM_Type_SelectedIndexChanged(IM_Type, EventArgs.Empty);
                            }
                            // IM_Type_SelectedIndexChanged re-enables isLoadItem; suppress it so item values from the row are not overwritten
                            isLoadItem = false;

                            string partNoText = row.Cells["POD_vPart_Number"].Value != null ? row.Cells["POD_vPart_Number"].Value.ToString() : "";
                            string partNameText = row.Cells["POD_vPartName"].Value != null ? row.Cells["POD_vPartName"].Value.ToString() : "";
                            object itemIdObj = row.Cells["POD_vItem_ID"].Value;
                            string itemIdStr = itemIdObj != null ? itemIdObj.ToString().Trim() : "";
                            SelectComboValueOrText(POD_vPart_No, partNoText, itemIdStr);

                            POD_vPart_No.Text = partNoText;
                            txtGrade.Text = partNameText;
                            POD_vSource.Text = row.Cells["POD_vSource1"].Value != null ? row.Cells["POD_vSource1"].Value.ToString() : "";
                            string uomText = row.Cells["POD_iUOM1"].Value != null ? row.Cells["POD_iUOM1"].Value.ToString() : "";
                            SelectComboValueOrText(UOM, uomText);
                            POD_vPacking_Std.Text = row.Cells["POD_vPacking_Std1"].Value != null ? row.Cells["POD_vPacking_Std1"].Value.ToString() : "";

                            // Populate HSN Code for the edited item without overwriting the row's saved fields
                            textBox1.Text = row.Cells["HSN Code"].Value != null ? row.Cells["HSN Code"].Value.ToString() : "";
                            //if (!string.IsNullOrEmpty(itemIdStr) && itemIdStr != "0")
                            //{
                            //    try
                            //    {
                            //        DataTable dtPart = dbFunctions.getTable("pr_Get_PartNo_Details '" + itemIdStr.Replace("'", "''") + "'");
                            //        if (dtPart.Rows.Count > 0 && dtPart.Columns.Contains("IM_HSNCode") && dtPart.Rows[0]["IM_HSNCode"] != DBNull.Value)
                            //        {
                            //            //textBox1.Text = dtPart.Rows[0]["IM_HSNCode"].ToString();
                            //        }
                            //    }
                            //    catch { }
                            //}

                            // Set unit price first, then qty, so TextChanged will compute total price properly
                            POD_dUnit_Price.Text = row.Cells["POD_dUnit_Price1"].Value != null ? row.Cells["POD_dUnit_Price1"].Value.ToString() : "";
                            POD_dQty.Text = row.Cells["POD_dQty1"].Value != null ? row.Cells["POD_dQty1"].Value.ToString() : "";
                            POD_vTotal_Price.Text = row.Cells["txtTotalPrice1"].Value != null ? row.Cells["txtTotalPrice1"].Value.ToString() : "";

                            richTextBox1.Text = row.Cells["Note"].Value != null ? row.Cells["Note"].Value.ToString() : "";

                            button3.Text = "UPDATE";
                        }
                        finally
                        {
                            isLoadItem = POD_vPart_No.DataSource != null || prevLoadItem;
                        }
                    }
                }
                else
                {
                    MessageBox.Show("Please select an item from the grid to edit.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading row for edit: " + ex.Message);
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            clearItemBoxes();
            editRowIndex = -1;
            button3.Text = "ADD";
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            calulate();
        }
    }
}
