$(function () {
    $("#OBJECT_NAME").css("width", "100%").kendoMultiSelect({
        filter: "contains"
    });

    $("#formBusqueda").submit(function (e) {
        e.preventDefault();
        if ($("#descargarDiccionario").is(":checked")) {
            downloadResultadoTabla();
        }
        else {
            buildPartiallResultadoTabla();
        }
    });
});

function buildPartiallResultadoTabla() {
    $("#partialResultadoDiccionario").html("");

    var values = $("#OBJECT_NAME").data("kendoMultiSelect").value();
    var total = 0;

    if (values.length > 0) {
        bloquoteObject();
        $(values).each(function (index, value) {
            if (value) {
                $.ajax({
                    type: "GET",
                    dataType: "html",
                    url: "/Consultame/ResultadoDiccionario?OBJECT_NAME=" + value,
                    success: function (data) {
                        $("#partialResultadoDiccionario").append(data);
                    },
                    complete: function (xhr, status) {
                        total += 1;
                        if (total == values.length) {
                            desbloqObject();
                        }
                    }
                });
            }
        });
    }
}

function downloadResultadoTabla() {
    var values = $("#OBJECT_NAME").data("kendoMultiSelect").value();
    if (values.length > 0) {
        var url = "/Consultame/DescargarDiccionario?OBJECT_NAME=" + values.join();

        bloquoteObject();

        $.fileDownload(url, {
            httpMethod: "GET",
            successCallback: function (url) {
                desbloqObject();
            },
            failCallback: function (responseHtml, url) {
                desbloqObject();
            }
        });

        return false;
    }
}