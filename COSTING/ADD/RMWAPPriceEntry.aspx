<%@ Page Title="WAP Price Entry" Language="C#" MasterPageFile="~/main.master" AutoEventWireup="true"
    CodeFile="RMWAPPriceEntry.aspx.cs" Inherits="COSTING_ADD_RMWAPPriceEntry" %>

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
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="body" runat="Server">
    <!-- BEGIN CONTENT -->
    <div class="page-content-wrapper">
        <div class="page-content">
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
                                height: 50px; width: 100%; border: 1px solid #9f6000">
                                <div style="vertical-align: middle; margin-top: 10px;">
                                    <asp:Label ID="lblmsg" runat="server" Style="color: #9f6000; font-size: medium; font-weight: bold;
                                        margin-top: 50px; margin-left: 10px;">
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
                        <div class="portlet-title">
                            <div class="caption">
                                <i class="fa fa-reorder"></i>Std Prod Master Entry
                            </div>
                            <div class="tools">
                                <a href="javascript:;" class="collapse"></a>
                                <asp:LinkButton ID="btnClose" CssClass="remove" runat="server" OnClick="btnClose_Click">
                                </asp:LinkButton>
                            </div>
                        </div>
                        <!-- Page Body -->
                        <div class="portlet-body form">
                            <div class="form-horizontal">
                                <div class="form-body">
                                    <br />
                                    <!-- DATE SECTION -->
                                    <div class="row">
                                        <div class="form-group">
                                            <label class="col-md-2 control-label text-right">
                                                From Date
                                            </label>
                                            <div class="col-md-3">
                                                <asp:UpdatePanel ID="UpdatePanel5" runat="server">
                                                    <ContentTemplate>
                                                        <div class="input-group">
                                                            <asp:TextBox ID="txtFromDate" runat="server" CssClass="form-control datepicker" placeholder="dd MMM yyyy"
                                                                TabIndex="6">
                        </asp:TextBox>
                                                            <span class="input-group-addon datepicker-trigger"><i class="fa fa-calendar"></i>
                                                            </span>
                                                        </div>
                                                    </ContentTemplate>
                                                </asp:UpdatePanel>
                                            </div>
                                            <label class="col-md-2 control-label text-right">
                                                To Date
                                            </label>
                                            <div class="col-md-3">
                                                <asp:UpdatePanel ID="UpdatePanel4" runat="server">
                                                    <ContentTemplate>
                                                        <div class="input-group">
                                                            <asp:TextBox ID="txtToDate" runat="server" CssClass="form-control datepicker" placeholder="dd MMM yyyy"
                                                                TabIndex="7" AutoPostBack="true" ValidationGroup="Save" MsgObrigatorio="To Date">
                        </asp:TextBox>
                                                            <span class="input-group-addon datepicker-trigger"><i class="fa fa-calendar"></i>
                                                            </span>
                                                        </div>
                                                    </ContentTemplate>
                                                </asp:UpdatePanel>
                                            </div>
                                        </div>
                                    </div>
                                    <hr />
                                </div>
                            </div>
                            <!-- BUTTON AND POPUP SECTION -->
                            <asp:UpdatePanel ID="UpdatePanel28" runat="server">
                                <ContentTemplate>
                                    <asp:LinkButton ID="CheckCondition" runat="server" BackColor="" CssClass="formlabel">
                                    </asp:LinkButton>
                                    <cc1:ModalPopupExtender ID="ModalPopupPrintSelection" runat="server" BackgroundCssClass="modalBackground"
                                        OnOkScript="oknumber()" OnCancelScript="oncancel()" DynamicServicePath="" Enabled="True"
                                        PopupControlID="popUpPanel5" TargetControlID="CheckCondition">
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
                                                                Do you want to cancel record ?
                                                            </label>
                                                        </div>
                                                        <div class="row">
                                                            <div class="col-md-offset-3 col-md-9">
                                                                <asp:LinkButton ID="Button5" CssClass="btn blue" TabIndex="26" runat="server" Visible="true"
                                                                    OnClick="btnOk_Click">
                                                                    Yes
                                                                </asp:LinkButton>
                                                                <asp:LinkButton ID="Button6" CssClass="btn default" TabIndex="28" runat="server"
                                                                    OnClick="btnCancel1_Click">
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

                                                <i class="fa fa-check-square"></i> Save

                                            </asp:LinkButton>
                                            <asp:LinkButton ID="btnCancel" CssClass="btn default" TabIndex="17" runat="server"
                                                OnClick="btnCancel_Click">

                                                <i class="fa fa-refresh"></i> Cancel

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
    

    <!-- PAGE JAVASCRIPT -->

    <script type="text/javascript">

        function InitializeDatePicker() {

            $('.datepicker').each(function() {

                var obj = $(this);

                if (obj.hasClass('hasDatepicker')) {
                    obj.datepicker('destroy');
                }

                obj.datepicker({
                    dateFormat: 'dd M yy',
                    changeMonth: true,
                    changeYear: true,
                    yearRange: '2020:2035',
                    showAnim: 'slideDown',
                    showButtonPanel: true
                });

            });

        }


        // Initial load and every UpdatePanel refresh

        Sys.Application.add_load(function() {

            InitializeDatePicker();

        });


        // Open calendar on textbox click

        $(document).on('click', '.datepicker', function() {

            $(this).datepicker('show');

        });


        // Open calendar on icon click

        $(document).on('click', '.datepicker-trigger', function() {

            $(this).closest('.input-group')
               .find('.datepicker')
               .datepicker('show');

        });

</script>

</asp:Content>
