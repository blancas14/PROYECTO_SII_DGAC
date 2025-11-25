$(function () {
    $("#frmCancelReservaExamTeoricoPve").submit(function (e) {
        e.preventDefault();

        var objData = {
            XFECHA_EVALUACION: $("#XFECHA_EVALUACION", this).val(),
            ID_ESTADO_TRAMITE_PVE: $("[name=ID_ESTADO_TRAMITE_PVE]:checked", this).val(),
            COMENTARIO: $("#COMENTARIO", this).val()
        };

        $.ajax({
            type: "POST",
            dataType: "json",
            url: "/PveReservaExamTeorico/AjaxCancelAllReservaExamTeoricoPve",
            data: objData,
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                if (!data.Rpta) {
                    showErrorModelState("frmCancelReservaExamTeoricoPve", data.Errors);
                } else {
                    buildSchedulerReservaExamTeoricoPve();
                    $("#contenedor").modal("hide");
                }
                desbloqObject();
            }
        });
    });
});