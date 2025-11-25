$(function () {
    $FRMSAVEEXAMENCOMLINGPVE = $("#frmSaveExamenComlingPve");

    $("#XID_ESTRUCTURA_EXAMEN_PVE", $FRMSAVEEXAMENCOMLINGPVE).css("width", "100%").kendoComboBox({
        filter: "contains",
        dataTextField: "DESCRIPCION",
        dataValueField: "XID_ESTRUCTURA_EXAMEN_PVE",
        change: function (e) {
            (this.select() == -1) && this.value("");
        }
    });

    $("#XID_TIPO_LICENCIA", $FRMSAVEEXAMENCOMLINGPVE).css("width", "100%").kendoMultiSelect({
        filter: "contains"
    });

    $("#frmSaveExamenComlingPve").submit(function (e) {
        e.preventDefault();

        var formData = new FormData;
        formData.append("XID_EXAMEN_COMLING_PVE", $("#XID_EXAMEN_COMLING_PVE", this).val());
        formData.append("DESCRIPCION", $("#DESCRIPCION", this).val());
        formData.append("ID_LENGUAJE_EXAMEN_PVE", $('[name="ID_LENGUAJE_EXAMEN_PVE"]:checked', this).val());
        formData.append("XID_ESTRUCTURA_EXAMEN_PVE", $("#XID_ESTRUCTURA_EXAMEN_PVE", this).data("kendoComboBox").value());
        formData.append("FLG_ESTADO", $("#FLG_ESTADO", this).is(":checked"));

        $.each($("#XID_TIPO_LICENCIA", this).data("kendoMultiSelect").value(), function (key, value) {
            formData.append("XID_TIPO_LICENCIA", value);
        });

        $.ajax({
            type: "POST",
            dataType: "json",
            url: "/PveExamenComling/AjaxSaveExamenComlingPve",
            contentType: false,
            processData: false,
            data: formData,
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                if (!data.Rpta) {
                    showErrorModelState("frmSaveExamenComlingPve", data.Errors);
                } else {
                    buildGridExamenComlingPve();
                    $("#contenedor").modal("hide");
                }
                desbloqObject();
            }
        });
    });
});