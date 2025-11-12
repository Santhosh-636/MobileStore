using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;

public partial class SignUpPage : System.Web.UI.Page
{
    localhost.WebService1 wsinfo;
    SqlConnection conn = new SqlConnection(@"Data Source=.\SQLEXPRESS;AttachDbFilename=E:\project2015\aspc#\undergoing\MobileShopping\OnlineGalleria\Shopsite\App_Data\shopsite.mdf;Integrated Security=True;User Instance=True");
    protected void Page_Load(object sender, EventArgs e)
    {

    }
    protected void Button1_Click(object sender, EventArgs e)
    {

        try
        {
            // Response.Write("ur account is " + s);
            //wsinfo = new localhost.WebService1();
            //string s = wsinfo.checkemailvalid(txtemail.Text);
            
            string str1 = "insert into signup values (@emailid,@pwd,@fullname,@gender,@dob,@addr,@ph)";

            SqlCommand cmd1 = new SqlCommand(str1, conn);
            cmd1.Parameters.Add("@emailid", txtemail.Text);
            cmd1.Parameters.Add("@pwd", txtpasswrd.Text);
            cmd1.Parameters.Add("@fullname", txtname.Text);
            cmd1.Parameters.Add("@gender", DropDownList1.Text);
            cmd1.Parameters.Add("@dob", txtdob.Text);
            cmd1.Parameters.Add("@addr", txtadd.Text);
            cmd1.Parameters.Add("@ph", txtph.Text);
            conn.Open();
            cmd1.ExecuteNonQuery();
            conn.Close();
            Label8.Text = "signup Submitted successfully";

             
               // Label8.Text = "Sorry,ur not an authorized user";

           // }
        }
        catch (Exception ex)
        {
            Response.Write(ex.ToString());
        }
    }
    
    }
