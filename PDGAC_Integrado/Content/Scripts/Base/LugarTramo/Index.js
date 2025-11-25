$(document).ready(function () {
    $(window).load(function () {

        $("#descripcion").focus();

        cargarGridLugarTramo('');

        $("#btnBuscarLugarTramo").click(function () {
            cargarGridLugarTramo($("#descripcion").val());

        });

        $("#btnLimpiarLugarTramo").click(function () {
            $("#descripcion").val('');
            $("#descripcion").focus();

            cargarGridLugarTramo('');
        });



        $("#addNewLugarTramo").click(function () {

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

        $("#addModifyLugarTramo").click(function () {


            var dataDetalleLugartramo = $("#gridLugarTramo").data("kendoGrid");
            var itemDataLugarTramo = dataDetalleLugartramo.dataItem(dataDetalleLugartramo.select());
            if (itemDataLugarTramo != undefined) {

                var url = $(this).attr('data-url') + '?Index=' + itemDataLugarTramo.XLUGARTRAMO;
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


    /*BUSQUEDA RAPIDA*/
    $('#descripcion').typeahead({
        source: function (query, process) {

            return $.ajax({
                datatype: 'json',
                url: '/LugarTramo/ListarLugarTramoPA',
                type: 'GET',
                contentType: "application/json",
                data: { Filtro: query},
                success: function (data) {
                    var dato = [];
                    $.each(data.l_Autocomplete, function (index, item) {
                        dato.push({
                            label: item.label,
                            value: item.label
                        });

                    });
                    return process(dato);
                }
            });

        },
        displayText: function (item) { return item.label; },
        afterSelect: function (item) {
            var _string = item.label;
            cargarGridLugarTramo(_string);
        }
    });

    $('#descripcion').keypress(function (e) {
        if (e.keyCode == 13 && $.trim($(this).val().length == 0)) {
            cargarGridLugarTramo('');
        }
    });




});

function cargarGridLugarTramo(_string) {

    $("#gridLugarTramo").html('');


    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                type: "POST",
                url: "/LugarTramo/ListarLugarTramo",
                contentType: "application/json",
                dataType: 'json'
            },
            parameterMap: function (options, operation) {
                return JSON.stringify({ objDescripcion: _string, page: options.page, pageSize: options.pageSize });
            }
        },
        schema: {
            data: "l_MAE_LUGAR_TRAMO",
            total: "pageSize",
            type: 'json',
            model: {
                fields: {
                    XLUGARTRAMO: { type: "string" },
                    DESCRIPCION: { type: "string" },
                    FLG_ESTADO: { type: "boolean" }


                }
            }
        },
        pageSize: 10,
        serverPaging: true,
        serverFiltering: true,
        serverSorting: true
    });

    var grid = $("#gridLugarTramo").kendoGrid({

        dataSource: dataSource,
        scrollable: true,
        pageable: true,
        selectable: "multiple",
        //height: 400,
        columns: [
            {
                field: "XLUGARTRAMO",
                title: "ID_LUGAR_TRAMO",
                hidden: true
            }, {
                field: "DESCRIPCION",
                title: "DESCRIPCIÓN",
                flex: 1
            }, {
                field: "FLG_ESTADO",
                title: "ACTIVO",
                template: "# if (FLG_ESTADO == true) {# <input type='checkbox' checked='checked' disabled='disabled'/> # } else {# <input type='checkbox' disabled='disabled'/> #} #",
                width: 150
            }]
    }).data("kendoGrid");

}