$(document).ready(function () {
    $(window).load(function () {

        $(".KendoDate").css("width", "100%").kendoDatePicker();

        CargaBandejaInicioCerti();

    });

    //EVENTO KEYPRESSED PARA LA BUSQUEDA DE PERSONAS JURIDICAS
    $('#filtro_Razon_Social').typeahead({
        source: function (query, process) {
            return $.getJSON(
                '/PersonaJuridicaCert/ListaPersonaJuridicaFase',
                { filtro: query, obj_OrdenFase: $("#ORDEN_FASE").val() },
                function (data) {
                    var dato = [];
                    $.each(data.l_Autocomplete, function (index, item) {
                        dato.push({
                            label: item.label,
                            value: item.value
                        });

                    });
                    return process(dato);

                });
        },
        displayText: function (item) { return item.label; },
        afterSelect: function (item) {
            CargaBandejaInicioCerti();
        }
    });


    $('#btnBuscarEmpresa').click(function () {
        CargaBandejaInicioCerti();
    });

    $("#btnRemoveProcess").click(function () {

        var url = $(this).attr('data-url');
        var dataDetalleBandejaInicio = $("#gridBandejaInicio").data("kendoGrid");
        var itemDataProcesoInicio = dataDetalleBandejaInicio.dataItem(dataDetalleBandejaInicio.select());
        if (itemDataProcesoInicio != undefined) {
            bootbox.confirm("¿Esta seguro en dar de baja el proceso de Certificación?", function (result) {
                if (result) {

                    $.ajax({
                        datatype: 'json',
                        contentType: "application/json",
                        url: url,
                        type: 'POST',
                        data: JSON.stringify({ Index: itemDataProcesoInicio.XID_PROCESO_CERTIFICACION }),
                        beforeSend: function () {
                            bloquoteObject();
                        },
                        success: function (data) {

                            console.log(data);
                            if (!data.rpta) {
                                errorAddModelo("divErrorProceso", "ulListaErrorProceso", data.errores);
                            } else {

                                CargaBandejaInicioCerti();
                            }

                            desbloqObject();

                        }
                    }).fail(function (jqxhr, textStatus, error) {
                        var err = textStatus + ', ' + error;
                        console.log("Request Failed: " + err);
                        desbloqObject();
                    });

                    /*
                    var url = $(this).attr('data-url') + '?Index=' + itemDataProcesoInicio.XID_PROCESO_CERTIFICACION;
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
                    */
                }


            });

        }
        else {
            bootbox.alert("Seleccione un registro de la tabla");
        }



    });

    $("#btnBuscarTramite").click(function () {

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


    $("#btnModifyTramite").click(function () {

        var dataDetalleProceso = $("#gridBandejaInicio").data("kendoGrid");
        var itemDataProceso = dataDetalleProceso.dataItem(dataDetalleProceso.select());
        if (itemDataProceso != undefined) {

            var url = $(this).attr('data-url') + '?Index=' + itemDataProceso.XID_PROCESO_CERTIFICACION;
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

    $("#btnVerHistorico").click(function () {

        var dataHistoricoReunion = $("#gridBandejaInicio").data("kendoGrid");
        var itemDataReuniones = dataHistoricoReunion.dataItem(dataHistoricoReunion.select());
        if (itemDataReuniones != undefined) {

            var url = $(this).attr('data-url') + "?xid_proceso=" + itemDataReuniones.XID_PROCESO_CERTIFICACION;
            console.log(url);

            $(location).attr("href", url);

        }
        else {
            bootbox.alert("Seleccione un registro de la tabla");
        }

    });


    $("#btnAsignaInspector").click(function () {

        var dataDetalleProceso = $("#gridBandejaInicio").data("kendoGrid");
        var itemDataProceso = dataDetalleProceso.dataItem(dataDetalleProceso.select());
        if (itemDataProceso != undefined) {

            var url = $(this).attr('data-url') + '?Index=' + itemDataProceso.XID_PROCESO_CERTIFICACION + '&xid_certif=' + itemDataProceso.XID_CETIFICACION;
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



    $('#filtro_Razon_Social').keypress(function (e) {
        if (e.keyCode == 13) {
            CargaBandejaInicioCerti();
        }
    });


});


function CargaBandejaInicioCerti() {

    $("#gridBandejaInicio").html('');

    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                type: "POST",
                url: "/PreSolicitud/ListarProcesoEmpresa",
                contentType: "application/json",
                dataType: 'json'
            },
            parameterMap: function (options, operation) {
                return JSON.stringify({ objOrdenFase: $('#ORDEN_FASE').val(), objRazonSocial: $('#filtro_Razon_Social').val(), page: options.page, pageSize: options.pageSize });
            }
        },
        schema: {
            data: "l_GEND_PROCESO_EMPRESA",
            total: "pageSize",
            type: 'json',
            model: {
                fields: {
                    XID_PROCESO_CERTIFICACION: { type: "string" },
                    XID_CETIFICACION: { type: "string" },
                    RAZON_SOCIAL: { type: "string" },
                    RUC: { type: "string" },
                    DESC_PROCESO: { type: "string" },
                    XFEC_INICIO_PROCESO: { type: "string" },
                    USUARIO_CREADOR: { type: "string" },
                    FLG_ESTADO: { type: "boolean" }
                }
            }
        },
        pageSize: 10,
        serverPaging: true,
        serverFiltering: true,
        serverSorting: true
    });

    var grid = $("#gridBandejaInicio").kendoGrid({

        dataSource: dataSource,
        scrollable: true,
        pageable: true,
        selectable: "simple",
        //height: 400,
        columns: [
            {
                field: "XID_PROCESO_CERTIFICACION",
                hidden: true
            }, {
                field: "XID_CETIFICACION",
                hidden: true
            }, {
                field: "RAZON_SOCIAL",
                title: "<div style='text-align:center;'><strong>RAZON SOCIAL</strong></div>"
            }, {
                field: "RUC",
                title: "<div style='text-align:center;'><strong>RUC</strong></div>",
                width: 120
            }, {
                field: "DESC_PROCESO",
                title: "<div style='text-align:center;'><strong>PROCESO DE CERTIFICACION</strong></div>"
            }, {
                field: "XFEC_INICIO_PROCESO",
                title: "<div style='text-align:center;'><strong>FECHA DE <br>INICIO</strong></div>",
                width: 100
            }, {
                field: "USUARIO_CREADOR",
                title: "<div style='text-align:center;'><strong>CREADOR DEL <br>REGISTRO</strong></div>",
                width: 120
            }, {
                field: "FLG_ESTADO",
                title: "<div style='text-align:center;'><strong>ACTIVO?</strong></div>",
                template: "# if (FLG_ESTADO == true) {# <input type='checkbox' checked='checked' disabled='disabled'/> # } else {# <input type='checkbox' disabled='disabled'/> #} #",
                width: 80
            }]
    }).data("kendoGrid");

}
