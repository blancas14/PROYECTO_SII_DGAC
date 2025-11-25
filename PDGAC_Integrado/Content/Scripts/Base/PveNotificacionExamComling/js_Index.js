$(function () {
    $('#CONTENIDO').summernote({
        height: 300, 
        placeholder: 'Escribe el contenido de la notificación...',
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
            ['view', ['codeview']]
        ]
    });

    $("#frmSaveNotificacionExamComlingPve").submit(function (e) {
        e.preventDefault();

        var objData = {
            XID_NOTIFICACION_EXAMEN_PVE: $("#XID_NOTIFICACION_EXAMEN_PVE").val(),
            CONTENIDO: $("#CONTENIDO").summernote('code')
        };
        console.log(objData);

        $.ajax({
            type: "POST",
            dataType: "json",
            url: "/PveNotificacionExamComling/AjaxSaveNotificacionExamComlingPve",
            data: objData,
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                if (!data.Rpta) {
                    showErrorModelState("frmSaveNotificacionExamComlingPve", data.Errors);
                } 
                desbloqObject();
            }
        });
    });

    $("#btnSave").click(function () {
        
        const contenido = $('#CONTENIDO').summernote('code');

        if (!isSummernoteContentValid(contenido)) {
            bootbox.alert("El contenido no puede estar vacío. Por favor, escribe algo.");
            return;
        }


        var objData = {
            XID_NOTIFICACION_EXAMEN_PVE: $("#XID_NOTIFICACION_EXAMEN_PVE").val(),
            CONTENIDO: contenido
        };
        //console.log(oFABRICANTEPA);
        $.ajax({
            datatype: 'json',
            contentType: "application/json",
            url: '/PveNotificacionExamComling/AjaxSaveNotificacionExamComlingPve',
            type: 'POST',
            data: JSON.stringify({ objData: objData }),
            beforeSend: function () {

            },
            success: function (data) {
                console.log(data);
                if (!data.Rpta) {
                    bootbox.alert(data.errores);
                } else {
                    window.location = "/PveNotificacionExamComling/Index";                            
                }
            }
        }).fail(function (jqxhr, textStatus, error) {
            var err = textStatus + ', ' + error;
            console.log("Request Failed: " + err);
        });
        
    });


});

function isSummernoteContentValid(content) {
    const cleanedContent = content.replace(/<[^>]*>/g, '').trim();
    return cleanedContent.length > 0;
}