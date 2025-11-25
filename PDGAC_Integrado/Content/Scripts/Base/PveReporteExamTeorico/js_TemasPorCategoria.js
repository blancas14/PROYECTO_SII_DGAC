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

    $("#frmSearchRptTemasPorCategoria").submit(function (e) {
        e.preventDefault();
        buildPartialRptTemasPorCategoria();
    });

    $("#frmSearchRptTemasPorCategoria").on("reset", function (e) {
        e.preventDefault();
        $("#XID_CATEGORIA_PVE").data("kendoComboBox").value("");
        $("#ESTADO_TODOS").prop("checked", true);
        $("#partialRptTemasPorCategoria").html("");
    });
});

function buildPartialRptTemasPorCategoria() {
    $("#partialRptTemasPorCategoria").html("");

    var objData = {
        XID_CATEGORIA_PVE: $("#XID_CATEGORIA_PVE").val(),
        ESTADO: $("input[name=ESTADO]:checked").val()
    };

    $.ajax({
        type: "POST",
        dataType: "json",
        url: "/PveReporteExamTeorico/RptTemasPorCategoria",
        data: objData,
        beforeSend: function () {
            bloquoteObject();
        },
        success: function (data) {
            if (!data.Rpta) {
                showErrorModelState("frmSearchRptTemasPorCategoria", data.Errors);
            } else {
                removeErrorModelState("frmSearchRptTemasPorCategoria");
                ViewReport("partialRptTemasPorCategoria", data.Message);
            }
            desbloqObject();
        }
    });
}
