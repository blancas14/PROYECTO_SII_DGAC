$(document).ready(function () {

    //$("#FLG_RESPUESTA").bootstrapToggle({
    //    on: 'SI, esta notificación corresponde a mi coordinación',
    //    off: 'NO, esta notificación no corresponde a mi coordinación',
    //    onstyle: 'success',
    //    offstyle: 'warning',
    //    width: '100%' 
    //});

    $('input[name="FLG_RESPUESTA"]').change(function () {
        var selectedValue = $(this).val();
        console.log(selectedValue);
        $("#divErrorRegistro").hide();
        $(".valError").removeClass("valError");

        if (selectedValue === "True") {
            $("#OBSERVACION").val("");
        } else {
            $("#OBSERVACION").val('NO, esta notificación no corresponde a mi coordinación.');
        }
    });

    $('#inspectores-container').on('change', '.inspector-checkbox', function () {
        $('.inspector-checkbox').not(this).prop('checked', false);
    });

});

function validDatos() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($("#OBSERVACION").val().trim() == "") {
        flg = false;
        objData.push({ "OBSERVACION": [{ ErrorMessage: "Debe ingresar una observación" }] })
    }

    
    if (flg) {
        $("#divErrorRegistro").hide();
    }
    else {
        $("#divErrorRegistro").html('<strong>No se puede grabar</strong><ul id="ulListaErrorRegistro"></ul>');
        errorAddJS("divErrorRegistro", "ulListaErrorRegistro", objData)
    }

    return flg;
}

$("#btnRegistrar").click(function () {
    if (validDatos()) {

        var idx = 0;
        $('input[name*="inspectores"]').each(function () {
            if ($(this).is(':checked')) {

                idx = $(this).val();
                console.log(idx);

            }
        });

        var T_GEND_REGISTRO_SINOV = {
            XID_SINOV_DGAC: $("#XID_SINOV_DGAC").val(),
            OBSERVACION: $("#OBSERVACION").val(),
            FLG_RESPUESTA: $('input[name="FLG_RESPUESTA"]:checked').val() === 'True' ? true : false,
            ID_USUARIO_F: idx
        };

        console.log(T_GEND_REGISTRO_SINOV);

        $.ajax({
            datatype: 'json',
            contentType: "application/json",
            url: '/Sinov/SaveRegistro',
            type: 'POST',
            data: JSON.stringify({ o_Datos: T_GEND_REGISTRO_SINOV }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                console.log(data);
                if (!data.rpta) {
                    errorAddModelo("divErrorRegistro", "ulListaErrorRegistro", data.errores);
                } else {
                    bootbox.alert({
                        message: "<b>LA INFORMACIÓN FUE INGRESADA CON ÉXITO</b>",
                        callback: function () {
                            window.location = "/Sinov/Index";
                        }
                    });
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