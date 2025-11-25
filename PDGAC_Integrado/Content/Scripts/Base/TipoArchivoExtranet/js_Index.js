$(document).ready(function () {
    $(window).load(function () {


        cargarGridTipoArchivoExtranet();

        $("#btnBuscarTipoArchivoExtranet").click(function () {
            cargarGridTipoArchivoExtranet();

        });

       
        $("#addNewTipoArchivoExtranet").click(function () {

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

        $("#addModifyTipoArchivoExtranet").click(function () {


            var dataDetalleTipoActividadDS = $("#gridTipoArchivoExtranet").data("kendoGrid");
            var itemDataTipoActividadDS = dataDetalleTipoActividadDS.dataItem(dataDetalleTipoActividadDS.select());
            if (itemDataTipoActividadDS != undefined) {

                var url = $(this).attr('data-url') + '?Index=' + itemDataTipoActividadDS.XID_TIPO_ARCHIVO_EXTRANET;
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


function cargarGridTipoArchivoExtranet() {

    $("#gridTipoArchivoExtranet").html('');


    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                type: "POST",
                url: "/TipoArchivoExtranet/ListarTipoArchivo",
                contentType: "application/json",
                dataType: 'json'
            },
            parameterMap: function (options, operation) {
                return JSON.stringify({ objDescripcion: $('#descripcion').val(), page: options.page, pageSize: options.pageSize });
            }
        },
        schema: {
            data: "l_MAE_TIPO_ARCHIVO",
            total: "pageSize",
            type: 'json',
            model: {
                fields: {
                    XID_TIPO_ARCHIVO_EXTRANET: { type: "string" },
                    DESCRIPCION: { type: "string" },
                    DESC_ARCHIVO: { type: "string" },
                    FLG_ESTADO: { type: "boolean" }


                }
            }
        },
        pageSize: 10,
        serverPaging: true,
        serverFiltering: true,
        serverSorting: true
    });

    var grid = $("#gridTipoArchivoExtranet").kendoGrid({

        dataSource: dataSource,
        scrollable: true,
        pageable: true,
        selectable: "multiple",
        //height: 400,
        columns: [
            {
                field: "XID_TIPO_ARCHIVO_EXTRANET",
                title: "ID_TIPO_ARCHIVO_EXTRANET",
                hidden: true
            }, {
                field: "DESCRIPCION",
                title: "NOMBRE CARPETA",
                flex: 1
            },{
                field: "DESC_ARCHIVO",
                title: "TIPO DE CARPETA",
                flex: 1
            }, {
                field: "FLG_ESTADO",
                title: "ACTIVO",
                template: "# if (FLG_ESTADO == true) {# <input type='checkbox' checked='checked' disabled='disabled'/> # } else {# <input type='checkbox' disabled='disabled'/> #} #",
                width: 150
            }]
    }).data("kendoGrid");

}