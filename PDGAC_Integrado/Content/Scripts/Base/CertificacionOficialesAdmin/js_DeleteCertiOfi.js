$(function () {
    $FRMDELETECERTIFICACIONOFICIALES = $("#frmDeleteCertificacionOficiales");

    $("#frmDeleteCertificacionOficiales").submit(function (e) {
        e.preventDefault();
        bootbox.confirm('<h4 class="text-center"><strong>¿Está seguro de que desea continuar?</strong></h4>', function (result) {
            if (result) {
                var objData = {
                    XID_CERTIFICACION_OFICIALES: $("#XID_CERTIFICACION_OFICIALES", $FRMDELETECERTIFICACIONOFICIALES).val(),
                    OBSERVACION: $("#OBSERVACION", $FRMDELETECERTIFICACIONOFICIALES).val()
                };

                $.ajax({
                    type: "POST",
                    dataType: "json",
                    url: "/CertificacionOficialesAdmin/AjaxDeleteCertificacionOficiales",
                    data: objData,
                    beforeSend: function () {
                        bloquoteObject();
                    },
                    success: function (data) {
                        if (!data.Rpta) {
                            showErrorModelState("frmDeleteCertificacionOficiales", data.Errors);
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