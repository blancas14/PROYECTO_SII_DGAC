$(document).ready(function () {
    if ($('#CATEGORIA').val() == "TITULO HABILITANTE")
        cargarGridPrevalidacionTituloHabilitantePv();

    if ($('#CATEGORIA').val() == "ESPECIFICACIONES DE OPERACION")
        cargarGridPrevalidacionEspecificacionOperacionPv();

    if ($('#CATEGORIA').val() == "INFORMACION DE LA FLOTA DE AERONAVES")
        cargarGridPrevalidacionAeronavePv();

    if ($('#CATEGORIA').val() == "PERSONAL AERONAUTICO")
        cargarGridPrevalidacionTripulantePv();

    $("#gridDetallePv").on("click", ".k-grid-DocTituloHabilitantePv", function (e) {
        e.preventDefault();

        var grid = $("#gridDetallePv").data("kendoGrid");
        var oGenmPvPrevalidarTitHab = grid.dataItem($(e.currentTarget).closest("tr"));
        var strRuta = "/PrevalidacionPV/File_Titulo_Habilitante?";
        strRuta += "FILE=" + oGenmPvPrevalidarTitHab.o_GEND_PV_PREVALIDAR_FILE.NOMBRE_FILE;
        window.open(strRuta);
    });

    $("#gridPrevalidacionEspecificacionOperacionPv").on("click", ".k-grid-DocEspecificacionOperacionPv", function (e) {
        e.preventDefault();

        var grid = $("#gridPrevalidacionEspecificacionOperacionPv").data("kendoGrid");
        var oGenmPvPrevalidarOpSpecs = grid.dataItem($(e.currentTarget).closest("tr"));
        var strRuta = "/PrevalidacionPV/File_Especificacion_Operacion?";
        strRuta += "FILE=" + oGenmPvPrevalidarOpSpecs.o_GEND_PV_PREVALIDAR_FILE.NOMBRE_FILE;
        window.open(strRuta);
    });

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
        },
        o_GENM_PV_PREVALIDAR_TRIPU: {
            XID_PV_PREVALIDAR_TRIPU: $('#XID_PV_PREVALIDAR_TRIPU').val(),
            XID_PV_ESTADO_PREVALIDACION: $('#XID_PV_ESTADO_PREVALIDACION_TRIPULANTE').val(),
        },
        CATEGORIA: $('#CATEGORIA').val(),
        FLG_HISTORICO: $('#FLG_HISTORICO').val(),
    };
}

$("#gridDetallePv").on("click", ".k-grid-DetalleCM", function (e) {
    e.preventDefault();
    var dataDetallePrevalidacionAeronavePv = $("#gridDetallePv").data("kendoGrid");
    var itemDataPrevalidacionAeronavePv = dataDetallePrevalidacionAeronavePv.dataItem($(e.currentTarget).closest("tr"));

    if (itemDataPrevalidacionAeronavePv != undefined) {
        var o_BEPrevalidacionPV = obtenerAeronave(itemDataPrevalidacionAeronavePv, true, false, false);
        var url = '/PrevalidacionPV/DetalleItemPrevalidacionPV';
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
            data: JSON.stringify(o_BEPrevalidacionPV),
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

$("#gridDetallePv").on("click", ".k-grid-DetalleCA", function (e) {
    e.preventDefault();
    var dataDetallePrevalidacionAeronavePv = $("#gridDetallePv").data("kendoGrid");
    var itemDataPrevalidacionAeronavePv = dataDetallePrevalidacionAeronavePv.dataItem($(e.currentTarget).closest("tr"));

    if (itemDataPrevalidacionAeronavePv != undefined) {
        var o_BEPrevalidacionPV = obtenerAeronave(itemDataPrevalidacionAeronavePv, false, true, false);
        var url = '/PrevalidacionPV/DetalleItemPrevalidacionPV';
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
            data: JSON.stringify(o_BEPrevalidacionPV),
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

$("#gridDetallePv").on("click", ".k-grid-DetalleSA", function (e) {
    e.preventDefault();
    var dataDetallePrevalidacionAeronavePv = $("#gridDetallePv").data("kendoGrid");
    var itemDataPrevalidacionAeronavePv = dataDetallePrevalidacionAeronavePv.dataItem($(e.currentTarget).closest("tr"));

    if (itemDataPrevalidacionAeronavePv != undefined) {
        var o_BEPrevalidacionPV = obtenerAeronave(itemDataPrevalidacionAeronavePv, false, false, true);
        var url = '/PrevalidacionPV/DetalleItemPrevalidacionPV';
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
            data: JSON.stringify(o_BEPrevalidacionPV),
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

function obtenerAeronave(itemDataPrevalidacionAeronavePv, CM, CA, SA) {
    var o_GENM_PV_PREVALIDAR_AERONAVE = {
        XID_PV_HPREVALIDAR_AERONAVE: itemDataPrevalidacionAeronavePv.XID_PV_HPREVALIDAR_AERONAVE,
        XID_PV_PREVALIDAR_AERONAVE: itemDataPrevalidacionAeronavePv.XID_PV_PREVALIDAR_AERONAVE,
        XID_PV_PREVALIDAR_OPSPECS: itemDataPrevalidacionAeronavePv.XID_PV_PREVALIDAR_OPSPECS,
        FABRICANTE_PA: itemDataPrevalidacionAeronavePv.FABRICANTE_PA,
        MODELO_TIPO_AERONAVE_PA: itemDataPrevalidacionAeronavePv.MODELO_TIPO_AERONAVE_PA,
        MATRICULA: itemDataPrevalidacionAeronavePv.MATRICULA,
        PESO_BASICO_VACIO: itemDataPrevalidacionAeronavePv.PESO_BASICO_VACIO,
        VENCIMIENTO_GENERAL: itemDataPrevalidacionAeronavePv.VENCIMIENTO_GENERAL,
        SITUACION_AERONAVE: itemDataPrevalidacionAeronavePv.SITUACION_AERONAVE,
        XID_PV_ESTADO_PREVALIDACION: itemDataPrevalidacionAeronavePv.XID_PV_ESTADO_PREVALIDACION,
        ESTADO_PREVALIDACION_ESP: itemDataPrevalidacionAeronavePv.ESTADO_PREVALIDACION_ESP,
        o_GEND_PV_PREVALIDAR_FILE_CERT_MATRICULA: {
            XID_PV_PREVALIDAR_FILE: itemDataPrevalidacionAeronavePv.o_GEND_PV_PREVALIDAR_FILE_CERT_MATRICULA.XID_PV_PREVALIDAR_FILE,
            XID_PV_CAT_PREVALI_TIPO_ADJ: itemDataPrevalidacionAeronavePv.o_GEND_PV_PREVALIDAR_FILE_CERT_MATRICULA.XID_PV_CAT_PREVALI_TIPO_ADJ,
            TIPO_ADJUNTO_ESP: itemDataPrevalidacionAeronavePv.o_GEND_PV_PREVALIDAR_FILE_CERT_MATRICULA.TIPO_ADJUNTO_ESP,
            NOMBRE_REFERENCIAL: itemDataPrevalidacionAeronavePv.o_GEND_PV_PREVALIDAR_FILE_CERT_MATRICULA.NOMBRE_REFERENCIAL,
            NOMBRE_FILE: itemDataPrevalidacionAeronavePv.o_GEND_PV_PREVALIDAR_FILE_CERT_MATRICULA.NOMBRE_FILE,
            RUTA_FILE: itemDataPrevalidacionAeronavePv.o_GEND_PV_PREVALIDAR_FILE_CERT_MATRICULA.RUTA_FILE,
        },
        o_GEND_PV_PREVALIDAR_FILE_CERT_AERONAVEGABILIDAD: {
            XID_PV_PREVALIDAR_FILE: itemDataPrevalidacionAeronavePv.o_GEND_PV_PREVALIDAR_FILE_CERT_AERONAVEGABILIDAD.XID_PV_PREVALIDAR_FILE,
            XID_PV_CAT_PREVALI_TIPO_ADJ: itemDataPrevalidacionAeronavePv.o_GEND_PV_PREVALIDAR_FILE_CERT_AERONAVEGABILIDAD.XID_PV_CAT_PREVALI_TIPO_ADJ,
            TIPO_ADJUNTO_ESP: itemDataPrevalidacionAeronavePv.o_GEND_PV_PREVALIDAR_FILE_CERT_AERONAVEGABILIDAD.TIPO_ADJUNTO_ESP,
            NOMBRE_REFERENCIAL: itemDataPrevalidacionAeronavePv.o_GEND_PV_PREVALIDAR_FILE_CERT_AERONAVEGABILIDAD.NOMBRE_REFERENCIAL,
            NOMBRE_FILE: itemDataPrevalidacionAeronavePv.o_GEND_PV_PREVALIDAR_FILE_CERT_AERONAVEGABILIDAD.NOMBRE_FILE,
            RUTA_FILE: itemDataPrevalidacionAeronavePv.o_GEND_PV_PREVALIDAR_FILE_CERT_AERONAVEGABILIDAD.RUTA_FILE,
        },
        o_GEND_PV_PREVALIDAR_FILE_SEGURO_AERONAVE: {
            XID_PV_PREVALIDAR_FILE: itemDataPrevalidacionAeronavePv.o_GEND_PV_PREVALIDAR_FILE_SEGURO_AERONAVE.XID_PV_PREVALIDAR_FILE,
            XID_PV_CAT_PREVALI_TIPO_ADJ: itemDataPrevalidacionAeronavePv.o_GEND_PV_PREVALIDAR_FILE_SEGURO_AERONAVE.XID_PV_CAT_PREVALI_TIPO_ADJ,
            TIPO_ADJUNTO_ESP: itemDataPrevalidacionAeronavePv.o_GEND_PV_PREVALIDAR_FILE_SEGURO_AERONAVE.TIPO_ADJUNTO_ESP,
            NOMBRE_REFERENCIAL: itemDataPrevalidacionAeronavePv.o_GEND_PV_PREVALIDAR_FILE_SEGURO_AERONAVE.NOMBRE_REFERENCIAL,
            NOMBRE_FILE: itemDataPrevalidacionAeronavePv.o_GEND_PV_PREVALIDAR_FILE_SEGURO_AERONAVE.NOMBRE_FILE,
            RUTA_FILE: itemDataPrevalidacionAeronavePv.o_GEND_PV_PREVALIDAR_FILE_SEGURO_AERONAVE.RUTA_FILE,
        },
        FLG_DERIVADO: itemDataPrevalidacionAeronavePv.FLG_DERIVADO,
        FLG_REVISADO_DGAC: itemDataPrevalidacionAeronavePv.FLG_REVISADO_DGAC,
        FLG_VINCULADO_A_OPSPECS: itemDataPrevalidacionAeronavePv.FLG_VINCULADO_A_OPSPECS,
        FLG_ESTADO: itemDataPrevalidacionAeronavePv.FLG_ESTADO,
    };

    return o_BEPrevalidacionPV = {
        o_GENM_PV_PREVALIDAR_AERONAVE: o_GENM_PV_PREVALIDAR_AERONAVE,
        XID_PERSONA_JURIDICA: itemDataPrevalidacionAeronavePv.XID_PERSONA_JURIDICA,
        NOMBRE_RAZON_SOCIAL: itemDataPrevalidacionAeronavePv.NOMBRE_RAZON_SOCIAL,
        XID_USUARIO_SOLICITANTE: itemDataPrevalidacionAeronavePv.XID_USUARIO_SOLICITANTE,
        USUARIO_SOLICITANTE: itemDataPrevalidacionAeronavePv.USUARIO_SOLICITANTE,
        PAIS_EMISION: itemDataPrevalidacionAeronavePv.PAIS_EMISION,
        CATEGORIA: 'INFORMACION DE LA FLOTA DE AERONAVES',
        FLG_CERTIFICADO_MATRICULA: CM,
        FLG_CERTIFICADO_AERONAVEGABILIDAD: CA,
        FLG_SEGURO_AERONAVE: SA
    };
}

$("#gridDetallePv").on("click", ".k-grid-DetalleL", function (e) {
    e.preventDefault();
    var dataDetallePrevalidacionTripulantePv = $("#gridDetallePv").data("kendoGrid");
    var itemDataPrevalidacionTripulantePv = dataDetallePrevalidacionTripulantePv.dataItem($(e.currentTarget).closest("tr"));

    if (itemDataPrevalidacionTripulantePv != undefined) {
        var o_BEPrevalidacionPV = obtenerTripulante(itemDataPrevalidacionTripulantePv, true, false, false);
        var url = '/PrevalidacionPV/DetalleItemPrevalidacionPV';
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
            data: JSON.stringify(o_BEPrevalidacionPV),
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

$("#gridDetallePv").on("click", ".k-grid-DetalleAM", function (e) {
    e.preventDefault();
    var dataDetallePrevalidacionTripulantePv = $("#gridDetallePv").data("kendoGrid");
    var itemDataPrevalidacionTripulantePv = dataDetallePrevalidacionTripulantePv.dataItem($(e.currentTarget).closest("tr"));

    if (itemDataPrevalidacionTripulantePv != undefined) {
        var o_BEPrevalidacionPV = obtenerTripulante(itemDataPrevalidacionTripulantePv, false, true, false);
        var url = '/PrevalidacionPV/DetalleItemPrevalidacionPV';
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
            data: JSON.stringify(o_BEPrevalidacionPV),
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

$("#gridDetallePv").on("click", ".k-grid-DetalleCL", function (e) {
    e.preventDefault();
    var dataDetallePrevalidacionTripulantePv = $("#gridDetallePv").data("kendoGrid");
    var itemDataPrevalidacionTripulantePv = dataDetallePrevalidacionTripulantePv.dataItem($(e.currentTarget).closest("tr"));

    if (itemDataPrevalidacionTripulantePv != undefined) {
        var o_BEPrevalidacionPV = obtenerTripulante(itemDataPrevalidacionTripulantePv, false, false, true);
        var url = '/PrevalidacionPV/DetalleItemPrevalidacionPV';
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
            data: JSON.stringify(o_BEPrevalidacionPV),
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

function obtenerTripulante(itemDataPrevalidacionTripulantePv, L, AM, CL) {
    var o_GENM_PV_PREVALIDAR_TRIPU = {
        XID_PV_HPREVALIDAR_TRIPU: itemDataPrevalidacionTripulantePv.XID_PV_HPREVALIDAR_TRIPU,
        XID_PV_PREVALIDAR_TRIPU: itemDataPrevalidacionTripulantePv.XID_PV_PREVALIDAR_TRIPU,
        XID_PAIS_EMISION: itemDataPrevalidacionTripulantePv.XID_PAIS_EMISION,
        TIPO_LICENCIA_ESP: itemDataPrevalidacionTripulantePv.TIPO_LICENCIA_ESP,
        NUMERO_LICENCIA: itemDataPrevalidacionTripulantePv.NUMERO_LICENCIA,
        NOMBRE_COMPLETO: itemDataPrevalidacionTripulantePv.NOMBRE_COMPLETO,
        VENCIMIENTO_GENERAL: itemDataPrevalidacionTripulantePv.VENCIMIENTO_GENERAL,
        XID_PV_ESTADO_PREVALIDACION: itemDataPrevalidacionTripulantePv.XID_PV_ESTADO_PREVALIDACION,
        ESTADO_PREVALIDACION_ESP: itemDataPrevalidacionTripulantePv.ESTADO_PREVALIDACION_ESP,
        o_GEND_PV_PREVALIDAR_FILE_LICENCIA: {
            XID_PV_PREVALIDAR_FILE: itemDataPrevalidacionTripulantePv.o_GEND_PV_PREVALIDAR_FILE_LICENCIA.XID_PV_PREVALIDAR_FILE,
            XID_PV_CAT_PREVALI_TIPO_ADJ: itemDataPrevalidacionTripulantePv.o_GEND_PV_PREVALIDAR_FILE_LICENCIA.XID_PV_CAT_PREVALI_TIPO_ADJ,
            TIPO_ADJUNTO_ESP: itemDataPrevalidacionTripulantePv.o_GEND_PV_PREVALIDAR_FILE_LICENCIA.TIPO_ADJUNTO_ESP,
            NOMBRE_REFERENCIAL: itemDataPrevalidacionTripulantePv.o_GEND_PV_PREVALIDAR_FILE_LICENCIA.NOMBRE_REFERENCIAL,
            NOMBRE_FILE: itemDataPrevalidacionTripulantePv.o_GEND_PV_PREVALIDAR_FILE_LICENCIA.NOMBRE_FILE,
            RUTA_FILE: itemDataPrevalidacionTripulantePv.o_GEND_PV_PREVALIDAR_FILE_LICENCIA.RUTA_FILE,
        },
        o_GEND_PV_PREVALIDAR_FILE_APTO_MEDICO: {
            XID_PV_PREVALIDAR_FILE: itemDataPrevalidacionTripulantePv.o_GEND_PV_PREVALIDAR_FILE_APTO_MEDICO.XID_PV_PREVALIDAR_FILE,
            XID_PV_CAT_PREVALI_TIPO_ADJ: itemDataPrevalidacionTripulantePv.o_GEND_PV_PREVALIDAR_FILE_APTO_MEDICO.XID_PV_CAT_PREVALI_TIPO_ADJ,
            TIPO_ADJUNTO_ESP: itemDataPrevalidacionTripulantePv.o_GEND_PV_PREVALIDAR_FILE_APTO_MEDICO.TIPO_ADJUNTO_ESP,
            NOMBRE_REFERENCIAL: itemDataPrevalidacionTripulantePv.o_GEND_PV_PREVALIDAR_FILE_APTO_MEDICO.NOMBRE_REFERENCIAL,
            NOMBRE_FILE: itemDataPrevalidacionTripulantePv.o_GEND_PV_PREVALIDAR_FILE_APTO_MEDICO.NOMBRE_FILE,
            RUTA_FILE: itemDataPrevalidacionTripulantePv.o_GEND_PV_PREVALIDAR_FILE_APTO_MEDICO.RUTA_FILE,
        },
        o_GEND_PV_PREVALIDAR_FILE_COMPETENCIA_LINGUISTICA: {
            XID_PV_PREVALIDAR_FILE: itemDataPrevalidacionTripulantePv.o_GEND_PV_PREVALIDAR_FILE_COMPETENCIA_LINGUISTICA.XID_PV_PREVALIDAR_FILE,
            XID_PV_CAT_PREVALI_TIPO_ADJ: itemDataPrevalidacionTripulantePv.o_GEND_PV_PREVALIDAR_FILE_COMPETENCIA_LINGUISTICA.XID_PV_CAT_PREVALI_TIPO_ADJ,
            TIPO_ADJUNTO_ESP: itemDataPrevalidacionTripulantePv.o_GEND_PV_PREVALIDAR_FILE_COMPETENCIA_LINGUISTICA.TIPO_ADJUNTO_ESP,
            NOMBRE_REFERENCIAL: itemDataPrevalidacionTripulantePv.o_GEND_PV_PREVALIDAR_FILE_COMPETENCIA_LINGUISTICA.NOMBRE_REFERENCIAL,
            NOMBRE_FILE: itemDataPrevalidacionTripulantePv.o_GEND_PV_PREVALIDAR_FILE_COMPETENCIA_LINGUISTICA.NOMBRE_FILE,
            RUTA_FILE: itemDataPrevalidacionTripulantePv.o_GEND_PV_PREVALIDAR_FILE_COMPETENCIA_LINGUISTICA.RUTA_FILE,
        },
        FLG_DERIVADO: itemDataPrevalidacionTripulantePv.FLG_DERIVADO,
        FLG_REVISADO_DGAC: itemDataPrevalidacionTripulantePv.FLG_REVISADO_DGAC,
        FLG_ESTADO: itemDataPrevalidacionTripulantePv.FLG_ESTADO,
    };

    return o_BEPrevalidacionPV = {
        o_GENM_PV_PREVALIDAR_TRIPU: o_GENM_PV_PREVALIDAR_TRIPU,
        XID_PERSONA_JURIDICA: itemDataPrevalidacionTripulantePv.XID_PERSONA_JURIDICA,
        NOMBRE_RAZON_SOCIAL: itemDataPrevalidacionTripulantePv.NOMBRE_RAZON_SOCIAL,
        XID_USUARIO_SOLICITANTE: itemDataPrevalidacionTripulantePv.XID_USUARIO_SOLICITANTE,
        USUARIO_SOLICITANTE: itemDataPrevalidacionTripulantePv.USUARIO_SOLICITANTE,
        PAIS_EMISION: itemDataPrevalidacionTripulantePv.PAIS_EMISION,
        CATEGORIA: 'PERSONAL AERONAUTICO',
        FLG_LICENCIA: L,
        FLG_APTO_MEDICO: AM,
        FLG_COMPETENCIA_LINGUISTICA: CL
    };
}


function cargarGridPrevalidacionTituloHabilitantePv() {
    $("#gridDetallePv").html('');
    var o_BEPrevalidacionPV = obtenerBEPrevalidacionPV();
    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                type: "POST",
                url: "/PrevalidacionPV/ListaDetalleTituloHabilitantePv",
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
            data: "l_GENM_PV_PREVALIDAR_TIT_HAB",
            total: "pageSize",
            type: 'json',
            model: {
                fields: {
                    XID_PV_PREVALIDAR_TIT_HAB: { type: "string" },
                    XID_PERSONA_JURIDICA: { type: "string" },
                    NOMBRE_RAZON_SOCIAL: { type: "string" },
                    XID_USUARIO_SOLICITANTE: { type: "string" },
                    USUARIO_SOLICITANTE: { type: "string" },
                    PAIS_EMISION: { type: "string" },
                    XID_PV_CAT_PREVALI_TIPO_ADJ: { type: "string" },
                    TIPO_ADJUNTO_ESP: { type: "string" },
                    TIPO_ADJUNTO_ENG: { type: "string" },
                    CORRELATIVO: { type: "string" },
                    FECHA_EMISION: { type: "string" },
                    FECHA_VENCIMIENTO: { type: "string" },
                    ESTADO_PREVALIDACION_ESP: { type: "string" },
                    ESTADO_PREVALIDACION_ENG: { type: "string" },
                    OBSERVACIONES: { type: "string" }, 
                    USUARIO_REG: { type: "string" }, 
                    STR_FEC_REG: { type: "string" }, 
                    XID_PV_PREVALIDAR_FILE: { type: "string" },
                    o_GEND_PV_PREVALIDAR_FILE: {
                        NOMBRE_REFERENCIAL: { type: "string" },
                        NOMBRE_FILE: { type: "string" },
                        RUTA_FILE: { type: "string" },
                        RUTA_FILE: { type: "string" },
                        FLG_FINALIZADO: { type: "boolean" },
                        FLG_APROBADO: { type: "boolean" },
                    },
                    FLG_DERIVADO: { type: "boolean" },
                    FLG_REVISADO_DGAC: { type: "boolean" },
                    FLG_ESTADO: { type: "boolean" }
                }
            },   
        },    
        pageSize: 20,
        serverPaging: true,
        serverFiltering: true,
        serverSorting: true
    });

    var campoTipoAdjunto = "TIPO_ADJUNTO_ESP";
    var textoTipoAdjunto = "TIPO DE ADJUNTO";
    var textoCorrelativo = "CORRELATIVO";
    var textoEmision = "EMISION";
    var textoVencimiento = "VENCIMIENTO";
    var campoEstado = "ESTADO_PREVALIDACION_ESP";
    var textoEstado = "ESTADO";
    var textoDocumento = "DOCUMENTO";
    var textoVerCertificacion = "Ver Certificación";
    var textoUsuario = "USUARIO";
    var textoFecha = "FECHA";
    var textoAprobado = "Aprobado";
    var textoRechazado = "Rechazado";
    var textoVencido = "Vencido";

    if ($('#FLG_INGLES').val() == "True") {
        campoTipoAdjunto = "TIPO_ADJUNTO_ENG";
        textoTipoAdjunto = "ATTACHMENT TYPE";
        textoCorrelativo = "CORRELATIVE";
        textoEmision = "ISSUE";
        textoVencimiento = "EXPIRATION";
        campoEstado = "ESTADO_PREVALIDACION_ENG";
        textoEstado = "STATUS";
        textoDocumento = "DOCUMENT";
        textoVerCertificacion = "View Certification";
        textoUsuario = "USER";
        textoFecha = "DATE";
        textoAprobado = "Approved";
        textoRechazado = "Refused";
        textoVencido = "Expired";
    }

    var noVisible = true;

    if ($('#FLG_PERFIL_PREVALIDACION_ADMIN').val() == "True") {
        noVisible = false; //VERIFICAR QUE SE ESTE PASANDO ESTE DATO PORQUE NO ESTA EN LA VISTA
    }

    var grid = $("#gridDetallePv").kendoGrid({
        dataSource: dataSource,
        scrollable: true,
        pageable: true,
        selectable: "multiple",
        columns: [
            {
                field: "XID_PV_PREVALIDAR_TIT_HAB",
                title: "XID_PV_PREVALIDAR_TIT_HAB",
                hidden: true
            }, {
                field: "XID_PERSONA_JURIDICA",
                title: "XID_PERSONA_JURIDICA",
                hidden: true
            }, {
                field: "NOMBRE_RAZON_SOCIAL",
                title: "NOMBRE O RAZON SOCIAL",
                width: 330,
                hidden: noVisible
            }, {
                field: "PAIS_EMISION",
                title: "PAIS",
                width: 120,
                hidden: noVisible
            }, {
                field: campoTipoAdjunto,
                title: textoTipoAdjunto,
                width: 330
            }, {
                field: "CORRELATIVO",
                title: textoCorrelativo,
                width: 120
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
                field: "OBSERVACIONES", 
                title: "OBSERVACIONES",
                width: 160
            }, {
                field: "USUARIO_REG",
                title: textoUsuario,
                width: 160
            }, {
                field: "STR_FEC_REG",
                title: textoFecha,
                width: 160
            }, {
                field: "FLG_DERIVADO",
                title: "FLG_DERIVADO",
                hidden: true
            }, {
                field: "FLG_REVISADO_DGAC",
                title: "FLG_REVISADO_DGAC",
                hidden: true
            }, {
                field: "FLG_ESTADO",
                title: "ACTIVO",
                hidden: true
            }, {
                title: "<div align=center>" + textoDocumento + "</div>",
                template: `<div align=center>
                                #if (o_GEND_PV_PREVALIDAR_FILE.FLG_FINALIZADO == true) {#
                                    #if (o_GEND_PV_PREVALIDAR_FILE.FLG_APROBADO == true) {#
                                        <a class='btn btn-success btn-xs' data-toggle='tooltip' data-placement='bottom' title='${textoAprobado}'><i class='fa fa-check fa-2x'></i></a>
                                    #} else {#
                                        #if (o_GEND_PV_PREVALIDAR_FILE.FLG_VENCIDO == true) {#
                                            <a class='btn btn-warning btn-xs' data-toggle='tooltip' data-placement='bottom' title='${textoVencido}'><i class='fa fa-exclamation-triangle fa-2x'></i></a>
                                        #} else {#
                                            <a class='btn btn-danger btn-xs' data-toggle='tooltip' data-placement='bottom' title='${textoRechazado}'><i class='fa fa-times fa-2x'></i></a>
                                        #}#
                                    #}#
                                #}#
                                <a class='btn btn-default btn-xs k-grid-DocTituloHabilitantePv' data-toggle='tooltip' data-placement='bottom' title='${textoVerCertificacion}'><i class='fa fa-file-pdf-o fa-2x'></i></a>
                          </div>`,
                width: 115
            }]
    }).data("kendoGrid");
}

function cargarGridPrevalidacionEspecificacionOperacionPv() {
    $("#gridDetallePv").html('');
    var o_BEPrevalidacionPV = obtenerBEPrevalidacionPV();
    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                type: "POST",
                url: "/PrevalidacionPV/ListaDetalleEspecificacionOperacionPv",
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
            data: "l_GENM_PV_PREVALIDAR_OPSPECS",
            total: "pageSize",
            type: 'json',
            model: {
                fields: {
                    XID_PV_PREVALIDAR_OPSPECS: { type: "string" },
                    XID_PERSONA_JURIDICA: { type: "string" },
                    NOMBRE_RAZON_SOCIAL: { type: "string" },
                    XID_USUARIO_SOLICITANTE: { type: "string" },
                    USUARIO_SOLICITANTE: { type: "string" },
                    PAIS_EMISION: { type: "string" },
                    XID_PV_CAT_PREVALI_TIPO_ADJ: { type: "string" },
                    TIPO_ADJUNTO_ESP: { type: "string" },
                    TIPO_ADJUNTO_ENG: { type: "string" },
                    TIPO_OPERACION: { type: "string" },
                    TIPO_AERONAVE: { type: "string" },
                    MATRICULA: { type: "string" },
                    AREA_OPERACION: { type: "string" },
                    FECHA_EMISION: { type: "string" },
                    FECHA_VENCIMIENTO: { type: "string" },
                    ESTADO_PREVALIDACION_ESP: { type: "string" },
                    ESTADO_PREVALIDACION_ENG: { type: "string" },
                    OBSERVACIONES: { type: "string" },
                    USUARIO_REG: { type: "string" },
                    STR_FEC_REG: { type: "string" }, 
                    XID_PV_PREVALIDAR_FILE: { type: "string" },
                    o_GEND_PV_PREVALIDAR_FILE: {
                        NOMBRE_REFERENCIAL: { type: "string" },
                        NOMBRE_FILE: { type: "string" },
                        RUTA_FILE: { type: "string" },
                        RUTA_FILE: { type: "string" },
                        FLG_FINALIZADO: { type: "boolean" },
                        FLG_APROBADO: { type: "boolean" },
                    },
                    FLG_DERIVADO: { type: "boolean" },
                    FLG_REVISADO_DGAC: { type: "boolean" },
                    FLG_ESTADO: { type: "boolean" }
                }
            }
        },
        pageSize: 20,
        serverPaging: true,
        serverFiltering: true,
        serverSorting: true
    });

    var campoTipoAdjunto = "TIPO_ADJUNTO_ESP";
    var textoTipoAdjunto = "TIPO DE ADJUNTO";
    var textoTipoOperacion = "TIPO DE<br>OPERACION";
    var textoTipoAeronave = "TIPO DE<br>AERONAVE";
    var textoMatricula = "MATRICULA";
    var textoAreaOperacion = "AREA DE OPERACION";
    var textoEmision = "EMISION";
    var textoVencimiento = "VENCIMIENTO";
    var campoEstado = "ESTADO_PREVALIDACION_ESP";
    var textoEstado = "ESTADO";
    var textoDocumento = "DOCUMENTO";
    var textoVerOpSpecs = "Ver Especificación de Operación";
    var textoUsuario = "USUARIO";
    var textoFecha = "FECHA";
    var textoAprobado = "Aprobado";
    var textoRechazado = "Rechazado";
    var textoVencido = "Vencido";

    if ($('#FLG_INGLES').val() == "True") {
        campoTipoAdjunto = "TIPO_ADJUNTO_ENG";
        textoTipoAdjunto = "ATTACHMENT TYPE";
        textoTipoOperacion = "TYPE OF OPERATION";
        textoTipoAeronave = "AIRCRAFT TYPE";
        textoMatricula = "REGISTRATION NUMBER";
        textoAreaOperacion = "AREA OF OPERATION";
        textoEmision = "ISSUE";
        textoVencimiento = "EXPIRATION";
        campoEstado = "ESTADO_PREVALIDACION_ENG";
        textoEstado = "STATUS";
        textoDocumento = "DOCUMENT";
        textoVerOpSpecs = "View Operation Specification";
        textoUsuario = "USER";
        textoFecha = "DATE";
        textoAprobado = "Approved";
        textoRechazado = "Refused";
        textoVencido = "Expired";
    }

    var noVisible = true;

    if ($('#FLG_PERFIL_PREVALIDACION_ADMIN').val() == "True") {
        noVisible = false; //VERIFICAR QUE SE ESTE PASANDO ESTE DATO PORQUE NO ESTA EN LA VISTA
    }

    var grid = $("#gridDetallePv").kendoGrid({
        dataSource: dataSource,
        scrollable: true,
        pageable: true,
        selectable: "multiple",
        columns: [
            {
                field: "XID_PV_PREVALIDAR_OPSPECS",
                title: "XID_PV_PREVALIDAR_OPSPECS",
                hidden: true
            }, {
                field: "XID_PERSONA_JURIDICA",
                title: "XID_PERSONA_JURIDICA",
                hidden: true
            }, {
                field: "NOMBRE_RAZON_SOCIAL",
                title: "NOMBRE O RAZON SOCIAL",
                width: 330,
                hidden: noVisible
            }, {
                field: "PAIS_EMISION",
                title: "PAIS",
                width: 120,
                hidden: noVisible
            }, {
                field: campoTipoAdjunto,
                title: textoTipoAdjunto,
                width: 230
            }, {
                field: "TIPO_OPERACION",
                title: textoTipoOperacion,
                width: 110
            }, {
                field: "TIPO_AERONAVE",
                title: textoTipoAeronave,
                width: 100
            }, {
                field: "MATRICULA",
                title: textoMatricula,
                width: 250
            }, {
                field: "AREA_OPERACION",
                title: textoAreaOperacion,
                width: 170
            }, {
                field: "FECHA_EMISION",
                title: textoEmision,
                width: 95
            }, {
                field: "FECHA_VENCIMIENTO",
                title: textoVencimiento,
                width: 115
            }, {
                field: "XID_PV_PREVALIDAR_OPSPECS",
                title: "XID_PV_PREVALIDAR_OPSPECS",
                hidden: true
            }, {
                field: campoEstado,
                title: textoEstado,
                width: 160
            }, {
                field: "OBSERVACIONES", 
                title: "OBSERVACIONES",
                width: 160
            }, {
                field: "USUARIO_REG",
                title: textoUsuario,
                width: 160
            }, {
                field: "STR_FEC_REG",
                title: textoFecha,
                width: 160
            }, {
                field: "FLG_DERIVADO",
                title: "FLG_DERIVADO",
                hidden: true
            }, {
                field: "FLG_REVISADO_DGAC",
                title: "FLG_REVISADO_DGAC",
                hidden: true
            }, {
                field: "FLG_ESTADO",
                title: "ACTIVO",
                hidden: true
            }, {
                title: "<div align=center>" + textoDocumento + "</div>",
                template: `<div align=center>
                                #if (o_GEND_PV_PREVALIDAR_FILE.FLG_FINALIZADO == true) {#
                                    #if (o_GEND_PV_PREVALIDAR_FILE.FLG_APROBADO == true) {#
                                        <a class='btn btn-success btn-xs' data-toggle='tooltip' data-placement='bottom' title='${textoAprobado}'><i class='fa fa-check fa-2x'></i></a>
                                    #} else {#
                                        #if (o_GEND_PV_PREVALIDAR_FILE.FLG_VENCIDO == true) {#
                                            <a class='btn btn-warning btn-xs' data-toggle='tooltip' data-placement='bottom' title='${textoVencido}'><i class='fa fa-exclamation-triangle fa-2x'></i></a>
                                        #} else {#
                                            <a class='btn btn-danger btn-xs' data-toggle='tooltip' data-placement='bottom' title='${textoRechazado}'><i class='fa fa-times fa-2x'></i></a>
                                        #}#
                                    #}#
                                #}#
                                <a class='btn btn-default btn-xs k-grid-DocEspecificacionOperacionPv' data-toggle='tooltip' data-placement='bottom' title='${textoVerOpSpecs}'><i class='fa fa-file-pdf-o fa-2x'></i></a>
                          </div>`,
                width: 115
            }]
    }).data("kendoGrid");
}

function cargarGridPrevalidacionAeronavePv() {
    $("#gridDetallePv").html('');
    var o_BEPrevalidacionPV = obtenerBEPrevalidacionPV();
    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                type: "POST",
                url: "/PrevalidacionPV/ListaDetalleAeronavePv",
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
            data: "l_GENM_PV_PREVALIDAR_AERONAVE",
            total: "pageSize",
            type: 'json',
            model: {
                fields: {
                    XID_PV_HPREVALIDAR_AERONAVE: { type: "string" },
                    XID_PV_PREVALIDAR_AERONAVE: { type: "string" },
                    XID_PERSONA_JURIDICA: { type: "string" },
                    NOMBRE_RAZON_SOCIAL: { type: "string" },
                    XID_USUARIO_SOLICITANTE: { type: "string" },
                    USUARIO_SOLICITANTE: { type: "string" },
                    XID_PV_PREVALIDAR_OPSPECS: { type: "string" },
                    FABRICANTE_PA: { type: "string" },
                    MODELO_TIPO_AERONAVE_PA: { type: "string" },
                    MATRICULA: { type: "string" },
                    PESO_BASICO_VACIO: { type: "string" },
                    VENCIMIENTO_GENERAL: { type: "string" },
                    SITUACION_AERONAVE: { type: "string" },
                    XID_PV_ESTADO_PREVALIDACION: { type: "string" },
                    ESTADO_PREVALIDACION_ESP: { type: "string" },
                    ESTADO_PREVALIDACION_ENG: { type: "string" },
                    OBSERVACIONES: { type: "string" }, //TEMP
                    o_GEND_PV_PREVALIDAR_FILE_CERT_MATRICULA: {
                        XID_PV_PREVALIDAR_FILE: { type: "string" },
                        XID_PV_CAT_PREVALI_TIPO_ADJ: { type: "string" },
                        TIPO_ADJUNTO_ESP: { type: "string" },
                        NOMBRE_REFERENCIAL: { type: "string" },
                        NOMBRE_FILE: { type: "string" },
                        RUTA_FILE: { type: "string" },
                        FLG_FINALIZADO: { type: "boolean" },
                        FLG_APROBADO: { type: "boolean" },
                    },
                    o_GEND_PV_PREVALIDAR_FILE_CERT_AERONAVEGABILIDAD: {
                        XID_PV_PREVALIDAR_FILE: { type: "string" },
                        XID_PV_CAT_PREVALI_TIPO_ADJ: { type: "string" },
                        TIPO_ADJUNTO_ESP: { type: "string" },
                        NOMBRE_REFERENCIAL: { type: "string" },
                        NOMBRE_FILE: { type: "string" },
                        RUTA_FILE: { type: "string" },
                        FLG_FINALIZADO: { type: "boolean" },
                        FLG_APROBADO: { type: "boolean" },
                    },
                    o_GEND_PV_PREVALIDAR_FILE_SEGURO_AERONAVE: {
                        XID_PV_PREVALIDAR_FILE: { type: "string" },
                        XID_PV_CAT_PREVALI_TIPO_ADJ: { type: "string" },
                        TIPO_ADJUNTO_ESP: { type: "string" },
                        NOMBRE_REFERENCIAL: { type: "string" },
                        NOMBRE_FILE: { type: "string" },
                        RUTA_FILE: { type: "string" },
                    },
                    FLG_DERIVADO: { type: "boolean" },
                    FLG_REVISADO_DGAC: { type: "boolean" },
                    FLG_VINCULADO_A_OPSPECS: { type: "boolean" },
                    FLG_ESTADO: { type: "boolean" }
                }
            }
        },
        pageSize: 10,
        serverPaging: true,
        serverFiltering: true,
        serverSorting: true
    });

    var textoFabricante = "FABRICANTE";
    var textoModelo = "MODELO";
    var textoMatricula = "MATRICULA";
    var textoPesoVacio = "PESO VACIO";
    var textoVencimiento = "VENCIMIENTO";
    var campoEstado = "ESTADO_PREVALIDACION_ESP";
    var textoEstado = "ESTADO";
    var textoObservaciones = "OBSERVACIONES";
    var textoCertificadoMatricula = "CERTIFICADO DE</br>MATRICULA";
    var textoCetificadoAeronavegabilidad = "CERTIFICADO DE</br>AERONAVEGABILIDAD";
    var textoSeguroAeronave = "SEGURO DE LA</br>AERONAVE";
    var textoVerCertMatricula = "Ver Certificado de Matrícula";
    var textoVerCertAeronavegabilidad = "Ver Certificado de Aeronavegabilidad";
    var textoVerSeguroAeronave = "Ver Seguro de la Aeronave";
    var textoVerDetalle = "Ver Detalle";
    var textoAprobado = "Aprobado";
    var textoRechazado = "Rechazado";
    var textoVencido = "Vencido";

    if ($('#FLG_INGLES').val() == "True") {
        textoFabricante = "MANUFACTURER";
        textoModelo = "MODEL";
        textoMatricula = "REGISTRATION NUMBER";
        textoPesoVacio = "EMPTY WEIGHT";
        textoVencimiento = "EXPIRATION";
        campoEstado = "ESTADO_PREVALIDACION_ENG";
        textoEstado = "STATUS";
        textoObservaciones = "OBSERVATIONS";
        textoCertificadoMatricula = "REGISTRATION</br>CERTIFICATE";
        textoCetificadoAeronavegabilidad = "CERTIFICATE OF</br>AIRWORTHHINESS";
        textoSeguroAeronave = "AIRCRAFT</br>INSURANCE";
        textoVerCertMatricula = "View Registration Certificate";
        textoVerCertAeronavegabilidad = "View Certificate of Airworthiness";
        textoVerSeguroAeronave = "View Aircraft Insurance";
        textoVerDetalle = "View Detail";
        textoAprobado = "Approved";
        textoRechazado = "Refused";
        textoVencido = "Expired";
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
                field: "XID_PV_HPREVALIDAR_AERONAVE",
                title: "XID_PV_HPREVALIDAR_AERONAVE",
                hidden: true
            }, {
                field: "XID_PV_PREVALIDAR_AERONAVE",
                title: "XID_PV_PREVALIDAR_AERONAVE",
                hidden: true
            }, {
                field: "XID_PERSONA_JURIDICA",
                title: "XID_PERSONA_JURIDICA",
                hidden: true
            }, {
                field: "NOMBRE_RAZON_SOCIAL",
                title: "NOMBRE O RAZON SOCIAL",
                width: 350,
                hidden: noVisible
            }, {
                field: "FABRICANTE_PA",
                title: textoFabricante,
                width: 120
            }, {
                field: "MODELO_TIPO_AERONAVE_PA",
                title: textoModelo,
                width: 150
            }, {
                field: "MATRICULA",
                title: textoMatricula,
                width: 120
            }, {
                field: "PESO_BASICO_VACIO",
                title: textoPesoVacio,
                width: 120
            }, {
                field: "VENCIMIENTO_GENERAL",
                title: textoVencimiento,
                width: 115
            }, {
                field: campoEstado,
                title: textoEstado,
                width: 160
            }, {
                field: "OBSERVACIONES",
                title: textoObservaciones,
                width: 200
            }, {
                field: "FLG_DERIVADO",
                title: "FLG_DERIVADO",
                hidden: true
            }, {
                field: "FLG_REVISADO_DGAC",
                title: "FLG_REVISADO_DGAC",
                hidden: true
            }, {
                field: "FLG_VINCULADO_A_OPSPECS",
                title: "FLG_VINCULADO_A_OPSPECS",
                hidden: true
            }, {
                field: "FLG_ESTADO",
                title: "ACTIVO",
                hidden: true
            }, {
                title: "<div align=center>" + textoCertificadoMatricula + "</div>",
                template: `<div align=center>
                                #if (o_GEND_PV_PREVALIDAR_FILE_CERT_MATRICULA.FLG_FINALIZADO == true) {#
                                    #if (o_GEND_PV_PREVALIDAR_FILE_CERT_MATRICULA.FLG_APROBADO == true) {#
                                        <a class='btn btn-success btn-xs' data-toggle='tooltip' data-placement='bottom' title='${textoAprobado}'><i class='fa fa-check fa-2x'></i></a>
                                    #} else {#
                                        #if (o_GEND_PV_PREVALIDAR_FILE_CERT_MATRICULA.FLG_VENCIDO == true) {#
                                            <a class='btn btn-warning btn-xs' data-toggle='tooltip' data-placement='bottom' title='${textoVencido}'><i class='fa fa-exclamation-triangle fa-2x'></i></a>
                                        #} else {#
                                            <a class='btn btn-danger btn-xs' data-toggle='tooltip' data-placement='bottom' title='${textoRechazado}'><i class='fa fa-times fa-2x'></i></a>
                                        #}#
                                    #}#
                                #}#
                                <a class='btn btn-default btn-xs k-grid-DocCertificadoMatriculaPv' data-toggle='tooltip' data-placement='bottom' title='${textoVerCertMatricula}'><i class='fa fa-file-pdf-o fa-2x'></i></a>
                                <a class='btn btn-default btn-xs k-grid-DetalleCM' data-toggle='tooltip' data-placement='bottom' title='${textoVerDetalle}'><i class='fa fa-file-text-o fa-2x'></i></a>
                           </div>`,
                width: 145
            }, {
                title: "<div align=center>" + textoCetificadoAeronavegabilidad + "</div>",
                template: `<div align=center>
                                #if (o_GEND_PV_PREVALIDAR_FILE_CERT_AERONAVEGABILIDAD.FLG_FINALIZADO == true) {#
                                    #if (o_GEND_PV_PREVALIDAR_FILE_CERT_AERONAVEGABILIDAD.FLG_APROBADO == true) {#
                                        <a class='btn btn-success btn-xs' data-toggle='tooltip' data-placement='bottom' title='${textoAprobado}'><i class='fa fa-check fa-2x'></i></a>
                                    #} else {#
                                        #if (o_GEND_PV_PREVALIDAR_FILE_CERT_AERONAVEGABILIDAD.FLG_VENCIDO == true) {#
                                            <a class='btn btn-warning btn-xs' data-toggle='tooltip' data-placement='bottom' title='${textoVencido}'><i class='fa fa-exclamation-triangle fa-2x'></i></a>
                                        #} else {#
                                            <a class='btn btn-danger btn-xs' data-toggle='tooltip' data-placement='bottom' title='${textoRechazado}'><i class='fa fa-times fa-2x'></i></a>
                                        #}#
                                    #}#
                                #}#
                                <a class='btn btn-default btn-xs k-grid-DocCertificadoAeronavegabilidadPv' data-toggle='tooltip' data-placement='bottom' title='${textoVerCertAeronavegabilidad}'><i class='fa fa-file-pdf-o fa-2x'></i></a>
                                <a class='btn btn-default btn-xs k-grid-DetalleCA' data-toggle='tooltip' data-placement='bottom' title='${textoVerDetalle}'><i class='fa fa-file-text-o fa-2x'></i></a>
                           </div>`,
                width: 160
            }, {
                title: "<div align=center>" + textoSeguroAeronave + "</div>",
                template: `<div align=center>
                                #if (o_GEND_PV_PREVALIDAR_FILE_SEGURO_AERONAVE.FLG_FINALIZADO == true) {#
                                    #if (o_GEND_PV_PREVALIDAR_FILE_SEGURO_AERONAVE.FLG_APROBADO == true) {#
                                        <a class='btn btn-success btn-xs' data-toggle='tooltip' data-placement='bottom' title='${textoAprobado}'><i class='fa fa-check fa-2x'></i></a>
                                    #} else {#
                                        #if (o_GEND_PV_PREVALIDAR_FILE_SEGURO_AERONAVE.FLG_VENCIDO == true) {#
                                             <a class='btn btn-warning btn-xs' data-toggle='tooltip' data-placement='bottom' title='${textoVencido}'><i class='fa fa-exclamation-triangle fa-2x'></i></a>
                                        #} else {#
                                             <a class='btn btn-danger btn-xs' data-toggle='tooltip' data-placement='bottom' title='${textoRechazado}'><i class='fa fa-times fa-2x'></i></a>
                                        #}#
                                    #}#
                                #}#
                                <a class='btn btn-default btn-xs k-grid-DocSeguroAeronavePv' data-toggle='tooltip' data-placement='bottom' title='${textoVerSeguroAeronave}'><i class='fa fa-file-pdf-o fa-2x'></i></a>
                                <a class='btn btn-default btn-xs k-grid-DetalleSA' data-toggle='tooltip' data-placement='bottom' title='${textoVerDetalle}'><i class='fa fa-file-text-o fa-2x'></i></a>
                           </div>`,
                width: 145
            }]
    }).data("kendoGrid");
}

function cargarGridPrevalidacionTripulantePv() {
    $("#gridDetallePv").html('');
    var o_BEPrevalidacionPV = obtenerBEPrevalidacionPV();
    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                type: "POST",
                url: "/PrevalidacionPV/ListaDetalleTripulantePv",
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
            data: "l_GENM_PV_PREVALIDAR_TRIPU",
            total: "pageSize",
            type: 'json',
            model: {
                fields: {
                    XID_PV_HPREVALIDAR_TRIPU: { type: "string" },
                    XID_PV_PREVALIDAR_TRIPU: { type: "string" },
                    XID_PERSONA_JURIDICA: { type: "string" },
                    NOMBRE_RAZON_SOCIAL: { type: "string" },
                    XID_USUARIO_SOLICITANTE: { type: "string" },
                    USUARIO_SOLICITANTE: { type: "string" },
                    PAIS_EMISION: { type: "string" },
                    TIPO_LICENCIA_ESP: { type: "string" },
                    TIPO_LICENCIA_ENG: { type: "string" },
                    NUMERO_LICENCIA: { type: "string" },
                    NOMBRE_COMPLETO: { type: "string" },
                    VENCIMIENTO_GENERAL: { type: "string" },
                    ESTADO_PREVALIDACION_ESP: { type: "string" },
                    ESTADO_PREVALIDACION_ENG: { type: "string" },
                    OBSERVACIONES: { type: "string" }, //TEMP
                    o_GEND_PV_PREVALIDAR_FILE_LICENCIA: {
                        XID_PV_PREVALIDAR_FILE: { type: "string" },
                        XID_PV_CAT_PREVALI_TIPO_ADJ: { type: "string" },
                        TIPO_ADJUNTO_ESP: { type: "string" },
                        NOMBRE_REFERENCIAL: { type: "string" },
                        NOMBRE_FILE: { type: "string" },
                        RUTA_FILE: { type: "string" },
                        FLG_FINALIZADO: { type: "boolean" },
                        FLG_APROBADO: { type: "boolean" },
                    },
                    o_GEND_PV_PREVALIDAR_FILE_APTO_MEDICO: {
                        XID_PV_PREVALIDAR_FILE: { type: "string" },
                        XID_PV_CAT_PREVALI_TIPO_ADJ: { type: "string" },
                        TIPO_ADJUNTO_ESP: { type: "string" },
                        NOMBRE_REFERENCIAL: { type: "string" },
                        NOMBRE_FILE: { type: "string" },
                        RUTA_FILE: { type: "string" },
                        FLG_FINALIZADO: { type: "boolean" },
                        FLG_APROBADO: { type: "boolean" },
                    },
                    o_GEND_PV_PREVALIDAR_FILE_COMPETENCIA_LINGUISTICA: {
                        XID_PV_PREVALIDAR_FILE: { type: "string" },
                        XID_PV_CAT_PREVALI_TIPO_ADJ: { type: "string" },
                        TIPO_ADJUNTO_ESP: { type: "string" },
                        NOMBRE_REFERENCIAL: { type: "string" },
                        NOMBRE_FILE: { type: "string" },
                        RUTA_FILE: { type: "string" },
                        FLG_FINALIZADO: { type: "boolean" },
                        FLG_APROBADO: { type: "boolean" },
                    },
                    FLG_DERIVADO: { type: "boolean" },
                    FLG_REVISADO_DGAC: { type: "boolean" },
                    FLG_ESTADO: { type: "boolean" }
                }
            }
        },
        pageSize: 10,
        serverPaging: true,
        serverFiltering: true,
        serverSorting: true
    });

    var textoPaisEmision = "PAIS DE EMISION";
    var campoTipoLicencia = "TIPO_LICENCIA_ESP";
    var textoTipoLicencia = "TIPO DE LICENCIA";
    var textoNumeroLicencia = "NO. LICENCIA";
    var textoNombreCompleto = "NOMBRES Y APELLIDOS";    
    var textoVencimiento = "VENCIMIENTO";
    var campoEstado = "ESTADO_PREVALIDACION_ESP";
    var textoEstado = "ESTADO";
    var textoObservaciones = "OBSERVACIONES";
    var textoLicencia = "LICENCIA";
    var textoAptoMedico = "APTO MEDICO";
    var textoCompetenciaLinguistica = "COMPETENCIA</br>LINGÜISTICA";
    var textoVerLicencia = "Ver Licencia";
    var textoVerAptoMedico = "Ver Apto Médico";
    var textoVerCompetenciaLinguistica = "Ver Competencia Lingüistica";
    var textoVerDetalle = "Ver Detalle";
    var textoAprobado = "Aprobado";
    var textoRechazado = "Rechazado";
    var textoVencido = "Vencido";

    if ($('#FLG_INGLES').val() == "True") {
        textoPaisEmision = "COUNTRY OF ISSUE";
        campoTipoLicencia = "TIPO_LICENCIA_ENG";
        textoTipoLicencia = "LICENSE TYPE";
        textoNumeroLicencia = "LICENSE NUMBER";
        textoNombreCompleto = "FULL NAME";   
        textoVencimiento = "EXPIRATION";
        campoEstado = "ESTADO_PREVALIDACION_ENG";
        textoEstado = "STATUS";
        textoObservaciones = "OBSERVATIONS";
        textoLicencia = "LICENSE";
        textoAptoMedico = "MEDICAL FIT";
        textoCompetenciaLinguistica = "LINGUISTIC</br>COMPETENCE";
        textoVerLicencia = "View License";
        textoVerAptoMedico = "View Medical Fit";
        textoVerCompetenciaLinguistica = "View Linguistic Competence";
        textoAcciones = "ACTIONS";
        textoVerDetalle = "View Detail";
        textoAprobado = "Approved";
        textoRechazado = "Refused";
        textoVencido = "Expired";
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
                field: "XID_PV_HPREVALIDAR_TRIPU",
                title: "XID_PV_HPREVALIDAR_TRIPU",
                hidden: true
            }, {
                field: "XID_PV_PREVALIDAR_TRIPU",
                title: "XID_PV_PREVALIDAR_TRIPU",
                hidden: true
            }, {
                field: "XID_PERSONA_JURIDICA",
                title: "XID_PERSONA_JURIDICA",
                hidden: true
            }, {
                field: "NOMBRE_RAZON_SOCIAL",
                title: "NOMBRE O RAZON SOCIAL",
                width: 330,
                hidden: noVisible
            }, {
                field: "PAIS_EMISION",
                title: textoPaisEmision,
                width: 120
            }, {
                field: campoTipoLicencia,
                title: textoTipoLicencia,
                width: 250,
            }, {
                field: "NUMERO_LICENCIA",
                title: textoNumeroLicencia,
                width: 120
            }, {
                field: "NOMBRE_COMPLETO",
                title: textoNombreCompleto,
                width: 250,
            }, {
                field: "VENCIMIENTO_GENERAL",
                title: textoVencimiento,
                width: 115
            }, {
                field: campoEstado,
                title: textoEstado,
                width: 160
            }, {
                field: "OBSERVACIONES", 
                title: textoObservaciones,
                width: 160
            }, {
                field: "FLG_DERIVADO",
                title: "FLG_DERIVADO",
                hidden: true
            }, {
                field: "FLG_REVISADO_DGAC",
                title: "FLG_REVISADO_DGAC",
                hidden: true
            }, {
                field: "FLG_ESTADO",
                title: "ACTIVO",
                hidden: true
            }, {
                title: "<div align=center>" + textoLicencia + "</div>",
                template: `<div align=center>
                                #if (o_GEND_PV_PREVALIDAR_FILE_LICENCIA.FLG_FINALIZADO == true) {#
                                    #if (o_GEND_PV_PREVALIDAR_FILE_LICENCIA.FLG_APROBADO == true) {#
                                        <a class='btn btn-success btn-xs' data-toggle='tooltip' data-placement='bottom' title='${textoAprobado}'><i class='fa fa-check fa-2x'></i></a>
                                    #} else {#
                                        #if (o_GEND_PV_PREVALIDAR_FILE_LICENCIA.FLG_VENCIDO == true) {#
                                            <a class='btn btn-warning btn-xs' data-toggle='tooltip' data-placement='bottom' title='${textoVencido}'><i class='fa fa-exclamation-triangle fa-2x'></i></a>
                                        #} else {#
                                            <a class='btn btn-danger btn-xs' data-toggle='tooltip' data-placement='bottom' title='${textoRechazado}'><i class='fa fa-times fa-2x'></i></a>
                                        #}#
                                    #}#
                                #}#
                                <a class='btn btn-default btn-xs k-grid-DocLicenciaPv' data-toggle='tooltip' data-placement='bottom' title='${textoVerLicencia}'><i class='fa fa-file-pdf-o fa-2x'></i></a>
                                <a class='btn btn-default btn-xs k-grid-DetalleL' data-toggle='tooltip' data-placement='bottom' title='${textoVerDetalle}'><i class='fa fa-file-text-o fa-2x'></i></a>
                           </div>`,
                width: 145
            }, {
                title: "<div align=center>" + textoAptoMedico + "</div>",
                template: `<div align=center>
                                #if (o_GEND_PV_PREVALIDAR_FILE_APTO_MEDICO.FLG_FINALIZADO == true) {#
                                    #if (o_GEND_PV_PREVALIDAR_FILE_APTO_MEDICO.FLG_APROBADO == true) {#
                                        <a class='btn btn-success btn-xs' data-toggle='tooltip' data-placement='bottom' title='${textoAprobado}'><i class='fa fa-check fa-2x'></i></a>
                                    #} else {#
                                        #if (o_GEND_PV_PREVALIDAR_FILE_APTO_MEDICO.FLG_VENCIDO == true) {#
                                            <a class='btn btn-warning btn-xs' data-toggle='tooltip' data-placement='bottom' title='${textoVencido}'><i class='fa fa-exclamation-triangle fa-2x'></i></a>
                                        #} else {#
                                            <a class='btn btn-danger btn-xs' data-toggle='tooltip' data-placement='bottom' title='${textoRechazado}'><i class='fa fa-times fa-2x'></i></a>
                                        #}#
                                    #}#
                                #}#
                                <a class='btn btn-default btn-xs k-grid-DocAptoMedicoPv' data-toggle='tooltip' data-placement='bottom' title='${textoVerAptoMedico}'><i class='fa fa-file-pdf-o fa-2x'></i></a>
                                <a class='btn btn-default btn-xs k-grid-DetalleAM' data-toggle='tooltip' data-placement='bottom' title='${textoVerDetalle}'><i class='fa fa-file-text-o fa-2x'></i></a>
                           </div>`,
                width: 160
            }, {
                title: "<div align=center>" + textoCompetenciaLinguistica + "</div>",
                template: `<div align=center>
                                #if (o_GEND_PV_PREVALIDAR_FILE_COMPETENCIA_LINGUISTICA.FLG_FINALIZADO == true) {#
                                    #if (o_GEND_PV_PREVALIDAR_FILE_COMPETENCIA_LINGUISTICA.FLG_APROBADO == true) {#
                                        <a class='btn btn-success btn-xs' data-toggle='tooltip' data-placement='bottom' title='${textoAprobado}'><i class='fa fa-check fa-2x'></i></a>
                                    #} else {#
                                        #if (o_GEND_PV_PREVALIDAR_FILE_COMPETENCIA_LINGUISTICA.FLG_VENCIDO == true) {#
                                             <a class='btn btn-warning btn-xs' data-toggle='tooltip' data-placement='bottom' title='${textoVencido}'><i class='fa fa-exclamation-triangle fa-2x'></i></a>
                                        #} else {#
                                             <a class='btn btn-danger btn-xs' data-toggle='tooltip' data-placement='bottom' title='${textoRechazado}'><i class='fa fa-times fa-2x'></i></a>
                                        #}#
                                    #}#
                                #}#
                                <a class='btn btn-default btn-xs k-grid-DocCompetenciaLinguisticaPv' data-toggle='tooltip' data-placement='bottom' title='${textoVerCompetenciaLinguistica}'><i class='fa fa-file-pdf-o fa-2x'></i></a>
                                <a class='btn btn-default btn-xs k-grid-DetalleCL' data-toggle='tooltip' data-placement='bottom' title='${textoVerDetalle}'><i class='fa fa-file-text-o fa-2x'></i></a>
                           </div>`,
                width: 145
            }]
    }).data("kendoGrid");
}
