using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class testpage : System.Web.UI.Page
{
    localhost.WebService1 wsinfo;
    protected void Page_Load(object sender, EventArgs e)
    {

    }
    protected void Button1_Click(object sender, EventArgs e)
    {
        try
        {
            wsinfo = new localhost.WebService1();
            string s = wsinfo.checkemailvalid(TextBox1.Text);
            Response.Write("ur account is " + s);
        }
        catch (Exception ex)
        {
            Response.Write(ex);
        }
    }
}