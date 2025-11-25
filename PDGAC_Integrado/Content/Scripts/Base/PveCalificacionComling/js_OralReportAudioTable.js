
$(function () {

     
$("#btnEnviarForm").click(function (event) {
    event.preventDefault();
    clearInterval(interval);
    registarEvaluacion();
});

 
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
    $("#btnPreviousQuestion").click(function (event) {
        event.preventDefault();
        let NRO_PREGUNTA = $("#XNRO_PREGUNTA").val();
        NRO_PREGUNTA = parseInt(NRO_PREGUNTA) - 1;
        buildPartialEvaluacionComlingPreg(NRO_PREGUNTA--);
    });


    $("#btnNextQuestion").click(function (event) {
        event.preventDefault();
        let NRO_PREGUNTA = $("#XNRO_PREGUNTA").val();
        NRO_PREGUNTA = parseInt(NRO_PREGUNTA) + 1;
        buildPartialEvaluacionComlingPreg(NRO_PREGUNTA);
    });

});
