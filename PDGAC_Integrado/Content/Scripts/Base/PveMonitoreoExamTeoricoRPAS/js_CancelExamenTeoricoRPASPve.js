$(function () {
    $("#frmCancelExamenTeoricoRpasPve").submit(function (e) {
        e.preventDefault();

        var objData = {
            XID_EXAMEN_TEORICO_RPAS_PVE: $("#XID_EXAMEN_TEORICO_RPAS_PVE", this).val(),
            MOTIVO: $("#MOTIVO", this).val(),
            COD_EXAMEN_TEORICO_RPAS: $("#COD_EXAMEN_TEORICO_RPAS", this).val()
        };

        $.ajax({
            type: "POST",
            dataType: "json",
            url: "/PveMonitoreoExamTeoricoRPAS/AjaxCancelExamenTeoricoRpasPve",
            data: objData,
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                if (!data.Rpta) {
                    showErrorModelState("frmCancelExamenTeoricoRpasPve", data.Errors);
                } else {
                    //cancelExamenTeoricoPve(data.COD_CONEXION);
                    buildPartialExamenTeoricoRpasPve();
                    $("#contenedor").modal("hide");
                }
                desbloqObject();
            }
        });
    });
});