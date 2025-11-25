$(document).ready(function () {

    $("#btnAddObs").on("click", function (e) {

        var _flg = false;
        var count_tr = $('#tableObs > tbody  > tr').length;
        if (count_tr > 0) {

            $('#tableObs > tbody  > tr').each(function () {

                if ($.trim($(this).closest('tr').find("textarea").val()).length > 0){
                    _flg = true;
                    $(this).closest('tr').find("textarea").removeClass("valError");
                }
                    
                else {
                    $(this).closest('tr').find("textarea").attr("placeholder", "INGRESE UNA OBSERVACIÓN");
                    $(this).closest('tr').find("textarea").addClass("valError");
                    _flg = false;
                    return false;
                }
                
            });

        }
        else {
            _flg = true;
        }
            
        if (_flg)
        {
            if (Valida_Count_Observacion())
                $('#tableObs').append("<tr><td><a title='Quitar Observación' class='btn-secundary btnRemoveObs btn btn-default btn-xs'><span class='fa fa-remove'></span>&nbsp;<b>Eliminar Observación</b></a><textarea maxlength='450' class='ObsPermiso form-control' rows='6'></textarea></td></tr>");
            else {
                $("#div_mesage").show('slow');
                $(".p_mesage").html('<b>No se puede continuar</b><br>Solo estan permitidos registrar 5 observaciones');
            }
        }
 
    });

    $('body').on("click", ".btnRemoveObs", function () {
        $(this).closest('tr').remove();

        if ($('#tableObs tr').length < 5) {
            $("#div_mesage").hide('slow');
            $(".p_mesage").html('');
        }
    });
});

function Valida_Count_Observacion() {
    var flg = false;

    if ($('#tableObs tr').length < 5)
        flg = true;

    return flg;
}

$("#btnSendAprobacion").on("click", function () {
    debugger;
    var l_Observacion = [];
    $('#tableObs > tbody  > tr').each(function () {
        var BEParameter = {
            str_Nombre: $(this).closest('tr').find("textarea").val()
        }
        l_Observacion.push(BEParameter);
    });

    var T_GENM_PASO_PERMISO_AUT = {
        XID_PERMISO_VUELO: $("#XID_PERMISO_VUELO").val(),
        XID_PASO_PERMISO_AUT: $("#XID_PASO_PERMISO_AUT").val(),
        XID_SITUACION_PERMISO_AUT: $("#XID_SITUACION_PERMISO_AUT").val()
    };

    console.log(l_Observacion);

    console.log(T_GENM_PASO_PERMISO_AUT);
    
    
    $.ajax({
        datatype: 'json',
        contentType: "application/json",
        url: '/TramitePVN/SaveIndicaPaso',
        type: 'POST',
        data: JSON.stringify({
            l_Observacion: l_Observacion,
            o_GENM_PASO_PERMISO_AUT: T_GENM_PASO_PERMISO_AUT
        }),
        beforeSend: function () {
            bloquoteObject();
        },
        success: function (data) {

            console.log(data);
            if (!data.rpta) {
                errorAddModelo("divError", "ulListaError", data.errores);
            } else {
                $("#contenedor").modal('hide');
                ajaxGrid.Refresh();
                //MOSTRAMOS UN MENSAJE AMIGABLE
                bootbox.alert({
                    message: data.message,
                    callback: function () {
                        //$(location).attr("href", data.url);
                        window.location.reload();
                    }
                })
            }

            desbloqObject();

        }
    }).fail(function (jqxhr, textStatus, error) {
        var err = textStatus + ', ' + error;
        console.log("Request Failed: " + err);
        desbloqObject();
    });
    
});




