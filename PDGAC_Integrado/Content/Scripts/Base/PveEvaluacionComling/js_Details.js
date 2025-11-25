$(function () {
    $("#frmSearchRptExamenTeoricoPve").submit(function (e) {
        e.preventDefault();
        buildPartialRptExamenTeoricoPve();
    });
});

function buildPartialRptExamenTeoricoPve() {
    $("#partialRptExamenTeoricoPve").html("");

    var objData = {
        XID_EXAMEN_TEORICO_PVE: $("#XID_EXAMEN_TEORICO_PVE").val(),
        RESPUESTA: $("input[name=RESPUESTA]:checked").val()
    };

    $.ajax({
        type: "POST",
        dataType: "json",
        url: "/PveExamenTeorico/RptExamenTeoricoPve",
        data: objData,
        beforeSend: function () {
            bloquoteObject();
        },
        success: function (data) {
            if (!data.Rpta) {
                showErrorModelState("frmSearchRptExamenTeoricoPve", data.Errors);
            } else {
                removeErrorModelState("frmSearchRptExamenTeoricoPve");
                ViewReport("partialRptExamenTeoricoPve", data.Message);
            }
            desbloqObject();
        }
    });
}
