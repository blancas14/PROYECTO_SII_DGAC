function cargarGridReporteRai() {

    $("#GridReportesRai").html('');


    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                type: "POST",
                url: "/CargaReportesRai/ListarReportesRai",
                contentType: "application/json",
                dataType: 'json'
            },
            parameterMap: function (options, operation) {
                return JSON.stringify({ page: options.page, pageSize: options.pageSize });
            }
        },
        schema: {
            data: "DATA",
            total: "pageSize",
            type: 'json',
            model: {
                fields: {
                    XID_REPORTE_RAI: { type: "string" },
                    NOMBRE_ARCHIVO: { type: "string" },
                    FLG_ESTADO: { type: "boolean" },
                    FLG_SITUACION: { type: "boolean" },
                    HORA_FECHA_EVENTO: { type: "string" },
                    STR_FECHA_CARGA: { type: "string" },
                    HORA_FECHA_EVENTO: { type: "string" },
                    ID_SITUACION_RAI: { type: "string" },
                    DESC_SITUACION_RAI: { type: "string" },
                    ID_ESTADO_RAI: { type: "string" },
                    DESC_ESTADO_RAI: { type: "string" }

                }
            }
        },
        pageSize: 10,
        serverPaging: true,
        serverFiltering: true,
        serverSorting: true
    });

    var grid = $("#GridReportesRai").kendoGrid({

        dataSource: dataSource,
        scrollable: true,
        pageable: true,
        selectable: "multiple",
        //height: 400,
        columns: [
            {
                field: "XID_REPORTE_RAI",
                title: "ID_REPORTE_RAI",
                hidden: true
            }, {
                field: "NOMBRE_ARCHIVO",
                title: "<div style='text-align:center;'><strong>NOMBRE_ARCHIVO</strong></div>",
                width: 250
            }, {
                field: "HORA_FECHA_EVENTO",
                title: "<div style='text-align:center;'><strong>FECHA EVENTO</strong></div>",
                width: 120,
                hidden: true
            }, {
                field: "FECHA_HORA_RAI",
                title: "<div style='text-align:center;'><strong>FECHA SUCESO</strong></div>",
                width: 120
            }, {
                field: "STR_FECHA_CARGA",
                title: "<div style='text-align:center;'><strong>F. REGISTRO</strong></div>",
                width: 120
            }, {
                field: "FLG_ESTADO",
                title: "<div style='text-align:center;'><strong>ACTIVO ?</strong></div>",
                template: "# if (FLG_ESTADO == true) {# <input type='checkbox' checked='checked' disabled='disabled'/> # } else {# <input type='checkbox' disabled='disabled'/> #} #",
                width: 50,
                hidden: true
            }, {
                field: "ID_SITUACION_RAI",
                title: "ID_SITUACION_RAI",
                hidden: true
            }, {
                field: "DESC_SITUACION_RAI",
                title: "<div style='text-align:center;'><strong>SITUACIÓN</strong></div>",
                headerAttributes: {
                    style: "vertical-align: middle;"
                },
                template: function (dataItem) {
                    var claseCSS = '';

                    if (dataItem.ID_SITUACION_RAI === "2") {
                        claseCSS = 'badge badge-enproceso';

                    } else if (dataItem.ID_SITUACION_RAI === "3") {
                        claseCSS = 'badge badge-procesado';

                    } else {
                        claseCSS = 'badge badge-pendiente';
                    }
                    return '<div style="text-align: center;"><span class="' + claseCSS + '">' + dataItem.DESC_SITUACION_RAI + '</span></div>';
                },
                width: 120
            }, {
                field: "DESC_ESTADO_RAI",
                title: "<div style='text-align:center;'><strong>ESTADO</strong></div>",
                headerAttributes: {
                    style: "vertical-align: middle;"
                },
                template: function (dataItem) {
                    var claseCSS = '';

                    if (dataItem.ID_ESTADO_RAI === "1") {
                        claseCSS = 'badge badge-porderivar';

                    } else if (dataItem.ID_ESTADO_RAI === "2") {
                        claseCSS = 'badge badge-derivado';

                    } else if (dataItem.ID_ESTADO_RAI === "3") {
                        claseCSS = 'badge badge-desaprobado';

                    } else if (dataItem.ID_ESTADO_RAI === "4") {
                        claseCSS = 'badge badge-finalizado';

                    } else {
                        claseCSS = 'badge badge-pendiente';
                    }
                    return '<div style="text-align: center;"><span class="' + claseCSS + '">' + dataItem.DESC_ESTADO_RAI + '</span></div>';
                },
                width: 120
            }, {
                title: "<div align=center><strong>ACCIONES</strong></div>",
                template: function (dataItem) {
                    var eliminarBtn = dataItem.ID_ESTADO_RAI !== "4"
                        ? "<a class='btn btn-danger btn-xs k-grid-Eliminar' data-toggle='tooltip' data-placement='bottom' title='Eliminar Rai'><span class='glyphicon glyphicon-trash'></span></a>"
                        : "";

                    return "<div align=center>" +
                        "<a class='btn btn-primary btn-xs k-grid-RptVerReporteRai' data-toggle='tooltip' data-placement='bottom' title='Procesar RAI'><span class='glyphicon glyphicon-edit'></span></a> " +
                        "<a class='btn btn-success btn-xs k-grid-RptSeguimientoRai' data-toggle='tooltip' data-placement='bottom' title='Seguimiento RAI'><span class='glyphicon glyphicon-eye-open'></span></a> " +
                        eliminarBtn +
                        "</div>";
                },
                width: 100
            }]
    }).data("kendoGrid");

}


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
        $("#divError").hide();
    }
    else {
        $("#divError").html('<strong>No se puede grabar</strong><ul id="ulListaError"></ul>');
        errorAddJS("divError", "ulListaError", objData)
    }

    return flg;
}

$(document).ready(function () {

    $("#GridReportesRai").on("click", ".k-grid-RptVerReporteRai", function (e) {
        e.preventDefault();
        var grid = $("#GridReportesRai").data("kendoGrid");
        var dataItem = grid.dataItem($(e.currentTarget).closest("tr"));
        console.log(dataItem);

        $(this).data("url", "/GestionRai/Index?Index=" + dataItem.XID_REPORTE_RAI);
        $(location).attr("href", $(this).data('url'));

    });

    $("#GridReportesRai").on("click", ".k-grid-RptSeguimientoRai", function (e) {
        e.preventDefault();
        var grid = $("#GridReportesRai").data("kendoGrid");
        var dataItem = grid.dataItem($(e.currentTarget).closest("tr"));
        console.log(dataItem);

        var url = "/CargaReportesRai/SeguimientoRai?Index=" + dataItem.XID_REPORTE_RAI;
        var divModal = $(this).attr('data-div');
        var divContenedor = $(this).attr('data-contenedor');

        var seccionModal = ".seccionModal";
        var seccionContenedor = ".contenedor";

        if (divModal) {
            seccionModal = "#" + divModal;
        }

        if (divContenedor) {
            seccionContenedor = "#" + divContenedor;
        }

        $.ajax({
            url: url,
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                desbloqObject();
                $(seccionModal).html(data);
                $(seccionContenedor).modal('show');
            }
        });


    });

    $("#GridReportesRai").on("click", ".k-grid-RptDetailReporteRai", function (e) {
        e.preventDefault();
        var grid = $("#GridReportesRai").data("kendoGrid");
        var dataItem = grid.dataItem($(e.currentTarget).closest("tr"));
        console.log(dataItem);


        var url = "/CargaReportesRai/VerDetailRai?Index=" + dataItem.XID_REPORTE_RAI;
        var divModal = $(this).attr('data-div');
        var divContenedor = $(this).attr('data-contenedor');

        var seccionModal = ".seccionModal";
        var seccionContenedor = ".contenedor";

        if (divModal) {
            seccionModal = "#" + divModal;
        }

        if (divContenedor) {
            seccionContenedor = "#" + divContenedor;
        }

        $.ajax({
            url: url,
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                desbloqObject();
                $(seccionModal).html(data);
                $(seccionContenedor).modal('show');
            }
        });

    });


    cargarGridReporteRai();

    $("#btnProcesarDatasOld").click(function () {

        if (validaFile()) {
            var formData = new FormData();

            var totalFiles = document.getElementById("ARCHIVO").files.length;

            for (var i = 0; i < totalFiles; i++) {
                var file = document.getElementById("ARCHIVO").files[i];
                formData.append("Documento_Adjunto", file);
            }

            $.ajax({
                type: 'POST',
                url: '/CargaReportesRai/FileData',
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
                        errorAddModelo("divError", "ulListaError", data.errores);
                    } else {
                        cargarGridReporteRai();


                    }

                    desbloqObject();
                }
            });

        }
    });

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
                url: '/CargaReportesRai/FileData',
                data: formData,
                datatype: 'json',
                contentType: false,
                processData: false,
                beforeSend: function () {
                    bloquoteObject();
                },
                success: function (data) {

                    $("#HtmlResultado").html('');



                    if (!data.rpta) {
                        errorAddModelo("divError", "ulListaError", data.errores);
                    } else {

                        let errores = data.errores["*"];
                        let tableHtml = '<table class="table table-bordered">';
                        tableHtml += '<thead><tr><th>#</th><th>Mensaje</th></tr></thead><tbody>';

                        let contador = 1;
                        $.each(errores, function (campo, mensaje) {
                            let errorMessage = mensaje.replace(/\^(\(.*?\))\^/, '<strong>$1</strong>');
                            tableHtml += '<tr><td>' + contador + '</td><td>' + errorMessage + '</td></tr>';
                            contador++;
                        });

                        tableHtml += '</tbody></table>';
                        $("#HtmlResultado").html(tableHtml);

                        cargarGridReporteRai();

                    }


                    desbloqObject();

                }
            });

        }
    });

    $("#GridReportesRai").on("click", ".k-grid-Eliminar", function (e) {
        e.preventDefault();


        var grid = $("#GridReportesRai").data("kendoGrid");
        var dataItem = grid.dataItem($(this).closest("tr"));

        console.log(dataItem.XID_SUCESO_NO);

        bootbox.confirm("<b>¿Desea eliminar el archivo " + dataItem.NOMBRE_ARCHIVO + "?</b>", function (res) {
            if (res) {

                $.ajax({
                    datatype: 'json',
                    contentType: "application/json",
                    url: '/GestionRai/SaveBajaRai',
                    type: 'POST',
                    data: JSON.stringify({ Index: dataItem.XID_REPORTE_RAI }),
                    beforeSend: function () {
                        bloquoteObject();
                    },
                    success: function (data) {

                        if (!data.rpta) {
                            errorAddModelo("divError", "ulListaError", data.errores);
                        } else {
                            cargarGridReporteRai();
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

    });


});