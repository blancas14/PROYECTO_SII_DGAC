$(document).ready(function () {
    //if ($("#DESCRIPCION").val().length == 0) {
    //    $("#DESCRIPCION").focus();
    //}
});

function validDatosObstruccion() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($("#DESCRIPCION").val().trim() == "") {
        flg = false;
        objData.push({ "DESCRIPCION": [{ ErrorMessage: "Debe ingresar la descripción" }] })
    }
    if (flg) {
        $("#divErrorObstruccion").hide();
    }
    else {
        $("#divErrorObstruccion").html('<strong>No se puede grabar</strong><ul id="ulListaErrorObstruccion"></ul>');
        errorAddJS("divErrorObstruccion", "ulListaErrorObstruccion", objData)
    }

    return flg;
}


$("#btnRegistrarObstruccion").bind("click", function () {


    if (validDatosObstruccion()) {


        var T_MAE_OBSTRUCCION_AUT = {
            ID_OBSTRUCCION_AUT: 0,
            DESCRIPCION: $("#DESCRIPCION").val().trim(),
            FLG_ESTADO: $('#FLG_ESTADO').is(':checked') == true ? true : false,
            ID_USUARIO_REG: null,
            FEC_REG: null,
            ID_USUARIO_ACT: null,
            FEC_ACT: null,
            XID_OBSTRUCCION_AUT: $("#XID_OBSTRUCCION_AUT").val().trim()
        }

        console.log(T_MAE_OBSTRUCCION_AUT);

        $.ajax({
            datatype: 'json',
            contentType: "application/json",
            url: '/TipoObstruccionAut/SaveObstruccion',
            type: 'POST',
            data: JSON.stringify({ objObstruccion: T_MAE_OBSTRUCCION_AUT }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {

                console.log(data);
                if (!data.rpta) {
                    errorAddModelo("divErrorObstruccion", "ulListaErrorObstruccion", data.errores);
                } else {

                    $("#contenedor").modal('hide');
                    cargarGridTipoObstruccion();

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