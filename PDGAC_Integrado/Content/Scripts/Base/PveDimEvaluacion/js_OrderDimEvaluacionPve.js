$(function () {
    $("#listViewDimEvaluacionPve").kendoSortable({
        disabled: ".disabled",
        placeholder: function (element) {
            return element.clone().addClass("k-state-hover").css("opacity", 0.65);
        }
    });

    $("#frmSaveDimEvaluacionPve").submit(function (e) {
        e.preventDefault();

        var objData = [];
        $("#listViewDimEvaluacionPve li").each(function (index) {
            objData.push({
                XID_DIM_EVALUACION_PVE: $(this).data("id"),
                NRO_DIMENSION: (index + 1)
            });
        });

        $.ajax({
            type: "POST",
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            url: "/PveDimEvaluacion/AjaxOrderDimEvaluacionPve",
            data: JSON.stringify(objData),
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