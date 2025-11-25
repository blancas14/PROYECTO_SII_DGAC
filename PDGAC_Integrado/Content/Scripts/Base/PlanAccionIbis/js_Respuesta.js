$(function () {
    
    $("#btnSaveRespuesta").click(function () {

        saveRespuesta();
    });
    

});

function saveRespuesta() {

    var T_GENM_BANDEJA_FO = {
        XID_NOTIFICACION_FO: $("#XID_NOTIFICACION_FO").val(),
        RESPUESTA: $("#RESPUESTA").val()
    }
    console.log(T_GENM_BANDEJA_FO);


    $.ajax({
        datatype: 'json',
        url: '/PlanAccionIbis/SaveRespuesta',
        type: 'POST',
        contentType: "application/json",
        data: JSON.stringify({ objBandeja: T_GENM_BANDEJA_FO }),
        beforeSend: function () {
            bloquoteObject();
        },
        success: function (data) {
            if (!data.rpta) {
                errorAddModelo("divErrorRespuesta", "ulListaErrorRespuesta", data.errores);
            } else {
                bootbox.alert("Se envio la respuesta con éxito");
                CargargridPlanAccion();
                CargargridBandeja();
            }
            desbloqObject();
        }
    }).fail(function (jqxhr, textStatus, error) {
        var err = textStatus + ', ' + error;
        console.log(err);
        desbloqObject();
    });

}


function countChar(ctrl, max) {
    var len = ctrl.value.length;
    if (len >= max) {
        ctrl.value = ctrl.value.substring(0, max);
        $(ctrl).parent().find(".char-num").text(0)
    } else {
        $(ctrl).parent().find(".char-num").text(max - len);
    }
}