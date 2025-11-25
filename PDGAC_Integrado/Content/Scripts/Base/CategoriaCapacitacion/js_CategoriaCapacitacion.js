$(document).ready(function () {

    $('#FLG_ESTADO').bootstrapToggle({
        on: 'Activo',
        off: 'Inactivo'
    });

    var maxLength = 250;
    $('#DESCRIPCION').keyup(function () {
        var length = $(this).val().length;
        var length = maxLength - length;
        $('#chars').text(length + ' caracteres restantes');
    });

});

$("#btnRegistrarCategoria").click(function () {

    var objCategoria = {
        XID_CATEGORIA_CAPACITACION: $("#XID_CATEGORIA_CAPACITACION").val(),
        DESCRIPCION: $("#DESCRIPCION").val(),
        ORDEN: $("#ORDEN").val(),
        ID_CATEGORIA_ORIGEN: $("#ID_CATEGORIA_ORIGEN").val(),
        FLG_ESTADO: $('#FLG_ESTADO').is(':checked') == true ? true : false,
    };

    $.ajax({
        datatype: 'json',
        contentType: "application/json",
        url: '/CategoriaCapacitacion/SaveCategoria',
        type: 'POST',
        data: JSON.stringify({ objCategoria: objCategoria }),
        beforeSend: function () {

        },
        success: function (data) {
            console.log(data);
            if (!data.rpta) {
                errorAddModelo("divErrorMenu", "ulListaErrorMenu", data.errores);
            } else {
                window.location = data.url;
            }
        }
    }).fail(function (jqxhr, textStatus, error) {
        var err = textStatus + ', ' + error;
        console.log("Request Failed: " + err);
    });
});