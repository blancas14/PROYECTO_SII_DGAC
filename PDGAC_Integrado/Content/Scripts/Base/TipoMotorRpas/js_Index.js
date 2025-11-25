$(function () {
    $('[data-toggle="tooltip"]').tooltip();

    buildGridTipoMotorRpas();

    $("#frmSearchTipoMotorRpas").submit(function (e) {
        e.preventDefault();
        buildGridTipoMotorRpas();
    });

    $("#frmSearchTipoMotorRpas").on("reset", function (e) {
        e.preventDefault();
        $("#DESCRIPCION").val("");
        $("#FLG_ESTADO_ACTIVO").prop("checked", true);
        buildGridTipoMotorRpas();
    });
});

function buildGridTipoMotorRpas() {
    $("#gridTipoMotorRpas").html("");

    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                dataType: "json",
                url: "/TipoMotorRpas/AjaxSearchTipoMotorRpas"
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
                    XID_TIPO_MOTOR_RPAS: { type: "string" },
                    DESCRIPCION: { type: "string" },
                    FLG_ESTADO: { type: "boolean" }
                }
            }
        },
        pageSize: 10,
        serverPaging: true
    });

    $("#gridTipoMotorRpas").kendoGrid({
        dataSource: dataSource,
        scrollable: true,
        pageable: true,
        resizable: true,
        columns: [
            {
                field: "XID_TIPO_MOTOR_RPAS",
                title: "XID_TIPO_MOTOR_RPAS",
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
                template: "<button type='button' data-url='/TipoMotorRpas/TipoMotorRpas?XID_TIPO_MOTOR_RPAS=#=XID_TIPO_MOTOR_RPAS#' class='btn btn-primary btn-sm modalMTC' data-toggle='tooltip' data-placement='bottom' title='EDITAR TIPO MOTOR'><i class='fa fa-pencil'></i></button> ",
                width: 100
            }]
    });
}
