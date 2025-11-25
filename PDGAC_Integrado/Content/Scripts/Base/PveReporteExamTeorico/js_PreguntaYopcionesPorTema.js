$(function () {
    $('[data-toggle="tooltip"]').tooltip();

    $("#XID_TEMA_PVE").css("width", "100%").kendoComboBox({
        filter: "contains",
        dataTextField: "DESCRIPCION",
        dataValueField: "XID_TEMA_PVE",
        change: function (e) {
            (this.select() == -1) && this.value("");
        }
    });

    $("#frmSearchRptPreguntaYopcionesPorTema").submit(function (e) {
        e.preventDefault();
        buildPartialRptPreguntaYopcionesPorTema();
    });

    $("#frmSearchRptPreguntaYopcionesPorTema").on("reset", function (e) {
        e.preventDefault();
        $("#XID_TEMA_PVE").data("kendoComboBox").value("");
        $("#FLG_RPT_CON_RESPUESTA").prop("checked", true);
        $("#partialRptPreguntaYopcionesPorTema").html("");
    });
});

function buildPartialRptPreguntaYopcionesPorTema() {
    $("#partialRptPreguntaYopcionesPorTema").html("");

    var objData = {
        XID_TEMA_PVE: $("#XID_TEMA_PVE").val(),
        FLG_RPT_CON_RESPUESTA: $("input[name=FLG_RPT_CON_RESPUESTA]:checked").val()
    };

    $.ajax({
        type: "POST",
        dataType: "json",
        url: "/PveReporteExamTeorico/RptPreguntaYopcionesPorTema",
        data: objData,
        beforeSend: function () {
            bloquoteObject();
        },
        success: function (data) {
            if (!data.Rpta) {
                showErrorModelState("frmSearchRptPreguntaYopcionesPorTema", data.Errors);
            } else {
                removeErrorModelState("frmSearchRptPreguntaYopcionesPorTema");
                ViewReport("partialRptPreguntaYopcionesPorTema", data.Message);
            }
            desbloqObject();
        }
    });
}
