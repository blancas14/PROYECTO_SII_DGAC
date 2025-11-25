$(function () {
    $("#frmSaveEvaluacionComlingPve").submit(function (e) {
        e.preventDefault();

        var objData = {
            XID_EVALUACION_COMLING_PVE: $("#XID_EVALUACION_COMLING_PVE", this).val()
        };

        $.ajax({
            type: "POST",
            dataType: "json",
            url: "/PveMonitoreoExamComling/AjaxFinishEvaluacionComlingPve",
            data: objData,
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                if (!data.Rpta) {
                    showErrorModelState("frmSaveEvaluacionComlingPve", data.Errors);
                } else {
                    buildPartialEvaluacionComlingPve();
                    $("#contenedor").modal("hide");
                }
                desbloqObject();
            }
        });
    });
});