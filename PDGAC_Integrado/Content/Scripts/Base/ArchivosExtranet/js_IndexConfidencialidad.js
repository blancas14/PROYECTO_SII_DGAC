$(document).ready(function () {

    $("#btnGuardarConfidencialidad").click(function () {
        saveConfindecialidad();
    });




});


function saveConfindecialidad() {
        
        $.ajax({
            type: 'POST',
            url: '/ArchivosExtranet/UpdateConfidencialidad',
            datatype: 'json',
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                desbloqModal();
                if (!data.rpta) {
                    errorAddModelo("divError", "ulListaError", data.errores);
                } else {                                        
                    window.location = "/ArchivosExtranet/IndexOut";
                }
                desbloqObject();
            }
        });

}

