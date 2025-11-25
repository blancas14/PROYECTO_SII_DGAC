$(document).ready(function () {
    $(window).load(function () {


        cargarGridTipoServicioPA('');

        $("#btnBuscar").click(function () {

            cargarGridTipoServicioPA($("#txtfiltro").val());

        });

        $("#btnLimpiar").click(function () {
            $("#txtfiltro").val('');

            cargarGridTipoServicioPA('');
        });

        $("#btnNewTipoServicio").click(function () {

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

        $("#addModifyTipoServicioPA").click(function () {


            var dataDetalleModeloPA = $("#gridTipoServicioPA").data("kendoGrid");
            var itemDataModeloPA = dataDetalleModeloPA.dataItem(dataDetalleModeloPA.select());
            if (itemDataModeloPA != undefined) {

                var url = $(this).attr('data-url') + '?IDTIPOSERVICIOPA=' + itemDataModeloPA.XTIPOSERVICIOPA;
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


    /*BUSQUEDA RAPIDA*/
    $('#txtfiltro').typeahead({
        source: function (query, process) {

            return $.ajax({
                datatype: 'json',

                url: '/TipoServicioPA/ListarTipoServicioPAA',
                type: 'GET',
                contentType: "application/json",
                data: { Filtro: query},
                success: function (data) {
                    var dato = [];
                    $.each(data.l_Autocomplete, function (index, item) {
                        dato.push({
                            label: item.label,
                            value: item.label
                        });

                    });
                    return process(dato);
                }
            });

        },
        displayText: function (item) { return item.label; },
        afterSelect: function (item) {
            var _string = item.label;
            cargarGridTipoServicioPA(_string);
        }
    });

    $('#txtfiltro').keypress(function (e) {
        if (e.keyCode == 13 && $.trim($(this).val().length == 0)) {
            cargarGridTipoServicioPA('');
        }
    });


});


function cargarGridTipoServicioPA(string) {

    $("#gridTipoServicioPA").html('');


    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                type: "POST",
                url: "/TipoServicioPA/ListarTipoServicioPA",
                contentType: "application/json",
                dataType: 'json'
            },
            parameterMap: function (options, operation) {
                return JSON.stringify({ objDescripcion: string, page: options.page, pageSize: options.pageSize });
            }
        },
        schema: {
            data: "l__MAE_TIPO_SERVICIO_PA",
            total: "pageSize",
            type: 'json',
            model: {
                fields: {
                    XTIPOSERVICIOPA: { type: "string" },
                    DESCRIPCION: { type: "string" },
                    FLG_ESTADO: { type: "boolean" }


                }
            }
        },
        pageSize: 15,
        serverPaging: true,
        serverFiltering: true,
        serverSorting: true
    });

    var grid = $("#gridTipoServicioPA").kendoGrid({

        dataSource: dataSource,
        scrollable: true,
        pageable: true,
        selectable: true,
        //height: 400,
        columns: [
            {
                field: "XTIPOSERVICIOPA",
                title: "XTIPOSERVICIOPA",
                hidden: true
            }, {
                field: "DESCRIPCION",
                title: "<div style='text-align:center;'><strong>DESCRIPCION</strong></div>",
                flex: 1
            }, {
                field: "FLG_ESTADO",
                title: "<div style='text-align:center;'><strong>ACTIVO ?</strong></div>",
                template: "# if (FLG_ESTADO == true) {# <input type='checkbox' checked='checked' disabled='disabled'/> # } else {# <input type='checkbox' disabled='disabled'/> #} #",
                width: 150
            }]
    }).data("kendoGrid");

}

