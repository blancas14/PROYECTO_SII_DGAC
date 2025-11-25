$(function () {
    $FRMSAVEPERSONANATURALPVE = $("#frmSavePersonaNaturalPve");

    $("#XID_TIPO_DOCUMENTO", $FRMSAVEPERSONANATURALPVE).css("width", "100%").kendoDropDownList();

    $("#XID_PAIS", $FRMSAVEPERSONANATURALPVE).css("width", "100%").kendoComboBox({
        filter: "contains",
        dataTextField: "DESCRIPCION",
        dataValueField: "XID_PAIS",
        change: function (e) {
            (this.select() == -1) && this.value("");
        }
    });

    $("#XID_PERSONA_JURIDICA", $FRMSAVEPERSONANATURALPVE).css("width", "100%").kendoComboBox({
        filter: "contains",
        dataTextField: "DESCRIPCION",
        dataValueField: "XID_PERSONA_JURIDICA",
        change: function (e) {
            (this.select() == -1) && this.value("");
        }
    });

    $("#XURL_FOTOGRAFIA", $FRMSAVEPERSONANATURALPVE).change(function () {
        var file = this.files[0];
        if (file) {
            var reader = new FileReader();
            reader.onload = function (e) {
                $("#imgPreview").prop("src", e.target.result);
                $(".holder").show();
                $("#FLG_FOTOGRAFIA").hide();
            }
            reader.readAsDataURL(file);
        } else {
            $("#XURL_FOTOGRAFIA", $FRMSAVEPERSONANATURALPVE).val("");
            $(".holder").hide();
            $("#FLG_FOTOGRAFIA").show();
        }
    });

    $("#btnRemoveFotografiaPersonaNaturalPve").click(function (e) {
        e.preventDefault();
        $("#XURL_FOTOGRAFIA", $FRMSAVEPERSONANATURALPVE).val("");
        $(".holder").hide();
    });

    $("#btnDeleteFotografiaPersonaNaturalPve").click(function (e) {
        e.preventDefault();
        $(this).parent("div").hide();
        $("#FLG_REMOVER_FOTOGRAFIA", $FRMSAVEPERSONANATURALPVE).val(true);
    });

    $("#frmSavePersonaNaturalPve").submit(function (e) {
        e.preventDefault();

        var formData = new FormData();
        formData.append("XID_PERSONA_NATURAL_PVE", $("#XID_PERSONA_NATURAL_PVE", this).val());
        formData.append("XID_TIPO_DOCUMENTO", $("#XID_TIPO_DOCUMENTO", this).val());
        formData.append("NUMERO_DOCUMENTO", $("#NUMERO_DOCUMENTO", this).val());
        formData.append("APELLIDO_PATERNO", $("#APELLIDO_PATERNO", this).val());
        formData.append("APELLIDO_MATERNO", $("#APELLIDO_MATERNO", this).val());
        formData.append("NOMBRES", $("#NOMBRES", this).val());
        formData.append("FECHA_NACIMIENTO", $("#FECHA_NACIMIENTO", this).val());
        formData.append("XID_PAIS", $("#XID_PAIS", this).val());
        formData.append("DIRECCION", $("#DIRECCION", this).val());
        formData.append("TELEFONO", $("#TELEFONO", this).val());
        formData.append("CORREO", $("#CORREO", this).val());
        formData.append("XID_PERSONA_JURIDICA", $("#XID_PERSONA_JURIDICA", this).val());
        formData.append("XURL_FOTOGRAFIA", $("#XURL_FOTOGRAFIA", this)[0].files[0]);
        formData.append("FLG_ESTADO", $("#FLG_ESTADO", this).is(":checked"));
        formData.append("FLG_REMOVER_FOTOGRAFIA", $("#FLG_REMOVER_FOTOGRAFIA", this).val());
        formData.append("URL_FOTOGRAFIA", $("#URL_FOTOGRAFIA", this).val());

        $.ajax({
            type: "POST",
            dataType: "json",
            url: "/PveUsuario/AjaxSavePersonaNaturalPve",
            processData: false,
            contentType: false,
            data: formData,
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                if (!data.Rpta) {
                    showErrorModelState("frmSavePersonaNaturalPve", data.Errors);
                } else {
                    buildGridPersonaNaturalPve();
                    $("#contenedor").modal("hide");
                }
                desbloqObject();
            }
        });
    });
});