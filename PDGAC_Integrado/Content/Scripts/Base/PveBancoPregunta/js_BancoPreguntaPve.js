$(function () {
    $FRMSAVEBANCOPREGUNTAPVE = $("#frmSaveBancoPreguntaPve");

    $("#XID_TEMA_PVE", $FRMSAVEBANCOPREGUNTAPVE).css("width", "100%").kendoComboBox({
        filter: "contains",
        dataTextField: "DESCRIPCION",
        dataValueField: "XID_TEMA_PVE",
        change: function (e) {
            (this.select() == -1) && this.value("");
        }
    });

    $("#RPTA_CORRECTA", $FRMSAVEBANCOPREGUNTAPVE).css("width", "100%").kendoDropDownList();

    $("#btnDeleteFotografiaBancoPreguntaPve").click(function (e) {
        e.preventDefault();
        $(this).parent("div").hide();
        $("#FLG_REMOVER_FOTOGRAFIA", $FRMSAVEBANCOPREGUNTAPVE).val(true);
    });

    $("#frmSaveBancoPreguntaPve").submit(function (e) {
        e.preventDefault();

        var formData = new FormData();
        formData.append("XID_BANCO_PREGUNTA_PVE", $("#XID_BANCO_PREGUNTA_PVE", this).val());
        formData.append("XID_TEMA_PVE", $("#XID_TEMA_PVE", this).val());
        formData.append("COD_PREGUNTA", $("#COD_PREGUNTA", this).val());
        formData.append("DESCRIPCION", $("#DESCRIPCION", this).val());
        formData.append("OPCION_A", $("#OPCION_A", this).val());
        formData.append("OPCION_B", $("#OPCION_B", this).val());
        formData.append("OPCION_C", $("#OPCION_C", this).val());
        formData.append("OPCION_D", $("#OPCION_D", this).val());
        formData.append("RPTA_CORRECTA", $("#RPTA_CORRECTA", this).val());
        //formData.append("PUNTAJE", $("#PUNTAJE", this).val());
        formData.append("XURL_FOTOGRAFIA", $("#XURL_FOTOGRAFIA", this)[0].files[0]);
        formData.append("FLG_ESTADO", $("#FLG_ESTADO", this).is(":checked"));
        formData.append("FLG_REMOVER_FOTOGRAFIA", $("#FLG_REMOVER_FOTOGRAFIA", this).val());
        formData.append("URL_FOTOGRAFIA", $("#URL_FOTOGRAFIA", this).val());

        $.ajax({
            type: "POST",
            dataType: "json",
            url: "/PveBancoPregunta/AjaxSaveBancoPreguntaPve",
            processData: false, 
            contentType: false,
            data: formData,
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                if (!data.Rpta) {
                    showErrorModelState("frmSaveBancoPreguntaPve", data.Errors);
                } else {
                    buildGridBancoPreguntaPve();
                    $("#contenedor").modal('hide');
                }
                desbloqObject();
            }
        });
    });
});