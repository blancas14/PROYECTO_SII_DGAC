$(document).ready(function () {

});

function validDatosTipodocTramite() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($("#DESCRIPCION").val().trim() == "") {
        flg = false;
        objData.push({ "DESCRIPCION": [{ ErrorMessage: "Debe ingresar la descripción" }] })
    }
    if (flg) {
        $("#divErrorTipodocTramite").hide();
    }
    else {
        $("#divErrorTipodocTramite").html('<strong>No se puede grabar</strong><ul id="ulListaErrorTipodocTramite"></ul>');
        errorAddJS("divErrorTipodocTramite", "ulListaErrorTipodocTramite", objData)
    }

    return flg;
}


$("#btnRegistrarTipodocTramite").bind("click", function () {


    if (validDatosTipodocTramite()) {


        var T_MAE_TIPO_DOC_TRAMITE = {
            ID_TIPO_DOC_TRAMITE: 0,
            DESCRIPCION: $("#DESCRIPCION").val().trim(),
            FLG_ESTADO: $('#FLG_ESTADO').is(':checked') == true ? true : false,
            ID_USUARIO_REG: null,
            FEC_REG: null,
            ID_USUARIO_ACT: null,
            FEC_ACT: null,
            XID_TIPO_DOC_TRAMITE: $("#XID_TIPO_DOC_TRAMITE").val().trim()

        }

        console.log(T_MAE_TIPO_DOC_TRAMITE);

        $.ajax({
            datatype: 'json',
            contentType: "application/json",
            url: '/TipodocTramite/SaveTipodocTramite',
            type: 'POST',
            data: JSON.stringify({ objTipodocTramite: T_MAE_TIPO_DOC_TRAMITE }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {

                console.log(data);
                if (!data.rpta) {
                    errorAddModelo("divErrorTipodocTramite", "ulListaErrorTipodocTramite", data.errores);
                } else {

                    $("#contenedor").modal('hide');
                    cargarGridTipodocTramite();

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