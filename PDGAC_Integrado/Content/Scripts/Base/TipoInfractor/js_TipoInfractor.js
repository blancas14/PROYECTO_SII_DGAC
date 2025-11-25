$(document).ready(function () {

});

function validDatosTipoInfractor() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($("#DESCRIPCION").val().trim() == "") {
        flg = false;
        objData.push({ "DESCRIPCION": [{ ErrorMessage: "Debe ingresar la descripción" }] })
    }
    if (flg) {
        $("#divErrorColorOjo").hide();
    }
    else {
        $("#divErrorTipoInfractor").html('<strong>No se puede grabar</strong><ul id="ulListaErrorTipoInfractor"></ul>');
        errorAddJS("divErrorTipoInfractor", "ulListaErrorTipoInfractor", objData)
    }

    return flg;
}


$("#btnRegistrarTipoinfractor").bind("click", function () {


    if (validDatosTipoInfractor()) {


        var T_MAE_TIPO_INFRACTOR = {
            ID_TIPO_INFRACTOR: 0,
            DESCRIPCION: $("#DESCRIPCION").val().trim(),
            FLG_ESTADO: $('#FLG_ESTADO').is(':checked') == true ? true : false,
            ID_USUARIO_REG: null,
            FEC_REG: null,
            ID_USUARIO_ACT: null,
            FEC_ACT: null,
            XID_TIPO_INFRACTOR: $("#XID_TIPO_INFRACTOR").val().trim()

        }

        console.log(T_MAE_TIPO_INFRACTOR);

        $.ajax({
            datatype: 'json',
            contentType: "application/json",
            url: '/TipoInfractor/SaveTipoInfractor',
            type: 'POST',
            data: JSON.stringify({ oTipoInfractor: T_MAE_TIPO_INFRACTOR }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {

                console.log(data);
                if (!data.rpta) {
                    errorAddModelo("divErrodivErrorTipoInfractorrColorOjo", "ulListaErrorTipoInfractor", data.errores);
                } else {

                    $("#contenedor").modal('hide');
                    cargarGridTipoInfractor();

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