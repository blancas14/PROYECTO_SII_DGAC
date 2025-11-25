$(function () {
    $('[data-toggle="tooltip"]').tooltip();

    $("#XID_CATEGORIA_PVE").css("width", "100%").kendoComboBox({
        filter: "contains",
        dataTextField: "DESCRIPCION",
        dataValueField: "XID_CATEGORIA_PVE",
        change: function (e) {
            (this.select() == -1) && this.value("");
        }
    });

    $("#frmSearchRptPreguntaYopcionesPorCategoria").submit(function (e) {
        e.preventDefault();
        buildPartialRptPreguntaYopcionesPorCategoria();
    });

    $("#frmSearchRptPreguntaYopcionesPorCategoria").on("reset", function (e) {
        e.preventDefault();
        $("#XID_CATEGORIA_PVE").data("kendoComboBox").value("");
        $("#FLG_RPT_CON_RESPUESTA").prop("checked", true);
        $("#partialRptPreguntaYopcionesPorCategoria").html("");
    });
});

function buildPartialRptPreguntaYopcionesPorCategoria() {
    $("#partialRptPreguntaYopcionesPorCategoria").html("");

    var objData = {
        XID_CATEGORIA_PVE: $("#XID_CATEGORIA_PVE").val(),
        FLG_RPT_CON_RESPUESTA: $("input[name=FLG_RPT_CON_RESPUESTA]:checked").val()
    };

    $.ajax({
        type: "POST",
        dataType: "json",
        url: "/PveReporteExamTeorico/RptPreguntaYopcionesPorCategoria",
        data: objData,
        beforeSend: function () {
            bloquoteObject();
        },
        success: function (data) {
            if (!data.Rpta) {
                showErrorModelState("frmSearchRptPreguntaYopcionesPorCategoria", data.Errors);
            } else {
                removeErrorModelState("frmSearchRptPreguntaYopcionesPorCategoria");
                ViewReport("partialRptPreguntaYopcionesPorCategoria", data.Message);
            }
            desbloqObject();
        }
    });
}
