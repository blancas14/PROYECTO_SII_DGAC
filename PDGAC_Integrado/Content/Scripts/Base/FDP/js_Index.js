var loading = true;

var ajaxGrid = function () {
    var initialize = function () {
        var container = $("#ajaxDiv").html("<div></div>");
        var grid = $("div", container);

        var columnOptions = [
            { field: "XID_FDP", hidden: true },
            {
                field: "DESCRIPCION", title: "NOMBRE DEL ARCHIVO",
                template: "<a target='_blank' href='/Upload/fdp?txt=#=ARCHIVO#' class='link' download>#=DESCRIPCION#</a>"
            },
            { field: "XFECHA", title: "FECHA DE CARGA" },
            { field: "XHORA", title: "HORA DE CARGA" },
            {
                title: "<div align=center>ACCIONES</div>",
                template: " <div align=center> " +
                            "<a class='btn btn-success btn-xs k-grid-FDP' data-toggle='tooltip' data-placement='bottom' title='Consolidado FDP'><span class='glyphicon glyphicon-eye-open'></span></a>" + " " +
                            "<a class='btn btn-primary btn-xs k-grid-Final' data-toggle='tooltip' data-placement='bottom' title='Revisar FDP'><span class='glyphicon glyphicon-eye-open'></span></a>" +
                            "</div>",
                width: 90
            }
        ];

        var gridOptions = {
            dataSource: {
                transport: {
                    read: {
                        url: "/FDP/ListarArchivos",
                        type: "GET"
                    }
                },
                schema: {
                    data: "DATA",
                    total: "TOTAL",
                    model: { id: "XID_FDP" }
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
            selectable: "simple",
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


$(document).ready(function () {

    ajaxGrid.Initialize();

    $('#file_archivo').fileinput({
        language: 'es',
        showUpload: false,
        maxFileSize: 5242880,
        maxFileCount: 10,
        layoutTemplates: { actions: '<div class="file-actions">\n' + ' <div class="file-footer-buttons">\n' + '{delete}' + ' </div>\n' + ' {drag}\n' + ' <div class="clearfix"></div>\n' + '</div>', actionDelete: '<button type="button" class="kv-file-remove btn btn-xs btn-default" title="Eliminar archivo"><i class="glyphicon glyphicon-trash text-danger"></i></button>\n' },
        allowedFileExtensions: ['txt'],
    });

    $('#file_archivo').on('fileloaded', function (event) {
        $("#btnProcesarData").show();
        
    });

    $('#file_archivo').on('filecleared', function (event) {
        $("#btnProcesarData").hide();
        $("#divError").hide();
    });

    $("#ajaxDiv").on("click", ".k-grid-FDP", function (e) {
        e.preventDefault();
        var grid = $("#ajaxDiv>div").data("kendoGrid");
        var dataItem = grid.dataItem($(this).closest("tr"));

        var urlx = '/FDP/FDPConforme';
        //var urlx = '/FDP/VisualizarFDP';

        var url = urlx + '?Index=' + dataItem.XID_FDP + '&Flg_Conforme=' + 1;

        window.location = url;


    });

    $("#ajaxDiv").on("click", ".k-grid-Final", function (e) {
        e.preventDefault();
        var grid = $("#ajaxDiv>div").data("kendoGrid");
        var dataItem = grid.dataItem($(this).closest("tr"));

        var urlx = '/FDP/CorregirFDP';

        var url = urlx + '?Index=' + dataItem.XID_FDP;

        window.location = url;


    });

    $("#btnProcesarData").click(function () {

        var formData = new FormData();

        var totalPdf = document.getElementById("file_archivo").files.length;

        for (var i = 0; i < totalPdf; i++) {
            var file = document.getElementById("file_archivo").files[i];
            formData.append("Documento_Adjunto", file);
        }

        $.ajax({
            type: 'POST',
            url: '/FDP/FileData',
            data: formData,
            datatype: 'json',
            contentType: false,
            processData: false,
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                console.log(data);
                if (!data.rpta) {
                    errorAddModelo("divError", "ulListaError", data.errores);
                } else {                

                    window.location = "/FDP/Index";
                }

                desbloqObject();
            }
        });

    });

    $("#btnRptExcel").on("click", function (e) {
        e.preventDefault();

        $("#divError").hide();

        var dataDetalle = $("#ajaxDiv>div").data("kendoGrid");
        var dataItem = dataDetalle.dataItem(dataDetalle.select());
        
        if (dataItem != null) {

            var strRuta = "/FDP/ExportarExcel?"
            strRuta += "Index=" + dataItem.XID_FDP;
            window.open(strRuta);
        } else {
            bootbox.alert("Seleccione un registro de la tabla");
        }

    });

});

