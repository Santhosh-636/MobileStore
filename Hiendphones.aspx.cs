using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
public partial class jewellery_watches_and_eyeware : System.Web.UI.Page
{
    SqlConnection conn = new SqlConnection(@"Data Source=.\SQLEXPRESS;AttachDbFilename=E:\project2015\aspc#\undergoing\MobileShopping\OnlineGalleria\Shopsite\App_Data\shopsite.mdf;Integrated Security=True;User Instance=True");
    protected void Page_Load(object sender, EventArgs e)
    {

        try
        {

            String str = "select pdesc,rate,pic,stock,prodname,pid from hiendphones";
            SqlCommand cm = new SqlCommand(str, conn);
            SqlDataReader reader;
            conn.Open();
            //  string cat = "", cat1 = "";
            reader = cm.ExecuteReader();
            Response.Write("<h1 align=center>hiendphones</h1>");

            Response.Write("<table border=2><tr><td>Description</td><td>Price</td><td>Picture</td> <td>Availability</td><td> Product id</td><td>prodname</td></tr><tr>");

            String s = "";
            while (reader.Read())
            {
                for (int i = 0; i <= 5; i++)
                {
                    s = reader.GetString(i).Trim();
                    if (i == 2)
                    {
                        //Response.Write(s);
                        Response.Write("<td><img src=E:\\project2015\\aspc#\\undergoing\\OnlineShopping\\OnlineGalleria\\Shopsite\\images\\hiendphones\\" + s + " width=100 height=100 ></img></td>");
                        //    Response.Write("<td><a href=addtocart.aspx?id=" + s + " >Add to Cart</a></td>");
                    }

                    else
                    {

                        Response.Write("<td>" + s + " </td>");


                    }


                }
                Response.Write("<td><a href=addtocart.aspx?id=" + s + "&cat=HiendPhones" + " >Add to Cart</a></td>");
                // Response.Write("<td><a href=acceptpage.aspx?u=" + s + ">Accept<a/></td><td><a href=rejectpage.aspx?u=" + s + ">Reject<a/></td>");

                Response.Write("</tr>");
            }
            Response.Write("</table>");
            Response.Write("<a href=homepage.aspx> back </a>");
            conn.Close();
        }
        catch (Exception ex)
        {
            Response.Write(ex);
        }
    }
}