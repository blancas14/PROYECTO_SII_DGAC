$(function () {
    $("#listViewCriterioEvaluacionPve").kendoSortable({
        disabled: ".disabled",
        placeholder: function (element) {
            return element.clone().addClass("k-state-hover").css("opacity", 0.65);
        }
    });

    $("#frmSaveCriterioEvaluacionPve").submit(function (e) {
        e.preventDefault();

        var objData = [];
        $("#listViewCriterioEvaluacionPve li").each(function (index) {
            objData.push({
                XID_CRITERIO_EVALUACION_PVE: $(this).data("id"),
                NRO_CRITERIO: (index + 1)
            });
        });

        $.ajax({
            type: "POST",
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            url: "/PveCriterioEvaluacion/AjaxOrderCriterioEvaluacionPve",
            data: JSON.stringify(objData),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                if (!data.Rpta) {
                    showErrorModelState("frmSaveCriterioEvaluacionPve", data.Errors);
                } else {
                    buildPartialCriterioEvaluacionPve();
                    $("#contenedor").modal("hide");
                }
                desbloqObject();
            }
        });
    });
});