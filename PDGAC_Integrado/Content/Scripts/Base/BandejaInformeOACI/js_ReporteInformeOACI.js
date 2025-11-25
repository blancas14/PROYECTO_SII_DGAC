$(function () {
    $FRMREPORTEINFORMEOACI = $("#frmReporteInformeOACI");

    $("#XID_ANO", $FRMREPORTEINFORMEOACI).css("width", "100%").kendoDropDownList();

    $("#frmReporteInformeOACI").submit(function (e) {
        e.preventDefault();

        var objData = {
            XID_ANO: $("#XID_ANO", this).val(),
            DESC_ANIO: $("#XID_ANO", this).find("option:selected").text()
        };

        bloquoteObject();

        $.fileDownload("/BandejaInformeOACI/DownloadReporteInformeOACI", {
            httpMethod: "POST",
            data: objData,
            successCallback: function (url) {
                $("#contenedor").modal("hide");
                desbloqObject();
            },
            failCallback: function (responseHtml, url) {
                desbloqObject();
            }
        });

        return false;
    });
});