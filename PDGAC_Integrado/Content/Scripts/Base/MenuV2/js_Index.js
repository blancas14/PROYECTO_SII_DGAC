$(function () {
    buildTreeViewMenu();

    $("#frmSearchMenu").submit(function (e) {
        e.preventDefault();
        buildTreeViewMenu();
    });

    $("#frmSearchMenu").on("reset", function (e) {
        e.preventDefault();
        $("#DESCRIPCION").val("");
        $("#FLG_ESTADO_INACTIVO").prop("checked", true);
        buildTreeViewMenu();
    });
});

function buildTreeViewMenu() {
    if ($("#treeViewMenu").data("kendoTreeView")) {
        $("#treeViewMenu").data("kendoTreeView").destroy();
    }

    $("#treeViewMenu").html("");

    var dataSource = new kendo.data.HierarchicalDataSource({
        transport: {
            read: function (options) {
                var objData = {
                    DESCRIPCION: $("#DESCRIPCION").val(),
                    FLG_ESTADO: $("input[name=FLG_ESTADO]:checked").val()
                };
                $.ajax({
                    type: "GET",
                    dataType: "json",
                    url: "/MenuV2/AjaxSearchMenu",
                    data: objData,
                    beforeSend: function () {
                        bloquoteDiv("#treeViewMenu")
                    },
                    success: function (data) {
                        options.success(data);
                    },
                    error: function (xhr) {
                        options.error(xhr);
                    },
                    complete: function () {
                        desbloqDiv("#treeViewMenu");
                    }
                });
            }
        },
        schema: {
            model: {
                children: "items"
            }
        }
    });

    $("#treeViewMenu").kendoTreeView({
        template: kendo.template($("#treeViewTemplate").html()),
        dataSource: dataSource,
        messages: {
            loading: "Cargando..."
        },
        dragAndDrop: true,
        select: function (e) {
            var dataItem = this.dataItem(e.node);

            if (dataItem) {
                $("#XID_MENU").val(dataItem.id);
            } else {
                $("#XID_MENU").val("");
            }
        },
        dragend: function (e) {
            var treeview = $("#treeViewMenu").data("kendoTreeView");
            var formData = new FormData();

            $.each(flattenTree(treeview.dataSource.view()), function (key, item) {
                if (item.parentId == treeview.dataItem(e.sourceNode).parentId && item.id != treeview.dataItem(e.sourceNode).id) {
                    formData.append("XIDS_MENU_ORIGEN", item.id);
                }
            });

            if (e.dropPosition == "over") {
                $.each(treeview.dataItem(e.sourceNode).parent(), function (key, item) {
                    formData.append("XIDS_MENU_DESTINO", item.id);
                });
                formData.append("XID_MENU_ORIGEN", treeview.dataItem(e.destinationNode).id);
            } else {
                $.each(treeview.dataItem(e.destinationNode).parent(), function (key, item) {
                    formData.append("XIDS_MENU_DESTINO", item.id);
                });
                formData.append("XID_MENU_ORIGEN", treeview.dataItem(e.destinationNode).parentId);
            }

            $.ajax({
                type: "POST",
                dataType: "json",
                url: "/MenuV2/AjaxMoveMenu",
                processData: false,
                contentType: false,
                data: formData,
                beforeSend: function () {
                    bloquoteObject();
                },
                success: function (data) {
                    if (!data.Rpta) {
                        addAlert("No se puede grabar")
                    } else {
                        $("#treeViewMenu").data("kendoTreeView").dataSource.read();
                    }
                    desbloqObject();
                }
            });
        },
        dataBound: function (e) {
            $('[data-toggle="tooltip"]').tooltip();
        }
    });

    $("#contextMenu").kendoContextMenu({
        target: "#treeViewMenu",
        filter: ".k-state-selected",
        select: function (e) {
            var button = $(e.item);
            var node = $(e.target);

            if (button.hasClass("tv-add")) {
                var objData = {
                    XID_MENU_ORIGEN: $("#XID_MENU").val()
                };

                $.ajax({
                    type: "GET",
                    dataType: "html",
                    url: "/MenuV2/Menu",
                    data: objData,
                    beforeSend: function () {
                        bloquoteObject();
                    },
                    success: function (data) {
                        $(".seccionModal").html(data);
                        $(".contenedor").modal("show");
                        desbloqObject();
                    }
                });
            } else if (button.hasClass("tv-edit")) {
                var objData = {
                    XID_MENU: $("#XID_MENU").val()
                };

                $.ajax({
                    type: "GET",
                    dataType: "html",
                    url: "/MenuV2/Menu",
                    data: objData,
                    beforeSend: function () {
                        bloquoteObject();
                    },
                    success: function (data) {
                        $(".seccionModal").html(data);
                        $(".contenedor").modal("show");
                        desbloqObject();
                    }
                });
            }
        }
    });
}