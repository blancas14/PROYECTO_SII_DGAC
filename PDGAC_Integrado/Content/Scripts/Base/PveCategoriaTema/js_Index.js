$(function () {
    $FRMSEARCHCATEGORIATEMA = $("#frmSearchCategoriaTema");

    $('[data-toggle="tooltip"]').tooltip();

    $("#XID_CATEGORIA_PVE", $FRMSEARCHCATEGORIATEMA).css("width", "100%").kendoComboBox({
        filter: "contains",
        dataTextField: "DESCRIPCION",
        dataValueField: "XID_CATEGORIA_PVE",
        change: function (e) {
            (this.select() == -1) && this.value("");
        }
    });

    $("#XID_TEMA_PVE", $FRMSEARCHCATEGORIATEMA).css("width", "100%").kendoComboBox({
        filter: "contains",
        dataTextField: "DESCRIPCION",
        dataValueField: "XID_TEMA_PVE",
        change: function (e) {
            (this.select() == -1) && this.value("");
        }
    });

    buildGridCategoriaTema();

    $("#frmSearchCategoriaTema").submit(function (e) {
        e.preventDefault();
        buildGridCategoriaTema();
    });

    $("#frmSearchCategoriaTema").on("reset", function (e) {
        e.preventDefault();
        $("#XID_CATEGORIA_PVE", $FRMSEARCHCATEGORIATEMA).data("kendoDropDownList").value("");
        $("#XID_TEMA_PVE", $FRMSEARCHCATEGORIATEMA).data("kendoDropDownList").value("");
        $("#FLG_ESTADO_ACTIVO", $FRMSEARCHCATEGORIATEMA).prop("checked", true);
        buildGridCategoriaTema();
    });

    $("#gridCategoriaTema").on("click", ".k-grid-DeleteCategoriaTema", function (e) {
        e.preventDefault();

        var grid = $("#gridCategoriaTema").data("kendoGrid");
        var dataItem = grid.dataItem($(e.currentTarget).closest("tr"));

        bootbox.confirm("¿Está seguro de que desea continuar?", function (result) {
            if (result) {
                $.ajax({
                    type: "POST",
                    dataType: "json",
                    url: "/PveCategoriaTema/AjaxDeleteCategoriaTema",
                    data: {
                        XID_CATEGORIA_TEMA: dataItem.XID_CATEGORIA_TEMA
                    },
                    beforeSend: function () {
                        bloquoteObject();
                    },
                    success: function (data) {
                        if (data.Rpta) {
                            buildGridCategoriaTema();
                        } else {
                            addAlert(data.Errors["*"]);
                        }
                        desbloqObject();
                    }
                });
            }
        });
    });
});

function buildGridCategoriaTema() {
    $("#gridCategoriaTema").html("");
    
    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                dataType: "json",
                url: "/PveCategoriaTema/AjaxSearchCategoriaTema"
            },
            parameterMap: function (options, operation) {
                return {
                    XID_CATEGORIA_PVE: $("#XID_CATEGORIA_PVE", $FRMSEARCHCATEGORIATEMA).val(),
                    XID_TEMA_PVE: $("#XID_TEMA_PVE", $FRMSEARCHCATEGORIATEMA).val(),
                    FLG_ESTADO: $("input[name=FLG_ESTADO]:checked", $FRMSEARCHCATEGORIATEMA).val(),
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
                    XID_CATEGORIA_TEMA: { type: "string" },
                    COD_CATEGORIA: { type: "string" },
                    DESC_CATEGORIA: { type: "string" },
                    COD_TEMA: { type: "string" },
                    DESC_TEMA: { type: "string" },
                    NRO_PREGUNTA_CATEGORIA: { type: "number" },
                    NRO_PREGUNTA_TEMA: { type: "number" },
                    NRO_PREGUNTA_CATEGORIA_TEMA: { type: "number" },
                    FLG_ESTADO: { type: "boolean" }
                }
            }
        },
        pageSize: 10,
        serverPaging: true
    });

    $("#gridCategoriaTema").kendoGrid({
        dataSource: dataSource,
        scrollable: true,
        pageable: true,
        resizable: true,
        columns: [
            {
                field: "XID_CATEGORIA_TEMA",
                title: "XID_CATEGORIA_TEMA",
                hidden: true
            }, {
                field: "COD_CATEGORIA",
                title: "COD. CATEGORÍA",
                width: 120
            }, {

                field: "DESC_CATEGORIA",
                title: "CATEGORÍA",
                width: 120
            }, {
                field: "COD_TEMA",
                title: "COD. TEMA",
                width: 120
            }, {

                field: "DESC_TEMA",
                title: "TEMA",
                width: 120
            }, {
                field: "NRO_PREGUNTA_CATEGORIA",
                title: "TOTALES",
                template: kendo.template($("#template").html()),
                width: 160
            }, {
                field: "NRO_PREGUNTA_CATEGORIA_TEMA",
                title: "SELECCIONAR POR TEMA",
                width: 60
            }, {
                field: "FLG_ESTADO",
                title: "ESTADO",
                template: "# if (FLG_ESTADO == true) {# <input type='checkbox' checked='checked' disabled='disabled'/> # } else {# <input type='checkbox' disabled='disabled'/> #} #",
                width: 80
            },
            {
                title: "<div align=center>ACCIONES</div>",
                template: "<button type='button' data-url='/PveCategoriaTema/CategoriaTema?XID_CATEGORIA_TEMA=#=XID_CATEGORIA_TEMA#' class='btn btn-primary btn-sm modalMTC' data-toggle='tooltip' data-placement='bottom' title='EDITAR TEMA'><i class='fa fa-pencil'></i></button> "
                    + "<button type='button' class='btn btn-danger btn-sm k-grid-DeleteCategoriaTema' data-toggle='tooltip' data-placement='bottom' title='ELIMINAR TEMA'><i class='fa fa-trash'></i></button> ",
                width: 100
            }]    
    });
}
