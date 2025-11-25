$(document).ready(function () {
    $(window).load(function () {

        $(".KendoComboBox").css("width", "100%").kendoComboBox();


        $("#descripcion").focus();

        cargarGridTipoInfraccion();

        $("#btnBuscarTipoInfraccion").click(function () {
            cargarGridTipoInfraccion();

        });

        $("#cmbEntries").change(function () {
            cargarGridTipoInfraccion();

        });

        $("#btnLimpiarTipoInfraccion").click(function () {
            $("#descripcion").val('');
            $("#descripcion").focus();

            cargarGridTipoInfraccion();
        });



        $("#addNewTipoInfraccion").click(function () {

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

        $("#addModifyTipoInfraccion").click(function () {


            var dataDetalleTipoInfraccion = $("#gridTipoInfraccion").data("kendoGrid");
            var itemDataTipoInfraccion = dataDetalleTipoInfraccion.dataItem(dataDetalleTipoInfraccion.select());
            if (itemDataTipoInfraccion != undefined) {

                var url = $(this).attr('data-url') + '?Index=' + itemDataTipoInfraccion.XID_TIPO_INFRACCION;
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

function cargarGridTipoInfraccion() {

    $("#gridTipoInfraccion").html('');

    var paginado = parseInt($("#cmbEntries").val());

    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                type: "POST",
                url: "/TipoInfraccion/ListarTipoInfraccion",
                contentType: "application/json",
                dataType: 'json'
            },
            parameterMap: function (options, operation) {
                return JSON.stringify({
                    objDescripcion: $('#descripcion').val(), page: options.page, pageSize: options.pageSize
                });
            }
        },
        schema: {
            data: "l_MAE_TIPO_INFRACCION",
            total: "pageSize",
            type: 'json',
            model: {
                fields: {
                    XID_TIPO_INFRACCION: { type: "string" },
                    DESCRIPCION: { type: "string" },
                    FLG_ESTADO: { type: "boolean" }
                }
            }
        },
        pageSize: paginado,
        serverPaging: true,
        serverFiltering: true,
        serverSorting: true
    });

    var grid = $("#gridTipoInfraccion").kendoGrid({

        dataSource: dataSource,
        scrollable: true,
        pageable: true,
        selectable: "multiple",
        //height: 400,
        columns: [
            {
                field: "XID_TIPO_INFRACCION",
                title: "ID_TIPO_INFRACCION",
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