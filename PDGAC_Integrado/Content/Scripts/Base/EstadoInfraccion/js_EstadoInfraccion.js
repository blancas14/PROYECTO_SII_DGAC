$(document).ready(function () {
    //if ($("#DESCRIPCION").val().length == 0) {
    //    $("#DESCRIPCION").focus();
    //}

    $("#COLOR").kendoColorPicker({
        palette: "websafe"
    });

});

function validDatosEstadoInfraccion() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($("#DESCRIPCION").val().trim() == "") {
        flg = false;
        objData.push({ "DESCRIPCION": [{ ErrorMessage: "Debe ingresar la descripción" }] })
    }
    if ($("#COLOR").val().trim() == "") {
        flg = false;
        objData.push({ "COLOR": [{ ErrorMessage: "Debe Seleccionar un color" }] })
    }
    if (flg) {
        $("#divErrorEstadoInfraccion").hide();
    }
    else {
        $("#divErrorEstadoInfraccion").html('<strong>No se puede grabar</strong><ul id="ulListaErrorEstadoInfraccion"></ul>');
        errorAddJS("divErrorEstadoInfraccion", "ulListaErrorEstadoInfraccion", objData)
    }

    return flg;
}


$("#btnRegistrarEstadoInfraccion").bind("click", function () {


    if (validDatosEstadoInfraccion()) {


        var T_MAE_ESTADO_INFRACCION = {
            ID_ESTADO_INFRACCION: 0,
            DESCRIPCION: $("#DESCRIPCION").val().trim(),
            COLOR: $("#COLOR").val().trim(),
            FLG_ESTADO: $('#FLG_ESTADO').is(':checked') == true ? true : false,
            ID_USUARIO_REG: null,
            FEC_REG: null,
            ID_USUARIO_ACT: null,
            FEC_ACT: null,
            XID_ESTADO_INFRACCION: $("#XID_ESTADO_INFRACCION").val().trim()

        }

        console.log(T_MAE_ESTADO_INFRACCION);

        $.ajax({
            datatype: 'json',
            contentType: "application/json",
            url: '/EstadoInfraccion/SaveEstadoInfraccion',
            type: 'POST',
            data: JSON.stringify({ objEstadoInfraccion: T_MAE_ESTADO_INFRACCION }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {

                console.log(data);
                if (!data.rpta) {
                    errorAddModelo("divErrorEstadoInfraccion", "ulListaErrorEstadoInfraccion", data.errores);
                } else {

                    $("#contenedor").modal('hide');
                    cargarGridEstadoInfraccion();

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