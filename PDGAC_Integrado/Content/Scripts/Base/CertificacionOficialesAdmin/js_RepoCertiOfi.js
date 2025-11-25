$(function () {
    $("#XID_PERSONA_JURIDICA").css("width", "100%").kendoComboBox({
        filter: "contains",
        dataTextField: "DESCRIPCION",
        dataValueField: "XID_PERSONA_JURIDICA",
        change: function (e) {
            (this.select() == -1) && this.value("");
        }
    });
    $("#XID_CIUDAD").css("width", "100%").kendoComboBox({
        filter: "contains",
        dataTextField: "DESCRIPCION",
        dataValueField: "XID_CIUDAD",
        change: function (e) {
            (this.select() == -1) && this.value("");
        }
    });
    $("#XID_RAP_CERTI_OFI").css("width", "100%").kendoDropDownList();
    $("#DESC_ANO").css("width", "100%").kendoDropDownList();
    $("#DESC_MES").css("width", "100%").kendoDropDownList();

    buildTreeViewRepoCertiOfi();

    $("#frmSearchRepoCertiOfi").submit(function (e) {
        e.preventDefault();
        $("#nivel").val("");
        if ($("#FLG_DOWNLOAD").is(":checked")) {
            downloadSearchRepoCertiOfi();
        } else {
            buildTreeViewRepoCertiOfi();
        }
    });

    $("#frmSearchRepoCertiOfi").on("reset", function (e) {
        e.preventDefault();
        $("#nivel").val("");
        $("#XID_PERSONA_JURIDICA").data("kendoComboBox").value("");
        $("#XID_CIUDAD").data("kendoComboBox").value("");
        $("#XID_RAP_CERTI_OFI").data("kendoDropDownList").value("");
        $("#DESC_ANO").data("kendoDropDownList").value("");
        $("#DESC_MES").data("kendoDropDownList").value("");
        $("#FLG_DOWNLOAD").prop("checked", false);
        buildTreeViewRepoCertiOfi();
    });
});

function buildTreeViewRepoCertiOfi() {
    if ($("#treeViewRepoCertiOfi").data("kendoTreeView")) {
        $("#treeViewRepoCertiOfi").data("kendoTreeView").destroy();
    }

    $("#treeViewRepoCertiOfi").html("");
    $("#viewerRepoCertiOfi").html("");

    var dataSource = new kendo.data.HierarchicalDataSource({
        transport: {
            read: {
                dataType: "json",
                url: "/CertificacionOficialesAdmin/AjaxSearchRepoCertiOfi"
            },
            parameterMap: function (options, operation) {
                return {
                    id: options.id,
                    nivel: $("#nivel").val(),
                    XID_PERSONA_JURIDICA: $("#XID_PERSONA_JURIDICA").val(),
                    XID_RAP_CERTI_OFI: $("#XID_RAP_CERTI_OFI").val(),
                    XID_CIUDAD: $("#XID_CIUDAD").val(),
                    DESC_ANO: $("#DESC_ANO").val(),
                    DESC_MES: $("#DESC_MES").val()
                };
            }
        },
        schema: {
            model: {
                id: "id",
                hasChildren: "hasChildren"
            }
        }
    });

    $("#treeViewRepoCertiOfi").kendoTreeView({
        dataSource: dataSource,
        dataTextField: "title",
        select: function (e) {
            $("#viewerRepoCertiOfi").html("");
            var dataItem = this.dataItem(e.node);
            if (dataItem && dataItem.nivel == 6) {
                var url = '/CertificacionOficialesAdmin/DownloadRepoCertiOfi?COD_CERTIFICACION_OFICIALES=' + dataItem.id;
                $("<iframe style='width:100%;height:100% !important' allowfullscreen webkitallowfullscreen></iframe>").attr("src", "/ViewerJS/#" + url).appendTo("#viewerRepoCertiOfi").load(function () {
                    $(this).contents().find("#documentName").css("display", "none");
                    $(this).contents().find('#toolbarRight').css("display", "none");
                });
            }
        },
        expand: function (e) {
            $("#nivel").val("");
            var dataItem = this.dataItem(e.node);
            if (dataItem) {
                $("#nivel").val(dataItem.nivel);
            }
        }
    });

    $("#menu").kendoContextMenu({
        target: "#treeViewRepoCertiOfi",
        filter: ".k-state-selected",
        select: function (e) {
            var treeview = $("#treeViewRepoCertiOfi").data("kendoTreeView");
            var dataItem = treeview.dataItem(e.target);
            if (dataItem && dataItem.nivel != 6) {
                var url = "/CertificacionOficialesAdmin/DownloadZipRepoCertiOfi";
                bloquoteObject();
                $.fileDownload(url, {
                    httpMethod: "GET",
                    data: {
                        id: dataItem.id,
                        nivel: dataItem.nivel
                    },
                    successCallback: function () {
                        desbloqObject();
                    },
                    failCallback: function () {
                        desbloqObject();
                    }
                });
                return false;
            }
        },
        open: function (e) {
            var treeview = $("#treeViewRepoCertiOfi").data("kendoTreeView");
            var dataItem = treeview.dataItem(e.target);
            if (dataItem && dataItem.nivel == 6) {
                e.preventDefault();
            }
        }
    });
}

function downloadSearchRepoCertiOfi() {
    var url = "/CertificacionOficialesAdmin/DownloadZipSearchCertiOfi";
    bloquoteObject();
    $.fileDownload(url, {
        httpMethod: "GET",
        data: {
            XID_PERSONA_JURIDICA: $("#XID_PERSONA_JURIDICA").val(),
            XID_RAP_CERTI_OFI: $("#XID_RAP_CERTI_OFI").val(),
            XID_CIUDAD: $("#XID_CIUDAD").val(),
            DESC_ANO: $("#DESC_ANO").val(),
            DESC_MES: $("#DESC_MES").val()
        },
        successCallback: function () {
            desbloqObject();
        },
        failCallback: function () {
            desbloqObject();
        }
    });
    return false;
}