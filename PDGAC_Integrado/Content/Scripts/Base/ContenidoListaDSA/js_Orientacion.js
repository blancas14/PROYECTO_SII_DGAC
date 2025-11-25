$(document).ready(function () {

    $('.txteditor').summernote({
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
          ['view', ['codeview']]/*,
          ['insert', ['link']],*/

        ],
        height: 250
    });


});

function validDatos() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($("#DESCRIPCION_1").val().trim() == "") {
        flg = false;
        objData.push({ "DESCRIPCION_1": [{ ErrorMessage: "Debe ingresar el campo Presente" }] })
    }
    if ($("#DESCRIPCION_2").val().trim() == "") {
        flg = false;
        objData.push({ "DESCRIPCION_2": [{ ErrorMessage: "Debe ingresar el campo Adecuado" }] })
    }
    if ($("#DESCRIPCION_3").val().trim() == "") {
        flg = false;
        objData.push({ "DESCRIPCION_3": [{ ErrorMessage: "Debe ingresar el campo Operativo" }] })
    }
    if ($("#DESCRIPCION_4").val().trim() == "") {
        flg = false;
        objData.push({ "DESCRIPCION_4": [{ ErrorMessage: "Debe ingresar el campo Eficaz" }] })
    }


    if (flg) {
        $("#divErrorOrientacion").hide();
    }
    else {
        $("#divErrorOrientacion").html('<strong>No se puede grabar</strong><ul id="ulListaErrorOrientacion"></ul>');
        errorAddJS("divErrorOrientacion", "ulListaErrorOrientacion", objData)
    }

    return flg;
}

$("#btnSaveOrientacion").click(function () {
    if (validDatos()) {

        var l_Contenido = [];
        $(".txteditor").each(function (index, element) {

            var dataContenido = {
                DESCRIPCION: $(this).val(),
                ID_CONTENIDO_LISTA_DSA: $("#ID_CONTENIDO_LISTA_DSA").val(),
                ID_TIPO_ORIENTACION_LV: $(this).attr("data-identificador")                
            };
            l_Contenido.push(dataContenido);
            

        });
        
        var XID_LISTA_VERIFICACION_DSA = $("#XID_LISTA_VERIFICACION_DSA").val();
        
        $.ajax({
            datatype: 'json',
            contentType: "application/json",
            url: '/ContenidoListaDSA/SaveOrientacion',
            type: 'POST',
            data: JSON.stringify({ l_Contenido: l_Contenido, Index: XID_LISTA_VERIFICACION_DSA }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                console.log(data);
                if (!data.rpta) {
                    errorAddModelo("divErrorOrientacion", "ulListaErrorOrientacion", data.errores);
                } else {
                    $("#contenedor").modal('hide');
                    window.location = '/ContenidoListaDSA/Index?Index=' + data.listaverificacion;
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