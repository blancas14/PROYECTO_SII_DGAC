$(function () {
    $('[data-toggle="tooltip"]').tooltip();

    buildGridMarcaRpas();

    $("#frmSearchMarcaRpas").submit(function (e) {
        e.preventDefault();
        buildGridMarcaRpas();
    });

    $("#frmSearchMarcaRpas").on("reset", function (e) {
        e.preventDefault();
        $("#DESCRIPCION").val("");
        $("#FLG_ESTADO_ACTIVO").prop("checked", true);
        buildGridMarcaRpas();
    });
});

function buildGridMarcaRpas() {
    $("#gridMarcaRpas").html("");

    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                dataType: "json",
                url: "/MarcaRpas/AjaxSearchMarcaRpas"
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
                    XID_MARCA_RPAS: { type: "string" },
                    DESCRIPCION: { type: "string" },
                    FLG_ESTADO: { type: "boolean" }
                }
            }
        },
        pageSize: 10,
        serverPaging: true
    });

    $("#gridMarcaRpas").kendoGrid({
        dataSource: dataSource,
        scrollable: true,
        pageable: true,
        resizable: true,
        columns: [
            {
                field: "XID_MARCA_RPAS",
                title: "XID_MARCA_RPAS",
                hidden: true
            }, {

                field: "DESCRIPCION",
                title: "CATEGORÍA",
                width: 200
            }, {
                field: "FLG_ESTADO",
                title: "ESTADO",
                template: "# if (FLG_ESTADO == true) {# <input type='checkbox' checked='checked' disabled='disabled'/> # } else {# <input type='checkbox' disabled='disabled'/> #} #",
                width: 80
            },
            {
                title: "<div align=center>ACCIONES</div>",
                template: "<button type='button' data-url='/MarcaRpas/MarcaRpas?XID_MARCA_RPAS=#=XID_MARCA_RPAS#' class='btn btn-primary btn-sm modalMTC' data-toggle='tooltip' data-placement='bottom' title='EDITAR TIPO MOTOR'><i class='fa fa-pencil'></i></button> ",
                width: 100
            }]
    });
}
