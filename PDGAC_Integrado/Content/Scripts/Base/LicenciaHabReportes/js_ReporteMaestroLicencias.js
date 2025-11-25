$(function () {
    $("#frmSearchRptMaestroLicencias").submit(function (e) {
        e.preventDefault();
        buildPartialRptMaestroLicencias();
    });

    $("#frmSearchRptMaestroLicenciasVinculoLaboral").submit(function (e) {
        e.preventDefault();
        buildPartialRptMaestroLicenciasVinculoLaboral();
    });
});

function buildPartialRptMaestroLicencias() {
    $("#partialRptMaestroLicencias").html("");

    var objData = {
        XTIPO_REPORTE_MAESTRO: $("input[name='XTIPO_REPORTE_MAESTRO_1']:checked").val()
    };

    $.ajax({
        type: "GET",
        dataType: "json",
        url: "/LicenciaHabReportes/rptMaestroLicencias",
        data: objData,
        beforeSend: function () {
            bloquoteObject();
        },
        success: function (data) {
            ViewReport("partialRptMaestroLicencias", data.Message);
            desbloqObject();
        },
        error: function (data) {
            desbloqObject();
        }
    });
}

function buildPartialRptMaestroLicenciasVinculoLaboral() {
    $("#partialRptMaestroLicencias").html("");

    var url = "/LicenciaHabReportes/DownloadRptMaestroLicencias";

    var objData = {
        XTIPO_REPORTE_MAESTRO: $("input[name='XTIPO_REPORTE_MAESTRO_2']:checked").val()
    };

    $.fileDownload(url, {
        httpMethod: "GET",
        data: objData,
        prepareCallback: function () {
            $.blockUI({ message: '<p class="lead m-3">La descarga está en progreso. Esto podría tardar un momento, por favor espere...</p>' });
        },
        successCallback: function () {
            $.unblockUI();
        },
        failCallback: function (responseHtml) {
            console.log(responseHtml);
            $.unblockUI();
        }
    });

    return false;
}