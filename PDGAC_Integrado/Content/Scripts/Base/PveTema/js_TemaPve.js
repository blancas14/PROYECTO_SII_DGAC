$(function () {
    $("#frmSaveTemaPve").submit(function (e) {
        e.preventDefault();

        var objData = {
            XID_TEMA_PVE: $("#XID_TEMA_PVE", this).val(),
            DESCRIPCION: $("#DESCRIPCION", this).val(),
            ANOTACION: $("#ANOTACION", this).val(),
            FLG_ESTADO: $("#FLG_ESTADO", this).is(":checked")
        };
        
        $.ajax({
            type: "POST",
            dataType: "json",
            url: "/PveTema/AjaxSaveTemaPve",
            data: objData,
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                if (!data.Rpta) {
                    showErrorModelState("frmSaveTemaPve", data.Errors);
                } else {
                    buildGridTemaPve();
                    $("#contenedor").modal("hide");
                }
                desbloqObject();
            }
        });
    });
});