function validDatosEspecialidadMedico() {
    var objData = [];
    var flg = true;

    if ($("#DESCRIPCION").val().trim() == "") {
        flg = false;
        objData.push({ "DESCRIPCION": [{ ErrorMessage: "Debe ingresar la descripción" }] })
    }
    if (flg) {
        $("#divErrorEspecialidadMedico").hide();
    }
    else {
        $("#divErrorEspecialidadMedico").html('<strong>No se puede grabar</strong><ul id="ulListaErrorEspecialidadMedico"></ul>');
        errorAddJS("divErrorEspecialidadMedico", "ulListaErrorEspecialidadMedico", objData)
    }
    return flg;
}

$("#btnRegistrarEspecialidadMedico").bind("click", function () {
    if (validDatosEspecialidadMedico()) {
        var T_MAE_ESPECIALIDAD_MEDICO = {
            XID_ESPECIALIDAD_MEDICO: $("#XID_ESPECIALIDAD_MEDICO").val().trim(),
            DESCRIPCION: $("#DESCRIPCION").val().trim(),
            FLG_ESTADO: $('#FLG_ESTADO').is(':checked') == true ? true : false,
        }

        $.ajax({
            datatype: 'json',
            contentType: "application/json",
            url: '/EspecialidadMedico/SaveEspecialidadMedico',
            type: 'POST',
            data: JSON.stringify({ objEspecialidadMedico: T_MAE_ESPECIALIDAD_MEDICO }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                console.log(data);
                if (!data.rpta) {
                    errorAddModelo("divErrorEspecialidadMedico", "ulListaErrorEspecialidadMedico", data.errores);
                } else {

                    $("#contenedor").modal('hide');
                    cargarGridEspecialidadMedico();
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