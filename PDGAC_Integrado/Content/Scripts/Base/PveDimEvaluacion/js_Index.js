$(function () {
    $('[data-toggle="tooltip"]').tooltip();

    buildGridDimEvaluacionPve();

    $("#frmSearchDimEvaluacionPve").submit(function (e) {
        e.preventDefault();
        buildGridDimEvaluacionPve();
    });

    $("#frmSearchDimEvaluacionPve").on("reset", function (e) {
        e.preventDefault();
        $("#DESCRIPCION").val("");
        $("#FLG_ESTADO_ACTIVO").prop("checked", true);
        buildGridDimEvaluacionPve();
    });
});

function buildGridDimEvaluacionPve() {
    $("#gridDimEvaluacionPve").html("");

    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                dataType: "json",
                url: "/PveDimEvaluacion/AjaxSearchDimEvaluacionPve"
            },
            parameterMap: function (options, operation) {
                return {
                    DESCRIPCION: $("#DESCRIPCION").val(),
                    FLG_ESTADO: $("input[name=FLG_ESTADO]:checked").val(),
                    NumPag: options.page,
                    CantRegxPag: options.pageSize
                };
            }
        },
        schema: {
            data: "Data",
            total: "TotalVirtual",
            model: {
                fields: {
                    XID_DIM_EVALUACION_PVE: { type: "string" },
                    DESCRIPCION: { type: "string" },
                    COLOR_FONDO: { type: "string" },
                    FLG_ESTADO: { type: "boolean" }
                }
            }
        },
        pageSize: 10,
        serverPaging: true
    });

    $("#gridDimEvaluacionPve").kendoGrid({
        dataSource: dataSource,
        scrollable: true,
        pageable: true,
        resizable: true,
        columns: [
            {
                field: "XID_DIM_EVALUACION_PVE",
                title: "XID_DIM_EVALUACION_PVE",
                hidden: true
            }, {

                field: "DESCRIPCION",
                title: "DIMENSIÓN",
                width: 200
            }, {

                field: "COLOR_FONDO",
                title: "COLOR",
                template: "<span class='dot dot-lg' style='background-color: #=COLOR_FONDO#'></span>",
                width: 80
            }, {
                field: "FLG_ESTADO",
                title: "ESTADO",
                template: "# if (FLG_ESTADO == true) {# <input type='checkbox' checked='checked' disabled='disabled'/> # } else {# <input type='checkbox' disabled='disabled'/> #} #",
                width: 80
            },
            {
                title: "<div align=center>ACCIONES</div>",
                template: "<button type='button' data-url='/PveDimEvaluacion/DimEvaluacionPve?XID_DIM_EVALUACION_PVE=#=XID_DIM_EVALUACION_PVE#' class='btn btn-primary btn-sm modalMTC' data-toggle='tooltip' data-placement='bottom' title='EDITAR DIMENSIÓN'><i class='fa fa-pencil'></i></button> ",
                width: 80
            }]
    });
}
