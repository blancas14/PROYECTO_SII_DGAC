$(function () {
    $("#frmSaveMarcaRpas").submit(function (e) {
        e.preventDefault();

        var objData = {
            XID_MARCA_RPAS: $("#XID_MARCA_RPAS", this).val(),
            DESCRIPCION: $("#DESCRIPCION", this).val(),
            FLG_ESTADO: $("#FLG_ESTADO", this).is(":checked")
        };
        
        $.ajax({
            type: "POST",
            dataType: "json",
            url: "/MarcaRpas/AjaxSaveMarcaRpas",
            data: objData,
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                if (!data.Rpta) {
                    showErrorModelState("frmSaveMarcaRpas", data.Errors);
                } else {
                    buildGridMarcaRpas();
                    $("#contenedor").modal("hide");
                }
                desbloqObject();
            }
        });
    });
});