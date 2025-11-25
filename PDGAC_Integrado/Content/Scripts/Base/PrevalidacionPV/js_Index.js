$(document).ready(function () {
    $(window).load(function () {
        $("#descripcionTitHab").focus();
        cargarGridPrevalidacionTituloHabilitantePv();
        cargarGridPrevalidacionEspecificacionOperacionPv();
        cargarGridPrevalidacionAeronavePv();
        cargarGridPrevalidacionTripulantePv();

        $("#btnBuscarTitHab").click(function () {
            cargarGridPrevalidacionTituloHabilitantePv();
        });

        $("#btnBuscarOpSpecs").click(function () {
            cargarGridPrevalidacionEspecificacionOperacionPv();
        });

        $("#btnBuscarAeronave").click(function () {
            cargarGridPrevalidacionAeronavePv();
        });

        $("#btnBuscarTripulante").click(function () {
            cargarGridPrevalidacionTripulantePv();
        });

        $("#btnLimpiarTitHab").click(function () {
            $("#descripcionTitHab").val('');
            $("#descripcionTitHab").focus();
            cargarGridPrevalidacionTituloHabilitantePv();
        });

        $("#btnLimpiarOpSpecs").click(function () {
            $("#descripcionOpSpecs").val('');
            $("#descripcionOpSpecs").focus();
            cargarGridPrevalidacionEspecificacionOperacionPv();
        });

        $("#btnLimpiarAeronave").click(function () {
            $("#descripcionAeronave").val('');
            $("#descripcionAeronave").focus();
            cargarGridPrevalidacionAeronavePv();
        });

        $("#btnLimpiarTripulante").click(function () {
            $("#descripcionNombre").val('');
            $("#descripcionApellidoPaterno").val('');
            $("#descripcionApellidoMaterno").val('');
            $("#descripcionNombre").focus();
            cargarGridPrevalidacionTripulantePv();
        });

        $("#addNewPrevalidacionTituloHabilitantePv").click(function () {
            var url = $(this).attr('data-url');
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
        });

        $("#addNewPrevalidacionEspecificacionOperacionPv").click(function () {
            var dataDetallePrevalidacionTituloHabilitantePv = $("#gridPrevalidacionTituloHabilitantePv").data("kendoGrid");
            if (dataDetallePrevalidacionTituloHabilitantePv && dataDetallePrevalidacionTituloHabilitantePv.dataSource.total() > 0) {
                var url = $(this).attr('data-url');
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
            else {
                bootbox.alert("Debe de haber agregado al menos un documento en la sección Título Habilitante.");
            }
        });

        $("#addNewPrevalidacionAeronavePv").click(function () {
            var url = $(this).attr('data-url');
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
        });

        $("#addNewPrevalidacionTripulantePv").click(function () {
            var url = $(this).attr('data-url');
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
        });

        $("#addModifyPrevalidacionTituloHabilitantePv").click(function () {
            var dataDetallePrevalidacionTituloHabilitantePv = $("#gridPrevalidacionTituloHabilitantePv").data("kendoGrid");
            var itemDataPrevalidacionTituloHabilitantePv = dataDetallePrevalidacionTituloHabilitantePv.dataItem(dataDetallePrevalidacionTituloHabilitantePv.select());

            if (itemDataPrevalidacionTituloHabilitantePv != undefined) {
                if (itemDataPrevalidacionTituloHabilitantePv.FLG_REVISADO_DGAC == true) {
                    var url = $(this).attr('data-url') + '?Index=' + itemDataPrevalidacionTituloHabilitantePv.XID_PV_PREVALIDAR_TIT_HAB; 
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
                else {
                    bootbox.alert("Actualización no permitada. El registro que intenta actualizar aún no ha sido revisado por la DGAC.");
                }      
            }
            else {
                bootbox.alert("Seleccione un registro de la tabla");
            }
        });

        $("#addModifyPrevalidacionEspecificacionOperacionPv").click(function () {
            var dataDetallePrevalidacionEspecificacionOperacionPv = $("#gridPrevalidacionEspecificacionOperacionPv").data("kendoGrid");
            var itemDataPrevalidacionEspecificacionOperacionPv = dataDetallePrevalidacionEspecificacionOperacionPv.dataItem(dataDetallePrevalidacionEspecificacionOperacionPv.select());

            if (itemDataPrevalidacionEspecificacionOperacionPv != undefined) {
                if (itemDataPrevalidacionEspecificacionOperacionPv.FLG_REVISADO_DGAC == true) {
                    var url = $(this).attr('data-url') + '?Index=' + itemDataPrevalidacionEspecificacionOperacionPv.XID_PV_PREVALIDAR_OPSPECS; 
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
                else {
                    bootbox.alert("Actualización no permitada. El registro que intenta actualizar aún no ha sido revisado por la DGAC.");
                }
            }
            else {
                bootbox.alert("Seleccione un registro de la tabla");
            }
        });

        $("#addModifyPrevalidacionAeronavePv").click(function () {
            var dataDetallePrevalidacionAeronavePv = $("#gridPrevalidacionAeronavePv").data("kendoGrid");
            var itemDataPrevalidacionAeronavePv = dataDetallePrevalidacionAeronavePv.dataItem(dataDetallePrevalidacionAeronavePv.select());

            if (itemDataPrevalidacionAeronavePv != undefined) {
                if (itemDataPrevalidacionAeronavePv.FLG_VINCULADO_A_OPSPECS == true) {
                    if (itemDataPrevalidacionAeronavePv.FLG_REVISADO_DGAC == true) {
                        var url = $(this).attr('data-url') + '?Index=' + itemDataPrevalidacionAeronavePv.XID_PV_PREVALIDAR_AERONAVE;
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
                    else {
                        bootbox.alert("Actualización no permitada. El registro que intenta actualizar aún no ha sido revisado por la DGAC.");
                    }
                }
                else {
                    bootbox.alert("Actualización no permitada. La aeronave que intenta actualizar aún no esta asociada a una OPSPECS, agreguela a una para que pueda actualizar su informacion.");
                }
            }
            else {
                bootbox.alert("Seleccione un registro de la tabla");
            }
        });

        $("#addModifyPrevalidacionTripulantePv").click(function () {
            var dataDetallePrevalidacionTripulantePv = $("#gridPrevalidacionTripulantePv").data("kendoGrid");
            var itemDataPrevalidacionTripulantePv = dataDetallePrevalidacionTripulantePv.dataItem(dataDetallePrevalidacionTripulantePv.select());

            if (itemDataPrevalidacionTripulantePv != undefined) {
                if (itemDataPrevalidacionTripulantePv.FLG_REVISADO_DGAC == true) {
                    var url = $(this).attr('data-url') + '?Index=' + itemDataPrevalidacionTripulantePv.XID_PV_PREVALIDAR_TRIPU; 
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
                else {
                    bootbox.alert("Actualización no permitada. El registro que intenta actualizar aún no ha sido revisado por la DGAC.");
                }            
            }
            else {
                bootbox.alert("Seleccione un registro de la tabla");
            }
        });
    });

    $("#gridPrevalidacionTituloHabilitantePv").on("click", ".k-grid-DerivarPrevalidacionPv", function (e) {
        e.preventDefault();
        var dataDetallePrevalidacionTituloHabilitantePv = $("#gridPrevalidacionTituloHabilitantePv").data("kendoGrid");
        var itemDataPrevalidacionTituloHabilitantePv = dataDetallePrevalidacionTituloHabilitantePv.dataItem($(e.currentTarget).closest("tr"));

        if (itemDataPrevalidacionTituloHabilitantePv != undefined) {
            if (itemDataPrevalidacionTituloHabilitantePv.FLG_DERIVADO == false) {

                var o_GENM_PV_PREVALIDAR_TIT_HAB = {
                    XID_PV_PREVALIDAR_TIT_HAB: itemDataPrevalidacionTituloHabilitantePv.XID_PV_PREVALIDAR_TIT_HAB, 
                    TIPO_ADJUNTO_ESP: itemDataPrevalidacionTituloHabilitantePv.TIPO_ADJUNTO_ESP,
                    CORRELATIVO: itemDataPrevalidacionTituloHabilitantePv.CORRELATIVO,
                    FECHA_EMISION: itemDataPrevalidacionTituloHabilitantePv.FECHA_EMISION,
                    FECHA_VENCIMIENTO: itemDataPrevalidacionTituloHabilitantePv.FECHA_VENCIMIENTO,
                    ESTADO_PREVALIDACION_ESP: itemDataPrevalidacionTituloHabilitantePv.ESTADO_PREVALIDACION_ESP,
                    o_GEND_PV_PREVALIDAR_FILE: {
                        XID_PV_PREVALIDAR_FILE: itemDataPrevalidacionTituloHabilitantePv.XID_PV_PREVALIDAR_FILE,
                        XID_PV_CAT_PREVALI_TIPO_ADJ: itemDataPrevalidacionTituloHabilitantePv.XID_PV_CAT_PREVALI_TIPO_ADJ,
                        TIPO_ADJUNTO_ESP: itemDataPrevalidacionTituloHabilitantePv.TIPO_ADJUNTO_ESP,
                        NOMBRE_REFERENCIAL: itemDataPrevalidacionTituloHabilitantePv.o_GEND_PV_PREVALIDAR_FILE.NOMBRE_REFERENCIAL,
                        NOMBRE_FILE: itemDataPrevalidacionTituloHabilitantePv.o_GEND_PV_PREVALIDAR_FILE.NOMBRE_FILE,
                        RUTA_FILE: itemDataPrevalidacionTituloHabilitantePv.o_GEND_PV_PREVALIDAR_FILE.RUTA_FILE,
                    },
                    FLG_DERIVADO: itemDataPrevalidacionTituloHabilitantePv.FLG_DERIVADO,
                    FLG_REVISADO_DGAC: itemDataPrevalidacionTituloHabilitantePv.FLG_REVISADO_DGAC,
                    FLG_ESTADO: itemDataPrevalidacionTituloHabilitantePv.FLG_ESTADO,
                };
                var o_BEPrevalidacionPV = {
                    o_GENM_PV_PREVALIDAR_TIT_HAB: o_GENM_PV_PREVALIDAR_TIT_HAB,
                    XID_PERSONA_JURIDICA: itemDataPrevalidacionTituloHabilitantePv.XID_PERSONA_JURIDICA, 
                    NOMBRE_RAZON_SOCIAL: itemDataPrevalidacionTituloHabilitantePv.NOMBRE_RAZON_SOCIAL,
                    XID_USUARIO_SOLICITANTE: itemDataPrevalidacionTituloHabilitantePv.XID_USUARIO_SOLICITANTE,
                    USUARIO_SOLICITANTE: itemDataPrevalidacionTituloHabilitantePv.USUARIO_SOLICITANTE,
                    PAIS_EMISION: itemDataPrevalidacionTituloHabilitantePv.PAIS_EMISION,
                    CATEGORIA: 'TITULO HABILITANTE'
                };

                var url = '/PrevalidacionPV/DerivarPrevalidacionPv';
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
                bootbox.alert("El registro que intenta derivar ya ha sido previamente derivado.");
            }
        }
        else {
            bootbox.alert("Seleccione un registro de la tabla");
        }
    });

    $("#gridPrevalidacionEspecificacionOperacionPv").on("click", ".k-grid-DerivarPrevalidacionPv", function (e) {
        e.preventDefault();
        var dataDetallePrevalidacionEspecificacionOperacionPv = $("#gridPrevalidacionEspecificacionOperacionPv").data("kendoGrid");
        var itemDataPrevalidacionEspecificacionOperacionPv = dataDetallePrevalidacionEspecificacionOperacionPv.dataItem($(e.currentTarget).closest("tr"));

        if (itemDataPrevalidacionEspecificacionOperacionPv != undefined) {
            if (itemDataPrevalidacionEspecificacionOperacionPv.FLG_DERIVADO == false) {

                var o_GENM_PV_PREVALIDAR_OPSPECS = {
                    XID_PV_PREVALIDAR_OPSPECS: itemDataPrevalidacionEspecificacionOperacionPv.XID_PV_PREVALIDAR_OPSPECS,
                    XID_PV_PREVALIDAR_TIT_HAB: itemDataPrevalidacionEspecificacionOperacionPv.XID_PV_PREVALIDAR_TIT_HAB,
                    TIPO_ADJUNTO_ESP: itemDataPrevalidacionEspecificacionOperacionPv.TIPO_ADJUNTO_ESP,
                    TIPO_OPERACION: itemDataPrevalidacionEspecificacionOperacionPv.TIPO_OPERACION,
                    TIPO_AERONAVE: itemDataPrevalidacionEspecificacionOperacionPv.TIPO_AERONAVE,
                    MATRICULA: itemDataPrevalidacionEspecificacionOperacionPv.MATRICULA,
                    AREA_OPERACION: itemDataPrevalidacionEspecificacionOperacionPv.AREA_OPERACION,
                    FECHA_EMISION: itemDataPrevalidacionEspecificacionOperacionPv.FECHA_EMISION,
                    FECHA_VENCIMIENTO: itemDataPrevalidacionEspecificacionOperacionPv.FECHA_VENCIMIENTO,
                    ESTADO_PREVALIDACION_ESP: itemDataPrevalidacionEspecificacionOperacionPv.ESTADO_PREVALIDACION_ESP,
                    o_GEND_PV_PREVALIDAR_FILE: {
                        XID_PV_PREVALIDAR_FILE: itemDataPrevalidacionEspecificacionOperacionPv.XID_PV_PREVALIDAR_FILE,
                        XID_PV_CAT_PREVALI_TIPO_ADJ: itemDataPrevalidacionEspecificacionOperacionPv.XID_PV_CAT_PREVALI_TIPO_ADJ,
                        TIPO_ADJUNTO_ESP: itemDataPrevalidacionEspecificacionOperacionPv.TIPO_ADJUNTO_ESP,
                        NOMBRE_REFERENCIAL: itemDataPrevalidacionEspecificacionOperacionPv.o_GEND_PV_PREVALIDAR_FILE.NOMBRE_REFERENCIAL,
                        NOMBRE_FILE: itemDataPrevalidacionEspecificacionOperacionPv.o_GEND_PV_PREVALIDAR_FILE.NOMBRE_FILE,
                        RUTA_FILE: itemDataPrevalidacionEspecificacionOperacionPv.o_GEND_PV_PREVALIDAR_FILE.RUTA_FILE,
                    },
                    FLG_DERIVADO: itemDataPrevalidacionEspecificacionOperacionPv.FLG_DERIVADO,
                    FLG_REVISADO_DGAC: itemDataPrevalidacionEspecificacionOperacionPv.FLG_REVISADO_DGAC,
                    FLG_ESTADO: itemDataPrevalidacionEspecificacionOperacionPv.FLG_ESTADO,
                };
                var o_BEPrevalidacionPV = {
                    o_GENM_PV_PREVALIDAR_OPSPECS: o_GENM_PV_PREVALIDAR_OPSPECS,
                    XID_PERSONA_JURIDICA: itemDataPrevalidacionEspecificacionOperacionPv.XID_PERSONA_JURIDICA,
                    NOMBRE_RAZON_SOCIAL: itemDataPrevalidacionEspecificacionOperacionPv.NOMBRE_RAZON_SOCIAL,
                    XID_USUARIO_SOLICITANTE: itemDataPrevalidacionEspecificacionOperacionPv.XID_USUARIO_SOLICITANTE,
                    USUARIO_SOLICITANTE: itemDataPrevalidacionEspecificacionOperacionPv.USUARIO_SOLICITANTE,
                    PAIS_EMISION: itemDataPrevalidacionEspecificacionOperacionPv.PAIS_EMISION,
                    CATEGORIA: 'ESPECIFICACIONES DE OPERACION'
                };

                var url = '/PrevalidacionPV/DerivarPrevalidacionPv';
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
                bootbox.alert("El registro que intenta derivar ya ha sido previamente derivado.");
            }
        }
        else {
            bootbox.alert("Seleccione un registro de la tabla");
        }
    });

    $("#gridPrevalidacionAeronavePv").on("click", ".k-grid-DerivarPrevalidacionPv", function (e) {
        e.preventDefault();
        var dataDetallePrevalidacionAeronavePv = $("#gridPrevalidacionAeronavePv").data("kendoGrid");
        var itemDataPrevalidacionAeronavePv = dataDetallePrevalidacionAeronavePv.dataItem($(e.currentTarget).closest("tr"));

        if (itemDataPrevalidacionAeronavePv != undefined) {
            if (itemDataPrevalidacionAeronavePv.FLG_DERIVADO == false) {

                var o_GENM_PV_PREVALIDAR_AERONAVE = {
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
                var o_BEPrevalidacionPV = {
                    o_GENM_PV_PREVALIDAR_AERONAVE: o_GENM_PV_PREVALIDAR_AERONAVE,
                    XID_PERSONA_JURIDICA: itemDataPrevalidacionAeronavePv.XID_PERSONA_JURIDICA,
                    NOMBRE_RAZON_SOCIAL: itemDataPrevalidacionAeronavePv.NOMBRE_RAZON_SOCIAL,
                    XID_USUARIO_SOLICITANTE: itemDataPrevalidacionAeronavePv.XID_USUARIO_SOLICITANTE,
                    USUARIO_SOLICITANTE: itemDataPrevalidacionAeronavePv.USUARIO_SOLICITANTE,
                    PAIS_EMISION: itemDataPrevalidacionAeronavePv.PAIS_EMISION, //SERIA BUENO PONER EL PAIS DE EMISION DE LA MATRICULA?
                    CATEGORIA: 'INFORMACION DE LA FLOTA DE AERONAVES'
                };

                var url = '/PrevalidacionPV/DerivarPrevalidacionPv';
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
                bootbox.alert("El registro que intenta derivar ya ha sido previamente derivado.");
            }
        }
        else {
            bootbox.alert("Seleccione un registro de la tabla");
        }
    });

    $("#gridPrevalidacionTripulantePv").on("click", ".k-grid-DerivarPrevalidacionPv", function (e) {
        e.preventDefault();
        var dataDetallePrevalidacionTripulantePv = $("#gridPrevalidacionTripulantePv").data("kendoGrid");
        var itemDataPrevalidacionTripulantePv = dataDetallePrevalidacionTripulantePv.dataItem($(e.currentTarget).closest("tr"));

        if (itemDataPrevalidacionTripulantePv != undefined) {
            if (itemDataPrevalidacionTripulantePv.FLG_DERIVADO == false) {

                var o_GENM_PV_PREVALIDAR_TRIPU = {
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
                var o_BEPrevalidacionPV = {
                    o_GENM_PV_PREVALIDAR_TRIPU: o_GENM_PV_PREVALIDAR_TRIPU,
                    XID_PERSONA_JURIDICA: itemDataPrevalidacionTripulantePv.XID_PERSONA_JURIDICA,
                    NOMBRE_RAZON_SOCIAL: itemDataPrevalidacionTripulantePv.NOMBRE_RAZON_SOCIAL,
                    XID_USUARIO_SOLICITANTE: itemDataPrevalidacionTripulantePv.XID_USUARIO_SOLICITANTE,
                    USUARIO_SOLICITANTE: itemDataPrevalidacionTripulantePv.USUARIO_SOLICITANTE,
                    PAIS_EMISION: itemDataPrevalidacionTripulantePv.PAIS_EMISION,
                    CATEGORIA: 'PERSONAL AERONAUTICO'
                };

                var url = '/PrevalidacionPV/DerivarPrevalidacionPv';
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
                bootbox.alert("El registro que intenta derivar ya ha sido previamente derivado.");
            }
        }
        else {
            bootbox.alert("Seleccione un registro de la tabla");
        }
    });

    $("#gridPrevalidacionTituloHabilitantePv").on("click", ".k-grid-DetalleTituloHabilitantePv", function (e) {
        e.preventDefault();
        var dataDetallePrevalidacionTituloHabilitantePv = $("#gridPrevalidacionTituloHabilitantePv").data("kendoGrid");
        var itemDataPrevalidacionTituloHabilitantePv = dataDetallePrevalidacionTituloHabilitantePv.dataItem($(e.currentTarget).closest("tr"));

        if (itemDataPrevalidacionTituloHabilitantePv != undefined) {
            var o_GENM_PV_PREVALIDAR_TIT_HAB = {
                XID_PV_PREVALIDAR_TIT_HAB: itemDataPrevalidacionTituloHabilitantePv.XID_PV_PREVALIDAR_TIT_HAB,
                TIPO_ADJUNTO_ESP: itemDataPrevalidacionTituloHabilitantePv.TIPO_ADJUNTO_ESP,
                CORRELATIVO: itemDataPrevalidacionTituloHabilitantePv.CORRELATIVO,
                FECHA_EMISION: itemDataPrevalidacionTituloHabilitantePv.FECHA_EMISION,
                FECHA_VENCIMIENTO: itemDataPrevalidacionTituloHabilitantePv.FECHA_VENCIMIENTO,
                ESTADO_PREVALIDACION_ESP: itemDataPrevalidacionTituloHabilitantePv.ESTADO_PREVALIDACION_ESP,
                o_GEND_PV_PREVALIDAR_FILE: {
                    XID_PV_PREVALIDAR_FILE: itemDataPrevalidacionTituloHabilitantePv.XID_PV_PREVALIDAR_FILE,
                    XID_PV_CAT_PREVALI_TIPO_ADJ: itemDataPrevalidacionTituloHabilitantePv.XID_PV_CAT_PREVALI_TIPO_ADJ,
                    TIPO_ADJUNTO_ESP: itemDataPrevalidacionTituloHabilitantePv.TIPO_ADJUNTO_ESP,
                    NOMBRE_REFERENCIAL: itemDataPrevalidacionTituloHabilitantePv.o_GEND_PV_PREVALIDAR_FILE.NOMBRE_REFERENCIAL,
                    NOMBRE_FILE: itemDataPrevalidacionTituloHabilitantePv.o_GEND_PV_PREVALIDAR_FILE.NOMBRE_FILE,
                    RUTA_FILE: itemDataPrevalidacionTituloHabilitantePv.o_GEND_PV_PREVALIDAR_FILE.RUTA_FILE,
                },
                FLG_DERIVADO: itemDataPrevalidacionTituloHabilitantePv.FLG_DERIVADO,
                FLG_REVISADO_DGAC: itemDataPrevalidacionTituloHabilitantePv.FLG_REVISADO_DGAC,
                FLG_ESTADO: itemDataPrevalidacionTituloHabilitantePv.FLG_ESTADO,
            };
            var o_BEPrevalidacionPV = {
                o_GENM_PV_PREVALIDAR_TIT_HAB: o_GENM_PV_PREVALIDAR_TIT_HAB,
                XID_PERSONA_JURIDICA: itemDataPrevalidacionTituloHabilitantePv.XID_PERSONA_JURIDICA,
                NOMBRE_RAZON_SOCIAL: itemDataPrevalidacionTituloHabilitantePv.NOMBRE_RAZON_SOCIAL,
                XID_USUARIO_SOLICITANTE: itemDataPrevalidacionTituloHabilitantePv.XID_USUARIO_SOLICITANTE,
                USUARIO_SOLICITANTE: itemDataPrevalidacionTituloHabilitantePv.USUARIO_SOLICITANTE,
                PAIS_EMISION: itemDataPrevalidacionTituloHabilitantePv.PAIS_EMISION,
                CATEGORIA: 'TITULO HABILITANTE',
                FLG_HISTORICO: false
            };

            var url = '/PrevalidacionPV/DetallePrevalidacionPv';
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

    $("#gridPrevalidacionEspecificacionOperacionPv").on("click", ".k-grid-DetalleEspecificacionOperacionPv", function (e) {
        e.preventDefault();
        var dataDetallePrevalidacionEspecificacionOperacionPv = $("#gridPrevalidacionEspecificacionOperacionPv").data("kendoGrid");
        var itemDataPrevalidacionEspecificacionOperacionPv = dataDetallePrevalidacionEspecificacionOperacionPv.dataItem($(e.currentTarget).closest("tr"));

        if (itemDataPrevalidacionEspecificacionOperacionPv != undefined) {
            var o_GENM_PV_PREVALIDAR_OPSPECS = {
                XID_PV_PREVALIDAR_OPSPECS: itemDataPrevalidacionEspecificacionOperacionPv.XID_PV_PREVALIDAR_OPSPECS,
                XID_PV_PREVALIDAR_TIT_HAB: itemDataPrevalidacionEspecificacionOperacionPv.XID_PV_PREVALIDAR_TIT_HAB,
                TIPO_ADJUNTO_ESP: itemDataPrevalidacionEspecificacionOperacionPv.TIPO_ADJUNTO_ESP,
                TIPO_OPERACION: itemDataPrevalidacionEspecificacionOperacionPv.TIPO_OPERACION,
                TIPO_AERONAVE: itemDataPrevalidacionEspecificacionOperacionPv.TIPO_AERONAVE,
                MATRICULA: itemDataPrevalidacionEspecificacionOperacionPv.MATRICULA,
                AREA_OPERACION: itemDataPrevalidacionEspecificacionOperacionPv.AREA_OPERACION,
                FECHA_EMISION: itemDataPrevalidacionEspecificacionOperacionPv.FECHA_EMISION,
                FECHA_VENCIMIENTO: itemDataPrevalidacionEspecificacionOperacionPv.FECHA_VENCIMIENTO,
                ESTADO_PREVALIDACION_ESP: itemDataPrevalidacionEspecificacionOperacionPv.ESTADO_PREVALIDACION_ESP,
                o_GEND_PV_PREVALIDAR_FILE: {
                    XID_PV_PREVALIDAR_FILE: itemDataPrevalidacionEspecificacionOperacionPv.XID_PV_PREVALIDAR_FILE,
                    XID_PV_CAT_PREVALI_TIPO_ADJ: itemDataPrevalidacionEspecificacionOperacionPv.XID_PV_CAT_PREVALI_TIPO_ADJ,
                    TIPO_ADJUNTO_ESP: itemDataPrevalidacionEspecificacionOperacionPv.TIPO_ADJUNTO_ESP,
                    NOMBRE_REFERENCIAL: itemDataPrevalidacionEspecificacionOperacionPv.o_GEND_PV_PREVALIDAR_FILE.NOMBRE_REFERENCIAL,
                    NOMBRE_FILE: itemDataPrevalidacionEspecificacionOperacionPv.o_GEND_PV_PREVALIDAR_FILE.NOMBRE_FILE,
                    RUTA_FILE: itemDataPrevalidacionEspecificacionOperacionPv.o_GEND_PV_PREVALIDAR_FILE.RUTA_FILE,
                },
                FLG_DERIVADO: itemDataPrevalidacionEspecificacionOperacionPv.FLG_DERIVADO,
                FLG_REVISADO_DGAC: itemDataPrevalidacionEspecificacionOperacionPv.FLG_REVISADO_DGAC,
                FLG_ESTADO: itemDataPrevalidacionEspecificacionOperacionPv.FLG_ESTADO,
            };
            var o_BEPrevalidacionPV = {
                o_GENM_PV_PREVALIDAR_OPSPECS: o_GENM_PV_PREVALIDAR_OPSPECS,
                XID_PERSONA_JURIDICA: itemDataPrevalidacionEspecificacionOperacionPv.XID_PERSONA_JURIDICA,
                NOMBRE_RAZON_SOCIAL: itemDataPrevalidacionEspecificacionOperacionPv.NOMBRE_RAZON_SOCIAL,
                XID_USUARIO_SOLICITANTE: itemDataPrevalidacionEspecificacionOperacionPv.XID_USUARIO_SOLICITANTE,
                USUARIO_SOLICITANTE: itemDataPrevalidacionEspecificacionOperacionPv.USUARIO_SOLICITANTE,
                PAIS_EMISION: itemDataPrevalidacionEspecificacionOperacionPv.PAIS_EMISION,
                CATEGORIA: 'ESPECIFICACIONES DE OPERACION',
                FLG_HISTORICO: false
            };

            var url = '/PrevalidacionPV/DetallePrevalidacionPv';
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

    $("#gridPrevalidacionAeronavePv").on("click", ".k-grid-DetalleAeronavePv", function (e) {
        e.preventDefault();
        var dataDetallePrevalidacionAeronavePv = $("#gridPrevalidacionAeronavePv").data("kendoGrid");
        var itemDataPrevalidacionAeronavePv = dataDetallePrevalidacionAeronavePv.dataItem($(e.currentTarget).closest("tr"));

        if (itemDataPrevalidacionAeronavePv != undefined) {
            var o_GENM_PV_PREVALIDAR_AERONAVE = {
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
            var o_BEPrevalidacionPV = {
                o_GENM_PV_PREVALIDAR_AERONAVE: o_GENM_PV_PREVALIDAR_AERONAVE,
                XID_PERSONA_JURIDICA: itemDataPrevalidacionAeronavePv.XID_PERSONA_JURIDICA,
                NOMBRE_RAZON_SOCIAL: itemDataPrevalidacionAeronavePv.NOMBRE_RAZON_SOCIAL,
                XID_USUARIO_SOLICITANTE: itemDataPrevalidacionAeronavePv.XID_USUARIO_SOLICITANTE,
                USUARIO_SOLICITANTE: itemDataPrevalidacionAeronavePv.USUARIO_SOLICITANTE,
                PAIS_EMISION: itemDataPrevalidacionAeronavePv.PAIS_EMISION, 
                CATEGORIA: 'INFORMACION DE LA FLOTA DE AERONAVES',
                FLG_HISTORICO: false
            };

            var url = '/PrevalidacionPV/DetallePrevalidacionPv';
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

    $("#gridPrevalidacionTripulantePv").on("click", ".k-grid-DetalleTripulantePv", function (e) {
        e.preventDefault();
        var dataDetallePrevalidacionTripulantePv = $("#gridPrevalidacionTripulantePv").data("kendoGrid");
        var itemDataPrevalidacionTripulantePv = dataDetallePrevalidacionTripulantePv.dataItem($(e.currentTarget).closest("tr"));

        if (itemDataPrevalidacionTripulantePv != undefined) {
            var o_GENM_PV_PREVALIDAR_TRIPU = {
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
            var o_BEPrevalidacionPV = {
                o_GENM_PV_PREVALIDAR_TRIPU: o_GENM_PV_PREVALIDAR_TRIPU,
                XID_PERSONA_JURIDICA: itemDataPrevalidacionTripulantePv.XID_PERSONA_JURIDICA,
                NOMBRE_RAZON_SOCIAL: itemDataPrevalidacionTripulantePv.NOMBRE_RAZON_SOCIAL,
                XID_USUARIO_SOLICITANTE: itemDataPrevalidacionTripulantePv.XID_USUARIO_SOLICITANTE,
                USUARIO_SOLICITANTE: itemDataPrevalidacionTripulantePv.USUARIO_SOLICITANTE,
                PAIS_EMISION: itemDataPrevalidacionTripulantePv.PAIS_EMISION,
                CATEGORIA: 'PERSONAL AERONAUTICO',
                FLG_HISTORICO: false
            };

            var url = '/PrevalidacionPV/DetallePrevalidacionPv';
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

    $("#gridPrevalidacionTituloHabilitantePv").on("click", ".k-grid-HistoricoTituloHabilitantePv", function (e) {
        e.preventDefault();
        var dataDetallePrevalidacionTituloHabilitantePv = $("#gridPrevalidacionTituloHabilitantePv").data("kendoGrid");
        var itemDataPrevalidacionTituloHabilitantePv = dataDetallePrevalidacionTituloHabilitantePv.dataItem($(e.currentTarget).closest("tr"));

        if (itemDataPrevalidacionTituloHabilitantePv != undefined) {
            var o_GENM_PV_PREVALIDAR_TIT_HAB = {
                XID_PV_PREVALIDAR_TIT_HAB: itemDataPrevalidacionTituloHabilitantePv.XID_PV_PREVALIDAR_TIT_HAB,
                TIPO_ADJUNTO_ESP: itemDataPrevalidacionTituloHabilitantePv.TIPO_ADJUNTO_ESP,
                CORRELATIVO: itemDataPrevalidacionTituloHabilitantePv.CORRELATIVO,
                FECHA_EMISION: itemDataPrevalidacionTituloHabilitantePv.FECHA_EMISION,
                FECHA_VENCIMIENTO: itemDataPrevalidacionTituloHabilitantePv.FECHA_VENCIMIENTO,
                ESTADO_PREVALIDACION_ESP: itemDataPrevalidacionTituloHabilitantePv.ESTADO_PREVALIDACION_ESP,
                o_GEND_PV_PREVALIDAR_FILE: {
                    XID_PV_PREVALIDAR_FILE: itemDataPrevalidacionTituloHabilitantePv.XID_PV_PREVALIDAR_FILE,
                    XID_PV_CAT_PREVALI_TIPO_ADJ: itemDataPrevalidacionTituloHabilitantePv.XID_PV_CAT_PREVALI_TIPO_ADJ,
                    TIPO_ADJUNTO_ESP: itemDataPrevalidacionTituloHabilitantePv.TIPO_ADJUNTO_ESP,
                    NOMBRE_REFERENCIAL: itemDataPrevalidacionTituloHabilitantePv.o_GEND_PV_PREVALIDAR_FILE.NOMBRE_REFERENCIAL,
                    NOMBRE_FILE: itemDataPrevalidacionTituloHabilitantePv.o_GEND_PV_PREVALIDAR_FILE.NOMBRE_FILE,
                    RUTA_FILE: itemDataPrevalidacionTituloHabilitantePv.o_GEND_PV_PREVALIDAR_FILE.RUTA_FILE,
                },
                FLG_DERIVADO: itemDataPrevalidacionTituloHabilitantePv.FLG_DERIVADO,
                FLG_REVISADO_DGAC: itemDataPrevalidacionTituloHabilitantePv.FLG_REVISADO_DGAC,
                FLG_ESTADO: itemDataPrevalidacionTituloHabilitantePv.FLG_ESTADO,
            };
            var o_BEPrevalidacionPV = {
                o_GENM_PV_PREVALIDAR_TIT_HAB: o_GENM_PV_PREVALIDAR_TIT_HAB,
                XID_PERSONA_JURIDICA: itemDataPrevalidacionTituloHabilitantePv.XID_PERSONA_JURIDICA,
                NOMBRE_RAZON_SOCIAL: itemDataPrevalidacionTituloHabilitantePv.NOMBRE_RAZON_SOCIAL,
                XID_USUARIO_SOLICITANTE: itemDataPrevalidacionTituloHabilitantePv.XID_USUARIO_SOLICITANTE,
                USUARIO_SOLICITANTE: itemDataPrevalidacionTituloHabilitantePv.USUARIO_SOLICITANTE,
                PAIS_EMISION: itemDataPrevalidacionTituloHabilitantePv.PAIS_EMISION,
                CATEGORIA: 'TITULO HABILITANTE',
                FLG_HISTORICO: true
            };

            var url = '/PrevalidacionPV/DetallePrevalidacionPv';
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

    $("#gridPrevalidacionEspecificacionOperacionPv").on("click", ".k-grid-HistoricoEspecificacionOperacionPv", function (e) {
        e.preventDefault();
        var dataDetallePrevalidacionEspecificacionOperacionPv = $("#gridPrevalidacionEspecificacionOperacionPv").data("kendoGrid");
        var itemDataPrevalidacionEspecificacionOperacionPv = dataDetallePrevalidacionEspecificacionOperacionPv.dataItem($(e.currentTarget).closest("tr"));

        if (itemDataPrevalidacionEspecificacionOperacionPv != undefined) {
            var o_GENM_PV_PREVALIDAR_OPSPECS = {
                XID_PV_PREVALIDAR_OPSPECS: itemDataPrevalidacionEspecificacionOperacionPv.XID_PV_PREVALIDAR_OPSPECS,
                XID_PV_PREVALIDAR_TIT_HAB: itemDataPrevalidacionEspecificacionOperacionPv.XID_PV_PREVALIDAR_TIT_HAB,
                TIPO_ADJUNTO_ESP: itemDataPrevalidacionEspecificacionOperacionPv.TIPO_ADJUNTO_ESP,
                TIPO_OPERACION: itemDataPrevalidacionEspecificacionOperacionPv.TIPO_OPERACION,
                TIPO_AERONAVE: itemDataPrevalidacionEspecificacionOperacionPv.TIPO_AERONAVE,
                MATRICULA: itemDataPrevalidacionEspecificacionOperacionPv.MATRICULA,
                AREA_OPERACION: itemDataPrevalidacionEspecificacionOperacionPv.AREA_OPERACION,
                FECHA_EMISION: itemDataPrevalidacionEspecificacionOperacionPv.FECHA_EMISION,
                FECHA_VENCIMIENTO: itemDataPrevalidacionEspecificacionOperacionPv.FECHA_VENCIMIENTO,
                ESTADO_PREVALIDACION_ESP: itemDataPrevalidacionEspecificacionOperacionPv.ESTADO_PREVALIDACION_ESP,
                o_GEND_PV_PREVALIDAR_FILE: {
                    XID_PV_PREVALIDAR_FILE: itemDataPrevalidacionEspecificacionOperacionPv.XID_PV_PREVALIDAR_FILE,
                    XID_PV_CAT_PREVALI_TIPO_ADJ: itemDataPrevalidacionEspecificacionOperacionPv.XID_PV_CAT_PREVALI_TIPO_ADJ,
                    TIPO_ADJUNTO_ESP: itemDataPrevalidacionEspecificacionOperacionPv.TIPO_ADJUNTO_ESP,
                    NOMBRE_REFERENCIAL: itemDataPrevalidacionEspecificacionOperacionPv.o_GEND_PV_PREVALIDAR_FILE.NOMBRE_REFERENCIAL,
                    NOMBRE_FILE: itemDataPrevalidacionEspecificacionOperacionPv.o_GEND_PV_PREVALIDAR_FILE.NOMBRE_FILE,
                    RUTA_FILE: itemDataPrevalidacionEspecificacionOperacionPv.o_GEND_PV_PREVALIDAR_FILE.RUTA_FILE,
                },
                FLG_DERIVADO: itemDataPrevalidacionEspecificacionOperacionPv.FLG_DERIVADO,
                FLG_REVISADO_DGAC: itemDataPrevalidacionEspecificacionOperacionPv.FLG_REVISADO_DGAC,
                FLG_ESTADO: itemDataPrevalidacionEspecificacionOperacionPv.FLG_ESTADO,
            };
            var o_BEPrevalidacionPV = {
                o_GENM_PV_PREVALIDAR_OPSPECS: o_GENM_PV_PREVALIDAR_OPSPECS,
                XID_PERSONA_JURIDICA: itemDataPrevalidacionEspecificacionOperacionPv.XID_PERSONA_JURIDICA,
                NOMBRE_RAZON_SOCIAL: itemDataPrevalidacionEspecificacionOperacionPv.NOMBRE_RAZON_SOCIAL,
                XID_USUARIO_SOLICITANTE: itemDataPrevalidacionEspecificacionOperacionPv.XID_USUARIO_SOLICITANTE,
                USUARIO_SOLICITANTE: itemDataPrevalidacionEspecificacionOperacionPv.USUARIO_SOLICITANTE,
                PAIS_EMISION: itemDataPrevalidacionEspecificacionOperacionPv.PAIS_EMISION,
                CATEGORIA: 'ESPECIFICACIONES DE OPERACION',
                FLG_HISTORICO: true
            };

            var url = '/PrevalidacionPV/DetallePrevalidacionPv';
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

    $("#gridPrevalidacionAeronavePv").on("click", ".k-grid-HistoricoAeronavePv", function (e) {
        e.preventDefault();
        var dataDetallePrevalidacionAeronavePv = $("#gridPrevalidacionAeronavePv").data("kendoGrid");
        var itemDataPrevalidacionAeronavePv = dataDetallePrevalidacionAeronavePv.dataItem($(e.currentTarget).closest("tr"));

        if (itemDataPrevalidacionAeronavePv != undefined) {
            var o_GENM_PV_PREVALIDAR_AERONAVE = {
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
            var o_BEPrevalidacionPV = {
                o_GENM_PV_PREVALIDAR_AERONAVE: o_GENM_PV_PREVALIDAR_AERONAVE,
                XID_PERSONA_JURIDICA: itemDataPrevalidacionAeronavePv.XID_PERSONA_JURIDICA,
                NOMBRE_RAZON_SOCIAL: itemDataPrevalidacionAeronavePv.NOMBRE_RAZON_SOCIAL,
                XID_USUARIO_SOLICITANTE: itemDataPrevalidacionAeronavePv.XID_USUARIO_SOLICITANTE,
                USUARIO_SOLICITANTE: itemDataPrevalidacionAeronavePv.USUARIO_SOLICITANTE,
                PAIS_EMISION: itemDataPrevalidacionAeronavePv.PAIS_EMISION,
                CATEGORIA: 'INFORMACION DE LA FLOTA DE AERONAVES',
                FLG_HISTORICO: true
            };

            var url = '/PrevalidacionPV/DetallePrevalidacionPv';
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

    $("#gridPrevalidacionTripulantePv").on("click", ".k-grid-HistoricoTripulantePv", function (e) {
        e.preventDefault();
        var dataDetallePrevalidacionTripulantePv = $("#gridPrevalidacionTripulantePv").data("kendoGrid");
        var itemDataPrevalidacionTripulantePv = dataDetallePrevalidacionTripulantePv.dataItem($(e.currentTarget).closest("tr"));

        if (itemDataPrevalidacionTripulantePv != undefined) {
            var o_GENM_PV_PREVALIDAR_TRIPU = {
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
            var o_BEPrevalidacionPV = {
                o_GENM_PV_PREVALIDAR_TRIPU: o_GENM_PV_PREVALIDAR_TRIPU,
                XID_PERSONA_JURIDICA: itemDataPrevalidacionTripulantePv.XID_PERSONA_JURIDICA,
                NOMBRE_RAZON_SOCIAL: itemDataPrevalidacionTripulantePv.NOMBRE_RAZON_SOCIAL,
                XID_USUARIO_SOLICITANTE: itemDataPrevalidacionTripulantePv.XID_USUARIO_SOLICITANTE,
                USUARIO_SOLICITANTE: itemDataPrevalidacionTripulantePv.USUARIO_SOLICITANTE,
                PAIS_EMISION: itemDataPrevalidacionTripulantePv.PAIS_EMISION,
                CATEGORIA: 'PERSONAL AERONAUTICO',
                FLG_HISTORICO: true
            };

            var url = '/PrevalidacionPV/DetallePrevalidacionPv';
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

    $("#gridPrevalidacionTituloHabilitantePv").on("click", ".k-grid-DocTituloHabilitantePv", function (e) {
        e.preventDefault();

        var grid = $("#gridPrevalidacionTituloHabilitantePv").data("kendoGrid");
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

    $("#gridPrevalidacionAeronavePv").on("click", ".k-grid-DocCertificadoMatriculaPv", function (e) {
        e.preventDefault();

        var grid = $("#gridPrevalidacionAeronavePv").data("kendoGrid");
        var oGenmPvPrevalidarAeronave = grid.dataItem($(e.currentTarget).closest("tr"));
        var strRuta = "/PrevalidacionPV/File_Aeronave?";
        strRuta += "FILE=" + oGenmPvPrevalidarAeronave.o_GEND_PV_PREVALIDAR_FILE_CERT_MATRICULA.NOMBRE_FILE;
        window.open(strRuta);
    });

    $("#gridPrevalidacionAeronavePv").on("click", ".k-grid-DocCertificadoAeronavegabilidadPv", function (e) {
        e.preventDefault();

        var grid = $("#gridPrevalidacionAeronavePv").data("kendoGrid");
        var oGenmPvPrevalidarAeronave = grid.dataItem($(e.currentTarget).closest("tr"));
        var strRuta = "/PrevalidacionPV/File_Aeronave?";
        strRuta += "FILE=" + oGenmPvPrevalidarAeronave.o_GEND_PV_PREVALIDAR_FILE_CERT_AERONAVEGABILIDAD.NOMBRE_FILE;
        window.open(strRuta);
    });

    $("#gridPrevalidacionAeronavePv").on("click", ".k-grid-DocSeguroAeronavePv", function (e) {
        e.preventDefault();

        var grid = $("#gridPrevalidacionAeronavePv").data("kendoGrid");
        var oGenmPvPrevalidarAeronave = grid.dataItem($(e.currentTarget).closest("tr"));
        var strRuta = "/PrevalidacionPV/File_Aeronave?";
        strRuta += "FILE=" + oGenmPvPrevalidarAeronave.o_GEND_PV_PREVALIDAR_FILE_SEGURO_AERONAVE.NOMBRE_FILE;
        window.open(strRuta);
    });

    $("#gridPrevalidacionTripulantePv").on("click", ".k-grid-DocLicenciaPv", function (e) {
        e.preventDefault();

        var grid = $("#gridPrevalidacionTripulantePv").data("kendoGrid");
        var oGenmPvPrevalidarTripulacion = grid.dataItem($(e.currentTarget).closest("tr"));
        var strRuta = "/PrevalidacionPV/File_Personal_Aeronautico?";
        strRuta += "FILE=" + oGenmPvPrevalidarTripulacion.o_GEND_PV_PREVALIDAR_FILE_LICENCIA.NOMBRE_FILE;
        window.open(strRuta);
    });

    $("#gridPrevalidacionTripulantePv").on("click", ".k-grid-DocAptoMedicoPv", function (e) {
        e.preventDefault();

        var grid = $("#gridPrevalidacionTripulantePv").data("kendoGrid");
        var oGenmPvPrevalidarTripulacion = grid.dataItem($(e.currentTarget).closest("tr"));
        var strRuta = "/PrevalidacionPV/File_Personal_Aeronautico?";
        strRuta += "FILE=" + oGenmPvPrevalidarTripulacion.o_GEND_PV_PREVALIDAR_FILE_APTO_MEDICO.NOMBRE_FILE;
        window.open(strRuta);
    });

    $("#gridPrevalidacionTripulantePv").on("click", ".k-grid-DocCompetenciaLinguisticaPv", function (e) {
        e.preventDefault();

        var grid = $("#gridPrevalidacionTripulantePv").data("kendoGrid");
        var oGenmPvPrevalidarTripulacion = grid.dataItem($(e.currentTarget).closest("tr"));
        var strRuta = "/PrevalidacionPV/File_Personal_Aeronautico?";
        strRuta += "FILE=" + oGenmPvPrevalidarTripulacion.o_GEND_PV_PREVALIDAR_FILE_COMPETENCIA_LINGUISTICA.NOMBRE_FILE;
        window.open(strRuta);
    });   

    //ESTA PARTE COMETARIADA CREO QUE ESTA POR ERRROR, DESCOMENTAR Y VERIFICAR EN LA COMPILACION
    //$("#gridPrevalidacionTripulantePv").on("click", ".k-grid-DocCompetenciaLinguisticaPv", function (e) {
    //    e.preventDefault();
    //    e.preventDefault();

    //    var grid = $("#gridPrevalidacionTituloHabilitantePv").data("kendoGrid");
    //    var oGenmPvPrevalidarTitHab = grid.dataItem($(e.currentTarget).closest("tr"));
    //    var strRuta = "/PrevalidacionPV/File_Titulo_Habilitante?";
    //    strRuta += "FILE=" + oGenmPvPrevalidarTitHab.o_GEND_PV_PREVALIDAR_FILE.NOMBRE_FILE;
    //    window.open(strRuta);



    //    $("#addNewPrevalidacionTituloHabilitantePv").click(function () {
    //        var url = $(this).attr('data-url');
    //        var divModal = $(this).attr('data-div');
    //        var divContenedor = $(this).attr('data-contenedor');
    //        var seccionModal = ".seccionModal";
    //        var seccionContenedor = ".contenedor";

    //        if (divModal) {
    //            seccionModal = "#" + divModal;
    //        }
    //        if (divContenedor) {
    //            seccionContenedor = "#" + divContenedor;
    //        }
    //        $.ajax({
    //            url: url,
    //            beforeSend: function () {
    //                bloquoteObject();
    //            },
    //            success: function (data) {
    //                desbloqObject();
    //                $(seccionModal).html(data);
    //                $(seccionContenedor).modal('show');
    //            }
    //        });
    //    });
    //});
});    

function cargarGridPrevalidacionTituloHabilitantePv() {
    $("#gridPrevalidacionTituloHabilitantePv").html('');

    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                type: "POST",
                url: "/PrevalidacionPV/ListaPrevalidacionTituloHabilitantePv",
                contentType: "application/json",
                dataType: 'json'
            },
            parameterMap: function (options, operation) {
                return JSON.stringify({
                    objDescripcion: $('#descripcionTitHab').val(),
                    xidPersonaJuridica: $('#XID_PERSONA_JURIDICA').val(),
                    xidUsuario: $('#XID_USUARIO').val(),
                    flgPerfilPrevalidacionAdmin: $('#FLG_PERFIL_PREVALIDACION_ADMIN').val(),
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
                    XID_PV_PREVALIDAR_FILE: { type: "string" },
                    o_GEND_PV_PREVALIDAR_FILE: {
                        NOMBRE_REFERENCIAL: { type: "string" },
                        NOMBRE_FILE: { type: "string" },
                        RUTA_FILE: { type: "string" },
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

    var campoTipoAdjunto = "TIPO_ADJUNTO_ESP";
    var textoTipoAdjunto = "TIPO DE ADJUNTO"; 
    var textoCorrelativo = "CORRELATIVO";
    var textoEmision = "EMISION";
    var textoVencimiento = "VENCIMIENTO";
    var campoEstado = "ESTADO_PREVALIDACION_ESP";
    var textoEstado = "ESTADO";
    var textoDocumento = "DOCUMENTO";
    var textoVerCertificacion = "Ver Certificación";
    var textoAcciones = "ACCIONES";
    var textoVerDetalle = "Ver Detalle";
    var textoVerHistorico = "Ver Histórico";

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
        textoAcciones = "ACTIONS";
        textoVerDetalle = "View Detail";
        textoVerHistorico = "View History";
    }  

    var noVisible = true;

    if ($('#FLG_PERFIL_PREVALIDACION_ADMIN').val() == "True") {
        noVisible = false;
    }

    var grid = $("#gridPrevalidacionTituloHabilitantePv").kendoGrid({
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
                                <a class='btn btn-default btn-xs k-grid-DocTituloHabilitantePv' data-toggle='tooltip' data-placement='bottom' title='${textoVerCertificacion}'><i class='fa fa-file-pdf-o fa-2x'></i></a>
                          </div>`,
                width: 110
            }, {
                title: "<div align=center>" + textoAcciones + "</div>",
                template: ` <div align=center>
                                <a class='btn btn-default btn-xs k-grid-DetalleTituloHabilitantePv' data-toggle='tooltip' data-placement='bottom' title='${textoVerDetalle}'><i class='fa fa-file-text-o fa-2x'></i></a>
                                <a class='btn btn-default btn-xs k-grid-HistoricoTituloHabilitantePv' data-toggle='tooltip' data-placement='bottom' title='${textoVerHistorico}'><i class='fa fa-history fa-2x'></i></a>
                                #if (${!noVisible}) {#
                                    <a class='btn btn-default btn-xs k-grid-DerivarPrevalidacionPv' data-toggle='tooltip' data-placement='bottom' title='Derivar'><i class='fa fa-share fa-2x'></i></a>
                                #} #
                            </div>`,
                width: 145
            }]
    }).data("kendoGrid");
}

function cargarGridPrevalidacionEspecificacionOperacionPv() {
    $("#gridPrevalidacionEspecificacionOperacionPv").html('');

    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                type: "POST",
                url: "/PrevalidacionPV/ListaPrevalidacionEspecificacionOperacionPv",
                contentType: "application/json",
                dataType: 'json'
            },
            parameterMap: function (options, operation) {
                return JSON.stringify({
                    objDescripcion: $('#descripcionOpSpecs').val(),
                    xidPersonaJuridica: $('#XID_PERSONA_JURIDICA').val(),
                    xidUsuario: $('#XID_USUARIO').val(),
                    flgPerfilPrevalidacionAdmin: $('#FLG_PERFIL_PREVALIDACION_ADMIN').val(),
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
                    XID_PV_PREVALIDAR_FILE: { type: "string" },
                    o_GEND_PV_PREVALIDAR_FILE: {
                        NOMBRE_REFERENCIAL: { type: "string" },
                        NOMBRE_FILE: { type: "string" },
                        RUTA_FILE: { type: "string" },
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
    var textoAcciones = "ACCIONES";
    var textoVerDetalle = "Ver Detalle";
    var textoVerHistorico = "Ver Histórico";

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
        textoAcciones = "ACTIONS";
        textoVerDetalle = "View Detail";
        textoVerHistorico = "View History";
    }  

    var noVisible = true;

    if ($('#FLG_PERFIL_PREVALIDACION_ADMIN').val() == "True") {
        noVisible = false;
    }

    var grid = $("#gridPrevalidacionEspecificacionOperacionPv").kendoGrid({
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
                width: 150
            }, {
                field: "TIPO_AERONAVE",
                title: textoTipoAeronave,
                width: 150
            }, {
                field: "MATRICULA",
                title: textoMatricula,
                width: 250
            }, {
                field: "AREA_OPERACION",
                title: textoAreaOperacion,
                width: 300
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
                                <a class='btn btn-default btn-xs k-grid-DocEspecificacionOperacionPv' data-toggle='tooltip' data-placement='bottom' title='${textoVerOpSpecs}'><i class='fa fa-file-pdf-o fa-2x'></i></a>
                          </div>`,
                width: 110
            }, {
                title: "<div align=center>" + textoAcciones + "</div>",
                template: ` <div align=center>
                                <a class='btn btn-default btn-xs k-grid-DetalleEspecificacionOperacionPv' data-toggle='tooltip' data-placement='bottom' title='${textoVerDetalle}'><i class='fa fa-file-text-o fa-2x'></i></a>
                                <a class='btn btn-default btn-xs k-grid-HistoricoEspecificacionOperacionPv' data-toggle='tooltip' data-placement='bottom' title='${textoVerHistorico}'><i class='fa fa-history fa-2x'></i></a>
                                #if (${!noVisible}) {#
                                    <a class='btn btn-default btn-xs k-grid-DerivarPrevalidacionPv' data-toggle='tooltip' data-placement='bottom' title='Derivar'><i class='fa fa-share fa-2x'></i></a>
                                #} #
                            </div>`,
                width: 145
            }]
    }).data("kendoGrid");
}

function cargarGridPrevalidacionAeronavePv() {
    $("#gridPrevalidacionAeronavePv").html('');

    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                type: "POST",
                url: "/PrevalidacionPV/ListaPrevalidacionAeronavePv",
                contentType: "application/json",
                dataType: 'json'
            },
            parameterMap: function (options, operation) {
                return JSON.stringify({
                    objDescripcion: $('#descripcionAeronave').val(),
                    xidPersonaJuridica: $('#XID_PERSONA_JURIDICA').val(),
                    xidUsuario: $('#XID_USUARIO').val(),
                    flgPerfilPrevalidacionAdmin: $('#FLG_PERFIL_PREVALIDACION_ADMIN').val(),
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
                    o_GEND_PV_PREVALIDAR_FILE_CERT_MATRICULA: {
                        XID_PV_PREVALIDAR_FILE: { type: "string" },
                        XID_PV_CAT_PREVALI_TIPO_ADJ: { type: "string" },
                        TIPO_ADJUNTO_ESP: { type: "string" },
                        NOMBRE_REFERENCIAL: { type: "string" },
                        NOMBRE_FILE: { type: "string" },
                        RUTA_FILE: { type: "string" },
                    },
                    o_GEND_PV_PREVALIDAR_FILE_CERT_AERONAVEGABILIDAD: {
                        XID_PV_PREVALIDAR_FILE: { type: "string" },
                        XID_PV_CAT_PREVALI_TIPO_ADJ: { type: "string" },
                        TIPO_ADJUNTO_ESP: { type: "string" },
                        NOMBRE_REFERENCIAL: { type: "string" },
                        NOMBRE_FILE: { type: "string" },
                        RUTA_FILE: { type: "string" },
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
    var textoDocumento = "DOCUMENTOS";
    var textoVerCertMatricula = "Ver Certificado de Matrícula";
    var textoVerCertAeronavegabilidad = "Ver Certificado de Aeronavegabilidad";
    var textoVerSeguroAeronave = "Ver Seguro de la Aeronave";
    var textoAcciones = "ACCIONES";
    var textoVerDetalle = "Ver Detalle";
    var textoVerHistorico = "Ver Histórico";

    if ($('#FLG_INGLES').val() == "True") {
        textoFabricante = "MANUFACTURER";
        textoModelo = "MODEL";
        textoMatricula = "REGISTRATION NUMBER";
        textoPesoVacio = "EMPTY WEIGHT";
        textoVencimiento = "EXPIRATION";
        campoEstado = "ESTADO_PREVALIDACION_ENG";
        textoEstado = "STATUS";
        textoDocumento = "DOCUMENTS";
        textoVerCertMatricula = "View Registration Certificate";
        textoVerCertAeronavegabilidad = "View Certificate of Airworthiness";
        textoVerSeguroAeronave = "View Aircraft Insurance";
        textoAcciones = "ACTIONS";
        textoVerDetalle = "View Detail";
        textoVerHistorico = "View History";
    }

    var noVisible = true;

    if ($('#FLG_PERFIL_PREVALIDACION_ADMIN').val() == "True") {
        noVisible = false;
    }

    var grid = $("#gridPrevalidacionAeronavePv").kendoGrid({
        dataSource: dataSource,
        scrollable: true,
        pageable: true,
        selectable: "multiple",
        columns: [
            {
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
                width: 330,
                hidden: noVisible
            }, {
                field: "FABRICANTE_PA",
                title: textoFabricante,
                width: 120
            }, {
                field: "MODELO_TIPO_AERONAVE_PA",
                title: textoModelo,
                width: 120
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
                title: "<div align=center>" + textoDocumento + "</div>",
                template: `# if (ESTADO_PREVALIDACION_ESP != "INFORMACION PENDIENTE" || ESTADO_PREVALIDACION_ENG != "PENDING INFORMATION" ) {#` +
                    "<a class='btn btn-default btn-xs k-grid-DocCertificadoMatriculaPv' data-toggle='tooltip' data-placement='bottom' title='" + textoVerCertMatricula + "'><i class='fa fa-file-pdf-o fa-2x'></i></a> " +
                    "<a class='btn btn-default btn-xs k-grid-DocCertificadoAeronavegabilidadPv' data-toggle='tooltip' data-placement='bottom' title='" + textoVerCertAeronavegabilidad + "'><i class='fa fa-file-pdf-o fa-2x'></i></a> " +
                    "<a class='btn btn-default btn-xs k-grid-DocSeguroAeronavePv' data-toggle='tooltip' data-placement='bottom' title='" + textoVerSeguroAeronave + "'><i class='fa fa-file-pdf-o fa-2x'></i></a> " +
                "#}#",
                width: 150
            }, {
                title: "<div align=center>" + textoAcciones + "</div>",
                template: ` <div align=center>
                                <a class='btn btn-default btn-xs k-grid-DetalleAeronavePv' data-toggle='tooltip' data-placement='bottom' title='${textoVerDetalle}'><i class='fa fa-file-text-o fa-2x'></i></a>
                                <a class='btn btn-default btn-xs k-grid-HistoricoAeronavePv' data-toggle='tooltip' data-placement='bottom' title='${textoVerHistorico}'><i class='fa fa-history fa-2x'></i></a>
                                #if (${!noVisible}) {#
                                    <a class='btn btn-default btn-xs k-grid-DerivarPrevalidacionPv' data-toggle='tooltip' data-placement='bottom' title='Derivar'><i class='fa fa-share fa-2x'></i></a>
                                #} #
                            </div>`,
                width: 145
            }]
    }).data("kendoGrid");
}

function cargarGridPrevalidacionTripulantePv() {
    $("#gridPrevalidacionTripulantePv").html('');

    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                type: "POST",
                url: "/PrevalidacionPV/ListaPrevalidacionTripulantePv",
                contentType: "application/json",
                dataType: 'json'
            },
            parameterMap: function (options, operation) {
                return JSON.stringify({
                    objDescripcionNombre: $('#descripcionNombre').val(),
                    objDescripcionApellidoPaterno: $('#descripcionApellidoPaterno').val(),
                    objDescripcionApellidoMaterno: $('#descripcionApellidoMaterno').val(),
                    xidPersonaJuridica: $('#XID_PERSONA_JURIDICA').val(),
                    xidUsuario: $('#XID_USUARIO').val(),
                    flgPerfilPrevalidacionAdmin: $('#FLG_PERFIL_PREVALIDACION_ADMIN').val(),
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
                    XID_PV_ESTADO_PREVALIDACION: { type: "string" },
                    ESTADO_PREVALIDACION_ESP: { type: "string" },
                    ESTADO_PREVALIDACION_ENG: { type: "string" },
                    o_GEND_PV_PREVALIDAR_FILE_LICENCIA: {
                        XID_PV_PREVALIDAR_FILE: { type: "string" },
                        XID_PV_CAT_PREVALI_TIPO_ADJ: { type: "string" },
                        TIPO_ADJUNTO_ESP: { type: "string" },
                        NOMBRE_REFERENCIAL: { type: "string" },
                        NOMBRE_FILE: { type: "string" },
                        RUTA_FILE: { type: "string" },
                    },
                    o_GEND_PV_PREVALIDAR_FILE_APTO_MEDICO: {
                        XID_PV_PREVALIDAR_FILE: { type: "string" },
                        XID_PV_CAT_PREVALI_TIPO_ADJ: { type: "string" },
                        TIPO_ADJUNTO_ESP: { type: "string" },
                        NOMBRE_REFERENCIAL: { type: "string" },
                        NOMBRE_FILE: { type: "string" },
                        RUTA_FILE: { type: "string" },
                    },
                    o_GEND_PV_PREVALIDAR_FILE_COMPETENCIA_LINGUISTICA: {
                        XID_PV_PREVALIDAR_FILE: { type: "string" },
                        XID_PV_CAT_PREVALI_TIPO_ADJ: { type: "string" },
                        TIPO_ADJUNTO_ESP: { type: "string" },
                        NOMBRE_REFERENCIAL: { type: "string" },
                        NOMBRE_FILE: { type: "string" },
                        RUTA_FILE: { type: "string" },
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

    var campoTipoLicencia = "TIPO_LICENCIA_ESP";
    var textoTipoLicencia = "TIPO DE LICENCIA";
    var textoNumeroLicencia = "NO. LICENCIA";
    var textoNombreCompleto = "NOMBRES Y APELLIDOS";
    var textoPaisEmision = "PAIS DE EMISION";
    var textoVencimiento = "VENCIMIENTO";
    var campoEstado = "ESTADO_PREVALIDACION_ESP";
    var textoEstado = "ESTADO";
    var textoDocumento = "DOCUMENTOS";
    var textoVerLicencia = "Ver Licencia";
    var textoVerAptoMedico = "Ver Apto Médico";
    var textoVerCompetenciaLinguistica = "Ver Competencia Lingüística";
    var textoAcciones = "ACCIONES";
    var textoVerDetalle = "Ver Detalle";
    var textoVerHistorico = "Ver Histórico";

    if ($('#FLG_INGLES').val() == "True") {
        campoTipoLicencia = "TIPO_LICENCIA_ENG";
        textoTipoLicencia = "LICENSE TYPE";
        textoNumeroLicencia = "LICENSE NUMBER";
        textoNombreCompleto = "FULL NAME";
        textoPaisEmision = "COUNTRY OF ISSUE";
        textoVencimiento = "EXPIRATION";
        campoEstado = "ESTADO_PREVALIDACION_ENG";
        textoEstado = "STATUS";
        textoDocumento = "DOCUMENTS";
        textoVerLicencia = "View License";
        textoVerAptoMedico = "View Medical Fit";
        textoVerCompetenciaLinguistica = "View Linguistic Competence";
        textoAcciones = "ACTIONS";
        textoVerDetalle = "View Detail";
        textoVerHistorico = "View History";
    } 

    var noVisible = true;

    if ($('#FLG_PERFIL_PREVALIDACION_ADMIN').val() == "True") {
        noVisible = false;
    }

    var grid = $("#gridPrevalidacionTripulantePv").kendoGrid({
        dataSource: dataSource,
        scrollable: true,
        pageable: true,
        selectable: "multiple",
        columns: [
            {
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
                template: "<a class='btn btn-default btn-xs k-grid-DocLicenciaPv' data-toggle='tooltip' data-placement='bottom' title='" + textoVerLicencia + "'><i class='fa fa-file-pdf-o fa-2x'></i></a> " +
                    "<a class='btn btn-default btn-xs k-grid-DocAptoMedicoPv' data-toggle='tooltip' data-placement='bottom' title=" + textoVerAptoMedico + "'><i class='fa fa-file-pdf-o fa-2x'></i></a> " +
                    "<a class='btn btn-default btn-xs k-grid-DocCompetenciaLinguisticaPv' data-toggle='tooltip' data-placement='bottom' title='" + textoVerCompetenciaLinguistica + "'><i class='fa fa-file-pdf-o fa-2x'></i></a> ",
                width: 150
            }, {
                title: "<div align=center>" + textoAcciones + "</div>",
                template: ` <div align=center>
                                <a class='btn btn-default btn-xs k-grid-DetalleTripulantePv' data-toggle='tooltip' data-placement='bottom' title='${textoVerDetalle}'><i class='fa fa-file-text-o fa-2x'></i></a>
                                <a class='btn btn-default btn-xs k-grid-HistoricoTripulantePv' data-toggle='tooltip' data-placement='bottom' title='${textoVerHistorico}'><i class='fa fa-history fa-2x'></i></a>
                                #if (${!noVisible}) {#
                                    <a class='btn btn-default btn-xs k-grid-DerivarPrevalidacionPv' data-toggle='tooltip' data-placement='bottom' title='Derivar'><i class='fa fa-share fa-2x'></i></a>
                                #} #
                            </div>`,
                width: 145
            }]
    }).data("kendoGrid");
}