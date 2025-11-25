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

    $("#XID_ROL_PREGUNTA_PVE", $FRMSAVEPREGUNTAEXAMENPVE).css("width", "100%").kendoDropDownList();

    $(".cancel", $FRMSAVEPREGUNTAEXAMENPVE).click(function (e) {
        e.preventDefault();
        clearInputs("tabRegistroPregunta");
        currentTarget = null;
        $("#collapseOne").collapse("hide");
    });

    $(".save", $FRMSAVEPREGUNTAEXAMENPVE).click(function (e) {
        e.preventDefault();
        var grid = $("#gridPartePreguntaExamen").data("kendoGrid");
        var total = grid.dataSource.total();
        var validators = [
            { control: "TIEMPO_RESPUESTA", validators: ["required"] },
            { control: "IMAGEN_1", validators: ["required"] },
            { control: "AUDIO_PROBLEMATICA", validators: ["required"] },
            { control: "XID_ROL_PREGUNTA_PVE", validators: ["required"] },
            { control: "PREGUNTA_1", validators: ["requiredIf:FLG_RPTA_INTERACCION"] }
        ];
        if (validateInputs("tabRegistroPregunta", validators)) {
            var objData = {
                XID_PARTE_PREGUNTA_EXAMEN: $("#XID_PARTE_PREGUNTA_EXAMEN", $FRMSAVEPREGUNTAEXAMENPVE).val(),
                XID_PREGUNTA_EXAMEN_PVE: $("#XID_PREGUNTA_EXAMEN_PVE", $FRMSAVEPREGUNTAEXAMENPVE).val(),
                XID_ROL_PREGUNTA_PVE: $("#XID_ROL_PREGUNTA_PVE", $FRMSAVEPREGUNTAEXAMENPVE).val(),
                IMAGEN_1: $("#IMAGEN_1", $FRMSAVEPREGUNTAEXAMENPVE).val(),
                URL_IMAGEN_1: $("#URL_IMAGEN_1", $FRMSAVEPREGUNTAEXAMENPVE).val(),
                PROBLEMATICA: $("#PROBLEMATICA", $FRMSAVEPREGUNTAEXAMENPVE).val(),
                AUDIO_PROBLEMATICA: $("#AUDIO_PROBLEMATICA", $FRMSAVEPREGUNTAEXAMENPVE).val(),
                URL_AUDIO_PROBLEMATICA: $("#URL_AUDIO_PROBLEMATICA", $FRMSAVEPREGUNTAEXAMENPVE).val(),
                FLG_RPTA_INTERACCION: $("#FLG_RPTA_INTERACCION", $FRMSAVEPREGUNTAEXAMENPVE).is(":checked"),
                PREGUNTA_1: $("#PREGUNTA_1", $FRMSAVEPREGUNTAEXAMENPVE).val(),
                TIEMPO_RESPUESTA: $("#TIEMPO_RESPUESTA", $FRMSAVEPREGUNTAEXAMENPVE).val()
            };
            if (currentTarget != null) {
                var dataItem = grid.dataItem(currentTarget);
                dataItem.set("XID_PARTE_PREGUNTA_EXAMEN", objData.XID_PARTE_PREGUNTA_EXAMEN);
                dataItem.set("XID_PREGUNTA_EXAMEN_PVE", objData.XID_PREGUNTA_EXAMEN_PVE);
                dataItem.set("XID_ROL_PREGUNTA_PVE", objData.XID_ROL_PREGUNTA_PVE);
                dataItem.set("IMAGEN_1", objData.IMAGEN_1);
                dataItem.set("URL_IMAGEN_1", objData.URL_IMAGEN_1);
                dataItem.set("PROBLEMATICA", objData.PROBLEMATICA);
                dataItem.set("AUDIO_PROBLEMATICA", objData.AUDIO_PROBLEMATICA);
                dataItem.set("URL_AUDIO_PROBLEMATICA", objData.URL_AUDIO_PROBLEMATICA);
                dataItem.set("FLG_RPTA_INTERACCION", objData.FLG_RPTA_INTERACCION);
                dataItem.set("PREGUNTA_1", objData.PREGUNTA_1);
                dataItem.set("TIEMPO_RESPUESTA", objData.TIEMPO_RESPUESTA);
            } else {
                grid.dataSource.add(objData);
            }

            currentTarget = null;
            clearInputs("tabRegistroPregunta");
            $("#collapseOne").collapse("hide");
        }
    });

    $("#gridPartePreguntaExamen").on("click", ".k-grid-edit-moment", function (e) {
        e.preventDefault();
        var grid = $("#gridPartePreguntaExamen").data("kendoGrid");
        var dataItem = grid.dataItem($(e.currentTarget).closest("tr"));
        $("#XID_PARTE_PREGUNTA_EXAMEN", $FRMSAVEPREGUNTAEXAMENPVE).val(dataItem.XID_PARTE_PREGUNTA_EXAMEN);
        $("#XID_PREGUNTA_EXAMEN_PVE", $FRMSAVEPREGUNTAEXAMENPVE).val(dataItem.XID_PREGUNTA_EXAMEN_PVE);
        $("#XID_ROL_PREGUNTA_PVE", $FRMSAVEPREGUNTAEXAMENPVE).data("kendoDropDownList").value(dataItem.XID_ROL_PREGUNTA_PVE);
        $("#IMAGEN_1", $FRMSAVEPREGUNTAEXAMENPVE).val(dataItem.IMAGEN_1);
        $("#URL_IMAGEN_1", $FRMSAVEPREGUNTAEXAMENPVE).val(dataItem.URL_IMAGEN_1);
        $("#PROBLEMATICA", $FRMSAVEPREGUNTAEXAMENPVE).val(dataItem.PROBLEMATICA);
        $("#AUDIO_PROBLEMATICA", $FRMSAVEPREGUNTAEXAMENPVE).val(dataItem.AUDIO_PROBLEMATICA);
        $("#URL_AUDIO_PROBLEMATICA", $FRMSAVEPREGUNTAEXAMENPVE).val(dataItem.URL_AUDIO_PROBLEMATICA);
        $("#FLG_RPTA_INTERACCION", $FRMSAVEPREGUNTAEXAMENPVE).prop("checked", dataItem.FLG_RPTA_INTERACCION);
        $("#PREGUNTA_1", $FRMSAVEPREGUNTAEXAMENPVE).val(dataItem.PREGUNTA_1);
        $("#TIEMPO_RESPUESTA", $FRMSAVEPREGUNTAEXAMENPVE).val(dataItem.TIEMPO_RESPUESTA);

        var template = kendo.template($("#templateArchivoExamenPve").html());
        $("[data-for='URL_IMAGEN_1']", $FRMSAVEPREGUNTAEXAMENPVE).html(template({ URL_ARCHIVO: dataItem.URL_IMAGEN_1, DESCRIPCION: dataItem.IMAGEN_1, ID_TIPO_ARCHIVO_PVE: 3 }));
        $("[data-for='URL_AUDIO_PROBLEMATICA']", $FRMSAVEPREGUNTAEXAMENPVE).html(template({ URL_ARCHIVO: dataItem.URL_AUDIO_PROBLEMATICA, DESCRIPCION: dataItem.AUDIO_PROBLEMATICA, ID_TIPO_ARCHIVO_PVE: 5 }));

        $("#collapseOne").collapse(dataItem.FLG_RPTA_INTERACCION ? "show" : "hide");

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
            formData.append("List_Parte_Pregunta_Examen[" + key + "].NRO_PARTE_PREG", key + 1);
            formData.append("List_Parte_Pregunta_Examen[" + key + "].XID_PARTE_PREGUNTA_EXAMEN", value.XID_PARTE_PREGUNTA_EXAMEN);
            formData.append("List_Parte_Pregunta_Examen[" + key + "].XID_PREGUNTA_EXAMEN_PVE", value.XID_PREGUNTA_EXAMEN_PVE);
            formData.append("List_Parte_Pregunta_Examen[" + key + "].XID_ROL_PREGUNTA_PVE", value.XID_ROL_PREGUNTA_PVE);
            formData.append("List_Parte_Pregunta_Examen[" + key + "].URL_IMAGEN_1", value.URL_IMAGEN_1);
            formData.append("List_Parte_Pregunta_Examen[" + key + "].PROBLEMATICA", value.PROBLEMATICA);
            formData.append("List_Parte_Pregunta_Examen[" + key + "].URL_AUDIO_PROBLEMATICA", value.URL_AUDIO_PROBLEMATICA);
            formData.append("List_Parte_Pregunta_Examen[" + key + "].FLG_RPTA_INTERACCION", value.FLG_RPTA_INTERACCION);
            formData.append("List_Parte_Pregunta_Examen[" + key + "].PREGUNTA_1", value.PREGUNTA_1);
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
                    XID_ROL_PREGUNTA_PVE: { type: "string" },
                    NRO_PARTE_PREG: { type: "number" },
                    PROBLEMATICA: { type: "string" },
                    URL_AUDIO_PROBLEMATICA: { type: "string" },
                    AUDIO_PROBLEMATICA: { type: "string" },
                    NRO_REPETICION: { type: "number" },
                    URL_IMAGEN_1: { type: "string" },
                    URL_IMAGEN_2: { type: "string" },
                    URL_IMAGEN_3: { type: "string" },
                    URL_IMAGEN_4: { type: "string" },
                    IMAGEN_2: { type: "string" },
                    IMAGEN_3: { type: "string" },
                    IMAGEN_4: { type: "string" },
                    PREGUNTA_1: { type: "string" },
                    PREGUNTA_2: { type: "string" },
                    PREGUNTA_3: { type: "string" },
                    PREGUNTA_4: { type: "string" },
                    TIEMPO_PREPARACION: { type: "number" },
                    TIEMPO_RESPUESTA: { type: "number" },
                    FLG_RPTA_INTERACCION: { type: "boolean" }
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

                field: "PROBLEMATICA",
                title: "PROBLEMATICA",
                template: "#=excerpt(PROBLEMATICA)#",
                width: 150
            }, {

                field: "URL_AUDIO_PROBLEMATICA",
                title: "INTERACCIÓN",
                template: '<button type="button" class="btn btn-default"><img src="/PvePreguntaExamen/DownloadImagen?XID_ROL_PREGUNTA_PVE=#=XID_ROL_PREGUNTA_PVE#" alt="Rol" style="width: 50px; height: 50px;"><i class="fa fa-volume-up fa-2x"></i></button>',
                width: 150
            }, {

                field: "PREGUNTA_1",
                title: "PREGUNTA",
                template: '# if (FLG_RPTA_INTERACCION == true) {# <button type="button" class="btn btn-default">#=PREGUNTA_1#</button> #} #',
                width: 80
            }, {

                field: "TIEMPO_RESPUESTA",
                title: "RESPUESTA",
                template: "#=TIEMPO_RESPUESTA# seg.",
                width: 80
            },
            {
                title: "<div align=center>ACCIONES</div>",
                template: "<button type='button' class='btn btn-primary btn-sm k-grid-edit-moment' data-toggle='tooltip' data-placement='bottom' title='EDIT'><i class='fa fa-pencil'></i></button> " +
                    "<button type='button' class='btn btn-danger btn-sm k-grid-remove-moment' data-toggle='tooltip' data-placement='bottom' title='DELETE'><i class='fa fa-trash'></i></button>",
                width: 80
            }]
    });
}