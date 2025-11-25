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

    $("#ID_SITUACION_FO").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            // selectedIndex of -1 indicates custom value
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
        }
    });

    $("#btnSaveMensaje").click(function () {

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

    var DESCRIPCION = $("#DESCRIPCION").val();
    var XID_NOTIFICACION_RAI = $("#XID_NOTIFICACION_RAI").val();
    var ID_SITUACION_FO = $("#ID_SITUACION_FO").val();

    formData.append("DESCRIPCION", DESCRIPCION);
    formData.append("XID_NOTIFICACION_RAI", XID_NOTIFICACION_RAI);
    formData.append("ID_SITUACION_FO", ID_SITUACION_FO);

    for (var i = 0; i < totalPdf; i++) {
        var file = document.getElementById("file_solicitud").files[i];
        formData.append("file_solicitud", file);
    }

    $.ajax({
        type: 'POST',
        url: '/PlanAccionRai/SaveMensaje',
        data: formData,
        datatype: 'json',
        contentType: false,
        processData: false,
        beforeSend: function () {
            bloquoteObject();
        },
        success: function (data) {

            if (!data.rpta) {
                errorAddModelo("divErrorMensaje", "ulListaErrorMensaje", data.errores);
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
                    $("#FLG_ENVIADO").val(data.flg_enviado);
                    $("#contenedor").modal('hide');
                    CargargridBandeja();
                    if (data.flg_situacion == 4) {
                        $("#btnAddMensaje").hide();
                    }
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

    if ($("#DESCRIPCION").val() == "") {
        flg = false;
        $("#DESCRIPCION").parents("span").addClass("valError");
        objData.push({ "DESCRIPCION": [{ ErrorMessage: "Debe ingresar un mensaje" }] })
    }
    if ($("#ID_SITUACION_FO").data("kendoComboBox").value() == null || $("#ID_SITUACION_FO").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="ID_SITUACION_FO_listbox"]').parents("span").addClass("valError");
        objData.push({ "ID_SITUACION_FO": [{ ErrorMessage: "Debe seleccionar la situación" }] })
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
        $("#divErrorMensaje").hide();
    }
    else {
        $("#divErrorMensaje").html('<strong>No se puede grabar</strong><ul id="ulListaErrorMensaje"></ul>');
        errorAddJS("divErrorMensaje", "ulListaErrorMensaje", objData)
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
        $("#divErrorMensaje").hide();
    }
    else {
        $("#divErrorMensaje").html('<strong>No se puede grabar</strong><ul id="ulListaErrorMensaje"></ul>');
        errorAddJS("divErrorMensaje", "ulListaErrorMensaje", objData)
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
        $("#divErrorMensaje").hide();
    }
    else {
        $("#divErrorMensaje").html('<strong>No se puede grabar</strong><ul id="ulListaErrorMensaje"></ul>');
        errorAddJS("divErrorMensaje", "ulListaErrorMensaje", objData)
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