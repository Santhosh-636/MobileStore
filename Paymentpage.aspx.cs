using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using System.Net;
using System.Net.Mail;

public partial class Paymentpage : System.Web.UI.Page
{
    String s = "";
    SqlConnection conn = new SqlConnection(@"Data Source=.\SQLEXPRESS;AttachDbFilename=E:\project2015\aspc#\undergoing\MobileShopping\OnlineGalleria\Shopsite\App_Data\shopsite.mdf;Integrated Security=True;User Instance=True");
  //  localhost.WebService2 wsinfo1;
    protected void Page_Load(object sender, EventArgs e)
    {
    //    Response.Write(Session["user"].ToString());
        TextBox1.Text = Session["user"].ToString();
        txtdate.Text = DateTime.Now.Date.ToString();
       s = Request.QueryString.Get(0);
       txtamt.Text = s;
        //Label11.Text = "You have selected the product id = " + s;
        try
        {

            String str = "select * from pay";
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
            Label9.Text = count.ToString();
        }
        catch (Exception ex)
        {
            Response.Write(ex.ToString());
        }
    }
    protected void Button1_Click(object sender, EventArgs e)
    {
         string u = "", p = "",  u1 = "", p1 = "" ;
        int f1 = 0;
        try
        {

             String str = "select * from cdmaster";
                SqlCommand cm = new SqlCommand(str, conn);
                SqlDataReader reader;
                conn.Open();
                reader = cm.ExecuteReader();
                u = txtcno.Text.Trim();
                p = txtdoe.Text.Trim();
               

                while (reader.Read())
                {
                    u1 = reader.GetString(0).Trim();
                    p1 = reader.GetString(1).Trim();
               
                    if (u == u1 && p == p1 )
                    {
                        f1 = 1;
                        break;
                    }


                }
                conn.Close();
                Response.Write(f1);
                if (f1 == 0)
                {
                    Label10.Text = "sorry,cno doesnot exist ";
                }


                else
                {
                    string str1 = "insert into pay values (@receiptid,@rdate,@fullname,@shippaddr,@landmark,@cno,@doe,@amt,@email)";

                    SqlCommand cmd1 = new SqlCommand(str1, conn);
                    cmd1.Parameters.Add("@receiptid", Label9.Text);
                    cmd1.Parameters.Add("@rdate", txtdate.Text);
                    cmd1.Parameters.Add("@fullname", txtname.Text);
                    cmd1.Parameters.Add("@shippaddr", txtadd.Text);
                    cmd1.Parameters.Add("@landmark", txtlandmrk.Text);
                    cmd1.Parameters.Add("@cno", txtcno.Text);
                    cmd1.Parameters.Add("@doe", txtdoe.Text);
                    cmd1.Parameters.Add("@amt", txtamt.Text);
                    cmd1.Parameters.Add("@email", TextBox1.Text);
                    conn.Open();

                    cmd1.ExecuteNonQuery();
                    conn.Close();

                    MailMessage mail = new MailMessage();

                    SmtpClient SmtpServer = new SmtpClient("relay.jangosmtp.net");




                    mail.From = new MailAddress("shikhakumari389@gmail.com");

                    mail.To.Add(TextBox1.Text);

                    //mail.Subject = "Test Mail";
                    mail.Subject = "Mobile Shopping";

                    //mail.Body = "This is for testing SMTP mail from GMAIL";
                    mail.Body = "You have made an online payment of Rs." + txtamt.Text.ToString(); //+ " for the product "+s);



                    SmtpServer.Port = 587;

                    //shikhak 163850DB
                    //SmtpServer.Credentials = new System.Net.NetworkCredential("username", "password");
                    SmtpServer.Credentials = new System.Net.NetworkCredential("shikhak", "163850DB");

                    SmtpServer.EnableSsl = true;



                    SmtpServer.Send(mail);

                    Response.Redirect("payacknowledge.aspx?rid=" + Label9.Text + "&rdt=" + txtdate.Text + "&fn=" + txtname.Text + "&shad=" + txtadd.Text + "&lnd=" + txtlandmrk.Text + "&cno=" + txtcno.Text + "&doe=" + txtdoe.Text + "&amt=" + txtamt.Text + "&email=" + TextBox1.Text);

                }
        }
        catch (Exception ex)
        {
            Response.Write(ex.ToString());
        }
              

        
      
        //try
        //{

        //    MailMessage mail = new MailMessage();

        //    SmtpClient SmtpServer = new SmtpClient("smtp.gmail.com");



        //    //mail.From = new MailAddress("your_email_address@gmail.com");
        //    mail.From = new MailAddress("sridharjoshi1603@gmail.com");

        //    mail.To.Add(TextBox1.Text);

        //    //mail.Subject = "Test Mail";
        //    mail.Subject = "Online Galleria";

        //    //mail.Body = "This is for testing SMTP mail from GMAIL";
        //    mail.Body = "You have made an online payment of Rs." + txtamt.Text.ToString(); //+ " for the product "+s);



        //    SmtpServer.Port = 587;

        //    //SmtpServer.Credentials = new System.Net.NetworkCredential("username", "password");
        //    SmtpServer.Credentials = new System.Net.NetworkCredential("sridharjoshi1603@gmail.com", "1305sapna");

        //    SmtpServer.EnableSsl = true;



        //    SmtpServer.Send(mail);

            

        //}

        //catch (Exception ex)
        //{
        //    Response.Write(ex.ToString());
            

        //}

           
    }
}