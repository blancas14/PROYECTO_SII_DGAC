$(document).ready(function () {


});

function validDatosDiscoLimitantePA() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($("#DESCRIPCION_DETALLE").val().trim() == "") {
        flg = false;
        objData.push({ "DESCRIPCION_DETALLE": [{ ErrorMessage: "Debe ingresar la descripción" }] })
    }
    if ($("#DESCRIPCION").val().trim() == "") {
        flg = false;
        objData.push({ "DESCRIPCION": [{ ErrorMessage: "Debe ingresar la sigla" }] })
    }
    if (flg) {
        $("#divErrorDiscoLimitantePA").hide();
    }
    else {
        $("#divErrorDiscoLimitantePA").html('<strong>No se puede grabar</strong><ul id="ulListaErrorDiscoLimitantePA"></ul>');
        errorAddJS("divErrorDiscoLimitantePA", "ulListaErrorDiscoLimitantePA", objData)
    }

    return flg;
}


$("#btnRegistrarDiscoLimitantePA").bind("click", function () {


    if (validDatosDiscoLimitantePA()) {


        var T_MAE_IDENT_DISCO_LIMITANTE_PA = {
            ID_IDENT_DISCO_LIMITANTE_PA: 0,
            DESCRIPCION: $("#DESCRIPCION").val().trim(),
            DESCRIPCION_DETALLE: $("#DESCRIPCION_DETALLE").val().trim(),
            FLG_ESTADO: $('#FLG_ESTADO').is(':checked') == true ? true : false,
            ID_USUARIO_REG: null,
            FEC_REG: null,
            ID_USUARIO_ACT: null,
            FEC_ACT: null,
            XIDENT_DISCO_LIMITANTE_PA: $("#XIDENT_DISCO_LIMITANTE_PA").val().trim()
        }

        console.log(T_MAE_IDENT_DISCO_LIMITANTE_PA);

        $.ajax({
            datatype: 'json',
            contentType: "application/json",
            url: '/IdentificadorDiscoLimitantePA/SaveIdentDiscoLimitantePA',
            type: 'POST',
            data: JSON.stringify({ objIdentDiscoLimitantePA: T_MAE_IDENT_DISCO_LIMITANTE_PA }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {

                console.log(data);
                if (!data.rpta) {
                    errorAddModelo("divErrorDiscoLimitantePA", "ulListaErrorDiscoLimitantePA", data.errores);
                } else {

                    $("#contenedor").modal('hide');
                    cargarGridDiscoLimitantePA();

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