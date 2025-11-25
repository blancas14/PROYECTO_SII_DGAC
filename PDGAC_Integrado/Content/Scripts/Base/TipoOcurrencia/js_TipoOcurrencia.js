$(document).ready(function () {
    //if ($("#DESCRIPCION").val().length == 0) {
    //    $("#DESCRIPCION").focus();
    //}
});

function validDatosTipoOcurrencia() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($("#DESCRIPCION").val().trim() == "") {
        flg = false;
        objData.push({ "DESCRIPCION": [{ ErrorMessage: "Debe ingresar la descripción" }] })
    }
    if (flg) {
        $("#divErrorTipoOcurrencia").hide();
    }
    else {
        $("#divErrorTipoOcurrencia").html('<strong>No se puede grabar</strong><ul id="ulListaErrorTipoOcurrencia"></ul>');
        errorAddJS("divErrorTipoOcurrencia", "ulListaErrorTipoOcurrencia", objData)
    }

    return flg;
}


$("#btnRegistrarTipoOcurrencia").bind("click", function () {


    if (validDatosTipoOcurrencia()) {


        var T_MAE_TIPO_OCURRENCIA_RAI = {
            ID_TIPO_OCURRENCIA_RAI: 0,
            DESCRIPCION: $("#DESCRIPCION").val().trim(),
            FLG_ESTADO: $('#FLG_ESTADO').is(':checked') == true ? true : false,
            ID_USUARIO_REG: null,
            FEC_REG: null,
            ID_USUARIO_ACT: null,
            FEC_ACT: null,
            XID_TIPO_OCURRENCIA_RAI: $("#XID_TIPO_OCURRENCIA_RAI").val().trim()

        }

        console.log(T_MAE_TIPO_OCURRENCIA_RAI);

        $.ajax({
            datatype: 'json',
            contentType: "application/json",
            url: '/TipoOcurrencia/SaveTipoOcurrencia',
            type: 'POST',
            data: JSON.stringify({ oTipoOcurrencia: T_MAE_TIPO_OCURRENCIA_RAI }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {

                console.log(data);
                if (!data.rpta) {
                    errorAddModelo("divErrorTipoOcurrencia", "ulListaErrorTipoOcurrencia", data.errores);
                } else {

                    $("#contenedor").modal('hide');
                    cargarGridTipoOcurrencia();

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