var total = 0;
var ajaxGrid = function () {
    var initialize = function () {
        var container = $("#ajaxDiv").html("<div></div>");
        var grid = $("div", container);

        var columnOptions = [
            {
                width: 50,
                template: templateFunction,
            },
            {
                width: 50,
                template: templateSituacion,
            },         
            { field: "XID_PV_SOLICITUD_PERMISO", hidden: true },
            { field: "XCONT_SOLICITUD_PERMISO", hidden: true },
            { field: "XID_PV_EMISION_PERMIS_VUELO", hidden: true },
            { field: "FLG_DERIVABLE", hidden: true },
            { field: "FLG_DERIVADO", hidden: true },
            { field: "STR_EXPEDIENTE_TUPA", title: "Expediente", width: "120px" },
            { field: "FULL_NAME_SOLICITANTE", title: "Solicitante", template: '<span class="fa fa-user"></span> #:FULL_NAME_SOLICITANTE#', width: "300px" },
            { field: "RAZON_SOCIAL_OPERADOR", title: "Operador", width: "300px" },
            { field: "DESC_AUTORIZACION", title: "Permiso", width: "300px" },
            { field: "STR_FEC_TRAMITE", title: "Fecha de Solicitud", width: "150px" },
            { field: "DESC_NUM_PERMISO", title: "N° PV", width: "130px" },
            { field: "NUM_ACTUALIZACION", title: "N° Act.", width: "70px" },
            { field: "STR_FEC_EMISION", title: "Fecha de Emisión", width: "150px" },
            {
                title: "Acciones",
                width: "85px",
                template: `<a role="button" data-url="/PvPermisoVuelo/DetalleTramite?xid=#:XID_PV_SOLICITUD_PERMISO#" class="modalMTC btn btn-success btn-xs"><span title="Ver detalle del permiso" class="glyphicon glyphicon-eye-open"></span></a>&nbsp;
                           #if (DESC_NUM_PERMISO !== "N/A") {#
                               <a href="/PvPermisoVuelo/Download_PV?XID_PV_EMISION_PERMIS_VUELO=#:XID_PV_EMISION_PERMIS_VUELO#" class="btn btn-primary btn-xs"><span title="Descargar Permiso de Vuelo" class="glyphicon glyphicon-download"></span></a>
                            #}#
                            #if (FLG_DERIVABLE == true) {#
                                <a class="btn btn-success btn-xs k-grid-DerivarSolicitud" data-id="#:XID_PV_SOLICITUD_PERMISO#" data-flg-derivado="#:FLG_DERIVADO#"><span title="Derivar solicitud" class="fa fa-share"></span></a>&nbsp;
                            #}#`
            }
        ];

        var gridOptions = {
            dataSource: {
                transport: {
                    read: {
                        url: "/PvPermisoVuelo/ListarSolicitudPVI",
                        type: "GET",
                        data: function () {
                            return {
                                FECHA_TRAMITE: $("#FECHA_TRAMITE").data("kendoDatePicker").value(),
                                NRO_TRAMITE: $('#NRO_TRAMITE').val(),
                                SOLICITANTE: $('#SOLICITANTE').val(),
                                OPERADOR: $('#OPERADOR').val()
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
                },
                serverPaging: true
            },
            columns: columnOptions,
            pageable: {
                pageSize: 10
            }
        };

        grid.kendoGrid(gridOptions);
    };

    var refresh = function () {
        var grid = $("#ajaxDiv>div");

        if (grid.length < 1)
            return;

        var records = grid.data("kendoGrid").dataSource;
        total = records.total();
        records.page(1);
    };

    return {
        Initialize: initialize,
        Refresh: refresh
    }
}();

function templateFunction(dataItem) {
    var cell = "";
    var item = "";
    item += "<label>"
    item += "<input type='radio' class='radio' name='RbtnRadio' onclick='setDataItem(this);' value='" + dataItem.XID_PV_SOLICITUD_PERMISO + "' />";
    item += "</label>"
    cell += item;
    return cell;
};

function templateSituacion(dataItem) {
    var cell = "";
    var item = "";
    var item = "<span class='badge' style='background-color:" + dataItem.COLOR + " '>&nbsp;&nbsp;</span>";
    cell += item;
    return cell;
};

function setDataItem(item) {
    UnselectedRow();
    var grid = $("#ajaxDiv>div").data("kendoGrid");
    var row = $(item).closest("tr");
    row.addClass("k-state-selected");
    var dataItem = grid.dataItem(row);
    $("#lblSituación").html(dataItem.DESC_SITUACION_ESP);
}

function UnselectedRow() {
    $('.radio').each(function (idx, item) {
        $(item).closest('tr').removeClass("k-state-selected");
    });
    $("#lblSituación").html('');
}

function _ClearInputs() {
    $("#FECHA_TRAMITE").data("kendoDatePicker").value('');
    $('#NRO_TRAMITE').val('');
    $('#SOLICITANTE').val('');
    $('#OPERADOR').val('');
}

$(function () {
    $("#FECHA_TRAMITE").kendoDatePicker({
        depth: "year",
        start: "year",
        format: "MMMM yyyy",
    });

    $("#TIPO_AUTORIZACION").css("width", "100%").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
        }
    });

    ajaxGrid.Initialize();

    $("#BandejaPVI").submit(function (e) {
        e.preventDefault();
        $.ajax({
            dataType: "json",
            url: "/PvPermisoVuelo/TestConnection",
            success: function (data) {
                ajaxGrid.Refresh();
            }
        });
    });

    $("#btnClear").click(function (e) {
        e.preventDefault();
        _ClearInputs();
        ajaxGrid.Refresh();
    });

    $("#btnTrazabilidadPV").on("click", function (e) {
        var radio = $("input[type='radio']:checked").val();
        var _url = $(this).attr('data-url');

        if (radio == null)
            return bootbox.alert("Seleccione un registro de la tabla");
        else {
            var grid = $("#ajaxDiv>div").data("kendoGrid");
            var row = $(".k-state-selected").closest("tr");
            var dataItem = grid.dataItem(row);
            var url = _url + '?XID_PV_SOLICITUD_PERMISO=' + dataItem.XID_PV_SOLICITUD_PERMISO;
            $(location).attr("href", url);
        }
    });

    $("#ajaxDiv").on("click", ".k-grid-DerivarSolicitud", function (e) {
        e.preventDefault();
        var xid = $(this).data("id"); 

        if (xid) {
            var url = '/PvPermisoVuelo/DerivarSolicitud';
            var divModal = $(this).attr('data-div');
            var divContenedor = $(this).attr('data-contenedor');
            var seccionModal = ".seccionModal";
            var seccionContenedor = ".contenedor";

            if (divModal)
                seccionModal = "#" + divModal;

            if (divContenedor)
                seccionContenedor = "#" + divContenedor;

            $.ajax({
                type: 'POST',
                url: url,
                data: JSON.stringify({ XID_PV_EMISION_PERMIS_VUELO: xid }),
                datatype: 'json',
                contentType: 'application/json',
                beforeSend: function () {
                    bloquoteObject();
                },
                success: function (data) {
                    desbloqObject();
                    $(seccionModal).html(data);
                    $(seccionContenedor).modal('show');
                }
            });
        } else {
            bootbox.alert("Seleccione un registro válido.");
        }
    });

    $("#btnRepeat").on("click", function (e) {
        e.preventDefault();
        UnselectedRow();

        $.ajax({
            dataType: "json",
            url: "/PvPermisoVuelo/TestConnection",
            success: function (data) {
                ajaxGrid.Refresh();
            }
        });
    });
});