$(document).ready(function () {
    //if ($("#DESCRIPCION").val().length == 0) {
    //    $("#DESCRIPCION").focus();
    //}
});

function validDatosSuperficie() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($("#DESCRIPCION").val().trim() == "") {
        flg = false;
        objData.push({ "DESCRIPCION": [{ ErrorMessage: "Debe ingresar la descripción" }] })
    }
    if (flg) {
        $("#divErrorSuperficie").hide();
    }
    else {
        $("#divErrorSuperficie").html('<strong>No se puede grabar</strong><ul id="ulListaErrorSuperficie"></ul>');
        errorAddJS("divErrorSuperficie", "ulListaErrorSuperficie", objData)
    }

    return flg;
}


$("#btnRegistrarTipoSuperficie").bind("click", function () {


    if (validDatosSuperficie()) {

        var T_MAE_SUPERFICIE_AUT = {
            ID_SUPERFICIE_AUT: 0,
            DESCRIPCION: $("#DESCRIPCION").val().trim(),
            FLG_ESTADO: $('#FLG_ESTADO').is(':checked') == true ? true : false,
            ID_USUARIO_REG: null,
            FEC_REG: null,
            ID_USUARIO_ACT: null,
            FEC_ACT: null,
            XID_SUPERFICIE_AUT: $("#XID_SUPERFICIE_AUT").val().trim()
        }

        console.log(T_MAE_SUPERFICIE_AUT);

        $.ajax({
            datatype: 'json',
            contentType: "application/json",
            url: '/TipoSuperficieAut/SaveSuperficie',
            type: 'POST',
            data: JSON.stringify({ objSuperficie: T_MAE_SUPERFICIE_AUT }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {

                console.log(data);
                if (!data.rpta) {
                    errorAddModelo("divErrorSuperficie", "ulListaErrorSuperficie", data.errores);
                } else {

                    $("#contenedor").modal('hide');
                    cargarGridSuperficie();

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