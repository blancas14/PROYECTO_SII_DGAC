$(document).ready(function () {
    $("#btnAddObs").on("click", function (e) {
        var _flg = false;
        var count_tr = $('#tableObs > tbody  > tr').length;

        if (count_tr > 0) {
            $('#tableObs > tbody  > tr').each(function () {
                if ($.trim($(this).closest('tr').find("textarea").val()).length > 0) {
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
        if (_flg) {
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
    var l_Observacion = [];
    $('#tableObs > tbody  > tr').each(function () {
        var BEParameter = {
            str_Nombre: $(this).closest('tr').find("textarea").val()
        }
        l_Observacion.push(BEParameter);
    });

    var T_GENM_PV_PASO_SOLICITUD_PERM = {
        XID_PV_PASO_SOLICITUD_PERM: 0,
        XID_PV_SOLICITUD_PERMISO: $("#XID_PV_SOLICITUD_PERMISO").val(),      
        XID_PV_SITUACION_PERMISO: $("#XID_PV_SITUACION_PERMISO").val()
    };

    console.log(l_Observacion);
    console.log(T_GENM_PV_PASO_SOLICITUD_PERM);

    $.ajax({
        datatype: 'json',
        contentType: "application/json",
        url: '/PvPermisoVuelo/SaveIndicaPaso',
        type: 'POST',
        data: JSON.stringify({
            l_Observacion: l_Observacion,
            o_GENM_PV_PASO_SOLICITUD_PERM: T_GENM_PV_PASO_SOLICITUD_PERM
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
                bootbox.alert({
                    message: data.message,
                    callback: function () {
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




