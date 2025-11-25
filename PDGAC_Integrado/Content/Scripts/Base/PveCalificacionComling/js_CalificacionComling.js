$(function () {
    $(document).ready(function () {
        if ($("#sidebar").is(":visible")) {
            $("#toggleSidebar").trigger("click");
        }
    });
    $('#btnFinalizar').on('click', function (vent) {
        vent.preventDefault();
        let resultados = [];

        // Obtener todos los valores únicos de criterios (dimensiones)
        let criterios = new Set();

        $('[data-tipo-control="choicescore"]').each(function () {
            criterios.add($(this).data('id-criterio'));
        });
        criterios.forEach(function (criterio) {
            let confSelect = $(`[name="choiceconf_score_${criterio}"]`);
            let dimSelect = $(`[name="choicedim_score_${criterio}"]`);

            let confVal = confSelect.val();
            let dimVal = dimSelect.val();

            resultados.push({
                ID_EVALUACION_COMLING_PVE: $("#XID_EVALUACION_COMLING_PVE").val(),
                ID_DIM_RATING_FORM: criterio,
                ID_CONFIDENCE_SCORE: confVal,
                ID_DIM_RATING_SCORE: dimVal
            });
        });
        

        let incompletos = resultados.filter(r => r.ID_CONFIDENCE_SCORE === '' || r.ID_DIM_RATING_SCORE === '');
        if (incompletos.length > 0) {
            alert("Por favor completa todos los campos antes de guardar.");
            return;
        }

        
        $.ajax({
            url: '/PveCalificacionComling/AjaxSaveCalificacionIntraComlingPve',
            type: 'POST',
            contentType: 'application/json',
            data: JSON.stringify(resultados),
            success: function (response) {
               
                if (response.Rpta) {
                    alert('Datos guardados correctamente.');
                } else {
                    mostrarModalMessage(response.Errors);
                }
            },
            error: function () {
                alert('No se registró la información, contactar con el administrador');
            }
        });

    });


});
function mostrarModalMessage(mensaje) {
    $("#modalMessageBody").text(mensaje);
    $("#modalMessage").modal("show");
}


