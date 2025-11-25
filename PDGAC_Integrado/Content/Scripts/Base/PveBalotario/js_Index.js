$(function () {
    $FRMSEARCHCATEGORIAENCABEZADO = $("#frmSearchCategoriaEncabezado");

    $('[data-toggle="tooltip"]').tooltip();

    $("#XID_ENCABEZADO_PVE", $FRMSEARCHCATEGORIAENCABEZADO).css("width", "100%").kendoDropDownList();

    buildGridCategoriaEncabezado();

    $("#frmSearchCategoriaEncabezado").submit(function (e) {
        e.preventDefault();
        buildGridCategoriaEncabezado();
    });

    $("#frmSearchCategoriaEncabezado").on("reset", function (e) {
        e.preventDefault();
        $("#XID_ENCABEZADO_PVE", $FRMSEARCHCATEGORIAENCABEZADO).data("kendoDropDownList").value("");
        $("#COD_CATEGORIA", $FRMSEARCHCATEGORIAENCABEZADO).val("");
        $("#DESC_CATEGORIA", $FRMSEARCHCATEGORIAENCABEZADO).val("");
        $("#FLG_ESTADO_ACTIVO", $FRMSEARCHCATEGORIAENCABEZADO).prop("checked", true);
        buildGridCategoriaEncabezado();
    });

    $("#gridCategoriaEncabezado").on("click", ".k-grid-DeleteCategoriaEncabezado", function (e) {
        e.preventDefault();

        var grid = $("#gridCategoriaEncabezado").data("kendoGrid");
        var dataItem = grid.dataItem($(e.currentTarget).closest("tr"));

        bootbox.confirm("¿Está seguro de que desea continuar?", function (result) {
            if (result) {
                $.ajax({
                    type: "POST",
                    dataType: "json",
                    url: "/PveBalotario/AjaxDeleteCategoriaEncabezado",
                    data: {
                        XID_CATEGORIA_ENCABEZADO: dataItem.XID_CATEGORIA_ENCABEZADO
                    },
                    beforeSend: function () {
                        bloquoteObject();
                    },
                    success: function (data) {
                        if (data.Rpta) {
                            buildGridCategoriaEncabezado();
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

function buildGridCategoriaEncabezado() {
    $("#gridCategoriaEncabezado").html("");
    
    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                dataType: "json",
                url: "/PveBalotario/AjaxSearchCategoriaEncabezado"
            },
            parameterMap: function (options, operation) {
                return {
                    XID_ENCABEZADO_PVE: $("#XID_ENCABEZADO_PVE", $FRMSEARCHCATEGORIAENCABEZADO).val(),
                    COD_CATEGORIA: $("#COD_CATEGORIA", $FRMSEARCHCATEGORIAENCABEZADO).val(),
                    DESC_CATEGORIA: $("#DESC_CATEGORIA", $FRMSEARCHCATEGORIAENCABEZADO).val(),
                    FLG_ESTADO: $("input[name=FLG_ESTADO]:checked", $FRMSEARCHCATEGORIAENCABEZADO).val(),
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
                    XID_CATEGORIA_ENCABEZADO: { type: "string" },
                    COD_CATEGORIA: { type: "string" },
                    DESC_CATEGORIA: { type: "string" },
                    FLG_IMAGEN_FIGURA: { type: "boolean" },
                    FLG_ESTADO: { type: "boolean" },
                    XFECHA_PUBLICACION: { type: "string" },
                    DESC_ENCABEZADO: { type: "string" }
                }
            }
        },
        pageSize: 10,
        serverPaging: true
    });

    $("#gridCategoriaEncabezado").kendoGrid({
        dataSource: dataSource,
        scrollable: true,
        pageable: true,
        resizable: true,
        columns: [
            {
                field: "XID_CATEGORIA_ENCABEZADO",
                title: "XID_CATEGORIA_ENCABEZADO",
                hidden: true
            }, {
                field: "DESC_ENCABEZADO",
                title: "ENCABEZADO",
                width: 200
            }, {
                field: "COD_CATEGORIA",
                title: "COD. CATEGORÍA",
                width: 100
            }, {

                field: "DESC_CATEGORIA",
                title: "CATEGORÍA",
                width: 200
            }, {
                field: "XFECHA_PUBLICACION",
                title: "FEC. PUBLICACIÓN",
                width: 100
            }, {
                field: "FLG_IMAGEN_FIGURA",
                title: "IMAGENES",
                template: "# if (FLG_IMAGEN_FIGURA == true) {# <i class='fa fa-file-pdf-o'></i> # } #",
                width: 80
            }, {
                field: "FLG_ESTADO",
                title: "ESTADO",
                template: "# if (FLG_ESTADO == true) {# <input type='checkbox' checked='checked' disabled='disabled'/> # } else {# <input type='checkbox' disabled='disabled'/> #} #",
                width: 80
            },
            {
                title: "<div align=center>ACCIONES</div>",
                template: "<button type='button' data-url='/PveBalotario/CategoriaEncabezado?XID_CATEGORIA_ENCABEZADO=#=XID_CATEGORIA_ENCABEZADO#' class='btn btn-primary btn-sm modalMTC' data-toggle='tooltip' data-placement='bottom' title='EDITAR PUBLICACIÓN'><i class='fa fa-pencil'></i></button> "
                    + "<button type='button' class='btn btn-danger btn-sm k-grid-DeleteCategoriaEncabezado' data-toggle='tooltip' data-placement='bottom' title='ELIMINAR PUBLICACIÓN'><i class='fa fa-trash'></i></button> ",
                width: 100
            }]    
    });
}
