$(function () {
    $('[data-toggle="tooltip"]').tooltip();

    $("#XID_CATEGORIA_RPAS_PVE").css("width", "100%").kendoComboBox({
        filter: "contains",
        dataTextField: "DESCRIPCION",
        dataValueField: "XID_CATEGORIA_RPAS_PVE",
        change: function (e) {
            (this.select() == -1) && this.value("");
        }
    });

    $("#XID_TEMA_RPAS_PVE").css("width", "100%").kendoComboBox({
        filter: "contains",
        dataTextField: "DESCRIPCION",
        dataValueField: "XID_TEMA_RPAS_PVE",
        change: function (e) {
            (this.select() == -1) && this.value("");
        }
    });

    buildGridCategoriaTemaRPAS();

    $("#frmSearchCategoriaTemaRPAS").submit(function (e) {
        e.preventDefault();
        buildGridCategoriaTemaRPAS();
    });

    $("#frmSearchCategoriaTemaRPAS").on("reset", function (e) {
        e.preventDefault();
        $("#XID_CATEGORIA_RPAS_PVE").data("kendoComboBox").value("");
        $("#XID_TEMA_RPAS_PVE").data("kendoComboBox").value("");
        $("#FLG_ESTADO_ACTIVO").prop("checked", true);
        buildGridCategoriaTemaRPAS();
    });
});

function buildGridCategoriaTemaRPAS() {
    $("#gridCategoriaTemaRPAS").html("");
    
    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                dataType: "json",
                url: "/PveCategoriaTemaRPAS/AjaxSearchCategoriaTemaRPAS"
            },
            parameterMap: function (options, operation) {
                return {
                    XID_CATEGORIA_RPAS_PVE: $("#XID_CATEGORIA_RPAS_PVE").val(),
                    XID_TEMA_RPAS_PVE: $("#XID_TEMA_RPAS_PVE").val(),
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
                    XID_CATEGORIA_TEMA_RPAS: { type: "string" },
                    XID_CATEGORIA_RPAS_PVE: { type: "string" },
                    XID_TEMA_RPAS_PVE: { type: "string" },
                    DESC_CATEGORIA_RPAS_PVE: { type: "string" },
                    DESC_TEMA_RPAS_PVE: { type: "string" },
                    CNT_PREGUNTA_CAT_TEMA: { type: "number" },
                    FLG_ESTADO: { type: "boolean" }
                }
            }
        },
        pageSize: 10,
        serverPaging: true,
        group: [
            { field: "DESC_CATEGORIA_RPAS_PVE" }
        ]
    });

    $("#gridCategoriaTemaRPAS").kendoGrid({
        dataSource: dataSource,
        scrollable: true,
        pageable: true,
        resizable: true,
        columns: [
            {
                field: "XID_CATEGORIA_TEMA_RPAS",
                title: "XID_CATEGORIA_TEMA_RPAS",
                hidden: true
            }, {

                field: "DESC_CATEGORIA_RPAS_PVE",
                title: "CATEGORÍA",
                hidden: true
            }, {

                field: "DESC_TEMA_RPAS_PVE",
                title: "TEMA",
                width: 120
            }, {
                field: "CNT_PREGUNTA_CAT_TEMA",
                title: "# PREGUNTAS POR TEMA",
                width: 60
            }, {
                field: "FLG_ESTADO",
                title: "ESTADO",
                template: "# if (FLG_ESTADO == true) {# <input type='checkbox' checked='checked' disabled='disabled'/> # } else {# <input type='checkbox' disabled='disabled'/> #} #",
                width: 80
            },
            {
                title: "<div align=center>ACCIONES</div>",
                template: "<button type='button' data-url='/PveCategoriaTemaRPAS/CategoriaTemaRPAS?XID_CATEGORIA_TEMA_RPAS=#=XID_CATEGORIA_TEMA_RPAS#' class='btn btn-primary btn-sm modalMTC' data-toggle='tooltip' data-placement='bottom' title='EDITAR TEMA'><i class='fa fa-pencil'></i></button> ",
                width: 100
            }]    
    });
}
