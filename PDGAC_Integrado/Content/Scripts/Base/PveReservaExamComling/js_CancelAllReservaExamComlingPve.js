$(function () {
    $("#frmCancelReservaExamComlingPve").submit(function (e) {
        e.preventDefault();

        var objData = {
            XFECHA_EVALUACION: $("#XFECHA_EVALUACION", this).val(),
            ID_ESTADO_TRAMITE_PVE: $("[name=ID_ESTADO_TRAMITE_PVE]:checked", this).val(),
            COMENTARIO: $("#COMENTARIO", this).val()
        };

        $.ajax({
            type: "POST",
            dataType: "json",
            url: "/PveReservaExamComling/AjaxCancelAllReservaExamComlingPve",
            data: objData,
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                if (!data.Rpta) {
                    showErrorModelState("frmCancelReservaExamComlingPve", data.Errors);
                } else {
                    buildSchedulerReservaExamComlingPve();
                    $("#contenedor").modal("hide");
                }
                desbloqObject();
            }
        });
    });
});