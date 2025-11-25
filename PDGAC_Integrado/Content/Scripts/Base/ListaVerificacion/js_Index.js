$(document).ready(function () {

    cargarGridListaVerificacion();
    
    $("#btnNuevaLista").on("click", function () {
        
        var url = '/ListaVerificacionDSA/ListaVerificacion';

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

            var urlx = '/ListaVerificacionDSA/ListaVerificacion';

            var url = urlx + '?Index=' + itemDatadetalle.XID_LISTA_VERIFICACION_DSA;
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

            var urlx = '/ContenidoListaDSA/Index';

            var url = urlx + '?Index=' + itemDatadetalle.XID_LISTA_VERIFICACION_DSA;
            
            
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

            var urlx = '/ListaVerificacionDSA/ListaRevisionDSA';

            var url = urlx + '?Index=' + itemDatadetalle.XID_LISTA_VERIFICACION_DSA;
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
        cargarGridListaVerificacion();
    });

    $("#btnPagRevision").click(function () {


        var dataDetalleLista = $("#gridLista").data("kendoGrid");
        var itemDatadetalle = dataDetalleLista.dataItem(dataDetalleLista.select());
        if (itemDatadetalle != undefined) {

            var urlx = '/ContenidoListaDSA/Revision';

            var url = urlx + '?Index=' + itemDatadetalle.XID_LISTA_VERIFICACION_DSA;


            window.location = url;

        }
        else {
            bootbox.alert("Seleccione un registro de la tabla");
        }


    });
});

function cargarGridListaVerificacion() {

    $("#gridLista").html('');


    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                type: "POST",
                url: "/ListaVerificacionDSA/PageListaVerificacion",
                contentType: "application/json",
                dataType: 'json'
            },
            parameterMap: function (options, operation) {
                return JSON.stringify({ DESCRIPCION: $('#DESCRIPCION').val(), page: options.page, pageSize: options.pageSize });
            }
        },
        schema: {
            data: "l_Lista_Verificacion",
            total: "pageSize",
            type: 'json',
            model: {
                fields: {
                    XID_LISTA_VERIFICACION_DSA: { type: "string" },
                    DESC_LISTA: { type: "string" },
                    DESC_TIPO_INSPECCION: { type: "string" },
                    DESC_CT: { type: "string" },
                    DESC_GIRO: { type: "string" },
                    DESC_DESC_HABILITACIONLISTA: { type: "string" },                    
                    FLG_ESTADO: { type: "boolean" },
                    ID_TIPO_CONFIGURACION: { type: "string" }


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
        selectable: "multiple",
        //height: 400,
        columns: [
            {
                field: "XID_LISTA_VERIFICACION_DSA",
                title: "XID_LISTA_VERIFICACION_DSA",
                hidden: true
            }, {
                field: "DESC_LISTA",
                title: "LISTA VERIFICACION",
                flex: 1
            }, {
                field: "DESC_TIPO_INSPECCION",
                title: "TIPO INSPECCION",
                flex: 1
            }, {
                field: "DESC_CT",
                title: "COORDINACION TECNICA",
                flex: 1
            }, {
                field: "DESC_GIRO",
                title: "GIRO",
                flex: 1
            }, {
                field: "DESC_HABILITACION",
                title: "HABILITACION",
                flex: 1
            }, {
                field: "ID_TIPO_CONFIGURACION",
                title: "ID_TIPO_CONFIGURACION",
                hidden: true
            }, {
                field: "FLG_ESTADO",
                title: "ACTIVO",
                template: "# if (FLG_ESTADO == true) {# <input type='checkbox' checked='checked' disabled='disabled'/> # } else {# <input type='checkbox' disabled='disabled'/> #} #",
                width: 150
            }]
    }).data("kendoGrid");

}