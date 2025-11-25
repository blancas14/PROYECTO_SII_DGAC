$(document).ready(function () {  
    $("#btnEmitirCardLicencia").bind("click", function () {
        bootbox.confirm("¿Esta seguro de Emitir el Card?", function (res) {
            if (res) {

                var T_GEND_EMISION_CARD = {
                    ID_EMISION_CARD: 0,
                    ID_LICENCIA: 0,
                    ID_USUARIO_REG: null,
                    FEC_REG: null,
                    ID_USUARIO_ACT: null,
                    FEC_ACT: null,
                    XID_LICENCIA: $("#XID_LICENCIA").val().trim(),
                    ID_PAGO_ONLINE: $("#XID_PAGO_ONLINE").val()
                }

                $.ajax({
                    datatype: 'json',
                    contentType: "application/json",
                    url: '/LicenciaHabilitacion/SaveEmisionCard',
                    type: 'POST',
                    data: JSON.stringify({ objEmisionCard: T_GEND_EMISION_CARD }),
                    beforeSend: function () {
                        bloquoteObject();
                        $("#btnEmitirCardLicencia").toggleDisable();
                    },
                    success: function (data) {
                        if (!data.rpta) {
                            bootbox.alert("<strong>No se puede grabar</strong>");
                        }
                        else {
                            $('#frameCardLicencia').attr('src', function () { return $(this).contents().get(0).location.href });
                        }

                        $("#btnEmitirCardLicencia").toggleEnable();

                        desbloqObject();
                    }
                }).fail(function (jqxhr, textStatus, error) {
                    var err = textStatus + ', ' + error;
                    console.log("Request Failed: " + err);
                    desbloqObject();
                });
            }
        });
    });
});