$(document).ready(function () {
    //if ($("#DESCRIPCION").val().length == 0) {
    //    $("#DESCRIPCION").focus();
    //}

    $('#FLG_ESTADO').bootstrapToggle({
        on: 'Activo',
        off: 'Inactivo'
    });

});

function validDatosAreaEvaluacionAUT() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($("#DESCRIPCION").val().trim() == "") {
        flg = false;
        objData.push({ "DESCRIPCION": [{ ErrorMessage: "Debe ingresar la descripción" }] })
    }
    if (flg) {
        $("#divErrorAreaEvaluacionAUT").hide();
    }
    else {
        $("#divErrorAreaEvaluacionAUT").html('<strong>No se puede grabar</strong><ul id="ulListaErrorAreaEvaluacionAUTo"></ul>');
        errorAddJS("divErrorAreaEvaluacionAUT", "ulListaErrorAreaEvaluacionAUTo", objData)
    }

    return flg;
}


$("#btnRegistrarAreaEvaluacionAUT").bind("click", function () {


    if (validDatosAreaEvaluacionAUT()) {


        var T_MAE_AREA_EVALUACION_AUT = {
            ID_AREA_EVALUACION_AUT: 0,
            DESCRIPCION: $("#DESCRIPCION").val().trim(),
            FLG_ESTADO: $('#FLG_ESTADO').is(':checked') == true ? true : false,
            ID_USUARIO_REG: null,
            FEC_REG: null,
            ID_USUARIO_ACT: null,
            FEC_ACT: null,
            XID_AREA_EVALUACION_AUT: $("#XID_AREA_EVALUACION_AUT").val().trim()

        }

        console.log(T_MAE_AREA_EVALUACION_AUT);

        $.ajax({
            datatype: 'json',
            contentType: "application/json",
            url: '/AreaEvaluacionAut/SaveAreaEvaluacionAut',
            type: 'POST',
            data: JSON.stringify({ oAreaEvaluacioAUT: T_MAE_AREA_EVALUACION_AUT }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {

                console.log(data);
                if (!data.rpta) {
                    errorAddModelo("divErrorAreaEvaluacionAUT", "ulListaErrorAreaEvaluacionAUTo", data.errores);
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