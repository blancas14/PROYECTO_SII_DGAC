$(function () {
    $('[data-toggle="tooltip"]').tooltip();

    buildPartialCriterioEvaluacionPve();

    $("#frmSearchCriterioEvaluacionPve").submit(function (e) {
        e.preventDefault();
        buildPartialCriterioEvaluacionPve();
    });

    $("#frmSearchCriterioEvaluacionPve").on("reset", function (e) {
        e.preventDefault();
        $("#DESCRIPCION").val("");
        $("#FLG_ESTADO_ACTIVO").prop("checked", true);
        buildPartialCriterioEvaluacionPve();
    });
});

function buildPartialCriterioEvaluacionPve() {
    $("#partialCriterioEvaluacionPve").html("");

    var objData = {
        DESCRIPCION: $("#DESCRIPCION").val(),
        FLG_ESTADO: $("input[name=FLG_ESTADO]:checked").val(),
    };

    $.ajax({
        type: "GET",
        dataType: "html",
        url: "/PveCriterioEvaluacion/PartialCriterioEvaluacionPve",
        data: objData,
        beforeSend: function () {
            bloquoteObject();
        },
        success: function (data) {
            $("#partialCriterioEvaluacionPve").html(data);
        },
        complete: function (xhr, status) {
            desbloqObject();
        }
    });
}
