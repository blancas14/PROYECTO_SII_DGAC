$(document).ready(function () {

});

function validDatos() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($("#DESCRIPCION").val().trim() == "") {
        flg = false;
        objData.push({ "DESCRIPCION": [{ ErrorMessage: "Debe ingresar la descripción" }] })
    }
    if (flg) {
        $("#divError").hide();
    }
    else {
        $("#divError").html('<strong>No se puede grabar</strong><ul id="ulListaError"></ul>');
        errorAddJS("divError", "ulListaError", objData)
    }

    return flg;
}


$("#btnRegistrar").bind("click", function () {


    if (validDatos()) {


        var T_GENM_TIPO_COMISION_SEGURO = {
            ID_TIPO_COMISION_SEGURO: 0,
            DESCRIPCION: $("#DESCRIPCION").val().trim(),
            FLG_ESTADO: $('#FLG_ESTADO').is(':checked') == true ? true : false,
            ID_USUARIO_REG: null,
            FEC_REG: null,
            ID_USUARIO_ACT: null,
            FEC_ACT: null,
            XID_TIPO_COMISION_SEGURO: $("#XID_TIPO_COMISION_SEGURO").val().trim()

        }

        console.log(T_GENM_TIPO_COMISION_SEGURO);

        $.ajax({
            datatype: 'json',
            contentType: "application/json",
            url: '/ComisionSeguro/SaveComisionSeguro',
            type: 'POST',
            data: JSON.stringify({ oComision: T_GENM_TIPO_COMISION_SEGURO }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {

                console.log(data);
                if (!data.rpta) {
                    errorAddModelo("divError", "ulListaError", data.errores);
                } else {

                    $("#contenedor").modal('hide');
                    cargarGrid();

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