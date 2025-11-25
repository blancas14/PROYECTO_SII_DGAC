<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="rptInterface.aspx.cs" Inherits="PDGAC_Integrado.Content.reporte.rptInterface" %>

<%@ Register Assembly="Microsoft.ReportViewer.WebForms, Version=11.0.0.0, Culture=neutral, PublicKeyToken=89845dcd8080cc91" Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title></title>
    <style>
        #ReportView_ctl09 {
          overflow:visible !important;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div id="divMensaje" runat="server"></div>
        <rsweb:ReportViewer ID="ReportView" width="100%" Visible="true" runat="server" Height="100%"></rsweb:ReportViewer>
        <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    </form>
</body>
</html>
