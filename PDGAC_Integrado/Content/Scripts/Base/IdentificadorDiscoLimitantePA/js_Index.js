$(document).ready(function () {
    $(window).load(function () {


        cargarGridDiscoLimitantePA();

        $("#btnBuscarDiscoLimitantePA").click(function () {
            cargarGridDiscoLimitantePA();

        });

        $("#btnLimpiarDiscoLimitantePA").click(function () {
            $("#txtDescripcion").val('');

            cargarGridDiscoLimitantePA();
        });



        $("#addNewDiscoLimitantePA").click(function () {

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

        $("#addModifyDiscoLimitantePA").click(function () {


            var dataDetalleDiscoLimitantePA = $("#gridDiscoLimitantePA").data("kendoGrid");
            var itemDataDiscoLimitantePA = dataDetalleDiscoLimitantePA.dataItem(dataDetalleDiscoLimitantePA.select());
            if (itemDataDiscoLimitantePA != undefined) {

                var url = $(this).attr('data-url') + '?Index=' + itemDataDiscoLimitantePA.XIDENT_DISCO_LIMITANTE_PA;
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

function cargarGridDiscoLimitantePA() {

    $("#gridDiscoLimitantePA").html('');


    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                type: "POST",
                url: "/IdentificadorDiscoLimitantePA/ListarIdentDiscoLimitantePA",
                contentType: "application/json",
                dataType: 'json'
            },
            parameterMap: function (options, operation) {
                return JSON.stringify({ objDescripcion: $('#txtDescripcion').val(), page: options.page, pageSize: options.pageSize });
            }
        },
        schema: {
            data: "l_T_MAE_IDENT_DISCO_LIMITANTE_PA",
            total: "pageSize",
            type: 'json',
            model: {
                fields: {
                    XIDENT_DISCO_LIMITANTE_PA: { type: "string" },
                    DESCRIPCION: { type: "string" },
                    DESCRIPCION_DETALLE: { type: "string" },
                    FLG_ESTADO: { type: "boolean" }


                }
            }
        },
        pageSize: 10,
        serverPaging: true,
        serverFiltering: true,
        serverSorting: true
    });

    var grid = $("#gridDiscoLimitantePA").kendoGrid({

        dataSource: dataSource,
        scrollable: true,
        pageable: true,
        selectable: "multiple",
        //height: 400,
        columns: [
            {
                field: "XIDENT_DISCO_LIMITANTE_PA",
                title: "IDENT_DISCO_LIMITANTE_PA",
                hidden: true
            }, {
                field: "DESCRIPCION_DETALLE",
                title: "DESCRIPCION",
                flex: 1
            }, {
                field: "DESCRIPCION",
                title: "SIGLA",
                flex: 1
            }, {
                field: "FLG_ESTADO",
                title: "ACTIVO",
                template: "# if (FLG_ESTADO == true) {# <input type='checkbox' checked='checked' disabled='disabled'/> # } else {# <input type='checkbox' disabled='disabled'/> #} #",
                width: 150
            }]
    }).data("kendoGrid");

}