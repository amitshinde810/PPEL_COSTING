using System;
using System.Data;

public partial class main : System.Web.UI.MasterPage
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (string.IsNullOrEmpty((string)Session["Username"]) || string.IsNullOrEmpty((string)Session["UserCode"]) || string.IsNullOrEmpty((string)Session["UserActivityCode"]))
        {
            Response.Redirect("~/Default.aspx");
        }
        else
        {
            if (!IsPostBack)
            {
                lblUserName.Text = Session["Username"].ToString();
                DataTable dt = CommonClasses.Execute("select UM_NAME from USER_MASTER where UM_CODE='" + Convert.ToInt32(Session["UserCode"]) + "'");
                if (dt.Rows.Count > 0)
                {
                    lblUserName.Text = dt.Rows[0]["UM_NAME"].ToString();
                }


                string masters = "";
                DataTable dtmaster = CommonClasses.Execute("select UR_RIGHTS from USER_RIGHT where UR_IS_DELETE=0 AND UR_UM_CODE='" + Convert.ToInt32(Session["UserCode"]) + "' and UR_SM_CODE=" + 72 + "");
                masters = dtmaster.Rows.Count == 0 ? "0000000" : dtmaster.Rows[0][0].ToString();
                if (masters == "0000000" || masters == "0111111")
                {
                    Masters.Visible = false;
                    Masters1MV.Visible = false;
                }

                string ProcessMaster = CommonClasses.GetUserRightsForMenu(Convert.ToInt32(Session["UserCode"]).ToString(), "350");
                if (ProcessMaster == "0000000" || ProcessMaster == "0111111")
                {
                    PM.Visible = false; ;
                }
                string ElementMaster = CommonClasses.GetUserRightsForMenu(Convert.ToInt32(Session["UserCode"]).ToString(), "351");
                if (ElementMaster == "0000000" || ElementMaster == "0111111")
                {
                    EM.Visible = false; ;
                }
                string StdProdMaster = CommonClasses.GetUserRightsForMenu(Convert.ToInt32(Session["UserCode"]).ToString(), "352");
                if (StdProdMaster == "0000000" || StdProdMaster == "0111111")
                {
                    StdProd.Visible = false; ;
                }
                string CustomerMaster = CommonClasses.GetUserRightsForMenu(Convert.ToInt32(Session["UserCode"]).ToString(), "353");
                if (CustomerMaster == "0000000" || CustomerMaster == "0111111")
                {
                    CM.Visible = false; ;
                }
                string ItemMaster = CommonClasses.GetUserRightsForMenu(Convert.ToInt32(Session["UserCode"]).ToString(), "354");
                if (ItemMaster == "0000000" || ItemMaster == "0111111")
                {
                    IM.Visible = false; ;
                }
                string ROUTEMaster = CommonClasses.GetUserRightsForMenu(Convert.ToInt32(Session["UserCode"]).ToString(), "355");
                if (ROUTEMaster == "0000000" || ROUTEMaster == "0111111")
                {
                    ROUTE.Visible = false; ;
                }
                string RMWAPMaster = CommonClasses.GetUserRightsForMenu(Convert.ToInt32(Session["UserCode"]).ToString(), "356");
                if (RMWAPMaster == "0000000" || RMWAPMaster == "0111111")
                {
                    RMWAP.Visible = false; ;
                }

                string ProcessEntry = CommonClasses.GetUserRightsForMenu(Convert.ToInt32(Session["UserCode"]).ToString(), "357");
                if (ProcessEntry == "0000000" || ProcessEntry == "0111111")
                {
                    ProcessCost.Visible = false; ;
                }

                string elementCost = CommonClasses.GetUserRightsForMenu(Convert.ToInt32(Session["UserCode"]).ToString(), "358");
                if (elementCost == "0000000" || elementCost == "0111111")
                {
                    ElementCost.Visible = false; ;
                }
            }
        }
    }
    protected void lnk_logout(object sender, EventArgs e)
    {
        Session.Abandon();
        Session.Clear();
        Response.Redirect("~/Default.aspx", true);
    }
}
