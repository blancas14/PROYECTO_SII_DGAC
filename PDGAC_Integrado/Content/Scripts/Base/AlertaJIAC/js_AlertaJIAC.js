$(document).ready(function () {

    $("#COLOR").kendoColorPicker({
        buttons: false
    });

});

function validDatosAlerta() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($("#DESCRIPCION").val().trim() == "") {
        flg = false;
        objData.push({ "DESCRIPCION": [{ ErrorMessage: "Debe ingresar la descripción" }] })
    }
    if ($("#COLOR").val().trim() == "") {
        flg = false;
        objData.push({ "COLOR": [{ ErrorMessage: "Debe Seleccionar un color" }] })
    }
    if (flg) {
        $("#divErrorAlertaJIAC").hide();
    }
    else {
        $("#divErrorAlertaJIAC").html('<strong>No se puede grabar</strong><ul id="ulListaErrorAlertaJIAC"></ul>');
        errorAddJS("divErrorAlertaJIAC", "ulListaErrorAlertaJIAC", objData)
    }

    return flg;
}


$("#btnRegistrarAlertaJIAC").bind("click", function () {


    if (validDatosAlerta()) {


        var T_GENM_ALERTA_JIAC = {
            ID_ALERTA: 0,
            DESCRIPCION: $("#DESCRIPCION").val().trim(),
            COLOR: $("#COLOR").val().trim(),
            FLG_CORREO: $('#FLG_CORREO').is(':checked') == true ? true : false,
            FLG_ESTADO: $('#FLG_ESTADO').is(':checked') == true ? true : false,
            ID_USUARIO_REG: null,
            FEC_REG: null,
            ID_USUARIO_ACT: null,
            FEC_ACT: null,
            XID_ALERTA: $("#XID_ALERTA").val().trim()

        }

        console.log(T_GENM_ALERTA_JIAC);

        $.ajax({
            datatype: 'json',
            contentType: "application/json",
            url: '/AlertaJIAC/SaveAlertaJIAC',
            type: 'POST',
            data: JSON.stringify({ objAlertaJIAC: T_GENM_ALERTA_JIAC }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {

                console.log(data);
                if (!data.rpta) {
                    errorAddModelo("divErrorAlertaJIAC", "ulListaErrorAlertaJIAC", data.errores);
                } else {

                    $("#contenedor").modal('hide');
                    cargarGridAlertaJIAC();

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