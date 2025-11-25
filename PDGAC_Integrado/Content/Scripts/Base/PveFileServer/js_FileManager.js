$(function () {
    $FRMSELECTFILEMANAGER = $("#frmSelectFileManager");

    buildTreeViewArchivoExamenPve();
    buildGridArchivoExamenPve();

    $("#frmSelectFileManager").submit(function (e) {
        e.preventDefault();
        var grid = $("#gridArchivoExamenPve").data("kendoGrid");
        var selected = grid.select();
        var dataItem = grid.dataItem(selected);
        var inputTarget = $("#INPUT_TARGET", $FRMSELECTFILEMANAGER).val();
        var outputTarget = $("#OUTPUT_TARGET", $FRMSELECTFILEMANAGER).val();
        if (selected.length > 0) {
            $("#" + outputTarget).find("#" + inputTarget).val(dataItem.URL_ARCHIVO);
            $("#" + outputTarget).find("#" + inputTarget.replace("URL_", "")).val(dataItem.DESCRIPCION);
            var template = kendo.template($("#templateArchivoExamenPve").html());
            $("#" + outputTarget).find("[data-for='" + inputTarget + "']").html(template(dataItem));
        } else {
            $("#" + outputTarget).find("#" + inputTarget).val("");
            $("#" + outputTarget).find("#" + inputTarget.replace("URL_", "")).val("");
            $("#" + outputTarget).find("[data-for='" + inputTarget + "']").html("");
        }
        $("#contenedor2").modal("hide");
    });

    $(".tv-reset").click(function (e) {
        e.preventDefault();
        $("#XID_ARCHIVO_EXAMEN_PVE", $FRMSELECTFILEMANAGER).val("");
        $("#treeViewArchivoExamenPve").data("kendoTreeView").select($());
        buildGridArchivoExamenPve();
        buildPartialArchivoExamenPve();
    });

    $("#contenedor2").on("hidden.bs.modal", function (e) {
        $(this).find("audio").each(function () {
            this.pause();
            this.currentTime = 0;
        });
    });
});

function buildTreeViewArchivoExamenPve() {
    $("#treeViewArchivoExamenPve").html("");

    var dataSource = new kendo.data.HierarchicalDataSource({
        transport: {
            read: {
                dataType: "json",
                url: "/PveFileServer/AjaxSearchArchivoExamenPve?ID_TIPO_ARCHIVO_PVE=1"
            }
        },
        schema: {
            model: {
                id: "XID_ARCHIVO_EXAMEN_PVE",
                hasChildren: "FLG_FOLDER_PADRE"
            }
        }
    });

    $("#treeViewArchivoExamenPve").kendoTreeView({
        dataSource: dataSource,
        dataTextField: "DESCRIPCION",
        select: function (e) {
            var treeView = this;

            var dataItem = treeView.dataItem(e.node);

            if (dataItem) {
                $("#XID_ARCHIVO_EXAMEN_PVE", $FRMSELECTFILEMANAGER).val(dataItem.XID_ARCHIVO_EXAMEN_PVE);
            } else {
                $("#XID_ARCHIVO_EXAMEN_PVE", $FRMSELECTFILEMANAGER).val("");
            }

            buildGridArchivoExamenPve();
            buildPartialArchivoExamenPve(dataItem);
        }
    });
}

function buildGridArchivoExamenPve() {
    $("#gridArchivoExamenPve").html("");

    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                dataType: "json",
                url: "/PveFileServer/AjaxSearchArchivoExamenPve"
            },
            parameterMap: function (options, operation) {
                return {
                    XID_ARCHIVO_EXAMEN_PVE: $("#XID_ARCHIVO_EXAMEN_PVE", $FRMSELECTFILEMANAGER).val(),
                    ID_TIPO_ARCHIVO_PVE: $("#ID_TIPO_ARCHIVO_PVE", $FRMSELECTFILEMANAGER).val()
                };
            }
        },
        schema: {
            model: {
                fields: {
                    XID_ARCHIVO_EXAMEN_PVE: { type: "string" },
                    ID_TIPO_ARCHIVO_PVE: { type: "number" },
                    DESCRIPCION: { type: "string" },
                    URL_ARCHIVO: { type: "string" },
                    XFEC_REG: { type: "string" },
                    XFEC_ACT: { type: "string" },
                    TAMANO: { type: "number" }
                }
            }
        }
    });

    $("#gridArchivoExamenPve").kendoGrid({
        dataSource: dataSource,
        scrollable: true,
        resizable: true,
        selectable: true,
        height: 350,
        columns: [
            {
                field: "XID_ARCHIVO_EXAMEN_PVE",
                title: "XID_ARCHIVO_EXAMEN_PVE",
                hidden: true
            }, {

                field: "DESCRIPCION",
                title: "CATEGORÍA",
                width: 150
            }, {
                field: "XFEC_REG",
                title: "FEC. CREACIÓN",
                width: 100
            }, {

                field: "TAMANO",
                title: "TAMAÑO",
                template: "# if (ID_TIPO_ARCHIVO_PVE > 1) {# #=formatBytes(TAMANO)# #} #",
                width: 60
            }],
        change: function (e) {
            var selected = this.select();
            var dataItem = this.dataItem(selected);
            buildPartialArchivoExamenPve(dataItem);
        }
    });
}

function buildPartialArchivoExamenPve(dataItem) {
    if (dataItem) {
        var template = kendo.template($("#templateFileManager").html());
        $("#partialArchivoExamenPve").html(template(dataItem));
    } else {
        $("#partialArchivoExamenPve").html('<h4 class="text-center pt-3">Ningún archivo seleccionado</h4>');
    }
}