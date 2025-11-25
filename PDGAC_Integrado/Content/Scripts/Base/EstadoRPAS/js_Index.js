$(document).ready(function () {
    $(window).load(function () {

        $("#descripcion").focus();

        cargarGridEstado();

        $("#btnBuscarEstado").click(function () {
            cargarGridEstado();

        });

        $("#btnLimpiarEstado").click(function () {
            $("#descripcion").val('');
            $("#descripcion").focus();

            cargarGridEstado();
        });


        $("#addModifyEstado").click(function () {


            var dataDetalleEstado = $("#gridEstado").data("kendoGrid");
            var itemDataEstado = dataDetalleEstado.dataItem(dataDetalleEstado.select());
            if (itemDataEstado != undefined) {

                var url = $(this).attr('data-url') + '?Index=' + itemDataEstado.XID_ESTADO_SOLICITUD_RPAS;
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

function cargarGridEstado() {

    $("#gridEstado").html('');


    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                type: "POST",
                url: "/EstadoRPAS/ListarEstado",
                contentType: "application/json",
                dataType: 'json'
            },
            parameterMap: function (options, operation) {
                return JSON.stringify({ objDescripcion: $('#descripcion').val(), page: options.page, pageSize: options.pageSize });
            }
        },
        schema: {
            data: "l_MAE_ESTADO",
            total: "pageSize",
            type: 'json',
            model: {
                fields: {
                    XID_ESTADO_SOLICITUD_RPAS: { type: "string" },
                    DESCRIPCION: { type: "string" },
                    COLOR: { type: "string" },
                    FLG_ESTADO: { type: "boolean" }


                }
            }
        },
        pageSize: 10,
        serverPaging: true,
        serverFiltering: true,
        serverSorting: true
    });

    var grid = $("#gridEstado").kendoGrid({

        dataSource: dataSource,
        scrollable: true,
        pageable: true,
        selectable: "simple",
        height: 400,
        columns: [
            {
                field: "XID_ESTADO_SOLICITUD_RPAS",
                title: "ID_ESTADO_SOLICITUD_RPAS",
                hidden: true
            }, {
                field: "DESCRIPCION",
                title: "DESCRIPCIÓN",
                flex: 1
            }, {
                field: "COLOR",
                title: "COLOR",
                template: '<div style="width:30px;background:#=COLOR#">&nbsp;</div>'
            }, {
                field: "FLG_ESTADO",
                title: "ACTIVO",
                template: "# if (FLG_ESTADO == true) {# <input type='checkbox' checked='checked' disabled='disabled'/> # } else {# <input type='checkbox' disabled='disabled'/> #} #",
                width: 150
            }]
    }).data("kendoGrid");

}