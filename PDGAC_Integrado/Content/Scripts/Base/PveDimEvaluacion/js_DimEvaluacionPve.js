$(function () {
    $FRMSAVEDIMEVALUACIONPVE = $("#frmSaveDimEvaluacionPve");

    $("#COLOR_FONDO", $FRMSAVEDIMEVALUACIONPVE).css("width", "100%").kendoColorPicker({
        buttons: false
    });

    $("#frmSaveDimEvaluacionPve").submit(function (e) {
        e.preventDefault();

        var objData = {
            XID_DIM_EVALUACION_PVE: $("#XID_DIM_EVALUACION_PVE", this).val(),
            DESCRIPCION: $("#DESCRIPCION", this).val(),
            COLOR_FONDO: $("#COLOR_FONDO", this).val(),
            FLG_ESTADO: $("#FLG_ESTADO", this).is(":checked")
        };
        
        $.ajax({
            type: "POST",
            dataType: "json",
            url: "/PveDimEvaluacion/AjaxSaveDimEvaluacionPve",
            data: objData,
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                if (!data.Rpta) {
                    showErrorModelState("frmSaveDimEvaluacionPve", data.Errors);
                } else {
                    buildGridDimEvaluacionPve();
                    $("#contenedor").modal("hide");
                }
                desbloqObject();
            }
        });
    });
});