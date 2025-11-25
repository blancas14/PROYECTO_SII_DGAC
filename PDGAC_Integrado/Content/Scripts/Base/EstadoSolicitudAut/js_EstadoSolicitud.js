$(document).ready(function () {
    $("#COLOR").kendoColorPicker({
        buttons: false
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
        $("#divErrorEstadoSolicitud").hide();
    }
    else {
        $("#divErrorEstadoSolicitud").html('<strong>No se puede grabar</strong><ul id="ulListaErrorEstadoSolicitud"></ul>');
        errorAddJS("divErrorEstadoSolicitud", "ulListaErrorEstadoSolicitud", objData)
    }
    return flg;
}

$("#btnGrabarEstado").bind("click", function () {
    if (validDatosEstado()) {
        var T_MAE_PV_SITUACION_PERMISO = {
            ID_PV_SITUACION_PERMISO: 0,
            COLOR: $("#COLOR").val().trim(),
            XID_PV_SITUACION_PERMISO: $("#XID_PV_SITUACION_PERMISO").val().trim()
        }
        //console.log(T_MAE_PV_SITUACION_PERMISO);
        $.ajax({
            datatype: 'json',
            contentType: "application/json",
            url: '/EstadoSolicitudAut/SaveSituacionPermiso',
            type: 'POST',
            data: JSON.stringify({ objSituacionPermiso: T_MAE_PV_SITUACION_PERMISO }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {

                console.log(data);
                if (!data.rpta) {
                    errorAddModelo("divErrorEstadoSolicitud", "ulListaErrorEstadoSolicitud", data.errores);
                } else {
                    $("#contenedor").modal('hide');
                    cargarGridTipoEstado();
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