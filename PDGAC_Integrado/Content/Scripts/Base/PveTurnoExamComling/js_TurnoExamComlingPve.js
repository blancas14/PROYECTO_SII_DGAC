$(function () {
    $("#frmSaveTurnoExamComlingPve").submit(function (e) {
        e.preventDefault();

        var objData = {
            XID_TURNO_EXAMEN_PVE: $("#XID_TURNO_EXAMEN_PVE", this).val(),
            HORA_INICIAL: $("#HORA_INICIAL", this).val(),
            TIEMPO_TOTAL: $("#TIEMPO_TOTAL", this).val() || "0",
            CAPACIDAD: $("#CAPACIDAD", this).val() || "0",
            FLG_ESTADO: $("#FLG_ESTADO", this).is(":checked")
        };
        
        $.ajax({
            type: "POST",
            dataType: "json",
            url: "/PveTurnoExamComling/AjaxSaveTurnoExamComlingPve",
            data: objData,
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                if (!data.Rpta) {
                    showErrorModelState("frmSaveTurnoExamComlingPve", data.Errors);
                } else {
                    buildGridTurnoExamComlingPve();
                    $("#contenedor").modal("hide");
                }
                desbloqObject();
            }
        });
    });
});