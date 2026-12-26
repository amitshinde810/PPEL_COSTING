using System;
using System.Globalization;
using System.Web.UI;
using System.Data.SqlClient;
using System.Data;
using System.Configuration;
using System.Web.UI.WebControls;

public partial class COSTING_ADD_AddProcessCost : System.Web.UI.Page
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
        ddlProcess.DataSource = dt;
        ddlProcess.DataTextField = "NAME";
        ddlProcess.DataValueField = "PROCESSID";
        ddlProcess.DataBind();
        ddlProcess.Items.Insert(0, new ListItem("Select Process", "0"));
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
        string sql = "SELECT * FROM COSTING_PROCESS_PRODUCTION_MASTER WHERE ProcessProdId=@ProcessProdId AND Esdelete=0";

        string sqlDetails = " select  ROW_NUMBER() OVER (ORDER BY I_CODENO) AS SrNo,	I_CODE, I_CODENO AS 	ItemCode, I_NAME AS 	ItemName , stdprod ,actProd AS ActProd from COSTING_PROCESS_PRODUCTION_DETAIL inner join ITEM_MASTER on Item=I_CODE  WHERE  ProcessProdId='" + id + "'  ";

        using (SqlConnection con = new SqlConnection(conString))
        using (SqlCommand cmd = new SqlCommand(sql, con))
        {
            cmd.Parameters.AddWithValue("@ProcessProdId", id);
            con.Open();
            SqlDataReader dr = cmd.ExecuteReader();

            if (dr.Read())
            {
                ViewState["ProcessProdId"] = dr["ProcessProdId"].ToString();
                txtFromDate.Text = Convert.ToDateTime(dr["Entrydate"]).ToString("dd MMM yyyy", CultureInfo.InvariantCulture);
                txtEntryNo.Text = dr["EntryNo"].ToString();
                ddlProcess.SelectedValue = dr["ProcessId"].ToString();
                ddlPlant.SelectedValue = dr["PlantId"].ToString();
                ddlProcess.Enabled = false;
                ddlPlant.Enabled = false;
                DataTable dtDetail = CommonClasses.Execute(sqlDetails);
                gvProcess.DataSource = dtDetail;
                gvProcess.DataBind();
                //chkActive.Checked = Convert.ToBoolean(dr["Active"]);
            }
            else
            {
                Response.Redirect("~/COSTING/VIEW/ViewProcessCost.aspx");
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
                   "SELECT ISNULL(MAX(EntryNo),0)+1 AS EntryNo FROM COSTING_PROCESS_PRODUCTION_MASTER WHERE companyCode='" + Session["CompanyCode"] + "'");
                string No = CommonClasses.GenBillNo(Convert.ToInt32(dtnumber.Rows[0]["EntryNo"]));


                string sql = @"INSERT INTO COSTING_PROCESS_PRODUCTION_MASTER ( Entrydate,EntryNo,ProcessId,PlantId,companyCode,  Esdelete, modify,  createdby) OUTPUT INSERTED.ProcessProdId
                                                         VALUES  ( @Entrydate,@EntryNo,@ProcessId,@PlantId,@companyCode , 0, 0,  @createdby)";
                int pkid = 0;
                using (SqlCommand cmd = new SqlCommand(sql, con, trans))
                {
                    cmd.Parameters.AddWithValue("@companyCode", companyCode);
                    cmd.Parameters.AddWithValue("@EntryNo", No);
                    cmd.Parameters.AddWithValue("@Entrydate", txtFromDate.Text);
                    cmd.Parameters.AddWithValue("@ProcessId", ddlProcess.SelectedValue);
                    cmd.Parameters.AddWithValue("@PlantId", ddlPlant.SelectedValue);

                    int createdby = 0;
                    if (Session["UserCode"] != null)
                        int.TryParse(Session["UserCode"].ToString(), out createdby);

                    cmd.Parameters.AddWithValue("@createdby", createdby);
                    pkid = Convert.ToInt32(cmd.ExecuteScalar());
                    string detailSql = @" INSERT INTO COSTING_PROCESS_PRODUCTION_DETAIL  ( ProcessProdId,  Item,  stdProd, actProd    )
                                            VALUES   ( @ProcessProdId,  @Item,  @stdProd,  @actProd   )";

                    foreach (GridViewRow row in gvProcess.Rows)
                    {
                        if (row.RowType == DataControlRowType.DataRow)
                        {
                            // Read GridView BoundField values
                            int I_CODE = Convert.ToInt32(gvProcess.DataKeys[row.RowIndex].Value);
                            decimal qty = Convert.ToDecimal(Server.HtmlDecode(row.Cells[4].Text));

                            TextBox txtActProd = (TextBox)row.FindControl("txtActProd");

                            decimal actualProd = 0;

                            if (txtActProd.Text.Trim() != "")
                            {
                                decimal.TryParse(txtActProd.Text.Trim(), out actualProd);
                            }

                            using (SqlCommand cmdDetail = new SqlCommand(detailSql, con, trans))
                            {
                                cmdDetail.Parameters.AddWithValue("@ProcessProdId", pkid);
                                cmdDetail.Parameters.AddWithValue("@Item", I_CODE);
                                cmdDetail.Parameters.AddWithValue("@stdProd", qty);
                                cmdDetail.Parameters.AddWithValue("@actProd", actualProd);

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

            Response.Redirect("~/COSTING/VIEW/ViewProcessCost.aspx");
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

                string updateSql = @"  delete from COSTING_PROCESS_PRODUCTION_DETAIL  WHERE ProcessProdId = @ProcessProdId ";

                using (SqlCommand updatecmd = new SqlCommand(updateSql, con, trans))
                {
                    updatecmd.Parameters.AddWithValue("@ProcessProdId", ViewState["ProcessProdId"].ToString());
                    updatecmd.ExecuteNonQuery();
                }

                string detailSql = @" INSERT INTO COSTING_PROCESS_PRODUCTION_DETAIL  ( ProcessProdId,  Item,  stdProd, actProd    )
                                            VALUES   ( @ProcessProdId,  @Item,  @stdProd,  @actProd   )";

                foreach (GridViewRow row in gvProcess.Rows)
                {
                    if (row.RowType == DataControlRowType.DataRow)
                    {
                        // Read GridView BoundField values
                        int I_CODE = Convert.ToInt32(gvProcess.DataKeys[row.RowIndex].Value);
                        decimal qty = Convert.ToDecimal(Server.HtmlDecode(row.Cells[4].Text));

                        TextBox txtActProd = (TextBox)row.FindControl("txtActProd");

                        decimal actualProd = 0;

                        if (txtActProd.Text.Trim() != "")
                        {
                            decimal.TryParse(txtActProd.Text.Trim(), out actualProd);
                        }

                        using (SqlCommand cmdDetail = new SqlCommand(detailSql, con, trans))
                        {
                            cmdDetail.Parameters.AddWithValue("@ProcessProdId", ViewState["ProcessProdId"].ToString());
                            cmdDetail.Parameters.AddWithValue("@Item", I_CODE);
                            cmdDetail.Parameters.AddWithValue("@stdProd", qty);
                            cmdDetail.Parameters.AddWithValue("@actProd", actualProd);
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
        Response.Redirect("~/COSTING/VIEW/ViewProcessCost.aspx");
    }

    // CANCEL BUTTON
    protected void btnCancel_Click(object sender, EventArgs e)
    {
        //ModalPopupPrintSelection.Show();
        Response.Redirect("~/COSTING/VIEW/ViewProcessCost.aspx");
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



        DataTable dt = CommonClasses.Execute("select  ROW_NUMBER() OVER (ORDER BY I_CODENO) AS SrNo,	I_CODE, I_CODENO AS 	ItemCode, I_NAME AS 	ItemName , stdprod ,0 AS ActProd from COSTING_STD_PROD_MASTER  INNER JOIN ITEM_MASTER ON item=I_CODE where processid='" + ddlProcess.SelectedValue + "' AND Esdelete=0 AND Active=1");

        gvProcess.DataSource = dt;
        gvProcess.DataBind();

    }
}