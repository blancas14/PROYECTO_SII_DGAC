$(document).ready(function () {

    $('#DESCRIPCION_CONTENIDO').summernote({
        toolbar: [
            ['fontsize', ['fontsize']],
            ['fontname', ['fontname']],
            ['paragraph', ['paragraph']],
            ['strikethrough', ['strikethrough']],
            ['color', ['color']],
            ['italic', ['italic']],
            ['underline', ['underline']],
            ['ul', ['ul']],
            ['ol', ['ol']],
            ['clear', ['clear']],
            ['view', ['codeview']]
        ],
        height: 200
    });

    $("#btnRegistrarContenido").click(function () {        
        saveContenido();
    });


});


function saveContenido() {
    
    if (validContenido()) {
        
        var T_MAE_CONTENEDOR_DSA = {
            XID_CONTENEDOR_DSA: $("#XID_CONTENEDOR_DSA").val().trim(),
            DESCRIPCION_CONTENIDO: $("#DESCRIPCION_CONTENIDO").val().trim(),
            FLG_ESTADO: $('#FLG_ESTADO').is(':checked') == true ? true : false
        }


        $.ajax({
            datatype: 'json',
            contentType: "application/json",
            url: '/ContenedorDSA/SaveContenedor',
            type: 'POST',
            data: JSON.stringify({ objContenedor: T_MAE_CONTENEDOR_DSA }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {

                if (!data.rpta) {
                    errorAddModelo("divError", "ulListaError", data.errores);
                } else {

                    $("#contenedor").modal('hide');
                    cargarGridContenedor();

                }

                desbloqObject();

            }
        }).fail(function (jqxhr, textStatus, error) {
            var err = textStatus + ', ' + error;
            console.log("Request Failed: " + err);
            desbloqObject();
        });


    }

}


function validContenido() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;
    

    if ($("#DESCRIPCION_CONTENIDO").val().trim() == "") {
        flg = false;
        objData.push({ "DESCRIPCION_CONTENIDO": [{ ErrorMessage: "Debe ingresar la descripción" }] })
    }



    if (flg) {
        $("#divError").hide();
    }
    else {
        $("#divError").html('<strong>No se puede grabar</strong><ul id="ulListaError"></ul>');
        errorAddJS("divError", "ulListaError", objData)
    }
    
    return flg;
}