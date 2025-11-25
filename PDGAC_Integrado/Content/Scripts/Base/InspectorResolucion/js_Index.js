$(function () {
    $('[data-toggle="tooltip"]').tooltip();

    buildGridInspectorResolucion();

    $("#frmSearchInspectorResolucion").submit(function (e) {
        e.preventDefault();
        buildGridInspectorResolucion();
    });

    $("#frmSearchInspectorResolucion").on("reset", function (e) {
        e.preventDefault();
        $("#DESCRIPCION").val("");
        $("#FLG_ESTADO_ACTIVO").prop("checked", true);
        buildGridInspectorResolucion();
    });
});

function buildGridInspectorResolucion() {
    $("#gridInspectorResolucion").html("");

    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                dataType: "json",
                url: "/InspectorResolucion/AjaxSearchInspectorResolucion"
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
                    XID_INSPECTOR_RESOLUCION: { type: "string" },
                    DESCRIPCION: { type: "string" },
                    DESC_ANO: { type: "string" },
                    FLG_ESTADO: { type: "boolean" }
                }
            }
        },
        pageSize: 10,
        serverPaging: true
    });

    $("#gridInspectorResolucion").kendoGrid({
        dataSource: dataSource,
        scrollable: true,
        pageable: true,
        resizable: true,
        selectable: true,
        columns: [
            {
                field: "XID_INSPECTOR_RESOLUCION",
                title: "XID_INSPECTOR_RESOLUCION",
                hidden: true
            }, {

                field: "DESCRIPCION",
                title: "N° RESOLUCIÓN"
            }, {

                field: "DESC_ANO",
                title: "AÑO"
            }, {
                field: "FLG_ESTADO",
                title: "ESTADO",
                template: "# if (FLG_ESTADO == true) {# <input type='checkbox' checked='checked' disabled='disabled'/> # } else {# <input type='checkbox' disabled='disabled'/> #} #",
                width: 80
            },
            {
                title: "<div align=center>ACCIONES</div>",
                template: "<button type='button' data-url='/InspectorResolucion/InspectorResolucion?XID_INSPECTOR_RESOLUCION=#=XID_INSPECTOR_RESOLUCION#' class='btn btn-primary btn-sm modalMTC' data-toggle='tooltip' data-placement='bottom' title='EDITAR N° RESOLUCIÓN'><i class='fa fa-pencil'></i></button> ",
                width: 150
            }]
    });
}