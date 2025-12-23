<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="AutoCompleteExcelDemo._Default" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>USA Counties AutoComplete (Excel)</title>
</head>
<body>
    <form id="form1" runat="server">
        <asp:ScriptManager ID="ScriptManager1" runat="server" />

        <div style="padding: 20px;">
            <h2>USA Counties Search</h2>
            
            <div style="margin-top: 20px;">
                <asp:Label ID="Label1" runat="server" Text="County: " />
                <asp:TextBox ID="txtCounty" runat="server" Width="300" autocomplete="off" />
            </div>

            <ajaxToolkit:AutoCompleteExtender
                ID="aceCounties"
                runat="server"
                TargetControlID="txtCounty"
                ServicePath="~/CountyService.asmx"
                ServiceMethod="GetUsaCounties"
                MinimumPrefixLength="2"
                CompletionInterval="250"
                EnableCaching="true"
                CompletionSetCount="10" />
        </div>
    </form>
</body>
</html>