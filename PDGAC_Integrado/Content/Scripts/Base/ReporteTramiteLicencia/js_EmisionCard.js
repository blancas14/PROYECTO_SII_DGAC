$(function () {
    $('[data-toggle="tooltip"]').tooltip();

    $("#XID_TIPO_LICENCIA").css("width", "100%").kendoComboBox({
        filter: "contains",
        dataTextField: "DESCRIPCION_ESPANOL",
        dataValueField: "XID_TIPO_LICENCIA",
        change: function (e) {
            (this.select() == -1) && this.value("");
        }
    });

    var start = $("#XFECHA_EMISION_DESDE").css("width", "100%").kendoDatePicker({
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

    var end = $("#XFECHA_EMISION_HASTA").css("width", "100%").kendoDatePicker({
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

    $("#frmSearchRptEmisionCard").submit(function (e) {
        e.preventDefault();
        buildPartialRptEmisionCard();
    });

    $("#frmSearchRptEmisionCard").on("reset", function (e) {
        e.preventDefault();
        $("#XID_TIPO_LICENCIA").data("kendoDropDownList").value("");
        $("#XFECHA_EMISION_DESDE").data("kendoDatePicker").value("");
        $("#XFECHA_EMISION_HASTA").data("kendoDatePicker").value("");
        $("#partialRptEmisionCard").html("");
    });
});

function buildPartialRptEmisionCard() {
    $("#partialRptEmisionCard").html("");

    var objData = {
        XID_TIPO_LICENCIA: $("#XID_TIPO_LICENCIA").val(),
        XFECHA_EMISION_DESDE: $("#XFECHA_EMISION_DESDE").val(),
        XFECHA_EMISION_HASTA: $("#XFECHA_EMISION_HASTA").val()
    };

    $.ajax({
        type: "POST",
        dataType: "json",
        url: "/ReporteTramiteLicencia/RptEmisionCard",
        data: objData,
        beforeSend: function () {
            bloquoteObject();
        },
        success: function (data) {
            if (!data.Rpta) {
                showErrorModelState("frmSearchRptEmisionCard", data.Errors);
            } else {
                removeErrorModelState("frmSearchRptEmisionCard");
                ViewReport("partialRptEmisionCard", data.Message);
            }
            desbloqObject();
        }
    });
}
