$(function () {


    
    if ($("#ID_TIPO_EVALUADOR_PVE").val() == "1") {
        $('#cboConformidad').val($("#CONFOR_CALIFI_LINGUISTICO").val());
    } else {
        $('#cboConformidad').val($("#CONFOR_CALIFI_OPERACIONAL").val());
    }
    

    var hub = $.connection.interatingHub;
    hub.client.pong = function (m) { console.log('[PONG]', m); };
    hub.client.dataChanged = function (payload) {
        // Actualiza la UI según el tipo de evento
        if (payload.type === "update") {            
            location.reload();            
        }
    };

    $.connection.hub.start().done(function () {
        // opcional: unirte a grupo si usas Groups
        // hub.server.joinPage("item:" + someId);
    });


    function obtenerDatosInterRating() {
        let resultados = [];
        let comentarios = [];

        let criterios = new Set();
        $('[data-tipo-control="choicescore_intra"]').each(function () {
            criterios.add($(this).data('id-criterio'));
        });

        criterios.forEach(function (criterio) {
            let confSelect = $(`[name="choiceconf_score_intra_${criterio}"]`);
            let confVal = confSelect.val();

            resultados.push({
                ID_EVALUACION_COMLING_PVE: $("#XID_EVALUACION_COMLING_PVE").val(),
                ID_DIM_RATING_FORM: criterio,
                ID_CONFIDENCE_SCORE: confVal
            });
        });

        $("textarea[data-tipo-control='comentario_general']").each(function () {
            let dimension = $(this).attr("id").replace("comentario_", "");
            let texto = $(this).val().trim();

            //if (texto.trim() !== "") {
                comentarios.push({
                    ID_EVALUACION_COMLING_PVE: $("#XID_EVALUACION_COMLING_PVE").val(),
                    ID_DIM_RATING_FORM: dimension,
                    DESCRIPCION: texto
                });
            //}
        });

        return {
            IntraRating: resultados,
            comentarios: comentarios
        };
    }

    $('#btnRegistrar').on('click', function (vent) {
        vent.preventDefault();
        let data = obtenerDatosInterRating();
        
        let incompletos = data.IntraRating.filter(r => !r.ID_CONFIDENCE_SCORE || r.ID_CONFIDENCE_SCORE.trim() === "");
        if (incompletos.length > 0) {
            alert("Por favor completa todos los campos antes de guardar.");
            return;
        }
         
       



        bootbox.confirm({
            message: '<i class="fa fa-exclamation"></i><h2>Are you sure you want to save this record?</h2>',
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

                    // Enviar por AJAX
                    $.ajax({
                        url: '/PveCalificacionComling/AjaxSaveCalificacionInterComlingPve',
                        type: 'POST',
                        contentType: 'application/json',
                        data: JSON.stringify(data),
                        success: function (response) {
                            if (response.Rpta) {
                                toastr.success(response.Message);
                                setTimeout(function () {
                                    window.location.href = '/PveCalificacionComling/Index';
                                }, 1500);
                            } else {
                                toastr.error(response.Errors || "Error al guardar la información.");
                            }
                        },
                        error: function () {
                            toastr.error("Error en la comunicación con el servidor.");
                        }
                    });// fin de $.ajax
                   
                }
            }
        });



    });


    $('#cboConformidad').on('change', function () {
        let selectedValue = $(this).val();

        if (!selectedValue) {
            // Omitir si no se seleccionó nada
            return;
        }

        // Armar el objeto que se enviará
        let xdata = {
            
            XID_EVALUACION_COMLING_PVE: $("#XID_EVALUACION_COMLING_PVE").val(),
            XID_CONFORMIDAD_EVALUADOR: selectedValue
        };
        //debugger;
        // Hacer la llamada AJAX
        $.ajax({            

            url: '/PveCalificacionComling/AjaxSaveConformidadCalificadorComlingPve',
            type: 'POST',
            headers: {
                'X-Requested-With': 'XMLHttpRequest',                         // para [AjaxOnly]
                'RequestVerificationToken': $('input[name="__RequestVerificationToken"]').val() // para [ValidateAntiForgeryToken]
            },
            data: {
                
                    XID_EVALUACION_COMLING_PVE: $("#XID_EVALUACION_COMLING_PVE").val(),
                    XID_CONFORMIDAD_EVALUADOR: selectedValue
                  },
            dataType:'json',
            success: function (response) {
                if (response.Rpta) {
                    toastr.success(response.Message || 'Guardado exitosamente');
                } else {
                    toastr.error(response.Errors || 'Error al guardar el valor.');
                }
            },
            error: function () {
                toastr.error("Error de comunicación con el servidor.");
            }
        });
    });


});


