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
        height: 500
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
        $("#divErrorBusqueda").hide();
    }
    else {
        $("#divErrorBusqueda").html('<strong>No se puede grabar</strong><ul id="ulListaErrorBusqueda"></ul>');
        errorAddJS("divErrorBusqueda", "ulListaErrorBusqueda", objData)
    }

    return flg;
}

$("#btnRegistrar").click(function () {
    if (validDatos()) {

        var T_MAE_BUSQUEDA_LV = {
            ID_BUSQUEDA_LV: $("#ID_BUSQUEDA_LV").val(),
            DESCRIPCION: $("#DESCRIPCION").val(),
            ID_CONTENIDO_LISTA_DSA: $("#ID_CONTENIDO_LISTA_DSA").val(),
            FLG_ESTADO: $('#FLG_ESTADO').is(':checked') == true ? true : false,
            XID_LISTA_VERIFICACION_DSA: $("#XID_LISTA_VERIFICACION_DSA").val()
        };

        $.ajax({
            datatype: 'json',
            contentType: "application/json",
            url: '/ContenidoListaDSA/SaveBusqueda',
            type: 'POST',
            data: JSON.stringify({ objBusqueda: T_MAE_BUSQUEDA_LV }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                console.log(data);
                if (!data.rpta) {
                    errorAddModelo("divErrorBusqueda", "ulListaErrorBusqueda", data.errores);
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