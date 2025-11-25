var total = 0;
var ajaxGrid = function () {
    var initialize = function () {
        var container = $("#ajaxDiv").html("<div></div>");
        var grid = $("div", container);

        var columnOptions = [
            { field: "XID_CARRUSEL_SERVICIO", title: "XID_CARRUSEL_SERVICIO", hidden: true },
            { field: "NOMBRE_IMAGEN", title: "<div style='text-align:center;'><strong>FOTO</strong></div>", width: "200px", template: '<img class="customer-photo" src="/Upload/panel_carrusel?img=#:NOMBRE_IMAGEN#" width="100%"/>' },
            { field: "DESCRIPCION_IMAGEN_ESPANOL", title: "<div style='text-align:center;'><strong>DESCRIPCION ESPAÑOL</strong></div>" },
            { field: "DESCRIPCION_IMAGEN_INGLES", title: "<div style='text-align:center;'><strong>DESCRIPCION INGLES</strong></div>" },
            { field: "ORDEN", title: "<div style='text-align:center;'><strong>ORDEN</strong></div>", width: "100px"},
            { field: "FLG_ESTADO", title: "<div style='text-align:center;'><strong>ACTIVO?</strong></div>", width: "100px", template: "# if (FLG_ESTADO == true) {# <input type='checkbox' checked='checked' disabled='disabled'/> # } else {# <input type='checkbox' disabled='disabled'/> #} #"}
           
        ];

        var gridOptions = {
            dataSource: {
                transport: {
                    read: {
                        url: "/Carrusel/ListarCarrusel",
                        type: "GET",
                        data: function () {
                            return {
                                DESCRIPCION_IMAGEN_ESPANOL: $('#DESCRIPCION_IMAGEN_ESPANOL1').val()
                            };
                        }
                    }
                },
                schema: {
                    data: "DATA",
                    total: "TOTAL"
                },
                requestStart: function () {
                    if (!total) kendo.ui.progress(grid, true);
                },
                requestEnd: function () {
                    if (!total) kendo.ui.progress(grid, false);
                },
                serverPaging: true
            },
            columns: columnOptions,
            selectable: 'simple'
            /*,
            pageable: {
                pageSize: 10
            }*/
        };

        grid.kendoGrid(gridOptions);
    };

    var refresh = function () {
        var grid = $("#ajaxDiv>div");

        if (grid.length < 1) {
            return;
        }

        var records = grid.data("kendoGrid").dataSource;

        total = records.total();

        records.page(1);
    };

    return {
        Initialize: initialize,
        Refresh: refresh
    }
}();

$(function () {


    ajaxGrid.Initialize();

    $("#ListPanel").submit(function (e) {
        e.preventDefault();
        $.ajax({
            dataType: "json",
            url: "/TramiteOnline/TestConnection",
            success: function (data) {
                ajaxGrid.Refresh();
            }
        });
    });


    $("#btnRepeat").on("click", function (e) {
        e.preventDefault();

        $('#DESCRIPCION_IMAGEN_ESPANOL1').val("");

        $.ajax({
            dataType: "json",
            url: "/TramiteOnline/TestConnection",
            success: function (data) {
                ajaxGrid.Refresh();
            }
        });
    });



    $("#btnNuevo").click(function () {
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


    $("#btnModificar").click(function () {

        $("#divError").hide();

        var grid = $("#ajaxDiv>div").data("kendoGrid");
        var selectedItem = grid.dataItem(grid.select());

        if (selectedItem == null) return bootbox.alert("Seleccione un registro de la tabla");

        var url = $("#btnModificar").attr("data-url") + '?Index=' + selectedItem.XID_CARRUSEL_SERVICIO;

        console.log(url);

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


    });
