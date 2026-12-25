<%@ Page Title="WAP Price" Language="C#" MasterPageFile="~/main.master" AutoEventWireup="true"
    CodeFile="RMWAPPrice.aspx.cs" Inherits="COSTING_VIEW_RMWAPPrice" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <style type="text/css">
        /* ===== PROCESS MASTER MODERN UI ===== */.master-box
        {
            width: 90%;
            max-width: 100%;
            margin: 35px auto !important;
            padding: 22px 25px;
            background: #ffffff;
            border: 1px solid #e2e8f0;
            border-radius: 10px;
            box-shadow: 0 4px 18px rgba(15, 23, 42, 0.08);
        }
        /* Page Heading */.master-title
        {
            font-size: 23px !important;
            font-weight: 700;
            color: #1e3a8a !important;
            text-align: center;
            padding: 0 0 16px;
            margin-bottom: 18px;
            border-bottom: 2px solid #e2e8f0;
            letter-spacing: 0.4px;
        }
        /* Toolbar */.master-toolbar
        {
            display: flex;
            justify-content: center;
            align-items: center;
            flex-wrap: wrap;
            gap: 10px;
            margin: 15px auto 22px;
        }
        /* Search Box */.master-toolbar input[type="text"]
        {
            height: 36px;
            width: 250px;
            padding: 6px 12px;
            border: 1px solid #cbd5e1;
            border-radius: 6px;
            font-size: 13px;
            outline: none;
        }
        .master-toolbar input[type="text"]:focus
        {
            border-color: #2563eb;
            box-shadow: 0 0 0 3px rgba(37, 99, 235, 0.12);
        }
        /* Buttons */.master-toolbar input[type="submit"], .master-toolbar input[type="button"], .master-toolbar button
        {
            height: 36px;
            padding: 0 17px;
            border-radius: 6px;
            font-weight: 600;
            font-size: 13px;
            cursor: pointer;
            transition: all 0.2s ease;
        }
        /* Primary Button */.master-toolbar .btn-primary
        {
            background: #2563eb !important;
            color: #ffffff !important;
            border: 1px solid #2563eb !important;
        }
        .master-toolbar .btn-primary:hover
        {
            background: #1d4ed8 !important;
        }
        /* Other Buttons */.master-toolbar .btn-secondary, .master-toolbar .btn-default
        {
            background: #f1f5f9 !important;
            color: #334155 !important;
            border: 1px solid #cbd5e1 !important;
        }
        .master-toolbar .btn-secondary:hover, .master-toolbar .btn-default:hover
        {
            background: #e2e8f0 !important;
        }
        /* GridView */.master-grid
        {
            width: 100%;
            margin: 15px auto !important;
            border-collapse: collapse;
            border: 1px solid #e2e8f0;
            font-size: 13px;
        }
        /* Grid Header */.master-grid th
        {
            background: #1e3a8a !important;
            color: #ffffff !important;
            padding: 11px 12px;
            text-align: left;
            font-weight: 600;
            border: 1px solid #1e40af;
        }
        /* Grid Cells */.master-grid td
        {
            padding: 10px 12px;
            color: #334155 !important;
            border: 1px solid #e2e8f0;
            background: #ffffff;
        }
        /* Alternate Rows */.master-grid tr:nth-child(even) td
        {
            background: #f8fafc;
        }
        /* Hover */.master-grid tr:hover td
        {
            background: #eff6ff;
        }
        /* Grid Links */.master-grid a
        {
            color: #2563eb !important;
            font-weight: 600;
            text-decoration: none;
        }
        .master-grid a:hover
        {
            color: #1d4ed8 !important;
            text-decoration: underline;
        }
        /* Message */.master-box span
        {
            font-size: 13px;
        }
        /* Responsive */@media screen and (max-width: 768px)
        {
            .master-box
            {
                width: 96%;
                padding: 12px;
            }
            .master-toolbar
            {
                flex-direction: column;
            }
            .master-toolbar input[type="text"]
            {
                width: 100%;
            }
            .master-grid
            {
                font-size: 11px;
            }
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="body" runat="Server">
    <div class="master-box">
        <div class="master-title">
            WAP Price Master</div>
        <div class="master-toolbar">
            <asp:Button ID="btnAdd" runat="server" Text="Add WAP Price" CssClass="btn btn-primary"
                OnClick="btnAdd_Click" />
            &nbsp;&nbsp;
            <asp:TextBox ID="txtSearch" runat="server" Width="250px" placeholder="Search WAP Price" />
            <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="btn btn-secondary"
                OnClick="btnSearch_Click" />
            <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="btn btn-default"
                OnClick="btnClear_Click" />
        </div>
        <asp:Label ID="lblMsg" runat="server" ForeColor="Red"></asp:Label>
        <asp:GridView ID="gvProcess" runat="server" AutoGenerateColumns="False" CssClass="master-grid"
            DataKeyNames="wapId" OnRowCommand="gvProcess_RowCommand" EmptyDataText="No records found"
            Width="100%">
            <Columns>
                <asp:BoundField DataField="wapId" HeaderText="Process ID" Visible="false" />
                <asp:BoundField DataField="SrNo" HeaderText="SrNo" />
                <asp:BoundField DataField="fdate" HeaderText="From Date" DataFormatString="{0:dd-MM-yyyy}" />
                <asp:BoundField DataField="tdate" HeaderText="To Date" DataFormatString="{0:dd-MM-yyyy}" />
                <asp:TemplateField HeaderText="Active">
                    <ItemTemplate>
                        <%# Convert.ToBoolean(Eval("Active")) ? "Yes" : "No" %>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:BoundField DataField="companyCode" HeaderText="Company Code" Visible="false" />
                <asp:BoundField DataField="createddate" HeaderText="Created Date" DataFormatString="{0:dd-MM-yyyy HH:mm}" />
                <asp:BoundField DataField="createdby" HeaderText="Created By" Visible="false" />
                <asp:TemplateField HeaderText="Action">
                    <ItemTemplate>
                        <asp:LinkButton ID="lnkView" runat="server" Text="View" CommandName="VIEW" CommandArgument='<%# Eval("wapId") %>' />
                        &nbsp;|&nbsp;
                        <asp:LinkButton ID="lnkEdit" runat="server" Text="Edit" CommandName="PROCESS_EDIT" Visible="false"
                            CommandArgument='<%# Eval("wapId") %>' Enabled='<%# Convert.ToBoolean(Eval("Active")) %>' />
                         
                        <asp:LinkButton ID="lnkDelete" runat="server" Text="Delete" CommandName="PROCESS_DELETE"
                            CommandArgument='<%# Eval("wapId") %>' OnClientClick="return confirm('Are you sure you want to delete this process?');" />
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
    </div>
</asp:Content>
