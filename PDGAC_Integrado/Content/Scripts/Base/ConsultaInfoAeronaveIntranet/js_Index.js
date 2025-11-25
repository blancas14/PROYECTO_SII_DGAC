$(document).ready(function () {

    $("#ConsultaAeronave").bind("click", function () {
        if (validaReporteConsulta()) {

            var Str_Matricula = $("#txt_Matricula").val();

            $.ajax({
                datatype: 'json',
                url: '/ConsultaInfoAeronaveIntranet/MostrarReporte',
                type: 'POST',
                contentType: "application/json",
                data: JSON.stringify({
                    Str_Matricula: Str_Matricula
                }),
                beforeSend: function () {
                    bloquoteObject();
                },
                success: function (data) {
                    //console.log(data);
                    $("#div_Informacion").html(data.resultado);

                    desbloqObject();
                }

            }).fail(function (jqxhr, textStatus, error) {
                var err = textStatus + ', ' + error;
                desbloqObject();
            });

        }

    });

});



function validaReporteConsulta() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($("#txt_Matricula").val().trim() == "") {
        flg = false;
        objData.push({ "txt_Matricula": [{ ErrorMessage: "Debe ingresar una Matricula" }] })
    }

    if (flg) {
        $("#divErrorConsulta").hide();
    }
    else {
        $("#divErrorConsulta").html('<strong>No se puede grabar</strong><ul id="ulListaErrorConsulta"></ul>');
        errorAddJS("divErrorConsulta", "ulListaErrorConsulta", objData)
    }

    return flg;
}


