$(function () {
    $(".chkCriteria").change(function () {
        var uid = $(this).data("target");
        var textarea = $('textarea[data-uid="' + uid + '"]');
        if ($(this).is(":checked")) {
            textarea.prop("disabled", false); 
        } else {
            textarea.prop("disabled", true);
            textarea.val(""); 
        }
    });

    $(".chkCriteria2").change(function () {
        var uid = $(this).data("target");
        var textarea = $('textarea[data-uid="' + uid + '"]');
        if ($(this).val()) {
            textarea.prop("disabled", false);
        } else {
            textarea.prop("disabled", true);
            textarea.val("");
        }
    });

    $("#frmSaveRatingForm").submit(function (e) {
        e.preventDefault();

        $("#COMPRENSION", this).val((Math.floor(Math.random() * (2)) + 3) + "+");

        var objData = {
            XID_EVALUACION_COMLING_PVE: $("#XID_EVALUACION_COMLING_PVE", this).val(),
            PRONUNCIACION: $("#PRONUNCIACION", this).val(),
            ESTRUCTURA: $("#ESTRUCTURA", this).val(),
            VOCABULARIO: $("#VOCABULARIO", this).val(),
            FLUIDEZ: $("#FLUIDEZ", this).val(),
            COMPRENSION: $("#COMPRENSION", this).val(),
            INTERACCIONES: $("#INTERACCIONES", this).val(),
            RESULTADO_FINAL: $("#RESULTADO_FINAL", this).val(),
        };

        bootbox.confirm('<h3>¿Está seguro de que desea guardar este registro?</h3>', function (result) {
            if (result) {
                $.ajax({
                    type: "POST",
                    dataType: "json",
                    url: "/PveEvaluacionComling/AjaxSaveRatingFormComlingPve",
                    data: objData,
                    beforeSend: function () {
                        bloquoteObject();
                    },
                    success: function (data) {
                        if (!data.Rpta) {
                            showErrorModelState("frmSaveRatingForm", data.Errors);
                        } else {
                            $(location).prop("href", "/PveEvaluacionComling/Index")
                            $("#contenedor").modal("hide");
                        }
                        desbloqObject();
                    }
                });
            }
        });
    });
});