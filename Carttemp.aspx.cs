using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
public partial class Carttemp : System.Web.UI.Page
{
    SqlConnection conn = new SqlConnection(@"Data Source=.\SQLEXPRESS;AttachDbFilename=E:\project2015\aspc#\undergoing\MobileShopping\OnlineGalleria\Shopsite\App_Data\shopsite.mdf;Integrated Security=True;User Instance=True");
    protected void Page_Load(object sender, EventArgs e)
    {

    }
    protected void Button1_Click(object sender, EventArgs e)
    {
        try
        {
         String  str1 = "insert into carttemp values (@pid,@rate,@pdesc)";

                SqlCommand cmd1 = new SqlCommand(str1, conn);
                cmd1.Parameters.Add("@pid", TextBox1.Text);
                cmd1.Parameters.Add("@rate", TextBox2.Text);
                cmd1.Parameters.Add("@pdesc", TextBox3.Text);
                conn.Open();

                cmd1.ExecuteNonQuery();
                conn.Close();
                Label4.Text = "carttemp Submitted successfully";
        }
            catch (Exception ex)
                {
                    Response.Write(ex.ToString());
               
                }
    
      
    }
}