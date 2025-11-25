$(function () {
    $('[data-toggle="tooltip"]').tooltip();

    buildGridInspectorDGAC();

    $("#frmSearchInspectorDGAC").submit(function (e) {
        e.preventDefault();
        buildGridInspectorDGAC();
    });

    $("#frmSearchInspectorDGAC").on("reset", function (e) {
        e.preventDefault();
        $("#NOMBRE_COMPLETO").val("");
        $("#FLG_ESTADO_ACTIVO").prop("checked", true);
        buildGridInspectorDGAC();
    });
});

function buildGridInspectorDGAC() {
    $("#gridInspectorDGAC").html("");

    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                dataType: "json",
                url: "/InspectorDGAC/AjaxSearchInspectorDGAC"
            },
            parameterMap: function (options, operation) {
                return {
                    NOMBRE_COMPLETO: $("#NOMBRE_COMPLETO").val(),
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
                    ID_INSPECTOR_DGAC: { type: "number" },
                    XID_INSPECTOR_DGAC: { type: "string" },
                    XID_TRABAJADOR: { type: "string" },
                    NOMBRE_COMPLETO: { type: "string" },
                    DESC_COORDINACION_TECNICA: { type: "string" },
                    DESC_DIRECCION_MTC: { type: "string" },
                    NUMERO_RESOLUCION: { type: "string" },
                    FLG_ESTADO: { type: "boolean" }
                }
            }
        },
        pageSize: 10,
        serverPaging: true
    });

    $("#gridInspectorDGAC").kendoGrid({
        dataSource: dataSource,
        scrollable: true,
        pageable: true,
        resizable: true,
        selectable: true,
        columns: [
            {
                field: "XID_INSPECTOR_DGAC",
                title: "XID_INSPECTOR_DGAC",
                hidden: true
            }, {
                field: "ID_INSPECTOR_DGAC",
                title: "COD.",
                width: 50
            }, {

                field: "NOMBRE_COMPLETO",
                title: "INSPECTOR DGAC",
                width: 150
            }, {

                field: "DESC_COORDINACION_TECNICA",
                title: "COORDINACIÓN TECNICA",
                width: 150
            }, {

                field: "DESC_DIRECCION_MTC",
                title: "DIRECCIÓN MTC",
                width: 150
            }, {

                field: "NUMERO_RESOLUCION",
                title: "N° RESOLUCIÓN",
                width: 80
            }, {
                field: "FLG_ESTADO",
                title: "ESTADO",
                template: "# if (FLG_ESTADO == true) {# <input type='checkbox' checked='checked' disabled='disabled'/> # } else {# <input type='checkbox' disabled='disabled'/> #} #",
                width: 80
            },
            {
                title: "<div align=center>ACCIONES</div>",
                template: "<button type='button' data-url='/InspectorDGAC/InspectorDGAC?XID_INSPECTOR_DGAC=#=XID_INSPECTOR_DGAC#' class='btn btn-primary btn-sm modalMTC' data-toggle='tooltip' data-placement='bottom' title='EDITAR INSPECTOR'><i class='fa fa-pencil'></i></button> " +
                    "<button type='button' data-url='/InspectorDGAC/Details?XID_INSPECTOR_DGAC=#=XID_INSPECTOR_DGAC#' class='btn btn-default btn-sm modalMTC' data-toggle='tooltip' data-placement='bottom' title='DETALLES'><i class='fa fa-eye'></i></button> " +
                    "# if (FLG_ESTADO == true) {# <button type='button' data-url='/InspectorDGAC/EmitInspectorCard?XID_INSPECTOR_DGAC=#=XID_INSPECTOR_DGAC#' class='btn btn-primary btn-sm modalMTC' data-toggle='tooltip' data-placement='bottom' title='EMITIR CREDENCIAL'><i class='fa fa-address-card-o'></i></button> #} #",
                width: 150
            }]
    });
}