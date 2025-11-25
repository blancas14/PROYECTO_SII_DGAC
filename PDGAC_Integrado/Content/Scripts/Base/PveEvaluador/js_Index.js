$(function () {
    $('[data-toggle="tooltip"]').tooltip();

    $("#ID_TIPO_EVALUADOR_PVE").css("width", "100%").kendoDropDownList();

    buildGridEvaluadorPve();

    $("#frmSearchEvaluadorPve").submit(function (e) {
        e.preventDefault();
        buildGridEvaluadorPve();
    });

    $("#frmSearchEvaluadorPve").on("reset", function (e) {
        e.preventDefault();
        $("#ID_TIPO_EVALUADOR_PVE").data("kendoDropDownList").value("");
        $("#FLG_ESTADO_ACTIVO").prop("checked", true);
        buildGridEvaluadorPve();
    });
});

function buildGridEvaluadorPve() {
    $("#gridEvaluadorPve").html("");

    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                dataType: "json",
                url: "/PveEvaluador/AjaxSearchEvaluadorPve"
            },
            parameterMap: function (options, operation) {
                return {
                    ID_TIPO_EVALUADOR_PVE: $("#ID_TIPO_EVALUADOR_PVE").val(),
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
                    XID_EVALUADOR_PVE: { type: "string" },
                    XID_TRABAJADOR: { type: "string" },
                    ID_TIPO_EVALUADOR_PVE: { type: "string" },
                    NOMBRE_COMPLETO: { type: "string" },
                    NUMERO_DOCUMENTO: { type: "string" },
                    DESC_TIPO_DOCUMENTO: { type: "string" },
                    DESC_TIPO_EVALUADOR_PVE: { type: "string" },
                    FLG_BLOQUEADO: { type: "boolean" },
                    FLG_ESTADO: { type: "boolean" }
                }
            }
        },
        pageSize: 10,
        serverPaging: true
    });

    $("#gridEvaluadorPve").kendoGrid({
        dataSource: dataSource,
        scrollable: true,
        pageable: true,
        resizable: true,
        columns: [
            {
                field: "XID_EVALUADOR_PVE",
                title: "XID_EVALUADOR_PVE",
                hidden: true
            }, {

                field: "NOMBRE_COMPLETO",
                title: "RATER",
                width: 200
            }, {

                field: "DESC_TIPO_DOCUMENTO",
                title: "DOCUMENT TYPE",
                width: 200
            }, {

                field: "NUMERO_DOCUMENTO",
                title: "NO. DOCUMENT",
                width: 200
            }, {

                field: "DESC_TIPO_EVALUADOR_PVE",
                title: "RATER TYPE",
                width: 200
            }, {
                field: "FLG_BLOQUEADO",
                title: "LOCK",
                template: "# if (FLG_BLOQUEADO == true) {# <input type='checkbox' checked='checked' disabled='disabled'/> # } else {# <input type='checkbox' disabled='disabled'/> #} #",
                width: 80
            }, {
                field: "FLG_ESTADO",
                title: "STATUS",
                template: "# if (FLG_ESTADO == true) {# <input type='checkbox' checked='checked' disabled='disabled'/> # } else {# <input type='checkbox' disabled='disabled'/> #} #",
                width: 80
            },
            {
                title: "<div align=center>ACTIONS</div>",
                template: "<button type='button' data-url='/PveEvaluador/EvaluadorPve?XID_EVALUADOR_PVE=#=XID_EVALUADOR_PVE#' class='btn btn-primary btn-sm modalMTC' data-toggle='tooltip' data-placement='bottom' title='EDITAR CATEGORÍA'><i class='fa fa-pencil'></i></button> ",
                width: 100
            }]
    });
}
