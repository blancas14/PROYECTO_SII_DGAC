$(function () {
    $("#frmSearchTurnoExamTeoricoRPASPve");

    $('[data-toggle="tooltip"]').tooltip();

    buildGridTurnoExamTeoricoRPASPve();

    $("#frmSearchTurnoExamTeoricoRPASPve").submit(function (e) {
        e.preventDefault();
        buildGridTurnoExamTeoricoRPASPve();
    });

    $("#frmSearchTurnoExamTeoricoRPASPve").on("reset", function (e) {
        e.preventDefault();
        $("#FLG_ESTADO_ACTIVO").prop("checked", true);
        buildGridTurnoExamTeoricoRPASPve();
    });
});

function buildGridTurnoExamTeoricoRPASPve() {
    $("#gridTurnoExamTeoricoRPASPve").html("");

    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                dataType: "json",
                url: "/PveTurnoExamTeoricoRPAS/AjaxSearchTurnoExamTeoricoRPASPve"
            },
            parameterMap: function (options, operation) {
                return {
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
                    XID_TURNO_EXAMEN_PVE: { type: "string" },
                    HORA_INICIAL: { type: "string" },
                    HORA_FINAL: { type: "string" },
                    TIEMPO_TOTAL: { type: "number" },
                    CAPACIDAD: { type: "number" },
                    FLG_ESTADO: { type: "boolean" }
                }
            }
        },
        pageSize: 10,
        serverPaging: true
    });

    $("#gridTurnoExamTeoricoRPASPve").kendoGrid({
        dataSource: dataSource,
        scrollable: true,
        pageable: true,
        resizable: true,
        columns: [
            {
                field: "XID_TURNO_EXAMEN_PVE",
                title: "XID_TURNO_EXAMEN_PVE",
                hidden: true
            }, {
                field: "HORA_INICIAL",
                title: "TURNO",
                template: "<span class='label label-primary lb-md'>#=HORA_INICIAL#</span> &nbsp;<i class='fa fa-clock-o'></i> <span class='label label-primary lb-md'>#=HORA_FINAL#</span>",
                width: 200
            }, {
                field: "TIEMPO_TOTAL",
                title: "DURACIÓN",
                width: 100
            }, {
                field: "CAPACIDAD",
                title: "CAPACIDAD",
                width: 100
            }, {
                field: "FLG_ESTADO",
                title: "ESTADO",
                template: "# if (FLG_ESTADO == true) {# <input type='checkbox' checked='checked' disabled='disabled'/> # } else {# <input type='checkbox' disabled='disabled'/> #} #",
                width: 100
            },
            {
                title: "<div align=center>ACCIONES</div>",
                template: "<button type='button' data-url='/PveTurnoExamTeoricoRPAS/TurnoExamTeoricoRPASPve?XID_TURNO_EXAMEN_PVE=#=XID_TURNO_EXAMEN_PVE#' class='btn btn-primary btn-sm modalMTC' data-toggle='tooltip' data-placement='bottom' title='EDITAR TURNO'><i class='fa fa-pencil'></i></button> ",
                width: 100
            }]
    });
}
