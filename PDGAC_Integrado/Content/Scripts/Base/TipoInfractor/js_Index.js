$(document).ready(function () {
    $(window).load(function () {

        $("#descripcion").focus();

        cargarGridTipoInfractor();

        $("#btnBuscarTipodocTramite").click(function () {
            cargarGridTipoInfractor();

        });

        $("#btnLimpiarTipoInfractor").click(function () {
            $("#descripcion").val('');
            $("#descripcion").focus();

            cargarGridTipoInfractor();
        });

        $("#addNewTipoInfractor").click(function () {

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

        $("#addModifyTipoInfractor").click(function () {


            var dataDetalleTipoInfractor = $("#gridTipoInfractor").data("kendoGrid");
            var itemDataTipoInfractor = dataDetalleTipoInfractor.dataItem(dataDetalleTipoInfractor.select());
            if (itemDataTipoInfractor != undefined) {

                var url = $(this).attr('data-url') + '?Index=' + itemDataTipoInfractor.XID_TIPO_INFRACTOR;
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

function cargarGridTipoInfractor() {

    $("#gridTipoInfractor").html('');


    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                type: "POST",
                url: "/TipoInfractor/ListarTipoInfractor",
                contentType: "application/json",
                dataType: 'json'
            },
            parameterMap: function (options, operation) {
                return JSON.stringify({ objDescripcion: $('#descripcion').val(), page: options.page, pageSize: options.pageSize });
            }
        },
        schema: {
            data: "l_MAE_TIPO_INFRACTOR",
            total: "pageSize",
            type: 'json',
            model: {
                fields: {
                    XID_TIPO_INFRACTOR: { type: "string" },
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

    var grid = $("#gridTipoInfractor").kendoGrid({

        dataSource: dataSource,
        scrollable: true,
        pageable: true,
        selectable: "multiple",
        height: 400,
        columns: [
            {
                field: "XID_TIPO_INFRACTOR",
                title: "ID_TIPO_INFRACTOR",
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