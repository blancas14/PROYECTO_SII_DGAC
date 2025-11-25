$(function () {
    $FRMSAVEESTRUCTURASECCIONPVE = $("#frmSaveEstructuraSeccionPve");

    $("#ENUNCIADO", $FRMSAVEESTRUCTURASECCIONPVE).kendoEditor({
        tools: [
            "bold",
            "italic",
            "underline",
            "strikethrough",
            "justifyLeft",
            "justifyCenter",
            "justifyRight",
            "justifyFull",
            "insertUnorderedList",
            "insertOrderedList",
            "indent",
            "outdent",
            "subscript",
            "superscript",
            "createTable",
            "addRowAbove",
            "addRowBelow",
            "addColumnLeft",
            "addColumnRight",
            "deleteRow",
            "deleteColumn",
            "viewHtml",
            "formatting",
            "cleanFormatting",
            "fontName",
            "fontSize",
            "foreColor",
            "backColor"
        ]
    });

    $("input[name=ID_TIPO_ARCHIVO_PVE]", $FRMSAVEESTRUCTURASECCIONPVE).change(function () {
        $(this).parents(".form-group")
            .find(".input-group-btn")
            .find("button")
            .attr("data-url", "/PveFileServer/FileManager?INPUT_TARGET=URL_MULTIMEDIA_ENUNCIADO&OUTPUT_TARGET=frmSaveEstructuraSeccionPve&ID_TIPO_ARCHIVO_PVE=" + this.value);
    });

    $("#frmSaveEstructuraSeccionPve").submit(function (e) {
        e.preventDefault();

        var formData = new FormData();
        formData.append("XID_ESTRUCTURA_SECCION_PVE", $("#XID_ESTRUCTURA_SECCION_PVE", this).val());
        formData.append("XID_ESTRUCTURA_PARTE_PVE", $("#XID_ESTRUCTURA_PARTE_PVE", this).val());
        formData.append("DESCRIPCION", $("#DESCRIPCION", this).val());
        formData.append("ENUNCIADO", $("#ENUNCIADO", this).data("kendoEditor").value());
        formData.append("URL_MULTIMEDIA_ENUNCIADO", $("#URL_MULTIMEDIA_ENUNCIADO", this).val());
        formData.append("URL_AUDIO_ENUNCIADO", $("#URL_AUDIO_ENUNCIADO", this).val());
        formData.append("FLG_ESTADO", $("#FLG_ESTADO", this).is(":checked"));

        $.ajax({
            type: "POST",
            dataType: "json",
            url: "/PveEstructuraSeccion/AjaxSaveEstructuraSeccionPve",
            processData: false,
            contentType: false,
            data: formData,
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                if (!data.Rpta) {
                    showErrorModelState("frmSaveEstructuraSeccionPve", data.Errors);
                } else {
                    buildPartialEstructuraPartePve();
                    $("#contenedor").modal("hide");
                }
                desbloqObject();
            }
        });
    });

    $("#contenedor").on("hidden.bs.modal", function (e) {
        $(this).find("audio").each(function () {
            this.pause();
            this.currentTime = 0;
        });
        $(this).find("video").each(function () {
            this.pause();
            this.currentTime = 0;
        });
    });
});