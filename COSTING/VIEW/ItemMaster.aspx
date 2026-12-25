<%@ Page Title="Item Master" Language="C#" MasterPageFile="~/main.master" AutoEventWireup="true"
    CodeFile="ItemMaster.aspx.cs" Inherits="COSTING_VIEW_ItemMaster" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <style type="text/css">
        /* ===== Item MASTER MODERN UI ===== */.master-box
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
            Item Master</div>
        <div class="master-toolbar">
            <asp:Button ID="btnAdd" runat="server" Text="Add New Element" Visible="false" CssClass="btn btn-primary"
                OnClick="btnAdd_Click" />
            &nbsp;&nbsp;
            <asp:TextBox ID="txtSearch" runat="server" Width="250px" placeholder="Search Item Name" />
            <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="btn btn-secondary"
                OnClick="btnSearch_Click" />
            <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="btn btn-default"
                OnClick="btnClear_Click" />
        </div>
        <asp:Label ID="lblMsg" runat="server" ForeColor="Red"></asp:Label>
        <asp:GridView ID="gvProcess" runat="server" AutoGenerateColumns="False" CssClass="master-grid"
            DataKeyNames="I_CODE" OnRowCommand="gvProcess_RowCommand" OnRowEditing="gvProcess_RowEditing"
            OnRowCancelingEdit="gvProcess_RowCancelingEdit" OnRowUpdating="gvProcess_RowUpdating"
            EmptyDataText="No records found" Width="100%">
            <Columns>
                <asp:BoundField DataField="I_CODE" HeaderText="ID" Visible="false" />
                <asp:BoundField DataField="SrNo" HeaderText="SrNo" />
                <asp:BoundField DataField="I_CODENO" HeaderText="Item Code" />
                <asp:BoundField DataField="I_NAME" HeaderText="Item Name" />
                <asp:BoundField DataField="I_UOM_CODE" HeaderText="UOM" Visible="false" />
                <asp:BoundField DataField="I_INV_RATE" HeaderText="Rate" Visible="false" />
                <asp:TemplateField HeaderText="As Cast Weight">
                    <ItemTemplate>
                        <%# Eval("AsCastWeight") %>
                    </ItemTemplate>
                    <EditItemTemplate>
                        <asp:TextBox ID="txtAsCastWeight" runat="server" Text='<%# Bind("AsCastWeight") %>'
                            Width="75px" />
                    </EditItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Cast Weight">
                    <ItemTemplate>
                        <%# Eval("CastWeight") %>
                    </ItemTemplate>
                    <EditItemTemplate>
                        <asp:TextBox ID="txtCastWeight" runat="server" Text='<%# Bind("CastWeight") %>' Width="75px" />
                    </EditItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Finish Weight">
                    <ItemTemplate>
                        <%# Eval("FinishWeight") %>
                    </ItemTemplate>
                    <EditItemTemplate>
                        <asp:TextBox ID="txtFinishWeight" runat="server" Text='<%# Bind("FinishWeight") %>'
                            Width="75px" />
                    </EditItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Core Weight">
                    <ItemTemplate>
                        <%# Eval("CoreWeight") %>
                    </ItemTemplate>
                    <EditItemTemplate>
                        <asp:TextBox ID="txtCoreWeight" runat="server" Text='<%# Bind("CoreWeight") %>' Width="75px" />
                    </EditItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Brought Out Cost">
                    <ItemTemplate>
                        <%# Eval("broughtoutCost") %>
                    </ItemTemplate>
                    <EditItemTemplate>
                        <asp:TextBox ID="txtBroughtOutCost" runat="server" Text='<%# Bind("broughtoutCost") %>'
                            Width="75px" />
                    </EditItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Offloading Cost">
                    <ItemTemplate>
                        <%# Eval("OffloadingCost") %>
                    </ItemTemplate>
                    <EditItemTemplate>
                        <asp:TextBox ID="txtOffloadingCost" runat="server" Text='<%# Bind("OffloadingCost") %>'
                            Width="75px" />
                    </EditItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Special Process Cost">
                    <ItemTemplate>
                        <%# Eval("SpecialProcessCost") %>
                    </ItemTemplate>
                    <EditItemTemplate>
                        <asp:TextBox ID="txtSpecialProcessCost" runat="server" Text='<%# Bind("SpecialProcessCost") %>'
                            Width="75px" />
                    </EditItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Inhouse MC Cost">
                    <ItemTemplate>
                        <%# Eval("inhouseMCCost") %>
                    </ItemTemplate>
                    <EditItemTemplate>
                        <asp:TextBox ID="txtInhouseMCCost" runat="server" Text='<%# Bind("inhouseMCCost") %>'
                            Width="75px" />
                    </EditItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Active" Visible="false">
                    <ItemTemplate>
                        <%# Convert.ToBoolean(Eval("I_ACTIVE_IND")) ? "Yes" : "No" %>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Attachment">
                    <ItemTemplate>
                        <asp:HyperLink ID="lnkAttachment" runat="server" Text="View File" NavigateUrl='<%# ResolveUrl("~/UpLoadPath/ItemMaster/" + Eval("I_CODE").ToString() + "/" + Eval("I_FILE").ToString()) %>'
                            Target="_blank" Visible='<%# !String.IsNullOrEmpty(Convert.ToString(Eval("I_FILE"))) %>'>
                        </asp:HyperLink>
                    </ItemTemplate>
                    <EditItemTemplate>
                        <asp:FileUpload ID="fuPOAttachment" runat="server" CssClass="form-control" />
                    </EditItemTemplate>
                </asp:TemplateField>
                <asp:CommandField ShowEditButton="True" EditText="Edit" UpdateText="Save" CancelText="Cancel" />
            </Columns>
        </asp:GridView>
    </div>
</asp:Content>
