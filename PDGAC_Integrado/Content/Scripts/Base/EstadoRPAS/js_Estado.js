$(document).ready(function () {

    $("#COLOR").kendoColorPicker({
        palette: "websafe"
    });

});

function validDatosEstado() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($("#COLOR").val().trim() == "") {
        flg = false;
        objData.push({ "COLOR": [{ ErrorMessage: "Debe Seleccionar un color" }] })
    }
    if (flg) {
        $("#divErrorEstado").hide();
    }
    else {
        $("#divErrorEstado").html('<strong>No se puede grabar</strong><ul id="ulListaErrorEstado"></ul>');
        errorAddJS("divErrorEstado", "ulListaErrorEstado", objData)
    }

    return flg;
}


$("#btnRegistrarEstado").bind("click", function () {


    if (validDatosEstado()) {


        var T_MAE_ESTADO_SOLICITUD_RPAS = {
            ID_ESTADO_SOLICITUD_RPAS: 0,
            COLOR: $("#COLOR").val().trim(),
            XID_ESTADO_SOLICITUD_RPAS: $("#XID_ESTADO_SOLICITUD_RPAS").val().trim()

        }

        $.ajax({
            datatype: 'json',
            contentType: "application/json",
            url: '/EstadoRPAS/SaveEstado',
            type: 'POST',
            data: JSON.stringify({ objEstado: T_MAE_ESTADO_SOLICITUD_RPAS }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {

                console.log(data);
                if (!data.rpta) {
                    errorAddModelo("divErrorEstado", "ulListaErrorEstado", data.errores);
                } else {

                    $("#contenedor").modal('hide');
                    cargarGridEstado();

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