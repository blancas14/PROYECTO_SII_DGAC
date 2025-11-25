$(document).ready(function () {
    $(window).load(function () {

        $("#descripcion").focus();

        cargarGridAlertaJIAC();

        $("#btnBuscaralerta").click(function () {
            cargarGridAlertaJIAC();

        });

        $("#btnLimpiaralerta").click(function () {
            $("#descripcion").val('');
            $("#descripcion").focus();

            cargarGridAlertaJIAC();
        });



        $("#addNewAlertaJIAC").click(function () {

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

        $("#addModifyAlertaJIAC").click(function () {


            var dataDetalleEstadoInfraccion = $("#gridAlertaJIAC").data("kendoGrid");
            var itemDataEstadoInfraccion = dataDetalleEstadoInfraccion.dataItem(dataDetalleEstadoInfraccion.select());
            if (itemDataEstadoInfraccion != undefined) {

                var url = $(this).attr('data-url') + '?Index=' + itemDataEstadoInfraccion.XID_ALERTA;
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
            if (e.keyCode == 13 && $(this).val().trim().length>0) {
                cargarGridAlertaJIAC();
            }
        });


    });
});

function cargarGridAlertaJIAC() {

    $("#gridAlertaJIAC").html('');


    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                type: "POST",
                url: "/AlertaJIAC/ListarAlertaJIAC",
                contentType: "application/json",
                dataType: 'json'
            },
            parameterMap: function (options, operation) {
                return JSON.stringify({ objDescripcion: $('#descripcion').val(), page: options.page, pageSize: options.pageSize });
            }
        },
        schema: {
            data: "l_GENM_ALERTA_JIAC",
            total: "pageSize",
            type: 'json',
            model: {
                fields: {
                    XID_ALERTA: { type: "string" },
                    DESCRIPCION: { type: "string" },
                    COLOR: { type: "string" },
                    FLG_CORREO: { type: "boolean" },
                    FLG_ESTADO: { type: "boolean" }


                }
            }
        },
        pageSize: 10,
        serverPaging: true,
        serverFiltering: true,
        serverSorting: true
    });

    var grid = $("#gridAlertaJIAC").kendoGrid({

        dataSource: dataSource,
        scrollable: true,
        pageable: true,
        selectable: "simple",
        columns: [
            {
                field: "XID_ALERTA",
                title: "ID_ALERTA",
                hidden: true
            }, {
                field: "DESCRIPCION",
                title: "<div style='text-align: center;'><strong>DESCRIPCIÓN</strong></div>",
                width: 400
            }, {
                field: "COLOR",
                title: "<div style='text-align: center;'><strong>COLOR</strong></div>",
                template: '<div style="width:30px;background:#=COLOR#">&nbsp;</div>',
                width: 150
            }, {
                field: "FLG_CORREO",
                title: "<div style='text-align: center;'><strong>NOTIFICACIÓN <br>AL CORREO</strong></div>",
                template: "# if (FLG_CORREO == true) {# <input type='checkbox' checked='checked' disabled='disabled'/> # } else {# <input type='checkbox' disabled='disabled'/> #} #",
                width: 150
            }, {
                field: "FLG_ESTADO",
                title: "<div style='text-align: center;'><strong>ACTIVO</strong></div>",
                template: "# if (FLG_ESTADO == true) {# <input type='checkbox' checked='checked' disabled='disabled'/> # } else {# <input type='checkbox' disabled='disabled'/> #} #",
                width: 150
            }]
    }).data("kendoGrid");

}