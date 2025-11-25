$(function () {
    $("#frmSaveCategoriaRPASPve").submit(function (e) {
        e.preventDefault();

        var objData = {
            XID_CATEGORIA_RPAS_PVE: $("#XID_CATEGORIA_RPAS_PVE", this).val(),
            DESCRIPCION: $("#DESCRIPCION", this).val(),
            NOTA_APROBATORIA: $("#NOTA_APROBATORIA", this).intVal(),
            ANOTACION: $("#ANOTACION", this).val(),
            TIEMPO_TOTAL: $("#TIEMPO_TOTAL", this).intVal(),
            FLG_ESTADO: $("#FLG_ESTADO", this).is(":checked")
        };
        
        $.ajax({
            type: "POST",
            dataType: "json",
            url: "/PveCategoriaRPAS/AjaxSaveCategoriaRPASPve",
            data: objData,
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                if (!data.Rpta) {
                    showErrorModelState("frmSaveCategoriaRPASPve", data.Errors);
                } else {
                    buildGridCategoriaRPASPve();
                    $("#contenedor").modal("hide");
                }
                desbloqObject();
            }
        });
    });
});