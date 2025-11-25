$(function () {
    $('[data-toggle="tooltip"]').tooltip();

    $(".start").click(function (e) {
        e.preventDefault();
        $(".well-intro").hide();
        $(".well-exam").show(); 
        buildPartialPregExamCalibracion(1);
    });

    $("#frmSaveCalibracionTestPve").submit(function (e) {
        e.preventDefault();

        var getJSON = function (name) {
            var obj = {
                ArrayOfT_GEND_OPCION_PARTE_PREGUNTA: {
                    T_GEND_OPCION_PARTE_PREGUNTA: []
                }
            };
            $('[name="' + name + '"]').each(function (index, elm) {
                var option = {
                    ID_OPCION_PARTE_PREGUNTA: $(elm).val(),
                    DESCRIPCION: $(elm).parent().data("text"),
                    FLG_RPTA_CORRECTA: $(elm).is(":checked") ? "1" : "0"
                };
                obj.ArrayOfT_GEND_OPCION_PARTE_PREGUNTA.T_GEND_OPCION_PARTE_PREGUNTA.push(option);
            });
            return JSON.stringify(obj);
        }

        var objData = {
            XID_PREG_EXAM_CALIBRACION: $("#XID_PREG_EXAM_CALIBRACION").val(),
            XID_CALIBRACION_TEST_PVE: $("#XID_CALIBRACION_TEST_PVE").val(),
            NRO_PREGUNTA: $("#NRO_PREGUNTA").intVal(),
            XML_RPTA_1: getJSON("XML_RPTA_1"),
            XML_RPTA_2: getJSON("XML_RPTA_2"),
            XML_RPTA_3: getJSON("XML_RPTA_3"),
            XML_RPTA_4: getJSON("XML_RPTA_4"),
            FLG_ULTIMA_PREGUNTA: $("#FLG_ULTIMA_PREGUNTA").val()
        };

        $.ajax({
            type: "POST",
            dataType: "json",
            url: "/PveCalibracionTest/AjaxSavePregExamCalibracion",
            data: objData,
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                if (!data.Rpta) {
                    showErrorModelState("frmSaveCalibracionTestPve", data.Errors);
                } else {
                    if (isTrue(objData.FLG_ULTIMA_PREGUNTA)) {
                        $(".btnControls").remove();
                        $("#divError").hide();
                        buildPartialCalibracionTestPve();
                    } else {
                        buildPartialPregExamCalibracion(objData.NRO_PREGUNTA + 1);
                    }
                }
                desbloqObject();
            }
        });
    });
});

function buildPartialPregExamCalibracion(NRO_PREGUNTA) {
    $("#partialPregExamCalibracion").html("");

    var objData = {
        XID_CALIBRACION_TEST_PVE: $("#XID_CALIBRACION_TEST_PVE").val(),
        NRO_PREGUNTA: NRO_PREGUNTA
    };

    $.ajax({
        type: "GET",
        dataType: "html",
        url: "/PveCalibracionTest/PartialPregExamCalibracion",
        data: objData,
        beforeSend: function () {
            bloquoteObject();
        },
        success: function (data) {
            $("#partialPregExamCalibracion").html(data);

            var $audio = $("#URL_AUDIO_ENUNCIADO");
            var audio = $audio[0];
            var $progressBar = $("#audioProgressBar");
            var $timeDisplay = $("#audioTime");
            var $audioPrefix = $("#audioPrefix");
            var $audioSuffix = $("#audioSuffix");

            $audio.on("timeupdate", function () {
                $audioPrefix.text("🔊 ");
                $audioSuffix.text("");

                var currentTime = Math.floor(audio.currentTime);
                var duration = Math.floor(audio.duration) || 1;

                var minutes = Math.floor(currentTime / 60);
                var seconds = currentTime % 60;

                var formattedTime =
                    (minutes < 10 ? "0" + minutes : minutes) + ":" +
                    (seconds < 10 ? "0" + seconds : seconds);

                $timeDisplay.text(formattedTime);

                var progressPercent = (currentTime / duration) * 100;
                $progressBar
                    .css("width", progressPercent + "%")
                    .attr("aria-valuenow", Math.floor(progressPercent));
            });

            $audio.on("ended", function () {
                $audioPrefix.text("Response time: ");
                $audioSuffix.text(" sec");

                var tiempoRestante = $("#TIEMPO_RESPUESTA").intVal();
                var tiempoInicial = tiempoRestante;

                $progressBar.addClass("progress-bar-warning");

                var interval = setInterval(function () {
                    if (tiempoRestante <= 0) {
                        clearInterval(interval);
                        $timeDisplay.text("00:00");
                        $progressBar.css("width", "0%").attr("aria-valuenow", 0);
                        $("#frmSaveCalibracionTestPve").submit();
                        return;
                    }

                    tiempoRestante--;

                    var minutes = Math.floor(tiempoRestante / 60);
                    var seconds = tiempoRestante % 60;

                    var formattedTime =
                        (minutes < 10 ? "0" + minutes : minutes) + ":" +
                        (seconds < 10 ? "0" + seconds : seconds);

                    $timeDisplay.text(formattedTime);

                    var progressPercent = (tiempoRestante / tiempoInicial) * 100;
                    $progressBar
                        .css("width", progressPercent + "%")
                        .attr("aria-valuenow", Math.floor(progressPercent));
                }, 1000);
            });

            desbloqObject();
        }
    });
}

function buildPartialCalibracionTestPve() {
    $("#partialPregExamCalibracion").html("");

    var objData = {
        XID_CALIBRACION_TEST_PVE: $("#XID_CALIBRACION_TEST_PVE").val()
    };

    $.ajax({
        type: "GET",
        dataType: "html",
        url: "/PveCalibracionTest/PartialCalibracionTestPve",
        data: objData,
        beforeSend: function () {
            bloquoteObject();
        },
        success: function (data) {
            $("#partialPregExamCalibracion").html(data);
            desbloqObject();
        }
    });
}
