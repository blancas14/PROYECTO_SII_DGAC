$(function () {
    $('[data-toggle="tooltip"]').tooltip();

    buildGridScoreComlingPve();

    $("#frmSearchScoreComlingPve").submit(function (e) {
        e.preventDefault();
        buildGridScoreComlingPve();
    });

    $("#frmSearchScoreComlingPve").on("reset", function (e) {
        e.preventDefault();
        $("#DESCRIPCION").val("");
        $("#FLG_ESTADO_ACTIVO").prop("checked", true);
        buildGridScoreComlingPve();
    });
});

function buildGridScoreComlingPve() {
    $("#gridScoreComlingPve").html("");

    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                dataType: "json",
                url: "/PveScoreComling/AjaxSearchScoreComlingPve"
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
                    RANGO_MIN: { type: "number" },
                    RANGO_MAX: { type: "number" },
                    COLOR_FONDO: { type: "string" },
                    FLG_ESTADO: { type: "boolean" }
                }
            }
        },
        pageSize: 10,
        serverPaging: true
    });

    $("#gridScoreComlingPve").kendoGrid({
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
                title: "NIVEL",
                width: 80
            }, {

                field: "RANGO_MIN",
                title: "VALOR MINIMO",
                width: 80
            }, {

                field: "RANGO_MAX",
                title: "VALOR MÁXIMO",
                width: 80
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
                template: "<button type='button' data-url='/PveScoreComling/ScoreComlingPve?XID_SCORE_COMLING_PVE=#=XID_SCORE_COMLING_PVE#' class='btn btn-primary btn-sm modalMTC' data-toggle='tooltip' data-placement='bottom' title='EDITAR DIMENSIÓN'><i class='fa fa-pencil'></i></button> ",
                width: 80
            }]
    });
}
