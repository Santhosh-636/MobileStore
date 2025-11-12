using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
public partial class Delebasicphones1 : System.Web.UI.Page
{
    SqlConnection conn = new SqlConnection(@"Data Source=.\SQLEXPRESS;AttachDbFilename=E:\project2015\aspc#\undergoing\MobileShopping\OnlineGalleria\Shopsite\App_Data\shopsite.mdf;Integrated Security=True;User Instance=True");
    String id = " ";
    protected void Page_Load(object sender, EventArgs e)
    {
        
        try
        {
            id = Request.QueryString.Get(0);
            Response.Write(id);
            string str1 = "delete from basicphones where pid = " + "'" + id + "'";
            SqlCommand cmd1 = new SqlCommand(str1, conn);

            conn.Open();
            cmd1.ExecuteNonQuery();
            conn.Close();
            Response.Write("basicphones deleted successfully");
            Response.Write("<a href=Deleteproducts.aspx> back </a>");
        }
        catch (Exception ex)
        {
            Response.Write(ex.ToString());
        }
    }
}