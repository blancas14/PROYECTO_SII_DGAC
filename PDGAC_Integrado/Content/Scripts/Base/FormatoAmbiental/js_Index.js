$(document).ready(function () {

    cargarGridFormato();

    $("#btnNuevoFormato").on("click", function () {

        var url = '/FormatoAmbiental/Formato';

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

    $("#btnEditarFormato").click(function () {


        var dataDetalleLista = $("#gridFormato").data("kendoGrid");
        var itemDatadetalle = dataDetalleLista.dataItem(dataDetalleLista.select());
        if (itemDatadetalle != undefined) {

            var urlx = '/FormatoAmbiental/Formato';

            var url = urlx + '?Index=' + itemDatadetalle.XID_FORMATO_AMBIENTAL;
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


        var dataDetalleLista = $("#gridFormato").data("kendoGrid");
        var itemDatadetalle = dataDetalleLista.dataItem(dataDetalleLista.select());
        if (itemDatadetalle != undefined) {

            var urlx = '/ContenidoFormato/Index';

            var url = urlx + '?Index=' + itemDatadetalle.XID_FORMATO_AMBIENTAL;

            bloquoteObject();

            window.location = url;

        }
        else {
            bootbox.alert("Seleccione un registro de la tabla");
        }


    });


    $("#btnRegNuevaRev").click(function () {


        var dataDetalleLista = $("#gridFormato").data("kendoGrid");
        var itemDatadetalle = dataDetalleLista.dataItem(dataDetalleLista.select());
        if (itemDatadetalle != undefined) {

            var urlx = '/FormatoAmbiental/RevisionFormato';

            var url = urlx + '?Index=' + itemDatadetalle.XID_FORMATO_AMBIENTAL;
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

    $("#btnBuscarFormato").click(function () {
        cargarGridFormato();
    });

    
});

function cargarGridFormato() {

    $("#gridFormato").html('');


    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                type: "POST",
                url: "/FormatoAmbiental/PageFormatoAmbiental",
                contentType: "application/json",
                dataType: 'json'
            },
            parameterMap: function (options, operation) {
                return JSON.stringify({ CODIGO: $('#CODIGO').val(), page: options.page, pageSize: options.pageSize });
            }
        },
        schema: {
            data: "l_Formato",
            total: "pageSize",
            type: 'json',
            model: {
                fields: {
                    XID_FORMATO_AMBIENTAL: { type: "string" },
                    CODIGO: { type: "string" },
                    NOMBRE_FORMATO: { type: "string" },
                    REVISION: { type: "string" },
                    FLG_ESTADO: { type: "boolean" }


                }
            }
        },
        pageSize: 10,
        serverPaging: true,
        serverFiltering: true,
        serverSorting: true
    });

    var grid = $("#gridFormato").kendoGrid({

        dataSource: dataSource,
        scrollable: true,
        pageable: true,
        selectable: "single",
        //height: 400,
        columns: [
            {
                field: "XID_FORMATO_AMBIENTAL",
                title: "XID_FORMATO_AMBIENTAL",
                hidden: true
            }, {
                field: "CODIGO",
                title: "CODIGO",
                flex: 1
            }, {
                field: "NOMBRE_FORMATO",
                title: "NOMBRE FORMATO",
                flex: 1
            }, {
                field: "REVISION",
                title: "REVISION",
                flex: 1
            }, {
                field: "FLG_ESTADO",
                title: "ACTIVO",
                template: "# if (FLG_ESTADO == true) {# <input type='checkbox' checked='checked' disabled='disabled'/> # } else {# <input type='checkbox' disabled='disabled'/> #} #",
                width: 150
            }]
    }).data("kendoGrid");

}