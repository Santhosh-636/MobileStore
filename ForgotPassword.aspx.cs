using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;

public partial class ForgotPassword : System.Web.UI.Page
{
    string fn = "";
    SqlConnection conn = new SqlConnection(@"Data Source=.\SQLEXPRESS;AttachDbFilename=E:\project2015\aspc#\undergoing\MobileShopping\OnlineGalleria\Shopsite\App_Data\shopsite.mdf;Integrated Security=True;User Instance=True");
    string u = "", p = "", cat = "", u1 = "", p1 = "", cat1 = "";
    protected void Page_Load(object sender, EventArgs e)
    {

    }
    protected void Button1_Click(object sender, EventArgs e)
    {

        try
        {


            //Session["user"] = TextBox1.Text.Trim();
            String str = "select * from signup";
            SqlCommand cm = new SqlCommand(str, conn);
            SqlDataReader reader;
            conn.Open();
            reader = cm.ExecuteReader();
            u = TextBox1.Text.Trim();
            int f1 = 0;
            while (reader.Read())
            {
                u1 = reader.GetString(0).Trim();
                if (u == u1)
                {
                    f1 = 1;
                    break;
                }


            }
            conn.Close();
            if (f1 == 0)
            {
                Label1.Text = "sorry,Invalid login";
            }
            else
            {


                string allowedChars = "";
                allowedChars = "a,b,c,d,e,f,g,h,i,j,k,l,m,n,o,p,q,r,s,t,u,v,w,x,y,z,";
                allowedChars += "A,B,C,D,E,F,G,H,I,J,K,L,M,N,O,P,Q,R,S,T,U,V,W,X,Y,Z,";
                allowedChars += "1,2,3,4,5,6,7,8,9,0,!,@,#,$,%,&,?";

                char[] sep = { ',' };

                string[] arr = allowedChars.Split(sep);

                string passwordString = "";

                string temp = "";

                Random rand = new Random();
                string txt = TextBox1.Text;

                for (int i = 0; i < Convert.ToInt32(txt.Length); i++)
                {
                    temp = arr[rand.Next(0, arr.Length)];
                    passwordString += temp;
                }
                Label1.Text = passwordString;
                //
                string str1 = "update signup set pwd = @p where emailid= " + "'" + TextBox1.Text.Trim() + "'";
                Response.Write(str1);
                conn.Open();
                SqlCommand cmd = new SqlCommand(str1, conn);
                cmd.Parameters.Add("@p", Label1.Text);
                cmd.ExecuteNonQuery();
                conn.Close();
                Label2.Text = "New Password generated successfully..";


            }
        }
        catch (Exception ex)
        {

        }

    }
}