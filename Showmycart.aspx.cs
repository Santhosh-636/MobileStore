using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;

public partial class Showmycart : System.Web.UI.Page
{
    SqlConnection conn = new SqlConnection(@"Data Source=.\SQLEXPRESS;AttachDbFilename=E:\project2015\aspc#\undergoing\MobileShopping\OnlineGalleria\Shopsite\App_Data\shopsite.mdf;Integrated Security=True;User Instance=True");
    string amt = "";
    protected void Page_Load(object sender, EventArgs e)
    {
        //Label3 = (Convert.ToInt16(textBox3.Text) + Convert.ToInt16(textBox4.Text) + Convert.ToInt16(textBox5.Text) + Convert.ToInt16(textBox6.Text) + Convert.ToInt16(textBox7.Text) + Convert.ToInt16(textBox8.Text));
        string str11 = "select * from carttemp ";
        conn.Open();
        SqlCommand cmd1 = new SqlCommand(str11, conn);
        DataTable dt = new DataTable();
        SqlDataAdapter da = new SqlDataAdapter();
        da = new SqlDataAdapter(cmd1);
        da.Fill(dt);
        GridView1.DataSource = dt;
        GridView1.DataBind();

        conn.Close();



        //**************************
        try
        {

            String str = "select * from carttemp";
            SqlCommand cm = new SqlCommand(str, conn);
            SqlDataReader reader;
            conn.Open();
            reader = cm.ExecuteReader();
            int count = 0;

            while (reader.Read())
            {

                count++;

            }
            conn.Close();

            Label2.Text = "Toatal items=" + count.ToString();

        }
        catch (Exception ex)
        {
            Response.Write(ex.ToString());
        }

        //***************************
        try
        {

            String str = "select * from carttemp";
            SqlCommand cm = new SqlCommand(str, conn);
            SqlDataReader reader;
            conn.Open();
            reader = cm.ExecuteReader();
            double totalamnt = 0;

            while (reader.Read())
            {

                totalamnt = totalamnt + Convert.ToDouble(reader.GetString(2).Trim());

            }
            conn.Close();
            amt = totalamnt.ToString();
            Label3.Text = "Toatal amount=" + totalamnt.ToString();
            //TextBox = reader.GetString(2).Trim();
        }
        catch (Exception ex)
        {
            Response.Write(ex.ToString());
        }
    }
    protected void LinkButton1_Click(object sender, EventArgs e)
    {
        try
        {
            string str1 = "delete from carttemp";
            conn.Open();
            SqlCommand cmd1 = new SqlCommand(str1, conn);
            cmd1.ExecuteNonQuery();
            conn.Close();
            //TextBox1.Text = "";
            //TextBox2.Text = "";
            //TextBox3.Text = "";
            //txtesal.Text = "";

            Response.Write("carttemp details deleted successfully.");
            //button4.Enabled = false;

        }
        catch (Exception ex)
        {
            Response.Write(ex.ToString());
        }
    }
    protected void LinkButton2_Click(object sender, EventArgs e)
    {
        Response.Redirect("Paymentpage.aspx?Toatalamount=" + amt);
    }
}