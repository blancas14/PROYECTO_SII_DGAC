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

                var url = $(this).attr('data-url') + '?Index=' + itemData.XID_ESFERA_INSTRUCCION;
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
                url: "/EsferaInstruccion/ListarInstruccion",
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
                    XID_ESFERA_INSTRUCCION: { type: "string" },
                    DESCRIPCION: { type: "string" },
                    ABREVIATURA: { type: "string" },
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
                field: "XID_ESFERA_INSTRUCCION",
                title: "ID_ESFERA_INSTRUCCION",
                hidden: true
            }, {
                field: "DESCRIPCION",
                title: "GRADO DE INSTRUCCIÓN",
                flex: 1
            }, {
                field: "ABREVIATURA",
                title: "ABREVIATURA",
                flex: 1
            }, {
                field: "FLG_ESTADO",
                title: "ESTADO",
                template: "# if (FLG_ESTADO == true) {# <span class='badge badge-success'>Activo</span> # } else {# <span class='badge badge-light'>Inactivo</span> #} #",
                width: 150
            }]
    }).data("kendoGrid");

}