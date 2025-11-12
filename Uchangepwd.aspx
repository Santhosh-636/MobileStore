<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Uchangepwd.aspx.cs" Inherits="Uchangepwd" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <style type="text/css">






        .style1
        {
            width: 100%;
            margin-top: 0px;
        }
        .style2
        {
            text-align: center;
        }
        .style3
        {
            width: 170px;
        }
        .style4
        {
            width: 279px;
            text-align: right;
        }
    </style>
</head>
<body>
    <form id="form2" runat="server">
    <div>
        <h1 align="center">
            Mobile Shopping</h1>
        <h1 align="center">
            Changepassword
        </h1>
        <div>
            <br />
            <table class="style1">
                <tr>
                    <td class="style2">
                        &nbsp;</td>
                    <td class="style3">
                        &nbsp;</td>
                    <td class="style4">
                        &nbsp;</td>
                    <td rowspan="7">
                        <asp:Image ID="Image1" runat="server" ImageUrl="~/images/reset.jpg" />
                    </td>
                </tr>
                <tr>
                    <td class="style2">
                        <asp:Label ID="Label6" runat="server" Text="User Name"></asp:Label>
                    </td>
                    <td class="style3">
                        <asp:TextBox ID="txtuser" runat="server"></asp:TextBox>
                    </td>
                    <td class="style4">
                        &nbsp;</td>
                </tr>
                <tr>
                    <td class="style2">
                        <asp:Label ID="Label2" runat="server" Text="Old Password"></asp:Label>
                    </td>
                    <td class="style3">
                        <asp:TextBox ID="txtoldpassword" runat="server" TextMode="Password"></asp:TextBox>
                    </td>
                    <td class="style4">
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" 
                            ControlToValidate="txtoldpassword" ErrorMessage="Feild cannot be empty"></asp:RequiredFieldValidator>
                    </td>
                </tr>
                <tr>
                    <td class="style2">
                        <asp:Label ID="Label3" runat="server" Text="New Password"></asp:Label>
                    </td>
                    <td class="style3">
                        <asp:TextBox ID="txtnewpassword" runat="server" TextMode="Password"></asp:TextBox>
                    </td>
                    <td class="style4">
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" 
                            ControlToValidate="txtnewpassword" ErrorMessage="Feild cannot be empty"></asp:RequiredFieldValidator>
                        &nbsp;
                        <asp:CompareValidator ID="CompareValidator3" runat="server" 
                            ControlToCompare="txtconfirmpassword" ControlToValidate="txtnewpassword" 
                            ErrorMessage="CompareValidator"></asp:CompareValidator>
                    </td>
                </tr>
                <tr>
                    <td class="style2">
                        <asp:Label ID="Label4" runat="server" Text="Confirm Password"></asp:Label>
                    </td>
                    <td class="style3">
                        <asp:TextBox ID="txtconfirmpassword" runat="server" TextMode="Password"></asp:TextBox>
                    </td>
                    <td class="style4">
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" 
                            ControlToValidate="txtconfirmpassword" ErrorMessage="Feild cannot be empty"></asp:RequiredFieldValidator>
                        &nbsp;<asp:CompareValidator ID="CompareValidator2" runat="server" 
                            ControlToCompare="txtnewpassword" ControlToValidate="txtconfirmpassword" 
                            ErrorMessage="CompareValidator"></asp:CompareValidator>
                    </td>
                </tr>
                <tr>
                    <td class="style2">
                        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<asp:Button ID="Button1" runat="server" onclick="Button1_Click" 
                            Text="Update" />
                    </td>
                    <td class="style3">
                        &nbsp; &nbsp;<input id="Reset1" type="reset" value="reset" /></td>
                    <td class="style4">
                        &nbsp;</td>
                </tr>
                <tr>
                    <td class="style2" colspan="3">
                        <asp:Label ID="Label5" runat="server"></asp:Label>
                        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                        <asp:HyperLink ID="HyperLink1" runat="server" 
                            NavigateUrl="~/UserPage.aspx">Back</asp:HyperLink>
                    </td>
                </tr>
            </table>
        </div>
    </div>
    </form>
</body>
</html>
