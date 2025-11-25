$(function () {
    $('[data-toggle="tooltip"]').tooltip();

    $("#frmSearchRptAdministradores").submit(function (e) {
        e.preventDefault();
        buildPartialRptTemasPorCategoria();
    });

    $("#frmSearchRptAdministradores").on("reset", function (e) {
        e.preventDefault();
        $("#NOMBRE_COMPLETO").val("");
        $("#FLG_ESTADO_ACTIVO").prop("checked", true);
        $("#partialRptAdministradores").html("");
    });
});

function buildPartialRptTemasPorCategoria() {
    $("#partialRptAdministradores").html("");

    var objData = {
        NOMBRE_COMPLETO: $("#NOMBRE_COMPLETO").val(),
        FLG_ESTADO: $("input[name=FLG_ESTADO]:checked").val()
    };

    $.ajax({
        type: "POST",
        dataType: "json",
        url: "/PveReporteExamTeorico/RptAdministradores",
        data: objData,
        beforeSend: function () {
            bloquoteObject();
        },
        success: function (data) {
            if (!data.Rpta) {
                showErrorModelState("frmSearchRptAdministradores", data.Errors);
            } else {
                removeErrorModelState("frmSearchRptAdministradores");
                ViewReport("partialRptAdministradores", data.Message);
            }
            desbloqObject();
        }
    });
}
