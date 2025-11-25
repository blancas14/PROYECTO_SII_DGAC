$(document).ready(function () {

    cargarGrid();

    $("#btnNuevo").on("click", function () {

        var url = '/TipoPrecipitacion/Precipitacion';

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

    $("#btnEditar").click(function () {


        var dataDetalle = $("#grid").data("kendoGrid");
        var itemDatadetalle = dataDetalle.dataItem(dataDetalle.select());
        if (itemDatadetalle != undefined) {

            var urlx = '/TipoPrecipitacion/Precipitacion';

            var url = urlx + '?Index=' + itemDatadetalle.XID_TIPO_PRECIPITACION;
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

    $("#btnBuscar").click(function () {
        cargarGrid();
    });


});

function cargarGrid() {

    $("#grid").html('');


    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                type: "POST",
                url: "/TipoPrecipitacion/ListaPrecipitacion",
                contentType: "application/json",
                dataType: 'json'
            },
            parameterMap: function (options, operation) {
                return JSON.stringify({ DESCRIPCION: $('#DESCRIPCION').val(), page: options.page, pageSize: options.pageSize });
            }
        },
        schema: {
            data: "l_Lista",
            total: "pageSize",
            type: 'json',
            model: {
                fields: {
                    XID_TIPO_PRECIPITACION: { type: "string" },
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

    var grid = $("#grid").kendoGrid({

        dataSource: dataSource,
        scrollable: true,
        pageable: true,
        selectable: "simple",
        //height: 400,
        columns: [
            {
                field: "XID_TIPO_PRECIPITACION",
                title: "XID_TIPO_PRECIPITACION",
                hidden: true
            }, {
                field: "DESCRIPCION",
                title: "DESCRIPCION",
                flex: 1
            }, {
                field: "FLG_ESTADO",
                title: "ACTIVO",
                template: "# if (FLG_ESTADO == true) {# <input type='checkbox' checked='checked' disabled='disabled'/> # } else {# <input type='checkbox' disabled='disabled'/> #} #",
                width: 150
            }]
    }).data("kendoGrid");

}