$(document).ready(function () {
    var maxLength1 = 350;
    $('#DESC_ADJUNTO_ESP').keyup(function () {
        var length = $(this).val().length;
        var length = maxLength1 - length;
        $('#chars1').text(length + ' caracteres restantes');
    });

    var maxLength2 = 350;
    $('#DESC_ADJUNTO_ENG').keyup(function () {
        var length = $(this).val().length;
        var length = maxLength2 - length;
        $('#chars2').text(length + ' caracteres restantes');
    });

});

function validDatosTipoAdjunto() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($("#DESC_ADJUNTO_ESP").val().trim() == "") {
        flg = false;
        objData.push({ "DESC_ADJUNTO_ESP": [{ ErrorMessage: "Debe ingresar la descripción en español" }] })
    }
    if ($("#DESC_ADJUNTO_ENG").val().trim() == "") {
        flg = false;
        objData.push({ "DESC_ADJUNTO_ENG": [{ ErrorMessage: "Debe ingresar la descripción en ingles" }] })
    }
    if (flg) {
        $("#divErrorTipoAdjunto").hide();
    }
    else {
        $("#divErrorTipoAdjunto").html('<strong>No se puede grabar</strong><ul id="ulListaErrorTipoAdjunto"></ul>');
        errorAddJS("divErrorTipoAdjunto", "ulListaErrorTipoAdjunto", objData)
    }

    return flg;
}

$("#btnRegistrarTipoAdjunto").bind("click", function () {

    if (validDatosTipoAdjunto()) {

        var T_MAE_TIPO_ADJUNTO_AUT = {
            DESC_ADJUNTO_ESP: $("#DESC_ADJUNTO_ESP").val().trim(),
            DESC_ADJUNTO_ENG: $("#DESC_ADJUNTO_ENG").val().trim(),
            XID_TIPO_ADJUNTO_AUT: $("#XID_TIPO_ADJUNTO_AUT").val().trim()

        }

        $.ajax({
            datatype: 'json',
            contentType: "application/json",
            url: '/TipodocRemitir/SaveTipoAdjunto',
            type: 'POST',
            data: JSON.stringify({ objTipoAdjunto: T_MAE_TIPO_ADJUNTO_AUT }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {

                console.log(data);
                if (!data.rpta) {
                    errorAddModelo("divErrorTipoAdjunto", "divErrorTipoAdjunto", data.errores);
                } else {

                    $("#contenedor").modal('hide');
                    cargarGridTipoAdjunto();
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