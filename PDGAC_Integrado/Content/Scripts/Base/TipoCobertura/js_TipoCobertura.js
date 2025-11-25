$(document).ready(function () {
    //if ($("#DESCRIPCION").val().length == 0) {
    //    $("#DESCRIPCION").focus();
    //}
});

function validDatosTipoCobertura() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($("#DESCRIPCION").val().trim() == "") {
        flg = false;
        objData.push({ "DESCRIPCION": [{ ErrorMessage: "Debe ingresar la descripción" }] })
    }
    if (flg) {
        $("#divErrorTipoCobertura").hide();
    }
    else {
        $("#divErrorTipoCobertura").html('<strong>No se puede grabar</strong><ul id="ulListaErrorTipoCobertura"></ul>');
        errorAddJS("divErrorTipoCobertura", "ulListaErrorTipoCobertura", objData)
    }

    return flg;
}


$("#btnRegistrarTipoCobertura").bind("click", function () {


    if (validDatosTipoCobertura()) {


        var T_MAE_TIPO_COBERTURA_SEGURO = {
            ID_TIPO_COBERTURA: 0,
            DESCRIPCION: $("#DESCRIPCION").val().trim(),
            FLG_ESTADO: $('#FLG_ESTADO').is(':checked') == true ? true : false,
            ID_USUARIO_REG: null,
            FEC_REG: null,
            ID_USUARIO_ACT: null,
            FEC_ACT: null,
            XTIPO_COBERTURA: $("#XTIPO_COBERTURA").val().trim()

        }

        console.log(T_MAE_TIPO_COBERTURA_SEGURO);

        $.ajax({
            datatype: 'json',
            contentType: "application/json",
            url: '/TipoCobertura/SaveTipoCobertura',
            type: 'POST',
            data: JSON.stringify({ oTipoCobertura: T_MAE_TIPO_COBERTURA_SEGURO }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {

                console.log(data);
                if (!data.rpta) {
                    errorAddModelo("divErrorTipoCobertura", "ulListaErrorTipoCobertura", data.errores);
                } else {

                    $("#contenedor").modal('hide');
                    cargarGridTipoCobertura();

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