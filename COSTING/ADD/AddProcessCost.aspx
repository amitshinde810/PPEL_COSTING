<%@ Page Title="Add Process Cost" Language="C#" MasterPageFile="~/main.master" AutoEventWireup="true"
    CodeFile="AddProcessCost.aspx.cs" Inherits="COSTING_ADD_AddProcessCost" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <link href="<%= ResolveUrl("~/assets/plugins/jquery-ui/jquery-ui-1.10.3.custom.min.css") %>"
        rel="stylesheet" type="text/css" />
    <style type="text/css">
        .ui-datepicker
        {
            z-index: 999999 !important;
            font-size: 13px;
        }
        .datepicker-trigger
        {
            cursor: pointer;
        }
        .input-group .form-control
        {
            background-color: #fff;
        }
        .master-grid input[type=text]
        {
            text-align: right;
            padding: 4px;
            height: 30px;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="body" runat="Server">
    <!-- BEGIN CONTENT -->
    <div class="page-content-wrapper">
        <div class="page-content">
            <!-- MESSAGE SECTION -->
            <div class="row">
                <div class="col-md-12">
                    <div id="Avisos">
                    </div>
                </div>
            </div>
            <div class="row">
                <div id="MSG" class="col-md-12">
                    <asp:UpdatePanel ID="UpdatePanel27" runat="server">
                        <ContentTemplate>
                            <asp:Panel ID="PanelMsg" runat="server" Visible="false" Style="background-color: #feefb3;
                                min-height: 50px; width: 100%; border: 1px solid #9f6000;">
                                <div style="padding: 12px;">
                                    <asp:Label ID="lblmsg" runat="server" Style="color: #9f6000; font-size: medium; font-weight: bold;">
                                    </asp:Label>
                                </div>
                            </asp:Panel>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </div>
            </div>
            <br />
            <div class="row">
                <div class="col-md-12">
                    <div class="portlet box green">
                        <!-- HEADER -->
                        <div class="portlet-title">
                            <div class="caption">
                                <i class="fa fa-reorder"></i>Process Cost Entry
                            </div>
                            <div class="tools">
                                <a href="javascript:;" class="collapse"></a>
                                <asp:LinkButton ID="btnClose" CssClass="remove" runat="server" OnClick="btnClose_Click">
                                </asp:LinkButton>
                            </div>
                        </div>
                        <!-- PAGE BODY -->
                        <div class="portlet-body form">
                            <div class="form-horizontal">
                                <div class="form-body">
                                    <br />
                                    <!-- DATE SECTION -->
                                    <asp:UpdatePanel ID="UpdatePanelDates" runat="server">
                                        <ContentTemplate>
                                            <!-- DATE SECTION -->
                                            <div class="row">
                                                <div class="form-group">
                                                    <!-- FROM DATE -->
                                                    <div class="col-md-2">
                                                    </div>
                                                    <label class="col-md-1 control-label">
                                                        Entry No
                                                    </label>
                                                    <div class="col-md-2">
                                                        <div class="input-group">
                                                            <asp:TextBox ID="txtEntryNo" ReadOnly="true"  runat="server" CssClass="form-control"
                                                                autocomplete="off">
                                                            </asp:TextBox>
                                                        </div>
                                                    </div>
                                                    <label class="col-md-1 control-label">
                                                        Entry Date
                                                    </label>
                                                    <div class="col-md-2">
                                                        <div class="input-group">
                                                            <asp:TextBox ID="txtFromDate" runat="server" CssClass="form-control datepicker" autocomplete="off">
                                                            </asp:TextBox>
                                                            <span class="input-group-addon datepicker-trigger"><i class="fa fa-calendar"></i>
                                                            </span>
                                                        </div>
                                                    </div>
                                                    <!-- TO DATE -->
                                                    <label class="col-md-1 control-label">
                                                        <%-- To Date--%>
                                                    </label>
                                                    <div class="col-md-2">
                                                        <div class="input-group">
                                                            <asp:TextBox ID="txtToDate" Visible="false" runat="server" CssClass="form-control datepicker"
                                                                autocomplete="off">
                                                            </asp:TextBox>
                                                        </div>
                                                    </div>
                                                </div>
                                            </div>
                                        </ContentTemplate>
                                    </asp:UpdatePanel>
                                    <div class="row">
                                        <div class="col-md-12">
                                            <div class="form-group">
                                                <div class="col-md-1">
                                                </div>
                                                <label class="col-md-2 control-label">
                                                    <span class="required">*</span> Process</label>
                                                <div class="col-md-4">
                                                    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                                                        <ContentTemplate>
                                                            <asp:DropDownList runat="server" TabIndex="2" MsgObrigatorio="Process Name" ID="ddlProcess"
                                                                AutoPostBack="True" CssClass="select2" Width="100%">
                                                            </asp:DropDownList>
                                                        </ContentTemplate>
                                                    </asp:UpdatePanel>
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-md-12">
                                            <div class="form-group">
                                                <div class="col-md-1">
                                                </div>
                                                <label class="col-md-2 control-label">
                                                    <span class="required">*</span> Plant</label>
                                                <div class="col-md-4">
                                                    <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                                                        <ContentTemplate>
                                                            <asp:DropDownList runat="server" TabIndex="2" MsgObrigatorio="Plant Name" ID="ddlPlant"
                                                                AutoPostBack="True" CssClass="select2" Width="100%">
                                                            </asp:DropDownList>
                                                        </ContentTemplate>
                                                    </asp:UpdatePanel>
                                                </div>
                                                <div class="col-md-2">
                                                    <asp:Button ID="Button1" runat="server" Text="Load" CssClass="btn btn-secondary"
                                                        OnClick="btnSearch_Click" />
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                    <hr />
                                    <div class="row">
                                        <div class="form-group">
                                            <div class="col-md-2">
                                            </div>
                                            <div class="col-md-8">
                                                <asp:UpdatePanel ID="UpdatePl1" runat="server">
                                                    <ContentTemplate>
                                                        <asp:GridView ID="gvProcess" runat="server" AutoGenerateColumns="False" CssClass="master-grid"
                                                            DataKeyNames="I_CODE" EmptyDataText="No records found" Width="100%">
                                                            <Columns>
                                                                <asp:BoundField DataField="I_CODE" HeaderText="I_CODE" Visible="false" />
                                                                <asp:BoundField DataField="SrNo" HeaderText="SrNo" />
                                                                <asp:BoundField DataField="ItemCode" HeaderText="ItemCode" />
                                                                <asp:BoundField DataField="ItemName" HeaderText="ItemName" />
                                                                <asp:BoundField DataField="stdprod" HeaderText="Std Prod" />
                                                                <asp:TemplateField HeaderText="Actual Prod">
                                                                    <ItemTemplate>
                                                                        <asp:TextBox ID="txtActProd" runat="server" Text='<%# Eval("ActProd") %>' CssClass="form-control"
                                                                            Width="100px">
                </asp:TextBox>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                            </Columns>
                                                        </asp:GridView>
                                                    </ContentTemplate>
                                                </asp:UpdatePanel>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <!-- BUTTON AND POPUP SECTION -->
                            <asp:UpdatePanel ID="UpdatePanel28" runat="server" UpdateMode="Conditional">
                                <ContentTemplate>
                                    <asp:LinkButton ID="CheckCondition" runat="server" CssClass="formlabel" Style="display: none;">
                                    </asp:LinkButton>
                                    <!-- MODAL POPUP -->
                                    <cc1:ModalPopupExtender ID="ModalPopupPrintSelection" runat="server" BackgroundCssClass="modalBackground"
                                        PopupControlID="popUpPanel5" TargetControlID="CheckCondition" Enabled="True">
                                    </cc1:ModalPopupExtender>
                                    <asp:Panel ID="popUpPanel5" runat="server" Style="display: none;">
                                        <div class="portlet box blue">
                                            <div class="portlet-title">
                                                <div class="captionPopup">
                                                    Alert
                                                </div>
                                            </div>
                                            <div class="portlet-body form">
                                                <div class="form-horizontal">
                                                    <div class="form-body">
                                                        <div class="row">
                                                            <label class="col-md-12 control-label">
                                                                Do you want to cancel record?
                                                            </label>
                                                        </div>
                                                        <br />
                                                        <div class="row">
                                                            <div class="col-md-offset-3 col-md-9">
                                                                <asp:LinkButton ID="Button5" CssClass="btn blue" runat="server" OnClick="btnOk_Click">
                                                                    Yes
                                                                </asp:LinkButton>
                                                                <asp:LinkButton ID="Button6" CssClass="btn default" runat="server" OnClick="btnCancel1_Click">
                                                                    No
                                                                </asp:LinkButton>
                                                            </div>
                                                        </div>
                                                    </div>
                                                </div>
                                            </div>
                                        </div>
                                    </asp:Panel>
                                    <!-- SAVE / CANCEL BUTTONS -->
                                    <div class="form-actions fluid">
                                        <div class="col-md-offset-4 col-md-9">
                                            <asp:LinkButton ID="btnSubmit" CssClass="btn green" TabIndex="16" runat="server"
                                                OnClick="btnSubmit_Click">

                                                <i class="fa fa-check-square"></i>
                                                Save

                                            </asp:LinkButton>
                                            <asp:LinkButton ID="btnCancel" CssClass="btn default" TabIndex="17" runat="server"
                                                OnClick="btnCancel_Click">

                                                <i class="fa fa-refresh"></i>
                                                Cancel

                                            </asp:LinkButton>
                                        </div>
                                    </div>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
    <!-- END PAGE CONTENT -->
    <!-- DATEPICKER JAVASCRIPT -->

    <script type="text/javascript">

        function InitializeDatePicker() {

            if (typeof jQuery === "undefined" ||
            typeof jQuery.fn.datepicker !== "function") {
                if (window.console) {
                    console.error("jQuery UI DatePicker is not loaded.");
                }
                return;
            }

            $(".datepicker").each(function() {

                var obj = $(this);

                if (obj.hasClass("hasDatepicker")) {
                    obj.datepicker("destroy");
                }

                obj.datepicker({
                    dateFormat: "dd M yy",
                    changeMonth: true,
                    changeYear: true,
                    yearRange: "2020:2035",
                    showAnim: "slideDown",
                    showButtonPanel: true,
                    beforeShow: function(input, inst) {
                        setTimeout(function() {
                            inst.dpDiv.css("z-index", 999999);
                        }, 0);
                    }
                });

            });

        }

        // Initial page load
        $(document).ready(function() {
            InitializeDatePicker();
        });

        // After UpdatePanel postback
        if (typeof Sys !== "undefined" &&
        Sys.Application) {

            Sys.Application.add_load(function() {
                InitializeDatePicker();
            });

        }

        // Calendar icon click
        $(document).off("click.wapDate", ".datepicker-trigger")
        .on("click.wapDate", ".datepicker-trigger", function(e) {

            e.preventDefault();

            $(this)
                .closest(".input-group")
                .find(".datepicker")
                .datepicker("show");

        });

    </script>

</asp:Content>
