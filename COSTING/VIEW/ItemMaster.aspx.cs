using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.IO;

public partial class COSTING_VIEW_ItemMaster : System.Web.UI.Page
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
        string sql = @"select   ROW_NUMBER() OVER (ORDER BY I_CODE DESC) AS SrNo, I_FILE, I_CODE,I_CODENO, I_NAME,I_UOM_CODE,I_INV_RATE, I_AS_CAST_WEIGHT AS   AsCastWeight , I_UWEIGHT AS CastWeight,I_TARGET_WEIGHT AS FinishWeight   ,ISNULL(I_CORE_WT,0) AS CoreWeight,
ISNULL(I_broughtoutCost,0) AS broughtoutCost,ISNULL(I_OffloadingCost,0) AS OffloadingCost, ISNULL(I_SpecialProcessCost,0) AS SpecialProcessCost,ISNULL(I_InhouseMCCost,0) AS inhouseMCCost,
I_STANDARD_PRODUCTION,	I_ACTIVE_IND ,'' AS createddate, ''  AS createdby  from ITEM_MASTER where ES_DELETE=0  AND I_CAT_CODE=-2147483648  ";

        if (txtSearch.Text.Trim() != "")
        {
            sql = sql + " AND I_CODENO LIKE '%" + txtSearch.Text.Trim() + "%' OR I_NAME LIKE '%" + txtSearch.Text.Trim() + "%' ";
        }
        sql = sql + "   ORDER BY I_CODE DESC";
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
            Response.Redirect("~/COSTING/ADD/ElementMasterEntry.aspx?mode=ADD");
        }
    }

    protected void gvProcess_RowEditing(object sender, GridViewEditEventArgs e)
    {
        gvProcess.EditIndex = e.NewEditIndex;
        BindGrid();
    }

    protected void gvProcess_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
    {
        gvProcess.EditIndex = -1;
        BindGrid();
    }

    private decimal GetDecimalValue(GridViewRow row, string controlName)
    {
        TextBox txt = (TextBox)row.FindControl(controlName);

        decimal value = 0;

        if (txt != null && !string.IsNullOrEmpty(txt.Text.Trim()))
        {
            decimal.TryParse(txt.Text.Trim(), out value);
        }

        return value;
    }


    protected void gvProcess_RowUpdating(object sender, GridViewUpdateEventArgs e)
    {
        int itemCode = Convert.ToInt32(gvProcess.DataKeys[e.RowIndex].Value);

        GridViewRow row = gvProcess.Rows[e.RowIndex];

        decimal asCastWeight = GetDecimalValue(row, "txtAsCastWeight");
        decimal castWeight = GetDecimalValue(row, "txtCastWeight");
        decimal finishWeight = GetDecimalValue(row, "txtFinishWeight");
        decimal coreWeight = GetDecimalValue(row, "txtCoreWeight");

        decimal BroughtOutCost = GetDecimalValue(row, "txtBroughtOutCost");
        decimal OffloadingCost = GetDecimalValue(row, "txtOffloadingCost");
        decimal SpecialProcessCost = GetDecimalValue(row, "txtSpecialProcessCost");
        decimal InhouseMCCost = GetDecimalValue(row, "txtInhouseMCCost");
        string filePath = "";
        FileUpload fuPOAttachment = (FileUpload)row.FindControl("fuPOAttachment");
        if (fuPOAttachment.HasFile)
        {

            string folderPath = Server.MapPath(@"~/UpLoadPath/ItemMaster/" + itemCode + "/");

            if (!Directory.Exists(folderPath))
            {
                Directory.CreateDirectory(folderPath);
            }

            string extension = Path.GetExtension(fuPOAttachment.FileName);

            //string fileName = poCode.ToString() + "_" +
            //                  DateTime.Now.ToString("yyyyMMddHHmmss") + extension;
            string fileName = fuPOAttachment.PostedFile.FileName;
            fuPOAttachment.SaveAs(folderPath + fileName);

            //filePath = folderPath + fileName;
            filePath = fileName;
        }
        using (SqlConnection con = new SqlConnection(conString))
        {
            string sql = @"UPDATE ITEM_MASTER
                       SET I_AS_CAST_WEIGHT = @AsCastWeight,
                           I_UWEIGHT = @CastWeight,
                           I_TARGET_WEIGHT = @FinishWeight,
                           I_CORE_WT = @coreWeight,
                           I_broughtoutCost = @BroughtOutCost,
                           I_OffloadingCost = @OffloadingCost,
                           I_SpecialProcessCost = @SpecialProcessCost,
                           I_InhouseMCCost = @InhouseMCCost,
                           I_FILE=@I_FILE
                       WHERE I_CODE = @I_CODE";
            con.Open();
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddWithValue("@AsCastWeight", asCastWeight);
                cmd.Parameters.AddWithValue("@CastWeight", castWeight);
                cmd.Parameters.AddWithValue("@FinishWeight", finishWeight);
                cmd.Parameters.AddWithValue("@coreWeight", coreWeight);
                cmd.Parameters.AddWithValue("@BroughtOutCost", BroughtOutCost);
                cmd.Parameters.AddWithValue("@OffloadingCost", OffloadingCost);
                cmd.Parameters.AddWithValue("@SpecialProcessCost", SpecialProcessCost);
                cmd.Parameters.AddWithValue("@InhouseMCCost", InhouseMCCost);
                cmd.Parameters.AddWithValue("@I_FILE", filePath);
                cmd.Parameters.AddWithValue("@I_CODE", itemCode);
                cmd.ExecuteNonQuery();
            }

            string sqlUpdate = @"UPDATE PRODUCT_MASTER
                       SET  
                           PROD_CAST_WT = @CastWeight,
                           PROD_FINISH_WT = @FinishWeight,
                           PROD_CORE_WT = @coreWeight 
                       WHERE ES_DELETE=0 AND  PROD_I_CODE= @I_CODE";

            using (SqlCommand cmdd = new SqlCommand(sqlUpdate, con))
            {
                cmdd.Parameters.AddWithValue("@CastWeight", castWeight);
                cmdd.Parameters.AddWithValue("@FinishWeight", finishWeight);
                cmdd.Parameters.AddWithValue("@coreWeight", coreWeight);
                cmdd.Parameters.AddWithValue("@I_CODE", itemCode);
                cmdd.ExecuteNonQuery();
            }

        }
        CommonClasses.WriteLog("Item Master", "Costing Update", "Item Master", itemCode.ToString(), Convert.ToInt32(itemCode), Convert.ToInt32(Session["CompanyId"]), Convert.ToInt32(Session["CompanyCode"]), (Session["Username"].ToString()), Convert.ToInt32(Session["UserCode"]));

        gvProcess.EditIndex = -1;
        BindGrid();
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
                    Response.Redirect("~/COSTING/ADD/ElementMasterEntry.aspx?mode=VIEW&id=" + processid, false);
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
                    Response.Redirect("~/COSTING/ADD/ElementMasterEntry.aspx?mode=EDIT&id=" + processid, false);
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
            CommonClasses.SendError("Element Master", "dg_RowCommand", Ex.Message);
        }
    }

    void DeleteProcess(int processid)
    {
        using (SqlConnection con = new SqlConnection(conString))
        using (SqlCommand cmd = new SqlCommand(
            "UPDATE COSTING_ELEMENT_MASTER SET Esdelete=1 WHERE elementid=@id", con))
        {
            cmd.Parameters.AddWithValue("@id", processid);
            con.Open();
            cmd.ExecuteNonQuery();
        }

        lblMsg.Text = "Process deleted successfully.";
    }
}

