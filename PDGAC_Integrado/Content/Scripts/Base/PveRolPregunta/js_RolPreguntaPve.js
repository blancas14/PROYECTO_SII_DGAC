$(function () {
    $("#frmSaveRolPreguntaPve").submit(function (e) {
        e.preventDefault();

        var formData = new FormData();
        formData.append("XID_ROL_PREGUNTA_PVE", $("#XID_ROL_PREGUNTA_PVE", this).val());
        formData.append("COD_ROL_PREGUNTA", $("#COD_ROL_PREGUNTA", this).val());
        formData.append("DESCRIPCION", $("#DESCRIPCION", this).val());
        formData.append("URL_IMAGEN", $("#URL_IMAGEN", this).val());
        formData.append("XURL_IMAGEN", $("#XURL_IMAGEN", this).files(0));
        formData.append("FLG_ESTADO", $("#FLG_ESTADO", this).is(":checked"));
        
        $.ajax({
            type: "POST",
            dataType: "json",
            url: "/PveRolPregunta/AjaxSaveRolPreguntaPve",
            processData: false,
            contentType: false,
            data: formData,
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                if (!data.Rpta) {
                    showErrorModelState("frmSaveRolPreguntaPve", data.Errors);
                } else {
                    buildGridRolPreguntaPve();
                    $("#contenedor").modal("hide");
                }
                desbloqObject();
            }
        });
    });
});