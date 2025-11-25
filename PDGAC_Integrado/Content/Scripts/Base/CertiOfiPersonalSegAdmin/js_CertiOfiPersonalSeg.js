$(function () {
    $FRMSAVECERTIOFIPERSONALSEG = $("#frmSaveCertiOfiPersonalSeg");

    $("#frmSaveCertiOfiPersonalSeg").submit(function (e) {
        e.preventDefault();
        bootbox.confirm('<h4 class="text-center"><strong>¿Está seguro de que desea continuar?</strong></h4>', function (result) {
            if (result) {
                var objData = {
                    XID_CERTI_OFI_PERSONAL_SEG: $("#XID_CERTI_OFI_PERSONAL_SEG", $FRMSAVECERTIOFIPERSONALSEG).val(),
                    XID_PERSONA_JURIDICA: $("#XID_PERSONA_JURIDICA", $FRMSAVECERTIOFIPERSONALSEG).val(),
                    OBSERVACION: $("#OBSERVACION", $FRMSAVECERTIOFIPERSONALSEG).val()
                };

                $.ajax({
                    type: "POST",
                    dataType: "json",
                    url: "/CertiOfiPersonalSegAdmin/AjaxSaveCertiOfiPersonalSeg",
                    data: objData,
                    beforeSend: function () {
                        bloquoteObject();
                    },
                    success: function (data) {
                        if (!data.Rpta) {
                            showErrorModelState("frmSaveCertiOfiPersonalSeg", data.Errors);
                        }
                        else {
                            buildGridCertiOfiPersonalSeg();
                            $("#contenedor").modal("hide");
                        }
                        desbloqObject();
                    }
                });
            }
        });
    });
});