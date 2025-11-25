$(function () {
    $("#frmSaveTurnoExamTeoricoRPASPve").submit(function (e) {
        e.preventDefault();

        var objData = {
            XID_TURNO_EXAMEN_PVE: $("#XID_TURNO_EXAMEN_PVE", this).val(),
            HORA_INICIAL: $("#HORA_INICIAL", this).val(),
            TIEMPO_TOTAL: $("#TIEMPO_TOTAL", this).intVal(),
            CAPACIDAD: $("#CAPACIDAD", this).intVal(),
            FLG_ESTADO: $("#FLG_ESTADO", this).is(":checked")
        };
        
        $.ajax({
            type: "POST",
            dataType: "json",
            url: "/PveTurnoExamTeoricoRPAS/AjaxSaveTurnoExamTeoricoRPASPve",
            data: objData,
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                if (!data.Rpta) {
                    showErrorModelState("frmSaveTurnoExamTeoricoRPASPve", data.Errors);
                } else {
                    buildGridTurnoExamTeoricoRPASPve();
                    $("#contenedor").modal("hide");
                }
                desbloqObject();
            }
        });
    });
});