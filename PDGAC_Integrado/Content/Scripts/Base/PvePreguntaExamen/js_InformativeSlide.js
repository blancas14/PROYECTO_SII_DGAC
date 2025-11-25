$(function () {
    $FRMSAVEPREGUNTAEXAMENPVE = $("#frmSavePreguntaExamenPve");

    //var currentTarget = null;

    //buildGridPartePreguntaExamen();

    $("#ENUNCIADO", $FRMSAVEPREGUNTAEXAMENPVE).kendoEditor({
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

    $("input[name=ID_TIPO_ARCHIVO_PVE]", $FRMSAVEPREGUNTAEXAMENPVE).change(function () {
        $(this).parents(".form-group")
            .find(".input-group-btn")
            .find("button")
            .attr("data-url", "/PveFileServer/FileManager?INPUT_TARGET=URL_MULTIMEDIA_ENUNCIADO&OUTPUT_TARGET=frmSavePreguntaExamenPve&ID_TIPO_ARCHIVO_PVE=" + this.value);
    });

    //$(".cancel", $FRMSAVEPREGUNTAEXAMENPVE).click(function (e) {
    //    e.preventDefault();
    //    clearInputs("tabRegistroPregunta");
    //    currentTarget = null;
    //});

    //$(".save", $FRMSAVEPREGUNTAEXAMENPVE).click(function (e) {
    //    e.preventDefault();
    //    var grid = $("#gridPartePreguntaExamen").data("kendoGrid");
    //    var total = grid.dataSource.total();
    //    var validators = [
    //        { control: "MULTIMEDIA_ENUNCIADO", validators: ["required"] }
    //    ];
    //    if (validateInputs("tabRegistroPregunta", validators)) {
    //        if (currentTarget != null) {
    //            var dataItem = grid.dataItem(currentTarget);
    //            dataItem.set("XID_PARTE_PREGUNTA_EXAMEN", $("#XID_PARTE_PREGUNTA_EXAMEN", $FRMSAVEPREGUNTAEXAMENPVE).val());
    //            dataItem.set("XID_PREGUNTA_EXAMEN_PVE", $("#XID_PREGUNTA_EXAMEN_PVE", $FRMSAVEPREGUNTAEXAMENPVE).val());
    //            dataItem.set("MULTIMEDIA_ENUNCIADO", $("#MULTIMEDIA_ENUNCIADO", $FRMSAVEPREGUNTAEXAMENPVE).val());
    //            dataItem.set("URL_MULTIMEDIA_ENUNCIADO", $("#URL_MULTIMEDIA_ENUNCIADO", $FRMSAVEPREGUNTAEXAMENPVE).val());
    //            dataItem.set("ID_TIPO_ARCHIVO_PVE", $('input[name="ID_TIPO_ARCHIVO_PVE"]:checked', $FRMSAVEPREGUNTAEXAMENPVE).val());
    //        } else {
    //            if (total >= 1) {
    //                bootbox.alert("El formato solo admite un único registro.");
    //                return;
    //            }
    //            var dataItem = {
    //                XID_PARTE_PREGUNTA_EXAMEN: $("#XID_PARTE_PREGUNTA_EXAMEN", $FRMSAVEPREGUNTAEXAMENPVE).val(),
    //                XID_PREGUNTA_EXAMEN_PVE: $("#XID_PREGUNTA_EXAMEN_PVE", $FRMSAVEPREGUNTAEXAMENPVE).val(),
    //                MULTIMEDIA_ENUNCIADO: $("#MULTIMEDIA_ENUNCIADO", $FRMSAVEPREGUNTAEXAMENPVE).val(),
    //                URL_MULTIMEDIA_ENUNCIADO: $("#URL_MULTIMEDIA_ENUNCIADO", $FRMSAVEPREGUNTAEXAMENPVE).val(),
    //                ID_TIPO_ARCHIVO_PVE: $('input[name="ID_TIPO_ARCHIVO_PVE"]:checked', $FRMSAVEPREGUNTAEXAMENPVE).val()
    //            }
    //            grid.dataSource.add(dataItem);
    //        }

    //        currentTarget = null;

    //        clearInputs("tabRegistroPregunta");
    //    }
    //});

    //$("#gridPartePreguntaExamen").on("click", ".k-grid-edit-moment", function (e) {
    //    e.preventDefault();
    //    var grid = $("#gridPartePreguntaExamen").data("kendoGrid");
    //    var dataItem = grid.dataItem($(e.currentTarget).closest("tr"));

    //    $("#XID_PARTE_PREGUNTA_EXAMEN", $FRMSAVEPREGUNTAEXAMENPVE).val(dataItem.XID_PARTE_PREGUNTA_EXAMEN);
    //    $("#XID_PREGUNTA_EXAMEN_PVE", $FRMSAVEPREGUNTAEXAMENPVE).val(dataItem.XID_PREGUNTA_EXAMEN_PVE);
    //    $("#MULTIMEDIA_ENUNCIADO", $FRMSAVEPREGUNTAEXAMENPVE).val(dataItem.MULTIMEDIA_ENUNCIADO);
    //    $("#URL_MULTIMEDIA_ENUNCIADO", $FRMSAVEPREGUNTAEXAMENPVE).val(dataItem.URL_MULTIMEDIA_ENUNCIADO);
    //    $('input[name="ID_TIPO_ARCHIVO_PVE"][value="' + dataItem.ID_TIPO_ARCHIVO_PVE + '"]', $FRMSAVEPREGUNTAEXAMENPVE).prop("checked", true);

    //    var template = kendo.template($("#templateArchivoExamenPve").html());
    //    $("[data-for='URL_MULTIMEDIA_ENUNCIADO']", $FRMSAVEPREGUNTAEXAMENPVE).html(template({ URL_ARCHIVO: dataItem.URL_MULTIMEDIA_ENUNCIADO, DESCRIPCION: dataItem.MULTIMEDIA_ENUNCIADO, ID_TIPO_ARCHIVO_PVE: dataItem.ID_TIPO_ARCHIVO_PVE }));

    //    currentTarget = $(e.currentTarget).closest("tr");
    //});

    $("#frmSavePreguntaExamenPve").submit(function (e) {
        e.preventDefault();

        var formData = new FormData();
        formData.append("XID_PREGUNTA_EXAMEN_PVE", $("#XID_PREGUNTA_EXAMEN_PVE", this).val());
        formData.append("XID_VERSION_EXAMEN_PVE", $("#XID_VERSION_EXAMEN_PVE", this).val());
        formData.append("XID_ESTRUCTURA_PREGUNTA_PVE", $("#XID_ESTRUCTURA_PREGUNTA_PVE", this).val());
        formData.append("ID_FORMATO_PREGUNTA_PVE", $("#ID_FORMATO_PREGUNTA_PVE", this).val());
        formData.append("ENUNCIADO", $("#ENUNCIADO", this).data("kendoEditor").value());
        formData.append("URL_AUDIO_ENUNCIADO", $("#URL_AUDIO_ENUNCIADO", this).val());
        formData.append("URL_MULTIMEDIA_ENUNCIADO", $("#URL_MULTIMEDIA_ENUNCIADO", this).val());

        //$($("#gridPartePreguntaExamen").data("kendoGrid").dataSource.data()).each(function (key, value) {
        //    formData.append("List_Parte_Pregunta_Examen[" + key + "].XID_PARTE_PREGUNTA_EXAMEN", value.XID_PARTE_PREGUNTA_EXAMEN);
        //    formData.append("List_Parte_Pregunta_Examen[" + key + "].XID_PREGUNTA_EXAMEN_PVE", value.XID_PREGUNTA_EXAMEN_PVE);
        //    formData.append("List_Parte_Pregunta_Examen[" + key + "].NRO_PARTE_PREG", key + 1);
        //    formData.append("List_Parte_Pregunta_Examen[" + key + "].URL_MULTIMEDIA_ENUNCIADO", value.URL_MULTIMEDIA_ENUNCIADO);
        //});

        $.ajax({
            type: "POST",
            dataType: "json",
            url: "/PvePreguntaExamen/AjaxSavePreguntaExamenPve",
            processData: false,
            contentType: false,
            data: formData,
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                if (!data.Rpta) {
                    showErrorModelState("frmSavePreguntaExamenPve", data.Errors);
                } else {
                    buildPartialVersionExamenPve();
                    $("#contenedor").modal("hide");
                }
                desbloqObject();
            }
        });
    });

    $('a[data-toggle="tab"]').on("shown.bs.tab", function (e) {
        var target = $(e.target).attr("href");
        $("#tabVistaPrevia").html("");
        $("#contenedor").find("audio").each(function () {
            this.pause();
            this.currentTime = 0;
        });
        if (target.includes("tabVistaPrevia")) {
            var enunciado = $("#ENUNCIADO", $FRMSAVEPREGUNTAEXAMENPVE).data("kendoEditor").value();
            var urlAudioEnunciado = $("#URL_AUDIO_ENUNCIADO", $FRMSAVEPREGUNTAEXAMENPVE).val();
            var urlMultimediaEnunciado = $("#URL_MULTIMEDIA_ENUNCIADO", $FRMSAVEPREGUNTAEXAMENPVE).val();

            var objData = {
                ENUNCIADO: enunciado,
                FLG_ENUNCIADO: !isEmptyCleanString(enunciado),
                URL_AUDIO_ENUNCIADO: urlAudioEnunciado,
                FLG_AUDIO_ENUNCIADO: !isEmptyCleanString(urlAudioEnunciado),
                URL_MULTIMEDIA_ENUNCIADO: urlMultimediaEnunciado,
                FLG_MULTIMEDIA_ENUNCIADO: !isEmptyCleanString(urlMultimediaEnunciado),
                ID_TIPO_ARCHIVO_PVE: $("input[name=ID_TIPO_ARCHIVO_PVE]:checked", $FRMSAVEPREGUNTAEXAMENPVE).val(),
            }

            var template = kendo.template($("#templateVistaPrevia").html());
            $("#tabVistaPrevia").html(template(objData));

            $(".play-btn").click(function (e) {
                e.preventDefault();
                var $btn = $(this);
                var audio = $btn.find("audio")[0];
                var icon = $btn.find("i");
                var estado = $btn.data("play");
                if (estado == 1) {
                    audio.pause();
                    $btn.data("play", "0")
                    icon.removeClass("fa-volume-up").addClass("fa-volume-off");
                } else {
                    $(".play-btn").each(function () {
                        var otherAudio = $(this).find("audio")[0];
                        if (otherAudio && !otherAudio.paused) {
                            otherAudio.pause();
                            $(this).data("play", "0");
                            $(this).find('i').removeClass("fa-volume-up").addClass("fa-volume-off");
                        }
                    });
                    audio.play();
                    $btn.data("play", "1");
                    icon.removeClass("fa-volume-off").addClass("fa-volume-up");
                    audio.onended = function () {
                        $btn.data("play", "0");
                        icon.removeClass("fa-volume-up").addClass("fa-volume-off");
                    };
                }
            });
        }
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

//function buildGridPartePreguntaExamen() {
//    $("#gridPartePreguntaExamen").html("");

//    var dataSource = new kendo.data.DataSource({
//        transport: {
//            read: {
//                dataType: "json",
//                url: "/PvePreguntaExamen/AjaxSearchPartePreguntaExamen"
//            },
//            parameterMap: function (options, operation) {
//                return {
//                    XID_PREGUNTA_EXAMEN_PVE: $("#XID_PREGUNTA_EXAMEN_PVE").val()
//                };
//            }
//        },
//        schema: {
//            model: {
//                fields: {
//                    XID_PARTE_PREGUNTA_EXAMEN: { type: "string" },
//                    XID_PREGUNTA_EXAMEN_PVE: { type: "string" },
//                    NRO_PARTE_PREG: { type: "number" },
//                    URL_MULTIMEDIA_ENUNCIADO: { type: "string" },
//                    MULTIMEDIA_ENUNCIADO: { type: "string" },
//                    ID_TIPO_ARCHIVO_PVE: { type: "number" }
//                }
//            }
//        }
//    });

//    $("#gridPartePreguntaExamen").kendoGrid({
//        dataSource: dataSource,
//        scrollable: true,
//        resizable: true,
//        columns: [
//            {
//                field: "XID_PARTE_PREGUNTA_EXAMEN",
//                title: "XID_PARTE_PREGUNTA_EXAMEN",
//                hidden: true
//            }, {

//                field: "ID_TIPO_ARCHIVO_PVE",
//                title: "TIPO DE ARCHIVO",
//                template: '# if (ID_TIPO_ARCHIVO_PVE == 3) {# <i class="fa fa-picture-o fa-2x" aria-hidden="true"></i> # } else {# <i class="fa fa-file-video-o fa-2x" aria-hidden="true"></i> #} #',
//                width: 25
//            }, {

//                field: "MULTIMEDIA_ENUNCIADO",
//                title: "MULTIMEDIA ENUNCIADO",
//                width: 100
//            },
//            {
//                title: "<div align=center>ACCIONES</div>",
//                template: "<button type='button' class='btn btn-primary btn-sm k-grid-edit-moment' data-toggle='tooltip' data-placement='bottom' title='EDITAR MOMENTO'><i class='fa fa-pencil'></i></button>",
//                width: 100
//            }]
//    });
//}