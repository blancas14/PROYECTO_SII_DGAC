$(document).ready(function () {

    cargarGridContenedor();

    $("#btnNuevoContenido").on("click", function () {

        var url = '/ContenedorDSA/ContenedorDSA';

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

    $("#btneditarContenido").click(function () {


        var dataDetalleLista = $("#gridContenido").data("kendoGrid");
        var itemDatadetalle = dataDetalleLista.dataItem(dataDetalleLista.select());
        if (itemDatadetalle != undefined) {

            var urlx = '/ContenedorDSA/ContenedorDSA';

            var url = urlx + '?Index=' + itemDatadetalle.XID_CONTENEDOR_DSA;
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

    $("#btnBuscarContenido").click(function () {
        cargarGridContenedor();
    });


});

function cargarGridContenedor() {

    $("#gridContenido").html('');


    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                type: "POST",
                url: "/ContenedorDSA/ListaContenedor",
                contentType: "application/json",
                dataType: 'json'
            },
            parameterMap: function (options, operation) {
                return JSON.stringify({ DESCRIPCION: $('#DESCRIPCION').val(), page: options.page, pageSize: options.pageSize });
            }
        },
        schema: {
            data: "l_Lista_Contenedor",
            total: "pageSize",
            type: 'json',
            model: {
                fields: {
                    XID_CONTENEDOR_DSA: { type: "string" },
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

    var grid = $("#gridContenido").kendoGrid({

        dataSource: dataSource,
        scrollable: true,
        pageable: true,
        selectable: "multiple",
        //height: 400,
        columns: [
            {
                field: "XID_CONTENEDOR_DSA",
                title: "XID_CONTENEDOR_DSA",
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