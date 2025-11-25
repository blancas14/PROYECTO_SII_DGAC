$(document).ready(function () {
    $(window).load(function () {

      
        cargarGridFabricantePA('');

        /*$("#btnBuscarFabricante").click(function () {
            cargarGridFabricantePA('');

        });
        */
        $("#btnLimpiarFabricante").click(function () {
            $("#txtfiltro").val('');
            cargarGridFabricantePA('');
        });

        /*BUSQUEDA RAPIDA*/
        $('#txtfiltro').typeahead({
            source: function (query, process) {

                return $.ajax({
                    datatype: 'json',
                    //url: '/CargaReportesRai/ListaMatricula',
                    url: '/FabricantePA/ListarFabricante',
                    type: 'GET',
                    contentType: "application/json",
                    data: { Filtro: query},
                    success: function (data) {
                        var dato = [];
                        $.each(data.l_Autocomplete, function (index, item) {
                            dato.push({
                                label: item.label,
                                value: item.value
                            });

                        });
                        return process(dato);
                    }
                });

            },
            displayText: function (item) { return item.label; },
            afterSelect: function (item) {
                var _string = item.label;
                cargarGridFabricantePA(_string);
            }
        });

        $('#txtfiltro').keypress(function (e) {
            if (e.keyCode == 13 && $.trim($(this).val().length==0)) {
                cargarGridFabricantePA('');;
            }
        });



        $("#addNewFabricantePA").click(function () {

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

        $("#addModifyFabricantePA").click(function () {


            var dataDetalleFabricantePA = $("#gridFabricantePA").data("kendoGrid");
            var itemDataFabricantePA = dataDetalleFabricantePA.dataItem(dataDetalleFabricantePA.select());
            if (itemDataFabricantePA != undefined) {

                var url = $(this).attr('data-url') + '?Index=' + itemDataFabricantePA.XFABRICANTEPA;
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

function cargarGridFabricantePA(string) {

    $("#gridFabricantePA").html('');


    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                type: "POST",
                url: "/FabricantePA/ListarFabricantePA",
                contentType: "application/json",
                dataType: 'json'
            },
            parameterMap: function (options, operation) {
                return JSON.stringify({ objDescripcion: string, page: options.page, pageSize: options.pageSize });
            }
        },
        schema: {
            data: "l_GENM_FABRICANTE_PA",
            total: "pageSize",
            type: 'json',
            model: {
                fields: {
                    XFABRICANTEPA: { type: "string" },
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

    var grid = $("#gridFabricantePA").kendoGrid({

        dataSource: dataSource,
        scrollable: true,
        pageable: true,
        selectable: true,
        //height: 400,
        columns: [
            {
                field: "XFABRICANTEPA",
                title: "ID_FABRICANTE_PA",
                hidden: true
            }, {
                field: "DESCRIPCION",
                title: "<div style='text-align:center;'><strong>DESCRIPCIÓN</strong></div>",
                flex: 1
            }, {
                field: "FLG_ESTADO",
                title: "<div style='text-align:center;'><strong>ACTIVO ?</strong></div>",
                template: "# if (FLG_ESTADO == true) {# <input type='checkbox' checked='checked' disabled='disabled'/> # } else {# <input type='checkbox' disabled='disabled'/> #} #",
                width: 150
            }]
    }).data("kendoGrid");

}