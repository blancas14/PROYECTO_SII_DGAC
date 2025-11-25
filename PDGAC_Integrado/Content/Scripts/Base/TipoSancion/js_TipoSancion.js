$(document).ready(function () {
    //if ($("#DESCRIPCION").val().length == 0) {
    //    $("#DESCRIPCION").focus();
    //}
});

function validDatosTipoSancion() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($("#DESCRIPCION").val().trim() == "") {
        flg = false;
        objData.push({ "DESCRIPCION": [{ ErrorMessage: "Debe ingresar la descripción" }] })
    }
    if (flg) {
        $("#divErrorTipoSancion").hide();
    }
    else {
        $("#divErrorTipoSancion").html('<strong>No se puede grabar</strong><ul id="ulListaErrorTipoSancion"></ul>');
        errorAddJS("divErrorTipoSancion", "ulListaErrorTipoSancion", objData)
    }

    return flg;
}


$("#btnRegistrarTipoSancion").bind("click", function () {


    if (validDatosTipoSancion()) {


        var T_MAE_TIPO_SANCION = {
            ID_TIPO_SANCION: 0,
            DESCRIPCION: $("#DESCRIPCION").val().trim(),
            FLG_ESTADO: $('#FLG_ESTADO').is(':checked') == true ? true : false,
            ID_USUARIO_REG: null,
            FEC_REG: null,
            ID_USUARIO_ACT: null,
            FEC_ACT: null,
            XID_TIPO_SANCION: $("#XID_TIPO_SANCION").val().trim()

        }

        console.log(T_MAE_TIPO_SANCION);

        $.ajax({
            datatype: 'json',
            contentType: "application/json",
            url: '/TipoSancion/SaveTipoSancion',
            type: 'POST',
            data: JSON.stringify({ oTipoSancion: T_MAE_TIPO_SANCION }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {

                console.log(data);
                if (!data.rpta) {
                    errorAddModelo("divErrorTipoInfraccion", "ulListaErrorTipoInfraccion", data.errores);
                } else {
                    $("#contenedor").modal('hide');
                    cargarGridTipoSancion();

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