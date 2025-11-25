$(function () {
    $('[data-toggle="tooltip"]').tooltip();

    $("#ID_TIPO_TRAMITE_LICENCIA").css("width", "100%").kendoDropDownList();

    var start = $("#XFECHA_ENTREGA_DESDE").css("width", "100%").kendoDatePicker({
        change: function () {
            var startDate = start.value();
            var endDate = end.value();
            if (startDate) {
                startDate = new Date(startDate);
                startDate.setDate(startDate.getDate());
                end.min(startDate);
            } else if (endDate) {
                start.max(new Date(endDate));
            } else {
                endDate = new Date();
                start.max(endDate);
                end.min(endDate);
            }
        }
    }).data("kendoDatePicker");

    var end = $("#XFECHA_ENTREGA_HASTA").css("width", "100%").kendoDatePicker({
        change: function () {
            var endDate = end.value();
            var startDate = start.value();
            if (endDate) {
                endDate = new Date(endDate);
                endDate.setDate(endDate.getDate());
                start.max(endDate);
            } else if (startDate) {
                end.min(new Date(startDate));
            } else {
                endDate = new Date();
                start.max(endDate);
                end.min(endDate);
            }
        }
    }).data("kendoDatePicker");

    start.max(end.value());
    end.min(start.value());

    $("#frmSearchRptTramiteLicencia").submit(function (e) {
        e.preventDefault();
        buildPartialRptTramiteLicencia();
    });

    $("#frmSearchRptTramiteLicencia").on("reset", function (e) {
        e.preventDefault();
        $("#ID_TIPO_TRAMITE_LICENCIA").data("kendoDropDownList").value("");
        $("#XFECHA_ENTREGA_DESDE").data("kendoDatePicker").value("");
        $("#XFECHA_ENTREGA_HASTA").data("kendoDatePicker").value("");
        $("#partialRptTramiteLicencia").html("");
    });
});

function buildPartialRptTramiteLicencia() {
    $("#partialRptTramiteLicencia").html("");

    var objData = {
        ID_TIPO_TRAMITE_LICENCIA: $("#ID_TIPO_TRAMITE_LICENCIA").intVal(),
        XFECHA_ENTREGA_DESDE: $("#XFECHA_ENTREGA_DESDE").val(),
        XFECHA_ENTREGA_HASTA: $("#XFECHA_ENTREGA_HASTA").val()
    };

    $.ajax({
        type: "POST",
        dataType: "json",
        url: "/ReporteTramiteLicencia/RptTramiteLicencia",
        data: objData,
        beforeSend: function () {
            bloquoteObject();
        },
        success: function (data) {
            if (!data.Rpta) {
                showErrorModelState("frmSearchRptTramiteLicencia", data.Errors);
            } else {
                removeErrorModelState("frmSearchRptTramiteLicencia");
                ViewReport("partialRptTramiteLicencia", data.Message);
            }
            desbloqObject();
        }
    });
}
