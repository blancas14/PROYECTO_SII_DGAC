$(function () {
    $('[data-toggle="tooltip"]').tooltip();

    buildGridCategoriaRPASPve();

    $("#frmSearchCategoriaRPASPve").submit(function (e) {
        e.preventDefault();
        buildGridCategoriaRPASPve();
    });

    $("#frmSearchCategoriaRPASPve").on("reset", function (e) {
        e.preventDefault();
        $("#COD_CATEGORIA_RPAS").val("");
        $("#DESCRIPCION").val("");
        $("#FLG_ESTADO_ACTIVO").prop("checked", true);
        buildGridCategoriaRPASPve();
    });
});

function buildGridCategoriaRPASPve() {
    $("#gridCategoriaRPASPve").html("");

    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                dataType: "json",
                url: "/PveCategoriaRPAS/AjaxSearchCategoriaRPASPve"
            },
            parameterMap: function (options, operation) {
                return {
                    COD_CATEGORIA_RPAS: $("#COD_CATEGORIA_RPAS").val(),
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
                    XID_CATEGORIA_RPAS_PVE: { type: "string" },
                    COD_CATEGORIA_RPAS: { type: "string" },
                    DESCRIPCION: { type: "string" },
                    NOTA_APROBATORIA: { type: "number" },
                    ANOTACION: { type: "string" },
                    TIEMPO_TOTAL: { type: "number" },
                    FLG_ESTADO: { type: "boolean" }
                }
            }
        },
        pageSize: 10,
        serverPaging: true
    });

    $("#gridCategoriaRPASPve").kendoGrid({
        dataSource: dataSource,
        scrollable: true,
        pageable: true,
        resizable: true,
        columns: [
            {
                field: "XID_CATEGORIA_RPAS_PVE",
                title: "XID_CATEGORIA_RPAS_PVE",
                hidden: true
            }, {
                field: "COD_CATEGORIA_RPAS",
                title: "COD. CATEGORÍA",
                width: 100
            }, {

                field: "DESCRIPCION",
                title: "CATEGORÍA",
                width: 200
            }, {
                field: "NOTA_APROBATORIA",
                title: "NOTA APROBATORIA",
                headerTemplate: '<center>(%)</center>NOTA APROBATORIA',
                width: 80
            }, {
                field: "ANOTACION",
                title: "ANOTACIONES",
                template: "#=excerpt(ANOTACION)#",
                width: 200
            }, {

                field: "TIEMPO_TOTAL",
                title: "DURACIÓN",
                template: "#=toHoursAndMinutes(TIEMPO_TOTAL)#",
                width: 80
            }, {
                field: "FLG_ESTADO",
                title: "ESTADO",
                template: "# if (FLG_ESTADO == true) {# <input type='checkbox' checked='checked' disabled='disabled'/> # } else {# <input type='checkbox' disabled='disabled'/> #} #",
                width: 80
            },
            {
                title: "<div align=center>ACCIONES</div>",
                template: "<button type='button' data-url='/PveCategoriaRPAS/CategoriaRPASPve?XID_CATEGORIA_RPAS_PVE=#=XID_CATEGORIA_RPAS_PVE#' class='btn btn-primary btn-sm modalMTC' data-toggle='tooltip' data-placement='bottom' title='EDITAR CATEGORÍA'><i class='fa fa-pencil'></i></button> ",
                width: 100
            }]
    });
}
