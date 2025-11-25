$(document).ready(function () {
    var maxLength = 350;
    $('#txa_Cuerpo').keyup(function () {
        var length = $(this).val().length;
        var length = maxLength - length;
        $('#chars_Cuerpo').text(length + ' caracteres restantes');
    });
});

$("#btnSendNotificacion").click(function () {

    //GUARDAMOS LOS DATOS DE LA NOTIFICACIÓN
    debugger;
    if (ValidCorreoPara())
    {
            var o_T_GENM_NOTIF_PERMISO_AUT = {
                    XID_PERMISO_VUELO: $("#XID_PERMISO_VUELO").val(),
                    FILE_SOLICITUD_ADJUNTO: $('#chbxAddSolicitud').is(':checked') == true ? true : false,
                    FLG_AMHS: $('#chbxAddTransmisionAMHS').is(':checked') == true ? true : false,
                    FLG_CONSTANCIA_PV: $('#chbxAddConstanciaPV').is(':checked') == true ? true : false,
                    FLG_INCLUD_COMENTS: $('#chbxAddComents').is(':checked') == true ? true : false,
                    MENSAJE: $("#txa_Cuerpo").val()
                };

                var l_Para_Correo = [];
                $('#tbl_Para tr').each(function () {
                    var Para_correo = $(this).closest('tr').find("span.correo").html();
                    l_Para_Correo.push(Para_correo);
                });

                var l_CC_Correo = [];
                $('#tbl_CC tr').each(function () {
                    var CC_correo = $(this).closest('tr').find("span.correo").html();
                    l_CC_Correo.push(CC_correo);
                });

                $.ajax({
                    datatype: 'json',
                    contentType: "application/json",
                    url: '/TramitePVN/SaveNotificacionPV',
                    type: 'POST',
                    data: JSON.stringify({
                        o_T_GENM_NOTIF_PERMISO_AUT: o_T_GENM_NOTIF_PERMISO_AUT,
                        l_Para_Correo: l_Para_Correo,
                        l_CC_Correo: l_CC_Correo
                    }),
                    beforeSend: function () {
                        bloquoteObject();
                    },
                    success: function (data) {

                        console.log(data);
                        if (!data.rpta) {
                            errorAddModelo("divErrorNotificacion", "ulListaErrorNotificacion", data.errores);
                        } else {

                            $("#contenedor").modal('hide');
                            //MOSTRAMOS UN MENSAJE AMIGABLE
                            bootbox.alert({
                                message: data.message,
                                callback: function () {
                                    window.location.reload();
                                    //$(location).attr("href", data.url);
                                }
                            })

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

function ValidCorreoPara()
{
    debugger;
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($('#tbl_Para tr').length == 0) {
        flg = false;
        objData.push({ "tbl_Para": [{ ErrorMessage: "De ingresar como mínimo un correo" }] })
    }

    if (flg) {
        $("#divErrorNotificacion").hide();
    }
    else {
        $("#divErrorNotificacion").html('<strong>No se puede Continuar</strong><ul id="ulListaErrorNotificacion"></ul>');
        errorAddJS("divErrorNotificacion", "ulListaErrorNotificacion", objData)
    }

    return flg;

}

$('body').on("click", ".btnRemoveEmail", function () {
    $(this).closest('tr').remove();
});


