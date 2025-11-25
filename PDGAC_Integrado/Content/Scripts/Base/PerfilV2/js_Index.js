$(function () {
    $('[data-toggle="tooltip"]').tooltip();

    buildGridPerfil();

    $("#frmSearchPerfil").submit(function (e) {
        e.preventDefault();
        buildGridPerfil();
    });

    $("#frmSearchPerfil").on("reset", function (e) {
        e.preventDefault();
        $("#DESCRIPCION").val("");
        $("#FLG_ESTADO_ACTIVO").prop("checked", true);
        buildGridPerfil();
    });
});

function buildGridPerfil() {
    $("#gridPerfil").html("");

    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                dataType: "json",
                url: "/PerfilV2/AjaxSearchPerfil"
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
                    XID_PERFIL: { type: "string" },
                    DESCRIPCION: { type: "string" },
                    FLG_ESTADO: { type: "boolean" }
                }
            }
        },
        pageSize: 10,
        serverPaging: true
    });

    $("#gridPerfil").kendoGrid({
        dataSource: dataSource,
        scrollable: true,
        pageable: true,
        resizable: true,
        columns: [
            {
                field: "XID_PERFIL",
                title: "XID_PERFIL",
                hidden: true
            }, {

                field: "DESCRIPCION",
                title: "PERFIL",
                width: 200
            }, {
                field: "FLG_ESTADO",
                title: "ESTADO",
                template: "# if (FLG_ESTADO == true) {# <input type='checkbox' checked='checked' disabled='disabled'/> # } else {# <input type='checkbox' disabled='disabled'/> #} #",
                width: 80
            },
            {
                title: "<div align=center>ACCIONES</div>",
                template: "<button type='button' data-url='/PerfilV2/Perfil?XID_PERFIL=#=XID_PERFIL#' class='btn btn-primary btn-sm modalMTC' data-toggle='tooltip' data-placement='bottom' title='EDITAR PERFIL'><i class='fa fa-pencil'></i></button>",
                width: 100
            }]
    });
}