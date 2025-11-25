$(document).ready(function () {
    $(window).load(function () {

        
    });


    $('#MATRICULA').typeahead({
        minLength: 1,
        source: function (query, process) {

            return $.ajax({
                datatype: 'json',
                url: '/Extranet/ListaMatricula',
                type: 'GET',
                contentType: "application/json",
                data: { filtro: query },
                beforeSend: function () {
                    $("#span_consulta").show();
                },
                success: function (data) {
                    $("#span_consulta").hide();
                    var dato = [];
                    $.each(data.l_Autocomplete, function (index, item) {
                        dato.push({
                            label: item.label,
                            value: item.value
                        });

                    });
                    return process(dato);
                }
            });

        },
        displayText: function (item) { return item.label; },
        afterSelect: function (item) {
            
            $form = $("#form0");
            $form.submit();


        }
        
    });

    $(".btn_print").click(function () {
        var url=$(this).attr("data-url");
        bootbox.alert(url);
    });


});

function ExportReport(dato) {

    var strRuta = "/Extranet/ExportToExcelAeronave?"
    strRuta += "Id_Persona_Juridica=" + dato;
    window.open(strRuta);

}

function openSearch(dato) {
    $('#MATRICULA').val(dato);
    $form = $("#form0");
    $form.submit();
}


function isTrue(obj) {
    if (obj == "") {
        return false;
    } else if (obj == null) {
        return false;
    } else if (obj == 0) {
        return false;
    } else if (obj === false) {
        return false;
    } else {
        return true;
    }
}

function validaSearchForm() {
    $("#div_Informacion").html("");

    var valido = $("#MATRICULA").val() && $("#MATRICULA").val();

    $.blockUI({ message: '<img src="/Content/images/loading.gif">', css: { border: 'none', background: 'transparent' } });

    if (!isTrue(valido)) {
        bootbox.alert("Ingrese la Matricula");
        $.unblockUI();
        js_exit();
    }

    return valido;
}

function errorAddModeloKendo(divError, listaError, elmContenedor, errorData) {
    $("#" + divError).removeAttr("style");
    $("#" + listaError).empty();
    $("#" + elmContenedor).find(".k-widget").removeClass("valError");
    $.each(errorData, function (key, value) {
        if (value != null) {
            if (key == "*") {
                $("#" + listaError).append("<li>" + value + "</li>");
            }
            else {
                $("#" + elmContenedor).find("." + key).addClass("valError");
                $("#" + listaError).append("<li>" + value[value.length - 1].ErrorMessage + "</li>");
            }
        }
    });
}