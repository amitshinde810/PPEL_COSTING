using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

public partial class COSTING_VIEW_StdProdMaster : System.Web.UI.Page
{
    static string right = "";
    string conString = ConfigurationManager.ConnectionStrings["CONNECT_TO_ERP"].ConnectionString;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            right = CommonClasses.GetUserRightsForMenu(Convert.ToInt32(Session["UserCode"]).ToString(), "351");
            if (int.Parse(right.Substring(1, 1)) == 0)
            {
                lblMsg.Text = "You Have No Rights For View";
                return;
            }
            BindGrid();
        }
    }

    void BindGrid()
    {
        string sql = "SELECT  ROW_NUMBER() OVER (ORDER BY stdProdid DESC) AS SrNo, stdProdid, COSTING_PROCESS_MASTER.Name AS ProcessName,COSTING_STD_PROD_MASTER.createddate,COSTING_STD_PROD_MASTER.stdprod ,COSTING_STD_PROD_MASTER.processid, I_CODENO +' '+I_NAME AS I_CODENO, item,COSTING_STD_PROD_MASTER.companyCode,  COSTING_STD_PROD_MASTER.modify,   COSTING_STD_PROD_MASTER.createdby ,UM_NAME ,I_NAME  " +
                     "FROM COSTING_STD_PROD_MASTER INNER JOIN USER_MASTER ON UM_CODE=COSTING_STD_PROD_MASTER.createdby   INNER JOIN ITEM_MASTER ON I_CODE=item  INNER JOIN COSTING_PROCESS_MASTER ON COSTING_PROCESS_MASTER.processid=COSTING_STD_PROD_MASTER.processid   WHERE COSTING_STD_PROD_MASTER.Esdelete=0  ";

        if (txtSearch.Text.Trim() != "")
        {
            sql = "  AND (Name LIKE @Search OR   I_NAME LIKE @Search) ";
        }

        sql = sql + " ORDER BY COSTING_STD_PROD_MASTER.stdProdid DESC ";
        using (SqlConnection con = new SqlConnection(conString))
        using (SqlCommand cmd = new SqlCommand(sql, con))
        {
            if (txtSearch.Text.Trim() != "")
            {
                cmd.Parameters.AddWithValue("@Search", "%" + txtSearch.Text.Trim() + "%");
            }

            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                gvProcess.DataSource = dt;
                gvProcess.DataBind();
            }
        }
    }

    protected void btnAdd_Click(object sender, EventArgs e)
    {
        if (int.Parse(right.Substring(3, 1)) == 0)
        {
            lblMsg.Text = "You Have No Rights For Add New";
            return;
        }
        else
        {
            Response.Redirect("~/COSTING/ADD/StdProdMasterEntry.aspx?mode=ADD");
        }
    }

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        BindGrid();
    }

    protected void btnClear_Click(object sender, EventArgs e)
    {
        txtSearch.Text = "";
        BindGrid();
    }

    protected void gvProcess_RowCommand(object sender, System.Web.UI.WebControls.GridViewCommandEventArgs e)
    {
        try
        {
            int processid;

            if (!int.TryParse(Convert.ToString(e.CommandArgument), out processid))
                return;

            if (e.CommandName == "VIEW")
            {
                if (int.Parse(right.Substring(1, 1)) == 0)
                {
                    lblMsg.Text = "You Have No Rights For Add New";
                    return;
                }
                else
                {
                    Response.Redirect("~/COSTING/ADD/StdProdMasterEntry.aspx?mode=VIEW&id=" + processid, false);
                }
            }
            else if (e.CommandName == "PROCESS_EDIT")
            {
                if (int.Parse(right.Substring(2, 1)) == 0)
                {
                    lblMsg.Text = "You Have No Rights For Add New";
                    return;
                }
                else
                {
                    Response.Redirect("~/COSTING/ADD/StdProdMasterEntry.aspx?mode=EDIT&id=" + processid, false);
                }
            }
            else if (e.CommandName == "PROCESS_DELETE")
            {
                if (int.Parse(right.Substring(4, 1)) == 0)
                {
                    lblMsg.Text = "You Have No Rights For Delete";
                    return;
                }
                else
                {
                    DeleteProcess(processid);
                }
                BindGrid();
            }
        }
        catch (Exception Ex)
        {
            CommonClasses.SendError("Std Pord Master", "dg_RowCommand", Ex.Message);
        }
    }

    void DeleteProcess(int processid)
    {
        using (SqlConnection con = new SqlConnection(conString))
        using (SqlCommand cmd = new SqlCommand(
            "UPDATE COSTING_STD_PROD_MASTER SET Esdelete=1 WHERE stdProdid=@id", con))
        {
            cmd.Parameters.AddWithValue("@id", processid);
            con.Open();
            cmd.ExecuteNonQuery();
        }

        lblMsg.Text = "Process deleted successfully.";
    }
}

