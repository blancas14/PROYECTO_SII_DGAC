$(function () {
   $("#frmSearchRolPreguntaPve");

    $('[data-toggle="tooltip"]').tooltip();

    buildGridRolPreguntaPve();

    $("#frmSearchRolPreguntaPve").submit(function (e) {
        e.preventDefault();
        buildGridRolPreguntaPve();
    });

    $("#frmSearchRolPreguntaPve").on("reset", function (e) {
        e.preventDefault();
        $("#DESCRIPCION").val("");
        $("#FLG_ESTADO_ACTIVO").prop("checked", true);
        buildGridRolPreguntaPve();
    });
});

function buildGridRolPreguntaPve() {
    $("#gridRolPreguntaPve").html("");

    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                dataType: "json",
                url: "/PveRolPregunta/AjaxSearchRolPreguntaPve"
            },
            parameterMap: function (options, operation) {
                return {
                    COD_ROL_PREGUNTA: $("#COD_ROL_PREGUNTA").val(),
                    DESCRIPCION: $("#DESCRIPCION").val(),
                    URL_IMAGEN: $("#URL_IMAGEN").val(),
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
                    XID_ROL_PREGUNTA_PVE: { type: "string" },
                    COD_ROL_PREGUNTA: { type: "string" },
                    DESCRIPCION: { type: "string" },
                    URL_IMAGEN: { type: "string" },
                    FLG_IMAGEN: { type: "boolean" },
                    FLG_ESTADO: { type: "boolean" }
                }
            }
        },
        pageSize: 10,
        serverPaging: true
    });

    $("#gridRolPreguntaPve").kendoGrid({
        dataSource: dataSource,
        scrollable: true,
        pageable: true,
        resizable: true,
        columns: [
            {
                field: "XID_ROL_PREGUNTA_PVE",
                title: "XID_ROL_PREGUNTA_PVE",
                hidden: true
            }, {
                field: "COD_ROL_PREGUNTA",
                title: "CODE",
                width: 100
            }, {

                field: "DESCRIPCION",
                title: "SPEAKING ROLE",
                width: 200
            }, {
                field: "URL_IMAGEN",
                title: "ICON",
                template: '# if (FLG_IMAGEN == true) {# <img src="/PveRolPregunta/DownloadImagen?URL_IMAGEN=#=URL_IMAGEN#" alt="Icono" class="center-block" style="width: 50px; height: 50px;"> #} #',
                width: 60
            }, {
                field: "FLG_ESTADO",
                title: "STATUS",
                template: "# if (FLG_ESTADO == true) {# <input type='checkbox' checked='checked' disabled='disabled'/> # } else {# <input type='checkbox' disabled='disabled'/> #} #",
                width: 80
            },
            {
                title: "<div align=center>ACTIONS</div>",
                template: "<button type='button' data-url='/PveRolPregunta/RolPreguntaPve?XID_ROL_PREGUNTA_PVE=#=XID_ROL_PREGUNTA_PVE#' class='btn btn-primary btn-sm modalMTC' data-toggle='tooltip' data-placement='bottom' title='Edit Role'><i class='fa fa-pencil'></i></button> ",
                width: 100
            }]
    });
}
