$(function () {
    $FRMSAVEPREGUNTAEXAMENPVE = $("#frmSavePreguntaExamenPve");

    var currentTarget = null;

    buildGridPartePreguntaExamen();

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

    $(".cancel", $FRMSAVEPREGUNTAEXAMENPVE).click(function (e) {
        e.preventDefault();
        clearInputs("tabRegistroPregunta");
        currentTarget = null;
    });

    $(".save", $FRMSAVEPREGUNTAEXAMENPVE).click(function (e) {
        e.preventDefault();
        var grid = $("#gridPartePreguntaExamen").data("kendoGrid");
        var total = grid.dataSource.total();
        var validators = [
            { control: "TIEMPO_LECTURA", validators: ["required"] },
            { control: "TIEMPO_PREPARACION", validators: ["required"] },
            { control: "TIEMPO_RESPUESTA", validators: ["required"] },
            { control: "PROBLEMATICA", validators: ["required"] },
            { control: "AUDIO_PROBLEMATICA", validators: ["required"] },
            { control: "AUDIO_PARTE_PREGUNTA", validators: ["required"] }
        ];
        if (validateInputs("tabRegistroPregunta", validators)) {
            if (currentTarget != null) {
                var dataItem = grid.dataItem(currentTarget);
                dataItem.set("XID_PARTE_PREGUNTA_EXAMEN", $("#XID_PARTE_PREGUNTA_EXAMEN", $FRMSAVEPREGUNTAEXAMENPVE).val());
                dataItem.set("XID_PREGUNTA_EXAMEN_PVE", $("#XID_PREGUNTA_EXAMEN_PVE", $FRMSAVEPREGUNTAEXAMENPVE).val());
                dataItem.set("TIEMPO_LECTURA", $("#TIEMPO_LECTURA", $FRMSAVEPREGUNTAEXAMENPVE).val());
                dataItem.set("TIEMPO_PREPARACION", $("#TIEMPO_PREPARACION", $FRMSAVEPREGUNTAEXAMENPVE).val());
                dataItem.set("TIEMPO_RESPUESTA", $("#TIEMPO_RESPUESTA", $FRMSAVEPREGUNTAEXAMENPVE).val());
                dataItem.set("PROBLEMATICA", $("#PROBLEMATICA", $FRMSAVEPREGUNTAEXAMENPVE).val());
                dataItem.set("AUDIO_PROBLEMATICA", $("#AUDIO_PROBLEMATICA", $FRMSAVEPREGUNTAEXAMENPVE).val());
                dataItem.set("URL_AUDIO_PROBLEMATICA", $("#URL_AUDIO_PROBLEMATICA", $FRMSAVEPREGUNTAEXAMENPVE).val());
                dataItem.set("AUDIO_PARTE_PREGUNTA", $("#AUDIO_PARTE_PREGUNTA", $FRMSAVEPREGUNTAEXAMENPVE).val());
                dataItem.set("URL_AUDIO_PARTE_PREGUNTA", $("#URL_AUDIO_PARTE_PREGUNTA", $FRMSAVEPREGUNTAEXAMENPVE).val());
            } else {
                var dataItem = {
                    XID_PARTE_PREGUNTA_EXAMEN: $("#XID_PARTE_PREGUNTA_EXAMEN", $FRMSAVEPREGUNTAEXAMENPVE).val(),
                    XID_PREGUNTA_EXAMEN_PVE: $("#XID_PREGUNTA_EXAMEN_PVE", $FRMSAVEPREGUNTAEXAMENPVE).val(),
                    TIEMPO_LECTURA: $("#TIEMPO_LECTURA", $FRMSAVEPREGUNTAEXAMENPVE).val(),
                    TIEMPO_PREPARACION: $("#TIEMPO_PREPARACION", $FRMSAVEPREGUNTAEXAMENPVE).val(),
                    TIEMPO_RESPUESTA: $("#TIEMPO_RESPUESTA", $FRMSAVEPREGUNTAEXAMENPVE).val(),
                    PROBLEMATICA: $("#PROBLEMATICA", $FRMSAVEPREGUNTAEXAMENPVE).val(),
                    AUDIO_PROBLEMATICA: $("#AUDIO_PROBLEMATICA", $FRMSAVEPREGUNTAEXAMENPVE).val(),
                    URL_AUDIO_PROBLEMATICA: $("#URL_AUDIO_PROBLEMATICA", $FRMSAVEPREGUNTAEXAMENPVE).val(),
                    AUDIO_PARTE_PREGUNTA: $("#AUDIO_PARTE_PREGUNTA", $FRMSAVEPREGUNTAEXAMENPVE).val(),
                    URL_AUDIO_PARTE_PREGUNTA: $("#URL_AUDIO_PARTE_PREGUNTA", $FRMSAVEPREGUNTAEXAMENPVE).val(),
                }
                grid.dataSource.add(dataItem);
            }

            currentTarget = null;

            clearInputs("tabRegistroPregunta");
        }
    });

    $("#gridPartePreguntaExamen").on("click", ".k-grid-edit-moment", function (e) {
        e.preventDefault();
        var grid = $("#gridPartePreguntaExamen").data("kendoGrid");
        var dataItem = grid.dataItem($(e.currentTarget).closest("tr"));

        $("#XID_PARTE_PREGUNTA_EXAMEN", $FRMSAVEPREGUNTAEXAMENPVE).val(dataItem.XID_PARTE_PREGUNTA_EXAMEN);
        $("#XID_PREGUNTA_EXAMEN_PVE", $FRMSAVEPREGUNTAEXAMENPVE).val(dataItem.XID_PREGUNTA_EXAMEN_PVE);
        $("#TIEMPO_LECTURA", $FRMSAVEPREGUNTAEXAMENPVE).val(dataItem.TIEMPO_LECTURA);
        $("#TIEMPO_PREPARACION", $FRMSAVEPREGUNTAEXAMENPVE).val(dataItem.TIEMPO_PREPARACION);
        $("#TIEMPO_RESPUESTA", $FRMSAVEPREGUNTAEXAMENPVE).val(dataItem.TIEMPO_RESPUESTA);
        $("#PROBLEMATICA", $FRMSAVEPREGUNTAEXAMENPVE).val(dataItem.PROBLEMATICA);
        $("#AUDIO_PROBLEMATICA", $FRMSAVEPREGUNTAEXAMENPVE).val(dataItem.AUDIO_PROBLEMATICA);
        $("#URL_AUDIO_PROBLEMATICA", $FRMSAVEPREGUNTAEXAMENPVE).val(dataItem.URL_AUDIO_PROBLEMATICA);
        $("#AUDIO_PARTE_PREGUNTA", $FRMSAVEPREGUNTAEXAMENPVE).val(dataItem.AUDIO_PARTE_PREGUNTA);
        $("#URL_AUDIO_PARTE_PREGUNTA", $FRMSAVEPREGUNTAEXAMENPVE).val(dataItem.URL_AUDIO_PARTE_PREGUNTA);

        var template = kendo.template($("#templateArchivoExamenPve").html());
        $("[data-for='URL_AUDIO_PROBLEMATICA']", $FRMSAVEPREGUNTAEXAMENPVE).html(template({ URL_ARCHIVO: dataItem.URL_AUDIO_PROBLEMATICA, DESCRIPCION: dataItem.AUDIO_PROBLEMATICA, ID_TIPO_ARCHIVO_PVE: 5 }));
        $("[data-for='URL_AUDIO_PARTE_PREGUNTA']", $FRMSAVEPREGUNTAEXAMENPVE).html(template({ URL_ARCHIVO: dataItem.URL_AUDIO_PARTE_PREGUNTA, DESCRIPCION: dataItem.AUDIO_PARTE_PREGUNTA, ID_TIPO_ARCHIVO_PVE: 5 }));

        currentTarget = $(e.currentTarget).closest("tr");
    });

    $("#gridPartePreguntaExamen").on("click", ".k-grid-remove-moment", function (e) {
        e.preventDefault();
        bootbox.confirm({
            message: '<i class="fa fa-question"></i><h2>Are you sure you want to delete this item?</h2>',
            buttons: {
                confirm: {
                    label: "Accept",
                    className: "btn-primary"
                },
                cancel: {
                    label: "Cancel",
                    className: "btn-default"
                }
            },
            callback: function (result) {
                if (result) {
                    var grid = $("#gridPartePreguntaExamen").data("kendoGrid");
                    grid.removeRow($(e.currentTarget).closest("tr"));
                    currentTarget = null;
                    clearInputs("tabRegistroPregunta");
                    $("#collapseOne").collapse("hide");
                }
            }
        });
    });

    $("#frmSavePreguntaExamenPve").submit(function (e) {
        e.preventDefault();

        var formData = new FormData();
        formData.append("XID_PREGUNTA_EXAMEN_PVE", $("#XID_PREGUNTA_EXAMEN_PVE", this).val());
        formData.append("XID_VERSION_EXAMEN_PVE", $("#XID_VERSION_EXAMEN_PVE", this).val());
        formData.append("XID_ESTRUCTURA_PREGUNTA_PVE", $("#XID_ESTRUCTURA_PREGUNTA_PVE", this).val());
        formData.append("ID_FORMATO_PREGUNTA_PVE", $("#ID_FORMATO_PREGUNTA_PVE", this).val());
        formData.append("ENUNCIADO", $("#ENUNCIADO", this).data("kendoEditor").value());
        formData.append("URL_AUDIO_ENUNCIADO", $("#URL_AUDIO_ENUNCIADO", this).val());

        $($("#gridPartePreguntaExamen").data("kendoGrid").dataSource.data()).each(function (key, value) {
            formData.append("List_Parte_Pregunta_Examen[" + key + "].XID_PARTE_PREGUNTA_EXAMEN", value.XID_PARTE_PREGUNTA_EXAMEN);
            formData.append("List_Parte_Pregunta_Examen[" + key + "].XID_PREGUNTA_EXAMEN_PVE", value.XID_PREGUNTA_EXAMEN_PVE);
            formData.append("List_Parte_Pregunta_Examen[" + key + "].NRO_PARTE_PREG", key + 1);
            formData.append("List_Parte_Pregunta_Examen[" + key + "].TIEMPO_LECTURA", value.TIEMPO_LECTURA);
            formData.append("List_Parte_Pregunta_Examen[" + key + "].TIEMPO_PREPARACION", value.TIEMPO_PREPARACION);
            formData.append("List_Parte_Pregunta_Examen[" + key + "].TIEMPO_RESPUESTA", value.TIEMPO_RESPUESTA);
            formData.append("List_Parte_Pregunta_Examen[" + key + "].PROBLEMATICA", value.PROBLEMATICA);
            formData.append("List_Parte_Pregunta_Examen[" + key + "].URL_AUDIO_PROBLEMATICA", value.URL_AUDIO_PROBLEMATICA);
            formData.append("List_Parte_Pregunta_Examen[" + key + "].AUDIO_PARTE_PREGUNTA", value.AUDIO_PARTE_PREGUNTA);
            formData.append("List_Parte_Pregunta_Examen[" + key + "].URL_AUDIO_PARTE_PREGUNTA", value.URL_AUDIO_PARTE_PREGUNTA);
        });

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

            var objData = {
                ENUNCIADO: enunciado,
                FLG_ENUNCIADO: !isEmptyCleanString(enunciado),
                URL_AUDIO_ENUNCIADO: urlAudioEnunciado,
                FLG_AUDIO_ENUNCIADO: !isEmptyCleanString(urlAudioEnunciado),
                MOMENTOS: $("#gridPartePreguntaExamen").data("kendoGrid").dataSource.data()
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
    });
});

function buildGridPartePreguntaExamen() {
    $("#gridPartePreguntaExamen").html("");

    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                dataType: "json",
                url: "/PvePreguntaExamen/AjaxSearchPartePreguntaExamen"
            },
            parameterMap: function (options, operation) {
                return {
                    XID_PREGUNTA_EXAMEN_PVE: $("#XID_PREGUNTA_EXAMEN_PVE").val()
                };
            }
        },
        schema: {
            model: {
                fields: {
                    XID_PARTE_PREGUNTA_EXAMEN: { type: "string" },
                    XID_PREGUNTA_EXAMEN_PVE: { type: "string" },
                    NRO_PARTE_PREG: { type: "number" },
                    PROBLEMATICA: { type: "string" },
                    URL_AUDIO_PROBLEMATICA: { type: "string" },
                    URL_AUDIO_PARTE_PREGUNTA: { type: "string" },
                    NRO_REPETICION: { type: "number" },
                    URL_IMAGEN_1: { type: "string" },
                    URL_IMAGEN_2: { type: "string" },
                    URL_IMAGEN_3: { type: "string" },
                    URL_IMAGEN_4: { type: "string" },
                    TIEMPO_LECTURA: { type: "number" },
                    TIEMPO_PREPARACION: { type: "number" },
                    TIEMPO_RESPUESTA: { type: "number" },
                    IMAGEN_1: { type: "string" },
                    IMAGEN_2: { type: "string" },
                    IMAGEN_3: { type: "string" },
                    IMAGEN_4: { type: "string" },
                    AUDIO_PROBLEMATICA: { type: "string" },
                    AUDIO_PARTE_PREGUNTA: { type: "string" }
                }
            }
        }
    });

    $("#gridPartePreguntaExamen").kendoGrid({
        dataSource: dataSource,
        scrollable: true,
        resizable: true,
        columns: [
            {
                field: "XID_PARTE_PREGUNTA_EXAMEN",
                title: "XID_PARTE_PREGUNTA_EXAMEN",
                hidden: true
            }, {

                field: "PROBLEMATICA",
                title: "PROBLEMATICA",
                template: '<div><div class="text-center"><i class="fa fa-file-audio-o fa-3x"></i></div>#=excerpt(PROBLEMATICA)#</div>',
                width: 150
            }, {

                field: "URL_AUDIO_PARTE_PREGUNTA",
                title: "AUDIO PREGUNTA",
                template: '<i class="fa fa-file-audio-o fa-3x"></i>',
                width: 60
            }, {

                field: "TIEMPO_LECTURA",
                title: "LECTURA",
                width: 60
            }, {

                field: "TIEMPO_PREPARACION",
                title: "PREPARACIÓN",
                width: 60
            }, {

                field: "TIEMPO_RESPUESTA",
                title: "RESPUESTA",
                width: 60
            },
            {
                title: "<div align=center>ACCIONES</div>",
                template: "<button type='button' class='btn btn-primary btn-sm k-grid-edit-moment' data-toggle='tooltip' data-placement='bottom' title='EDIT'><i class='fa fa-pencil'></i></button> " +
                    "<button type='button' class='btn btn-danger btn-sm k-grid-remove-moment' data-toggle='tooltip' data-placement='bottom' title='DELETE'><i class='fa fa-trash'></i></button>",
                width: 80
            }]
    });
}