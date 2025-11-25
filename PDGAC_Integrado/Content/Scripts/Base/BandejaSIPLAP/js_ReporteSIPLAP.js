$(function () {
    $('[data-toggle="tooltip"]').tooltip();

    $("#XID_ANO").css("width", "100%").kendoDropDownList();
    $("#XID_MES").css("width", "100%").kendoDropDownList();

    $("#frmSearchReporteSIPLAP").submit(function (e) {
        e.preventDefault();
        downloadReporteSIPLAP();
    });

    $("#frmSearchReporteSIPLAP").on("reset", function (e) {
        e.preventDefault();
        $("#XID_ANO").data("kendoDropDownList").value("");
        $("#XID_MES").data("kendoDropDownList").value("");
    });
});

function downloadReporteSIPLAP() {
    var objData = {
        XID_ANO: $("#XID_ANO").val(),
        XID_MES: $("#XID_MES").val()
    }; 

    if (objData.XID_ANO === "" || objData.XID_MES === "") {
        bootbox.alert('<i class="fa fa-exclamation"></i><p class="lead">Todos los campos son obligatorios.</p>');
        return;
    }

    var url = "/BandejaSIPLAP/DownloadHoraSIPLAP?XID_ANO=" + objData.XID_ANO + "&XID_MES=" + objData.XID_MES;

    bloquoteObject();

    $.fileDownload(url, {
        httpMethod: "GET",
        successCallback: function (url) {
            desbloqObject();
        },
        failCallback: function (responseHtml, url) {
            desbloqObject();
        }
    });
    return false;
}