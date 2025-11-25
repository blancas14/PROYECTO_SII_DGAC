$(document).ready(function () {
    $(window).load(function () {
        cargarGridPrevalidacion();
        $("#div_estados").hide();
    });

    $("#ID_SITUACION").css("width", "100%").kendoComboBox({
        placeholder: "[TODOS]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            cargarGridPrevalidacion();
        }
    });

    $("#XID_PV_ESTADO_PREVALIDACION").css("width", "100%").kendoComboBox(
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

    $("#btnAtenderActividad").click(function () {
        var dataDetalleDerivacion = $("#gridBandejaPrevalidacion").data("kendoGrid");
        var itemDataDerivacion = dataDetalleDerivacion.dataItem(dataDetalleDerivacion.select());
        if (itemDataDerivacion != undefined) {
            var url = $(this).attr('data-url') + '?xid_proceso_certificacion=' + itemDataDerivacion.XID_PV_DERIVACION_PREVALID + '&xid_certif_reunines=' + itemDataDerivacion.XID_CERTIF_REUNINES + '&xid_designacion_reunion=' + itemDataDerivacion.XID_DESIGNACION_REUNION;
            var divModal = $(this).attr('data-div');
            var divContenedor = $(this).attr('data-contenedor');
            var seccionModal = ".seccionModal";
            var seccionContenedor = ".contenedor";

            if (divModal)
                seccionModal = "#" + divModal;

            if (divContenedor)
                seccionContenedor = "#" + divContenedor;

            $.ajax(
                {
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
        else {
            bootbox.alert("Debe seleccionar un registro de la tabla.");
        }
    });


    $("#btnAtenderDerivacion").click(function () {
        var dataDetalleDerivacion = $("#gridBandejaPrevalidacion").data("kendoGrid");
        var itemDataDerivacion = dataDetalleDerivacion.dataItem(dataDetalleDerivacion.select());

        if (itemDataDerivacion != undefined) {
            var o_GENM_PV_DERIVACION_PREVALID = {
                XID_PV_DERIVACION_PREVALID: itemDataDerivacion.XID_PV_DERIVACION_PREVALID,
                XID_PV_PREVALIDAR_REV_ITEM: itemDataDerivacion.XID_PV_PREVALIDAR_REV_ITEM,
                XID_PERSONA_JURIDICA: itemDataDerivacion.XID_PERSONA_JURIDICA,
                NOMBRE_RAZON_SOCIAL: itemDataDerivacion.NOMBRE_RAZON_SOCIAL,
                XID_USUARIO_SOLICITANTE: itemDataDerivacion.XID_USUARIO_SOLICITANTE,
                USUARIO_SOLICITANTE: itemDataDerivacion.USUARIO_SOLICITANTE,
                XID_USUARIO_ORIGEN: itemDataDerivacion.XID_USUARIO_ORIGEN,
                USUARIO_ORIGEN: itemDataDerivacion.USUARIO_ORIGEN,
                XID_AREA_EVALUACION: itemDataDerivacion.XID_AREA_EVALUACION,
                AREA_EVALUACION: itemDataDerivacion.AREA_EVALUACION,
                XID_USUARIO_DESTINO: itemDataDerivacion.XID_USUARIO_DESTINO,
                USUARIO_DESTINO: itemDataDerivacion.USUARIO_DESTINO,
                XID_PV_CAT_PREVALI_TIPO_ADJ: itemDataDerivacion.XID_PV_CAT_PREVALI_TIPO_ADJ,
                XID_PV_CATEGORIA_PREVALIDAR: itemDataDerivacion.XID_PV_CATEGORIA_PREVALIDAR,
                CATEGORIA: itemDataDerivacion.CATEGORIA,
                XID_PV_TIPO_ADJUNTO: itemDataDerivacion.XID_PV_TIPO_ADJUNTO,
                TIPO_ADJUNTO: itemDataDerivacion.TIPO_ADJUNTO,
                XID_PV_PREVALIDAR_FILE: itemDataDerivacion.XID_PV_PREVALIDAR_FILE,
                NOMBRE_REFERENCIAL: itemDataDerivacion.NOMBRE_REFERENCIAL,
                NOMBRE_FILE: itemDataDerivacion.NOMBRE_FILE,
                RUTA_FILE: itemDataDerivacion.RUTA_FILE,
                OBSERVACION_DERIVACION: itemDataDerivacion.OBSERVACION_DERIVACION,
                XID_ESTADO_PREVALIDACION: itemDataDerivacion.XID_ESTADO_PREVALIDACION,
                ESTADO_PREVALIDACION: itemDataDerivacion.ESTADO_PREVALIDACION,
                STR_FEC_DERIVACION: itemDataDerivacion.STR_FEC_DERIVACION,
                FLG_VISTO: itemDataDerivacion.FLG_VISTO,
                STR_FEC_RECEPCION: itemDataDerivacion.STR_FEC_RECEPCION,
                FLG_ATENDIDO: itemDataDerivacion.FLG_ATENDIDO,
                OBSERVACION_RESPUESTA: itemDataDerivacion.OBSERVACION_RESPUESTA,
                STR_FEC_RESPUESTA: itemDataDerivacion.STR_FEC_RESPUESTA,
                FLG_ESTADO: itemDataDerivacion.FLG_ESTADO
            };

            var url = $(this).attr('data-url')
            //var url = '/PrevalidacionPV/DerivarPrevalidacionPv';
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
                data: JSON.stringify(o_GENM_PV_DERIVACION_PREVALID),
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

function cargarGridPrevalidacion() {
    $("#gridBandejaPrevalidacion").html('');

    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                type: "POST",
                url: "/PrevalidacionPV/ListarBandejaPrevalidacionPv",
                contentType: "application/json",
                dataType: 'json'
            },
            parameterMap: function (options, operation) {
                return JSON.stringify({
                    ID_SITUACION: $("#ID_SITUACION").val(),
                    XID_PV_ESTADO_PREVALIDACION: $("#XID_PV_ESTADO_PREVALIDACION").val(),
                    page: options.page,
                    pageSize: options.pageSize
                });
            }
        },
        schema: {
            data: "l_GENM_PV_DERIVACION_PREVALID",
            total: "pageSize",
            type: 'json',
            model: {
                fields: {
                    XID_PV_DERIVACION_PREVALID: { type: "string" },
                    XID_PV_PREVALIDAR_REV_ITEM: { type: "string" },
                    XID_PERSONA_JURIDICA: { type: "string" },
                    NOMBRE_RAZON_SOCIAL: { type: "string" },
                    XID_USUARIO_SOLICITANTE: { type: "string" },
                    USUARIO_SOLICITANTE: { type: "string" },
                    XID_USUARIO_ORIGEN: { type: "string" },
                    USUARIO_ORIGEN: { type: "string" },
                    XID_AREA_EVALUACION: { type: "string" },
                    AREA_EVALUACION: { type: "string" },
                    XID_USUARIO_DESTINO: { type: "string" },
                    USUARIO_DESTINO: { type: "string" },
                    XID_PV_CAT_PREVALI_TIPO_ADJ: { type: "string" },
                    XID_PV_CATEGORIA_PREVALIDAR: { type: "string" },
                    CATEGORIA: { type: "string" },
                    XID_PV_TIPO_ADJUNTO: { type: "string" },
                    TIPO_ADJUNTO: { type: "string" },
                    XID_PV_PREVALIDAR_FILE: { type: "string" },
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

    var grid = $("#gridBandejaPrevalidacion").kendoGrid({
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
                field: "XID_PV_DERIVACION_PREVALID",
                hidden: true
            }, {
                field: "XID_PV_PREVALIDAR_REV_ITEM",
                hidden: true
            }, {
                field: "XID_PERSONA_JURIDICA",
                hidden: true
            }, {
                field: "NOMBRE_RAZON_SOCIAL",
                title: "<div style='text-align:center;'><strong>NOMBRE / RAZÓN SOCIAL</strong></div>",
                width: 330
            }, {
                field: "AREA_EVALUACION",
                title: "<div style='text-align:center;'><strong>AREA DE EVALUACIÓN</strong></div>",
                width: 175
            }, {
                field: "CATEGORIA",
                title: "<div style='text-align:center;'><strong>CATEGORÍA</strong></div>",
                width: 300
            }, {
                field: "TIPO_ADJUNTO",
                title: "<div style='text-align:center;'><strong>TIPO DE ADJUNTO</strong></div>",
                width: 300
            }, {
                field: "USUARIO_ORIGEN",
                title: "<div style='text-align:center;'><strong>DERIVADO <br>POR</strong></div>",
                width: 100
            }, {
                field: "STR_FEC_DERIVACION",
                title: "<div style='text-align:center;'><strong>FECHA DE <br>ASIGNACIÓN</strong></div>",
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