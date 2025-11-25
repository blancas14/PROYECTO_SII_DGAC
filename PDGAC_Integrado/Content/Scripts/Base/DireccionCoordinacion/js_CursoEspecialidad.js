$(document).ready(function () {
   
    var maxLength = 500;
    $('#OBJETIVO_ESPECIALIDAD').keyup(function () {
        var length = $(this).val().length;
        var length = maxLength - length;
        $('#chars').text(length + ' caracteres restantes');
    });

    

});

$("#btnRegistrarCurso").bind("click", function () {

    var T_GEND_PROGRAMA_ESPECIALIDAD = {
            XID_DPROGRAMA_ESPECIALIDAD: $("#XID_DPROGRAMA_ESPECIALIDAD").val().trim(),
            XID_DIRECCION_COORDINACION: $("#XID_DIRECCION_COORDINACION").val().trim(),
            CONTENIDO_DIRIGIDO: $("#CONTENIDO_DIRIGIDO").val().trim(),
            NOMBRE_ESPECIALIDAD: $("#NOMBRE_ESPECIALIDAD").val().trim(),
            OBJETIVO_ESPECIALIDAD: $("#OBJETIVO_ESPECIALIDAD").val().trim(),
            FRECUENCIA: $("#FRECUENCIA").val().trim()
        }

        $.ajax({
            datatype: 'json',
            contentType: "application/json",
            url: '/DireccionCoordinacion/SaveCursoEspecialidad',
            type: 'POST',
            data: JSON.stringify({ objGEND_PROGRAMA_ESPECIALIDAD: T_GEND_PROGRAMA_ESPECIALIDAD }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {

                if (!data.rpta) {
                    errorAddModelo("divErrorCurso", "ulListaErrorCurso", data.errores);
                } else {

                    $("#contenedor").modal('hide');
                    CargaCursos();
                    $(".div_temario").hide();
                    $(".div_funciones").hide();
                    $(".div_Datafunciones").html("")
                }

                desbloqObject();

            }
        }).fail(function (jqxhr, textStatus, error) {
            var err = textStatus + ', ' + error;
            console.log("Request Failed: " + err);
            desbloqObject();
        });

});
