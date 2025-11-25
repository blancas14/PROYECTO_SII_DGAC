$(function () {
    $('[data-toggle="tooltip"]').tooltip();

    buildGridTemaRPASPve();

    $("#frmSearchTemaRPASPve").submit(function (e) {
        e.preventDefault();
        buildGridTemaRPASPve();
    });

    $("#frmSearchTemaRPASPve").on("reset", function (e) {
        e.preventDefault();
        $("#COD_TEMA_RPAS").val("");
        $("#DESCRIPCION").val("");
        $("#FLG_ESTADO_ACTIVO").prop("checked", true);
        buildGridTemaRPASPve();
    });
});

function buildGridTemaRPASPve() {
    $("#gridTemaRPASPve").html("");

    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                dataType: "json",
                url: "/PveTemaRPAS/AjaxSearchTemaRPASPve"
            },
            parameterMap: function (options, operation) {
                return {
                    COD_TEMA_RPAS: $("#COD_TEMA_RPAS").val(),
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
                    XID_TEMA_RPAS_PVE: { type: "string" },
                    COD_TEMA_RPAS: { type: "string" },
                    DESCRIPCION: { type: "string" },
                    FLG_ESTADO: { type: "boolean" }
                }
            }
        },
        pageSize: 10,
        serverPaging: true
    });

    $("#gridTemaRPASPve").kendoGrid({
        dataSource: dataSource,
        scrollable: true,
        pageable: true,
        resizable: true,
        columns: [
            {
                field: "XID_TEMA_RPAS_PVE",
                title: "XID_TEMA_RPAS_PVE",
                hidden: true
            }, {
                field: "COD_TEMA_RPAS",
                title: "COD. TEMA",
                width: 100
            }, {

                field: "DESCRIPCION",
                title: "TEMA",
                width: 200
            }, {
                field: "FLG_ESTADO",
                title: "ESTADO",
                template: "# if (FLG_ESTADO == true) {# <input type='checkbox' checked='checked' disabled='disabled'/> # } else {# <input type='checkbox' disabled='disabled'/> #} #",
                width: 80
            },
            {
                title: "<div align=center>ACCIONES</div>",
                template: "<button type='button' data-url='/PveTemaRPAS/TemaRPASPve?XID_TEMA_RPAS_PVE=#=XID_TEMA_RPAS_PVE#' class='btn btn-primary btn-sm modalMTC' data-toggle='tooltip' data-placement='bottom' title='EDITAR TEMA_RPAS'><i class='fa fa-pencil'></i></button> ",
                width: 100
            }]
    });
}
