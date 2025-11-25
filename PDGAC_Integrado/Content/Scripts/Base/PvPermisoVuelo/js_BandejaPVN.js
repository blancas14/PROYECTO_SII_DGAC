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
            { field: "XCONT_PERMISO", hidden: true },
            { field: "FLG_DERIVADO", hidden: true },
            { field: "STR_EXPEDIENTE_TUPA", title: "Expediente", width: "120px" },
            { field: "FULL_NAME_SOLICITANTE", title: "Solicitante", template: '<span class="fa fa-user"></span> #:FULL_NAME_SOLICITANTE#' },
            { field: "RAZON_SOCIAL_OPERADOR", title: "Operador" },
            { field: "DESC_AUTORIZACION", title: "Permiso" },
            { field: "STR_FEC_TRAMITE", title: "Fecha de Solicitud", width: "150px" },
            {
                title: "Acciones"
                , width: "85px"
                , template: '<a href="/PvPermisoVuelo/DetalleTramite?xid=#:XID_PV_SOLICITUD_PERMISO#" class="btn btn-success btn-xs"><span title="Ver detalle de la solicitud" class="glyphicon glyphicon-eye-open"></span></a>&nbsp;' +
                    '<a class="btn btn-success btn-xs k-grid-DerivarSolicitud" data-id="#:XID_PV_SOLICITUD_PERMISO#" data-flg-derivado="#:FLG_DERIVADO#"><span title="Derivar solicitud" class="fa fa-share"></span></a>&nbsp;'
               //'<a href="/PvPermisoVuelo/DerivarSolicitud?xid=#:XID_PV_SOLICITUD_PERMISO#" class="btn btn-success btn-xs"><span title="Derivar solicitud" class="fa fa-share"></span></a>&nbsp;' //+
                //'<a href="/TramitePVI/Download_Report?xid_PermisoVuelo=#:XID_PERMISO_VUELO#" class="btn btn-primary btn-xs"><span title="Imprimir Constancia de Trámite" class="glyphicon glyphicon-print"></span></a>'
            }
        ];

        var gridOptions = {
            dataSource: {
                transport: {
                    read: {
                        url: "/PvPermisoVuelo/ListarSolicitudPVN",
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

        if (grid.length < 1) {
            return;
        }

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
    item += "<input type='radio' class='radio' name='RbtnRadio' onclick='setDataItem(this);' value='" + dataItem.XID_PERMISO_VUELO + "' />";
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

    $("#SolicitudNacional").submit(function (e) {
        e.preventDefault();
        $.ajax({
            dataType: "json",
            url: "/TramiteOnline/TestConnection",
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

        if (radio == null) {
            return bootbox.alert("Seleccione un registro de la tabla");
        }
        else {
            var grid = $("#ajaxDiv>div").data("kendoGrid");
            var row = $(".k-state-selected").closest("tr");
            var dataItem = grid.dataItem(row);
            var url = _url + '?XID_PV_SOLICITUD_PERMISO=' + dataItem.XID_PV_SOLICITUD_PERMISO;
            $(location).attr("href", url);
        }
    });


    $("#btnDerivarPVN").on("click", function (e) {

        var radio = $("input[type='radio']:checked").val();
        var _url = $(this).attr('data-url');

        if (radio == null) {
            return bootbox.alert("Seleccione un registro de la tabla");
        }
        else {
            var grid = $("#ajaxDiv>div").data("kendoGrid");
            var row = $(".k-state-selected").closest("tr");
            var dataItem = grid.dataItem(row);

            if (dataItem.FLG_DERIVADO)
                return bootbox.alert({
                    message: "La solicitud de Permiso de Vuelo ya fue derivado con anterioridad para su colaboración. Para más información presione <strong>VER SITUACIÓN</strong>",
                    callback: function () {
                        $(location).attr("href", "/TramitePVN/Index");
                    }
                })

            var url = _url + '?Index=' + radio;
            var divModal = $(this).attr('data-div');
            var divContenedor = $(this).attr('data-contenedor');

            var seccionModal = ".seccionModal";
            var seccionContenedor = ".contenedor";

            if (divModal) {
                seccionModal = "#" + divModal;
            }

            if (divContenedor) {
                seccionContenedor = "#" + divContenedor;
            }

            $.ajax({
                url: url,
                beforeSend: function () {
                    bloquoteObject();
                },
                success: function (data) {
                    desbloqObject();
                    $(seccionModal).html(data);
                    $(seccionContenedor).modal('show');
                }
            });
        }
    });

    $("#btnSituacionPVN").on("click", function (e) {
        var radio = $("input[type='radio']:checked").val();
        var _url = $(this).attr('data-url');

        if (radio == null) return bootbox.alert("Seleccione un registro de la tabla");

        var grid = $("#ajaxDiv>div").data("kendoGrid");
        var row = $(".k-state-selected").closest("tr");
        var dataItem = grid.dataItem(row);

        if (!dataItem.FLG_DERIVADO)
            return bootbox.alert("El permiso de vuelo aún no se ha derivado. Primero realice la derivación, luego verifique la situación del Permiso de Vuelo");

        var url = _url + '?xid=' + radio;
        $(location).attr("href", url);
    });

    $("#btnRepeat").on("click", function (e) {
        e.preventDefault();

        $('#RAZON_SOCIAL').val("");

        $.ajax({
            dataType: "json",
            url: "/TramiteOnline/TestConnection",
            success: function (data) {
                ajaxGrid.Refresh();
            }
        });
    });

    $("#ajaxDiv").on("click", ".k-grid-DerivarSolicitud", function (e) {
        e.preventDefault();
        var xid = $(this).data("id"); 
        var flgDerivado = $(this).data("flg-derivado");
        //console.log("Valor de flgDerivado:", flgDerivado, "Tipo:", typeof flgDerivado);

        if (flgDerivado) {
            bootbox.alert("La solicitud ya ha sido derivada previamente.");
            return;
        }

        if (xid) {
            var url = '/PvPermisoVuelo/DerivarSolicitud';
            var divModal = $(this).attr('data-div');
            var divContenedor = $(this).attr('data-contenedor');
            var seccionModal = ".seccionModal";
            var seccionContenedor = ".contenedor";

            if (divModal) {
                seccionModal = "#" + divModal;
            }
            if (divContenedor) {
                seccionContenedor = "#" + divContenedor;
            }

            $.ajax({
                type: 'POST',
                url: url,
                data: JSON.stringify({ xid: xid }),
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

});