$(document).ready(function () {


    $('#file_solicitud').fileinput({
        language: 'es',
        showUpload: false,
        //maxFileSize: 5242880,
        //maxFileCount: 3,
        showPreview: false,
        //layoutTemplates: { actions: '<div class="file-actions">\n' + ' <div class="file-footer-buttons">\n' + '{delete}' + ' </div>\n' + ' {drag}\n' + ' <div class="clearfix"></div>\n' + '</div>', actionDelete: '<button type="button" class="kv-file-remove btn btn-xs btn-default" title="Eliminar archivo"><i class="glyphicon glyphicon-trash text-danger"></i></button>\n' },
        //allowedFileExtensions: ['docx', 'xlsx', 'pptx', 'pdf', 'doc', 'xls', 'ppt', 'png', 'jpg', 'jpeg', 'txt'],
    });

    $("#FLG_ARCHIVO").bootstrapToggle({
        on: 'SI',
        off: 'NO'
    });

    $("#btnSaveArchivo").click(function () {

        if (valida()) {
            if (validFileType()) {
                if (validCantFile()) {
                    if (validSizeFile()) {
                        SaveArchivo();
                    }
                }
            }
        }

    });

});

function SaveArchivo() {

    var formData = new FormData();

    var totalPdf = document.getElementById("file_solicitud").files.length;

    var RESPUESTA = $("#RESPUESTA").val();
    var XID_SUCESO_AEREO = $("#XID_SUCESO_AEREO").val();
    var XID_OBSERVACION_CIAA = $("#XID_OBSERVACION_CIAA").val();
    var CODIGO_CIAA = $("#divCodigo").text();

    formData.append("RESPUESTA", RESPUESTA);
    formData.append("XID_SUCESO_AEREO", XID_SUCESO_AEREO);
    formData.append("XID_OBSERVACION_CIAA", XID_OBSERVACION_CIAA);
    formData.append("CODIGO_CIAA", CODIGO_CIAA);

    for (var i = 0; i < totalPdf; i++) {
        var file = document.getElementById("file_solicitud").files[i];
        formData.append("file_solicitud", file);
    }

    $.ajax({
        type: 'POST',
        url: '/BandejaCIAA/SaveRespuesta',
        data: formData,
        datatype: 'json',
        contentType: false,
        processData: false,
        beforeSend: function () {
            bloquoteObject();
        },
        success: function (data) {
            
            if (!data.rpta) {
                errorAddModelo("divErrorArchivo", "ulListaErrorArchivo", data.errores);
                desbloqObject();
                return;
            }

            bootbox.alert({
                title: "Notificación de Formalización de Investigación de Suceso Aéreo",
                message: '<h4 class="text-center">' +
                        '<i class="fa fa-check-circle-o fa-4x text-success"></i>' +
                        '<br /><br />' +
                        data.errores +
                        '</h4>',
                callback: function () {                    
                    $("#contenedor").modal('hide');
                    loadObservacion();
                }
            });

            desbloqObject();


        }
    });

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

function valida() {

    $(".valError").removeClass("valError");
    var objData = [];

    var flg = true;

    if ($("#RESPUESTA").val() == "") {
        flg = false;
        $("#RESPUESTA").parents("span").addClass("valError");
        objData.push({ "RESPUESTA": [{ ErrorMessage: "Debe ingresar una respuesta" }] })        
    }


    if (flg) {
        $("#divErrorArchivo").hide();
    }
    else {
        $("#divErrorArchivo").html('<strong>No se puede grabar</strong><ul id="ulListaErrorArchivo"></ul>');
        errorAddJS("divErrorArchivo", "ulListaErrorArchivo", objData)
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
        $("#divErrorArchivo").hide();
    }
    else {
        $("#divErrorArchivo").html('<strong>No se puede grabar</strong><ul id="ulListaErrorArchivo"></ul>');
        errorAddJS("divErrorArchivo", "ulListaErrorArchivo", objData)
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
        $("#divErrorArchivo").hide();
    }
    else {
        $("#divErrorArchivo").html('<strong>No se puede grabar</strong><ul id="ulListaErrorArchivo"></ul>');
        errorAddJS("divErrorArchivo", "ulListaErrorArchivo", objData)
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
        $("#divErrorArchivo").hide();
    }
    else {
        $("#divErrorArchivo").html('<strong>No se puede grabar</strong><ul id="ulListaErrorArchivo"></ul>');
        errorAddJS("divErrorArchivo", "ulListaErrorArchivo", objData)
    }

    return flg;
}