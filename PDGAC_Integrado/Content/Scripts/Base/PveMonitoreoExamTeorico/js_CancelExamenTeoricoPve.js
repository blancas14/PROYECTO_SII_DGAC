$(function () {
    $("#frmCancelExamenTeoricoPve").submit(function (e) {
        e.preventDefault();

        var objData = {
            XID_EXAMEN_TEORICO_PVE: $("#XID_EXAMEN_TEORICO_PVE", this).val(),
            MOTIVO: $("#MOTIVO", this).val(),
            COD_EXAMEN_TEORICO: $("#COD_EXAMEN_TEORICO", this).val()
        };

        $.ajax({
            type: "POST",
            dataType: "json",
            url: "/PveMonitoreoExamTeorico/AjaxCancelExamemTeoricoPve",
            data: objData,
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                if (!data.Rpta) {
                    showErrorModelState("frmCancelExamenTeoricoPve", data.Errors);
                } else {
                    cancelExamenTeoricoPve(data.COD_CONEXION);
                    buildPartialExamenTeoricoPve();
                    $("#contenedor").modal("hide");
                }
                desbloqObject();
            }
        });
    });
});