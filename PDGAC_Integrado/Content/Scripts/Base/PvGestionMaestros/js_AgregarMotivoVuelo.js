$(document).ready(function () {
    $('#FLG_ESTADO').bootstrapToggle({
        on: 'Activo',
        off: 'Inactivo'
    });
});

function validDatosMotivoVuelo() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($("#DESC_ESP_MOTIVO").val().trim() == "") {
        flg = false;
        objData.push({ "DESC_ESP_MOTIVO": [{ ErrorMessage: "Debe ingresar el motivo de vuelo en español" }] })
    }
    if ($("#DESC_ENG_MOTIVO").val().trim() == "") {
        flg = false;
        objData.push({ "DESC_ENG_MOTIVO": [{ ErrorMessage: "Debe ingresar el motivo de vuelo en inglés" }] })
    }
    if (flg) {
        $("#divErrorMotivoVuelo").hide();
    }
    else {
        $("#divErrorMotivoVuelo").html('<strong>No se puede grabar</strong><ul id="ulListaErrorMotivoVuelo"></ul>');
        errorAddJS("divErrorMotivoVuelo", "ulListaErrorMotivoVuelo", objData)
    }
    return flg;
}


$("#btnRegistrarMotivoVuelo").bind("click", function () {
    if (validDatosMotivoVuelo()) {
        var T_MAE_PV_MOTIVO_VUELO = {
            ID_PV_MOTIVO_VUELO: 0,
            XID_PV_MOTIVO_VUELO: $("#XID_PV_MOTIVO_VUELO").val().trim(),
            DESC_ESP_MOTIVO: $("#DESC_ESP_MOTIVO").val().trim(),
            DESC_ENG_MOTIVO: $("#DESC_ENG_MOTIVO").val().trim(),
            FLG_ESTADO: $('#FLG_ESTADO').is(':checked') == true ? true : false,
        }
        console.log(T_MAE_PV_MOTIVO_VUELO);
        $.ajax({
            datatype: 'json',
            contentType: "application/json",
            url: '/PvGestionMaestros/SaveMotivoVuelo',
            type: 'POST',
            data: JSON.stringify({ o_MAE_PV_MOTIVO_VUELO: T_MAE_PV_MOTIVO_VUELO }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                console.log(data);
                if (!data.rpta) {
                    errorAddModelo("divErrorMotivoVuelo", "ulListaErrorMotivoVuelo", data.errores);
                } else {
                    $("#contenedor").modal('hide');
                    cargarGridMotivoVuelo();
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