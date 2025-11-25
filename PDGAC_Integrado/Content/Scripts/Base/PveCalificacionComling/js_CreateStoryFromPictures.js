

$(function () {

    $(document).on("change", "select[data-tipo-control='choice']", function () {
        const selected = $(this).val();
        const dim = $(this).data("name-dim");
        const criterio = $(this).data("id-criterio");
        const textarea = $(`#comentario_${dim}_${criterio}`);
        const activo = selected && selected !== "Select";
        textarea.prop("readonly", !activo);
        //if (!activo) textarea.val("");
    });

    $(document).on("change", "input[type='checkbox'][data-tipo-control='checkbox']", function () {
        var isChecked = $(this).is(":checked");
        var target = $(this).data("target");

        if (target) {
            const textarea = $(target);
            if (isChecked) {
                textarea.prop("readonly", false);
            } else {
                textarea.prop("readonly", true);
            }
        }
    });
    function startProgressCreateStory() {
    
    let progressBar = $("#progress-bar-create-story");
    let timeLeftLabel = $("#time-left-create-story");
    let recordingSection = $("#recording-section-state-create-story");
    let width = 0;

    let tiempo_preparacion = $("#TIEMPO_PREPARACION").val();
    let timeLeft = tiempo_preparacion;

    let interval = setInterval(async function () {
        width += 100 / tiempo_preparacion;
        timeLeft--;

        progressBar.css("width", width + "%");
        timeLeftLabel.text("00:" + (timeLeft < 10 ? "0" + timeLeft : timeLeft));

        if (width >= 100 || timeLeft <= 0) {
            clearInterval(interval);

            // Espera a que el sonido termine antes de continuar
            await playBeep();

            // Esto se ejecutará SOLO después de que el sonido haya terminado
            recordingSection.removeClass("hidden").addClass("visible");
            startRecordingCreateStory(); // Este solo se llama después de que playBeep haya terminado
        }
    }, 1000);

    }

    function buildPartialEvaluacionComlingPreg(XNRO_PREGUNTA) {
    var objData = {
        XID_EVALUACION_COMLING_PVE: $("#XID_EVALUACION_COMLING_PVE").val(),
        NRO_PREGUNTA: XNRO_PREGUNTA,
        XID_RATING_FORM_PVE: $("#XID_RATING_FORM_PVE").val()
    };
    $("#partialCaliicacionComlingPreg").html("");
     

    $.ajax({
        type: "GET",
        dataType: "html",
        url: "/PveCalificacionComling/EvaluacionComlingPreg",
        data: objData,
        beforeSend: function () {
            bloquoteObject();
        },
        success: function (data) {
            $("#partialCaliicacionComlingPreg").html(data);
        },
        complete: function (xhr, status) {
            desbloqObject();
        }
    });
}

    function registrarCalificacion(flag) {
        var criterios = [];
        var scores = [];
        // Inputs tipo checkbox
        $("input[type='checkbox'][data-tipo-control='checkbox']").each(function () {
            criterios.push({
                TIPO_CONTROL: "checkbox",
                ID_DIM_RATING_FORM: $(this).data("name-dim"),
                ID_CRITERIO_RATING_FORM: $(this).data("id-criterio"),
                VALOR_RESPUESTA: $(this).is(":checked") ? "1" : "0"
            });
        });
        // Select tipo choice
        $("select[data-tipo-control='choice']").each(function () {
            criterios.push({
                TIPO_CONTROL: "choice",
                ID_DIM_RATING_FORM: $(this).data("name-dim"),
                ID_CRITERIO_RATING_FORM: $(this).data("id-criterio"),
                VALOR_RESPUESTA: $(this).val()
            });
        });
        // Radio tipo range
        $("input[type='radio'][data-tipo-control='range']:checked").each(function () {
            criterios.push({
                TIPO_CONTROL: "range",
                ID_DIM_RATING_FORM: $(this).data("name-dim"),
                ID_CRITERIO_RATING_FORM: $(this).data("id-criterio"),
                VALOR_RESPUESTA: $(this).val()
            });
        });
        // Comentarios
        $("textarea[data-tipo-control='comentario']").each(function () {
            criterios.push({
                TIPO_CONTROL: "comentario",
                ID_DIM_RATING_FORM: $(this).data("name-dim"),
                ID_CRITERIO_RATING_FORM: $(this).data("id-criterio"),
                VALOR_RESPUESTA: $(this).val(),
                COMENTARIO: $(this).val()
            });
        });

        $("select[data-tipo-control='choicescore']").each(function () {
            scores.push({
                TIPO_CONTROL: "choicescore",
                ID_DIM_EVALUACION_PVE: $(this).data("name-dim"),
                DESC_DIM_EVALUACION_PVE: $(this).data("id-criterio"),
                ID_SCORE_COMLING_PVE: $(this).val()
            });
        });

        $.ajax({
            url: '/PveCalificacionComling/AjaxSaveCalificacionComlingPve',
            type: 'POST',
            contentType: 'application/json',
            data: JSON.stringify({
                ID_EVALUACION_COMLING_PVE: $("#XID_EVALUACION_COMLING_PVE").val(),
                NRO_PREGUNTA: $("#XNRO_PREGUNTA").val(),
                ID_FORMATO_PREGUNTA_PVE: $("#ID_FORMATO_PREGUNTA_PVE").val(),
                IdUsuario: $("#ID_USUARIO_CALIFICADOR").val(),
                COMENTARIO: $("#comentario_general").val(),
                Respuestas: criterios,
                ScoreParcial: scores
            }),
            success: function (response) {

                if (response.Rpta) {
                    if (flag) {
                        mostrarModalMessage('Datos guardados correctamente.');
                    }
                } else {
                    mostrarModalMessage(response.Errors);
                }
            },
            error: function () {
                mostrarModalMessage('No se registró la información, contactar con el administrador');
            }
        });
    }
    let listaPreguntas = [];
    $("li.pregunta-clickable").each(function () {
        let nro = $(this).data("nro-pregunta");
        if (nro !== undefined && nro !== null) {
            listaPreguntas.push(parseInt(nro));
        }
    });

    function obtenerIndicePreguntaActual() {
        const actual = parseInt($("#XNRO_PREGUNTA").val(), 10);
        return listaPreguntas.indexOf(actual);
    }

    function cambiarPregunta(direccion) {
        const index = obtenerIndicePreguntaActual();

        if (index === -1) return; // No se encuentra en la lista

        const nuevoIndex = index + direccion;

        if (nuevoIndex >= 0 && nuevoIndex < listaPreguntas.length) {
            const nuevaPregunta = listaPreguntas[nuevoIndex];
            registrarCalificacion(false);
            buildPartialEvaluacionComlingPreg(nuevaPregunta);
        } else if (direccion === 1 && nuevoIndex === listaPreguntas.length) {
            // Si está al final y da click en siguiente
            buildPartialEvaluacionComlingPreg(100);
        }
    }

    // Botón anterior
    $("#btnPreviousQuestion").click(function (e) {
        e.preventDefault();
        cambiarPregunta(-1);
    });

    // Botón siguiente
    $("#btnNextQuestion").click(function (e) {
        e.preventDefault();
        cambiarPregunta(1);
    });
    // Botón guardar
    $("#btnGuardarCalificacion").click(function (e) {
        e.preventDefault();
        registrarCalificacion(true);
    });
    function mostrarModalMessage(mensaje) {
        $("#modalMessageBody").text(mensaje);
        $("#modalMessage").modal("show");
    }
});