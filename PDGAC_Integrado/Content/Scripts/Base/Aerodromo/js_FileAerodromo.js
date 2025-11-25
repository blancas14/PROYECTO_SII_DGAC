

$("#btnSaveFile").bind("click", function () {

    var formData = new FormData(document.getElementById("FILE_AERODROMO"));

        var totalFileFoto = document.getElementById("avatar_foto").files.length;

        for (var i = 0; i < totalFileFoto; i++) {
            var file = document.getElementById("avatar_foto").files[i];
            formData.append("Foto_Adjunto", file);
        }

        $.ajax({
            type: 'POST',
            url: "/Aerodromo/SaveFileAerodromo",
            data: formData,
            dataType: "json",
            contentType: false,
            processData: false,
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                if (!data.rpta) {
                    errorAddModelo("divErrorFile", "ulListaErrorFile", data.errores);
                } else {
                    $("#contenedor").modal('hide');
                    ajaxGridFile.Refresh();
                }
                desbloqObject();
            }
        });
      
});


var maxLength = 200;
$('#TXA_DESCRIPCION').keyup(function () {
    var length = $(this).val().length;
    var length = maxLength - length;
    $('#chars_ES').text(length + ' caracteres restantes');
});
