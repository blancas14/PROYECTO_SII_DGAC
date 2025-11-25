$(document).ready(function () {
    $(window).load(function () {

        $("#descripcion").focus();

        cargarGridAreaRestrictiva();

        $("#btnBuscarAreaRestrictiva").click(function () {
            cargarGridAreaRestrictiva();

        });

        $("#btnLimpiarAreaRestrictiva").click(function () {
            $("#descripcion").val('');
            $("#descripcion").focus();

            cargarGridAreaRestrictiva();
        });



        $("#addNewAreaRestrictiva").click(function () {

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

        $("#addModifyAreaRestrictiva").click(function () {


            var dataDetalleLugartramo = $("#gridAreaRestrictiva").data("kendoGrid");
            var itemDataLugarTramo = dataDetalleLugartramo.dataItem(dataDetalleLugartramo.select());
            if (itemDataLugarTramo != undefined) {

                var url = $(this).attr('data-url') + '?Index=' + itemDataLugarTramo.XID_AREA_RESTRICTIVA_RAI;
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

function cargarGridAreaRestrictiva() {

    $("#gridAreaRestrictiva").html('');


    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                type: "POST",
                url: "/AreaRestrictiva/ListarAreaRestrictiva",
                contentType: "application/json",
                dataType: 'json'
            },
            parameterMap: function (options, operation) {
                return JSON.stringify({ objDescripcion: $('#descripcion').val(), page: options.page, pageSize: options.pageSize });
            }
        },
        schema: {
            data: "l_AREA_RESTRICTIVA_RAI",
            total: "pageSize",
            type: 'json',
            model: {
                fields: {
                    XID_AREA_RESTRICTIVA_RAI: { type: "string" },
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

    var grid = $("#gridAreaRestrictiva").kendoGrid({

        dataSource: dataSource,
        scrollable: true,
        pageable: true,
        selectable: "multiple",
        //height: 400,
        columns: [
            {
                field: "XID_AREA_RESTRICTIVA_RAI",
                title: "ID_AREA_RESTRICTIVA_RAI",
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