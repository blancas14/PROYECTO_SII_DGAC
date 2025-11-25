$(function () {
    $FRMSAVEPREGUNTAEXAMENPVE = $("#frmSaveBancoPreguntaPve");

    var currentTarget = null;

    buildGridPartePreguntaExamen();



    $(document).ready(function () {
        $('input[data-val]').each(function () {
            const $input = $(this);
            const opcionIndex = $input.attr('data-val'); // posición dentro del grupo (1-4)
            const rawValue = $input.val();

            if (!rawValue || rawValue.trim() === "") {
                console.warn(`El input con data-val="${opcionIndex}" está vacío. Se omite.`);
                return;
            }

            const decodedValue = $("<textarea/>").html(rawValue).text();

            try {
                const data = JSON.parse(decodedValue);
                const opciones = data.ArrayOfT_GEND_OPCION_PARTE_PREGUNTA.T_GEND_OPCION_PARTE_PREGUNTA;

                // Buscar la opción específica para este input
                const opcion = opciones.find(opt => opt.ID_OPCION_PARTE_PREGUNTA === opcionIndex);
                if (!opcion) return;

                // Asignar descripción al input de texto
                $input.val(opcion.DESCRIPCION);

                // === Lógica de grupo ===
                // Determinar el número de grupo según el name del input (ej: XML_OPCION_2 → grupo 2)
                const inputName = $input.attr('name'); // por ejemplo, "XML_OPCION_2"
                const grupoMatch = inputName.match(/XML_OPCION_(\d+)/);
                if (!grupoMatch) return;

                const grupoNumero = grupoMatch[1]; // "2"
                const checkboxGroupName = `FLG_RPTA_CORRECTA_${grupoNumero}`;
                const $checkboxes = $(`input[name="${checkboxGroupName}"][type="checkbox"]`);

                // Determinar qué checkbox se debe marcar (data-val = 1 → posición 0)
                const checkboxIndex = parseInt(opcionIndex, 10) - 1;

                // Marcar solo el checkbox correcto dentro del grupo
                $checkboxes.each(function (i) {
                    $(this).prop('checked', i === checkboxIndex);
                });

            } catch (err) {
                console.error(`Error procesando input con data-val="${opcionIndex}":`, err);
            }
        });
    });

    $(".cancel", $FRMSAVEPREGUNTAEXAMENPVE).click(function (e) {
        e.preventDefault();
        //clearInputs("tabRegistroPregunta");
        currentTarget = null;
    });

    $(".save", $FRMSAVEPREGUNTAEXAMENPVE).click(function (e) {
        e.preventDefault();
        
        //var grid = $("#gridPartePreguntaExamen").data("kendoGrid");
        //var total = grid.dataSource.total();
        //var validators = [
        //    { control: "TIEMPO_RESPUESTA", validators: ["required"] },
        //    { control: "IMAGEN_1", validators: ["required"] },
        //    { control: "AUDIO_PROBLEMATICA", validators: ["required"] },
        //    { control: "NRO_REPETICION", validators: ["required"] },
        //    { control: "PREGUNTA_1", validators: ["required"] },
        //    { control: "PREGUNTA_2", validators: ["required"] },
        //    { control: "PREGUNTA_3", validators: ["required"] },
        //    { control: "PREGUNTA_4", validators: ["required"] },
        //];
        var getJSON = function (name, rpta) {
            var obj = {
                ArrayOfT_GEND_OPCION_PARTE_PREGUNTA: {
                    T_GEND_OPCION_PARTE_PREGUNTA: []
                }
            };
            $('[name="' + name + '"]', $FRMSAVEPREGUNTAEXAMENPVE).each(function (index, elm) {
                var option = {
                    ID_OPCION_PARTE_PREGUNTA: $(elm).data("val"),
                    DESCRIPCION: $(elm).val(),
                    FLG_RPTA_CORRECTA: $(elm).parent().find('[name="' + rpta + '"]').is(":checked") ? "1" : "0"
                };
                obj.ArrayOfT_GEND_OPCION_PARTE_PREGUNTA.T_GEND_OPCION_PARTE_PREGUNTA.push(option);
            });
            return JSON.stringify(obj);
        }
        //if (validateInputs("tabRegistroPregunta", validators)) {
        //    if (currentTarget != null) {
        //        var dataItem = grid.dataItem(currentTarget);
        //        dataItem.set("XID_PARTE_PREGUNTA_EXAMEN", $("#XID_PARTE_PREGUNTA_EXAMEN", $FRMSAVEPREGUNTAEXAMENPVE).val());
        //        dataItem.set("XID_PREGUNTA_EXAMEN_PVE", $("#XID_PREGUNTA_EXAMEN_PVE", $FRMSAVEPREGUNTAEXAMENPVE).val());
        //        dataItem.set("URL_IMAGEN_1", $("#URL_IMAGEN_1", $FRMSAVEPREGUNTAEXAMENPVE).val());
        //        dataItem.set("IMAGEN_1", $("#IMAGEN_1", $FRMSAVEPREGUNTAEXAMENPVE).val());
        //        dataItem.set("URL_AUDIO_PROBLEMATICA", $("#URL_AUDIO_PROBLEMATICA", $FRMSAVEPREGUNTAEXAMENPVE).val());
        //        dataItem.set("AUDIO_PROBLEMATICA", $("#AUDIO_PROBLEMATICA", $FRMSAVEPREGUNTAEXAMENPVE).val());
        //        dataItem.set("PREGUNTA_1", $("#PREGUNTA_1", $FRMSAVEPREGUNTAEXAMENPVE).val());
        //        dataItem.set("PREGUNTA_2", $("#PREGUNTA_2", $FRMSAVEPREGUNTAEXAMENPVE).val());
        //        dataItem.set("PREGUNTA_3", $("#PREGUNTA_3", $FRMSAVEPREGUNTAEXAMENPVE).val());
        //        dataItem.set("PREGUNTA_4", $("#PREGUNTA_4", $FRMSAVEPREGUNTAEXAMENPVE).val());
        //        dataItem.set("XML_OPCION_1", getJSON("XML_OPCION_1", "FLG_RPTA_CORRECTA_1"));
        //        dataItem.set("XML_OPCION_2", getJSON("XML_OPCION_2", "FLG_RPTA_CORRECTA_2"));
        //        dataItem.set("XML_OPCION_3", getJSON("XML_OPCION_3", "FLG_RPTA_CORRECTA_3"));
        //        dataItem.set("XML_OPCION_4", getJSON("XML_OPCION_4", "FLG_RPTA_CORRECTA_4"));
        //        dataItem.set("TIEMPO_RESPUESTA", $("#TIEMPO_RESPUESTA", $FRMSAVEPREGUNTAEXAMENPVE).val());
        //        dataItem.set("NRO_REPETICION", $("#NRO_REPETICION", $FRMSAVEPREGUNTAEXAMENPVE).val());
        //    } else {
        //        var dataItem = {
        //            XID_PARTE_PREGUNTA_EXAMEN: $("#XID_PARTE_PREGUNTA_EXAMEN", $FRMSAVEPREGUNTAEXAMENPVE).val(),
        //            XID_PREGUNTA_EXAMEN_PVE: $("#XID_PREGUNTA_EXAMEN_PVE", $FRMSAVEPREGUNTAEXAMENPVE).val(),
        //            URL_IMAGEN_1: $("#URL_IMAGEN_1", $FRMSAVEPREGUNTAEXAMENPVE).val(),
        //            IMAGEN_1: $("#IMAGEN_1", $FRMSAVEPREGUNTAEXAMENPVE).val(),
        //            URL_AUDIO_PROBLEMATICA: $("#URL_AUDIO_PROBLEMATICA", $FRMSAVEPREGUNTAEXAMENPVE).val(),
        //            AUDIO_PROBLEMATICA: $("#AUDIO_PROBLEMATICA", $FRMSAVEPREGUNTAEXAMENPVE).val(),
        //            PREGUNTA_1: $("#PREGUNTA_1", $FRMSAVEPREGUNTAEXAMENPVE).val(),
        //            PREGUNTA_2: $("#PREGUNTA_2", $FRMSAVEPREGUNTAEXAMENPVE).val(),
        //            PREGUNTA_3: $("#PREGUNTA_3", $FRMSAVEPREGUNTAEXAMENPVE).val(),
        //            PREGUNTA_4: $("#PREGUNTA_4", $FRMSAVEPREGUNTAEXAMENPVE).val(),
        //            XML_OPCION_1: getJSON("XML_OPCION_1", "FLG_RPTA_CORRECTA_1"),
        //            XML_OPCION_2: getJSON("XML_OPCION_2", "FLG_RPTA_CORRECTA_2"),
        //            XML_OPCION_3: getJSON("XML_OPCION_3", "FLG_RPTA_CORRECTA_3"),
        //            XML_OPCION_4: getJSON("XML_OPCION_4", "FLG_RPTA_CORRECTA_4"),
        //            TIEMPO_RESPUESTA: $("#TIEMPO_RESPUESTA", $FRMSAVEPREGUNTAEXAMENPVE).val(),
        //            NRO_REPETICION: $("#NRO_REPETICION", $FRMSAVEPREGUNTAEXAMENPVE).val()
        //        }
        //        grid.dataSource.add(dataItem);
        //    }

        //    currentTarget = null;

        //    clearInputs("tabRegistroPregunta");
        //}



    });

    //$("#gridPartePreguntaExamen").on("click", ".k-grid-edit-moment", function (e) {
    //    e.preventDefault();
    //    var grid = $("#gridPartePreguntaExamen").data("kendoGrid");
    //    var dataItem = grid.dataItem($(e.currentTarget).closest("tr"));

    //    $("#XID_PARTE_PREGUNTA_EXAMEN", $FRMSAVEPREGUNTAEXAMENPVE).val(dataItem.XID_PARTE_PREGUNTA_EXAMEN);
    //    $("#XID_PREGUNTA_EXAMEN_PVE", $FRMSAVEPREGUNTAEXAMENPVE).val(dataItem.XID_PREGUNTA_EXAMEN_PVE);
    //    $("#URL_IMAGEN_1", $FRMSAVEPREGUNTAEXAMENPVE).val(dataItem.URL_IMAGEN_1);
    //    $("#IMAGEN_1", $FRMSAVEPREGUNTAEXAMENPVE).val(dataItem.IMAGEN_1);
    //    $("#URL_AUDIO_PROBLEMATICA", $FRMSAVEPREGUNTAEXAMENPVE).val(dataItem.URL_AUDIO_PROBLEMATICA);
    //    $("#AUDIO_PROBLEMATICA", $FRMSAVEPREGUNTAEXAMENPVE).val(dataItem.AUDIO_PROBLEMATICA);
    //    $("#PREGUNTA_1", $FRMSAVEPREGUNTAEXAMENPVE).val(dataItem.PREGUNTA_1);
    //    $("#PREGUNTA_2", $FRMSAVEPREGUNTAEXAMENPVE).val(dataItem.PREGUNTA_2);
    //    $("#PREGUNTA_3", $FRMSAVEPREGUNTAEXAMENPVE).val(dataItem.PREGUNTA_3);
    //    $("#PREGUNTA_4", $FRMSAVEPREGUNTAEXAMENPVE).val(dataItem.PREGUNTA_4);
    //    $("#TIEMPO_RESPUESTA", $FRMSAVEPREGUNTAEXAMENPVE).val(dataItem.TIEMPO_RESPUESTA);
    //    $("#NRO_REPETICION", $FRMSAVEPREGUNTAEXAMENPVE).val(dataItem.NRO_REPETICION);

    //    var template = kendo.template($("#templateArchivoExamenPve").html());
    //    $("[data-for='URL_IMAGEN_1']", $FRMSAVEPREGUNTAEXAMENPVE).html(template({ URL_ARCHIVO: dataItem.URL_IMAGEN_1, DESCRIPCION: dataItem.IMAGEN_1, ID_TIPO_ARCHIVO_PVE: 3 }));
    //    $("[data-for='URL_AUDIO_PROBLEMATICA']", $FRMSAVEPREGUNTAEXAMENPVE).html(template({ URL_ARCHIVO: dataItem.URL_AUDIO_PROBLEMATICA, DESCRIPCION: dataItem.AUDIO_PROBLEMATICA, ID_TIPO_ARCHIVO_PVE: 5 }));

    //    var loadJSON = function (text, name, rpta) {
    //        var obj = JSON.parse(text);
    //        $(obj.ArrayOfT_GEND_OPCION_PARTE_PREGUNTA.T_GEND_OPCION_PARTE_PREGUNTA).each(function (index, value) {
    //            var elm = $('[name="' + name + '"]', $FRMSAVEPREGUNTAEXAMENPVE).eq(index);
    //            $(elm).val(value.DESCRIPCION)
    //            $(elm).parent().find('[name="' + rpta + '"]').prop("checked", value.FLG_RPTA_CORRECTA == "1");
    //        });
    //    }

    //    loadJSON(dataItem.XML_OPCION_1, "XML_OPCION_1", "FLG_RPTA_CORRECTA_1");
    //    loadJSON(dataItem.XML_OPCION_2, "XML_OPCION_2", "FLG_RPTA_CORRECTA_2");
    //    loadJSON(dataItem.XML_OPCION_3, "XML_OPCION_3", "FLG_RPTA_CORRECTA_3");
    //    loadJSON(dataItem.XML_OPCION_4, "XML_OPCION_4", "FLG_RPTA_CORRECTA_4");

    //    currentTarget = $(e.currentTarget).closest("tr");
    //});

    $("#frmSaveBancoPreguntaPve").submit(function (e) {
        e.preventDefault();
        
        //var formData = new FormData();
        //formData.append("XID_PREGUNTA_EXAMEN_PVE", $("#XID_PREGUNTA_EXAMEN_PVE", this).val());
        //formData.append("XID_VERSION_EXAMEN_PVE", $("#XID_VERSION_EXAMEN_PVE", this).val());
        //formData.append("XID_ESTRUCTURA_PREGUNTA_PVE", $("#XID_ESTRUCTURA_PREGUNTA_PVE", this).val());
        //formData.append("ID_FORMATO_PREGUNTA_PVE", $("#ID_FORMATO_PREGUNTA_PVE", this).val());
        //formData.append("ENUNCIADO", $("#ENUNCIADO", this).data("kendoEditor").value());
        //formData.append("URL_AUDIO_ENUNCIADO", $("#URL_AUDIO_ENUNCIADO", this).val());

        //$($("#gridPartePreguntaExamen").data("kendoGrid").dataSource.data()).each(function (key, value) {
        //    formData.append("List_Parte_Pregunta_Examen[" + key + "].XID_PARTE_PREGUNTA_EXAMEN", value.XID_PARTE_PREGUNTA_EXAMEN);
        //    formData.append("List_Parte_Pregunta_Examen[" + key + "].XID_PREGUNTA_EXAMEN_PVE", value.XID_PREGUNTA_EXAMEN_PVE);
        //    formData.append("List_Parte_Pregunta_Examen[" + key + "].NRO_PARTE_PREG", key + 1);
        //    formData.append("List_Parte_Pregunta_Examen[" + key + "].URL_IMAGEN_1", value.URL_IMAGEN_1);
        //    formData.append("List_Parte_Pregunta_Examen[" + key + "].TIEMPO_RESPUESTA", value.TIEMPO_RESPUESTA);
        //    formData.append("List_Parte_Pregunta_Examen[" + key + "].URL_AUDIO_PROBLEMATICA", value.URL_AUDIO_PROBLEMATICA);
        //    formData.append("List_Parte_Pregunta_Examen[" + key + "].NRO_REPETICION", value.NRO_REPETICION);
        //    formData.append("List_Parte_Pregunta_Examen[" + key + "].PREGUNTA_1", value.PREGUNTA_1);
        //    formData.append("List_Parte_Pregunta_Examen[" + key + "].PREGUNTA_2", value.PREGUNTA_2);
        //    formData.append("List_Parte_Pregunta_Examen[" + key + "].PREGUNTA_3", value.PREGUNTA_3);
        //    formData.append("List_Parte_Pregunta_Examen[" + key + "].PREGUNTA_4", value.PREGUNTA_4);
        //    formData.append("List_Parte_Pregunta_Examen[" + key + "].XML_OPCION_1", value.XML_OPCION_1);
        //    formData.append("List_Parte_Pregunta_Examen[" + key + "].XML_OPCION_2", value.XML_OPCION_2);
        //    formData.append("List_Parte_Pregunta_Examen[" + key + "].XML_OPCION_3", value.XML_OPCION_3);
        //    formData.append("List_Parte_Pregunta_Examen[" + key + "].XML_OPCION_4", value.XML_OPCION_4);
        //});


        var getJSON = function (name, rpta) {
            var obj = {
                ArrayOfT_GEND_OPCION_PARTE_PREGUNTA: {
                    T_GEND_OPCION_PARTE_PREGUNTA: []
                }
            };
            $('[name="' + name + '"]', $FRMSAVEPREGUNTAEXAMENPVE).each(function (index, elm) {
                var option = {
                    ID_OPCION_PARTE_PREGUNTA: $(elm).data("val"),
                    DESCRIPCION: $(elm).val(),
                    FLG_RPTA_CORRECTA: $(elm).parent().find('[name="' + rpta + '"]').is(":checked") ? "1" : "0"
                };
                obj.ArrayOfT_GEND_OPCION_PARTE_PREGUNTA.T_GEND_OPCION_PARTE_PREGUNTA.push(option);
            });
            return JSON.stringify(obj);
        }


        var formData = new FormData();
        formData.append("XID_BANCO_PREG_COMLING_PVE", $(this).find("#XID_BANCO_PREG_COMLING_PVE").val());
        formData.append("URL_AUDIO_ENUNCIADO", $(this).find("#URL_AUDIO_ENUNCIADO").val());
        formData.append("PREGUNTA_1", $(this).find("#PREGUNTA_1").val());
        formData.append("PREGUNTA_2", $(this).find("#PREGUNTA_2").val());
        formData.append("PREGUNTA_3", $(this).find("#PREGUNTA_3").val());
        formData.append("PREGUNTA_4", $(this).find("#PREGUNTA_4").val());


        //        dataItem.set("XML_OPCION_1", getJSON("XML_OPCION_1", "FLG_RPTA_CORRECTA_1"));
        //        dataItem.set("XML_OPCION_2", getJSON("XML_OPCION_2", "FLG_RPTA_CORRECTA_2"));
        //        dataItem.set("XML_OPCION_3", getJSON("XML_OPCION_3", "FLG_RPTA_CORRECTA_3"));
        //        dataItem.set("XML_OPCION_4", getJSON("XML_OPCION_4", "FLG_RPTA_CORRECTA_4"));


        formData.append("XML_OPCION_1", getJSON("XML_OPCION_1", "FLG_RPTA_CORRECTA_1") );
        
        formData.append("XML_OPCION_2", getJSON("XML_OPCION_2", "FLG_RPTA_CORRECTA_2") );
        
        formData.append("XML_OPCION_3", getJSON("XML_OPCION_3", "FLG_RPTA_CORRECTA_3") );
        
        formData.append("XML_OPCION_4", getJSON("XML_OPCION_4", "FLG_RPTA_CORRECTA_4") );
        
        formData.append("PUNTAJE", $(this).find("#PUNTAJE").val());
        formData.append("TIEMPO_RESPUESTA", $(this).find("#TIEMPO_RESPUESTA").val());
        formData.append("FLG_ESTADO", $(this).find("#FLG_ESTADO").is(":checked"));


        $.ajax({
            type: "POST",
            dataType: "json",
            url: "/PveBancoPregComLing/AjaxSaveBancoPreguntaPve",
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
                    //buildPartialVersionExamenPve();
                    $("#contenedor").modal("hide");
                }
                desbloqObject();
            }
        });
    });

    $("#contenedor").on("hidden.bs.modal", function (e) {
        $("audio", $FRMSAVEPREGUNTAEXAMENPVE).trigger("pause");
    });
});

function buildGridPartePreguntaExamen() {
    $("#gridPartePreguntaExamen").html("");

    //var dataSource = new kendo.data.DataSource({
    //    transport: {
    //        read: {
    //            dataType: "json",
    //            url: "/PvePreguntaExamen/AjaxSearchPartePreguntaExamen"
    //        },
    //        parameterMap: function (options, operation) {
    //            return {
    //                XID_PREGUNTA_EXAMEN_PVE: $("#XID_PREGUNTA_EXAMEN_PVE").val()
    //            };
    //        }
    //    },
    //    schema: {
    //        model: {
    //            fields: {
    //                XID_PARTE_PREGUNTA_EXAMEN: { type: "string" },
    //                XID_PREGUNTA_EXAMEN_PVE: { type: "string" },
    //                NRO_PARTE_PREG: { type: "number" },
    //                PROBLEMATICA: { type: "string" },
    //                URL_AUDIO_PROBLEMATICA: { type: "string" },
    //                NRO_REPETICION: { type: "number" },
    //                URL_IMAGEN_1: { type: "string" },
    //                URL_IMAGEN_2: { type: "string" },
    //                URL_IMAGEN_3: { type: "string" },
    //                URL_IMAGEN_4: { type: "string" },
    //                TIEMPO_PREPARACION: { type: "number" },
    //                TIEMPO_RESPUESTA: { type: "number" },
    //                IMAGEN_1: { type: "string" },
    //                IMAGEN_2: { type: "string" },
    //                IMAGEN_3: { type: "string" },
    //                IMAGEN_4: { type: "string" },
    //                AUDIO_PROBLEMATICA: { type: "string" },
    //                PREGUNTA_1: { type: "string" },
    //                PREGUNTA_2: { type: "string" },
    //                PREGUNTA_3: { type: "string" },
    //                PREGUNTA_4: { type: "string" },
    //            }
    //        }
    //    }
    //});

    //dataSource: dataSource,
    $("#gridPartePreguntaExamen").kendoGrid({
        
        scrollable: true,
        resizable: true,
        columns: [
            {

                field: "URL_AUDIO_ENUNCIADO",
                title: "AUDIO",
                template: '<i class="fa fa-file-audio-o fa-3x"></i>',
                width: 50
            }]
    });
}