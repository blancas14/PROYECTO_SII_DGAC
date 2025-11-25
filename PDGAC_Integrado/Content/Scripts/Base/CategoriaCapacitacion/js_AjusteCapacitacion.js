$(document).ready(function () {

    $('#FLG_FRECUENCIA').bootstrapToggle({
        on: 'SI',
        off: 'NO'
    });

    $("#FLG_FRECUENCIA").change(function () {
        if ($(this).prop("checked") == true) {
            $("#FRECUENCIA").prop("disabled", false);
        } else {
            $("#FRECUENCIA").prop("disabled", true);
        }
        $('#FRECUENCIA').val('');
        $('#FRECUENCIA').focus();

    });

    if ($.trim($("#FRECUENCIA").val()).length == 0)
        $("#FRECUENCIA").prop("disabled", true);


    $('#FLG_GENERICO').bootstrapToggle({
        on: 'Inspectores',
        off: 'Todos'
    });


    $("#btnRegistrarAjuste").click(function () {
        var objAjuste = {
            XID_CATEGORIA_CAPACITACION: $("#XID_CATEGORIA_CAPACITACION").val(),
            FLG_FRECUENCIA: $('#FLG_FRECUENCIA').is(':checked') == true ? true : false,
            FRECUENCIA: $("#FRECUENCIA").val(),
            FLG_GENERICO: $('#FLG_GENERICO').is(':checked') == true ? true : false
        };

        $.ajax({
            datatype: 'json',
            contentType: "application/json",
            url: '/CategoriaCapacitacion/SaveAjuste',
            type: 'POST',
            data: JSON.stringify({ objAjuste: objAjuste }),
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

});