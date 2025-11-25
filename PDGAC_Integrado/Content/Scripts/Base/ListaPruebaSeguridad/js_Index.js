$(document).ready(function () {

    cargarGridListaPS();

    $("#btnNuevaLista").on("click", function () {

        var url = '/ListaPruebaSeguridad/ListaPruebaSeguridad';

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

    $("#btneditarLista").click(function () {


        var dataDetalleLista = $("#gridLista").data("kendoGrid");
        var itemDatadetalle = dataDetalleLista.dataItem(dataDetalleLista.select());
        if (itemDatadetalle != undefined) {

            var urlx = '/ListaPruebaSeguridad/ListaPruebaSeguridad';

            var url = urlx + '?Index=' + itemDatadetalle.XID_LISTA_PRUEBA_SEGURIDAD;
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

    $("#btnAgregarContenido").click(function () {


        var dataDetalleLista = $("#gridLista").data("kendoGrid");
        var itemDatadetalle = dataDetalleLista.dataItem(dataDetalleLista.select());
        if (itemDatadetalle != undefined) {

            var urlx = '/ContenidoListaPS/Index';

            var url = urlx + '?Index=' + itemDatadetalle.XID_LISTA_PRUEBA_SEGURIDAD;

            bloquoteObject();

            window.location = url;

        }
        else {
            bootbox.alert("Seleccione un registro de la tabla");
        }


    });

    $("#btnRegNuevaLista").click(function () {


        var dataDetalleLista = $("#gridLista").data("kendoGrid");
        var itemDatadetalle = dataDetalleLista.dataItem(dataDetalleLista.select());
        if (itemDatadetalle != undefined) {

            var urlx = '/ListaPruebaSeguridad/ListaRevision';

            var url = urlx + '?Index=' + itemDatadetalle.XID_LISTA_PRUEBA_SEGURIDAD;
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

    $("#btnBuscarLista").click(function () {
        cargarGridListaPS();
    });


});

function cargarGridListaPS() {

    $("#gridLista").html('');


    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                type: "POST",
                url: "/ListaPruebaSeguridad/PageListaPruebaSeguridad",
                contentType: "application/json",
                dataType: 'json'
            },
            parameterMap: function (options, operation) {
                return JSON.stringify({ DESCRIPCION: $('#DESCRIPCION').val(), page: options.page, pageSize: options.pageSize });
            }
        },
        schema: {
            data: "l_Lista_Prueba_Seguridad",
            total: "pageSize",
            type: 'json',
            model: {
                fields: {
                    XID_LISTA_PRUEBA_SEGURIDAD: { type: "string" },
                    DESCRIPCION: { type: "string" },
                    REVISION: { type: "string" },
                    FECHA_REVISION: { type: "date" },
                    FLG_ESTADO: { type: "boolean" }


                }
            }
        },
        pageSize: 10,
        serverPaging: true,
        serverFiltering: true,
        serverSorting: true
    });

    var grid = $("#gridLista").kendoGrid({

        dataSource: dataSource,
        scrollable: true,
        pageable: true,
        selectable: "single",
        //height: 400,
        columns: [
            {
                field: "XID_LISTA_PRUEBA_SEGURIDAD",
                title: "XID_LISTA_PRUEBA_SEGURIDAD",
                hidden: true
            }, {
                field: "DESCRIPCION",
                title: "LISTA PRUEBA",
                flex: 1
            }, {
                field: "REVISION",
                title: "REVISION",
                flex: 1
            }, {
                field: "FECHA_REVISION",
                title: "FECHA REVISION",
                flex: 1,
                format: "{0:dd/MM/yyyy}"
            }, {
                field: "FLG_ESTADO",
                title: "ACTIVO",
                template: "# if (FLG_ESTADO == true) {# <input type='checkbox' checked='checked' disabled='disabled'/> # } else {# <input type='checkbox' disabled='disabled'/> #} #",
                width: 150
            }]
    }).data("kendoGrid");

}