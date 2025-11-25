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
        $("#divErrorProceso").hide();
    }
    else {
        $("#divErrorProceso").html('<strong>No se puede grabar</strong><ul id="ulListaErrorProceso"></ul>');
        errorAddJS("divErrorProceso", "ulListaErrorProceso", objData)
    }

    return flg;
}


$("#btnRegistrar").bind("click", function () {


    if (validDatos()) {

        var T_MAE_PROCESO_DGAC = {
            ID_PROCESO_DGAC: 0,
            DESCRIPCION: $("#DESCRIPCION").val().trim(),
            FLG_ESTADO: $('#FLG_ESTADO').is(':checked') == true ? true : false,
            ID_USUARIO_REG: null,
            FEC_REG: null,
            ID_USUARIO_ACT: null,
            FEC_ACT: null,
            XID_PROCESO_DGAC: $("#XID_PROCESO_DGAC").val().trim()
        }

        $.ajax({
            datatype: 'json',
            contentType: "application/json",
            url: '/EnvioCorreosSSP/SaveProceso',
            type: 'POST',
            data: JSON.stringify({ objProceso: T_MAE_PROCESO_DGAC }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {

                console.log(data);
                if (!data.rpta) {
                    errorAddModelo("divErrorProceso", "ulListaErrorProceso", data.errores);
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