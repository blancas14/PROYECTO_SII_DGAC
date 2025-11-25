$(function () {

    
    $('#file_archivo').fileinput({
        language: 'es',
        showUpload: false,
        showPreview: false        
    });

    
    $("#btnSaveDiscusion").click(function () {

        //if (valida()) {
        //    SaveDiscusion();
        //}
        SaveDiscusion();
    });


});

function descargarArchivo(idx) {
    console.log(idx);
    var strRuta = "/DiscusionSlot/DownloadAdjuntos?"
    strRuta += "Index=" + idx;
    window.open(strRuta);
}

function countChar(ctrl, max) {
    var len = ctrl.value.length;
    if (len >= max) {
        ctrl.value = ctrl.value.substring(0, max);
        $(ctrl).parent().find(".char-num").text(0)
    } else {
        $(ctrl).parent().find(".char-num").text(max - len);
    }
}


function SaveDiscusion() {

    if (!valida()) {
        return;
    }


    var formData = new FormData();

    var o_Discusion = {
        XID_DISCUSION_SLOT: $("#XID_DISCUSION_SLOT").val(),
        COMENTARIO: $("#COMENTARIO").val(),
        ID_SITUACION_SLOT: $("#ID_SITUACION_SLOT").val()
    };

    var o_Discusion = JSON.stringify(o_Discusion);
    formData.append("o_Datos_Discusion", o_Discusion);

    var totalArchivo = document.getElementById("file_archivo").files.length;
    for (var i = 0; i < totalArchivo; i++) {
        var file = document.getElementById("file_archivo").files[i];
        formData.append("Documento", file);
    }


    $.ajax({
        datatype: 'json',
        contentType: "application/json",
        url: '/DiscusionSlot/SaveDiscusion',
        type: 'POST',
        contentType: false,
        processData: false,
        data: formData,
        beforeSend: function () {
            bloquoteObject();
        },
        success: function (data) {
            console.log(data);
            if (!data.rpta) {
                errorAddModelo("divErrorMensaje", "ulListaErrorMensaje", data.Errors);
                desbloqObject();
            } else {
                let mensajeTitulo = '';
                let mensajeTexto = '';

                if (data.dataCondicion === 1) {
                    mensajeTitulo = '¡Registro exitoso!';
                    mensajeTexto = 'La solicitud se ha registrado y notificado por correo con el siguiente código:';
                    codigoHTML = '<h3 class="text-primary"><strong>' + data.dataNumero + '</strong></h3>';
                } else if (data.dataCondicion === 0) {
                    mensajeTitulo = '¡Respuesta enviada!';
                    mensajeTexto = 'La respuesta se ha registrado correctamente. Se ha notificado al participante correspondiente.';
                    codigoHTML = '';
                } else {
                    mensajeTitulo = 'Operación no realizada';
                    mensajeTexto = 'El registro no ha sido procesado.';
                    codigoHTML = '';
                }

                bootbox.alert({
                    title: "Notam",
                    message: '<div class="text-center">' +
                        '<i class="fa fa-check-circle-o fa-4x text-success"></i>' +
                        '<br /><br />' +
                        '<h2 class="text-success"><strong>' + mensajeTitulo + '</strong></h2>' +
                        '<h3><strong>' + mensajeTexto + '</strong></h3>' +
                        codigoHTML +
                        '</div>',
                    callback: function () {
                        window.location = "/DiscusionSlot/IndexUser";
                    }
                });
            }
            desbloqObject();
        }
    }).fail(function (jqxhr, textStatus, error) {
        var err = textStatus + ', ' + error;
        console.log("Request Failed: " + err);
    });

}


function valida() {

    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;
        
    if ($("#COMENTARIO").val() == "") {
        flg = false;
        $("#COMENTARIO").parents("span").addClass("valError");
        objData.push({ "COMENTARIO": [{ ErrorMessage: "Debe ingresar un comentario" }] })
    }
    
        
    // Validar Archivos
    var archivos = document.getElementById("file_archivo").files;
    var extensionesPermitidas = ['docx', 'xlsx', 'pptx', 'pdf', 'doc', 'xls', 'ppt', 'png', 'jpg', 'jpeg', 'txt', 'avi', 'mpeg', 'rar', 'zip', 'mp4'];
    var maxSizeMB = 5;
    var maxFiles = 5;

    if (archivos.length > 0) {
        if (archivos.length > maxFiles) {
            flg = false;
            objData.push({ "file_archivo": [{ ErrorMessage: "Solo se permite subir hasta 5 archivos." }] });
        } else {
            for (var i = 0; i < archivos.length; i++) {
                var archivo = archivos[i];
                var ext = archivo.name.split('.').pop().toLowerCase();
                var sizeMB = archivo.size / (1024 * 1024);

                if (!extensionesPermitidas.includes(ext)) {
                    flg = false;
                    objData.push({ "file_archivo": [{ ErrorMessage: "El archivo '" + archivo.name + "' tiene una extensión no permitida." }] });
                }

                if (sizeMB > maxSizeMB) {
                    flg = false;
                    objData.push({ "file_archivo": [{ ErrorMessage: "El archivo '" + archivo.name + "' supera el tamaño máximo de 5 MB." }] });
                }
            }
        }
    }


    if (flg) {
        $("#divErrorMensaje").hide();
    }
    else {
        $("#divErrorMensaje").html('<strong>No se puede grabar</strong><ul id="ulListaErrorMensaje"></ul>');
        errorAddJS("divErrorMensaje", "ulListaErrorMensaje", objData)
    }

    return flg;
}

function eliminarArchivo(idx) {

    $('#' + idx).remove();
}