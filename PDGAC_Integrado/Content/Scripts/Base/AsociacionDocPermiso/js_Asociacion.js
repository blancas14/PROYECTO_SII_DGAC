$(document).ready(function () {

        $("#btnRegistrarDocRemitir").bind("click", function (e) {
        e.preventDefault(true);
        SaveListDocRemitir();
    });

});

function SaveListDocRemitir() {

        var listDocumentos = [];

        $("input[name='chbxTipoDoc']:checked").each(function () {
            if ($(this).val().trim() != "") {
                var T_GENM_TIPO_ADJUNTO_PERMISO = {
                    XID_TIPO_ADJUNTO_AUT: $(this).val()
                }
                listDocumentos.push(T_GENM_TIPO_ADJUNTO_PERMISO);
            }
        });

        //console.log(listDocumentos);
    
        $.ajax({
            datatype: 'json',
            contentType: "application/json",
            url: "/AsociacionDocPermiso/SaveListDoc",
            type: 'POST',
            data: JSON.stringify({
                XID_PERMISO_AMBITO: $("#XID_PERMISO_AMBITO").val(),
                listDocumentos: listDocumentos
            }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {

                if (!data.rpta) {
                    errorAddModelo("divErrorSaveList", "ulListaErrorSaveList", data.errores);
                } else {
                    $("#contenedor").modal('hide');
                    cargarGridTipoPermiso();
                }

                desbloqObject();

            }
        }).fail(function (jqxhr, textStatus, error) {
            var err = textStatus + ', ' + error;
            console.log("Request Failed: " + err);
            desbloqObject();
        });
    
}