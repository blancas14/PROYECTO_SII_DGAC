$(document).ready(function () {

    $('[data-toggle="tooltip"]').tooltip();

    $('#DocumentoAdjunto').fileinput({
        language: 'es',
        showUpload: false,
        maxFileSize: 5242880,
        maxFilesNum: 15,
        layoutTemplates: { actions: '<div class="file-actions">\n' + ' <div class="file-footer-buttons">\n' + '{delete}' + ' </div>\n' + ' {drag}\n' + ' <div class="clearfix"></div>\n' + '</div>', actionDelete: '<button type="button" class="kv-file-remove btn btn-xs btn-default" title="Eliminar archivo"><i class="glyphicon glyphicon-trash text-danger"></i></button>\n' },
        allowedFileExtensions: ['docx', 'xlsx', 'pptx', 'pdf', 'doc', 'xls', 'ppt', 'png', 'jpg', 'jpeg', 'txt', 'avi', 'mpeg', 'rar', 'zip', 'mp4']
    });


    $("#btnGuardarRegArchivo").click(function () {
        saveArchivo();
    });

    $("#subirArchivo").submit(function (e) {
        e.preventDefault();
        $.ajax({
            url: '/RepositorioCalidad/FileArchivo',
            data: new FormData(this),
            method: 'POST',
            processData: false,
            contentType: false,
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                console.log(data);
                $('#divErrorFile').css('display', 'none');
                if (!data.rpta) {
                    errorAddModelo('divErrorFile', 'ulListaErrorFile', data.errores);
                } else {
                    $("#contenedor2").modal("hide");
                    window.location = "/RepositorioCalidad/IndexMain";
                }
                desbloqObject();
            },
            error: function (request, status, error) {
                //alert('error');
                desbloqObject();
            }
        });

    });



});