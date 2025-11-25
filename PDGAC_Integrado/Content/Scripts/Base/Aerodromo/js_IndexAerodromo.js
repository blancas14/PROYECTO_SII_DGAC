var total = 0;
var ajaxGrid = function () {
    var initialize = function () {
        var container = $("#GridAerodromo").html("<div></div>");
        var grid = $("div", container);

        var columnOptions = [
            { field: "XAERODROMO", hidden: true },
            { field: "OACI", title: "<div style='text-align:center;'><strong>OACI</strong></div>", media: "(min-width: 850px)", width: "70px" },
            { field: "IATA", title: "<div style='text-align:center;'><strong>IATA</strong></div>", media: "(min-width: 850px)", width: "70px" },
            { field: "DESCRIPCION", title: "<div style='text-align:center;'><strong>AERÓDROMO</strong></div>", media: "(min-width: 450px)",width: "250px" },
            {
                field: "FLG_ESTADO", width: "110px", title: "<div style='text-align:center;'><strong>ACTIVO</strong></div>",
                template: "# if (FLG_ESTADO == true) {# <input type='checkbox' checked='checked' disabled='disabled'/> # } else {# <input type='checkbox' disabled='disabled'/> #} #",
                width: "75px",
                media: "(min-width: 850px)"
            },
            {
                title: "",
                width: "85px",
                template: "<div align='center'>" +
                            //"<a title='Editar Aeródromo' data-url='/Aerodromo/Aerodromo?Index=#:XAERODROMO#' role='button' class='btn btn-primary btn-sm modalMTC'><span class='fa fa-pencil'></span> </a>&nbsp;" +
                            "<a title='Ver Característica del Aeródromo' href='/Aerodromo/CaracteristicaAerodromo?Index=#:XAERODROMO#' role='button' class='btn btn-primary btn-sm '><span class='fa fa-search'></span> </a>" +
                          "</div>"
            }
        ];

        var gridOptions = {
            dataSource: {
                transport: {
                    read: {
                        url: "/Aerodromo/ListarAerodromoMapa",
                        type: "GET",
                        data: function () {
                            return {
                                XDEPARTAMENTO: $('#X_DEPARTAMENTO').val(),
                                DESCRIPCION: $('#DESCRIPCION').val(),
                                OACI: $('#OACI').val(),
                                XTIPOAERODROMO: $("#XTIPOAERODROMO").data("kendoComboBox").value(),
                                FLG_ESTADO: $('#FLG_ACTIVO').is(':checked') == true ? true : false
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
            //selectable: 'simple',
            pageable: {
                pageSize: 10
            }
        };

        grid.kendoGrid(gridOptions);
    };

    var refresh = function () {
        var grid = $("#GridAerodromo>div");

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
    
    $('#FLG_ACTIVO').bootstrapToggle({
        on: 'Activo',
        off: 'Inactivo',
        size : 'mini'
    });
    
    //XTIPOAERODROMO

    $("#XTIPOAERODROMO").css("width", "100%").kendoComboBox({
        placeholder: "[TODOS]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains"
    });

    ajaxGrid.Initialize();

    $("#BusquedaAerodromo").submit(function (e) {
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

        $("#DESCRIPCION").val('');
        $("#XTIPOAERODROMO").data("kendoComboBox").value('')
        $("#OACI").val('');

        $.ajax({
            dataType: "json",
            url: "/TramiteOnline/TestConnection",
            success: function (data) {
                ajaxGrid.Refresh();
            }
        });
    });

    
    $("#FLG_ACTIVO").change(function () {
        ajaxGrid.Refresh();
    });

});