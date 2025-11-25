$(function () {
    $("#frmSaveTipoMotorRpas").submit(function (e) {
        e.preventDefault();

        var objData = {
            XID_TIPO_MOTOR_RPAS: $("#XID_TIPO_MOTOR_RPAS", this).val(),
            DESCRIPCION: $("#DESCRIPCION", this).val(),
            FLG_ESTADO: $("#FLG_ESTADO", this).is(":checked")
        };
        
        $.ajax({
            type: "POST",
            dataType: "json",
            url: "/TipoMotorRpas/AjaxSaveTipoMotorRpas",
            data: objData,
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                if (!data.Rpta) {
                    showErrorModelState("frmSaveTipoMotorRpas", data.Errors);
                } else {
                    buildGridTipoMotorRpas();
                    $("#contenedor").modal("hide");
                }
                desbloqObject();
            }
        });
    });
});