$(document).ready(function () {
    $(window).load(function () {

        $("#descripcion").focus();
        cargarGridMotivoVuelo();

        $("#btnBuscarMotivoVuelo").click(function () {
            cargarGridMotivoVuelo();
        });

        $("#btnLimpiarMotivoVuelo").click(function () {
            $("#descripcion").val('');
            $("#descripcion").focus();
            cargarGridMotivoVuelo();
        });

        $("#addNewMotivoVuelo").click(function () {
            var url = $(this).attr('data-url');
            var divModal = $(this).attr('data-div');
            var divContenedor = $(this).attr('data-contenedor');
            var seccionModal = ".seccionModal";
            var seccionContenedor = ".contenedor";

            if (divModal) 
                seccionModal = "#" + divModal;

            if (divContenedor)
                seccionContenedor = "#" + divContenedor;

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

        $("#addModifyMotivoVuelo").click(function () {
            var dataDetalleMotivoVuelo = $("#gridMotivoVuelo").data("kendoGrid");
            var itemDataMotivoVuelo = dataDetalleMotivoVuelo.dataItem(dataDetalleMotivoVuelo.select());

            if (itemDataMotivoVuelo != undefined) {
                var url = $(this).attr('data-url') + '?Index=' + itemDataMotivoVuelo.XID_PV_MOTIVO_VUELO;
                var divModal = $(this).attr('data-div');
                var divContenedor = $(this).attr('data-contenedor');
                var seccionModal = ".seccionModal";
                var seccionContenedor = ".contenedor";

                if (divModal)
                    seccionModal = "#" + divModal;

                if (divContenedor) 
                    seccionContenedor = "#" + divContenedor;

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

function cargarGridMotivoVuelo() {
    $("#gridMotivoVuelo").html('');

    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                type: "POST",
                url: "/PvGestionMaestros/ListarMotivoVuelo",
                contentType: "application/json",
                dataType: 'json'
            },
            parameterMap: function (options, operation) {
                return JSON.stringify({ objDescripcion: $('#descripcion').val(), page: options.page, pageSize: options.pageSize });
            }
        },
        schema: {
            data: "l_MAE_PV_MOTIVO_VUELO",
            total: "pageSize",
            type: 'json',
            model: {
                fields: {
                    XID_PV_MOTIVO_VUELO: { type: "string" },
                    DESC_ESP_MOTIVO: { type: "string" },
                    DESC_ENG_MOTIVO: { type: "string" },
                    FLG_ESTADO: { type: "boolean" }
                }
            }
        },
        pageSize: 10,
        serverPaging: true,
        serverFiltering: true,
        serverSorting: true
    });

    var grid = $("#gridMotivoVuelo").kendoGrid({

        dataSource: dataSource,
        scrollable: true,
        pageable: true,
        selectable: "simple",
        columns: [
            {
                field: "XID_PV_MOTIVO_VUELO",
                title: "XID_PV_MOTIVO_VUELO",
                hidden: true
            }, {
                field: "DESC_ESP_MOTIVO",
                title: "DESCRIPCION EN ESPAÑOL",
                flex: 1
            }, {
                field: "DESC_ENG_MOTIVO",
                title: "DESCRIPCION EN INGLES",
                flex: 1
            }, {
                field: "FLG_ESTADO",
                title: "ACTIVO",
                template: "# if (FLG_ESTADO == true) {# <input type='checkbox' checked='checked' disabled='disabled'/> # } else {# <input type='checkbox' disabled='disabled'/> #} #",
                width: 100
            }]
    }).data("kendoGrid");

}