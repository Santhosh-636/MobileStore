using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;

public partial class SignIn : System.Web.UI.Page
{
    SqlConnection conn = new SqlConnection(@"Data Source=.\SQLEXPRESS;AttachDbFilename=E:\project2015\aspc#\undergoing\MobileShopping\OnlineGalleria\Shopsite\App_Data\shopsite.mdf;Integrated Security=True;User Instance=True");
    protected void Page_Load(object sender, EventArgs e)
    {

    }
    protected void Button1_Click(object sender, EventArgs e)
    {
        string u = "", p = "", Type = "", u1 = "", p1 = "", Type1 = "";
        int f1 = 0;
        if (DropDownList1.Text == "Admin")
        {
            try
            {

                String str = "select * from adminlogin";
                SqlCommand cm = new SqlCommand(str, conn);
                SqlDataReader reader;
                conn.Open();
                reader = cm.ExecuteReader();
                u = txtemail.Text.Trim();
                p = txtpassword.Text.Trim();
                Type = DropDownList1.Text.Trim();

                while (reader.Read())
                {
                    u1 = reader.GetString(1).Trim();
                    p1 = reader.GetString(2).Trim();
                    Type1 = reader.GetString(0).Trim();
                    if (u == u1 && p == p1 && Type == Type1)
                    {
                        f1 = 1;
                        break;
                    }


                }
                conn.Close();
                if (f1 == 0)
                {
                    Label4.Text = "sorry,Invalid login";
                }
                else
                {
                    Response.Redirect("adminhomepage.aspx");
                }
            }
            catch (Exception ex)
            {
                Response.Write(ex.ToString());
            }




        }
        else if (DropDownList1.Text == "User")
        {
            String emailid="", emailid1="", pwd="", pwd1="";
            try
            {
               
                String str = "select * from signup";
                SqlCommand cm = new SqlCommand(str, conn);
                SqlDataReader reader;
                conn.Open();
                reader = cm.ExecuteReader();
                emailid = txtemail.Text.Trim();
                pwd = txtpassword.Text.Trim();
                //Type = DropDownList1.Text.Trim();

                while (reader.Read())
                {
                    emailid1 = reader.GetString(0).Trim();
                    pwd1 = reader.GetString(1).Trim();
                    //Type1 = reader.GetString(2).Trim();
                    if (emailid == emailid1 && pwd == pwd1 && Type == Type1)
                    {
                        f1 = 1;
                        break;
                    }


                }
                conn.Close();
                if (f1 == 0)
                {
                    Label4.Text = "sorry,Invalid login";
                }
                else
                {


                    Session["user"] = emailid1;
                    Response.Redirect("UserPage.aspx");
                }
            }
            catch (Exception ex)
            {
                Response.Write(ex.ToString());
            }
        }
    }
}