using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
public partial class HomePage : System.Web.UI.Page
{
    SqlConnection conn = new SqlConnection(@"Data Source=.\SQLEXPRESS;AttachDbFilename=E:\project2015\aspc#\undergoing\MobileShopping\OnlineGalleria\Shopsite\App_Data\shopsite.mdf;Integrated Security=True;User Instance=True");
    protected void Page_Load(object sender, EventArgs e)
    {
        //try
        //{
        //    string str1 = "delete from carttemp";
        //    conn.Open();
        //    SqlCommand cmd1 = new SqlCommand(str1, conn);
        //    cmd1.ExecuteNonQuery();
        //    conn.Close();
        //    //TextBox1.Text = "";
        //    //TextBox2.Text = "";
        //    //TextBox3.Text = "";
        //    //txtesal.Text = "";

        //   // Response.Write("carttemp details deleted successfully.");
        //    //button4.Enabled = false;

        //}
        //catch (Exception ex)
        //{
        //    Response.Write(ex.ToString());
        //}
    }
}