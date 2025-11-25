$(function () {
    $FRMSAVEINTERRATINGPVE = $("#frmSaveInterRatingPve");

    $("#XIDS_DIM_EVALUACION_PVE", $FRMSAVEINTERRATINGPVE).css("width", "100%").kendoMultiSelect({
        filter: "contains"
    });

    $("#frmSaveInterRatingPve").submit(function (e) {
        e.preventDefault();

        var formData = new FormData;
        formData.append("XID_INTER_RATING_PVE", $("#XID_INTER_RATING_PVE", this).val());
        formData.append("XID_ESTRUCTURA_EXAMEN_PVE", $("#XID_ESTRUCTURA_EXAMEN_PVE", this).val());
        
        $.each($("#XIDS_DIM_EVALUACION_PVE", this).data("kendoMultiSelect").value(), function (key, value) {
            formData.append("XIDS_DIM_EVALUACION_PVE", value);
        });

        $.ajax({
            type: "POST",
            dataType: "json",
            url: "/PveInterRating/AjaxSaveInterRatingPve",
            contentType: false,
            processData: false,
            data: formData,
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                if (!data.Rpta) {
                    showErrorModelState("frmSaveInterRatingPve", data.Errors);
                } else {
                    buildPartialInterRatingPve();
                    $("#contenedor").modal("hide");
                }
                desbloqObject();
            }
        });
    });
});