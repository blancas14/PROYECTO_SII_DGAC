$(document).ready(function () {
    $(window).load(function () {

        cargarGridCertificacion();

        $("#BtnViewCertificaciones").click(function () {

            var dataDetalleCertififcacion = $("#gridCertificacion").data("kendoGrid");
            var itemDataCertificacion = dataDetalleCertififcacion.dataItem(dataDetalleCertififcacion.select());
            if (itemDataCertificacion != undefined) {
         
                var url = $(this).attr('data-url') + '&Id_Persona_juridica=' + $("#XPERSONAJURIDICA").val() + "&Certificacion=" + itemDataCertificacion.XCERTIFICACION;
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
                bootbox.alert("Seleccione un registro de la tabla");
            }

        });

        $("#BtnContactCertificaciones").click(function () {

            var dataDetalleCertififcacion = $("#gridCertificacion").data("kendoGrid");
            var itemDataCertificacion = dataDetalleCertififcacion.dataItem(dataDetalleCertififcacion.select());
            if (itemDataCertificacion != undefined) {

                var url = $(this).attr('data-url') + '&Id_Persona_juridica=' + $("#XPERSONAJURIDICA").val() + "&Certificacion=" + itemDataCertificacion.XCERTIFICACION;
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
                bootbox.alert("Seleccione un registro de la tabla");
            }

        });



    });

    //View RD
    $("#gridCertificacion").on("click", ".k-grid-RptDownloadRD", function (e) {
        e.preventDefault();
        var grid = $("#gridCertificacion").data("kendoGrid");
        var dataItem = grid.dataItem($(e.currentTarget).closest("tr"));

        if (dataItem != null) {
           
            var url = "/PersonaJuridicaCert/ViewRD";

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
                data: {
                    XCERTIFICACION: dataItem.XCERTIFICACION,
                    XID_RESOLUCION_CERTIF: dataItem.XID_RESOLUCION_CERTIF,
                },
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
            bootbox.alert("Debe Seleccionar un registro");
        }



    });

});


function cargarGridCertificacion() {

    $("#gridCertificacion").html('');

    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                type: "POST",
                url: "/PersonaJuridicaCert/ListarCertificacion",
                contentType: "application/json",
                dataType: 'json'
            },
            parameterMap: function (options, operation) {
                return JSON.stringify({
                    IDPERSONAJURIDICA: $('#XPERSONAJURIDICA').val(),
                    tipo_usuario: $('#XTIPO_USUARIO_').val()
                });
            }
        },
        schema: {
            data: "L_GENM_CERTIFICACION",
            total: "pageSize",
            type: 'json',
            model: {
                fields: {
                    XCERTIFICACION: { type: "string" },
                    XPERSONA_JURIDICA: { type: "string" },
                    TIPO_GIRO: { type: "string" },
                    TIPO_RAP: { type: "string" },
                    STR_FECHA_INICIAL: { type: "string" },
                    FASE: { type: "string" },
                    NRO_CERTIFICADO: { type: "string" },
                    STR_FECHA_CERTIFICADO: { type: "string" },
                    STR_FECHA_CADUCIDAD: { type: "string" },
                    TIPO_ESTADO_CERT: { type: "string" },
                    NOMBRE_BASE_PRINCIPAL: { type: "string" },
                    FLG_RESOLUCION: { type: "boolean" },
                    XID_RESOLUCION_CERTIF: { type: "string" },
                    FLG_ACTIVO_PO: { type: "boolean" },
                    FLG_ACTIVO_LC: { type: "boolean" },
                    FLG_ACTIVO_RCC: { type: "boolean" },
                    FLG_ACTIVO_AF: { type: "boolean" },
                    FLG_ACTIVO_EI: { type: "boolean" },
                    FLG_ACTIVO_EO: { type: "boolean" },
                    FLG_ACTIVO_EE: { type: "boolean" },
                    FLG_ACTIVO_AE: { type: "boolean" }
                }
            }
        },
        serverFiltering: true,
        serverSorting: true
    });

    var grid = $("#gridCertificacion").kendoGrid({

        dataSource: dataSource,
        scrollable: true,
        selectable: "single",
        pageable: false,
        columns: [
            {
                title: "<span title='CERTIFICADOS'>CERTIFICADOS</span>",
                template: "<div align=center> " +
                    "# if (FLG_RESOLUCION == true) {# <a class='btn btn-default btn-xs' data-toggle='tooltip' data-placement='top' title='VISUALIZAR CERTIFICACION' href='/PersonaJuridicaCert/_DownloadRD?XID_CERTIFICACION=" + "#=XCERTIFICACION#" + "' target='_blank' data-original-title='Descargar Documento' ><span class='fa fa-file-pdf-o fa-2x'></span></a># }# " +
                    "# if (FLG_ACTIVO_PO == true) {# <a class='btn btn-default btn-xs' data-toggle='tooltip' data-placement='top' title='VISUALIZAR PERMISOS DE OPERACION' href='/PersonaJuridicaCert/_DownloadPO?XID_CERTIFICACION=" + "#=XCERTIFICACION#" + "' target='_blank' data-original-title='Descargar Documento' ><span class='fa fa-file-pdf-o fa-2x'></span></a># }# " +
                    "# if (FLG_ACTIVO_LC == true) {# <a class='btn btn-default btn-xs' data-toggle='tooltip' data-placement='top' title='VISUALIZAR LISTA DE CAPACIDADES' href='/PersonaJuridicaCert/_DownloadLC?XID_CERTIFICACION=" + "#=XCERTIFICACION#" + "' target='_blank' data-original-title='Descargar Documento' ><span class='fa fa-file-pdf-o fa-2x'></span></a># }# " +
                    "# if (FLG_ACTIVO_AF == true) {# <a class='btn btn-default btn-xs' data-toggle='tooltip' data-placement='top' title='VISUALIZAR AUTORIZACION DE FUNCIONAMIENTO' href='/PersonaJuridicaCert/_DownloadAF?XID_CERTIFICACION=" + "#=XCERTIFICACION#" + "' target='_blank' data-original-title='Descargar Documento' ><span class='fa fa-file-pdf-o fa-2x'></span></a># }# " +
                    "# if (FLG_ACTIVO_EI == true) {# <a class='btn btn-default btn-xs' data-toggle='tooltip' data-placement='top' title='VISUALIZAR ESPECIFICACIONES DE INSTRUCCION' href='/PersonaJuridicaCert/_DownloadEI?XID_CERTIFICACION=" + "#=XCERTIFICACION#" + "' target='_blank' data-original-title='Descargar Documento' ><span class='fa fa-file-pdf-o fa-2x'></span></a># }# " +
                    "# if (FLG_ACTIVO_EO == true) {# <a class='btn btn-default btn-xs' data-toggle='tooltip' data-placement='top' title='VISUALIZAR ESPECIFICACIONES DE OPERACION' href='/PersonaJuridicaCert/_DownloadEO?XID_CERTIFICACION=" + "#=XCERTIFICACION#" + "' target='_blank' data-original-title='Descargar Documento' ><span class='fa fa-file-pdf-o fa-2x'></span></a># }# " +
                    "# if (FLG_ACTIVO_EE == true) {# <a class='btn btn-default btn-xs' data-toggle='tooltip' data-placement='top' title='VISUALIZAR ESPECIFICACIONES DE ENTRENAMIENTO' href='/PersonaJuridicaCert/_DownloadEE?XID_CERTIFICACION=" + "#=XCERTIFICACION#" + "' target='_blank' data-original-title='Descargar Documento' ><span class='fa fa-file-pdf-o fa-2x'></span></a># }# " +
                    "# if (FLG_ACTIVO_AE == true) {# <a class='btn btn-default btn-xs' data-toggle='tooltip' data-placement='top' title='VISUALIZAR AROBACION ESPECIFICA' href='/PersonaJuridicaCert/_DownloadAE?XID_CERTIFICACION=" + "#=XCERTIFICACION#" + "' target='_blank' data-original-title='Descargar Documento' ><span class='fa fa-file-pdf-o fa-2x'></span></a># }# " +
                    "# if (FLG_ACTIVO_RCC == true) {# <a class='btn btn-default btn-xs' data-toggle='tooltip' data-placement='top' title='VISUALIZAR REPORTE DE CIERRE DE CERTIFICACION' href='/PersonaJuridicaCert/_DownloadRCC?XID_CERTIFICACION=" + "#=XCERTIFICACION#" + "' target='_blank' data-original-title='Descargar Documento' ><span class='fa fa-file-pdf-o fa-2x'></span></a># }# " +
                          "</div>",
                width: 180
            }, {
                field: "XCERTIFICACION",
                title: "ID_CERTIFICACION",
                hidden: true
            }, {
                field: "XPERSONA_JURIDICA",
                title: "ID_PERSONA_JURIDICA",
                hidden: true
            }, {
                field: "TIPO_GIRO",
                title: "<div style='text-align:center;'><strong>GIRO</strong></div>",
                width: 450
            }, {
                field: "TIPO_RAP",
                title: "<div style='text-align:center;'><strong>RAP</strong></div>",
                width: 150
            }, {
                field: "STR_FECHA_INICIAL",
                title: "<div style='text-align:center;'><strong>FECHA<br>INICIAL</strong></div>",
                width: 120
            }, {
                field: "FASE",
                title: "<div style='text-align:center;'><strong>FASE</strong></div>",
                width: 70
            }, {
                field: "NRO_CERTIFICADO",
                title: "<div style='text-align:center;'><strong>Nro.<br>CERTIFICADO</strong></div>",
                width: 120
            }, {
                field: "STR_FECHA_CERTIFICADO",
                title: "<div style='text-align:center;'><strong>FECHA DE<br>CERTIFICADO</strong></div>",
                width: 120
            }, {
                field: "STR_FECHA_CADUCIDAD",
                title: "<div style='text-align:center;'><strong>FECHA DE<br>CADUCIDAD</strong></div>",
                width: 120
            }, ]
    }).data("kendoGrid");

    dataSource.fetch(function () {
        Muestra_Resumen();
    });

}

function Muestra_Resumen() {


    var Count_Row = $("#gridCertificacion").data("kendoGrid").dataSource.data().length
    var msms = 'Se encontraron ' + Count_Row + ' procesos de Certificación';
    $("#Lbl_Count").html(msms);

}