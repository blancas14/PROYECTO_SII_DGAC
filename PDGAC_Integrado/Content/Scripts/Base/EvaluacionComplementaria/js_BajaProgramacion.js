$(document).ready(function () {
    
    $("#btnBajaProgramacion").bind("click", function () {
        GuardarBajaProgramacion();
    });



});

function GuardarBajaProgramacion() {

    if (validaProgramacion()) {

        var T_GENM_PROGRAMACION_IDE = {
            XID_PROGRAMACION_IDE: $("#XID_PROGRAMACION_IDE").val(),            
            MOTIVO: $("#MOTIVO").val()
        }

        $.ajax({
            datatype: 'json',
            contentType: "application/json",
            url: '/EvaluacionComplementaria/EliminarEval',
            type: 'POST',
            data: JSON.stringify({ objProgramacion: T_GENM_PROGRAMACION_IDE }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {


                if (!data.rpta) {
                    errorAddModelo("divErrorProgramar", "ulListaErrorProgramar", data.errores);
                } else {
                    $(".contenedor").modal('hide');
                    ajaxGrid.Refresh();
                }

                desbloqObject();

            }
        }).fail(function (jqxhr, textStatus, error) {
            var err = textStatus + ', ' + error;
            console.log("Request Failed: " + err);

            desbloqObject();
        });

    }

}

function validaProgramacion() {
    var objData = [];
    var flg = true;
    $(".valError").removeClass("valError");

    if ($("#MOTIVO").val().trim() == "") {
        flg = false;
        objData.push({ "MOTIVO": [{ ErrorMessage: "Debe ingresar el motivo" }] })
    }

    if (flg) {
        $("#divErrorProgramar").hide();
    }
    else {
        $("#divErrorProgramar").html('<strong>No se puede grabar</strong><ul id="ulListaErrorProgramar"></ul>');
        errorAddJS("divErrorProgramar", "ulListaErrorProgramar", objData)
    }

    return flg;
}
