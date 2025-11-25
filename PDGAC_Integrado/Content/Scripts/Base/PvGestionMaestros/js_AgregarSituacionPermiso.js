$(document).ready(function () {
    $("#COLOR").kendoColorPicker({
        buttons: false
    });
});

function validDatosSituacionPermiso() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($("#COLOR").val().trim() == "") {
        flg = false;
        objData.push({ "COLOR": [{ ErrorMessage: "Debe Seleccionar un color" }] })
    }
    if (flg) {
        $("#divErrorESituacionPermiso").hide();
    }
    else {
        $("#divErrorSituacionPermiso").html('<strong>No se puede grabar</strong><ul id="ulListaErrorSituacionPermiso"></ul>');
        errorAddJS("divErrorSituacionPermiso", "ulListaErrorSituacionPermiso", objData)
    }
    return flg;
}

$("#btnGrabarSituacionPermiso").bind("click", function () {
    if (validDatosSituacionPermiso()) {
        var T_MAE_PV_SITUACION_PERMISO = {
            XID_PV_SITUACION_PERMISO: $("#XID_PV_SITUACION_PERMISO").val().trim(),
            COLOR: $("#COLOR").val().trim(),       
        }
        $.ajax({
            datatype: 'json',
            contentType: "application/json",
            url: '/PvGestionMaestros/SaveSituacionPermiso',
            type: 'POST',
            data: JSON.stringify({ o_MAE_PV_SITUACION_PERMISO: T_MAE_PV_SITUACION_PERMISO }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {

                console.log(data);
                if (!data.rpta) {
                    errorAddModelo("divErrorSituacionPermiso", "ulListaErrorSituacionPermiso", data.errores);
                } else {
                    $("#contenedor").modal('hide');
                    cargarGridSituacionPermiso();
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