$(function () {
    $("#frmCancelReservaExamComlingPve").submit(function (e) {
        e.preventDefault();

        var objData = {
            XID_RESERVA_EXAMEN_PVE: $("#XID_RESERVA_EXAMEN_PVE", this).val(),
            ID_ESTADO_TRAMITE_PVE: $("[name=ID_ESTADO_TRAMITE_PVE]:checked", this).val(),
            COMENTARIO: $("#COMENTARIO", this).val()
        };

        $.ajax({
            type: "POST",
            dataType: "json",
            url: "/PveReservaExamComling/AjaxCancelReservaExamComlingPve",
            data: objData,
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                if (!data.Rpta) {
                    showErrorModelState("frmCancelReservaExamComlingPve", data.Errors);
                } else {
                    if (data.IsProcessComplete) {
                        addKendoMessage("upload-success", "successTemplate", "", data.Message);
                    }
                    buildSchedulerReservaExamComlingPve();
                    $("#contenedor").modal("hide");
                }
                desbloqObject();
            }
        });
    });
});