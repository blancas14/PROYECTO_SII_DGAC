$(document).ready(function () {

    fnGenerarReporte1();
    fnGenerarReporte2();

});

function fnGenerarReporte2() {
    var _xidinfraccion = $("#XID_INFRACCION").val();

    $.ajax({
        datatype: 'json',
        url: '/BandejaInfraccion/VerReporteRutaInfractor',
        type: 'POST',
        contentType: "application/json",
        data: JSON.stringify({
            Id_Infraccion: _xidinfraccion
        }),
        beforeSend: function () {
            bloquoteObject();
            $("#ReporteRutaInfractor").html("<h4><strong>CARGANDO...</strong></h4>");
        },
        success: function (data) {
            $("#ReporteRutaInfractor").html("");
            if (!data.rpta) {
                $("#ulListaError").html(data.message);
                desbloqObject();
            } else {

                ViewReportPDF('ReporteRutaInfractor', data.beReporte);
                desbloqObject();
            }

            desbloqObject();
        }
    }).fail(function (jqxhr, textStatus, error) {
        var err = textStatus + ', ' + error;
        desbloqObject();
    });
}

function fnGenerarReporte1()
{
    var _xidinfraccion = $("#XID_INFRACCION").val();

    $.ajax({
        datatype: 'json',
        url: '/BandejaInfraccion/VerReporteInfractor',
        type: 'POST',
        contentType: "application/json",
        data: JSON.stringify({
            Id_Infraccion: _xidinfraccion
        }),
        beforeSend: function () {
            bloquoteObject();
            $("#ReporteInfractor").html("<h4><strong>CARGANDO...</strong></h4>");
        },
        success: function (data) {
            $("#ReporteInfractor").html("");
            if (!data.rpta) {
                $("#ulListaError").html(data.message);
                desbloqObject();
            } else {

                ViewReportPDF('ReporteInfractor', data.beReporte);
                desbloqObject();
            }

            desbloqObject();
        }
    }).fail(function (jqxhr, textStatus, error) {
        var err = textStatus + ', ' + error;
        desbloqObject();
    });


}