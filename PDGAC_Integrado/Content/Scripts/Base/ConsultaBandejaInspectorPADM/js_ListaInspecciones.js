$(document).ready(function () {
    cargarGridListaInspecciones();

    $("#addNewAsigInspeccion").click(function () {

        
        var asignainspeccion = $('#txtAsiginspectores').val();
        var Contaregistro = $('#txtContaregistro').val();
        
        var url = $(this).attr('data-url') + '?XASIGNACION=' + asignainspeccion + '&CONTREGISTRO=' + Contaregistro;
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

    $("#verDatosInspeccion").click(function () {

        var dataDetalle = $("#gridListaInspecciones").data("kendoGrid");
        var itemData = dataDetalle.dataItem(dataDetalle.select());

        if (itemData != null) {

            //if (cont > 0) {

            var entityGrid = $("#gridListaInspecciones").data("kendoGrid");
            var selectedItem = entityGrid.dataItem(entityGrid.select());

            var XDATOSINSPECCIONPA = selectedItem.XDATOSINSPECCIONPA;

            console.log(XDATOSINSPECCIONPA);

            var estadoinsp = $('#txtEstadoInspeccion').val();
            var inspector = $('#txtAsiginspectores').val();



            var url = $(this).attr('data-url') + '?XDATOINSPECCIONES=' + XDATOSINSPECCIONPA + '&XESTADO=' + estadoinsp + '&XASIGNACION=' + inspector + '&INSPECTORES=' + selectedItem.XASIGINSPECCIONPA;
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


    $("#DeleteDatosInspeccion").click(function () {

        console.log('data');

        var dataDetalle = $("#gridListaInspecciones").data("kendoGrid");
        var itemData = dataDetalle.dataItem(dataDetalle.select());

        if (itemData != null) {

            var entityGrid = $("#gridListaInspecciones").data("kendoGrid");
            var selectedItem = entityGrid.dataItem(entityGrid.select());

            var XDATOSINSPECCIONPA = selectedItem.XDATOSINSPECCIONPA;

            var url = $(this).attr('data-url')
            
            bootbox.confirm("¿Esta Seguro de eliminar la Inspeccion?", function (result) {
                if (result) {
            
                    $.ajax({
                        datatype: 'json',
                        contentType: "application/json",
                        url: url,
                        type: 'POST',
                        data: JSON.stringify({ XDATOSINSPECCIONPA: XDATOSINSPECCIONPA }),
                        beforeSend: function () {
                            bloquoteObject();
                        },
                        success: function (data) {

                            console.log(data);
                            if (!data.rpta) {
                                errorAddModelo("divErrorInspeccion", "ulListaErrorInspeccion", data.errores);
                            }
                            else {
                                cargarGridListaInspecciones();
                                bootbox.alert("Se elimino la Inspeccion");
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

       }
    });


});




function cargarGridListaInspecciones() {
    $("#gridListaInspecciones").html('');
    

    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                type: "POST",
                url: '/ConsultaBandejaInspectorPADM/ListarDatosInspecciones2',
                contentType: "application/json",
                dataType: 'json'
            },
            parameterMap: function (options, operation) {
                return JSON.stringify({ objContaregistro: $('#txtContaregistro').val(), page: options.page, pageSize: options.pageSize });
            }
        },
        schema: {
            data: "l_GENM_DATOS_INSPECCION",
            total: "pageSize",
            type: 'json',
            model: {
                fields: {
                    XCOUNT: { type: "string" },
                    XDATOSINSPECCIONPA: { type: "string" },
                    XAERONAVEPA: { type: "string" },
                    XCONTREGISTRO: { type: "string" },
                    XESTADOAERONAVE: { type: "string" },
                    XAERONAVE_PA_BANDEJA: { type: "string" },
                    XASIGINSPECCIONPA: { type: "string" }

                }
            }
        },
        pageSize: 10,
        serverPaging: true,
        serverFiltering: true,
        serverSorting: true
    });


    var grid = $("#gridListaInspecciones").kendoGrid({

        dataSource: dataSource,
        sortable: true,
        pageable: true,
        resizable: true,
        selectable: true,
        columns: [
            {
                field: "XCOUNT",
                width: 50,
                title: "<div style='text-align:center;'><strong>NRO</strong></div>",
                template: '<div style="text-align:center;"><strong>#= XCOUNT #</strong></div>'
            }, {
                field: "XDATOSINSPECCIONPA",
                width: 90,
                title: "ID_DATOS_INSPECCION_PA",
                hidden: true
            }, {
                field: "XAERONAVEPA",
                width: 90,
                title: "ID_AERONAVE_PA",
                hidden: true
            }, {
                field: "XCONTREGISTRO",
                width: 90,
                title: "CONTREGISTRO",
                hidden: true
            }, {
                field: "INFORME",
                title: "<div style='text-align:center;'><strong>INFORME</strong></div>",
                width: 190
            }, {
                field: "FECHA_INFORME",
                title: "FECHA INFORME",
                hidden: true,
                flex: 1
            }, {
                field: "PAIS",
                title: "<div style='text-align:center;'><strong>PAÍS</strong></div>",
                width: 150
            }, {
                field: "OBSERVACION",
                title: "<div style='text-align:center;'><strong>OBSERVACIÓN</strong></div>",
                width: 250
            }, {
                field: "XESTADOINSPECCIONPA",
                title: "<div style='text-align:center;'><strong>ESTADO INSPECCIÓN</strong></div>",
                width: 150,
                template: '<div style="text-align:center;">#= XESTADOINSPECCIONPA #</div>'
            }, {
                field: "XESTADOAERONAVE",
                width: 90,
                title: "ESTADOAERONAVE",
                hidden: true
            }, {
                field: "XAERONAVE_PA_BANDEJA",
                width: 90,
                title: "ID_AERONAVE_PA_BANDEJA",
                hidden: true
            }, {
                field: "XASIGINSPECCIONPA",
                width: 90,
                title: "ID_ASIG_INSPECCION_PA",
                hidden: true
            }]
    }).data("kendoGrid");

    desbloqObject();

    /*
    $.ajax({
        datatype: 'json',
        url: '/ConsultaBandejaInspectorPADM/ListarDatosInspecciones',
        type: 'POST',
        contentType: "application/json",
        data: JSON.stringify({ objContaregistro: $('#txtContaregistro').val() }),
        beforeSend: function () {
            bloquoteObject();
        },
        success: function (JsonResponse) {
            //console.log(JsonResponse);

            var dataSource = new kendo.data.DataSource({
                batch: true,
                pageSize: 20,
                data: JsonResponse.l_GENM_DATOS_INSPECCION
            });



            var grid = $("#gridListaInspecciones").kendoGrid({

                dataSource: dataSource,
                sortable: true,
                pageable: true,
                resizable: true,
                selectable: true,
                columns: [
                    {
                        field: "XCOUNT",
                        width: 50,
                        title: "NRO"
                    }, {
                        field: "XDATOSINSPECCIONPA",
                        width: 90,
                        title: "ID_DATOS_INSPECCION_PA",
                        hidden: true
                    }, {
                        field: "XAERONAVEPA",
                        width: 90,
                        title: "ID_AERONAVE_PA",
                        hidden: true
                    }, {
                        field: "XCONTREGISTRO",
                        width: 90,
                        title: "CONTREGISTRO",
                        hidden: true
                    }, {
                        field: "INFORME",
                        title: "INFORME",
                        flex: 1
                    }, {
                        field: "FECHA_INFORME",
                        title: "FECHA INFORME",
                        hidden: true,
                        flex: 1
                    }, {
                        field: "PAIS",
                        title: "PAÍS",
                        flex: 1
                    }, {
                        field: "OBSERVACION",
                        title: "OBSERVACIÓN",
                        flex: 1
                    }, {
                        field: "XESTADOINSPECCIONPA",
                        title: "ESTADO INSPECCIÓN",
                        flex: 1
                    }, {
                        field: "XESTADOAERONAVE",
                        width: 90,
                        title: "ESTADOAERONAVE",
                        hidden: true
                    }, {
                        field: "XAERONAVE_PA_BANDEJA",
                        width: 90,
                        title: "ID_AERONAVE_PA_BANDEJA",
                        hidden: true
                    }, {
                        field: "XASIGINSPECCIONPA",
                        width: 90,
                        title: "ID_ASIG_INSPECCION_PA",
                        hidden: true
                    }]
            }).data("kendoGrid");


            desbloqObject();
        }
    }).fail(function (jqxhr, textStatus, error) {
        var err = textStatus + ', ' + error;
        console.log("Request Failed: " + err);
        desbloqObject();
    });

    */
}