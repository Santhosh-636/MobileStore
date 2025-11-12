using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;

public partial class Payacknowledge : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        

        Label9.Text = Request.QueryString.Get(0);
        txtdate.Text = Request.QueryString.Get(1);
        txtname.Text = Request.QueryString.Get(2);
        txtadd.Text = Request.QueryString.Get(3);
        txtlandmrk.Text = Request.QueryString.Get(4);
        txtcno.Text = Request.QueryString.Get(5);
        txtdoe.Text = Request.QueryString.Get(6);
        txtamt.Text = Request.QueryString.Get(7);
        txtemail.Text = Request.QueryString.Get(8);
    }
}