$(function () {
    $('[data-toggle="tooltip"]').tooltip();

    buildGridMarcadorAsistencia();

    $("#frmSearchMarcadorAsistencia").submit(function (e) {
        e.preventDefault();
        buildGridMarcadorAsistencia();
    });

    $("#frmSearchMarcadorAsistencia").on("reset", function (e) {
        e.preventDefault();
        $("#DESCRIPCION").val("");
        $("#FLG_ESTADO_ACTIVO").prop("checked", true);
        buildGridMarcadorAsistencia();
    });
});

function buildGridMarcadorAsistencia() {
    $("#gridMarcadorAsistencia").html("");

    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                dataType: "json",
                url: "/MarcadorAsistencia/AjaxSearchMarcadorAsistencia"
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
                    XID_MARCADOR_ASISTENCIA: { type: "string" },
                    DESCRIPCION: { type: "string" },
                    NUMERO: { type: "number" },
                    DIRECCION_IP: { type: "string" },
                    PUERTO: { type: "number" },
                    PASSWORD: { type: "string" },
                    FLG_ESTADO: { type: "boolean" }
                }
            }
        },
        pageSize: 10,
        serverPaging: true
    });

    $("#gridMarcadorAsistencia").kendoGrid({
        dataSource: dataSource,
        scrollable: true,
        pageable: true,
        resizable: true,
        columns: [
            {
                field: "XID_MARCADOR_ASISTENCIA",
                title: "XID_MARCADOR_ASISTENCIA",
                hidden: true
            }, {
                field: "DESCRIPCION",
                title: "DESCRIPCIÓN",
                width: 100
            }, {

                field: "NUMERO",
                title: "NÚMERO",
                width: 80
            }, {
                field: "DIRECCION_IP",
                title: "DIRECCIÓN IP",
                width: 80
            }, {
                field: "PUERTO",
                title: "PUERTO",
                width: 80
            }, {
                field: "FLG_ESTADO",
                title: "ESTADO",
                template: "# if (FLG_ESTADO == true) {# <input type='checkbox' checked='checked' disabled='disabled'/> # } else {# <input type='checkbox' disabled='disabled'/> #} #",
                width: 80
            },
            {
                title: "<div align=center>ACCIONES</div>",
                template: "<button type='button' data-url='/MarcadorAsistencia/MarcadorAsistencia?XID_MARCADOR_ASISTENCIA=#=XID_MARCADOR_ASISTENCIA#' class='btn btn-primary btn-sm modalMTC' data-toggle='tooltip' data-placement='bottom' title='EDITAR'><i class='fa fa-pencil'></i></button> " +
                    "<button type='button' data-url='/MarcadorAsistencia/MarcadorTrabajador?XID_MARCADOR_ASISTENCIA=#=XID_MARCADOR_ASISTENCIA#' class='btn btn-info btn-sm modalMTC' data-toggle='tooltip' data-placement='bottom' title='TRABAJADORES'><i class='fa fa-users'></i></button> " +
                    "<button type='button' data-url='/MarcadorAsistencia/LogAsistencia?XID_MARCADOR_ASISTENCIA=#=XID_MARCADOR_ASISTENCIA#' class='btn btn-warning btn-sm modalMTC' data-toggle='tooltip' data-placement='bottom' title='SINCRONIZAR'><i class='fa fa-clock-o'></i></button> ",
                width: 80
            }]
    });
}
