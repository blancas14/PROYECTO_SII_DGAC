$(function () {
    $("#ID_TIPO_ARCHIVO_PVE").css("width", "100%").kendoDropDownList();

    buildTreeViewArchivoExamenPve();
    buildGridArchivoExamenPve();

    $("#frmSearchArchivoExamenPve").submit(function (e) {
        e.preventDefault();
        buildGridArchivoExamenPve();
    });

    $("#frmSearchArchivoExamenPve").on("reset", function (e) {
        e.preventDefault();
        $("#DESCRIPCION").val("");
        $("#ID_TIPO_ARCHIVO_PVE").data("kendoDropDownList").value("");
        buildGridArchivoExamenPve();
        buildPartialArchivoExamenPve();
    });

    $(".plus").click(function (e) {
        e.preventDefault();

        var objData = {
            XP_ID_ARCHIVO_EXAMEN_PVE: $("#XID_ARCHIVO_EXAMEN_PVE").val()
        };

        $.ajax({
            type: "GET",
            dataType: "html",
            url: "/PveFileServer/FolderArchivoPve",
            data: objData,
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                $(".seccionModal").html(data);
                $(".contenedor").modal('show');
                desbloqObject();
            }
        });
    });

    $(".upload").click(function (e) {
        e.preventDefault();

        var objData = {
            XP_ID_ARCHIVO_EXAMEN_PVE: $("#XID_ARCHIVO_EXAMEN_PVE").val()
        };

        $.ajax({
            type: "GET",
            dataType: "html",
            url: "/PveFileServer/ArchivoExamenPve",
            data: objData,
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                $(".seccionModal").html(data);
                $(".contenedor").modal('show');
                desbloqObject();
            }
        });
    });

    $(".tv-reset").click(function (e) {
        e.preventDefault();
        $("#XID_ARCHIVO_EXAMEN_PVE").val("");
        $("#URL_ARCHIVO").val("");
        $("#treeViewArchivoExamenPve").data("kendoTreeView").select($());
        buildGridArchivoExamenPve();
        buildPartialArchivoExamenPve();
    });

    $(".tv-edit").click(function (e) {
        e.preventDefault();

        var objData = {
            XID_ARCHIVO_EXAMEN_PVE: $("#XID_ARCHIVO_EXAMEN_PVE").val()
        };

        if (objData.XID_ARCHIVO_EXAMEN_PVE) {
            $.ajax({
                type: "GET",
                dataType: "html",
                url: "/PveFileServer/FolderArchivoPve",
                data: objData,
                beforeSend: function () {
                    bloquoteObject();
                },
                success: function (data) {
                    $(".seccionModal").html(data);
                    $(".contenedor").modal('show');
                    desbloqObject();
                }
            });
        }
    });

    $(".tv-trash").click(function (e) {
        e.preventDefault();

        var objData = {
            XID_ARCHIVO_EXAMEN_PVE: $("#XID_ARCHIVO_EXAMEN_PVE").val()
        };

        if (objData.XID_ARCHIVO_EXAMEN_PVE) {
            bootbox.confirm("¿Está seguro de que desea continuar?", function (result) {
                if (result) {
                    $.ajax({
                        type: "POST",
                        dataType: "json",
                        url: "/PveFileServer/AjaxDeleteArchivoExamenPve",
                        data: objData,
                        beforeSend: function () {
                            bloquoteObject();
                        },
                        success: function (data) {
                            if (!data.Rpta) {
                                console.log(data.Errors);
                            } else {
                                var treeview = $("#treeViewArchivoExamenPve").data("kendoTreeView");
                                var selectedNode = treeview.select();
                                treeview.remove(selectedNode);
                                $("#XID_ARCHIVO_EXAMEN_PVE").val("");
                                $("#URL_ARCHIVO").val("");
                                buildGridArchivoExamenPve();
                                buildPartialArchivoExamenPve();
                                $("#contenedor").modal("hide");
                            }
                            desbloqObject();
                        }
                    });
                }
            });
        }
    });

    $("body").on("click", ".trash", function (e) {
        e.preventDefault();

        var url = $(this).data("url");
        bootbox.confirm("¿Está seguro de que desea continuar?", function (result) {
            if (result) {
                $.ajax({
                    type: "POST",
                    dataType: "json",
                    url: url,
                    beforeSend: function () {
                        bloquoteObject();
                    },
                    success: function (data) {
                        if (!data.Rpta) {
                            console.log(data.Errors);
                        } else {
                            buildGridArchivoExamenPve();
                            buildPartialArchivoExamenPve();
                            $("#contenedor").modal("hide");
                        }
                        desbloqObject();
                    }
                });
            }
        });
    });

    $("body").on("click", ".download", function (e) {
        e.preventDefault();

        var url = $(this).data("url");

        bloquoteObject();

        $.fileDownload(url, {
            httpMethod: "POST",
            successCallback: function (url) {
                desbloqObject();
            },
            failCallback: function (responseHtml, url) {
                desbloqObject();
            }
        });

        return false;
    });

    $("body").on("click", "#divError", function (e) {
        e.preventDefault();
        $(this).hide(1000);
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
            var breadcrumb = [];

            var dataItem = treeView.dataItem(e.node);

            if (dataItem) {
                $("#XID_ARCHIVO_EXAMEN_PVE").val(dataItem.XID_ARCHIVO_EXAMEN_PVE);
            } else {
                $("#XID_ARCHIVO_EXAMEN_PVE").val("");
            }

            $(e.node)
                .parents("li")
                .andSelf()
                .each(function () {
                    var nodeText = $.trim(treeView.text(this));
                    breadcrumb.push(nodeText);
                });

            breadcrumb = breadcrumb.join(" / ");

            $("#URL_ARCHIVO").val(breadcrumb);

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
                    XID_ARCHIVO_EXAMEN_PVE: $("#XID_ARCHIVO_EXAMEN_PVE").val(),
                    DESCRIPCION: $("#DESCRIPCION").val(),
                    ID_TIPO_ARCHIVO_PVE: $("#ID_TIPO_ARCHIVO_PVE").data("kendoDropDownList").value()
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

function buildPartialArchivoExamenPve(data) {
    if (data) {
        var template = kendo.template($("#template").html());
        $("#partialArchivoExamenPve").html(template(data));
    } else {
        $("#partialArchivoExamenPve").html('<h4 class="text-center pt-3">Ningún archivo seleccionado</h4>');
    }
}