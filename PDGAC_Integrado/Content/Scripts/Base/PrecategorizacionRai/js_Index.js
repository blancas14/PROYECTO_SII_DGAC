$(document).ready(function () {
    $(window).load(function () {

        $("#descripcion").focus();

        cargarGridPrecategorizacion();

        $("#btnBuscarPrecategorizacion").click(function () {
            cargarGridPrecategorizacion();

        });

        $("#btnLimpiarPrecategorizacion").click(function () {
            $("#descripcion").val('');
            $("#descripcion").focus();

            cargarGridPrecategorizacion();
        });



        $("#addNewPrecategorizacion").click(function () {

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

        $("#addModifyPrecategorizacion").click(function () {


            var dataDetalleLugartramo = $("#gridPrecategorizacion").data("kendoGrid");
            var itemDataLugarTramo = dataDetalleLugartramo.dataItem(dataDetalleLugartramo.select());
            if (itemDataLugarTramo != undefined) {

                var url = $(this).attr('data-url') + '?Index=' + itemDataLugarTramo.XID_PRECATEGORIZACION_RAI;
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

function cargarGridPrecategorizacion() {

    $("#gridPrecategorizacion").html('');


    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                type: "POST",
                url: "/PrecategorizacionRai/ListarPrecategorizacion",
                contentType: "application/json",
                dataType: 'json'
            },
            parameterMap: function (options, operation) {
                return JSON.stringify({ objDescripcion: $('#descripcion').val(), page: options.page, pageSize: options.pageSize });
            }
        },
        schema: {
            data: "l_MAE_PRECATEGORIZACION_RAI",
            total: "pageSize",
            type: 'json',
            model: {
                fields: {
                    XID_PRECATEGORIZACION_RAI: { type: "string" },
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

    var grid = $("#gridPrecategorizacion").kendoGrid({

        dataSource: dataSource,
        scrollable: true,
        pageable: true,
        selectable: "multiple",
        //height: 400,
        columns: [
            {
                field: "XID_PRECATEGORIZACION_RAI",
                title: "ID_PRECATEGORIZACION_RAI",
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