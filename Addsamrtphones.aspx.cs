using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;

public partial class clothing : System.Web.UI.Page
{
    SqlConnection conn = new SqlConnection(@"Data Source=.\SQLEXPRESS;AttachDbFilename=E:\project2015\aspc#\undergoing\MobileShopping\OnlineGalleria\Shopsite\App_Data\shopsite.mdf;Integrated Security=True;User Instance=True");
    protected void Page_Load(object sender, EventArgs e)
    {

    }
    protected void Button1_Click(object sender, EventArgs e)
    {
        try
        {
            string str1 = "insert into samrtphones values (@pid,@pdesc,@rate,@pic,@stock,@prodname)";

            SqlCommand cmd1 = new SqlCommand(str1, conn);
            cmd1.Parameters.Add("@pid", TextBox1.Text);
            cmd1.Parameters.Add("@pdesc", TextBox2.Text);
            cmd1.Parameters.Add("@rate", TextBox3.Text);
            cmd1.Parameters.Add("@pic", FileUpload1.FileName);
            cmd1.Parameters.Add("@stock", TextBox4.Text);
            cmd1.Parameters.Add("@prodname", TextBox5.Text);
            //cmd1.Parameters.Add("@photo", FileUpload1.FileName);
            conn.Open();

            cmd1.ExecuteNonQuery();
            conn.Close();
            Label6.Text = "samrtphones Submitted successfully";

        }
        catch (Exception ex)
        {
            Response.Write(ex.ToString());
        }
    }
    protected void Button3_Click(object sender, EventArgs e)
    {
        try
        {

            String str = "select * from samrtphones";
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
            // Label13.Text  = count.ToString();
            TextBox1.Text = count.ToString();

        }
        catch (Exception ex)
        {
            Response.Write(ex.ToString());
        }
    }
    protected void Button2_Click(object sender, EventArgs e)
    {
        TextBox1.Text = " ";
        TextBox2.Text = " ";
        TextBox3.Text = " ";

        TextBox4.Text = " ";

    }
}