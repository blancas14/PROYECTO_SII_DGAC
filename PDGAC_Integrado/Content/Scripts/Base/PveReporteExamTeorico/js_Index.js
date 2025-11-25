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

    $("#frmSearchRptConsultas2").submit(function (e) {
        e.preventDefault();
        buildPartialRptConsultas2();
    });

    $("#frmSearchRptConsultas2").on("reset", function (e) {
        e.preventDefault();
        $("#FLG_RPT_CONSULTAS_2_OP1").prop("checked", true);
        $("#XID_CATEGORIA_PVE").data("kendoComboBox").value("");
        $("#XFECHA_DESDE").data("kendoDatePicker").value("");
        $("#XFECHA_HASTA").data("kendoDatePicker").value("");
        $("#partialRptConsultas2").html("");
    });
});

function buildPartialRptConsultas2() {
    $("#partialRptConsultas2").html("");

    var objData = {
        FLG_RPT_CONSULTAS_2: $("input[name=FLG_RPT_CONSULTAS_2]:checked").val(),
        XID_CATEGORIA_PVE: $("#XID_CATEGORIA_PVE").val(),
        XFECHA_DESDE: $("#XFECHA_DESDE").val(),
        XFECHA_HASTA: $("#XFECHA_HASTA").val()
    };

    $.ajax({
        type: "POST",
        dataType: "json",
        url: "/PveReporteExamTeorico/RptConsultas2",
        data: objData,
        beforeSend: function () {
            bloquoteObject();
        },
        success: function (data) {
            if (!data.Rpta) {
                showErrorModelState("frmSearchRptConsultas2", data.Errors);
            } else {
                removeErrorModelState("frmSearchRptConsultas2");
                ViewReport("partialRptConsultas2", data.Message);
            }
            desbloqObject();
        }
    });
}
