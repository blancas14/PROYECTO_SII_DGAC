$(function () {
    $("#frmSaveCategoriaPve").submit(function (e) {
        e.preventDefault();

        var objData = {
            XID_CATEGORIA_PVE: $("#XID_CATEGORIA_PVE", this).val(),
            DESCRIPCION: $("#DESCRIPCION", this).val(),
            NOTA_APROBATORIA: $("#NOTA_APROBATORIA", this).val() || "0",
            ANOTACION: $("#ANOTACION", this).val(),
            TIEMPO_TOTAL: $("#TIEMPO_TOTAL", this).val() || "0",
            FLG_ESTADO: $("#FLG_ESTADO", this).is(":checked")
        };
        
        $.ajax({
            type: "POST",
            dataType: "json",
            url: "/PveCategoria/AjaxSaveCategoriaPve",
            data: objData,
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                if (!data.Rpta) {
                    showErrorModelState("frmSaveCategoriaPve", data.Errors);
                } else {
                    buildGridCategoriaPve();
                    $("#contenedor").modal("hide");
                }
                desbloqObject();
            }
        });
    });
});