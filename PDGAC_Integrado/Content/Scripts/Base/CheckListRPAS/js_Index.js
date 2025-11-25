$(document).ready(function () {
    $(window).load(function () {

        $("#Codigo").focus();

        cargarGrid();

        $("#btnBuscar").click(function () {
            cargarGrid();

        });

        $("#btnLimpiar").click(function () {
            $("#Codigo").val('');
            $("#Ntc").val('');
            $("#Codigo").focus();

            cargarGrid();
        });



        $("#addNew").click(function () {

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

        $("#btnViewLista").click(function () {


            var dataDetalle = $("#gridFormato").data("kendoGrid");
            var itemData = dataDetalle.dataItem(dataDetalle.select());
            if (itemData != undefined) {

                var url = $(this).attr('data-url') + '?Index=' + itemData.XID_FORMATO_LISTA;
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

        $("#addModify").click(function () {


            var dataDetalle = $("#gridFormato").data("kendoGrid");
            var itemData = dataDetalle.dataItem(dataDetalle.select());
            if (itemData != undefined) {

                var url = $(this).attr('data-url') + '?Index=' + itemData.XID_FORMATO_LISTA;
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

function cargarGrid() {

    $("#gridFormato").html('');


    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                type: "POST",
                url: "/CheckListRPAS/ListarFormato",
                contentType: "application/json",
                dataType: 'json'
            },
            parameterMap: function (options, operation) {
                return JSON.stringify({ Codigo: $('#Codigo').val(), Ntc: $('#Ntc').val(), page: options.page, pageSize: options.pageSize });
            }
        },
        schema: {
            data: "l_GENM_FORMATO_LISTA",
            total: "pageSize",
            type: 'json',
            model: {
                fields: {
                    XID_FORMATO_LISTA: { type: "string" },
                    CODIGO: { type: "string" },
                    NTC: { type: "string" },
                    FEC_APRUEBA: { type: "date" },
                    FLG_ESTADO: { type: "boolean" },
                    FLG_ACTIVO: { type: "boolean" }

                }
            }
        },
        pageSize: 10,
        serverPaging: true,
        serverFiltering: true,
        serverSorting: true
    });

    var grid = $("#gridFormato").kendoGrid({

        dataSource: dataSource,
        scrollable: true,
        pageable: true,
        selectable: "simple",
        //height: 400,
        columns: [
            {
                field: "XID_FORMATO_LISTA",
                title: "ID_FORMATO_LISTA",
                hidden: true
            }, {
                field: "CODIGO",
                title: "CODIGO",
                width: 200
            }, {
                field: "NTC",
                title: "NTC",
                width: 150
            }, {
                field: "FEC_APRUEBA",
                title: "F. APRUEBA",
                format: "{0:dd/MM/yyyy}",
                width: 150
            }, {
                field: "FLG_ACTIVO",
                title: "ACTIVO",
                template: "# if (FLG_ACTIVO == true) {# <span class='badge badge-success'>VIGENTE</span> # } else {# <span class='badge badge-light'>HISTÓRICO</span> #} #",
                width: 150
            }]
    }).data("kendoGrid");

}