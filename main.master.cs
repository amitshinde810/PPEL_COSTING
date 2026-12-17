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
