$(function () {
    $("#formConsulta").submit(function (e) {
        e.preventDefault();
        $("#divResultadoConsulta").html("");
        var text = $("#CONSULTA").val();
        var lines = text.split("\n");
        var query = "";
        $.each(lines, function (index, value) {
            value = $.trim(value);
            if (value) {
                var delimiter = value[value.length - 1];
                if (delimiter == ";") {
                    query += value.substring(0, value.length - 1);
                    queries.push(query);
                    query = "";
                } else {
                    query += value;
                    query += " ";
                }
            }
        });
        
        if (queries.length > 0) {
            if ($("#descargarExcel").is(":checked")) {
                downloadResultadoTabla(queries);
            } else {
                $.each(queries, function (index, value) {
                    ejecutarConsulta(value, index);
                });
            }
        }

        queries = [];
    });
});

var queries = [];

function ejecutarConsulta(query, i) {
    $.ajax({
        type: "POST",
        dataType: "html",
        url: "/Consultame/ResultadoConsulta",
        cache: false,
        data: {
            CONSULTA: query,
            INDEX: i
        },
        beforeSend: function () {
            bloquoteObject();
        },
        success: function (data) {
            $("#divResultadoConsulta").append(data);
            $("#grid" + i).kendoGrid({
                with:"auto",
                selectable: "multiple",
                pageable: {
                    pageSize: 10
                }
            });
            $("#code" + i).highlight({
                source: 1,
                zebra: 1,
                indent: "space",
                list: "ol",
                attribute: "data-language"
            });

            desbloqObject();
        },
        error: function (request, status, error) {
            alert(error);
            desbloqObject();
        }
    });
}

function downloadResultadoTabla(queries) {
    var url = "/Consultame/DescargarConsulta";

    bloquoteObject();

    $.fileDownload(url, {
        httpMethod: "POST",
        data: {
            CONSULTAS: queries.join(";")
        },
        successCallback: function (url) {
            desbloqObject();
        },
        failCallback: function (responseHtml, url) {
            desbloqObject();
        }
    });

    return false;
}