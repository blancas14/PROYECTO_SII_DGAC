$(function () {
    $FRMSAVEPREGUNTARPASPVE = $("#frmSavePreguntaRPASPve");

    $("#XID_TEMA_RPAS_PVE", $FRMSAVEPREGUNTARPASPVE).css("width", "100%").kendoComboBox({
        filter: "contains",
        dataTextField: "DESCRIPCION",
        dataValueField: "XID_TEMA_RPAS_PVE",
        change: function (e) {
            (this.select() == -1) && this.value("");
        }
    });

    $("input[name=ID_TIPO_PREGUNTA_PVE]", $FRMSAVEPREGUNTARPASPVE).change(function () {
        if ($(this).val() == 1) {
            $("#opcionUnica").collapse("show");
            $("#dicotomica").collapse("hide");
        } else {
            $("#opcionUnica").collapse("hide");
            $("#dicotomica").collapse("show");
        }
    });

    $("#RPTA_CORRECTA_1", $FRMSAVEPREGUNTARPASPVE).css("width", "100%").kendoDropDownList();
    $("#RPTA_CORRECTA_2", $FRMSAVEPREGUNTARPASPVE).css("width", "100%").kendoDropDownList();

    $("#frmSavePreguntaRPASPve").submit(function (e) {
        e.preventDefault();

        var tipo = $("input[name=ID_TIPO_PREGUNTA_PVE]:checked").val();

        var formData = new FormData();
        formData.append("XID_PREGUNTA_RPAS_PVE", $("#XID_PREGUNTA_RPAS_PVE", this).val());
        formData.append("XID_TEMA_RPAS_PVE", $("#XID_TEMA_RPAS_PVE", this).val());
        formData.append("ID_TIPO_PREGUNTA_PVE", $("input[name=ID_TIPO_PREGUNTA_PVE]:checked").val(),);
        formData.append("COD_PREGUNTA_RPAS", $("#COD_PREGUNTA_RPAS", this).val());
        formData.append("DESCRIPCION", $("#DESCRIPCION", this).val());
        formData.append("OPCION_A", $("#OPCION_A", this).val());
        formData.append("OPCION_B", $("#OPCION_B", this).val());
        formData.append("OPCION_C", $("#OPCION_C", this).val());
        formData.append("OPCION_D", $("#OPCION_D", this).val());
        formData.append("RPTA_CORRECTA", $("#RPTA_CORRECTA_" + tipo, this).val());
        formData.append("FLG_ESTADO", $("#FLG_ESTADO", this).is(":checked"));

        $.ajax({
            type: "POST",
            dataType: "json",
            url: "/PveBancoPreguntaRPAS/AjaxSavePreguntaRPASPve",
            processData: false, 
            contentType: false,
            data: formData,
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                if (!data.Rpta) {
                    showErrorModelState("frmSavePreguntaRPASPve", data.Errors);
                } else {
                    buildGridPreguntaRPASPve();
                    $("#contenedor").modal('hide');
                }
                desbloqObject();
            }
        });
    });
});