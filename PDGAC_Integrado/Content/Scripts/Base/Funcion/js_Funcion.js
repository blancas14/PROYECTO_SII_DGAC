$(document).ready(function () {
    if ($("#DESCRIPCION").val().length == 0) {
        $("#DESCRIPCION").focus();
    }
});

function validDatosFuncion() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($("#DESCRIPCION").val().trim() == "") {
        flg = false;
        objData.push({ "DESCRIPCION": [{ ErrorMessage: "Debe ingresar la descripción" }] })
    }
    if ($("#SIGLA").val().trim() == "") {
        flg = false;
        objData.push({ "SIGLA": [{ ErrorMessage: "Debe ingresar la Sigla" }] })
    }
    if (flg) {
        $("#divErrorFuncion").hide();
    }
    else {
        $("#divErrorFuncion").html('<strong>No se puede grabar</strong><ul id="ulListaErrorFuncion"></ul>');
        errorAddJS("divErrorFuncion", "ulListaErrorFuncion", objData)
    }

    return flg;
}


$("#btnRegistrarFuncion").bind("click", function () {

    if (validDatosFuncion()) {

        var T_MAE_FUNCION = {
            ID_FUNCION: 0,
            DESCRIPCION: $("#DESCRIPCION").val().trim(),
            SIGLA: $("#SIGLA").val().trim(),
            FLG_ESTADO: $('#FLG_ESTADO').is(':checked') == true ? true : false,
            FLG_ACU_HORA: $('#FLG_ACU_HORA').is(':checked') == true ? true : false,
            ID_USUARIO_REG: null,
            FEC_REG: null,
            ID_USUARIO_ACT: null,
            FEC_ACT: null,
            XID_FUNCION: $("#XID_FUNCION").val().trim()

        }

        console.log(T_MAE_FUNCION);

        $.ajax({
            datatype: 'json',
            contentType: "application/json",
            url: '/Funcion/SaveFuncion',
            type: 'POST',
            data: JSON.stringify({ objFuncion: T_MAE_FUNCION }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {

                console.log(data);
                if (!data.rpta) {
                    errorAddModelo("divErrorFuncion", "ulListaErrorFuncion", data.errores);
                } else {

                    $("#contenedor").modal('hide');
                    cargarGridFuncion();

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