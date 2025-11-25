$(function () {
    $FRMSEARCHPERSONANATURALPVE = $("#frmSearchPersonaNaturalPve");

    $('[data-toggle="tooltip"]').tooltip();

    buildGridPersonaNaturalPve();

    $("#frmSearchPersonaNaturalPve").submit(function (e) {
        e.preventDefault();
        buildGridPersonaNaturalPve();
    });

    $("#frmSearchPersonaNaturalPve").on("reset", function (e) {
        e.preventDefault();
        $("#NOMBRE_COMPLETO", $FRMSEARCHPERSONANATURALPVE).val("");
        $("#NUMERO_DOCUMENTO", $FRMSEARCHPERSONANATURALPVE).val("");
        $("#FLG_ESTADO_ACTIVO", $FRMSEARCHPERSONANATURALPVE).prop("checked", true);
        buildGridPersonaNaturalPve();
    });
});

function buildGridPersonaNaturalPve() {
    $("#gridPersonaNaturalPve").html("");

    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                dataType: "json",
                url: "/PveUsuario/AjaxSearchPersonaNaturalPve"
            },
            parameterMap: function (options, operation) {
                return {
                    NOMBRE_COMPLETO: $("#NOMBRE_COMPLETO", $FRMSEARCHPERSONANATURALPVE).val(),
                    NUMERO_DOCUMENTO: $("#NUMERO_DOCUMENTO", $FRMSEARCHPERSONANATURALPVE).val(),
                    FLG_ESTADO: $("input[name=FLG_ESTADO]:checked", $FRMSEARCHPERSONANATURALPVE).val(),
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
                    XID_PERSONA_NATURAL_PVE: { type: "string" },
                    DESC_TIPO_DOCUMENTO: { type: "string" },
                    DESC_PAIS: { type: "string" },
                    RAZON_SOCIAL: { type: "string" },
                    NUMERO_DOCUMENTO: { type: "string" },
                    APELLIDO_PATERNO: { type: "string" },
                    APELLIDO_MATERNO: { type: "string" },
                    NOMBRES: { type: "string" },
                    CORREO: { type: "string" },
                    FECHA_NACIMIENTO: { type: "string" },
                    DIRECCION: { type: "string" },
                    TELEFONO: { type: "string" },
                    URL_FOTOGRAFIA: { type: "string" },
                    FLG_ESTADO: { type: "boolean" }
                }
            }
        },
        pageSize: 10,
        serverPaging: true
    });

    $("#gridPersonaNaturalPve").kendoGrid({
        dataSource: dataSource,
        scrollable: true,
        pageable: true,
        resizable: true,
        columns: [
            {
                field: "XID_PERSONA_NATURAL_PVE",
                title: "XID_PERSONA_NATURAL_PVE",
                hidden: true
            }, {
                field: "DESC_TIPO_DOCUMENTO",
                title: "TIPO DE DOCUMENTO",
                width: 100
            }, {

                field: "NUMERO_DOCUMENTO",
                title: "DOCUMENTO",
                width: 100
            }, {
                field: "NOMBRES",
                title: "NOBRE COMPLETO",
                template: "#=APELLIDO_PATERNO# #=APELLIDO_MATERNO# #=NOMBRES#",
                width: 200
            }, {

                field: "DESC_PAIS",
                title: "PAÍS",
                width: 100
            }, {

                field: "TELEFONO",
                title: "TELÉFONO",
                width: 100
            }, {

                field: "RAZON_SOCIAL",
                title: "ESCUELA",
                width: 200
            }, {
                field: "FLG_ESTADO",
                title: "ESTADO",
                template: "# if (FLG_ESTADO == true) {# <input type='checkbox' checked='checked' disabled='disabled'/> # } else {# <input type='checkbox' disabled='disabled'/> #} #",
                width: 80
            },
            {
                title: "<div align=center>ACCIONES</div>",
                template: "<button type='button' data-url='/PveUsuario/PersonaNaturalPve?XID_PERSONA_NATURAL_PVE=#=XID_PERSONA_NATURAL_PVE#' class='btn btn-primary btn-sm modalMTC' data-toggle='tooltip' data-placement='bottom' title='EDITAR ADMINISTRADO'><i class='fa fa-pencil'></i></button> ",
                width: 100
            }]
    });
}
