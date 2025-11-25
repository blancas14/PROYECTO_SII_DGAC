$(document).ready(function () {
    $("#XID_INSPECTOR").css("width", "100%").kendoDropDownList();
});

$("#btnDesignar").bind("click", function () {
    var T_GEND_DESIGNACION_REUNION = {
        ID_DESIGNACION_REUNION: 0,
        XID_CERTIF_REUNINES: $("#XID_CERTIF_REUNINES").val().trim(),
        XID_INSPECTOR: $("#XID_INSPECTOR").val().trim(),
        ID_USUARIO_REG: null,
        FEC_REG: null,
        ID_USUARIO_ACT: null,
        FEC_ACT: null,
    }

    console.log(T_GEND_DESIGNACION_REUNION);

    $.ajax(
        {
            datatype: 'json',
            contentType: "application/json",
            url: '/PreSolicitud/SaveDesignacion',
            type: 'POST',
            data: JSON.stringify({ objDesignacion: T_GEND_DESIGNACION_REUNION }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                console.log(data);
                if (!data.rpta) {
                    errorAddModelo("divErrorDesignar", "ulListaErrorDesignar", data.errores);
                } else {
                    $("#contenedor").modal('hide');
                    CargaListadoReuniones();
                }
                desbloqObject();
            }
        }).fail(function (jqxhr, textStatus, error) {
            var err = textStatus + ', ' + error;
            console.log("Request Failed: " + err);
            desbloqObject();
        });
});