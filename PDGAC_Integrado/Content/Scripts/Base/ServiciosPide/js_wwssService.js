$(document).ready(function () {

});

function validDatosPide() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($("#DESCRIPCION").val().trim() == "") {
        flg = false;
        objData.push({ "DESCRIPCION": [{ ErrorMessage: "Debe ingresar la descripción" }] })
    }
    if (flg) {
        $("#divErrorPide").hide();
    }
    else {
        $("#divErrorPide").html('<strong>No se puede grabar</strong><ul id="ulListaErrorPide"></ul>');
        errorAddJS("divErrorPide", "ulListaErrorPide", objData)
    }

    return flg;
}


$("#btnRegistrarPide").bind("click", function () {


    if (validDatosPide()) {


        var T_MAE_WWSS_SERVICE = {
            ID_WWSS_SERVICE: 0,
            DESCRIPCION: $("#DESCRIPCION").val().trim(),
            FLG_ESTADO: $('#FLG_ESTADO').is(':checked') == true ? true : false,
            ID_USUARIO_REG: null,
            FEC_REG: null,
            ID_USUARIO_ACT: null,
            FEC_ACT: null,
            XID_WWSS_SERVICE: $("#XID_WWSS_SERVICE").val().trim()

        }

        $.ajax({
            datatype: 'json',
            contentType: "application/json",
            url: '/ServiciosPide/SavewwssService',
            type: 'POST',
            data: JSON.stringify({ owwssService: T_MAE_WWSS_SERVICE }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {

                console.log(data);
                if (!data.rpta) {
                    errorAddModelo("divErrorPide", "ulListaErrorPide", data.errores);
                } else {

                    $("#contenedor").modal('hide');
                    cargargridPide();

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