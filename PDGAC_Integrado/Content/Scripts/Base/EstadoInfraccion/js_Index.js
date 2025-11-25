$(document).ready(function () {
    $(window).load(function () {

        $("#descripcion").focus();

        cargarGridEstadoInfraccion();

        $("#btnBuscarEstado").click(function () {
            cargarGridEstadoInfraccion();

        });

        $("#btnLimpiarEstado").click(function () {
            $("#descripcion").val('');
            $("#descripcion").focus();

            cargarGridEstadoInfraccion();
        });



        $("#addNewEstadoInfraccion").click(function () {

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

        $("#addModifyEstadoInfraccion").click(function () {


            var dataDetalleEstadoInfraccion = $("#gridEstadoInfraccion").data("kendoGrid");
            var itemDataEstadoInfraccion = dataDetalleEstadoInfraccion.dataItem(dataDetalleEstadoInfraccion.select());
            if (itemDataEstadoInfraccion != undefined) {

                var url = $(this).attr('data-url') + '?Index=' + itemDataEstadoInfraccion.XID_ESTADO_INFRACCION;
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

function cargarGridEstadoInfraccion() {

    $("#gridEstadoInfraccion").html('');


    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                type: "POST",
                url: "/EstadoInfraccion/ListarEstadoInfraccion",
                contentType: "application/json",
                dataType: 'json'
            },
            parameterMap: function (options, operation) {
                return JSON.stringify({ objDescripcion: $('#descripcion').val(), page: options.page, pageSize: options.pageSize });
            }
        },
        schema: {
            data: "l_MAE_ESTADO_INFRACCION",
            total: "pageSize",
            type: 'json',
            model: {
                fields: {
                    XID_ESTADO_INFRACCION: { type: "string" },
                    DESCRIPCION : { type: "string" },
                    COLOR : { type: "string" },
                    FLG_ESTADO: { type: "boolean" }


                }
            }
        },
        pageSize: 10,
        serverPaging: true,
        serverFiltering: true,
        serverSorting: true
    });

    var grid = $("#gridEstadoInfraccion").kendoGrid({

        dataSource: dataSource,
        scrollable: true,
        pageable: true,
        selectable: "multiple",
        height: 400,
        columns: [
            {
                field: "XID_COLOR_OJO",
                title: "ID_COLOR_OJO",
                hidden: true
            }, {
                field: "DESCRIPCION",
                title: "<div align=center><strong>DESCRIPCION</strong></div>",
                flex: 1
            }, {
                field: "COLOR",
                title: "<div align=center><strong>COLOR</strong></div>",
                template: "<div align='center'><div style='width:30px; background:#=COLOR#'>&nbsp;</div></div>"
            }, {
                field: "FLG_ESTADO",
                title: "<div align=center><strong>ACTIVO</strong></div>",
                template: "# if (FLG_ESTADO == true) {# <input type='checkbox' checked='checked' disabled='disabled'/> # } else {# <input type='checkbox' disabled='disabled'/> #} #",
                width: 150
            }]
    }).data("kendoGrid");

}