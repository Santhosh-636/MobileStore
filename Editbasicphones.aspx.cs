using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;


public partial class Addbooks : System.Web.UI.Page
{
    SqlConnection conn = new SqlConnection(@"Data Source=.\SQLEXPRESS;AttachDbFilename=E:\project2015\aspc#\undergoing\MobileShopping\OnlineGalleria\Shopsite\App_Data\shopsite.mdf;Integrated Security=True;User Instance=True");
    protected void Page_Load(object sender, EventArgs e)
    {

    }
    protected void Button1_Click(object sender, EventArgs e)
    {
        try
        {
            string str1 = "Update basicphones set rate=" + "'" + TextBox3.Text + "'" + " ,stock=" + "'" + TextBox4.Text + "'" + "where pid=" + "'" + TextBox1.Text + "'";
            SqlCommand cmd1 = new SqlCommand(str1, conn);


            conn.Open();
            cmd1.ExecuteNonQuery();
            conn.Close();

            Label6.Text = "Rate and stock updated successfully...";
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
    protected void Button4_Click(object sender, EventArgs e)
    {
        try
        {
            string str1 = "select * from basicphones";
            SqlDataReader reader;
            SqlCommand cmd = new SqlCommand(str1, conn);
            int found = 0;
            conn.Open();
            reader = cmd.ExecuteReader();
            string pid, pid1;
            pid = TextBox1.Text.Trim();

            while (reader.Read())
            {
                pid1 = reader.GetString(0).Trim();
                if (pid == pid1)
                {
                    TextBox2.Text = reader.GetString(1).Trim();
                    TextBox3.Text = reader.GetString(2).Trim();
                    TextBox4.Text = reader.GetString(4).Trim();
                    found = 1;
                    
                    break;
                }
            }
            reader.Close();
            conn.Close();
            if (found == 0)
            {
                Label6.Text = "prescrption ID does not exit";

            }

        }
        catch (Exception ex)
        {
            Response.Write(ex.ToString()); 
        }
    }
}