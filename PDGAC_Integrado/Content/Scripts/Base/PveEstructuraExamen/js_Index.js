$(function () {
    $FRMSEARCHESTRUCTURAEXAMENPVE = $("#frmSearchEstructuraExamenPve");

    $('[data-toggle="tooltip"]').tooltip();

    buildGridEstructuraExamenPve();

    $("#frmSearchEstructuraExamenPve").submit(function (e) {
        e.preventDefault();
        buildGridEstructuraExamenPve();
    });

    $("#frmSearchEstructuraExamenPve").on("reset", function (e) {
        e.preventDefault();
        $("#DESCRIPCION", $FRMSEARCHESTRUCTURAEXAMENPVE).val("");
        $("#FLG_ESTADO_ACTIVO", $FRMSEARCHESTRUCTURAEXAMENPVE).prop("checked", true);
        buildGridEstructuraExamenPve();
    });
});

function buildGridEstructuraExamenPve() {
    $("#gridEstructuraExamenPve").html("");

    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                dataType: "json",
                url: "/PveEstructuraExamen/AjaxSearchEstructuraExamenPve"
            },
            parameterMap: function (options, operation) {
                return {
                    DESCRIPCION: $("#DESCRIPCION", $FRMSEARCHESTRUCTURAEXAMENPVE).val(),
                    FLG_ESTADO: $("input[name=FLG_ESTADO]:checked", $FRMSEARCHESTRUCTURAEXAMENPVE).val(),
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
                    XID_ESTRUCTURAEXAMEN_PVE: { type: "string" },
                    DESCRIPCION: { type: "string" },
                    ENUNCIADO: { type: "string" },
                    FLG_AUDIO_INTRO: { type: "boolean" },
                    FLG_ESTADO: { type: "boolean" }
                }
            }
        },
        pageSize: 10,
        serverPaging: true
    });

    $("#gridEstructuraExamenPve").kendoGrid({
        dataSource: dataSource,
        scrollable: true,
        pageable: true,
        resizable: true,
        columns: [
            {
                field: "XID_ESTRUCTURA_EXAMEN_PVE",
                title: "XID_ESTRUCTURA_EXAMEN_PVE",
                hidden: true
            }, {

                field: "DESCRIPCION",
                title: "TEST STRUCTURE TITLE",
                width: 200
            }, {

                field: "ENUNCIADO",
                title: "DIRECTIONS",
                width: 200
            }, {
                field: "FLG_ESTADO",
                title: "STATUS",
                template: "# if (FLG_ESTADO == true) {# <input type='checkbox' checked='checked' disabled='disabled'/> # } else {# <input type='checkbox' disabled='disabled'/> #} #",
                width: 100
            },
            {
                title: "<div align=center>ACTIONS</div>",
                template: "<button type='button' data-url='/PveEstructuraExamen/EstructuraExamenPve?XID_ESTRUCTURA_EXAMEN_PVE=#=XID_ESTRUCTURA_EXAMEN_PVE#' class='btn btn-primary btn-sm modalMTC' data-toggle='tooltip' data-placement='bottom' title='Edit Structure'><i class='fa fa-pencil'></i></button> " +
                    "<a href='/PveEstructuraParte/Index?XID_ESTRUCTURA_EXAMEN_PVE=#=XID_ESTRUCTURA_EXAMEN_PVE#' class='btn btn-info btn-sm' data-toggle='tooltip' data-placement='bottom' title='PREGUNTAS DE EXAMEN'><i class='fa fa-cog'></i></a> " +
                    "<a href='/PveRatingForm/Index?XID_ESTRUCTURA_EXAMEN_PVE=#=XID_ESTRUCTURA_EXAMEN_PVE#' class='btn btn-warning btn-sm' data-toggle='tooltip' data-placement='bottom' title='RATING FORM'><i class='fa fa-list'></i></a> " +
                    "<a href='/PveInterRating/Index?XID_ESTRUCTURA_EXAMEN_PVE=#=XID_ESTRUCTURA_EXAMEN_PVE#' class='btn btn-warning btn-sm' data-toggle='tooltip' data-placement='bottom' title='INTER - RATING'><i class='fa fa-table'></i></a>",
                width: 100
            }]
    });
}
