$(function () {
    $("#frmUpdateExamenTeoricoRpasPve").submit(function (e) {
        e.preventDefault();

        var objData = {
            XID_EXAMEN_TEORICO_RPAS_PVE: $("#XID_EXAMEN_TEORICO_RPAS_PVE", this).val(),
            ID_EVENTO_EXAMEN_PVE: $("#ID_EVENTO_EXAMEN_PVE", this).val(),
            COD_EXAMEN_TEORICO_RPAS: $("#COD_EXAMEN_TEORICO_RPAS", this).val()
        };

        $.ajax({
            type: "POST",
            dataType: "json",
            url: "/PveMonitoreoExamTeoricoRPAS/AjaxUpdateExamenTeoricoRpasPve",
            data: objData,
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                if (!data.Rpta) {
                    showErrorModelState("frmUpdateExamenTeoricoRpasPve", data.Errors);
                } else {
                    //updateExamenTeoricoPve(data.COD_CONEXION, objData.COD_EXAMEN_TEORICO_RPAS, objData.ID_EVENTO_EXAMEN_PVE);
                    buildPartialExamenTeoricoRpasPve();
                    $("#contenedor").modal("hide");
                }
                desbloqObject();
            }
        });
    });
});