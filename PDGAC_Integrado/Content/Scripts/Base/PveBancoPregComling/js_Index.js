$(function () {
    $('[data-toggle="tooltip"]').tooltip();

    buildGridBancoPregComlingPve();

    $("#frmSearchBancoPregComlingPve").submit(function (e) {
        e.preventDefault();
        buildGridBancoPregComlingPve();
    });

    $("#frmSearchBancoPregComlingPve").on("reset", function (e) {
        e.preventDefault();
        $("#PREGUNTA_1").val("");
        $("#FLG_ESTADO_ACTIVO").prop("checked", true);
        buildGridBancoPregComlingPve();
    });
});

function buildGridBancoPregComlingPve() {
    $("#gridBancoPregComlingPve").html("");
    
    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                dataType: "json",
                url: "/PveBancoPregComLing/AjaxSearchBancoPregComlingPve"
            },
            parameterMap: function (options, operation) {
                return {
                    PREGUNTA_1: $("#PREGUNTA_1").val(),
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
                    XID_BANCO_PREG_COMLING_PVE: { type: "string" },
                    PREGUNTA_1: { type: "string" },
                    PREGUNTA_2: { type: "string" },
                    PREGUNTA_3: { type: "string" },
                    PREGUNTA_4: { type: "string" },                                        
                    PUNTAJE: { type: "number" },    
                    TIEMPO_RESPUESTA: { type: "number" },    
                    FLG_ESTADO: { type: "boolean" }
                }
            }
        },
        pageSize: 10,
        serverPaging: true
    });

    $("#gridBancoPregComlingPve").kendoGrid({
        dataSource: dataSource,
        scrollable: true,
        pageable: true,
        resizable: true,
        columns: [
            {
                field: "XID_BANCO_PREG_COMLING_PVE",
                title: "XID_BANCO_PREG_COMLING_PVE",
                hidden: true
            }, {
                field: "PREGUNTA_1",
                title: "PREGUNTA 1",
                template: kendo.template($("#templatepPregunta1").html()),
                width: 100
            }, {
                field: "PREGUNTA_2",
                title: "PREGUNTA 2",
                template: kendo.template($("#templatepPregunta2").html()),
                width: 100
            }, {
                field: "PREGUNTA_3",
                title: "PREGUNTA 3",
                template: kendo.template($("#templatepPregunta3").html()),
                width: 100
            }, {
                field: "PREGUNTA_4",
                title: "PREGUNTA 4",
                template: kendo.template($("#templatepPregunta4").html()),
                width: 100
            }, {
                field: "PUNTAJE",
                title: "PUNTAJE",
                width: 50
            }, {
                field: "TIEMPO_RESPUESTA",
                title: "TIEMPO RESPUESTA",
                width: 50
            }, {
                field: "FLG_ESTADO",
                title: "ESTADO",
                template: "# if (FLG_ESTADO == true) {# <input type='checkbox' checked='checked' disabled='disabled'/> # } else {# <input type='checkbox' disabled='disabled'/> #} #",
                width: 50
            }, {
                title: "<div align=center>ACCIONES</div>",
                template: "<button type='button' data-url='/PveBancoPregComLing/BancoPregComlingPve?XID_BANCO_PREG_COMLING_PVE=#=XID_BANCO_PREG_COMLING_PVE#' class='btn btn-primary btn-sm modalMTC' data-toggle='tooltip' data-placement='bottom' title='Editar Pregunta'><i class='fa fa-pencil'></i></button> ",
                width: 50
            }]    
    });
}
