$(document).ready(function () {
    cargarGridItemPrevalidacionPv();

    $("#gridDetallePv").on("click", ".k-grid-DocCertificadoMatriculaPv", function (e) {
        e.preventDefault();

        var grid = $("#gridDetallePv").data("kendoGrid");
        var oGenmPvPrevalidarAeronave = grid.dataItem($(e.currentTarget).closest("tr"));
        var strRuta = "/PrevalidacionPV/File_Aeronave?";
        strRuta += "FILE=" + oGenmPvPrevalidarAeronave.o_GEND_PV_PREVALIDAR_FILE_CERT_MATRICULA.NOMBRE_FILE;
        window.open(strRuta);
    });

    $("#gridDetallePv").on("click", ".k-grid-DocCertificadoAeronavegabilidadPv", function (e) {
        e.preventDefault();

        var grid = $("#gridDetallePv").data("kendoGrid");
        var oGenmPvPrevalidarAeronave = grid.dataItem($(e.currentTarget).closest("tr"));
        var strRuta = "/PrevalidacionPV/File_Aeronave?";
        strRuta += "FILE=" + oGenmPvPrevalidarAeronave.o_GEND_PV_PREVALIDAR_FILE_CERT_AERONAVEGABILIDAD.NOMBRE_FILE;
        window.open(strRuta);
    });

    $("#gridDetallePv").on("click", ".k-grid-DocSeguroAeronavePv", function (e) {
        e.preventDefault();

        var grid = $("#gridDetallePv").data("kendoGrid");
        var oGenmPvPrevalidarAeronave = grid.dataItem($(e.currentTarget).closest("tr"));
        var strRuta = "/PrevalidacionPV/File_Aeronave?";
        strRuta += "FILE=" + oGenmPvPrevalidarAeronave.o_GEND_PV_PREVALIDAR_FILE_SEGURO_AERONAVE.NOMBRE_FILE;
        window.open(strRuta);
    });

    $("#gridDetallePv").on("click", ".k-grid-DocLicenciaPv", function (e) {
        e.preventDefault();

        var grid = $("#gridDetallePv").data("kendoGrid");
        var oGenmPvPrevalidarTripulacion = grid.dataItem($(e.currentTarget).closest("tr"));
        var strRuta = "/PrevalidacionPV/File_Personal_Aeronautico?";
        strRuta += "FILE=" + oGenmPvPrevalidarTripulacion.o_GEND_PV_PREVALIDAR_FILE_LICENCIA.NOMBRE_FILE;
        window.open(strRuta);
    });

    $("#gridDetallePv").on("click", ".k-grid-DocAptoMedicoPv", function (e) {
        e.preventDefault();

        var grid = $("#gridDetallePv").data("kendoGrid");
        var oGenmPvPrevalidarTripulacion = grid.dataItem($(e.currentTarget).closest("tr"));
        var strRuta = "/PrevalidacionPV/File_Personal_Aeronautico?";
        strRuta += "FILE=" + oGenmPvPrevalidarTripulacion.o_GEND_PV_PREVALIDAR_FILE_APTO_MEDICO.NOMBRE_FILE;
        window.open(strRuta);
    });

    $("#gridDetallePv").on("click", ".k-grid-DocCompetenciaLinguisticaPv", function (e) {
        e.preventDefault();

        var grid = $("#gridDetallePv").data("kendoGrid");
        var oGenmPvPrevalidarTripulacion = grid.dataItem($(e.currentTarget).closest("tr"));
        var strRuta = "/PrevalidacionPV/File_Personal_Aeronautico?";
        strRuta += "FILE=" + oGenmPvPrevalidarTripulacion.o_GEND_PV_PREVALIDAR_FILE_COMPETENCIA_LINGUISTICA.NOMBRE_FILE;
        window.open(strRuta);
    });
});

function obtenerBEPrevalidacionPV() {
    return o_BEPrevalidacionPV = {
        o_GENM_PV_PREVALIDAR_TIT_HAB: {
            XID_PV_PREVALIDAR_TIT_HAB: $('#XID_PV_PREVALIDAR_TIT_HAB').val(),
        },
        o_GENM_PV_PREVALIDAR_OPSPECS: {
            XID_PV_PREVALIDAR_OPSPECS: $('#XID_PV_PREVALIDAR_OPSPECS').val(),
        },
        o_GENM_PV_PREVALIDAR_AERONAVE: {
            XID_PV_PREVALIDAR_AERONAVE: $('#XID_PV_PREVALIDAR_AERONAVE').val(),
            XID_PV_ESTADO_PREVALIDACION: $('#XID_PV_ESTADO_PREVALIDACION_AERONAVE').val(),
            o_GEND_PV_PREVALIDAR_FILE_CERT_MATRICULA: {
                XID_PV_PREVALIDAR_FILE: $('#XID_PV_PREVALIDAR_FILE_CM').val(),
                XID_PV_CAT_PREVALI_TIPO_ADJ: $('#XID_PV_CAT_PREVALI_TIPO_ADJ_CM').val(),
            },
            o_GEND_PV_PREVALIDAR_FILE_CERT_AERONAVEGABILIDAD: {
                XID_PV_PREVALIDAR_FILE: $('#XID_PV_PREVALIDAR_FILE_CA').val(),
                XID_PV_CAT_PREVALI_TIPO_ADJ: $('#XID_PV_CAT_PREVALI_TIPO_ADJ_CA').val(),
            },
            o_GEND_PV_PREVALIDAR_FILE_SEGURO_AERONAVE: {
                XID_PV_PREVALIDAR_FILE: $('#XID_PV_PREVALIDAR_FILE_SA').val(),
                XID_PV_CAT_PREVALI_TIPO_ADJ: $('#XID_PV_CAT_PREVALI_TIPO_ADJ_SA').val(),
            },
        },
        o_GENM_PV_PREVALIDAR_TRIPU: {
            XID_PV_PREVALIDAR_TRIPU: $('#XID_PV_PREVALIDAR_TRIPU').val(),
            XID_PV_ESTADO_PREVALIDACION: $('#XID_PV_ESTADO_PREVALIDACION_TRIPULANTE').val(),
            o_GEND_PV_PREVALIDAR_FILE_LICENCIA: {
                XID_PV_PREVALIDAR_FILE: $('#XID_PV_PREVALIDAR_FILE_L').val(),
                XID_PV_CAT_PREVALI_TIPO_ADJ: $('#XID_PV_CAT_PREVALI_TIPO_ADJ_L').val(),
            },
            o_GEND_PV_PREVALIDAR_FILE_APTO_MEDICO: {
                XID_PV_PREVALIDAR_FILE: $('#XID_PV_PREVALIDAR_FILE_AM').val(),
                XID_PV_CAT_PREVALI_TIPO_ADJ: $('#XID_PV_CAT_PREVALI_TIPO_ADJ_AM').val(),
            },
            o_GEND_PV_PREVALIDAR_FILE_COMPETENCIA_LINGUISTICA: {
                XID_PV_PREVALIDAR_FILE: $('#XID_PV_PREVALIDAR_FILE_CL').val(),
                XID_PV_CAT_PREVALI_TIPO_ADJ: $('#XID_PV_CAT_PREVALI_TIPO_ADJ_CL').val(),
            },
        },
        CATEGORIA: $('#CATEGORIA').val(),
        FLG_HISTORICO: $('#FLG_HISTORICO').val(),
        FLG_CERTIFICADO_MATRICULA: $('#FLG_CERTIFICADO_MATRICULA').val(),
        FLG_CERTIFICADO_AERONAVEGABILIDAD: $('#FLG_CERTIFICADO_AERONAVEGABILIDAD').val(),
        FLG_SEGURO_AERONAVE: $('#FLG_SEGURO_AERONAVE').val(),
        FLG_LICENCIA: $('#FLG_LICENCIA').val(),
        FLG_APTO_MEDICO: $('#FLG_APTO_MEDICO').val(),
        FLG_COMPETENCIA_LINGUISTICA: $('#FLG_COMPETENCIA_LINGUISTICA').val(),
    };
}
function cargarGridItemPrevalidacionPv() {
    $("#gridDetallePv").html('');
    var o_BEPrevalidacionPV = obtenerBEPrevalidacionPV();
    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                type: "POST",
                url: "/PrevalidacionPV/ListaDetalleItemPrevalidacionPv",
                contentType: "application/json",
                dataType: 'json'
            },
            parameterMap: function (options, operation) {
                return JSON.stringify({
                    o_BEPrevalidacionPV: o_BEPrevalidacionPV,
                    page: options.page,
                    pageSize: options.pageSize
                });
            }
        },
        schema: {
            data: "l_GEND_PV_PREVALIDAR_FILE",
            total: "pageSize",
            type: 'json',
            model: {
                fields: {
                    XID_PV_PREVALIDAR_FILE: { type: "string" },
                    NOMBRE_REFERENCIAL: { type: "string" },
                    NOMBRE_FILE: { type: "string" },
                    RUTA_FILE: { type: "string" },
                    XID_PV_CAT_PREVALI_TIPO_ADJ: { type: "string" },
                    TIPO_ADJUNTO_ESP: { type: "string" },
                    TIPO_ADJUNTO_ENG: { type: "string" },
                    FECHA_EMISION: { type: "string" },
                    FECHA_VENCIMIENTO: { type: "string" },
                    XID_PV_ESTADO_PREVALIDACION: { type: "string" },
                    ESTADO_PREVALIDACION_ESP: { type: "string" },
                    ESTADO_PREVALIDACION_ENG: { type: "string" },
                    OBSERVACION: { type: "string" },
                    USUARIO_REG: { type: "string" },
                    STR_FEC_REG: { type: "string" }
                }
            }
        },
        pageSize: 10,
        serverPaging: true,
        serverFiltering: true,
        serverSorting: true
    });

    var campoTipoAdjunto = "TIPO_ADJUNTO_ESP";
    var textoTipoAdjunto = "TIPO DE ADJUNTO";
    var textoEmision = "EMISION";
    var textoVencimiento = "VENCIMIENTO";
    var campoEstado = "ESTADO_PREVALIDACION_ESP";
    var textoEstado = "ESTADO";
    var textoObservacion = "OBSERVACION";
    var textoUsuario = "USUARIO";
    var textoFecha = "FECHA";

    if ($('#FLG_INGLES').val() == "True") {
        campoTipoAdjunto = "TIPO_ADJUNTO_ENG";
        textoTipoAdjunto = "ATTACHMENT TYPE";
        textoEmision = "ISSUE";
        textoVencimiento = "EXPIRATION";
        campoEstado = "ESTADO_PREVALIDACION_ENG";
        textoEstado = "STATUS";
        textoObservacion = "OBSERVATION";
        textoUsuario = "USER";
        textoFecha = "DATE";
    }

    var noVisible = true;

    if ($('#FLG_PERFIL_PREVALIDACION_ADMIN').val() == "True") {
        noVisible = false;
    }

    var grid = $("#gridDetallePv").kendoGrid({
        dataSource: dataSource,
        scrollable: true,
        pageable: true,
        selectable: "multiple",
        columns: [
            {
                field: "XID_PV_PREVALIDAR_FILE",
                title: "XID_PV_PREVALIDAR_FILE",
                hidden: true
            }, {
                field: campoTipoAdjunto,
                title: textoTipoAdjunto,
                width: 230
            }, {
                field: "FECHA_EMISION",
                title: textoEmision,
                width: 95
            }, {
                field: "FECHA_VENCIMIENTO",
                title: textoVencimiento,
                width: 115
            }, {
                field: campoEstado,
                title: textoEstado,
                width: 160
            }, {
                field: "OBSERVACION",
                title: textoObservacion,
                width: 200
            }, {
                field: "USUARIO_REG",
                title: textoUsuario,
                width: 160
            }, {
                field: "STR_FEC_REG",
                title: textoFecha,
                width: 160
            }]
    }).data("kendoGrid");
}