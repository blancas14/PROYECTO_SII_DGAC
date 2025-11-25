$(function () {
    $('[data-toggle="tooltip"]').tooltip();

    $("#XID_ANO").css("width", "100%").kendoComboBox({
        filter: "contains",
        dataTextField: "DESCRIPCION",
        dataValueField: "XID_ANO",
        change: function (e) {
            (this.select() == -1) && this.value("");
        }
    });

    $("#XID_MES").css("width", "100%").kendoComboBox({
        filter: "contains",
        dataTextField: "DESCRIPCION",
        dataValueField: "XID_MES",
        change: function (e) {
            (this.select() == -1) && this.value("");
        }
    });

    $("#frmSearchRptEstadisticaAnual").submit(function (e) {
        e.preventDefault();
        buildPartialRptEstadisticaAnual();
    });

    $("#frmSearchRptEstadisticaAnual").on("reset", function (e) {
        e.preventDefault();
        $("#XID_ANO").data("kendoComboBox").value("");
        $("#XID_MES").data("kendoComboBox").value("");
        $("#partialRptEstadisticaAnual").html("");
    });
});

function buildPartialRptEstadisticaAnual() {
    $("#partialRptEstadisticaAnual").html("");

    var objData = {
        XID_ANO: $("#XID_ANO").val(),
        XID_MES: $("#XID_MES").val()
    };

    $.ajax({
        type: "POST",
        dataType: "json",
        url: "/PveReporteExamTeorico/RptEstadisticaAnual",
        data: objData,
        beforeSend: function () {
            bloquoteObject();
        },
        success: function (data) {
            if (!data.Rpta) {
                showErrorModelState("frmSearchRptEstadisticaAnual", data.Errors);
            } else {
                removeErrorModelState("frmSearchRptEstadisticaAnual");
                ViewReport("partialRptEstadisticaAnual", data.Message);
            }
            desbloqObject();
        }
    });
}
