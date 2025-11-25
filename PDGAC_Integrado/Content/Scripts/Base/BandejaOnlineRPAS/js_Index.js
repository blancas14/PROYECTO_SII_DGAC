var checkedIds = {};
var total = 0;
var ajaxGrid = function () {
    var initialize = function () {
        var container = $("#ajaxDiv").html("<div></div>");
        var grid = $("div", container);

        var columnOptions = [
            { field: "CONT_SOLICITUD", hidden: true },
            { field: "ID_SOLICITUD_RPAS", hidden: true },
            { field: "STR_EXPEDIENTE", width: "220px", title: "EXPEDIENTE", template: '<p class="p_content"><span class="fa fa-file color_icon"></span> #:STR_EXPEDIENTE#</p> <p class="p_content"><span class="fa fa-calendar color_icon"></span> #:STR_FEC_SOLICITUD#</p>' },
            { field: "NOM_SOLICITANTE", width: "300px", title: "SOLICITANTE", template: '<p class="p_content"><span class="fa fa-user color_icon"></span> #:NOM_SOLICITANTE#</p> <p class="p_content"><span class="fa fa-address-card-o color_icon"></span> #:DESC_TIPO_DOCUMENTO#: #:NUMERO_DOC# </p>' },
            { field: "DESC_TIPO_ACTIVIDAD", width: "250px", title: "ACTIVIDAD" },
            { field: "DESC_ESTADO", width: "150px", title: "ESTADO" }
        ];

        var gridOptions = {
            dataSource: {
                transport: {
                    read: {
                        url: "/BandejaOnlineRPAS/ListarSolicitudOnline",
                        type: "GET",
                        data: function () {
                            return {
                                NOM_SOLICITANTE: $('#PERSONAL_AERONAUTICO').val(),
                                ID_TIPO_DOCUMENTO: $.trim($("#TIPO_DOCUMENTO").data("kendoComboBox").value()),
                                NUMERO_DOC: $('#NUMERO_DOCUMENTO').val(),
                                STR_EXPEDIENTE: $('#STR_EXPEDIENTE').val(),
                                STR_TIPO_ACTIVIDAD: $.trim($("#l_TipoPractica").data("kendoMultiSelect").value().join())
                            };
                        }
                    }
                },
                schema: {
                    data: "DATA",
                    total: "TOTAL"
                },
                requestStart: function () {
                    if (!total) kendo.ui.progress(grid, true);
                },
                requestEnd: function () {
                    if (!total) kendo.ui.progress(grid, false);
                    checkedIds = {};
                },
                serverPaging: true
            },
            columns: columnOptions,
            selectable: 'simple',
            pageable: {
                pageSize: 20
            }
        };

        grid.kendoGrid(gridOptions).delegate("tbody>tr", "click", function (e) {
            var row = e.currentTarget;
            var selectedItem = grid.data("kendoGrid").dataItem(row);

            $("#btnAtencionSol").data("url", "/BandejaOnlineRPAS/Solicitud?XCONT_SOLICITUD=" + selectedItem.XCONT_SOLICITUD).prop("disabled", false);

        });

    };

    var refresh = function () {
        var grid = $("#ajaxDiv>div");

        if (grid.length < 1) {
            return;
        }

        var records = grid.data("kendoGrid").dataSource;

        total = records.total();

        records.page(1);

        $("#btnAtencionSol").prop("disabled", true);
    };

    return {
        Initialize: initialize,
        Refresh: refresh
    }
}();


$(function () {

    $("#btnAtencionSol").prop("disabled", true);

    $("#TIPO_DOCUMENTO").css("width", "100%").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
        },
    });

    $("#l_TipoPractica").kendoMultiSelect({
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function (e) {
        }
    });

    ajaxGrid.Initialize();

    $("#BusquedaConceptoPagoOnline").submit(function (e) {
        e.preventDefault();
        $.ajax({
            dataType: "json",
            url: "/BandejaOnlineRPAS/TestConnection",
            success: function (data) {
                ajaxGrid.Refresh();
            }
        });
    });

    $("#btnAtencionSol").on("click", function (e) {
        e.preventDefault();
        $(location).attr("href", $(this).data('url'));
    });
    
    $("#btnRepeat").on("click", function (e) {
        e.preventDefault();

        $('#PERSONAL_AERONAUTICO').val("");
        $("#TIPO_DOCUMENTO").data("kendoComboBox").value('');
        $('#NUMERO_DOCUMENTO').val("");
        $('#STR_EXPEDIENTE').val("");
        $("#l_TipoPractica").data("kendoMultiSelect").value('');

        $.ajax({
            dataType: "json",
            url: "/BandejaOnlineRPAS/TestConnection",
            success: function (data) {
                ajaxGrid.Refresh();
            }
        });
    });


    $("#btnExport").click(function () {
        fn_Exportar();
    });
});


function fn_Exportar() {

    var In_Solicitante = $("#PERSONAL_AERONAUTICO").val();
    var In_Expediente = $("#STR_EXPEDIENTE").val();
    var Id_TipoDocumento = $("#TIPO_DOCUMENTO").data("kendoComboBox").value();
    var In_NumDoc = $("#NUMERO_DOCUMENTO").val();
    var Id_TipoPractica = "";


    if ($("#l_TipoPractica").data("kendoMultiSelect").value() == null || $("#l_TipoPractica").data("kendoMultiSelect").value() == "")
        Id_TipoPractica = "0";
    else
        Id_TipoPractica = $("#l_TipoPractica").data("kendoMultiSelect").value().join();


    var strRuta = "/BandejaOnlineRPAS/ExportToExcelRPT?"
    strRuta += "In_Solicitante=" + In_Solicitante;
    strRuta += "&In_Expediente=" + In_Expediente;
    strRuta += "&Id_TipoDocumento=" + Id_TipoDocumento;
    strRuta += "&In_NumDoc=" + In_NumDoc;
    strRuta += "&Id_TipoPractica=" + Id_TipoPractica;

    window.open(strRuta);
}
