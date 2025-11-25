$(function () {
    $FRMSAVEARCHIVOEXAMENPVE = $("#frmSaveArchivoExamenPve");

    $("#XURL_ARCHIVO", $FRMSAVEARCHIVOEXAMENPVE).fileinput({
        language: "es",
        uploadUrl: "/PveFileServer/AjaxSaveArchivoExamenPve",
        showUpload: false,
        showCaption: true,
        enableResumableUpload: true,
        maxFileSize: 5000000,
        maxFileCount: 50,
        layoutTemplates: {
            actionUpload: "",
            actionZoom: ""
        },
        allowedFileExtensions: ["pdf", "jpg", "jpeg", "png", "mp3", "mp4", "rar", "zip"]
    });

    $("#frmSaveArchivoExamenPve").submit(function (e) {
        e.preventDefault();

        var files = $("#XURL_ARCHIVO", this).files();
        var errors = [];
        var type = 0;
        var total = 0;

        if (files.length > 0) {
            bloquoteObject();

            $.each(files, function (index, value) {
                switch (value.type) {
                    case "audio/mpeg":
                        type = 5;
                        break;
                    case "video/mp4":
                        type = 4;
                        break;
                    case "image/png":
                        type = 3;
                        break;
                    case "image/jpeg":
                        type = 3;
                        break;
                    default:
                        type = 2;
                        break;
                }

                var formData = new FormData();
                formData.append("XID_ARCHIVO_EXAMEN_PVE", $("#XID_ARCHIVO_EXAMEN_PVE", $FRMSAVEARCHIVOEXAMENPVE).val());
                formData.append("ID_TIPO_ARCHIVO_PVE", type);
                formData.append("XP_ID_ARCHIVO_EXAMEN_PVE", $("#XP_ID_ARCHIVO_EXAMEN_PVE", $FRMSAVEARCHIVOEXAMENPVE).val());
                formData.append("DESCRIPCION", value.name);
                formData.append("TAMANO", value.size);
                formData.append("URL_ARCHIVO", $("#URL_ARCHIVO", $FRMSAVEARCHIVOEXAMENPVE).val());
                formData.append("XURL_ARCHIVO", value);

                $.ajax({
                    type: "POST",
                    dataType: "json",
                    url: "/PveFileServer/AjaxSaveArchivoExamenPve",
                    processData: false,
                    contentType: false,
                    data: formData,
                    //beforeSend: function () {
                    //    bloquoteObject();
                    //},
                    success: function (data) {
                        total += 1;
                        if (!data.Rpta) {
                            errors.push(data.Errors);
                        }
                        if (total == files.length) {
                            if (errors.length > 0) {
                                listShowErrorModelState("frmSearchArchivoExamenPve", errors);
                            } else {
                                $("#frmSearchArchivoExamenPve").find("#divError").hide();
                            }
                            buildGridArchivoExamenPve();
                            buildPartialArchivoExamenPve();
                            $("#contenedor").modal("hide");
                            desbloqObject();
                        }
                    }
                });
            });
        }
    });
});