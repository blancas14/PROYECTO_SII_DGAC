$(function () {
    $('[data-toggle="tooltip"]').tooltip();

    $("#XID_TEMA_RPAS_PVE").css("width", "100%").kendoComboBox({
        filter: "contains",
        dataTextField: "DESCRIPCION",
        dataValueField: "XID_TEMA_RPAS_PVE",
        change: function (e) {
            (this.select() == -1) && this.value("");
        }
    });
    
    buildGridPreguntaRPASPve();

    $("#frmSearchPreguntaRPASPve").submit(function (e) {
        e.preventDefault();
        buildGridPreguntaRPASPve();
    });

    $("#frmSearchPreguntaRPASPve").on("reset", function (e) {
        e.preventDefault();
        $("#XID_TEMA_RPAS_PVE").data("kendoComboBox").value("");
        $("#COD_PREGUNTA_RPAS").val("");
        $("#DESCRIPCION").val("");
        $("#FLG_ESTADO_ACTIVO").prop("checked", true);
        buildGridPreguntaRPASPve();
    });
});

function buildGridPreguntaRPASPve() {
    $("#gridPreguntaRPASPve").html("");
    
    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                dataType: "json",
                url: "/PveBancoPreguntaRPAS/AjaxSearchPreguntaRPASPve"
            },
            parameterMap: function (options, operation) {
                return {
                    XID_TEMA_RPAS_PVE: $("#XID_TEMA_RPAS_PVE").val(),
                    COD_PREGUNTA_RPAS: $("#COD_PREGUNTA_RPAS").val(),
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
                    XID_PREGUNTA_RPAS_PVE: { type: "string" },
                    ID_TIPO_PREGUNTA_PVE: { type: "number" },
                    COD_PREGUNTA_RPAS: { type: "string" },
                    DESCRIPCION: { type: "string" },
                    OPCION_A: { type: "string" },
                    OPCION_B: { type: "string" },
                    OPCION_C: { type: "string" },
                    OPCION_D: { type: "string" },
                    RPTA_CORRECTA: { type: "string" },
                    DESC_TEMA_RPAS_PVE: { type: "string" },
                    DESC_TIPO_PREGUNTA_PVE: { type: "string" },
                    FLG_ESTADO: { type: "boolean" }
                }
            }
        },
        pageSize: 10,
        serverPaging: true
    });

    $("#gridPreguntaRPASPve").kendoGrid({
        dataSource: dataSource,
        scrollable: true,
        pageable: true,
        resizable: true,
        columns: [
            {
                field: "XID_PREGUNTA_RPAS_PVE",
                title: "XID_PREGUNTA_RPAS_PVE",
                hidden: true
            }, {
                field: "COD_PREGUNTA_RPAS",
                title: "COD. PREGUNTA",
                width: 100
            }, {

                field: "DESCRIPCION",
                title: "DESCRIPCION",
                width: 180
            }, {
                field: "OPCION_A",
                title: "OPCIONES",
                template: kendo.template($("#template").html()),
                width: 180
            }, {
                field: "RPTA_CORRECTA",
                title: "RESPUESTA",
                width: 60
            }, {
                field: "DESC_TEMA_RPAS_PVE",
                title: "TEMA",
                width: 100
            }, {
                field: "FLG_ESTADO",
                title: "ESTADO",
                template: "# if (FLG_ESTADO == true) {# <input type='checkbox' checked='checked' disabled='disabled'/> # } else {# <input type='checkbox' disabled='disabled'/> #} #",
                width: 60
            },
            {
                title: "<div align=center>ACCIONES</div>",
                template: "<button type='button' data-url='/PveBancoPreguntaRPAS/PreguntaRPASPve?XID_PREGUNTA_RPAS_PVE=#=XID_PREGUNTA_RPAS_PVE#' class='btn btn-primary btn-sm modalMTC' data-toggle='tooltip' data-placement='bottom' title='Editar Pregunta'><i class='fa fa-pencil'></i></button> ",
                width: 60
            }]    
    });
}
