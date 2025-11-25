$(function () {
    $('[data-toggle="popover"]').popover()
})

$(document).ready(function () {
    $(window).load(function () {

        $('.popover-dismiss').popover({
            trigger: 'focus'
        })

    });

    CargaJefatura();

});

function EliminaResponsabilidad(trabajador) {
    
    bootbox.confirm("¿Estas de quitar la responsabilidad al trabajador?", function (result) {
        if (result) {
            $.ajax({
                datatype: 'json',
                contentType: "application/json",
                url: "/DireccionCoordinacion/DeleteJefatura",
                data: JSON.stringify({
                    XID_DIRECCION_COORDINACION: $("#XID_DIRECCION_COORDINACION").val(),
                    XID_TRABAJADOR: trabajador,
                }),
                type: 'POST',
                beforeSend: function () {
                    bloquoteObject();
                },
                success: function (data) {
                    if (!data.rpta) {
                        errorAddModelo("divError", "ulListaError", data.errores);
                    } else {
                        CargaJefatura();
                    }
                    desbloqObject();
                }
            }).fail(function (jqxhr, textStatus, error) {
                var err = textStatus + ', ' + error;
                desbloqObject();
            });
        }
    });

}

function CargaJefatura() {
    var _direccion = $("#XID_DIRECCION_MTC").val();
    var _coordi_tec = $("#XID_COORDINACION_TECNICA").val();

    $.ajax({
        datatype: 'json',
        contentType: "application/json",
        url: '/DireccionCoordinacion/ListaJefatura',
        type: 'POST',
        data: JSON.stringify({
            XID_DIRECCION_MTC: _direccion,
            XID_COORDINACION_TECNICA: _coordi_tec
        }),
        beforeSend: function () {
            $(".div_Jefatura").html("cargando...");
            bloquoteObject();
        },
        success: function (data) {
            $(".div_Jefatura").html(data.String_Jefatura);
            desbloqObject();
        }
    }).fail(function (jqxhr, textStatus, error) {
        var err = textStatus + ', ' + error;
        $(".div_Jefatura").html("Request Failed: " + err);
        desbloqObject();
    });

}
