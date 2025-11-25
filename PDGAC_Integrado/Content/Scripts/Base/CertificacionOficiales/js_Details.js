$(function () {
    $("#gridCertificacionOficiales .ui-linkdownload").click(function (e) {
        e.preventDefault();
        bloquoteObject();
        console.log($(this).data("url"))
        $.fileDownload($(this).data("url"), {
            httpMethod: "POST",
            data: {
                XID_PERSONA_JURIDICA: $("#XID_PERSONA_JURIDICA").val()
            },
            successCallback: function (url) {
                desbloqObject();
            },
            failCallback: function (responseHtml, url) {
                desbloqObject();
            }
        });
        return false;
    });

    $("#btnVerCertificacionOficiales").click(function (e) {
        e.preventDefault();

        var XID_CERTIFICACION_OFICIALES = $("#XID_CERTIFICACION_OFICIALES").val();
        
        modalAjaxReporte("/CertificacionOficiales/RptCertificacionOficiales", { XID_CERTIFICACION_OFICIALES: XID_CERTIFICACION_OFICIALES });
    });
});