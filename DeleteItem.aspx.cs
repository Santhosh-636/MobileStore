using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
public partial class DeleteItem : System.Web.UI.Page
{
    SqlConnection conn = new SqlConnection(@"Data Source=.\SQLEXPRESS;AttachDbFilename=E:\project2015\aspc#\undergoing\MobileShopping\OnlineGalleria\Shopsite\App_Data\shopsite.mdf;Integrated Security=True;User Instance=True");
    protected void Page_Load(object sender, EventArgs e)
    {
        Label17.Text = Request.QueryString.Get(0);
    }
    protected void Button3_Click(object sender, EventArgs e)
    {
        try
        {



            string pid = "", pid1 = "";
            String str = "select * from carttemp";
            SqlCommand cm = new SqlCommand(str, conn);
            SqlDataReader reader;
            conn.Open();
            //  string cat = "", cat1 = "";
            reader = cm.ExecuteReader();
            pid = Label17.Text.Trim();

            int f1 = 0;
            while (reader.Read())
            {
                pid1 = reader.GetString(0).Trim();

                if (pid == pid1)
                {
                    txtdt0.Text = reader.GetString(1).Trim();
                    txtdt.Text = reader.GetString(2).Trim();
                    TextBox1.Text = reader.GetString(3).Trim();

                    f1 = 1;
                    break;
                }


            }
            reader.Close();
            conn.Close();

        }
        catch (Exception ex)
        {
            Response.Write(ex);

        }
    }
    protected void LinkButton1_Click(object sender, EventArgs e)
    {
        try
        {
            string str1 = "delete from carttemp where pid = " + "'" + Label17.Text.Trim() + "'";
            SqlCommand cmd1 = new SqlCommand(str1, conn);

            conn.Open();
            cmd1.ExecuteNonQuery();
            conn.Close();
            Label18.Text = "items deleted successfully";
            Response.Write(str1);
        }
        catch (Exception ex)
        {
            Response.Write(ex.ToString());
        }
    }
}