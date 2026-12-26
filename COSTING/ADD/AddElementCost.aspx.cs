using System;
using System.Globalization;
using System.Web.UI;
using System.Data.SqlClient;
using System.Data;
using System.Configuration;
using System.Web.UI.WebControls;


public partial class COSTING_ADD_AddElementCost : System.Web.UI.Page
{
    string mode = "";
    static string right = "";
    private readonly DatabaseAccessLayer DL_DBAccess = new DatabaseAccessLayer();
    string conString = ConfigurationManager.ConnectionStrings["CONNECT_TO_ERP"].ConnectionString;
    protected void Page_Load(object sender, EventArgs e)
    {
        mode = Request.QueryString["mode"];
        if (!IsPostBack)
        {
            loadProcess(); loadPlant();
            SetDefaultDates();
            if (mode == "ADD")
            {
            }
            else if (mode == "EDIT" || mode == "VIEW")
            {
                if (Request.QueryString["id"] != null)
                {
                    LoadData(Request.QueryString["id"]);
                }
            }

            SetMode();
        }
    }


    void loadProcess()
    {
        DataTable dt = new DataTable();
        dt = CommonClasses.Execute("SELECT PROCESSID,NAME FROM COSTING_PROCESS_MASTER WHERE ESDELETE=0 AND ACTIVE=1");

    }

    void loadPlant()
    {
        DataTable dt = new DataTable();
        dt = CommonClasses.Execute("select  top 4 PLANT_ID,PLANT_NAME from PLANT_MASTER order by PLANT_ID ");
        ddlPlant.DataSource = dt;
        ddlPlant.DataTextField = "PLANT_NAME";
        ddlPlant.DataValueField = "PLANT_ID";
        ddlPlant.DataBind();
        ddlPlant.Items.Insert(0, new ListItem("Select Plant", "0"));
    }
    void SetMode()
    {
        if (mode == "ADD")
        {
            lblmsg.Text = "Add WAP Price";
            btnSubmit.Visible = true;
        }
        else if (mode == "EDIT")
        {
            gvProcess.Enabled = true;
            lblmsg.Text = "Edit WAP Price";
            btnSubmit.Visible = true;
        }
        else if (mode == "VIEW")
        {
            gvProcess.Enabled = false;
            lblmsg.Text = "View WAP Price";
            btnSubmit.Visible = false;


        }
    }

    // DEFAULT DATES
    private void SetDefaultDates()
    {
        txtFromDate.Text = DateTime.Now.ToString("dd MMM yyyy", CultureInfo.InvariantCulture);

        txtToDate.Text = DateTime.Now.ToString("dd MMM yyyy", CultureInfo.InvariantCulture);
        txtFromDate.Enabled = false;
        txtToDate.Enabled = false;
        PanelMsg.Visible = false;
    }


    // SAVE BUTTON
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        DateTime FromDate;
        DateTime ToDate;

        bool IsFromDateValid = DateTime.TryParseExact(txtFromDate.Text.Trim(), "dd MMM yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out FromDate);

        bool IsToDateValid = DateTime.TryParseExact(txtToDate.Text.Trim(), "dd MMM yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out ToDate);


        // VALIDATE FROM DATE
        if (!IsFromDateValid)
        {
            ShowMessage("Please select valid From Date.");
            return;
        }


        // VALIDATE TO DATE
        if (!IsToDateValid)
        {
            ShowMessage("Please select valid To Date.");
            return;
        }


        // VALIDATE DATE RANGE
        if (FromDate > ToDate)
        {
            ShowMessage("From Date cannot be greater than To Date.");
            return;
        }


        // SAVE YOUR DATABASE RECORD HERE
        // Example:
        //
        // SaveWAPPrice(FromDate, ToDate);

        int companyCode = Convert.ToInt32(Session["CompanyCode"]);
        if (mode == "ADD")
        {
            InsertData(companyCode);
        }
        else if (mode == "EDIT")
        {
            UpdateData(companyCode);
        }

    }

    void LoadData(string id)
    {
        Button1.Visible = false;
        string sql = "SELECT * FROM COSTING_ELEMENT_COST_MASTER WHERE elementCostdId=@elementCostdId AND Esdelete=0";

        string sqlDetails = @"   select ROW_NUMBER() OVER (ORDER BY COSTING_ELEMENT_COST_DETAIL.elementid) AS SrNo, COSTING_ELEMENT_COST_DETAIL.elementid,Name,type, COSTING_ELEMENT_COST_DETAIL.rate,unit ,I_UOM_NAME AS unitName,  COSTING_ELEMENT_COST_DETAIL.cost AS Cost from COSTING_ELEMENT_COST_DETAIL  INNER JOIN  COSTING_ELEMENT_MASTER
 on COSTING_ELEMENT_COST_DETAIL.elementId=COSTING_ELEMENT_MASTER.elementId
 inner join ITEM_UNIT_MASTER ON unit=I_UOM_CODE  WHERE  elementCostdId='" + id + "'  ";

        using (SqlConnection con = new SqlConnection(conString))
        using (SqlCommand cmd = new SqlCommand(sql, con))
        {
            cmd.Parameters.AddWithValue("@elementCostdId", id);
            con.Open();
            SqlDataReader dr = cmd.ExecuteReader();

            if (dr.Read())
            {
                ViewState["elementCostdId"] = dr["elementCostdId"].ToString();
                txtFromDate.Text = Convert.ToDateTime(dr["Entrydate"]).ToString("dd MMM yyyy", CultureInfo.InvariantCulture);
                txtEntryNo.Text = dr["EntryNo"].ToString();

                ddlPlant.SelectedValue = dr["PlantId"].ToString();

                ddlPlant.Enabled = false;
                DataTable dtDetail = CommonClasses.Execute(sqlDetails);
                gvProcess.DataSource = dtDetail;
                gvProcess.DataBind();
                //chkActive.Checked = Convert.ToBoolean(dr["Active"]);
            }
            else
            {
                Response.Redirect("~/COSTING/VIEW/ViewElementCost.aspx");
            }

            dr.Close();
        }
    }
    void InsertData(int companyCode)
    {
        using (SqlConnection con = new SqlConnection(conString))
        {
            con.Open();
            SqlTransaction trans = con.BeginTransaction();
            try
            {
                DataTable dtnumber = CommonClasses.Execute(
                   "SELECT ISNULL(MAX(EntryNo),0)+1 AS EntryNo FROM COSTING_ELEMENT_COST_MASTER WHERE companyCode='" + Session["CompanyCode"] + "'");
                string No = CommonClasses.GenBillNo(Convert.ToInt32(dtnumber.Rows[0]["EntryNo"]));

                string sql = @"INSERT INTO COSTING_ELEMENT_COST_MASTER ( Entrydate,EntryNo,PlantId,companyCode,  Esdelete, modify,  createdby) OUTPUT INSERTED.elementCostdId
                                                         VALUES  ( @Entrydate,@EntryNo,@PlantId,@companyCode , 0, 0,  @createdby)";
                int pkid = 0;
                using (SqlCommand cmd = new SqlCommand(sql, con, trans))
                {
                    cmd.Parameters.AddWithValue("@companyCode", companyCode);
                    cmd.Parameters.AddWithValue("@EntryNo", No);
                    cmd.Parameters.AddWithValue("@Entrydate", txtFromDate.Text);
                    cmd.Parameters.AddWithValue("@PlantId", ddlPlant.SelectedValue);

                    int createdby = 0;
                    if (Session["UserCode"] != null)
                        int.TryParse(Session["UserCode"].ToString(), out createdby);

                    cmd.Parameters.AddWithValue("@createdby", createdby);
                    pkid = Convert.ToInt32(cmd.ExecuteScalar());
                    string detailSql = @" INSERT INTO COSTING_ELEMENT_COST_DETAIL  ( elementCostdId,  elementId,  rate, cost    )
                                            VALUES   ( @elementCostdId,  @elementId,  @rate,  @cost   )";

                    foreach (GridViewRow row in gvProcess.Rows)
                    {
                        if (row.RowType == DataControlRowType.DataRow)
                        {
                            // Read GridView BoundField values
                            int I_CODE = Convert.ToInt32(gvProcess.DataKeys[row.RowIndex].Value);
                            decimal qty = Convert.ToDecimal(Server.HtmlDecode(row.Cells[4].Text));

                            TextBox txtActProd = (TextBox)row.FindControl("txtCost");
                            decimal actualProd = 0;
                            if (txtActProd.Text.Trim() != "")
                            {
                                decimal.TryParse(txtActProd.Text.Trim(), out actualProd);
                            }

                            using (SqlCommand cmdDetail = new SqlCommand(detailSql, con, trans))
                            {
                                cmdDetail.Parameters.AddWithValue("@elementCostdId", pkid);
                                cmdDetail.Parameters.AddWithValue("@elementId", I_CODE);
                                cmdDetail.Parameters.AddWithValue("@rate", qty);
                                cmdDetail.Parameters.AddWithValue("@cost", actualProd);
                                cmdDetail.ExecuteNonQuery();
                            }
                        }
                    }

                    // STEP 3: COMMIT TRANSACTION
                    trans.Commit();

                }
            }

            catch
            {
                trans.Rollback();
                throw;
            }

            Response.Redirect("~/COSTING/VIEW/ViewElementCost.aspx");
        }
    }

    void UpdateData(int companyCode)
    {

        using (SqlConnection con = new SqlConnection(conString))
        {
            con.Open();
            SqlTransaction trans = con.BeginTransaction();
            try
            {

                string updateSql = @"  delete from COSTING_ELEMENT_COST_DETAIL  WHERE elementCostdId = @elementCostdId ";

                using (SqlCommand updatecmd = new SqlCommand(updateSql, con, trans))
                {
                    updatecmd.Parameters.AddWithValue("@elementCostdId", ViewState["elementCostdId"].ToString());
                    updatecmd.ExecuteNonQuery();
                }

                string detailSql = @" INSERT INTO COSTING_ELEMENT_COST_DETAIL  ( elementCostdId,  elementId,  rate, cost    )
                                            VALUES   ( @elementCostdId,  @elementId,  @rate,  @cost   )";

                foreach (GridViewRow row in gvProcess.Rows)
                {
                    if (row.RowType == DataControlRowType.DataRow)
                    {
                        // Read GridView BoundField values
                        int I_CODE = Convert.ToInt32(gvProcess.DataKeys[row.RowIndex].Value);
                        decimal qty = Convert.ToDecimal(Server.HtmlDecode(row.Cells[4].Text));

                        TextBox txtActProd = (TextBox)row.FindControl("txtCost");
                        decimal actualProd = 0;
                        if (txtActProd.Text.Trim() != "")
                        {
                            decimal.TryParse(txtActProd.Text.Trim(), out actualProd);
                        }

                        using (SqlCommand cmdDetail = new SqlCommand(detailSql, con, trans))
                        {
                            cmdDetail.Parameters.AddWithValue("@elementCostdId", ViewState["elementCostdId"].ToString());
                            cmdDetail.Parameters.AddWithValue("@elementId", I_CODE);
                            cmdDetail.Parameters.AddWithValue("@rate", qty);
                            cmdDetail.Parameters.AddWithValue("@cost", actualProd);
                            cmdDetail.ExecuteNonQuery();
                        }
                    }
                }


                trans.Commit();


            }
            catch
            {
                trans.Rollback();
                throw;
            }
        }
        Response.Redirect("~/COSTING/VIEW/ViewElementCost.aspx");
    }

    // CANCEL BUTTON
    protected void btnCancel_Click(object sender, EventArgs e)
    {
        //ModalPopupPrintSelection.Show();
        Response.Redirect("~/COSTING/VIEW/ViewElementCost.aspx");
    }


    // CONFIRM CANCEL
    protected void btnOk_Click(object sender, EventArgs e)
    {
        SetDefaultDates();
        //UpdatePanelDates.Update();
        // UpdatePanel27.Update();
        UpdatePanel28.Update();
    }


    // CLOSE CANCEL POPUP
    protected void btnCancel1_Click(object sender, EventArgs e)
    {
        ModalPopupPrintSelection.Hide();
    }


    // CLOSE PAGE
    protected void btnClose_Click(object sender, EventArgs e)
    {
        Response.Redirect("~/Default.aspx");
    }


    // DISPLAY MESSAGE
    private void ShowMessage(string Message)
    {
        lblmsg.Text = Message;
        PanelMsg.Visible = true;
        UpdatePanel27.Update();
    }

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        BindGrid();
    }
    void BindGrid()
    {



        DataTable dt = CommonClasses.Execute("  select ROW_NUMBER() OVER (ORDER BY elementid) AS SrNo, elementid,Name,type, rate,unit ,I_UOM_NAME AS unitName, 0 AS Cost from COSTING_ELEMENT_MASTER  inner join ITEM_UNIT_MASTER ON unit=I_UOM_CODE WHERE  Esdelete=0 AND Active=1");

        gvProcess.DataSource = dt;
        gvProcess.DataBind();

    }
}
