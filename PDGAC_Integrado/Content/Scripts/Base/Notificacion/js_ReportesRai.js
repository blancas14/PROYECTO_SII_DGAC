$(document).ready(function () {
    $("#txtFechaIni").css("width", "100%").kendoDatePicker();
    $("#txtFechaFin").css("width", "100%").kendoDatePicker();



    cargarGrid();


    $("#btnBuscar").click(function () {

        if (validDatos()) {
            if (validFecha()) {
                cargarGrid();
            }
        }
    });

    //$("#grid").on("click", ".k-grid-RptVerReporteRai", function (e) {
    //    e.preventDefault();
    //    var grid = $("#gridReportesRai").data("kendoGrid");
    //    var dataItem = grid.dataItem($(e.currentTarget).closest("tr"));

    //    $(this).data("url", "/CargaReportesRai/DetailReporteRai?xid_reporte_Rai=" + dataItem.XID_REPORTE_RAI + "&xid_notificacion=" + dataItem.XID_NOTIFICACION);
    //    $(location).attr("href", $(this).data('url'));

    //});

    $("#btnVerSuceso").click(function () {


        var dataDetalle = $("#grid").data("kendoGrid");
        var itemDatadetalle = dataDetalle.dataItem(dataDetalle.select());
        if (itemDatadetalle != undefined) {

            //var urlx = '/GestionRai/VerRai';
            var urlx = '/GestionRai/RegistrarAC';

            var url = urlx + '?Index=' + itemDatadetalle.XID_REPORTE_RAI + '&Ident=' + itemDatadetalle.IDENTIFICADOR;

            window.location = url;

        }
        else {
            bootbox.alert("Seleccione un registro de la tabla");
        }

    });

    $("#grid").on("click", ".k-grid-DescargarRpt", function (e) {
        e.preventDefault();

        var grid = $("#grid").data("kendoGrid");
        var itemData = grid.dataItem($(this).closest("tr"));
        //console.log(itemData);
        if (itemData != null) {

            var strRuta = "/Notificacion/DownloadDocumento?"
            strRuta += "Index=" + itemData.XID_DATOS_RAI + "&Identificador=" + itemData.IDENTIFICADOR;
            window.open(strRuta);
        }

    });

});

function cargarGrid() {

    $("#grid").html('');


    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                type: "POST",
                url: "/Notificacion/ListarReportesRai",
                contentType: "application/json",
                dataType: 'json'
            },
            parameterMap: function (options, operation) {
                return JSON.stringify({ objDesde: $('#txtFechaIni').val(), objHasta: $('#txtFechaFin').val(), page: options.page, pageSize: options.pageSize });
            }
        },
        schema: {
            data: "l_data",
            total: "pageSize",
            type: 'json',
            model: {
                fields: {
                    XID_REPORTE_RAI: { type: "string" },
                    XID_DATOS_RAI: { type: "string" },
                    RAZON_SOCIAL: { type: "string" },
                    OBS_SUCESO: { type: "string" },
                    FECHA_HORA: { type: "string" },
                    ID_SITUACION_NOTIFICACION: { type: "string" },
                    DESC_SITUACION: { type: "string" },
                    IDENTIFICADOR: { type: "string" }
                }
            }
        },
        pageSize: 25,
        serverPaging: true,
        serverFiltering: true,
        serverSorting: true
    });

    var grid = $("#grid").kendoGrid({

        dataSource: dataSource,
        scrollable: true,
        pageable: true,
        columnResizeHandleWidth: 10,
        resizable: true,
        selectable: "simple",
        //height: 600,
        columns: [
            {
                field: "XID_REPORTE_RAI",
                title: "XID_REPORTE_RAI",
                hidden: true
            }, {
                field: "IDENTIFICADOR",
                title: "IDENTIFICADOR",
                hidden: true
            }, {
                field: "XID_DATOS_RAI",
                title: "XID_DATOS_RAI",
                hidden: true
            }, {
                field: "FECHA_HORA",
                title: "<div style='text-align:center;'><strong>Fecha Suceso</strong></div>",
                width: 120
            }, {
                field: "RAZON_SOCIAL",
                title: "<div style='text-align:center;'><strong>Razón Social</strong></div>",
                width: 200
            }, {
                field: "OBS_SUCESO",
                title: "<div style='text-align:center;'><strong>Observación</strong></div>",
                width: 220
            }, {
                field: "ID_SITUACION_NOTIFICACION",
                title: "ID_SITUACION_NOTIFICACION",
                hidden: true
            }, {
                field: "DESC_SITUACION",
                title: "<div style='text-align:center;'><strong>Situación</strong></div>",
                headerAttributes: {
                    style: "vertical-align: middle;"
                },
                template: function (dataItem) {
                    var claseCSS = '';

                    if (dataItem.ID_SITUACION_NOTIFICACION === "1") {
                        claseCSS = 'badge badge-tramite';

                    } else if (dataItem.ID_SITUACION_NOTIFICACION === "2") {
                        claseCSS = 'badge badge-derivado';
                    } else if (dataItem.ID_SITUACION_NOTIFICACION === "3") {
                        claseCSS = 'badge badge-recepcion';
                    } else {
                        claseCSS = 'badge badge-finalizado';
                    }

                    return '<div style="text-align: center;"><span class="' + claseCSS + '">' + dataItem.DESC_SITUACION + '</span></div>';
                },
                width: 120
            }/*, {
                field: "DESC_SITUACION",
                title: "<div style='text-align:center;'><strong>...</strong></div>",
                headerAttributes: {
                    style: "vertical-align: middle;"
                },
                template: function (dataItem) {
                    
                    var botonDescarga = '';
                    if (dataItem.ID_SITUACION_NOTIFICACION === "4") {
                        botonDescarga = "<a class='btn btn-default btn-xs k-grid-DescargarRpt' data-toggle='tooltip' data-placement='bottom' title='Descargar Reporte'><span class='fa fa-file-pdf-o fa-2x'></span></a>";
                    }

                    return '<div style="text-align: center;">'+ botonDescarga + '</div>';
                },
                width: 30
            }*/]
    });

}

function validDatos() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($("#txtFechaIni").data("kendoDatePicker").value() == null) {
        flg = false;
        $("#txtFechaIni").parents("span").addClass("valError");
        objData.push({ "txtFechaIni": [{ ErrorMessage: "Debe ingresar una fecha inicio valida" }] })
    }
    if ($("#txtFechaFin").data("kendoDatePicker").value() == null) {
        flg = false;
        $("#txtFechaFin").parents("span").addClass("valError");
        objData.push({ "txtFechaFin": [{ ErrorMessage: "Debe ingresar una fecha fin valida" }] })
    }

    if (flg) {
        $("#divError").hide();
    }
    else {
        $("#divError").html('<strong>No se puede grabar</strong><ul id="ulListaError"></ul>');
        errorAddJS("divError", "ulListaError", objData)
    }

    return flg;
}


function validFecha() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($("#txtFechaIni").data("kendoDatePicker").value() > $("#txtFechaFin").data("kendoDatePicker").value()) {
        flg = false;
        $("#txtFechaFin").parents("span").addClass("valError");
        objData.push({ "txtFechaFin": [{ ErrorMessage: "La Fecha Fin no dene ser menor que la Fecha Inicio" }] })
    }

    if (flg) {
        $("#divError").hide();
    }
    else {
        $("#divError").html('<strong>No se puede grabar</strong><ul id="ulListaError"></ul>');
        errorAddJS("divError", "ulListaError", objData)
    }

    return flg;
}