$(function () {
    $('[data-toggle="tooltip"]').tooltip();

    $("#XID_PERSONA_JURIDICA").css("width", "100%").kendoComboBox({
        filter: "contains",
        dataTextField: "DESCRIPCION",
        dataValueField: "XID_PERSONA_JURIDICA",
        change: function (e) {
            (this.select() == -1) && this.value("");
        }
    });

    var start = $("#XFECHA_DESDE").css("width", "100%").kendoDatePicker({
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

    var end = $("#XFECHA_HASTA").css("width", "100%").kendoDatePicker({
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

    $("#frmSearchRptEscuela").submit(function (e) {
        e.preventDefault();
        buildPartialRptEscuelas();
    });

    $("#frmSearchRptEscuela").on("reset", function (e) {
        e.preventDefault();
        $("#XID_PERSONA_JURIDICA").data("kendoComboBox").value("");
        $("#XFECHA_DESDE").data("kendoDatePicker").value("");
        $("#XFECHA_HASTA").data("kendoDatePicker").value("");
        $("#ESTADO_TODOS").prop("checked", true);
        $("#partialRptEscuelas").html("");
    });
});

function buildPartialRptEscuelas() {
    $("#partialRptEscuelas").html("");

    var objData = {
        XID_PERSONA_JURIDICA: $("#XID_PERSONA_JURIDICA").val(),
        XFECHA_DESDE: $("#XFECHA_DESDE").val(),
        XFECHA_HASTA: $("#XFECHA_HASTA").val(),
        ESTADO: $("input[name=ESTADO]:checked").val()
    };

    $.ajax({
        type: "POST",
        dataType: "json",
        url: "/PveReporteExamTeorico/RptEscuelas",
        data: objData,
        beforeSend: function () {
            bloquoteObject();
        },
        success: function (data) {
            if (!data.Rpta) {
                showErrorModelState("frmSearchRptEscuela", data.Errors);
            } else {
                removeErrorModelState("frmSearchRptEscuela");
                ViewReport("partialRptEscuelas", data.Message);
            }
            desbloqObject();
        }
    });
}
