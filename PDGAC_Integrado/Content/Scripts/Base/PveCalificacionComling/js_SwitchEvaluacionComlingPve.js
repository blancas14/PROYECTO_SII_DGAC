$(function () {
    $("#frmSwitchEvaluacionComlingPve").submit(function (e) {
        e.preventDefault();
        var objData = {
            XID_EVALUACION_COMLING_PVE: $("#XID_EVALUACION_COMLING_PVE", this).val(),
            FLG_ESTADO: !isTrue($("#FLG_ESTADO", this).val()),
            MOTIVO: $("#MOTIVO", this).val()
        };

        $.ajax({
            type: "POST",
            dataType: "json",
            url: "/PveCalificacionComling/AjaxSwitchEvaluacionComlingPve",
            data: objData,
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                if (!data.Rpta) {
                    showErrorModelState("frmSwitchEvaluacionComlingPve", data.Errors);
                } else {
                    buildGridEvaluacionComlingPve();
                    $("#contenedor").modal("hide");
                }
                desbloqObject();
            }
        });
    });
});