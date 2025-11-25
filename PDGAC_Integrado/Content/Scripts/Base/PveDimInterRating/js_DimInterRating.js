$(function () {
    $FRMSAVEDIMINTERRATING = $("#frmSaveDimInterRating");

    $("#XIDS_CRITERIO_EVALUACION_PVE", $FRMSAVEDIMINTERRATING).css("width", "100%").kendoMultiSelect({
        filter: "contains"
    });

    $("#frmSaveDimInterRating").submit(function (e) {
        e.preventDefault();

        var formData = new FormData;
        formData.append("XID_DIM_INTER_RATING", $("#XID_DIM_INTER_RATING", this).val());

        $.each($("#XIDS_CRITERIO_EVALUACION_PVE", this).data("kendoMultiSelect").value(), function (key, value) {
            formData.append("XIDS_CRITERIO_EVALUACION_PVE", value);
        });

        $.ajax({
            type: "POST",
            dataType: "json",
            url: "/PveDimInterRating/AjaxSaveDimInterRating",
            contentType: false,
            processData: false,
            data: formData,
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                if (!data.Rpta) {
                    showErrorModelState("frmSaveDimInterRating", data.Errors);
                } else {
                    buildPartialInterRatingPve();
                    $("#contenedor").modal("hide");
                }
                desbloqObject();
            }
        });
    });
});