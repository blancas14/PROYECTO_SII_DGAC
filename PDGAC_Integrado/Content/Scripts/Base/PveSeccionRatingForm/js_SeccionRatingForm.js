$(function () {
    $FRMSAVESECCIONRATINGFORM = $("#frmSaveSeccionRatingForm");

    $("#XIDS_DIM_EVALUACION_PVE", $FRMSAVESECCIONRATINGFORM).css("width", "100%").kendoMultiSelect({
        filter: "contains"
    });

    $("input[name=FLG_PARTIAL_SCORE]", $FRMSAVESECCIONRATINGFORM).change(function () {
        $("#divPartialScore").toggle(this.checked);
    });

    $("#frmSaveSeccionRatingForm").submit(function (e) {
        e.preventDefault();

        var formData = new FormData;
        formData.append("XID_SECCION_RATING_FORM", $("#XID_SECCION_RATING_FORM", this).val());
        formData.append("FLG_COMENTARIO", $("#FLG_COMENTARIO", this).is(":checked"));
        formData.append("FLG_PARTIAL_SCORE", $("#FLG_PARTIAL_SCORE", this).is(":checked"));
        formData.append("NOMBRE_PARTIAL_SCORE", $("#NOMBRE_PARTIAL_SCORE", this).val());
        formData.append("FLG_ESTADO", $("#FLG_ESTADO", this).is(":checked"));

        $.each($("#XIDS_DIM_EVALUACION_PVE", this).data("kendoMultiSelect").value(), function (key, value) {
            formData.append("XIDS_DIM_EVALUACION_PVE", value);
        });

        $.ajax({
            type: "POST",
            dataType: "json",
            url: "/PveSeccionRatingForm/AjaxSaveSeccionRatingForm",
            contentType: false,
            processData: false,
            data: formData,
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                if (!data.Rpta) {
                    showErrorModelState("frmSaveSeccionRatingForm", data.Errors);
                } else {
                    buildPartialSeccionRatingForm();
                    $("#contenedor").modal("hide");
                }
                desbloqObject();
            }
        });
    });
});