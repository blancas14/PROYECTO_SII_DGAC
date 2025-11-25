$(function () {
    $FRMSAVEMODELORPAS = $("#frmSaveModeloRpas");

    $("#XID_MARCA_RPAS", $FRMSAVEMODELORPAS).css("width", "100%").kendoComboBox({
        filter: "contains",
        dataTextField: "DESCRIPCION",
        dataValueField: "XID_MARCA_RPAS",
        change: function (e) {
            (this.select() == -1) && this.value("");
        }
    });

    $("#XID_PAIS", $FRMSAVEMODELORPAS).css("width", "100%").kendoComboBox({
        filter: "contains",
        dataTextField: "DESCRIPCION",
        dataValueField: "XID_PAIS",
        change: function (e) {
            (this.select() == -1) && this.value("");
        }
    });

    $("#XID_TIPO_MOTOR_RPAS", $FRMSAVEMODELORPAS).css("width", "100%").kendoComboBox({
        filter: "contains",
        dataTextField: "DESCRIPCION",
        dataValueField: "XID_TIPO_MOTOR_RPAS",
        change: function (e) {
            (this.select() == -1) && this.value("");
        }
    });

    $("#CANT_MOTOR").kendoNumericTextBox({
        format: "#",
        min: 0,
        decimals: 0,
        restrictDecimals: true
    });

    $("#FRECUENCIA").kendoNumericTextBox({
        format: "#.00 GHz",
        min: 0,
        decimals: 2
    });

    $("#PESO_MAX_DESPEGUE").kendoNumericTextBox({
        format: "#.000 Kg",
        min: 0,
        decimals: 3
    });

    $("#MIN_AUTONOMIA").kendoNumericTextBox({
        format: "# min.",
        min: 0,
        decimals: 0,
        restrictDecimals: true
    });

    $('[data-toggle="file"]').change(function (e) {
        var file = e.target.files[0];
        var target = $(this).data("target");
        if ($.isEmptyObject(file)) {
            $(target).val("");
        } else {
            $(target).val(file.name.split('\\').pop());
        }
    });

    $("#frmSaveModeloRpas").submit(function (e) {
        e.preventDefault();

        var formData = new FormData;
        formData.append("XID_MODELO_RPAS", $("#XID_MODELO_RPAS", this).val());
        formData.append("DESCRIPCION", $("#DESCRIPCION", this).val());
        formData.append("XID_PAIS", $("#XID_PAIS", this).val());
        formData.append("XID_MARCA_RPAS", $("#XID_MARCA_RPAS", this).val());
        formData.append("XID_TIPO_MOTOR_RPAS", $("#XID_TIPO_MOTOR_RPAS", this).val());
        formData.append("CANT_MOTOR", $("#CANT_MOTOR", this).val());
        formData.append("FRECUENCIA", $("#FRECUENCIA", this).val());
        formData.append("PESO_MAX_DESPEGUE", $("#PESO_MAX_DESPEGUE", this).val());
        formData.append("MIN_AUTONOMIA", $("#MIN_AUTONOMIA", this).val());
        formData.append("NOM_MAN_OPERACION", $("#NOM_MAN_OPERACION", this).val());
        formData.append("XURL_MAN_OPERACION", $("#XURL_MAN_OPERACION", this).files(0));
        formData.append("URL_MAN_OPERACION", $("#URL_MAN_OPERACION", this).val());
        formData.append("FLG_ESTADO", $("#FLG_ESTADO", this).val());
        
        $.ajax({
            type: "POST",
            dataType: "json",
            url: "/ModeloRpas/AjaxSaveModeloRpas",
            contentType: false,
            processData: false,
            data: formData,
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                if (!data.Rpta) {
                    showErrorModelState("frmSaveModeloRpas", data.Errors);
                } else {
                    buildGridModeloRpas();
                    $("#contenedor").modal("hide");
                }
                desbloqObject();
            }
        });
    });
});