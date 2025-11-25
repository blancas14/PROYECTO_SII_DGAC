$(function () {
    $FRMSAVECERTIFICACIONOFICIALES = $("#frmSaveCertificacionOficiales");

    $("input[name=ID_ESTADO_CERTI_OFI]", $FRMSAVECERTIFICACIONOFICIALES).change(function () {
        if ($(this).val() == "3" || $(this).val() == "5") {
            $('#collapseOne').collapse("show");
        } else {
            $('#collapseOne').collapse("hide");
        }
    });

    $("#frmSaveCertificacionOficiales").submit(function (e) {
        e.preventDefault();
        bootbox.confirm('<h4 class="text-center"><strong>¿Está seguro de que desea continuar?</strong></h4>', function (result) {
            if (result) {
                var objData = {
                    XID_CERTIFICACION_OFICIALES: $("#XID_CERTIFICACION_OFICIALES", $FRMSAVECERTIFICACIONOFICIALES).val(),
                    ID_ESTADO_CERTI_OFI: $("input[name=ID_ESTADO_CERTI_OFI]:checked", $FRMSAVECERTIFICACIONOFICIALES).val(),
                    OBSERVACION: $("#OBSERVACION", $FRMSAVECERTIFICACIONOFICIALES).val()
                };

                $.ajax({
                    type: "POST",
                    dataType: "json",
                    url: "/CertificacionOficialesAdmin/AjaxSaveCertificacionOficiales",
                    data: objData,
                    beforeSend: function () {
                        bloquoteObject();
                    },
                    success: function (data) {
                        if (!data.Rpta) {
                            showErrorModelState("frmSaveCertificacionOficiales", data.Errors);
                        }
                        else {
                            buildGridCertificacionOficiales();
                            $("#contenedor").modal("hide");
                        }
                        desbloqObject();
                    }
                });
            }
        });
    });
});