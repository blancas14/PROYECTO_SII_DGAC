$(document).ready(function () {
    $('#FLG_ESTADO').bootstrapToggle({
        on: 'Activo',
        off: 'Inactivo'
    });
});

function validDatosAreaEvaluacion() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($("#DESCRIPCION").val().trim() == "") {
        flg = false;
        objData.push({ "DESCRIPCION": [{ ErrorMessage: "Debe ingresar la descripción" }] })
    }
    if (flg) {
        $("#divErrorAreaEvaluacion").hide();
    }
    else {
        $("#divErrorAreaEvaluacion").html('<strong>No se puede grabar</strong><ul id="ulListaErrorAreaEvaluacion"></ul>');
        errorAddJS("divErrorAreaEvaluacion", "ulListaErrorAreaEvaluacion", objData)
    }
    return flg;
}

$("#btnRegistrarAreaEvaluacion").bind("click", function () {
    if (validDatosAreaEvaluacion()) {
        var T_MAE_PV_AREA_EVALUACION = {
            ID_PV_AREA_EVALUACION: 0,
            XID_PV_AREA_EVALUACION: $("#XID_PV_AREA_EVALUACION").val().trim(),
            DESCRIPCION: $("#DESCRIPCION").val().trim(),
            FLG_ESTADO: $('#FLG_ESTADO').is(':checked') == true ? true : false
        }
        $.ajax({
            datatype: 'json',
            contentType: "application/json",
            url: '/PvGestionMaestros/SaveAreaEvaluacion',
            type: 'POST',
            data: JSON.stringify({ o_MAE_PV_AREA_EVALUACION: T_MAE_PV_AREA_EVALUACION }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                console.log(data);
                if (!data.rpta) {
                    errorAddModelo("divErrorAreaEvaluacion", "ulListaErrorAreaEvaluacion", data.errores);
                } else {
                    $("#contenedor").modal('hide');
                    cargarGridAreaEvaluacion();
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