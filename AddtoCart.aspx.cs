using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;

public partial class AddtoCart : System.Web.UI.Page
{
    SqlConnection conn = new SqlConnection(@"Data Source=.\SQLEXPRESS;AttachDbFilename=E:\project2015\aspc#\undergoing\MobileShopping\OnlineGalleria\Shopsite\App_Data\shopsite.mdf;Integrated Security=True;User Instance=True");
    string mpid = "", mcat = "";
    string mpdesc = "", mrate = "",mpic = "";

    protected void Page_Load(object sender, EventArgs e)
    {
        mpid = Request.QueryString.Get(0);
        mcat = Request.QueryString.Get(1);
        //Response.Write("Select to Cart =" + mpid.ToString()+",Category="+mcat.ToString());
        //**************
      try
      {
           
            String str = "select * from "+mcat.Trim()+" where pid="+"'"+mpid+"'";
          //  Response.Write(str);
            SqlCommand cm = new SqlCommand(str, conn);
            SqlDataReader reader;
            conn.Open();
            reader = cm.ExecuteReader();
          

            while (reader.Read())
            {
                mpdesc = reader.GetString(1).Trim();
                mrate = reader.GetString(2).Trim();
                mpic = reader.GetString(3).Trim();
            }
          //  Response.Write(mpdesc + "," + mrate);
            conn.Close();

          //********************************
          
        
            string str1 = "insert into carttemp values (@pid,@pdesc,@rate,@pic,@cat)";

            SqlCommand cmd1 = new SqlCommand(str1, conn);
            cmd1.Parameters.Add("@pid", mpid);
            cmd1.Parameters.Add("@pdesc", mpdesc);
            cmd1.Parameters.Add("@rate", mrate);
            cmd1.Parameters.Add("@pic", mpic);
            cmd1.Parameters.Add("@cat", mcat);
            conn.Open();
            cmd1.ExecuteNonQuery();
            conn.Close();
            Response.Write("<h1 align=center> Added to cart </h1>");
            Response.Write("<h3 align=center> <a href=homepage.aspx >Back to Gallery</a> </h3>");
          //*******************
          //  SqlConnection conn = new SqlConnection(@"Data Source=.\SQLEXPRESS;AttachDbFilename=E:\project2015\aspc#\undergoing\MobileShopping\OnlineGalleria\Shopsite\App_Data\shopsite.mdf;Integrated Security=True;User Instance=True");

            string str11 = "update "+mcat+" set stock =stock -1 where pid= " + "'" + mpid + "'";
           // Response.Write(str1);
            conn.Open();
            SqlCommand cmd = new SqlCommand(str11, conn);
            //cmd.Parameters.Add("@pwd", txtnewpassword.Text);
            cmd.ExecuteNonQuery();
            conn.Close();
          ////////////////////


        }
        catch (Exception ex)
        {
            Response.Write(ex.ToString());
        }

     



    }
}