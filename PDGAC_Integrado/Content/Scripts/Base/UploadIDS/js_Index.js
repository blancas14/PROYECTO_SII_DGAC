$(document).ready(function () {

    //ajaxGrid.Initialize();

    $("#btnProcesarData").click(function () {

        if (validaFile()) {
            var formData = new FormData();

            var totalFiles = document.getElementById("ARCHIVO").files.length;

            for (var i = 0; i < totalFiles; i++) {
                var file = document.getElementById("ARCHIVO").files[i];
                formData.append("Documento_Adjunto", file);
            }

            $.ajax({
                type: 'POST',
                url: '/UploadIDS/FileData',
                data: formData,
                datatype: 'json',
                contentType: false,
                processData: false,
                beforeSend: function () {
                    bloquoteObject();

                },
                success: function (data) {
                    $("#HtmlResultIDS").html('');

                    if (!data.rpta) {
                        errorAddModelo("divErrorResultIDS", "ulListaErrorResultIDS", data.errores);
                    } else {
                        $("#HtmlResultIDS").html(data.Str);
                        $("#ARCHIVO").val('');

                        ajaxGrid.Refresh();
                    }

                    desbloqObject();
                }
            });

        }
    });
});