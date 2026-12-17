using System;
using System.Data;
using System.Linq;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.IO;
using System.Data.SqlClient;
using System.Text;

public partial class Masters_ADD_Dashboard : System.Web.UI.Page
{
    #region general
    private readonly DatabaseAccessLayer DL_DBAccess = new DatabaseAccessLayer();
    private readonly DataTable dtFilter = new DataTable();
    private readonly DataTable dtStoreFilter = new DataTable();
    public static string right = "";
    #endregion

    #region Totals for Store Grid
    private double Qty = 0;
    private double wt = 0;
    private double amt = 0;
    #endregion

    #region Page_Load
    protected void Page_Load(object sender, EventArgs e)
    {
        // Activate menu safely
        try
        {
            object menusObj = this.Page.Master.FindControl("Menus");
            if (menusObj != null)
            {
                HtmlControl menus = (HtmlControl)menusObj;
                HtmlGenericControl home = (HtmlGenericControl)menus.FindControl("Dashboard1MV");
                HtmlGenericControl home1 = (HtmlGenericControl)menus.FindControl("Dashboard");
                if (home != null) home.Attributes["class"] = "active";
                if (home1 != null) home1.Attributes["class"] = "active";
            }
        }
        catch { }

        if (!IsPostBack)
        {
            // Load rights
            try
            {
                DataTable dtRights = CommonClasses.Execute("SELECT UR_RIGHTS FROM USER_RIGHT WHERE UR_IS_DELETE=0 AND UR_UM_CODE='" + Convert.ToInt32(Session["UserCode"]) + "' AND UR_SM_CODE='139'");
                right = (dtRights != null && dtRights.Rows.Count > 0) ? dtRights.Rows[0][0].ToString() : "0000000";
                ViewState["right"] = right;
            }
            catch { ViewState["right"] = "0000000"; }

            // Session checks
            if (string.IsNullOrEmpty(Convert.ToString(Session["CompanyId"])) && string.IsNullOrEmpty(Convert.ToString(Session["Username"])))
            {
                Response.Redirect("~/Default.aspx", false);
                return;
            }

            // Activity popup

            // Check print rights and load data


        }
    }
    #endregion Page_Load

}
