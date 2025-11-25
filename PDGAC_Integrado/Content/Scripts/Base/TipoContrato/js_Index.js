$(document).ready(function () {
    $(window).load(function () {

        $("#descripcion").focus();

        cargarGridRegistro();

        $("#btnBuscar").click(function () {
            cargarGridRegistro();

        });

        $("#btnLimpiar").click(function () {
            $("#descripcion").val('');
            $("#descripcion").focus();

            cargarGridRegistro();
        });



        $("#addNewRegistro").click(function () {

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

        $("#addModifyRegistro").click(function () {


            var dataDetalle = $("#gridRegistro").data("kendoGrid");
            var itemData = dataDetalle.dataItem(dataDetalle.select());
            if (itemData != undefined) {

                var url = $(this).attr('data-url') + '?Index=' + itemData.XID_TIPO_CONTRATO;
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

function cargarGridRegistro() {

    $("#gridRegistro").html('');


    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                type: "POST",
                url: "/TipoContrato/ListarTipoContrato",
                contentType: "application/json",
                dataType: 'json'
            },
            parameterMap: function (options, operation) {
                return JSON.stringify({ objDescripcion: $('#descripcion').val(), page: options.page, pageSize: options.pageSize });
            }
        },
        schema: {
            data: "l_REGISTRO",
            total: "pageSize",
            type: 'json',
            model: {
                fields: {
                    XID_TIPO_CONTRATO: { type: "string" },
                    CONDICION_LABORAL: { type: "string" },
                    XID_TIPO_CONTRATO: { type: "string" },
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

    var grid = $("#gridRegistro").kendoGrid({

        dataSource: dataSource,
        scrollable: true,
        pageable: true,
        selectable: true,
        //height: 400,
        columns: [
            {
                field: "XID_TIPO_CONTRATO",
                title: "ID_TIPO_CONTRATO",
                hidden: true
            }, {
                field: "CONDICION_LABORAL",
                title: "CONDICIÓN LABORAL",
                flex: 1
            }, {
                field: "XID_TIPO_CONTRATO",
                title: "ID_TIPO_CONTRATO",
                hidden: true
            }, {
                field: "DESCRIPCION",
                title: "TIPO DE CONTRATO",
                flex: 1
            }, {
                field: "FLG_ESTADO",
                title: "ESTADO",
                template: "# if (FLG_ESTADO == true) {# <span class='badge badge-success'>Activo</span> # } else {# <span class='badge badge-light'>Inactivo</span> #} #",
                width: 150
            }, {
                field: "FLG_VACACIONES",
                title: "CONTEMPLA<br>VACACIONES?",
                template: "# if (FLG_VACACIONES == true) {#<div align='center'> <input type='checkbox' checked='checked' disabled='disabled'/></div> # } else {# <div align='center'><input type='checkbox' disabled='disabled'/></div> #} #",
                width: 150
            }]
    }).data("kendoGrid");

}