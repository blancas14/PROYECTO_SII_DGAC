$(document).ready(function () {
    //if ($("#DESCRIPCION").val().length == 0) {
    //    $("#DESCRIPCION").focus();
    //}
});

function validDatosTipoInfrac() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($("#DESCRIPCION").val().trim() == "") {
        flg = false;
        objData.push({ "DESCRIPCION": [{ ErrorMessage: "Debe ingresar la descripción" }] })
    }
    if (flg) {
        $("#divErrorTipoInfraccion").hide();
    }
    else {
        $("#divErrorTipoInfraccion").html('<strong>No se puede grabar</strong><ul id="ulListaErrorTipoInfraccion"></ul>');
        errorAddJS("divErrorTipoInfraccion", "ulListaErrorTipoInfraccion", objData)
    }

    return flg;
}


$("#btnRegistrarTipoInfraccion").bind("click", function () {


    if (validDatosTipoInfrac()) {


    var T_MAE_TIPO_INFRACCION = {
        ID_TIPO_INFRACCION: 0,
        DESCRIPCION: $("#DESCRIPCION").val().trim(),
        FLG_ESTADO: $('#FLG_ESTADO').is(':checked') == true ? true : false,
        ID_USUARIO_REG: null,
        FEC_REG: null,
        ID_USUARIO_ACT: null,
        FEC_ACT: null,
        XID_TIPO_INFRACCION: $("#XID_TIPO_INFRACCION").val().trim()

    }

    console.log(T_MAE_TIPO_INFRACCION);

    $.ajax({
        datatype: 'json',
        contentType: "application/json",
        url: '/TipoInfraccion/SaveTipoInfraccion',
        type: 'POST',
        data: JSON.stringify({ oTipoInfraccion: T_MAE_TIPO_INFRACCION }),
        beforeSend: function () {
            bloquoteObject();
        },
        success: function (data) {

            console.log(data);
            if (!data.rpta) {
                errorAddModelo("divErrorTipoInfraccion", "ulListaErrorTipoInfraccion", data.errores);
            } else {
                $("#contenedor").modal('hide');
                cargarGridTipoInfraccion();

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