$(function () {
    $("#frmSwitchExamenTeoricoPve").submit(function (e) {
        e.preventDefault();
        var objData = {
            XID_EXAMEN_TEORICO_PVE: $("#XID_EXAMEN_TEORICO_PVE", this).val(),
            FLG_ESTADO: !isTrue($("#FLG_ESTADO", this).val()),
            MOTIVO: $("#MOTIVO", this).val()
        };

        $.ajax({
            type: "POST",
            dataType: "json",
            url: "/PveExamenTeorico/AjaxSwitchExamenTeoricoPve",
            data: objData,
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                if (!data.Rpta) {
                    showErrorModelState("frmSwitchExamenTeoricoPve", data.Errors);
                } else {
                    buildGridExamenTeoricoPve();
                    $("#contenedor").modal("hide");
                }
                desbloqObject();
            }
        });
    });
});