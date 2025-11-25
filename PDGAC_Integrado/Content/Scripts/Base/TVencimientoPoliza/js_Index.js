$(document).ready(function () {
    $(window).load(function () {

        $("#descripcion").focus();

        cargarGridTVencimientoPoliza();

        $("#btnBuscarTVencimientoPoliza").click(function () {
            cargarGridTVencimientoPoliza();

        });

        $("#btnLimpiarTVencimientoPoliza").click(function () {
            $("#descripcion").val('');
            $("#descripcion").focus();

            cargarGridTVencimientoPoliza();
        });



        $("#addNewTVencimientoPoliza").click(function () {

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

        $("#addModifyTVencimientoPoliza").click(function () {


            var dataDetalleColorOjo = $("#gridTVencimientoPoliza").data("kendoGrid");
            var itemDataColorOjo = dataDetalleColorOjo.dataItem(dataDetalleColorOjo.select());
            if (itemDataColorOjo != undefined) {

                var url = $(this).attr('data-url') + '?Index=' + itemDataColorOjo.XTIPO_VENCIMIENTO_POLIZA;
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

        $('#descripcion').keypress(function (e) {
            if (e.keyCode == 13 && $.trim($('#descripcion').val()).length > 0) {
                cargarGridTVencimientoPoliza();
            }
        });


    });
});

function cargarGridTVencimientoPoliza() {

    $("#gridTVencimientoPoliza").html('');


    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                type: "POST",
                url: "/TVencimientoPoliza/ListarTVencimientoPoliza",
                contentType: "application/json",
                dataType: 'json'
            },
            parameterMap: function (options, operation) {
                return JSON.stringify({ objDescripcion: $('#descripcion').val(), page: options.page, pageSize: options.pageSize });
            }
        },
        schema: {
            data: "l_MAE_TIPO_VENCIMIENTO_POLIZA",
            total: "pageSize",
            type: 'json',
            model: {
                fields: {
                    XTIPO_VENCIMIENTO_POLIZA: { type: "string" },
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

    var grid = $("#gridTVencimientoPoliza").kendoGrid({

        dataSource: dataSource,
        scrollable: true,
        pageable: true,
        selectable: "simple",
        //height: 400,
        columns: [
            {
                field: "XTIPO_VENCIMIENTO_POLIZA",
                title: "XTIPO_VENCIMIENTO_POLIZA",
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