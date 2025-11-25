$(document).ready(function () {
    $(window).load(function () {
        cargarGrid();
        $("#div_estados").hide();
    });

    $("#ID_SITUACION").css("width", "100%").kendoComboBox({
        placeholder: "[TODOS]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            cargarGrid();
        }
    });

    $("#XID_PV_ESTADO_DERIVACION").css("width", "100%").kendoComboBox(
        {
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

    $("#btnAtenderDerivacion").click(function () {
        var dataDetalleDerivacion = $("#gridBandeja").data("kendoGrid");
        var itemDataDerivacion = dataDetalleDerivacion.dataItem(dataDetalleDerivacion.select());

        if (itemDataDerivacion != undefined) {
            var o_GENM_PV_DERIVAR_SOLICITUD = {
                XID_PV_DERIVAR_SOLICITUD: itemDataDerivacion.XID_PV_DERIVAR_SOLICITUD,
                XID_PV_SOLICITUD_PERMISO: itemDataDerivacion.XID_PV_SOLICITUD_PERMISO,
                XID_PERSONA_JURIDICA: itemDataDerivacion.XID_PERSONA_JURIDICA,
                NOMBRE_RAZON_SOCIAL: itemDataDerivacion.NOMBRE_RAZON_SOCIAL,
                XID_USUARIO_SOLICITANTE: itemDataDerivacion.XID_USUARIO_SOLICITANTE,
                USUARIO_SOLICITANTE: itemDataDerivacion.USUARIO_SOLICITANTE,
                XID_USUARIO_ORIGEN: itemDataDerivacion.XID_USUARIO_ORIGEN,
                USUARIO_ORIGEN: itemDataDerivacion.USUARIO_ORIGEN,
                XID_AREA_EVALUACION: itemDataDerivacion.XID_AREA_EVALUACION,
                AREA_EVALUACION: itemDataDerivacion.AREA_EVALUACION,
                XID_PV_ITEM_EVALUACION: itemDataDerivacion.XID_PV_ITEM_EVALUACION,
                ITEM_EVALUACION: itemDataDerivacion.ITEM_EVALUACION,
                XID_USUARIO_DESTINO: itemDataDerivacion.XID_USUARIO_DESTINO,
                USUARIO_DESTINO: itemDataDerivacion.USUARIO_DESTINO,
                XID_PV_FILE_RPTA_DERIVACION: itemDataDerivacion.XID_PV_FILE_RPTA_DERIVACION,
                NOMBRE_REFERENCIAL: itemDataDerivacion.NOMBRE_REFERENCIAL,
                NOMBRE_FILE: itemDataDerivacion.NOMBRE_FILE,
                RUTA_FILE: itemDataDerivacion.RUTA_FILE,
                OBSERVACION_DERIVACION: itemDataDerivacion.OBSERVACION_DERIVACION,
                XID_PV_ESTADO_DERIVACION: itemDataDerivacion.XID_PV_ESTADO_DERIVACION,
                SITUACION_PEESTADO_DERIVACIONRMISO: itemDataDerivacion.ESTADO_DERIVACION,
                STR_FEC_DERIVACION: itemDataDerivacion.STR_FEC_DERIVACION,
                FLG_VISTO: itemDataDerivacion.FLG_VISTO,
                STR_FEC_RECEPCION: itemDataDerivacion.STR_FEC_RECEPCION,
                FLG_ATENDIDO: itemDataDerivacion.FLG_ATENDIDO,
                OBSERVACION_RESPUESTA: itemDataDerivacion.OBSERVACION_RESPUESTA,
                STR_FEC_RESPUESTA: itemDataDerivacion.STR_FEC_RESPUESTA,
                FLG_ESTADO: itemDataDerivacion.FLG_ESTADO
            };

            var url = $(this).attr('data-url')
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
                data: JSON.stringify(o_GENM_PV_DERIVAR_SOLICITUD),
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
        }
        else {
            bootbox.alert("Seleccione un registro de la tabla");
        }
    });
});

function cargarGrid() {
    $("#gridBandeja").html('');

    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                type: "POST",
                url: "/PvPermisoVuelo/ListarBandejaEvaluador",
                contentType: "application/json",
                dataType: 'json'
            },
            parameterMap: function (options, operation) {
                return JSON.stringify({
                    ID_SITUACION: $("#ID_SITUACION").val(),
                    XID_PV_ESTADO_DERIVACION: $("#XID_PV_ESTADO_DERIVACION").val(),
                    page: options.page,
                    pageSize: options.pageSize
                });
            }
        },
        schema: {
            data: "l_GENM_PV_DERIVAR_SOLICITUD",
            total: "pageSize",
            type: 'json',
            model: {
                fields: {
                    XID_PV_DERIVAR_SOLICITUD: { type: "string" },
                    XID_PV_SOLICITUD_PERMISO: { type: "string" },
                    XID_PERSONA_JURIDICA: { type: "string" },
                    NOMBRE_RAZON_SOCIAL: { type: "string" },
                    XID_USUARIO_SOLICITANTE: { type: "string" },
                    USUARIO_SOLICITANTE: { type: "string" },
                    XID_USUARIO_ORIGEN: { type: "string" },
                    USUARIO_ORIGEN: { type: "string" },
                    XID_AREA_EVALUACION: { type: "string" },
                    AREA_EVALUACION: { type: "string" },
                    XID_PV_ITEM_EVALUACION: { type: "string" },
                    ITEM_EVALUACION: { type: "string" },
                    XID_USUARIO_DESTINO: { type: "string" },
                    USUARIO_DESTINO: { type: "string" },
                    XID_PV_FILE_RPTA_DERIVACION: { type: "string" },
                    NOMBRE_REFERENCIAL: { type: "string" },
                    NOMBRE_FILE: { type: "string" },
                    RUTA_FILE: { type: "string" },
                    OBSERVACION_DERIVACION: { type: "string" },
                    XID_ESTADO_PREVALIDACION: { type: "string" },
                    ESTADO_PREVALIDACION: { type: "string" },
                    STR_FEC_DERIVACION: { type: "string" },
                    FLG_VISTO: { type: "string" },
                    STR_FEC_RECEPCION: { type: "string" },
                    FLG_ATENDIDO: { type: "string" },
                    OBSERVACION_RESPUESTA: { type: "string" },
                    STR_FEC_RESPUESTA: { type: "string" },
                    FLG_ESTADO: { type: "string" },
                }
            }
        },
        pageSize: 10,
        serverPaging: true,
        serverFiltering: true,
        serverSorting: true
    });

    var grid = $("#gridBandeja").kendoGrid({
        dataSource: dataSource,
        scrollable: true,
        pageable: true,
        selectable: "simple",
        columns: [
            {
                field: "FLG_VISTO",
                title: " ",
                template: "# if (FLG_VISTO == 'true') {# <div style='height:10px;width:15px;background-color: green;'></div> # } else {# <div style='height:10px;width:15px;background-color: white;'></div> #} #",
                width: 40
            }, {
                title: " ",
                width: 40,
                template: `<a role="button" data-url="/PvPermisoVuelo/DetalleTramite?xid=#:XID_PV_SOLICITUD_PERMISO#" class="modalMTC btn btn-success btn-xs"><span title="Ver detalle de la solicitud" class="glyphicon glyphicon-eye-open"></span></a>`
            }, {
                field: "XID_PV_DERIVAR_RESPUESTA",
                hidden: true
            }, {
                field: "XID_PV_SOLICITUD_PERMISO",
                hidden: true
            }, {
                field: "XID_PERSONA_JURIDICA",
                hidden: true
            }, {
                field: "NOMBRE_RAZON_SOCIAL",
                title: "<div style='text-align:center;'><strong>NOMBRE / RAZON SOCIAL</strong></div>",
                width: 330
            }, {
                field: "AREA_EVALUACION",
                title: "<div style='text-align:center;'><strong>AREA DE EVALUACION</strong></div>",
                width: 175
            }, {
                field: "ITEM_EVALUACION",
                title: "<div style='text-align:center;'><strong>ASPECTO A EVALUAR</strong></div>",
                width: 300
            }, {
                field: "USUARIO_ORIGEN",
                title: "<div style='text-align:center;'><strong>DERIVADO <br>POR</strong></div>",
                width: 100
            }, {
                field: "STR_FEC_DERIVACION",
                title: "<div style='text-align:center;'><strong>FECHA DE <br>ASIGNACION</strong></div>",
                width: 100
            }, {
                field: "STR_FEC_RESPUESTA",
                title: "<div style='text-align:center;'><strong>FECHA DE <br>RESPUESTA</strong></div>",
                width: 100
            }, {
                field: "ESTADO_PREVALIDACION",
                title: "<div style='text-align:center;'><strong>ESTADO <br>RESPUESTA</strong></div>",
                width: 120
            }]
    }).data("kendoGrid");
}