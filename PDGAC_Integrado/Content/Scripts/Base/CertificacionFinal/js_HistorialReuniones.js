$(document).ready(function () {

    CargaListadoReuniones();

    $("#btnAcept").click(function () {
        bootbox.confirm("¿Desea continuar con la FASE 2 del proceso de Certificacion?", function (result) {
            if (result) {
                $("#contenedor").modal('hide');
            }
        });
    });


    $("#btnaniquila").click(function () {
        bootbox.confirm("¿Rechazar el Proceso de Certificación?", function (result) {
            if (result) {
                $("#contenedor").modal('hide');
            }
        });
    });

    $("#btn_AceptaProceso").click(function () {

        var url = $(this).attr('data-url');
        var _Cant_Acti = $("#gridReuniones").data("kendoGrid").dataSource.data().length
        var msg_condicion = "";
        if (_Cant_Acti == 0)
            msg_condicion = "la presenta Fase de Certificacion presenta " + _Cant_Acti + " actividades realizadas.";

        var mensaje = msg_condicion + "Esta seguro de pasar a la Siguiente Fase ?";
        bootbox.confirm(mensaje, function (result) {
            if (result) {
                alert(url);

                $.ajax({
                    datatype: 'json',
                    contentType: "application/json",
                    url: url,
                    type: 'POST',
                    data: JSON.stringify({
                        xid_Proceso: $("#XID_PROCESO_CERTIFICACION").val()
                    }),
                    beforeSend: function () {
                        bloquoteObject();
                    },
                    success: function (data) {

                        console.log(data);
                        if (!data.rpta) {
                            errorAddModelo("divErrorProceso", "ulListaErrorProceso", data.errores);
                        } else {
                            $(location).attr("href", data.url);
                        }

                        desbloqObject();

                    }
                }).fail(function (jqxhr, textStatus, error) {
                    var err = textStatus + ', ' + error;
                    console.log("Request Failed: " + err);
                    desbloqObject();
                });


            }
        });


    });


    $("#btnNewActividad").click(function () {
        var url = $(this).attr('data-url') + '?XID_PROCESO_CERTIFICACION=' + $("#XID_PROCESO_CERTIFICACION").val();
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

    $("#btnUpdateActividad").click(function () {

        var dataDetalleReunion = $("#gridReuniones").data("kendoGrid");
        var itemDataReunion = dataDetalleReunion.dataItem(dataDetalleReunion.select());
        if (itemDataReunion != undefined) {
            var url = $(this).attr('data-url') + '?XID_PROCESO_CERTIFICACION=' + itemDataReunion.XID_PROCESO_CERTIFICACION + '&XID_CERTIF_REUNINES=' + itemDataReunion.XID_CERTIF_REUNINES;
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

    $("#btnAsignaInspector").click(function () {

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

    $("#btnViewDetaill").click(function () {

        var url = $(this).attr('data-url');
        var divModal = $(this).attr('data-div');
        var divContenedor = $(this).attr('data-contenedor');

        var seccionModal = ".seccionModalReporte";
        var seccionContenedor = ".contenedorReporte";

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


    $("#btnDesignaTrabajo").click(function () {

        var dataDetalleReunion = $("#gridReuniones").data("kendoGrid");
        var itemDataReunion = dataDetalleReunion.dataItem(dataDetalleReunion.select());
        if (itemDataReunion != undefined) {

            if (!itemDataReunion.FLG_DESIGNADO) {
                var url = $(this).attr('data-url') + '?Index=' + itemDataReunion.XID_CERTIF_REUNINES;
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
                bootbox.alert("El tramite ya fue designado");
            }

        }
        else {
            bootbox.alert("Seleccione un registro de la tabla");
        }



    });

    $("#btnAdjuntarDocumentos").click(function () {


        var dataDetalleReunion = $("#gridReuniones").data("kendoGrid");
        var itemDataReunion = dataDetalleReunion.dataItem(dataDetalleReunion.select());
        if (itemDataReunion != undefined) {

            //var url = $(this).attr('data-url') + '?xid_certif_reuniones=' + itemDataReunion.XID_CERTIF_REUNINES;
            var url = $(this).attr('data-url') + '?xid_certif_reuniones=' + itemDataReunion.XID_CERTIF_REUNINES + '&xid_proceso_certificacion=' + $("#XID_PROCESO_CERTIFICACION").val();
            var divModal = $(this).attr('data-div');
            var divContenedor = $(this).attr('data-contenedor');

            var seccionModal = ".seccionModal2";
            var seccionContenedor = ".contenedor2";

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



    $("#btn_EmitirCertificacion").click(function () {

       /* bootbox.confirm("Esta seguro de emitir certificado ?", function (result) {
            if (result) {
            */
                var url = $("#btn_EmitirCertificacion").attr('data-url');

                var divModal = $("#btn_EmitirCertificacion").attr('data-div');
                var divContenedor = $("#btn_EmitirCertificacion").attr('data-contenedor');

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
               /* 
            }
        });
        */
    });


    $("#btn_RptCierreCertificacion").click(function () {

        var url = $("#btn_RptCierreCertificacion").attr('data-url');

        var divModal = $("#btn_RptCierreCertificacion").attr('data-div');
        var divContenedor = $("#btn_RptCierreCertificacion").attr('data-contenedor');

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


    $("#btn_Adjuntar").click(function () {
        var url = $(this).attr('data-url') /*+ '?XID_CERTIFICACION=' + $("#XID_CERTIFICACION").val()*/;
        var divModal = $(this).attr('data-div');
        var divContenedor = $(this).attr('data-contenedor');

        var seccionModal = ".seccionModal2";
        var seccionContenedor = ".contenedor2";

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

});

function CargaListadoReuniones() {

    $("#gridReuniones").html('');

    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                type: "POST",
                url: "/PreSolicitud/ListarActividades",
                contentType: "application/json",
                dataType: 'json'
            },
            parameterMap: function (options, operation) {
                return JSON.stringify({ xId_Proceso: $("#XID_PROCESO_CERTIFICACION").val(), page: options.page, pageSize: options.pageSize });
            }
        },
        schema: {
            data: "l_GENM_CERTIF_REUNIONES",
            total: "pageSize",
            type: 'json',
            model: {
                fields: {
                    RNUM: { type: "string" },
                    XID_PROCESO_CERTIFICACION: { type: "string" },
                    XID_CERTIF_REUNINES: { type: "string" },
                    DOC_NUM_ORIGEN_STD: { type: "string" },
                    DOC_STD: { type: "string" },
                    FEC_INGRESO: { type: "string" },
                    ASUNTO_DOC_STD: { type: "string" },
                    XFECHA_DESIGNACION: { type: "string" },
                    FLG_RECEPCIONADO: { type: "boolean" },
                    LOGIN: { type: "string" },
                    FLG_DESIGNADO: { type: "boolean" },
                    DESC_ESTADO: { type: "string" }
                }
            }
        },
        pageSize: 10,
        serverPaging: true,
        serverFiltering: true,
        serverSorting: true
    });



    var grid = $("#gridReuniones").kendoGrid({

        dataSource: dataSource,
        scrollable: true,
        pageable: true,
        selectable: "simple",
        columns: [
            {
                field: "RNUM",
                title: "<div style='text-align:center;'><strong>N°</strong></div>",
                width: 35
            }, {
                field: "XID_PROCESO_CERTIFICACION",
                title: "XID_PROCESO_CERTIFICACION",
                hidden: true
            }, {
                field: "XID_CERTIF_REUNINES",
                title: "XID_CERTIF_REUNINES",
                hidden: true
            }, {
                field: "DOC_NUM_ORIGEN_STD",
                title: "<div style='text-align:center;'><strong>DOC. <br>SOLICITANTE</strong></div>",
                width: 100
            }, {
                field: "DOC_STD",
                title: "<div style='text-align:center;'><strong>STD</strong></div>",
                width: 100
            }, {
                field: "FEC_INGRESO",
                title: "<div style='text-align:center;'><strong>INGRESÓ</strong></div>",
                width: 100
            }, {
                field: "ASUNTO_DOC_STD",
                title: "<div style='text-align:center;'><strong>ASUNTO</strong></div>",
                width: 280
            }, {
                field: "XFECHA_DESIGNACION",
                title: "<div style='text-align:center;'><strong>DESIGNADO</strong></div>",
                width: 120
            }, {
                field: "FLG_RECEPCIONADO",
                title: "<div style='text-align:center;'><strong> RECEPCIONO <br>INSPECTOR? </strong></div>",
                template: "# if (FLG_RECEPCIONADO == '1') {# <input type='checkbox' checked='checked' disabled='disabled'/> # } else {# <input type='checkbox' disabled='disabled'/> #} #",
                width: 120
            }, {
                field: "LOGIN",
                title: "<div style='text-align:center;'><strong>DERIVADO A?</strong></div>",
                width: 120
            }, {
                field: "DESC_ESTADO",
                title: "<div style='text-align:center;'><strong>ESTADO</strong></div>",
                width: 100
            }, {
                field: "FLG_DESIGNADO",
                title: "FLG_DESIGNADO",
                hidden: true
            }, ]
    }).data("kendoGrid");
}

