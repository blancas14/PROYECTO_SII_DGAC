$(document).ready(function () {
    
    $('#COMENTARIO').summernote({
        toolbar: [
          ['fontsize', ['fontsize']],
          ['fontname', ['fontname']],
          ['paragraph', ['paragraph']],
          ['strikethrough', ['strikethrough']],
          ['color', ['color']],
          ['italic', ['italic']],
          ['underline', ['underline']],
          ['bold', ['bold']],
          ['ul', ['ul']],
          ['ol', ['ol']],
          ['clear', ['clear']],
          ['view', ['codeview']],
          ['insert', ['link', 'picture', 'video']]

        ],
        height: 200
    });

});


function validDatos() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($("#DESCRIPCION").val().trim() == "") {
        flg = false;
        objData.push({ "DESCRIPCION": [{ ErrorMessage: "Debe ingresar la descripción" }] })
    }
    if ($("#COMENTARIO").val().trim() == "") {
        flg = false;
        objData.push({ "COMENTARIO": [{ ErrorMessage: "Debe ingresar un párrafo" }] })
    }    

    if (flg) {
        $("#divError").hide();
    }
    else {
        $("#divError").html('<strong>No se puede grabar</strong><ul id="ulListaError"></ul>');
        errorAddJS("divError", "ulListaError", objData)
    }

    return flg;
}

$("#btnRegistrar").click(function () {
    if (validDatos()) {

        var T_MAE_TIPO_NOTIFICACION_DSA = {
            XID_TIPO_NOTIFICACION_DSA: $("#XID_TIPO_NOTIFICACION_DSA").val(),            
            DESCRIPCION: $("#DESCRIPCION").val(),
            COMENTARIO: $("#COMENTARIO").val(),
            FLG_ESTADO: $('#FLG_ESTADO').is(':checked') == true ? true : false,
            ID_USUARIO_REG: $("#ID_USUARIO_REG").val(),
            FEC_REG: $("#FEC_REG").val(),
            ID_USUARIO_ACT: $("#ID_USUARIO_ACT").val(),
            FEC_ACT: $("#FEC_ACT").val()            
        };

        $.ajax({
            datatype: 'json',
            contentType: "application/json",
            url: '/TipoNotificacionDSA/SaveTipoNotificacion',
            type: 'POST',
            data: JSON.stringify({ objData: T_MAE_TIPO_NOTIFICACION_DSA }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                console.log(data);
                if (!data.rpta) {
                    errorAddModelo("divError", "ulListaError", data.errores);
                } else {
                    $("#contenedor").modal('hide');
                    cargarGrid();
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