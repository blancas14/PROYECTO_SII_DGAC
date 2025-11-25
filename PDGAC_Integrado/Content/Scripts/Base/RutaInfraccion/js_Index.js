$(document).ready(function () {
    $(window).load(function () {

        $("#descripcion").focus();

        cargarGridItemInfraccion();

        $("#btnBuscarItemInfraccion").click(function () {
            cargarGridItemInfraccion();

        });

        $("#btnLimpiarItemInfraccion").click(function () {
            $("#descripcion").val('');
            $("#descripcion").focus();

            cargarGridItemInfraccion();
        });



        $("#addNewItemInfraccion").click(function () {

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

        $("#addModifyItemInfraccion").click(function () {


            var dataDetalleInfraccion = $("#gridItemInfraccion").data("kendoGrid");
            var itemDataInfraccion = dataDetalleInfraccion.dataItem(dataDetalleInfraccion.select());
            if (itemDataInfraccion != undefined) {

                var url = $(this).attr('data-url') + '?Index=' + itemDataInfraccion.XID_RUTA_INFRACCION;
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
});

function cargarGridItemInfraccion() {

    $("#gridItemInfraccion").html('');


    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                type: "POST",
                url: "/RutaInfraccion/ListarItemInfraccion",
                contentType: "application/json",
                dataType: 'json'
            },
            parameterMap: function (options, operation) {
                return JSON.stringify({ objDescripcion: $('#descripcion').val(), page: options.page, pageSize: options.pageSize });
            }
        },
        schema: {
            data: "l_MAE_RUTA_INFRACCION",
            total: "pageSize",
            type: 'json',
            model: {
                fields: {
                    XID_RUTA_INFRACCION: { type: "string" },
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

    var grid = $("#gridItemInfraccion").kendoGrid({

        dataSource: dataSource,
        scrollable: true,
        pageable: true,
        selectable: "multiple",
        height: 400,
        columns: [
            {
                field: "XID_RUTA_INFRACCION",
                title: "ID_RUTA_INFRACCION",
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