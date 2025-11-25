$(function () {
    $('[data-toggle="tooltip"]').tooltip();

    buildGridCargoTrabajador();

    $("#frmSearchCargoTrabajador").submit(function (e) {
        e.preventDefault();
        buildGridCargoTrabajador();
    });

    $("#frmSearchCargoTrabajador").on("reset", function (e) {
        e.preventDefault();
        $("#DESCRIPCION").val("");
        $("#FLG_ESTADO_ACTIVO").prop("checked", true);
        buildGridCargoTrabajador();
    });
});

function buildGridCargoTrabajador() {
    $("#gridCargoTrabajador").html("");

    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                dataType: "json",
                url: "/CargoTrabajador/ListarCargo"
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
                    XID_CARGO_DGAC: { type: "string" },
                    DESCRIPCION: { type: "string" },
                    PUERTO: { type: "number" },
                    PASSWORD: { type: "string" },
                    FLG_ESTADO: { type: "boolean" }
                }
            }
        },
        pageSize: 10,
        serverPaging: true
    });

    $("#gridCargoTrabajador").kendoGrid({
        dataSource: dataSource,
        scrollable: true,
        pageable: true,
        resizable: true,
        columns: [
            {
                field: "XID_CARGO_DGAC",
                title: "XID_CARGO_DGAC",
                hidden: true
            }, {
                field: "DESCRIPCION",
                title: "DESCRIPCIÓN",
                width: 200
            }, {
                field: "FLG_ESTADO",
                title: "ESTADO",
                template: "# if (FLG_ESTADO == true) {# <input type='checkbox' checked='checked' disabled='disabled'/> # } else {# <input type='checkbox' disabled='disabled'/> #} #",
                width: 80
            },
            {
                title: "<div align=center>ACCIONES</div>",
                template: "<button type='button' data-url='/CargoTrabajador/CargoTrabajador?XID_CARGO_DGAC=#=XID_CARGO_DGAC#' class='btn btn-primary btn-sm modalMTC' data-toggle='tooltip' data-placement='bottom' title='EDITAR'><i class='fa fa-pencil'></i></button> " +
                    "<button type='button' data-url='/CargoTrabajador/ActividadCargo?XID_CARGO_DGAC=#=XID_CARGO_DGAC#' class='btn btn-info btn-sm modalMTC' data-toggle='tooltip' data-placement='bottom' title='ACTIVIDADES Y/O SERVICIOS'><i class='fa fa-list-ol'></i></button> ",
                width: 80
            }]
    });
}
