$(function () {
    $('[data-toggle="tooltip"]').tooltip();

    $("#frmSearchRptCertiOfiPersonalSeg").submit(function (e) {
        e.preventDefault();
        buildPartialRptCertiOfiPersonalSeg();
    });

    $("#frmSearchRptCertiOfiPersonalSeg").on("reset", function (e) {
        e.preventDefault();
        $("#FLG_VIGENTE").prop("checked", true);
        $("#partialRptCertiOfiPersonalSeg").html("");
        removeErrorModelState("frmSearchRptCertiOfiPersonalSeg");
    });
});

function buildPartialRptCertiOfiPersonalSeg() {
    $("#partialRptCertiOfiPersonalSeg").html("");

    var objData = {
        FLG_VIGENTE: $("input[name=FLG_VIGENTE]:checked").val(),
    };

    $.ajax({
        type: "POST",
        dataType: "json",
        url: "/CertiOfiReporte/RptCertiOfiPersonalSeg",
        data: objData,
        beforeSend: function () {
            bloquoteObject();
        },
        success: function (data) {
            if (!data.Rpta) {
                showErrorModelState("frmSearchRptCertiOfiPersonalSeg", data.Errors);
            } else {
                removeErrorModelState("frmSearchRptCertiOfiPersonalSeg");
                ViewReport("partialRptCertiOfiPersonalSeg", data.Message);
            }
            desbloqObject();
        }
    });
}
