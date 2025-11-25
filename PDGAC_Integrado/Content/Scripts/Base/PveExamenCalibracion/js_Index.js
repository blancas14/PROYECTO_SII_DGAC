$(function () {
    $("#frmSearchExamenCalibracionPve").submit(function (e) {
        e.preventDefault();

        var objData = {
            DESCRIPCION: $("#DESCRIPCION", this).val(),
            CONTENIDO: $("#CONTENIDO", this).val(),
            NRO_TOTAL_PREGUNTA: $("#NRO_TOTAL_PREGUNTA", this).val(),
            NRO_MAX_INTENTO: $("#NRO_MAX_INTENTO", this).val(),
            NOTA_APROBATORIA: $("#NOTA_APROBATORIA", this).val()
        };

        bootbox.confirm({
            message: '<i class="fa fa-exclamation"></i><h2>Are you sure you want to save this record?</h2>',
            buttons: {
                confirm: {
                    label: "Accept",
                    className: "btn-primary"
                },
                cancel: {
                    label: "Cancel",
                    className: "btn-default"
                }
            },
            callback: function (result) {
                if (result) {
                    $.ajax({
                        type: "POST",
                        dataType: "json",
                        url: "/PveExamenCalibracion/AjaxSaveExamenCalibracionPve",
                        data: objData,
                        beforeSend: function () {
                            bloquoteObject();
                        },
                        success: function (data) {
                            if (!data.Rpta) {
                                showErrorModelState("frmSearchExamenCalibracionPve", data.Errors);
                            } else {
                                $("#frmSearchExamenCalibracionPve").find(".form-group").removeClass("has-error");
                                $("#divError").hide();
                                addKendoMessage("upload-success", "successTemplate", "", "Saved successfully");
                            }
                            desbloqObject();
                        }
                    });
                }
            }
        });
    });
});