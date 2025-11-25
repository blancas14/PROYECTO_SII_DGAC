$(function () {
    $("#frmSaveTemaRPASPve").submit(function (e) {
        e.preventDefault();

        var objData = {
            XID_TEMA_RPAS_PVE: $("#XID_TEMA_RPAS_PVE", this).val(),
            DESCRIPCION: $("#DESCRIPCION", this).val(),
            FLG_ESTADO: $("#FLG_ESTADO", this).is(":checked")
        };
        
        $.ajax({
            type: "POST",
            dataType: "json",
            url: "/PveTemaRPAS/AjaxSaveTemaRPASPve",
            data: objData,
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                if (!data.Rpta) {
                    showErrorModelState("frmSaveTemaRPASPve", data.Errors);
                } else {
                    buildGridTemaRPASPve();
                    $("#contenedor").modal("hide");
                }
                desbloqObject();
            }
        });
    });
});