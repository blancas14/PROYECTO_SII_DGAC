$(function () {
    $FRMSAVEESTSECCIONDIMENSION = $("#frmSaveEstSeccionDimension");


    $("#XIDS_CRITERIO_EVALUACION_PVE", $FRMSAVEESTSECCIONDIMENSION).css("width", "100%").kendoMultiSelect();

    $("#frmSaveEstSeccionDimension").submit(function (e) {
        e.preventDefault();

        var formData = new FormData();
        formData.append("XID_EST_SECCION_DIMENSION", $("#XID_EST_SECCION_DIMENSION", this).val());
        formData.append("XID_ESTRUCTURA_SECCION_PVE", $("#XID_ESTRUCTURA_SECCION_PVE", this).val());
        formData.append("XID_DIM_EVALUACION_PVE", $("#XID_DIM_EVALUACION_PVE", this).val());
        formData.append("FLG_ESTADO", $("#FLG_ESTADO", this).is(":checked"));

        $.each($("#XIDS_CRITERIO_EVALUACION_PVE", this).data("kendoMultiSelect").value(), function (key, value) {
            formData.append("XIDS_CRITERIO_EVALUACION_PVE", value);

        });

        $.ajax({
            type: "POST",
            dataType: "json",
            url: "/PveEstSeccionDimension/AjaxSaveEstSeccionDimension",
            processData: false,
            contentType: false,
            data: formData,
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                if (!data.Rpta) {
                    showErrorModelState("frmSaveEstSeccionDimension", data.Errors);
                } else {
                    buildPartialEstSeccionDimension();
                    $("#contenedor").modal("hide");
                }
                desbloqObject();
            }
        });
    });
});