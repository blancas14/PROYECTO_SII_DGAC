$(document).ready(function () {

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


        var T_MAE_AREA_EVALUACION = {
            ID_AREA_EVALUACION: 0,
            DESCRIPCION: $("#DESCRIPCION").val().trim(),
            FLG_ESTADO: $('#FLG_ESTADO').is(':checked') == true ? true : false,
            ID_USUARIO_REG: null,
            FEC_REG: null,
            ID_USUARIO_ACT: null,
            FEC_ACT: null,
            XID_AREA_EVALUACION: $("#XID_AREA_EVALUACION").val().trim()

        }

        console.log(T_MAE_AREA_EVALUACION);

        $.ajax({
            datatype: 'json',
            contentType: "application/json",
            url: '/AreaEvaluacion/SaveAreaEvaluacion',
            type: 'POST',
            data: JSON.stringify({ objAreaEvaluacion: T_MAE_AREA_EVALUACION }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {

                console.log(data);
                if (!data.rpta) {
                    errorAddModelo("divErrorAreaEvaluacion", "ulListaErrorAreaEvaluacion", data.errores);
                } else {

                    $("#contenedor").modal('hide');
                    cargaAreaEvaluacion();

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