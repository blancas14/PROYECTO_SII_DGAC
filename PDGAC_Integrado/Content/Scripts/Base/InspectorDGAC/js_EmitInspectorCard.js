$(function () {
    $FRMSAVEINSPECTORCARD = $("#frmSaveInspectorCard");

    $("#cropimage", $FRMSAVEINSPECTORCARD).cropbox({
        width: 160,
        height: 248,
        label: "Clic para arrastrar"
    }, function () {
        $("#FLG_RECORTADO", $FRMSAVEINSPECTORCARD).val((this.result.cropW == 160 && this.result.cropH == 248 ? "1" : ""));
    });

    $("#ID_TRAMITE_INSPECTOR_CARD", $FRMSAVEINSPECTORCARD).css("width", "100%").kendoDropDownList({
        dataTextField: "DESCRIPCION",
        dataValueField: "ID_TRAMITE_INSPECTOR_CARD"
    });

    var start = $("#XFECHA_EMISION", $FRMSAVEINSPECTORCARD).css("max-width", "100%").kendoDatePicker({
        change: function () {
            var startDate = start.value();
            var endDate = end.value();

            if (startDate) {
                startDate = new Date(startDate);
                startDate.setDate(startDate.getDate());
                end.min(startDate);
            } else if (endDate) {
                start.max(new Date(endDate));
            } else {
                endDate = new Date();
                start.max(endDate);
                end.min(endDate);
            }
        }
    }).data("kendoDatePicker");

    var end = $("#XFECHA_VIGENCIA", $FRMSAVEINSPECTORCARD).css("max-width", "100%").kendoDatePicker({
        change: function () {
            var endDate = end.value();
            var startDate = start.value();

            if (endDate) {
                endDate = new Date(endDate);
                endDate.setDate(endDate.getDate());
                start.max(endDate);
            } else if (startDate) {
                end.min(new Date(startDate));
            } else {
                endDate = new Date();
                start.max(endDate);
                end.min(endDate);
            }
        }
    }).data("kendoDatePicker");

    start.max(end.value());
    end.min(start.value());

    $("#XURL_FOTOGRAFIA", $FRMSAVEINSPECTORCARD).change(function (e) {
        var file = e.target.files[0];
        if (file) {
            var reader = new FileReader();
            reader.onload = function (e) {
                $("#cropimage", $FRMSAVEINSPECTORCARD).data("cropbox").remove();
                $("#cropimage", $FRMSAVEINSPECTORCARD).prop("src", e.target.result);
                $("#cropimage", $FRMSAVEINSPECTORCARD).cropbox({
                    width: 160,
                    height: 248,
                    label: "Clic para arrastrar"
                });
            }
            reader.readAsDataURL(file);
            $("#URL_FOTOGRAFIA", $FRMSAVEINSPECTORCARD).val(file.name.split('\\').pop());
        }
    });

    $("#frmSaveInspectorCard").submit(function (e) {
        e.preventDefault();

        var crop = $("#cropimage", this).data("cropbox");

        var formData = new FormData;
        formData.append("XID_INSPECTOR_CARD", $("#XID_INSPECTOR_CARD", this).val());
        formData.append("XID_INSPECTOR_DGAC", $("#XID_INSPECTOR_DGAC", this).val());
        formData.append("APELLIDO_PATERNO", $("#APELLIDO_PATERNO", this).val());
        formData.append("APELLIDO_MATERNO", $("#APELLIDO_MATERNO", this).val());
        formData.append("NOMBRES", $("#NOMBRES", this).val()); 
        formData.append("TIPO_DOCUMENTO", $("#TIPO_DOCUMENTO", this).val());
        formData.append("NUMERO_DOCUMENTO", $("#NUMERO_DOCUMENTO", this).val());
        formData.append("COORDINACION_TECNICA", $("#COORDINACION_TECNICA", this).val());
        formData.append("DIRECCION_MTC", $("#DIRECCION_MTC", this).val());
        formData.append("NUMERO_RESOLUCION", $("#NUMERO_RESOLUCION", this).val());
        formData.append("XFECHA_EMISION", $("#XFECHA_EMISION", this).val());
        formData.append("XFECHA_VIGENCIA", $("#XFECHA_VIGENCIA", this).val());
        formData.append("URL_FOTOGRAFIA", $("#URL_FOTOGRAFIA", this).val());
        formData.append("XURL_FOTOGRAFIA", ($("#XURL_FOTOGRAFIA", this).files(0) || !$("#FLG_RECORTADO", this).val()) ? new File([crop.getBlob()], $("#URL_FOTOGRAFIA", this).val()) : null);
        formData.append("DIRECTOR", $("#DIRECTOR", this).val());
        formData.append("CARGO_DIRECTOR", $("#CARGO_DIRECTOR", this).val());
        formData.append("DNI_DIRECTOR", $("#DNI_DIRECTOR", this).val());
        formData.append("URL_FIRMA_DIRECTOR", $("#URL_FIRMA_DIRECTOR", this).val());
        formData.append("CPO", $("#CPO", this).val());
        formData.append("CARGO_CPO", $("#CARGO_CPO", this).val());
        formData.append("DNI_CPO", $("#DNI_CPO", this).val());
        formData.append("URL_FIRMA_CPO", $("#URL_FIRMA_CPO", this).val());
        formData.append("ID_TRAMITE_INSPECTOR_CARD", $("#ID_TRAMITE_INSPECTOR_CARD", this).val());

        bootbox.confirm('<i class="fa fa-exclamation"></i><h2>¿Está seguro de que desea guardar este registro?</h2>', function (result) {
            if (result) {
                $.ajax({
                    type: "POST",
                    dataType: "json",
                    url: "/InspectorDGAC/AjaxEmitInspectorCard",
                    contentType: false,
                    processData: false,
                    data: formData,
                    beforeSend: function () {
                        bloquoteObject();
                    },
                    success: function (data) {
                        if (!data.Rpta) {
                            showErrorModelState("frmSaveInspectorCard", data.Errors);
                        }
                        else {
                            $("#contenedor").modal("hide");
                        }
                        desbloqObject();
                    }
                });
            }
        });
    });
});