$(document).ready(function () {
    //if ($("#DESCRIPCION").val().length == 0) {
    //    $("#DESCRIPCION").focus();
    //}
});

function validDatosLugarTramo() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($("#DESCRIPCION").val().trim() == "") {
        flg = false;
        objData.push({ "DESCRIPCION": [{ ErrorMessage: "Debe ingresar la descripción" }] })
    }
    if (flg) {
        $("#divErrorLugarTramo").hide();
    }
    else {
        $("#divErrorLugarTramo").html('<strong>No se puede grabar</strong><ul id="ulListaErrorLugarTramo"></ul>');
        errorAddJS("divErrorLugarTramo", "ulListaErrorLugarTramo", objData)
    }

    return flg;
}


$("#btnRegistrarLugarTramo").bind("click", function () {


    if (validDatosLugarTramo()) {


        var T_MAE_LUGAR_TRAMO = {
            ID_LUGAR_TRAMO: 0,
            DESCRIPCION: $("#DESCRIPCION").val().trim(),
            FLG_ESTADO: $('#FLG_ESTADO').is(':checked') == true ? true : false,
            ID_USUARIO_REG: null,
            FEC_REG: null,
            ID_USUARIO_ACT: null,
            FEC_ACT: null,
            XLUGARTRAMO: $("#XLUGARTRAMO").val().trim()

        }

        console.log(T_MAE_LUGAR_TRAMO);

        $.ajax({
            datatype: 'json',
            contentType: "application/json",
            url: '/LugarTramo/SaveLugarTramo',
            type: 'POST',
            data: JSON.stringify({ objLugarTramo: T_MAE_LUGAR_TRAMO }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {

                console.log(data);
                if (!data.rpta) {
                    errorAddModelo("divErrorLugarTramo", "ulListaErrorLugarTramo", data.errores);
                } else {

                    $("#contenedor").modal('hide');
                    cargarGridLugarTramo($("#descripcion").val());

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