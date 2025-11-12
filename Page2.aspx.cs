using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Page2 : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

    }
    protected void LinkButton1_Click(object sender, EventArgs e)
    {
        Response.Redirect("paymentpage.aspx?id=1" + "&price=100");
    }
    protected void LinkButton2_Click(object sender, EventArgs e)
    {
        Response.Redirect("paymentpage.aspx?id=1" + "&price=200");
    }
    protected void LinkButton3_Click(object sender, EventArgs e)
    {
        Response.Redirect("paymentpage.aspx?id=1" + "&price=300");
    }
    protected void LinkButton4_Click(object sender, EventArgs e)
    {
        Response.Redirect("paymentpage.aspx?id=1" + "&price=400");
    }
}