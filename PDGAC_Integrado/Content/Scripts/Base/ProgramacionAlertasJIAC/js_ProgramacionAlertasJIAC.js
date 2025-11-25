$(document).ready(function () {

    $("#COLOR").kendoColorPicker({
        palette: "websafe"
    });

    if ($('#FLG_NOTIFICACION').is(':checked')) {
        enabledDiv("div_param");
    }
    else {
        disableDiv("div_param");
        Limpiar();
    }

    $('#FLG_NOTIFICACION').click(function () {
        if ($('#FLG_NOTIFICACION').is(':checked')) {
            enabledDiv("div_param");
        }
        else {
            disableDiv("div_param");
            Limpiar();
        }
    });

});



$("#btnRegistrarParametros").bind("click", function () {

    if (ValidaDatos())
    {
    var T_MAE_ACCION_CONTROL_DGAC = {
            ID_ACCION_CONTROL: 0,
            COLOR: $("#COLOR").val().trim(),
            FLG_NOTIFICACION: $('#FLG_NOTIFICACION').is(':checked') == true ? true : false,
            CANT_DIAS_VENC_NOTIF:$('#CANT_DIAS_VENC_NOTIF').val(),
            FLG_CALENDARIO: $('#FLG_CALENDARIO').is(':checked') == true ? true : false,
            FLG_CORREO: $('#FLG_CORREO').is(':checked') == true ? true : false,
            ID_USUARIO_REG: null,
            FEC_REG: null,
            ID_USUARIO_ACT: null,
            FEC_ACT: null,
            XID_ACCION_CONTROL: $("#XID_ACCION_CONTROL").val().trim()

        }

        console.log(T_MAE_ACCION_CONTROL_DGAC);

        $.ajax({
            datatype: 'json',
            contentType: "application/json",
            url: '/ProgramacionAlertasJIAC/SaveDisposicion',
            type: 'POST',
            data: JSON.stringify({ objAccionControl: T_MAE_ACCION_CONTROL_DGAC }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {

                console.log(data);
                if (!data.rpta) {
                    errorAddModelo("divErrorDisposicion", "ulListaErrorDisposicion", data.errores);
                } else {

                    $("#contenedor").modal('hide');
                    cargarGridDisposicionAlerta();

                }

                desbloqObject();

            }
        }).fail(function (jqxhr, textStatus, error) {
            var err = textStatus + ', ' + error;
            console.log("Request Failed: " + err);
            desbloqObject();
        });
    }

});

function ValidaDatos() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($('#FLG_NOTIFICACION').is(':checked')) {

        if ($("#COLOR").val().trim() == "") {
            flg = false;
            $('#COLOR').parents("span").addClass("valError");
            objData.push({ "COLOR": [{ ErrorMessage: "Debe Seleccionar un color" }] })
        }
        if ($("#CANT_DIAS_VENC_NOTIF").val().trim() == "" || parseInt($("#CANT_DIAS_VENC_NOTIF").val().trim()) < 1) {
            flg = false;
            objData.push({ "CANT_DIAS_VENC_NOTIF": [{ ErrorMessage: "Debe ingresar una Cantidad correcta de dias" }] })
        }

        var count=$(".Notificacion:checkbox:checked").length;
        
        if (count==0) {
            flg = false;
            $('.flg-label').addClass("valError");
            objData.push({ "FLG_CALENDARIO": [{ ErrorMessage: "Debe seleccionar almenos una opcion (Calendario y/o Correo)" }] })
        }
        

        
    }


    if (flg) {
        $("#divErrorDisposicion").hide();
    }
    else {
        $("#divErrorDisposicion").html('<strong>No se puede grabar</strong><ul id="ulListaErrorDisposicion"></ul>');
        errorAddJS("divErrorDisposicion", "ulListaErrorDisposicion", objData)
    }

    return flg;
}

function Limpiar() {
    
    $("#CANT_DIAS_VENC_NOTIF").val('');
    $("#FLG_CALENDARIO").prop('checked', false);
    $("#FLG_CORREO").prop('checked', false);

}