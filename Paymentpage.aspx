<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Paymentpage.aspx.cs" Inherits="Paymentpage" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
     <script language="javascript" type="text/javascript" src="datetimepicker.js"></script>
    <style type="text/css">
        .style1
        {
            width: 100%;
        }
        .style2
        {
            font-size: x-large;
            text-align: center;
        }
        .style3
        {
            width: 230px;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
    <div>
    
        <br />
        <br />
    
        <table class="style1">
            <tr>
                <td class="style2" colspan="3">
                    PaymentsPage</td>
            </tr>
            <tr>
                <td class="style2" colspan="3">
                    <asp:Label ID="Label11" runat="server"></asp:Label>
                </td>
            </tr>
            <tr>
                <td>
                    <asp:Label ID="Label1" runat="server" Text="Receipt Id"></asp:Label>
                </td>
                <td class="style3">
                    <asp:Label ID="Label9" runat="server" Text="Label"></asp:Label>
                </td>
                <td>
                    &nbsp;</td>
            </tr>
            <tr>
                <td>
                    <asp:Label ID="Label2" runat="server" Text="Receipt Date"></asp:Label>
                </td>
                <td class="style3">
                    <asp:TextBox ID="txtdate" runat="server" Enabled="False"></asp:TextBox>
                </td>
                <td>
                    &nbsp;</td>
            </tr>
            <tr>
                <td>
                    <asp:Label ID="Label3" runat="server" Text="Full Name"></asp:Label>
                </td>
                <td class="style3">
                    <asp:TextBox ID="txtname" runat="server"></asp:TextBox>
                </td>
                <td>
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" 
                        ControlToValidate="txtname" ErrorMessage="Feild cannot be empty"></asp:RequiredFieldValidator>
                </td>
            </tr>
            <tr>
                <td>
                    <asp:Label ID="Label4" runat="server" Text="Shipping Address"></asp:Label>
                </td>
                <td class="style3">
                    <asp:TextBox ID="txtadd" runat="server"></asp:TextBox>
                </td>
                <td>
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" 
                        ControlToValidate="txtadd" ErrorMessage="Feild cannot be empty"></asp:RequiredFieldValidator>
                </td>
            </tr>
            <tr>
                <td>
                    <asp:Label ID="Label5" runat="server" Text="Landmark"></asp:Label>
                </td>
                <td class="style3">
                    <asp:TextBox ID="txtlandmrk" runat="server"></asp:TextBox>
                </td>
                <td>
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" 
                        ControlToValidate="txtlandmrk" ErrorMessage="Feild cannot be empty"></asp:RequiredFieldValidator>
                </td>
            </tr>
            <tr>
                <td>
                    <asp:Label ID="Label6" runat="server" Text="CNo"></asp:Label>
                </td>
                <td class="style3">
                    <asp:TextBox ID="txtcno" runat="server"></asp:TextBox>
                </td>
                <td>
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" 
                        ControlToValidate="txtcno" ErrorMessage="Feild cannot be empty"></asp:RequiredFieldValidator>
&nbsp;&nbsp;
                    <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" 
                        ControlToValidate="txtcno" ErrorMessage="Enter 16 Digit Number" 
                        ValidationExpression="\d{4}-\d{4}-\d{4}-\d{4}"></asp:RegularExpressionValidator>
                </td>
            </tr>
            <tr>
                <td>
                    <asp:Label ID="Label7" runat="server" Text="Doe"></asp:Label>
                </td>
                <td class="style3">
                    <asp:TextBox ID="txtdoe" runat="server"></asp:TextBox>
                    <a href="javascript:NewCal('txtdoe','mmddyyyy')">
                    <img alt="Pick a date" border="0" height="16" 
                        src="calendar.jpg" 
                        style="height: 16px" width="16" /></a></td>
                <td>
                    &nbsp;</td>
            </tr>
            <tr>
                <td>
                    <asp:Label ID="Label8" runat="server" Text="Amount"></asp:Label>
                </td>
                <td class="style3">
                    <asp:TextBox ID="txtamt" runat="server" Enabled="False"></asp:TextBox>
                </td>
                <td>
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" 
                        ControlToValidate="txtamt" ErrorMessage="Feild cannot be empty"></asp:RequiredFieldValidator>
                </td>
            </tr>
            <tr>
                <td>
                    Email id</td>
                <td class="style3">
                    <asp:TextBox ID="TextBox1" runat="server" Enabled="False"></asp:TextBox>
                </td>
                <td>
&nbsp;&nbsp;
                    </td>
            </tr>
            <tr>
                <td>
                    &nbsp;&nbsp;&nbsp;&nbsp;
                    <asp:Button ID="Button1" runat="server" Text="submit" onclick="Button1_Click" />
                    &nbsp;</td>
                <td class="style3">
                    &nbsp;&nbsp;&nbsp;
                    <input id="Reset1" type="reset" value="reset" />&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                    </td>
                <td>
                    <asp:Label ID="Label10" runat="server"></asp:Label>
                </td>
            </tr>
        </table>
    
    </div>
    </form>
</body>
</html>
