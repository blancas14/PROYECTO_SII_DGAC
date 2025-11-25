$(function () {
    $FRMSEARCHTEMAPVE = $("#frmSearchTemaPve");

    $('[data-toggle="tooltip"]').tooltip();

    buildGridTemaPve();

    $("#frmSearchTemaPve").submit(function (e) {
        e.preventDefault();
        buildGridTemaPve();
    });

    $("#frmSearchTemaPve").on("reset", function (e) {
        e.preventDefault();
        $("#COD_TEMA", $FRMSEARCHTEMAPVE).val("");
        $("#DESCRIPCION", $FRMSEARCHTEMAPVE).val("");
        $("#FLG_ESTADO_ACTIVO", $FRMSEARCHTEMAPVE).prop("checked", true);
        buildGridTemaPve();
    });
});

function buildGridTemaPve() {
    $("#gridTemaPve").html("");

    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                dataType: "json",
                url: "/PveTema/AjaxSearchTemaPve"
            },
            parameterMap: function (options, operation) {
                return {
                    COD_TEMA: $("#COD_TEMA", $FRMSEARCHTEMAPVE).val(),
                    DESCRIPCION: $("#DESCRIPCION", $FRMSEARCHTEMAPVE).val(),
                    FLG_ESTADO: $("input[name=FLG_ESTADO]:checked", $FRMSEARCHTEMAPVE).val(),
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
                    XID_TEMA_PVE: { type: "string" },
                    COD_TEMA: { type: "string" },
                    DESCRIPCION: { type: "string" },
                    ANOTACION: { type: "string" },
                    FLG_ESTADO: { type: "boolean" }
                }
            }
        },
        pageSize: 10,
        serverPaging: true
    });

    $("#gridTemaPve").kendoGrid({
        dataSource: dataSource,
        scrollable: true,
        pageable: true,
        resizable: true,
        columns: [
            {
                field: "XID_TEMA_PVE",
                title: "XID_TEMA_PVE",
                hidden: true
            }, {
                field: "COD_TEMA",
                title: "COD. TEMA",
                width: 100
            }, {

                field: "DESCRIPCION",
                title: "TEMA",
                width: 200
            }, {

                field: "ANOTACION",
                title: "ANOTACIONES",
                width: 200
            }, {
                field: "FLG_ESTADO",
                title: "ESTADO",
                template: "# if (FLG_ESTADO == true) {# <input type='checkbox' checked='checked' disabled='disabled'/> # } else {# <input type='checkbox' disabled='disabled'/> #} #",
                width: 80
            },
            {
                title: "<div align=center>ACCIONES</div>",
                template: "<button type='button' data-url='/PveTema/TemaPve?XID_TEMA_PVE=#=XID_TEMA_PVE#' class='btn btn-primary btn-sm modalMTC' data-toggle='tooltip' data-placement='bottom' title='EDITAR TEMA'><i class='fa fa-pencil'></i></button> ",
                width: 100
            }]
    });
}
