

$("#btnSaveCarrusel").bind("click", function () {

        var formData = new FormData(document.getElementById("CARRUSEL"));

        var totalFileFoto = document.getElementById("avatar_foto").files.length;

        for (var i = 0; i < totalFileFoto; i++) {
            var file = document.getElementById("avatar_foto").files[i];
            formData.append("Foto_Adjunto", file);
        }

        $.ajax({
            type: 'POST',
            url: "/Carrusel/SaveCarrusel",
            data: formData,
            dataType: "json",
            contentType: false,
            processData: false,
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                if (!data.rpta) {
                    errorAddModelo("divErrorCarrusel", "ulListaErrorCarrusel", data.errores);
                } else {
                    $(location).attr("href", "/Carrusel/Index"); 
                }
                desbloqObject();
            }
        });
      
});


var maxLength = 150;
$('#DESCRIPCION_IMAGEN_ESPANOL').keyup(function () {
    var length = $(this).val().length;
    var length = maxLength - length;
    $('#chars_ES').text(length + ' caracteres restantes');
});

var maxLength = 150;
$('#DESCRIPCION_IMAGEN_INGLES').keyup(function () {
    var length = $(this).val().length;
    var length = maxLength - length;
    $('#chars_EN').text(length + ' caracteres restantes');
});
