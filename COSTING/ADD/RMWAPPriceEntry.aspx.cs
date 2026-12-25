using System;
using System.Globalization;
using System.Web.UI;
using System.Data.SqlClient;
using System.Data;
using System.Configuration;
using System.Web.UI.WebControls;

public partial class COSTING_ADD_RMWAPPriceEntry : System.Web.UI.Page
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
    void SetMode()
    {
        if (mode == "ADD")
        {
            lblmsg.Text = "Add WAP Price";
            btnSubmit.Visible = true;
        }
        else if (mode == "EDIT")
        {
            lblmsg.Text = "Edit WAP Price";
            btnSubmit.Visible = true;
        }
        else if (mode == "VIEW")
        {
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
        string sql = "SELECT * FROM COSTING_RM_WAP_MASTER WHERE wapId=@id AND Esdelete=0";

        string sqlDetails = "select  ROW_NUMBER() OVER (ORDER BY I_CODENO) AS SrNo,	I_CODE, I_CODENO AS 	ItemCode, I_NAME AS 	ItemName ,   	Qty,	Amount,  rate AS 	WAP_Price  FROM COSTING_RM_WAP_MASTER INNER JOIN  COSTING_RM_WAP_DETAIL on COSTING_RM_WAP_MASTER.wapId=COSTING_RM_WAP_DETAIL.wapId INNER JOIN ITEM_MASTER ON I_CODE=Item WHERE COSTING_RM_WAP_MASTER.wapId='" + id + "' AND Esdelete=0";

        using (SqlConnection con = new SqlConnection(conString))
        using (SqlCommand cmd = new SqlCommand(sql, con))
        {
            cmd.Parameters.AddWithValue("@id", id);

            con.Open();

            SqlDataReader dr = cmd.ExecuteReader();

            if (dr.Read())
            {
                ViewState["wapId"] = dr["wapId"].ToString();
                txtFromDate.Text = Convert.ToDateTime(dr["fdate"]).ToString("dd MMM yyyy", CultureInfo.InvariantCulture);
                txtToDate.Text = Convert.ToDateTime(dr["tdate"]).ToString("dd MMM yyyy", CultureInfo.InvariantCulture);

                DataTable dtDetail = CommonClasses.Execute(sqlDetails);
                gvProcess.DataSource = dtDetail;
                gvProcess.DataBind();
                //chkActive.Checked = Convert.ToBoolean(dr["Active"]);
            }
            else
            {
                Response.Redirect("~/COSTING/VIEW/RMWAPPrice.aspx");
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
                string sql = @"INSERT INTO COSTING_RM_WAP_MASTER ( fdate,tdate,companyCode,  Esdelete, modify, Active, createdby) OUTPUT INSERTED.wapId
                                                         VALUES  ( @fdate,@tdate,@companyCode , 0, 0, 1, @createdby)";
                int wapId = 0;
                using (SqlCommand cmd = new SqlCommand(sql, con, trans))
                {
                    cmd.Parameters.AddWithValue("@companyCode", companyCode);
                    cmd.Parameters.AddWithValue("@fdate", txtFromDate.Text);
                    cmd.Parameters.AddWithValue("@tdate", txtToDate.Text);
                    int createdby = 0;
                    if (Session["UserCode"] != null)
                        int.TryParse(Session["UserCode"].ToString(), out createdby);

                    cmd.Parameters.AddWithValue("@createdby", createdby);
                    wapId = Convert.ToInt32(cmd.ExecuteScalar());
                    string detailSql = @" INSERT INTO COSTING_RM_WAP_DETAIL  ( wapId,  Item,  qty, amount,  rate   )
                                            VALUES   ( @wapId,  @Item,  @qty,  @amount,  @rate  )";

                    foreach (GridViewRow row in gvProcess.Rows)
                    {
                        if (row.RowType == DataControlRowType.DataRow)
                        {
                            // Read GridView BoundField values
                            int I_CODE = Convert.ToInt32(gvProcess.DataKeys[row.RowIndex].Value);

                            decimal qty = Convert.ToDecimal(Server.HtmlDecode(row.Cells[4].Text));

                            decimal amount = Convert.ToDecimal(Server.HtmlDecode(row.Cells[5].Text));

                            decimal rate = Convert.ToDecimal(Server.HtmlDecode(row.Cells[6].Text));

                            using (SqlCommand cmdDetail = new SqlCommand(detailSql, con, trans))
                            {
                                cmdDetail.Parameters.AddWithValue("@wapId", wapId);
                                cmdDetail.Parameters.AddWithValue("@Item", I_CODE);
                                cmdDetail.Parameters.AddWithValue("@qty", qty);
                                cmdDetail.Parameters.AddWithValue("@amount", amount);
                                cmdDetail.Parameters.AddWithValue("@rate", rate);

                                cmdDetail.ExecuteNonQuery();
                            }
                        }
                    }
                    string updateSql = @"  UPDATE COSTING_RM_WAP_MASTER  SET Active = 0 WHERE wapId <> @wapId ";

                    using (SqlCommand updatecmd = new SqlCommand(updateSql, con, trans))
                    {
                        updatecmd.Parameters.AddWithValue("@wapId", wapId);
                        updatecmd.ExecuteNonQuery();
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

            Response.Redirect("~/COSTING/VIEW/RMWAPPrice.aspx");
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
                DataTable dtOld = CommonClasses.Execute("select   	Item,    	Qty,	Amount,  rate AS 	WAP_Price  FROM COSTING_RM_WAP_MASTER INNER JOIN  COSTING_RM_WAP_DETAIL on COSTING_RM_WAP_MASTER.wapId=COSTING_RM_WAP_DETAIL.wapId WHERE    Esdelete=0   AND  COSTING_RM_WAP_MASTER.wapId='" + ViewState["wapId"].ToString() + "'");

                string updateSql = @"  delete from COSTING_RM_WAP_DETAIL  WHERE wapId = @wapId ";

                using (SqlCommand updatecmd = new SqlCommand(updateSql, con, trans))
                {
                    updatecmd.Parameters.AddWithValue("@wapId", ViewState["wapId"].ToString());
                    updatecmd.ExecuteNonQuery();
                }

                string detailSql = @" INSERT INTO COSTING_RM_WAP_DETAIL  ( wapId,  Item,  qty, amount,  rate   )    VALUES   ( @wapId,  @Item,  @qty,  @amount,  @rate  )";

                foreach (GridViewRow row in gvProcess.Rows)
                {
                    if (row.RowType == DataControlRowType.DataRow)
                    {
                        // Read GridView BoundField values
                        int I_CODE = Convert.ToInt32(gvProcess.DataKeys[row.RowIndex].Value);

                        decimal qty = Convert.ToDecimal(Server.HtmlDecode(row.Cells[4].Text));

                        decimal amount = Convert.ToDecimal(Server.HtmlDecode(row.Cells[5].Text));

                        decimal rate = Convert.ToDecimal(Server.HtmlDecode(row.Cells[6].Text));

                        using (SqlCommand cmdDetail = new SqlCommand(detailSql, con, trans))
                        {
                            cmdDetail.Parameters.AddWithValue("@wapId", ViewState["wapId"].ToString());
                            cmdDetail.Parameters.AddWithValue("@Item", I_CODE);
                            cmdDetail.Parameters.AddWithValue("@qty", qty);
                            cmdDetail.Parameters.AddWithValue("@amount", amount);
                            cmdDetail.Parameters.AddWithValue("@rate", rate);

                            cmdDetail.ExecuteNonQuery();
                        }
                    }
                }



                trans.Commit();
                DataTable dtNew = CommonClasses.Execute("select   	Item,    	Qty,	Amount,  rate AS 	WAP_Price  FROM COSTING_RM_WAP_MASTER INNER JOIN  COSTING_RM_WAP_DETAIL on COSTING_RM_WAP_MASTER.wapId=COSTING_RM_WAP_DETAIL.wapId WHERE    Esdelete=0   AND  COSTING_RM_WAP_MASTER.wapId='" + ViewState["wapId"].ToString() + "'");

                AuditTrail.SaveDifferences(con, trans, dtOld, dtNew, Session["UserCode"].ToString(), Session["UserName"].ToString(), "RM WAP Price Master", this.Page.Title, "COSTING_RM_WAP_MASTER", ViewState["wapId"].ToString());


            }
            catch
            {
                trans.Rollback();
                throw;
            }
        }
        Response.Redirect("~/COSTING/VIEW/RMWAPPrice.aspx");
    }

    // CANCEL BUTTON
    protected void btnCancel_Click(object sender, EventArgs e)
    {
        ModalPopupPrintSelection.Show();
    }


    // CONFIRM CANCEL
    protected void btnOk_Click(object sender, EventArgs e)
    {
        SetDefaultDates();
        UpdatePanelDates.Update();
        UpdatePanel27.Update();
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
        SqlParameter[] par1 = new SqlParameter[3];
        par1[0] = new SqlParameter("@type", "WAP");
        par1[1] = new SqlParameter("@OpeningDate", Convert.ToDateTime(txtFromDate.Text).ToString("dd/MMM/yyyy"));
        par1[2] = new SqlParameter("@Enddate", Convert.ToDateTime(txtToDate.Text).ToString("dd/MMM/yyyy"));



        DataTable dt = DL_DBAccess.SelectData("getRawPurchaseData", par1) ?? new DataTable();

        gvProcess.DataSource = dt;
        gvProcess.DataBind();

    }
}