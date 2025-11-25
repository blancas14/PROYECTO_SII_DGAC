$(document).ready(function () {
    

    $('#DESCRIPCION').summernote({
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

        ],
        height: 200
    });



});


function validDatos() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($("#DESCRIPCION").val().trim() == "") {
        flg = false;
        objData.push({ "DESCRIPCION": [{ ErrorMessage: "Debe ingresar la descripción" }] })
    }
        
    if (flg) {
        $("#divErrorMenu").hide();
    }
    else {
        $("#divErrorMenu").html('<strong>No se puede grabar</strong><ul id="ulListaErrorMenu"></ul>');
        errorAddJS("divErrorMenu", "ulListaErrorMenu", objData)
    }

    return flg;
}

$("#btnRegistrarContenido").click(function () {
    if (validDatos()) {

        var T_GENM_CONTENIDO_FORMATO = {
            XID_CONTENIDO_FORMATO: $("#XID_CONTENIDO_FORMATO").val(),
            XID_FORMATO_AMBIENTAL: $("#XID_FORMATO_AMBIENTAL").val(),
            DESCRIPCION: $("#DESCRIPCION").val(),
            ORDEN: $("#ORDEN").val(),
            ID_CONTENIDO_ORIGEN: 0,
            FLG_CABECERA: $('#FLG_CABECERA').is(':checked') == true ? true : false,
            FLG_ESTADO: $('#FLG_ESTADO').is(':checked') == true ? true : false
        };

        $.ajax({
            datatype: 'json',
            contentType: "application/json",
            url: '/ContenidoFormato/SaveContenido',
            type: 'POST',
            data: JSON.stringify({ objContenido: T_GENM_CONTENIDO_FORMATO }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                console.log(data);
                if (!data.rpta) {
                    errorAddModelo("divErrorMenu", "ulListaErrorMenu", data.errores);
                } else {
                    $("#contenedor").modal('hide');
                    window.location = '/ContenidoFormato/Index?Index=' + data.listaFormato;
                }
                desbloqObject();
            }
        }).fail(function (jqxhr, textStatus, error) {
            var err = textStatus + ', ' + error;
            console.log("Request Failed: " + err);
            desbloqObject();
        });

    }


});