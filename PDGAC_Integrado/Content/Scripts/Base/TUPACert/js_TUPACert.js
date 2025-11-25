$(document).ready(function () {
    //if ($("#DESCRIPCION").val().length == 0) {
    //    $("#DESCRIPCION").focus();
    //}
});

function validDatosTUPA() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($("#CODIGO").val().trim() == "") {
        flg = false;
        objData.push({ "CODIGO": [{ ErrorMessage: "Debe ingresar el código" }] })
    }
    if ($("#DESCRIPCION").val().trim() == "") {
        flg = false;
        objData.push({ "DESCRIPCION": [{ ErrorMessage: "Debe ingresar la descripción" }] })
    }
    if (flg) {
        $("#divErrorTUPA").hide();
    }
    else {
        $("#divErrorTUPA").html('<strong>No se puede grabar</strong><ul id="ulListaErrorTUPA"></ul>');
        errorAddJS("divErrorTUPA", "ulListaErrorTUPA", objData)
    }

    return flg;
}


$("#btnRegistrarTUPA").bind("click", function () {


    if (validDatosTUPA()) {


        var T_MAE_TUPA = {
            ID_TUPA: 0,
            CODIGO: $("#CODIGO").val().trim(),
            DESCRIPCION: $("#DESCRIPCION").val().trim(),
            DURACION_TRAMITE: $("#DURACION_TRAMITE").val().trim(),
            MODULO_CERTIF: true,
            FLG_ESTADO: $('#FLG_ESTADO').is(':checked') == true ? true : false,
            ID_USUARIO_REG: null,
            FEC_REG: null,
            XID_TUPA: $("#XID_TUPA").val().trim()

        }

        $.ajax({
            datatype: 'json',
            contentType: "application/json",
            url: '/TUPACert/SaveTUPA',
            type: 'POST',
            data: JSON.stringify({ o_MAE_TUPA: T_MAE_TUPA }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {

                console.log(data);
                if (!data.rpta) {
                    errorAddModelo("divErrorTUPA", "ulListaErrorTUPA", data.errores);
                } else {

                    $("#contenedor").modal('hide');
                    cargarGridTUPA();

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