$(function () {
    $FRMSEARCHBANCOPREGUNTAPVE = $("#frmSearchBancoPreguntaPve");

    $('[data-toggle="tooltip"]').tooltip();

    $("#XID_TEMA_PVE", $FRMSEARCHBANCOPREGUNTAPVE).css("width", "100%").kendoComboBox({
        filter: "contains",
        dataTextField: "DESCRIPCION",
        dataValueField: "XID_TEMA_PVE",
        change: function (e) {
            (this.select() == -1) && this.value("");
        }
    });
    
    buildGridBancoPreguntaPve();

    $("#frmSearchBancoPreguntaPve").submit(function (e) {
        e.preventDefault();
        buildGridBancoPreguntaPve();
    });

    $("#frmSearchBancoPreguntaPve").on("reset", function (e) {
        e.preventDefault();
        $("#XID_TEMA_PVE", $FRMSEARCHBANCOPREGUNTAPVE).data("kendoComboBox").value("");
        $("#COD_PREGUNTA", $FRMSEARCHBANCOPREGUNTAPVE).val("");
        $("#DESCRIPCION", $FRMSEARCHBANCOPREGUNTAPVE).val("");
        $("#FLG_ESTADO_ACTIVO", $FRMSEARCHBANCOPREGUNTAPVE).prop("checked", true);
        buildGridBancoPreguntaPve();
    });
});

function buildGridBancoPreguntaPve() {
    $("#gridBancoPreguntaPve").html("");
    
    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                dataType: "json",
                url: "/PveBancoPregunta/AjaxSearchBancoPreguntaPve"
            },
            parameterMap: function (options, operation) {
                return {
                    XID_TEMA_PVE: $("#XID_TEMA_PVE", $FRMSEARCHBANCOPREGUNTAPVE).val(),
                    COD_PREGUNTA: $("#COD_PREGUNTA", $FRMSEARCHBANCOPREGUNTAPVE).val(),
                    DESCRIPCION: $("#DESCRIPCION", $FRMSEARCHBANCOPREGUNTAPVE).val(),
                    FLG_ESTADO: $("input[name=FLG_ESTADO]:checked", $FRMSEARCHBANCOPREGUNTAPVE).val(),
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
                    XID_BANCO_PREGUNTA_PVE: { type: "string" },
                    COD_TEMA: { type: "string" },
                    COD_PREGUNTA: { type: "string" },
                    DESCRIPCION: { type: "string" },
                    OPCION_A: { type: "string" },
                    OPCION_B: { type: "string" },
                    OPCION_C: { type: "string" },
                    OPCION_D: { type: "string" },
                    RPTA_CORRECTA: { type: "string" },
                    PUNTAJE: { type: "number" },
                    FLG_FOTOGRAFIA: { type: "boolean" },
                    FLG_ESTADO: { type: "boolean" }
                }
            }
        },
        pageSize: 10,
        serverPaging: true
    });

    $("#gridBancoPreguntaPve").kendoGrid({
        dataSource: dataSource,
        scrollable: true,
        pageable: true,
        resizable: true,
        columns: [
            {
                field: "XID_BANCO_PREGUNTA_PVE",
                title: "XID_BANCO_PREGUNTA_PVE",
                hidden: true
            }, {
                field: "COD_TEMA",
                title: "COD. TEMA",
                width: 110
            }, {
                field: "COD_PREGUNTA",
                title: "COD. PREGUNTA",
                width: 110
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
                field: "FLG_ESTADO",
                title: "ESTADO",
                template: "# if (FLG_ESTADO == true) {# <input type='checkbox' checked='checked' disabled='disabled'/> # } else {# <input type='checkbox' disabled='disabled'/> #} #",
                width: 60
            },
            {
                title: "<div align=center>ACCIONES</div>",
                template: "<button type='button' data-url='/PveBancoPregunta/BancoPreguntaPve?XID_BANCO_PREGUNTA_PVE=#=XID_BANCO_PREGUNTA_PVE#' class='btn btn-primary btn-sm modalMTC' data-toggle='tooltip' data-placement='bottom' title='Editar Pregunta'><i class='fa fa-pencil'></i></button> ",
                width: 60
            }]    
    });
}
