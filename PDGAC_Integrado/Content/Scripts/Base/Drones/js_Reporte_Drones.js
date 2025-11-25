$(document).ready(function () {

    $("#btnReporteCargos").submit(function (e) {
        e.preventDefault();
        fn_GenerarReporte();
    });
    
});

function fn_GenerarReporte() {
    if (validaReporte()) {
        var numero_documento = $("#NUMERO_DOCUMENTO").val();

        $.ajax({
            datatype: 'json',
            url: '/Drones/VerReporteCargos',
            type: 'POST',
            contentType: "application/json",
            data: JSON.stringify({
                numero_documento: numero_documento
            }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                console.log(data);

                if (!data.rpta) {
                } else {
                    ViewReport("ReporteCargos", data.beReporte);
                }

                desbloqObject();
            }
        }).fail(function (jqxhr, textStatus, error) {
            var err = textStatus + ', ' + error;
            desbloqObject();
        });

    }

}

function validaReporte() {

    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($("#NUMERO_DOCUMENTO").val().trim() == "") {
        flg = false;
        objData.push({ "NUMERO_DOCUMENTO": [{ ErrorMessage: "Debe ingresar el número de documento" }] })
    }

    if (flg) {
        $("#divError").hide();
    }
    else {
        $("#divError").html('<strong>No se puede grabar</strong><ul id="ulListaError"></ul>');
        errorAddJS("divError", "ulListaError", objData)
    }

    return flg;

}
