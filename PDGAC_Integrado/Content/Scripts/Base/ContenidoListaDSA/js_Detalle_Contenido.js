$(document).ready(function () {
    
    $("#ID_CONTENEDORES_DSA").kendoMultiSelect({
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function (e) {
            if ($("#ID_CONTENEDORES_DSA").data("kendoMultiSelect").value().indexOf(0) >= 0) {
                this.value([0]);
            }

        }
    });

});



$("#btnRegistrarDetContenido").click(function () {
    
    var T_GEND_DET_CONTENEDOR_DSA = {
        XID_CONTENIDO_LISTA_DSA: $("#XID_CONTENIDO_LISTA_DSA").val(),
        ID_CONTENEDORES_DSA: $("#ID_CONTENEDORES_DSA").data("kendoMultiSelect").value(),
    };

    $.ajax({
        datatype: 'json',
        contentType: "application/json",
        url: '/ContenidoListaDSA/SaveDetContenido',
        type: 'POST',
        data: JSON.stringify({ objContenidoLista: T_GEND_DET_CONTENEDOR_DSA }),
        beforeSend: function () {

        },
        success: function (data) {
            console.log(data);
            if (!data.rpta) {
                errorAddModelo("divErrorMenu", "ulListaErrorMenu", data.errores);
            } else {
                $("#contenedor").modal('hide');
                //window.location = '/ContenidoListaDSA/Index?Index=' + data.listaverificacion;
            }
        }
    }).fail(function (jqxhr, textStatus, error) {
        var err = textStatus + ', ' + error;
        console.log("Request Failed: " + err);
    });

    


});