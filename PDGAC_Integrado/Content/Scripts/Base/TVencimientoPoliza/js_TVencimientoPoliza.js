$(document).ready(function () {
    //if ($("#DESCRIPCION").val().length == 0) {
    //    $("#DESCRIPCION").focus();
    //}
});

function validDatosTVencimientoPoliza() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($("#DESCRIPCION").val().trim() == "") {
        flg = false;
        objData.push({ "DESCRIPCION": [{ ErrorMessage: "Debe ingresar la descripción" }] })
    }
    if (flg) {
        $("#divErrorTVencimientoPoliza").hide();
    }
    else {
        $("#divErrorTVencimientoPoliza").html('<strong>No se puede grabar</strong><ul id="ulListaErrorTVencimientoPoliza"></ul>');
        errorAddJS("divErrorTVencimientoPoliza", "ulListaErrorTVencimientoPoliza", objData)
    }

    return flg;
}


$("#btnRegistrarTVencimientoPoliza").bind("click", function () {


    if (validDatosTVencimientoPoliza()) {


        var T_MAE_TIPO_VENCIMIENTO_POLIZA = {
            ID_TIPO_VENCIMIENTO_POLIZA: 0,
            DESCRIPCION: $("#DESCRIPCION").val().trim(),
            FLG_ESTADO: $('#FLG_ESTADO').is(':checked') == true ? true : false,
            ID_USUARIO_REG: null,
            FEC_REG: null,
            ID_USUARIO_ACT: null,
            FEC_ACT: null,
            XTIPO_VENCIMIENTO_POLIZA: $("#XTIPO_VENCIMIENTO_POLIZA").val().trim()

        }

        console.log(T_MAE_TIPO_VENCIMIENTO_POLIZA);

        $.ajax({
            datatype: 'json',
            contentType: "application/json",
            url: '/TVencimientoPoliza/SaveTVencimientoPoliza',
            type: 'POST',
            data: JSON.stringify({ oTVencimientoPoliza: T_MAE_TIPO_VENCIMIENTO_POLIZA }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {

                console.log(data);
                if (!data.rpta) {
                    errorAddModelo("divErrorTVencimientoPoliza", "ulListaErrorTVencimientoPoliza", data.errores);
                } else {

                    $("#contenedor").modal('hide');
                    cargarGridTVencimientoPoliza();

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