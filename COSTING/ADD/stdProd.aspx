<%@ Page Title="Std Production Entry" Language="C#" MasterPageFile="~/main.master" AutoEventWireup="true"
    CodeFile="stdProd.aspx.cs" Inherits="COSTING_ADD_stdProd" %>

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

    <script type="text/javascript">
        function oknumber(sender, e) {
            $find('ModalPopupPrintSelection').hide();
            __doPostBack('Button5', e);
        }
        function oncancel(sender, e) {
            $find('ModalPopupPrintSelection').hide();
            __doPostBack('Button6', e);
        }
        
    </script>

    <script type="text/javascript">
        function Showalert() {
            $('#Avisos').fadeIn(6000)
            $('#Avisos').fadeOut(6000)
            $("#up").click();
        }
    </script>

    <script type="text/javascript">
        function Showalert() {
            $('#MSG').fadeIn(6000)
            $('#MSG').fadeOut(6000)
            $("#up").click();
        }
    </script>

    <script type="text/javascript">
        Sys.WebForms.PageRequestManager.getInstance().add_pageLoaded(function(evt, args) {
            jQuery("#<%=ddlProcess.ClientID %>").select2();
            jQuery("#<%=ddlItem.ClientID %>").select2();
        });
    </script>

    <div class="entry-box">
        <div class="entry-card">
            <asp:Label ID="lblTitle" runat="server" CssClass="entry-title"></asp:Label>
            <asp:Label ID="lblMsg" runat="server" CssClass="entry-message" ForeColor="Red"></asp:Label>
            <div class="form-body">
                <div class="row">
                    <div class="col-md-12">
                        <label class="col-md-3 control-label">
                            <span class="required">*</span> Process</label>
                        <div class="col-md-9">
                            <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                                <ContentTemplate>
                                    <asp:DropDownList runat="server" TabIndex="2" MsgObrigatorio="User Name" ID="ddlProcess"
                                        AutoPostBack="True" CssClass="select2" Width="100%">
                                    </asp:DropDownList>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </div>
                    </div>
                </div>
                <div class="row">
                    <div class="col-md-12">
                        <label class="col-md-3 control-label">
                            <span class="required">*</span> Item</label>
                        <div class="col-md-9">
                            <asp:UpdatePanel ID="UpdatePanel3" runat="server">
                                <ContentTemplate>
                                    <asp:DropDownList runat="server" TabIndex="4" ID="ddlItem" AutoPostBack="True" CssClass="select2"
                                        Width="100%">
                                    </asp:DropDownList>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </div>
                    </div>
                </div>
                <div class="row">
                    <div class="col-md-12">
                        <label class="col-md-3 control-label">
                            <span class="required">*</span> Std Prod</label>
                        <div class="col-md-9">
                            <asp:UpdatePanel ID="UpdatePanel5" runat="server">
                                <ContentTemplate>
                                    <asp:TextBox CssClass="form-control " ID="txtstdProd" placeholder="Std Prod" TabIndex="1"
                                        runat="server" MaxLength="50" MsgObrigatorio="Std Prod"></asp:TextBox>
                                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender4" TargetControlID="txtstdProd"
                                        ValidChars="0123456789." runat="server" />
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </div>
                    </div>
                </div>
                <div class="row">
                    <div class="col-md-12">
                        <div class="form-group">
                            <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="btn-save" OnClick="btnSave_Click" />
                            <asp:Button ID="btnCancel" runat="server" Text="Cancel" CssClass="btn-cancel" OnClick="btnCancel_Click" />
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
    <link href="../../assets/Avisos/Avisos.css" rel="stylesheet" type="text/css" />

    <script src="../../assets/Avisos/Avisos.js" type="text/javascript"></script>

    <script src="../../assets/JS/Util.js" type="text/javascript"></script>

    <script src="../../assets/scripts/jquery-1.7.1.min.js" type="text/javascript"></script>

    <script src="../../assets/plugins/jquery-1.10.2.min.js" type="text/javascript"></script>

    <script src="../../assets/plugins/jquery-migrate-1.2.1.min.js" type="text/javascript"></script>

    <!-- IMPORTANT! Load jquery-ui-1.10.3.custom.min.js
    before bootstrap.min.js to fix bootstrap tooltip conflict with jquery ui tooltip
    -->

    <script src="../../../assets/plugins/jquery-ui/jquery-ui-1.10.3.custom.min.js" type="text/javascript"></script>

    <script src="../../assets/plugins/bootstrap/js/bootstrap.min.js" type="text/javascript"></script>

    <script src="../../assets/plugins/bootstrap-hover-dropdown/twitter-bootstrap-hover-dropdown.min.js"
        type="text/javascript"></script>

    <script src="../../assets/plugins/jquery-slimscroll/jquery.slimscroll.min.js" type="text/javascript"></script>

    <script src="../../assets/plugins/jquery.blockui.min.js" type="text/javascript"></script>

    <script src="../../assets/plugins/jquery.cokie.min.js" type="text/javascript"></script>

    <script src="../../assets/plugins/uniform/jquery.uniform.min.js" type="text/javascript"></script>

    <script src="../../assets/plugins/select2/select2.js" type="text/javascript"></script>

    <!-- END CORE PLUGINS -->
    <!-- BEGIN PAGE LEVEL
    PLUGINS -->

    <script src="../../../assets/plugins/flot/jquery.flot.js" type="text/javascript"></script>

    <script src="../../../assets/plugins/flot/jquery.flot.resize.js" type="text/javascript"></script>

    <script src="../../../assets/plugins/jquery.pulsate.min.js" type="text/javascript"></script>

    <script src="../../assets/plugins/bootstrap-daterangepicker/moment.min.js" type="text/javascript"></script>

    <script src="../../assets/plugins/bootstrap-daterangepicker/daterangepicker.js" type="text/javascript"></script>

    <script src="../../assets/plugins/gritter/js/jquery.gritter.js" type="text/javascript"></script>

    <!-- IMPORTANT! fullcalendar depends on jquery-ui-1.10.3.custom.min.js
    for drag & drop support -->

    <script src="../../../assets/plugins/fullcalendar/fullcalendar/fullcalendar.min.js"
        type="text/javascript"></script>

    <!-- END PAGE LEVEL PLUGINS -->
    <!-- BEGIN PAGE
    LEVEL SCRIPTS -->

    <script src="../../assets/scripts/app.js" type="text/javascript"></script>

    <!-- END PAGE LEVEL SCRIPTS -->
</asp:Content>
