using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
public partial class Uchangepwd : System.Web.UI.Page
{
    SqlConnection conn = new SqlConnection(@"Data Source=.\SQLEXPRESS;AttachDbFilename=E:\project2015\aspc#\undergoing\MobileShopping\OnlineGalleria\Shopsite\App_Data\shopsite.mdf;Integrated Security=True;User Instance=True");
    SqlDataReader reader;
    protected void Page_Load(object sender, EventArgs e)
    {
        txtuser.Text = Session["user"].ToString();
    }
    protected void Button1_Click(object sender, EventArgs e)
    {
        try
        {
            string str = "select * from signup";
            SqlCommand cm = new SqlCommand(str, conn);
            conn.Open();
            int found = 0;
            reader = cm.ExecuteReader();
            string pwd, pwd1;
            pwd = txtoldpassword.Text.Trim();
            while (reader.Read())
            {

                pwd1 = reader.GetString(1).Trim();
                if (pwd == pwd1)
                {
                    found = 1;
                    break;
                }

            }

            Response.Write(found);
            if (found == 0)
                Label5.Text = "UserName and Password Incorrect.";
            reader.Close();
            conn.Close();
            if (found == 1)
            {
                string str1 = "update signup set pwd = @pwd where emailid= " + "'" + txtuser.Text.Trim() + "'";
                Response.Write(str1);
                conn.Open();
                SqlCommand cmd = new SqlCommand(str1, conn);
                cmd.Parameters.Add("@pwd", txtnewpassword.Text);
                cmd.ExecuteNonQuery();
                conn.Close();
                Label5.Text = "Password updated successfully.";

            }
        }

        catch (Exception ex)
        {
            Response.Write(ex.ToString());
        }
    }
}