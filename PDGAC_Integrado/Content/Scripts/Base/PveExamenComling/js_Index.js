$(function () {
    $('[data-toggle="tooltip"]').tooltip();

    buildGridExamenComlingPve();

    $("#frmSearchExamenComlingPve").submit(function (e) {
        e.preventDefault();
        buildGridExamenComlingPve();
    });

    $("#frmSearchExamenComlingPve").on("reset", function (e) {
        e.preventDefault();
        $("#COD_EXAMEN_COMLING").val("");
        $("#DESCRIPCION").val("");
        $("#FLG_ESTADO_ACTIVO").prop("checked", true);
        buildGridExamenComlingPve();
    });
});

function buildGridExamenComlingPve() {
    $("#gridExamenComlingPve").html("");

    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                dataType: "json",
                url: "/PveExamenComling/AjaxSearchExamenComlingPve"
            },
            parameterMap: function (options, operation) {
                return {
                    COD_EXAMEN_COMLING: $("#COD_EXAMEN_COMLING").val(),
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
                    XID_EXAMEN_COMLING_PVE: { type: "string" },
                    COD_EXAMEN_COMLING: { type: "string" },
                    DESCRIPCION: { type: "string" },
                    DESC_LENGUAJE_EXAMEN: { type: "string" },
                    DESC_ESTRUCTURA_EXAMEN: { type: "string" },
                    FLG_ESTADO: { type: "boolean" }
                }
            }
        },
        pageSize: 10,
        serverPaging: true
    });

    $("#gridExamenComlingPve").kendoGrid({
        dataSource: dataSource,
        scrollable: true,
        pageable: true,
        resizable: true,
        columns: [
            {
                field: "XID_EXAMEN_COMLING_PVE",
                title: "XID_EXAMEN_COMLING_PVE",
                hidden: true
            }, {
                field: "COD_EXAMEN_COMLING",
                title: "CATEGORY CODE",
                width: 80
            }, {

                field: "DESCRIPCION",
                title: "TEST",
                width: 100
            }, {
                field: "DESC_LENGUAJE_EXAMEN",
                title: "LANGUAGE",
                width: 80
            }, {

                field: "DESC_ESTRUCTURA_EXAMEN",
                title: "STRUCTURE",
                width: 100
            }, {
                field: "FLG_ESTADO",
                title: "STATUS",
                template: "# if (FLG_ESTADO == true) {# <input type='checkbox' checked='checked' disabled='disabled'/> # } else {# <input type='checkbox' disabled='disabled'/> #} #",
                width: 60
            },
            {
                title: "<div align=center>ACTIONS</div>",
                template: "<button type='button' data-url='/PveExamenComling/ExamenComlingPve?XID_EXAMEN_COMLING_PVE=#=XID_EXAMEN_COMLING_PVE#' class='btn btn-primary btn-sm modalMTC' data-toggle='tooltip' data-placement='bottom' title='Edit Test'><i class='fa fa-pencil'></i></button> " +
                    "<a href='/PveVersionExamen/Index?XID_EXAMEN_COMLING_PVE=#=XID_EXAMEN_COMLING_PVE#' class='btn btn-info btn-sm' data-toggle='tooltip' data-placement='bottom' title='Versions'><i class='fa fa-folder-o'></i></a>",
                width: 80
            }]
    });
}
