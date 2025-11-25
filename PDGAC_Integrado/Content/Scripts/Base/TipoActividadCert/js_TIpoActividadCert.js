$(document).ready(function () {
    //if ($("#DESCRIPCION").val().length == 0) {
    //    $("#DESCRIPCION").focus();
    //}
});

function validDatosTipoActvidad() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($("#DESC_TIPO_ACTIVIDAD").val().trim() == "") {
        flg = false;
        objData.push({ "DESC_TIPO_ACTIVIDAD": [{ ErrorMessage: "Debe ingresar la descripción" }] })
    }
    if (flg) {
        $("#divErrorTipoActividad").hide();
    }
    else {
        $("#divErrorTipoActividad").html('<strong>No se puede grabar</strong><ul id="ulListaErrorTipoActividad"></ul>');
        errorAddJS("divErrorTipoActividad", "ulListaErrorTipoActividad", objData)
    }

    return flg;
}


$("#btnRegistrarTipoActividad").bind("click", function () {


    if (validDatosTipoActvidad()) {


        var T_MAE_TIPO_ACTIVIDAD_CERTIFICA = {
            ID_TIPO_ACTIVIDAD_CERTIFICA: 0,
            DESC_TIPO_ACTIVIDAD: $("#DESC_TIPO_ACTIVIDAD").val().trim(),
            FLG_ESTADO: $('#FLG_ESTADO').is(':checked') == true ? true : false,
            ID_USUARIO_REG: null,
            FEC_REG: null,
            XID_TIPO_ACTIVIDAD_CERTIFICA: $("#XID_TIPO_ACTIVIDAD_CERTIFICA").val().trim()

        }

        $.ajax({
            datatype: 'json',
            contentType: "application/json",
            url: '/TipoActividadCert/SaveTipoActividad',
            type: 'POST',
            data: JSON.stringify({ o_MAE_TIPO_ACTIVIDAD_CERTIFICA: T_MAE_TIPO_ACTIVIDAD_CERTIFICA }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {

                console.log(data);
                if (!data.rpta) {
                    errorAddModelo("divErrorTipoActividad", "ulListaErrorTipoActividad", data.errores);
                } else {

                    $("#contenedor").modal('hide');
                    cargarGridTipoActividad();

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