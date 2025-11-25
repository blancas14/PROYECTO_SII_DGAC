$(document).ready(function () {

    var maxLength = 250;
    $('#OBSERVACION').keyup(function () {
        var length = $(this).val().length;
        var length = maxLength - length;
        $('#charsObsPVN').text(length + ' caracteres restantes');
    });

});

function validDatos() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($("#OBSERVACION").val().trim() == "") {
        flg = false;
        objData.push({ "OBSERVACION": [{ ErrorMessage: "Debe ingresar una Observación" }] })
    }
    if (flg) {
        $("#divErrorDeriva").hide();
    }
    else {
        $("#divErrorDeriva").html('<strong>No se puede derivar</strong><ul id="ulListaErrorDeriva"></ul>');
        errorAddJS("divErrorDeriva", "ulListaErrorDeriva", objData)
    }

    return flg;
}

$("#btnSendDerivacion").bind("click", function () {

    if (validDatos()) {

        bootbox.confirm("¿Estas seguro de realizar la derivación: ?", function (result) {
            if (result) {

                var T_GENM_DERIVACION_PERMISO_AUT = {
                    ID_DERIVACION_PERMISO_AUT: 0,
                    OBSERVACION: $("#OBSERVACION").val().trim(),
                    ID_USUARIO_REG: null,
                    FEC_REG: null,
                    ID_USUARIO_ACT: null,
                    FEC_ACT: null,
                    XID_PERMISO_VUELO: $("#XID_PERMISO_VUELO").val().trim()

                }

                console.log(T_GENM_DERIVACION_PERMISO_AUT);

                $.ajax({
                    datatype: 'json',
                    contentType: "application/json",
                    url: '/TramitePVI/SaveDerivacionJefePVN',
                    type: 'POST',
                    data: JSON.stringify({ objDerivacion: T_GENM_DERIVACION_PERMISO_AUT }),
                    beforeSend: function () {
                        bloquoteObject();
                    },
                    success: function (data) {

                        console.log(data);
                        if (!data.rpta) {
                            errorAddModelo("divErrorDeriva", "ulListaErrorDeriva", data.errores);
                        } else {
                            $("#contenedor").modal('hide');
                            $(location).attr("href", data.url);
                        }

                        desbloqObject();

                    }
                }).fail(function (jqxhr, textStatus, error) {
                    var err = textStatus + ', ' + error;
                    console.log("Request Failed: " + err);
                    desbloqObject();
                });



            }
        });


    }



});