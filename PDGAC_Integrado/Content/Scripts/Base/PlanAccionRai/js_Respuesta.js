$(function () {

    $('#file_solicitud').fileinput({
        language: 'es',
        showUpload: false,
        //maxFileSize: 5242880,
        //maxFileCount: 3,
        showPreview: false,
        //layoutTemplates: { actions: '<div class="file-actions">\n' + ' <div class="file-footer-buttons">\n' + '{delete}' + ' </div>\n' + ' {drag}\n' + ' <div class="clearfix"></div>\n' + '</div>', actionDelete: '<button type="button" class="kv-file-remove btn btn-xs btn-default" title="Eliminar archivo"><i class="glyphicon glyphicon-trash text-danger"></i></button>\n' },
        //allowedFileExtensions: ['docx', 'xlsx', 'pptx', 'pdf', 'doc', 'xls', 'ppt', 'png', 'jpg', 'jpeg', 'txt'],
    });
    $("#btnSaveRespuesta").click(function () {

        if (valida()) {
            if (validFileType()) {
                if (validCantFile()) {
                    if (validSizeFile()) {
                        saveRespuesta();
                    }
                }
            }
        }
    });
    

});

function saveRespuesta() {

    var formData = new FormData();

    var totalPdf = document.getElementById("file_solicitud").files.length;

    var RESPUESTA = $("#RESPUESTA").val();
    var XID_NOTIFICACION_RAI = $("#XID_NOTIFICACION_RAI").val();

    formData.append("RESPUESTA", RESPUESTA);
    formData.append("XID_NOTIFICACION_RAI", XID_NOTIFICACION_RAI);

    for (var i = 0; i < totalPdf; i++) {
        var file = document.getElementById("file_solicitud").files[i];
        formData.append("file_solicitud", file);
    }

    $.ajax({
        type: 'POST',
        url: '/PlanAccionRai/SaveRespuesta',
        data: formData,
        datatype: 'json',
        contentType: false,
        processData: false,
        beforeSend: function () {
            bloquoteObject();
        },
        success: function (data) {

            if (!data.rpta) {
                errorAddModelo("divErrorRespuesta", "ulListaErrorRespuesta", data.errores);
                desbloqObject();
                return;
            }

            bootbox.alert({
                title: "Notificación de Formalización",
                message: '<h4 class="text-center">' +
                    '<i class="fa fa-check-circle-o fa-4x text-success"></i>' +
                    '<br /><br />' +
                    data.errores +
                    '</h4>',
                callback: function () {
                    //$("#FLG_ENVIADO").val(data.flg_enviado);
                    $("#contenedor").modal('hide');
                    CargargridBandeja();
                    /*if (data.flg_situacion == 4) {
                        $("#btnAddMensaje").hide();
                    }*/
                }
            });

            desbloqObject();


        }
    });

}
function valida() {

    $(".valError").removeClass("valError");
    var objData = [];

    var flg = true;

    if ($("#RESPUESTA").val() == "") {
        flg = false;
        $("#RESPUESTA").parents("span").addClass("valError");
        objData.push({ "RESPUESTA": [{ ErrorMessage: "Debe ingresar un mensaje" }] })
    }


    if (flg) {
        $("#divErrorRespuesta").hide();
    }
    else {
        $("#divErrorRespuesta").html('<strong>No se puede grabar</strong><ul id="ulListaErrorRespuesta"></ul>');
        errorAddJS("divErrorRespuesta", "ulListaErrorRespuesta", objData)
    }

    return flg;
}


function validFileType() {

    $(".valError").removeClass("valError");
    var objData = [];

    var flg = true;
    var allowedExtensions = ['docx', 'xlsx', 'pptx', 'pdf', 'doc', 'xls', 'ppt', 'png', 'jpg', 'jpeg', 'txt'];
    var files = document.getElementById("file_solicitud").files;

    for (var i = 0; i < files.length; i++) {
        var file = files[i];
        var fileExtension = file.name.split('.').pop().toLowerCase();

        if (allowedExtensions.indexOf(fileExtension) === -1) {
            flg = false;
            objData.push({ "file_solicitud": [{ ErrorMessage: "El archivo " + file.name + " tiene una extensión no permitida." }] })
        }
    }


    if (flg) {
        $("#divErrorRespuesta").hide();
    }
    else {
        $("#divErrorRespuesta").html('<strong>No se puede grabar</strong><ul id="ulListaErrorRespuesta"></ul>');
        errorAddJS("divErrorRespuesta", "ulListaErrorRespuesta", objData)
    }

    return flg;
}


function validCantFile() {

    $(".valError").removeClass("valError");
    var objData = [];

    var flg = true;
    var totalFiles = document.getElementById("file_solicitud").files.length;
    console.log(totalFiles);

    if (totalFiles > 3) {
        flg = false;
        objData.push({ "file_solicitud": [{ ErrorMessage: "Ha excedido el límite de archivos permitidos (3)." }] })
    }


    if (flg) {
        $("#divErrorRespuesta").hide();
    }
    else {
        $("#divErrorRespuesta").html('<strong>No se puede grabar</strong><ul id="ulListaErrorRespuesta"></ul>');
        errorAddJS("divErrorRespuesta", "ulListaErrorRespuesta", objData)
    }

    return flg;
}


function validSizeFile() {

    $(".valError").removeClass("valError");
    var objData = [];

    var flg = true;
    var totalFiles = document.getElementById("file_solicitud").files.length;
    var maxSize = 5242880;

    for (var i = 0; i < totalFiles; i++) {
        var file = document.getElementById("file_solicitud").files[i];
        if (file.size > maxSize) {
            flg = false;
            objData.push({ "file_solicitud": [{ ErrorMessage: "El archivo " + file.name + " excede el tamaño máximo permitido." }] })
        }

    }


    if (flg) {
        $("#divErrorRespuesta").hide();
    }
    else {
        $("#divErrorRespuesta").html('<strong>No se puede grabar</strong><ul id="ulListaErrorRespuesta"></ul>');
        errorAddJS("divErrorRespuesta", "ulListaErrorRespuesta", objData)
    }

    return flg;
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