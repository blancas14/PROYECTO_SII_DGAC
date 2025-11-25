$(function () {
    $('[data-toggle="tooltip"]').tooltip();

    $("#XID_PERSONA_JURIDICA").css("width", "100%").kendoComboBox({
        filter: "contains",
        dataTextField: "RAZON_SOCIAL",
        dataValueField: "XID_PERSONA_JURIDICA",
        change: function (e) {
            (this.select() == -1) && this.value("");
        }
    });

    $("#frmSearchRptCertiOfiPersonalSeg").submit(function (e) {
        e.preventDefault();
        buildPartialRptCertiOfiPersonalSeg();
    });

    $("#frmSearchRptCertiOfiPersonalSeg").on("reset", function (e) {
        e.preventDefault();
        $("#XID_PERSONA_JURIDICA").val();
        $("#FLG_VIGENTE").prop("checked", true);
        $("#partialRptCertiOfiPersonalSeg").html("");
        removeErrorModelState("frmSearchRptCertiOfiPersonalSeg");
    });
});

function buildPartialRptCertiOfiPersonalSeg() {
    $("#partialRptCertiOfiPersonalSeg").html("");

    var objData = {
        XID_PERSONA_JURIDICA: $("#XID_PERSONA_JURIDICA").val(),
        FLG_VIGENTE: $("input[name=FLG_VIGENTE]:checked").val(),
    };

    $.ajax({
        type: "POST",
        dataType: "json",
        url: "/CertiOfiReporteAdmin/RptCertiOfiPersonalSeg",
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
