$(document).ready(function () {

});

function validDatosItemInfraccion() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($("#DESCRIPCION").val().trim() == "") {
        flg = false;
        objData.push({ "DESCRIPCION": [{ ErrorMessage: "Debe ingresar la descripción" }] })
    }
    if (flg) {
        $("#divErroritemInfraccion").hide();
    }
    else {
        $("#divErroritemInfraccion").html('<strong>No se puede grabar</strong><ul id="ulListaErrorItemInfraccion"></ul>');
        errorAddJS("divErroritemInfraccion", "ulListaErrorItemInfraccion", objData)
    }

    return flg;
}


$("#btnRegistrarItemInfraccion").bind("click", function () {


    if (validDatosItemInfraccion()) {


        var T_MAE_RUTA_INFRACCION = {
            ID_RUTA_INFRACCION: 0,
            DESCRIPCION: $("#DESCRIPCION").val().trim(),
            FLG_ESTADO: $('#FLG_ESTADO').is(':checked') == true ? true : false,
            ID_USUARIO_REG: null,
            FEC_REG: null,
            ID_USUARIO_ACT: null,
            FEC_ACT: null,
            XID_RUTA_INFRACCION: $("#XID_RUTA_INFRACCION").val()

        }

        console.log(T_MAE_RUTA_INFRACCION);

        $.ajax({
            datatype: 'json',
            contentType: "application/json",
            url: '/RutaInfraccion/SaveItemInfraccion',
            type: 'POST',
            data: JSON.stringify({ ObjItemInfraccion: T_MAE_RUTA_INFRACCION }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {

                console.log(data);
                if (!data.rpta) {
                    errorAddModelo("divErroritemInfraccion", "ulListaErrorItemInfraccion", data.errores);
                } else {

                    $("#contenedor").modal('hide');
                    cargarGridItemInfraccion();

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