$(document).ready(function () {

    $('[data-toggle="tooltip"]').tooltip();

    cargarDocumentos();
    

});

function cargarDocumentos() {

    $.ajax({
        url: '/ArchivosExtranet/ListarArchivoGerencial',
        dataType: 'html',
        success: function (data) {
            $('#documentos').html(data);
        }
    });

}
