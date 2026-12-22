<%@ Page Language="C#" MasterPageFile="~/main.master" AutoEventWireup="true" CodeFile="ElementMasterEntry.aspx.cs"
    Inherits="COSTING_ADD_ElementMasterEntry" Title="Element Master Entry" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <style type="text/css">
        /* Center Form */.entry-box
        {
            min-height: calc(100vh - 120px);
            display: flex;
            justify-content: center;
            align-items: center;
            padding: 25px;
            box-sizing: border-box;
        }
        /* Main Card */.entry-card
        {
            width: 550px;
            max-width: 100%;
            background: #ffffff;
            border-radius: 10px;
            box-shadow: 0 5px 25px rgba(0,0,0,0.25);
            border-top: 5px solid #1976D2;
            padding: 30px 35px;
        }
        /* Heading */.entry-title
        {
            display: block;
            font-size: 23px;
            font-weight: bold;
            color: #1976D2;
            text-align: center;
            padding-bottom: 15px;
            margin-bottom: 20px;
            border-bottom: 1px solid #dddddd;
        }
        .entry-table
        {
            width: 100%;
        }
        .entry-table td
        {
            padding: 13px 8px;
            font-size: 14px;
            color: #333333;
        }
        .entry-table td:first-child
        {
            width: 35%;
            font-weight: 600;
        }
        /* Textbox */.entry-control
        {
            width: 100%;
            height: 36px;
            padding: 6px 10px;
            border: 1px solid #bfcbd9;
            border-radius: 5px;
            box-sizing: border-box;
            outline: none;
        }
        .entry-control:focus
        {
            border-color: #1976D2;
            box-shadow: 0 0 5px rgba(25,118,210,0.3);
        }
        /* Checkbox */.entry-table input[type=checkbox]
        {
            margin-right: 6px;
            accent-color: #1976D2;
        }
        /* Buttons */.entry-buttons
        {
            text-align: center;
            padding-top: 20px !important;
        }
        .btn-save
        {
            background: #1976D2;
            color: #ffffff;
            border: none;
            padding: 9px 28px;
            border-radius: 5px;
            cursor: pointer;
            font-weight: bold;
            margin-right: 8px;
        }
        .btn-save:hover
        {
            background: #125ca5;
        }
        .btn-cancel
        {
            background: #6c757d;
            color: #ffffff;
            border: none;
            padding: 9px 28px;
            border-radius: 5px;
            cursor: pointer;
            font-weight: bold;
        }
        .btn-cancel:hover
        {
            background: #545b62;
        }
        .entry-message
        {
            display: block;
            text-align: center;
            margin-bottom: 10px;
        }
        @media screen and (max-width: 600px)
        {
            .entry-card
            {
                padding: 20px 15px;
            }
            .entry-table td
            {
                display: block;
                width: 100% !important;
                box-sizing: border-box;
            }
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="body" runat="Server">
    <div class="entry-box">
        <div class="entry-card">
            <asp:Label ID="lblTitle" runat="server" CssClass="entry-title"></asp:Label>
            <asp:Label ID="lblMsg" runat="server" CssClass="entry-message" ForeColor="Red"></asp:Label>
            <table class="entry-table">
                <tr>
                    <td>
                        Element Name <span style="color: red">*</span>
                    </td>
                    <td>
                        <asp:TextBox ID="txtName" runat="server" CssClass="entry-control" MaxLength="50">
                        </asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td>
                        Rate <span style="color: red">*</span>
                    </td>
                    <td>
                        <asp:TextBox ID="txtRate" runat="server" CssClass="entry-control" MaxLength="20">
                        </asp:TextBox>
                        <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" TargetControlID="txtRate"
                            ValidChars="0123456789." runat="server" />
                    </td>
                </tr>
                <tr>
                    <td>
                        Type <span style="color: red">*</span>
                    </td>
                    <td>
                        <asp:DropDownList ID="ddlType" runat="server" Width="100%">
                            <asp:ListItem Value="Direct">Direct</asp:ListItem>
                            <asp:ListItem Value="InDirect">InDirect</asp:ListItem>
                        </asp:DropDownList>
                    </td>
                </tr>
                <tr>
                    <td>
                        Unit <span style="color: red">*</span>
                    </td>
                    <td>
                        <asp:DropDownList ID="ddlUnit" runat="server" Width="100%">
                        </asp:DropDownList>
                    </td>
                </tr>
                <tr>
                    <td>
                        <%-- Plant <span style="color: red">*</span>--%>
                    </td>
                    <td>
                        <asp:DropDownList ID="ddlPlant" Visible="false" runat="server" Width="100%">
                        </asp:DropDownList>
                    </td>
                </tr>
                <tr>
                    <td>
                        Active
                    </td>
                    <td>
                        <asp:CheckBox ID="chkActive" runat="server" Text="Active" Checked="True" />
                    </td>
                </tr>
                <tr>
                    <td colspan="2" class="entry-buttons">
                        <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="btn-save" OnClick="btnSave_Click" />
                        <asp:Button ID="btnCancel" runat="server" Text="Cancel" CssClass="btn-cancel" OnClick="btnCancel_Click" />
                    </td>
                </tr>
            </table>
        </div>
    </div>
</asp:Content>
