$(function () {

    $("#tabs a").on("click", function (e) {
        e.preventDefault();

        bloquoteModal();

        var url = $(this).attr('data-url');
        $(location).attr("href", url);

        desbloqModal();

    });

    $(".cmbListaEspecifica").change(function () {

        var identi = $(this).attr("identificador");

        var cmbORP = $("#cmbListaResutado_" + identi + " option:selected").val();

        var puntaje = $("#cmbListaResutado_" + identi + " option:selected").attr("data-puntaje") || '';
        console.log(puntaje);

        console.log(identi);
        console.log(cmbORP);
        $("#muestra_" + identi).text(puntaje);
        //if (cmbORP != "" && cmbORP != null) {
        saveComboGeneral();
        //}
        /*
        var flag = 0;

        $("#tblContenido tr.recorrerfila").each(function (index, element) {

            var ident = $(this).attr("identificador");
            if ($(element).find("#cmbListaResutado_" + ident + "  option:selected").val() == "2") {
                flag = 1;

            }

        });

        if (flag == 1) {
            $('#FLG_SATISFACTORIA').bootstrapToggle('on');
        } else {
            $('#FLG_SATISFACTORIA').bootstrapToggle('off');
        }
        */

    });

    $("#btnBack").bind("click", function () {
        url = "/BandejaRBS/Index";
        window.location = url;
    });

});


function saveComboGeneral() {

    var o_DatoEspecifico = {
        XID_VIGILANCIA_RBS: $("#XID_VIGILANCIA_RBS").val()
    };

    var l_Contenido = [];
    $("#tblContenido tr.recorrerfila").each(function (index, element) {

        var ident = $(this).attr("identificador");

        var dataContenido = {
            XID_POBLA_CRITERIO_RBS: $(element).find("#XID_POBLA_CRITERIO_RBS_" + ident).val(),
            ID_POBLACION_RBS: $(element).find("#cmbListaResutado_" + ident + "  option:selected").val(),
            ID_CRITERIO_ESPEC_RBS: $(element).find("#ID_CRITERIO_ESPEC_RBS_" + ident).val()
        }
        l_Contenido.push(dataContenido);


    });


    $.ajax({
        type: "POST",
        dataType: "json",
        url: "/BandejaRBS/SaveDatosEspecifico",
        contentType: "application/json",
        data: JSON.stringify({
            o_DatoEspecifico: o_DatoEspecifico,
            l_Contenido: l_Contenido
        }),
        beforeSend: function () {
            bloquoteObject();
        },
        success: function (data) {
            console.log(data);
            if (!data.Rpta) {
                errorAddModelo("divError", "ulListaError", data.Errors);
                desbloqObject();
            }
            desbloqObject();
        }
    }).fail(function (jqxhr, textStatus, error) {
        var err = textStatus + ', ' + error;
        console.log("Request Failed: " + err);
    });

}