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
            { control: "TIEMPO_PREPARACION", validators: ["required"] },
            { control: "TIEMPO_RESPUESTA", validators: ["required"] },
            { control: "IMAGEN_1", validators: ["required"] },
            { control: "IMAGEN_2", validators: ["required"] },
            { control: "IMAGEN_3", validators: ["required"] },
            { control: "IMAGEN_4", validators: ["required"] }
        ];
        if (validateInputs("tabRegistroPregunta", validators)) {
            if (currentTarget != null) {
                var dataItem = grid.dataItem(currentTarget);
                dataItem.set("XID_PARTE_PREGUNTA_EXAMEN", $("#XID_PARTE_PREGUNTA_EXAMEN", $FRMSAVEPREGUNTAEXAMENPVE).val());
                dataItem.set("XID_PREGUNTA_EXAMEN_PVE", $("#XID_PREGUNTA_EXAMEN_PVE", $FRMSAVEPREGUNTAEXAMENPVE).val());
                dataItem.set("URL_IMAGEN_1", $("#URL_IMAGEN_1", $FRMSAVEPREGUNTAEXAMENPVE).val());
                dataItem.set("URL_IMAGEN_2", $("#URL_IMAGEN_2", $FRMSAVEPREGUNTAEXAMENPVE).val());
                dataItem.set("URL_IMAGEN_3", $("#URL_IMAGEN_3", $FRMSAVEPREGUNTAEXAMENPVE).val());
                dataItem.set("URL_IMAGEN_4", $("#URL_IMAGEN_4", $FRMSAVEPREGUNTAEXAMENPVE).val());
                dataItem.set("TIEMPO_PREPARACION", $("#TIEMPO_PREPARACION", $FRMSAVEPREGUNTAEXAMENPVE).val());
                dataItem.set("TIEMPO_RESPUESTA", $("#TIEMPO_RESPUESTA", $FRMSAVEPREGUNTAEXAMENPVE).val());
                dataItem.set("IMAGEN_1", $("#IMAGEN_1", $FRMSAVEPREGUNTAEXAMENPVE).val());
                dataItem.set("IMAGEN_2", $("#IMAGEN_2", $FRMSAVEPREGUNTAEXAMENPVE).val());
                dataItem.set("IMAGEN_3", $("#IMAGEN_3", $FRMSAVEPREGUNTAEXAMENPVE).val());
                dataItem.set("IMAGEN_4", $("#IMAGEN_4", $FRMSAVEPREGUNTAEXAMENPVE).val());
            } else {
                var dataItem = {
                    XID_PARTE_PREGUNTA_EXAMEN: $("#XID_PARTE_PREGUNTA_EXAMEN", $FRMSAVEPREGUNTAEXAMENPVE).val(),
                    XID_PREGUNTA_EXAMEN_PVE: $("#XID_PREGUNTA_EXAMEN_PVE", $FRMSAVEPREGUNTAEXAMENPVE).val(),
                    URL_IMAGEN_1: $("#URL_IMAGEN_1", $FRMSAVEPREGUNTAEXAMENPVE).val(),
                    URL_IMAGEN_2: $("#URL_IMAGEN_2", $FRMSAVEPREGUNTAEXAMENPVE).val(),
                    URL_IMAGEN_3: $("#URL_IMAGEN_3", $FRMSAVEPREGUNTAEXAMENPVE).val(),
                    URL_IMAGEN_4: $("#URL_IMAGEN_4", $FRMSAVEPREGUNTAEXAMENPVE).val(),
                    TIEMPO_PREPARACION: $("#TIEMPO_PREPARACION", $FRMSAVEPREGUNTAEXAMENPVE).val(),
                    TIEMPO_RESPUESTA: $("#TIEMPO_RESPUESTA", $FRMSAVEPREGUNTAEXAMENPVE).val(),
                    IMAGEN_1: $("#IMAGEN_1", $FRMSAVEPREGUNTAEXAMENPVE).val(),
                    IMAGEN_2: $("#IMAGEN_2", $FRMSAVEPREGUNTAEXAMENPVE).val(),
                    IMAGEN_3: $("#IMAGEN_3", $FRMSAVEPREGUNTAEXAMENPVE).val(),
                    IMAGEN_4: $("#IMAGEN_4", $FRMSAVEPREGUNTAEXAMENPVE).val()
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
        $("#URL_IMAGEN_1", $FRMSAVEPREGUNTAEXAMENPVE).val(dataItem.URL_IMAGEN_1);
        $("#URL_IMAGEN_2", $FRMSAVEPREGUNTAEXAMENPVE).val(dataItem.URL_IMAGEN_2);
        $("#URL_IMAGEN_3", $FRMSAVEPREGUNTAEXAMENPVE).val(dataItem.URL_IMAGEN_3);
        $("#URL_IMAGEN_4", $FRMSAVEPREGUNTAEXAMENPVE).val(dataItem.URL_IMAGEN_4);
        $("#TIEMPO_PREPARACION", $FRMSAVEPREGUNTAEXAMENPVE).val(dataItem.TIEMPO_PREPARACION);
        $("#TIEMPO_RESPUESTA", $FRMSAVEPREGUNTAEXAMENPVE).val(dataItem.TIEMPO_RESPUESTA);
        $("#IMAGEN_1", $FRMSAVEPREGUNTAEXAMENPVE).val(dataItem.IMAGEN_1);
        $("#IMAGEN_2", $FRMSAVEPREGUNTAEXAMENPVE).val(dataItem.IMAGEN_2);
        $("#IMAGEN_3", $FRMSAVEPREGUNTAEXAMENPVE).val(dataItem.IMAGEN_3);
        $("#IMAGEN_4", $FRMSAVEPREGUNTAEXAMENPVE).val(dataItem.IMAGEN_4);

        var template = kendo.template($("#templateArchivoExamenPve").html());
        $("[data-for='URL_IMAGEN_1']", $FRMSAVEPREGUNTAEXAMENPVE).html(template({ URL_ARCHIVO: dataItem.URL_IMAGEN_1, DESCRIPCION: dataItem.IMAGEN_1, ID_TIPO_ARCHIVO_PVE: 3 }));
        $("[data-for='URL_IMAGEN_2']", $FRMSAVEPREGUNTAEXAMENPVE).html(template({ URL_ARCHIVO: dataItem.URL_IMAGEN_2, DESCRIPCION: dataItem.IMAGEN_2, ID_TIPO_ARCHIVO_PVE: 3 }));
        $("[data-for='URL_IMAGEN_3']", $FRMSAVEPREGUNTAEXAMENPVE).html(template({ URL_ARCHIVO: dataItem.URL_IMAGEN_3, DESCRIPCION: dataItem.IMAGEN_3, ID_TIPO_ARCHIVO_PVE: 3 }));
        $("[data-for='URL_IMAGEN_4']", $FRMSAVEPREGUNTAEXAMENPVE).html(template({ URL_ARCHIVO: dataItem.URL_IMAGEN_4, DESCRIPCION: dataItem.IMAGEN_4, ID_TIPO_ARCHIVO_PVE: 3 }));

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
            formData.append("List_Parte_Pregunta_Examen[" + key + "].URL_IMAGEN_1", value.URL_IMAGEN_1);
            formData.append("List_Parte_Pregunta_Examen[" + key + "].URL_IMAGEN_2", value.URL_IMAGEN_2);
            formData.append("List_Parte_Pregunta_Examen[" + key + "].URL_IMAGEN_3", value.URL_IMAGEN_3);
            formData.append("List_Parte_Pregunta_Examen[" + key + "].URL_IMAGEN_4", value.URL_IMAGEN_4);
            formData.append("List_Parte_Pregunta_Examen[" + key + "].TIEMPO_PREPARACION", value.TIEMPO_PREPARACION);
            formData.append("List_Parte_Pregunta_Examen[" + key + "].TIEMPO_RESPUESTA", value.TIEMPO_RESPUESTA);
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
                    NRO_REPETICION: { type: "number" },
                    URL_IMAGEN_1: { type: "string" },
                    URL_IMAGEN_2: { type: "string" },
                    URL_IMAGEN_3: { type: "string" },
                    URL_IMAGEN_4: { type: "string" },
                    TIEMPO_PREPARACION: { type: "number" },
                    TIEMPO_RESPUESTA: { type: "number" },
                    IMAGEN_1: { type: "string" },
                    IMAGEN_2: { type: "string" },
                    IMAGEN_3: { type: "string" },
                    IMAGEN_4: { type: "string" },
                    AUDIO_PROBLEMATICA: { type: "string" }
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

                field: "URL_IMAGEN_1",
                title: "IMAGEN 1",
                template: '<img src="/PveFileServer/DirectDownloadArchivoExamenPve?URL_ARCHIVO=#=URL_IMAGEN_1#" alt="#=IMAGEN_1#" class="img-thumbnail center-block" style="width: 90px; height: 90px;">',
                width: 100
            }, {

                field: "URL_IMAGEN_2",
                title: "IMAGEN 2",
                template: '<img src="/PveFileServer/DirectDownloadArchivoExamenPve?URL_ARCHIVO=#=URL_IMAGEN_2#" alt="#=IMAGEN_2#" class="img-thumbnail center-block" style="width: 90px; height: 90px;">',
                width: 100
            }, {

                field: "URL_IMAGEN_3",
                title: "IMAGEN 3",
                template: '<img src="/PveFileServer/DirectDownloadArchivoExamenPve?URL_ARCHIVO=#=URL_IMAGEN_3#" alt="#=IMAGEN_3#" class="img-thumbnail center-block" style="width: 90px; height: 90px;">',
                width: 100
            }, {

                field: "URL_IMAGEN_4",
                title: "IMAGEN 4",
                template: '<img src="/PveFileServer/DirectDownloadArchivoExamenPve?URL_ARCHIVO=#=URL_IMAGEN_4#" alt="#=IMAGEN_4#" class="img-thumbnail center-block" style="width: 90px; height: 90px;">',
                width: 100
            }, {

                field: "TIEMPO_PREPARACION",
                title: "PREPARACIÓN",
                width: 100
            }, {

                field: "TIEMPO_RESPUESTA",
                title: "RESPUESTA",
                width: 100
            },
            {
                title: "<div align=center>ACCIONES</div>",
                template: "<button type='button' class='btn btn-primary btn-sm k-grid-edit-moment' data-toggle='tooltip' data-placement='bottom' title='EDIT'><i class='fa fa-pencil'></i></button> " +
                    "<button type='button' class='btn btn-danger btn-sm k-grid-remove-moment' data-toggle='tooltip' data-placement='bottom' title='DELETE'><i class='fa fa-trash'></i></button>",
                width: 80
            }]
    });
}