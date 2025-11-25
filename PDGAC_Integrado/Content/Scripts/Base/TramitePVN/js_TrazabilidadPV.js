
var total = 0;
var ajaxGrid = function () {
    var initialize = function () {
        var container = $("#divAcciones").html("<div></div>");
        var grid = $("div", container);

        var columnOptions = [
            { field: "XID_PASO_PERMISO_AUT", hidden: true },
            { field: "XCONT_PERMISO", hidden: true },
            { field: "STR_FEC_REG", hidden: true },
            { field: "FLG_DERIVADO", hidden: true },
            { field: "X_PASO", title: "N° Paso", width: "70px" },
            {
                width: 50,
                template: templateSituacion
            },
            { field: "DESC_PASO", title: "Situación", width: "170px" },
            { field: "LOGIN", title: "Usuario", width: "120px" },
            {
                field: "FEC_REG", title: "Fecha de <br>Registro", width: "170px", type: "date",
                format: "{0:dd-MM-yyyy HH:mm tt}"
            },
            { field: "OBS_PASO", title: "Observación", width: "300px" },
            {
                title: ""
                , width: "90px"
                , template: '<div align="center"># if (FLG_DERIVADO == true) {# <a title="Ver detalle de la derivación" data-url="/TramitePVN/HDerivarPVN?XID_PERMISO_VUELO=' + $("#XID_PERMISO_VUELO").val() + '&XID_PASO_PERMISO_AUT=#:XID_PASO_PERMISO_AUT#&DateDeriva=#:STR_FEC_REG#" class="btn btn-primary btn-xs modalMTC"><span  class="fa fa-search"></span>Ver detalle</a># }else if(FLG_APROBADO==true){#  <a title="Imprimir Solicitud" data-url="/TramitePVN/DownloadSolicitudPV?XCONT_PERMISO=#:XCONT_PERMISO#" class="btn btn-xs btn-secundary modalMTC" ><span class="fa fa-print"></span>&nbsp;Solicitud</a>  #}#</div>'

            }
        ];

        var gridOptions = {
            dataSource: {
                transport: {
                    read: {
                        url: "/TramitePVN/ListarAccionesPV",
                        type: "GET",
                        data: function () {
                            return {
                                XID_PERMISO_VUELO: $("#XID_PERMISO_VUELO").val(),
                                XCONT_PERMISO: $("#XCONT_PERMISO").val()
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
            pageable: {
                pageSize: 10
            }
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

function templateSituacion(dataItem) {

    var cell = "";
    var item = "";
    var item = "<span class='badge' style='background-color:" + dataItem.COLOR_PASO + " '>&nbsp;&nbsp;</span>";
    cell += item;
    return cell;
};

$(function () {

    

    ajaxGrid.Initialize();

    $("#btnReturn").on("click", function (e) {
        e.preventDefault();
        $(location).attr("href", "Index");

    });

    

});

