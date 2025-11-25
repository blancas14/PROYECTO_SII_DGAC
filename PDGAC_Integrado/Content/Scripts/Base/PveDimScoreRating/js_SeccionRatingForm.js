$(function () {
    $FRMSAVESECCIONRATINGFORM = $("#frmSaveSeccionRatingForm");

    $("#XIDS_DIM_EVALUACION_PVE_2", $FRMSAVESECCIONRATINGFORM).css("width", "100%").kendoMultiSelect({
        filter: "contains"
    });

    $("#frmSaveSeccionRatingForm").submit(function (e) {
        e.preventDefault();

        var formData = new FormData;
        formData.append("XID_SECCION_RATING_FORM", $("#XID_SECCION_RATING_FORM", this).val());
        formData.append("NOMBRE_PARTIAL_SCORE", $("#NOMBRE_PARTIAL_SCORE", this).val());
        formData.append("FLG_PARTIAL_SCORE", $("#FLG_PARTIAL_SCORE", this).is(":checked"));

        $.each($("#XIDS_DIM_EVALUACION_PVE_2", this).data("kendoMultiSelect").value(), function (key, value) {
            formData.append("XIDS_DIM_EVALUACION_PVE_2", value);
        });

        $.ajax({
            type: "POST",
            dataType: "json",
            url: "/PveDimScoreRating/AjaxSaveSeccionRatingForm",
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