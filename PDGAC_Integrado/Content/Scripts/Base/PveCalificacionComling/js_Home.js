

$(function () {
    $(document).ready(function () {
        $(document).on("click", "li.pregunta-clickable", function () {
            var nro = $(this).data("nro-pregunta"); 
         
            console.log("nro",nro);
            $(".wtree li > span").removeClass("seleccionado")
            $(this).children("span").addClass("seleccionado");
            buildPartialEvaluacionComlingPreg(nro);
        });
        $("#toggleSidebar").click(function () {
            let $sidebar = $("#sidebar");
            let $main = $("#mainContent");

            if ($sidebar.is(":visible")) {
                $sidebar.hide();
                $main.removeClass("col-md-9").addClass("col-md-12");
                $(this).html("⏪"); // Icono de mostrar
            } else {
                $sidebar.show();
                $main.removeClass("col-md-12").addClass("col-md-9");
                $(this).html("⏩"); // Icono de ocultar
            }
        });
    });
    
    let listaPreguntas = [];
    $("li.pregunta-clickable").each(function () {
        let nro = $(this).data("nro-pregunta");
        if (nro !== undefined && nro !== null) {
            listaPreguntas.push(parseInt(nro));
        }
    });

     

    function buildPartialEvaluacionComlingPreg(nroPregunta) {
        
         
        $("#partialEvaluacionComlingPreg").html("");

        var objData = {
            XID_EVALUACION_COMLING_PVE: $("#XID_EVALUACION_COMLING_PVE").val(),
            NRO_PREGUNTA: nroPregunta,
            XID_RATING_FORM_PVE : $("#XID_RATING_FORM_PVE").val()
        };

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
    let primeraPregunta = listaPreguntas.length > 0 ? listaPreguntas[0] : null;
    buildPartialEvaluacionComlingPreg(primeraPregunta);

   
     
});


