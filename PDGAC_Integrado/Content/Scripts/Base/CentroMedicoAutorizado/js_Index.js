var loading = true;

var ajaxGrid = function () {
    var initialize = function () {
        var container = $("#ajaxDiv").html("<div></div>");
        var grid = $("div", container);

        var columnOptions = [
            { field: "XID_FAP", hidden: true },
            { field: "NOMBRE_FAP", title: "NOMBRE DEL ARCHIVO", template: "<a target='_blank' href='/Upload/centromedico?txt=#=NOMBRE_FAP#' class='link' download>#=NOMBRE_FAP#</a>" },
            { field: "XFECHA", title: "FECHA DE CARGA" },
            { field: "XHORA", title: "HORA DE CARGA" }
        ];

        var gridOptions = {
            dataSource: {
                transport: {
                    read: {
                        url: "/CentroMedicoAutorizado/ListarArchivosEvalMedico",
                        type: "GET"
                    }
                },
                schema: {
                    data: "DATA",
                    total: "TOTAL",
                    model: { id: "XID_FAP" }
                },
                requestStart: function () {
                    if (loading) kendo.ui.progress(grid, true);
                },
                requestEnd: function () {
                    if (loading) kendo.ui.progress(grid, false);
                },
                serverPaging: true
            },
            columns: columnOptions,
            selectable: true,
            pageable: {
                pageSize: 10
            }
        };

        grid.kendoGrid(gridOptions);
    };

    var refresh = function () {
        var grid = $("#ajaxDiv>div");

        if (grid.length < 1) {
            return;
        }

        loading = false;

        var records = grid.data("kendoGrid").dataSource;

        if (records.total() == 0) loading = true;

        records.page(1);
    };

    return {
        Initialize: initialize,
        Refresh: refresh
    }
}();

function validaFile() {
    var objData = [];
    var flg = true;
    $(".valError").removeClass("valError");

    if ($("#ARCHIVO").val().trim() == "") {
        flg = false;
        objData.push({ "ARCHIVO": [{ ErrorMessage: "Debe seleccionar un archivo" }] })
    }
    if (!$('#ARCHIVO').val().match(/.(txt)|(TXT)$/)) {
        flg = false;
        objData.push({ "ARCHIVO": [{ ErrorMessage: "Debe adjuntar un archivo en formato txt" }] })
    }


    if (flg) {
        $("#divErrorResultEvalMed").hide();
    }
    else {
        $("#divErrorResultEvalMed").html('<strong>No se puede grabar</strong><ul id="ulListaErrorResultEvalMed"></ul>');
        errorAddJS("divErrorResultEvalMed", "ulListaErrorResultEvalMed", objData)
    }

    return flg;
}

$(document).ready(function () {

    ajaxGrid.Initialize();

    $("#btnProcesarDatas").click(function () {

        if (validaFile()) {
            var formData = new FormData();

            var totalFiles = document.getElementById("ARCHIVO").files.length;

            for (var i = 0; i < totalFiles; i++) {
                var file = document.getElementById("ARCHIVO").files[i];
                formData.append("Documento_Adjunto", file);
            }

            $.ajax({
                type: 'POST',
                url: '/CentroMedicoAutorizado/FileData',
                data: formData,
                datatype: 'json',
                contentType: false,
                processData: false,
                beforeSend: function () {
                    bloquoteObject();

                },
                success: function (data) {
                    $("#HtmlResultEvalMedica").html('');

                    if (!data.rpta) {
                        errorAddModelo("divErrorResultEvalMed", "ulListaErrorResultEvalMed", data.errores);
                    } else {
                        $("#HtmlResultEvalMedica").html(data.Str);
                        $("#ARCHIVO").val('');

                        ajaxGrid.Refresh();
                    }

                    desbloqObject();
                }
            });

        }
    });
});