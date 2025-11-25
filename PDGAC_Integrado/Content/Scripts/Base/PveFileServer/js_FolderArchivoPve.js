$(function () {
    $("#frmSaveArchivoExamenPve").submit(function (e) {
        e.preventDefault();

        var objData = {
            XID_ARCHIVO_EXAMEN_PVE: $("#XID_ARCHIVO_EXAMEN_PVE", this).val(),
            ID_TIPO_ARCHIVO_PVE: 1,
            XP_ID_ARCHIVO_EXAMEN_PVE: $("#XP_ID_ARCHIVO_EXAMEN_PVE", this).val(),
            DESCRIPCION: $("#DESCRIPCION", this).val()
        };
        
        $.ajax({
            type: "POST",
            dataType: "json",
            url: "/PveFileServer/AjaxSaveArchivoExamenPve",
            data: objData,
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                if (!data.Rpta) {
                    showErrorModelState("frmSaveArchivoExamenPve", data.Errors);
                } else {
                    var treeview = $("#treeViewArchivoExamenPve").data("kendoTreeView");
                    var selectedNode = treeview.select();

                    if (selectedNode.length == 0) {
                        selectedNode = null;
                    }

                    if (!objData.XID_ARCHIVO_EXAMEN_PVE) {
                        treeview.append({
                            XID_ARCHIVO_EXAMEN_PVE: data.Data,
                            ID_TIPO_ARCHIVO_PVE: 1,
                            DESCRIPCION: objData.DESCRIPCION,
                            DESC_TIPO_ARCHIVO_PVE: "FOLDER",
                            TAMANO: 0,
                            URL_ARCHIVO: "",
                            XFEC_REG: kendo.toString(new Date(), "dd/MM/yyyy HH:mm:ss tt").toUpperCase(),
                            XFEC_ACT: ""
                        }, selectedNode);
                    } else {
                        var node = treeview.dataItem(selectedNode);
                        node.set("DESCRIPCION", objData.DESCRIPCION);
                    }

                    $("#contenedor").modal("hide");
                }
                desbloqObject();
            }
        });
    });
});