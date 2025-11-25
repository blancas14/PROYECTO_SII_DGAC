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

    if ($("#DESCRIPCION").val().trim() == "") {
        flg = false;
        objData.push({ "DESCRIPCION": [{ ErrorMessage: "Debe ingresar la descripción" }] })
    }


    if (flg) {
        $("#divErrorUmbral").hide();
    }
    else {
        $("#divErrorUmbral").html('<strong>No se puede grabar</strong><ul id="ulListaErrorUmbral"></ul>');
        errorAddJS("divErrorUmbral", "ulListaErrorUmbral", objData)
    }

    return flg;
}

$("#btnRegistrar").click(function () {
    
        var T_MAE_UMBRAL_LV = {
            ID_UMBRAL_LV: $("#ID_UMBRAL_LV").val(),
            DESCRIPCION: $("#DESCRIPCION").val(),
            ID_CONTENIDO_LISTA_DSA: $("#ID_CONTENIDO_LISTA_DSA").val(),
            FLG_ESTADO: $('#FLG_ESTADO').is(':checked') == true ? true : false,
            XID_LISTA_VERIFICACION_DSA: $("#XID_LISTA_VERIFICACION_DSA").val()
        };

        $.ajax({
            datatype: 'json',
            contentType: "application/json",
            url: '/ContenidoListaDSA/SaveUmbral',
            type: 'POST',
            data: JSON.stringify({ objUmbral: T_MAE_UMBRAL_LV }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                console.log(data);
                if (!data.rpta) {
                    errorAddModelo("divErrorUmbral", "ulListaErrorUmbral", data.errores);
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

    


});