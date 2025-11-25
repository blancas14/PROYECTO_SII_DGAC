$(function () {
    buildGridUserFile("");

    $("#gridUserFile").on("dblclick", "tr.k-state-selected", function () {
        var grid = $("#gridUserFile").data("kendoGrid");
        var dataItem = grid.dataItem(this);
        if (dataItem.IS_UNAUTHORIZED) {
            bootbox.alert("No tiene permisos para ver el contenido de esta carpeta.");
            return;
        }
        if (dataItem.IS_DIRECTORY) {
            buildGridUserFile(dataItem.FILE_NAME == ".." ? dataItem.PARENT : dataItem.FILE_PATH);
            return;
        } else {
            var url = "/Consultame/DownloadUserFile?fileName=" + dataItem.FILE_PATH;
            bloquoteObject();
            $.fileDownload(url, {
                httpMethod: "GET",
                successCallback: function () {
                    desbloqObject();
                },
                failCallback: function () {
                    desbloqObject();
                }
            });
            return false;
        }
    });

    $("#upload").click(function (e) {
        $("#fileInput").click();
    });

    $("#fileInput").change(function (e) {
        var files = this.files;
        if (files.length > 0) {
            var grid = $("#gridUserFile").data("kendoGrid");
            var firstRow = grid.table.find("tr").eq(0);
            var dataItem = grid.dataItem(firstRow);

            var formData = new FormData();

            formData.append("FILE_PATH", dataItem.FILE_PATH);

            for (let i = 0; i < files.length; i++) {
                formData.append("FILES", files[i]);
            }

            $.ajax({
                type: "POST",
                url: "/Consultame/SaveUserFile",
                processData: false,
                contentType: false,
                data: formData,
                beforeSend: function () {
                    bloquoteObject();
                },
                success: function (data) {
                    if (!data.Rpta) {
                        bootbox.alert(data.Message);
                    } else {
                        buildGridUserFile(data.Message);
                    }
                    desbloqObject();
                }
            });
        }
    });
});

function buildGridUserFile(dirName) {
    $("#gridUserFile").html("");

    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                dataType: "json",
                url: "/Consultame/SearchUserFile"
            },
            parameterMap: function (options, operation) {
                return {
                    dirName: dirName
                };
            }
        },
        schema: {
            model: {
                fields: {
                    FILE_PATH: { type: "string" },
                    FILE_TYPE: { type: "string" },
                    FILE_NAME: { type: "string" },
                    LAST_WRITE_TIME: { type: "string" },
                    IS_DIRECTORY: { type: "boolean" },
                    PARENT: { type: "string" },
                    IS_UNAUTHORIZED: { type: "boolean" },
                }
            }
        }
    });

    $("#gridUserFile").kendoGrid({
        dataSource: dataSource,
        scrollable: true,
        resizable: true,
        selectable: true,
        columns: [
            {
                field: "FILE_PATH",
                title: "Ruta",
                hidden: true
            }, {
                field: "FILE_NAME",
                title: "Nombre",
                width: 400
            }, {
                field: "LENGTH",
                title: "Tamaño",
                width: 200
            }, {

                field: "FILE_TYPE",
                title: "Tipo",
                width: 200
            }, {

                field: "LAST_WRITE_TIME",
                title: "Modificado",
                width: 200
            }]
    });

    $("#menu").kendoContextMenu({
        target: "#gridUserFile",
        filter: ".k-state-selected",
        select: function (e) {
            var grid = $("#gridUserFile").data("kendoGrid");
            var dataItem = grid.dataItem(e.target);
            if (dataItem.IS_DIRECTORY) {
                var url = "/Consultame/DownloadZip?dirName=" + dataItem.FILE_PATH;
                bloquoteObject();
                $.fileDownload(url, {
                    httpMethod: "GET",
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
            var grid = $("#gridUserFile").data("kendoGrid");
            var dataItem = grid.dataItem(e.target);
            if (dataItem.FILE_NAME == ".." || !dataItem.IS_DIRECTORY || dataItem.IS_UNAUTHORIZED) {
                e.preventDefault();
            }
        }
    });
}