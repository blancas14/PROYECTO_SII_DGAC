$(function () {
    $("#frmUpdateExamenTeoricoPve").submit(function (e) {
        e.preventDefault();
        console.log("llego");
        var objData = {
            XID_EXAMEN_TEORICO_PVE: $("#XID_EXAMEN_TEORICO_PVE", this).val(),
            ID_EVENTO_EXAMEN_PVE: $("#ID_EVENTO_EXAMEN_PVE", this).val(),
            COD_EXAMEN_TEORICO: $("#COD_EXAMEN_TEORICO", this).val()
        };

        $.ajax({
            type: "POST",
            dataType: "json",
            url: "/PveMonitoreoExamTeorico/AjaxUpdateExamemTeoricoPve",
            data: objData,
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                if (!data.Rpta) {
                    showErrorModelState("frmUpdateExamenTeoricoPve", data.Errors);
                } else {
                    updateExamenTeoricoPve(data.COD_CONEXION, objData.COD_EXAMEN_TEORICO, objData.ID_EVENTO_EXAMEN_PVE);
                    buildPartialExamenTeoricoPve();
                    $("#contenedor").modal("hide");
                }
                desbloqObject();
            }
        });
    });
});