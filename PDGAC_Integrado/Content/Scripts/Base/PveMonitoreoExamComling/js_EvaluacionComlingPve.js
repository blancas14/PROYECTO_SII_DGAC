$(function () {
    $FRMSAVEEVALUACIONCOMLINGPVE = $("#frmSaveEvaluacionComlingPve");

    $(".check", $FRMSAVEEVALUACIONCOMLINGPVE).click(function (e) {
        e.preventDefault();

        var objData = {
            XID_EVALUACION_COMLING_PVE: $("#XID_EVALUACION_COMLING_PVE", $FRMSAVEEVALUACIONCOMLINGPVE).val(),
            COD_EVALUACION_COMLING: $("#COD_EVALUACION_COMLING", $FRMSAVEEVALUACIONCOMLINGPVE).val()
        };
        console.log("check", objData);
        $.ajax({
            type: "POST",
            dataType: "json",
            url: "/PveMonitoreoExamComling/AjaxEnableEvaluacionComlingPve",
            data: objData,
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                if (!data.Rpta) {
                    showErrorModelState("frmSaveEvaluacionComlingPve", data.Errors);
                } else {
                    enableEvaluacionComling(data.COD_CONEXION, objData.COD_EVALUACION_COMLING);
                    $("#contenedor").modal("hide");
                }
                desbloqObject();
            }
        });
    });

    $(".times", $FRMSAVEEVALUACIONCOMLINGPVE).click(function (e) {
        e.preventDefault();

        var objData = {
            XID_EVALUACION_COMLING_PVE: $("#XID_EVALUACION_COMLING_PVE", $FRMSAVEEVALUACIONCOMLINGPVE).val(),
            MOTIVO: $("#MOTIVO", $FRMSAVEEVALUACIONCOMLINGPVE).val()
        };

        $.ajax({
            type: "POST",
            dataType: "json",
            url: "/PveMonitoreoExamComling/AjaxCancelEvaluacionComlingPve",
            data: objData,
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                if (!data.Rpta) {
                    showErrorModelState("frmSaveEvaluacionComlingPve", data.Errors);
                } else {
                    cancelEvaluacionComling(data.COD_CONEXION);
                    $("#contenedor").modal("hide");
                }
                desbloqObject();
            }
        });
    });

    $(".floppy", $FRMSAVEEVALUACIONCOMLINGPVE).click(function (e) {
        e.preventDefault();

        var objData = {
            XID_EVALUACION_COMLING_PVE: $("#XID_EVALUACION_COMLING_PVE", $FRMSAVEEVALUACIONCOMLINGPVE).val()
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
                    finishEvaluacionComling(data.COD_CONEXION);
                    $("#contenedor").modal("hide");
                }
                desbloqObject();
            }
        });
    });
});