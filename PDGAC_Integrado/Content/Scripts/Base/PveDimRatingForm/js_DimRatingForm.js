$(function () {
    $FRMSAVEDIMRATINGFORM = $("#frmSaveDimRatingForm");

    $("#XIDS_CRITERIO_EVALUACION_PVE", $FRMSAVEDIMRATINGFORM).css("width", "100%").kendoMultiSelect({
        filter: "contains"
    });

    $("#frmSaveDimRatingForm").submit(function (e) {
        e.preventDefault();

        var formData = new FormData;
        formData.append("XID_DIM_RATING_FORM", $("#XID_DIM_RATING_FORM", this).val());

        $.each($("#XIDS_CRITERIO_EVALUACION_PVE", this).data("kendoMultiSelect").value(), function (key, value) {
            formData.append("XIDS_CRITERIO_EVALUACION_PVE", value);
        });

        $.ajax({
            type: "POST",
            dataType: "json",
            url: "/PveDimRatingForm/AjaxSaveDimRatingForm",
            contentType: false,
            processData: false,
            data: formData,
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                if (!data.Rpta) {
                    showErrorModelState("frmSaveDimRatingForm", data.Errors);
                } else {
                    buildPartialSeccionRatingForm();
                    $("#contenedor").modal("hide");
                }
                desbloqObject();
            }
        });
    });
});