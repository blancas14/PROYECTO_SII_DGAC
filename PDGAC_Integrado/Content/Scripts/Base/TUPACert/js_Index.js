$(document).ready(function () {
    $(window).load(function () {

        $("#descripcion").focus();

        cargarGridTUPA();

        $("#btnBuscarTUPA").click(function () {
            cargarGridTUPA();

        });

        $("#btnLimpiarTUPA").click(function () {
            $("#descripcion").val('');
            $("#descripcion").focus();

            cargarGridTUPA();
        });



        $("#addNewTUPA").click(function () {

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

        $("#addModifyTUPA").click(function () {


            var dataDetalleColorOjo = $("#gridTUPA").data("kendoGrid");
            var itemDataColorOjo = dataDetalleColorOjo.dataItem(dataDetalleColorOjo.select());
            if (itemDataColorOjo != undefined) {

                var url = $(this).attr('data-url') + '?Index=' + itemDataColorOjo.XID_TUPA;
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

function cargarGridTUPA() {

    $("#gridTUPA").html('');


    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                type: "POST",
                url: "/TUPACert/ListarTUPA",
                contentType: "application/json",
                dataType: 'json'
            },
            parameterMap: function (options, operation) {
                return JSON.stringify({ objDescripcion: $('#descripcion').val(), page: options.page, pageSize: options.pageSize });
            }
        },
        schema: {
            data: "l_MAE_TUPA",
            total: "pageSize",
            type: 'json',
            model: {
                fields: {
                    XID_TUPA: { type: "string" },
                    CODIGO: { type: "string" },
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
    var grid = $("#gridTUPA").kendoGrid({

        dataSource: dataSource,
        scrollable: true,
        pageable: true,
        selectable: "simple",
        //height: 400,
        columns: [
            {
                field: "XID_TUPA",
                title: "ID_TUPA",
                hidden: true
            }, {
                field: "CODIGO",
                title: "CÓDIGO",
                width: 150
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