$(document).ready(function () {

    $('[data-toggle="tooltip"]').tooltip();

    $('#file_solicitud').fileinput({
        language: 'es',
        showUpload: false,
        maxFileSize: 5242880,
        maxFileCount: 3,
        layoutTemplates: { actions: '<div class="file-actions">\n' + ' <div class="file-footer-buttons">\n' + '{delete}' + ' </div>\n' + ' {drag}\n' + ' <div class="clearfix"></div>\n' + '</div>', actionDelete: '<button type="button" class="kv-file-remove btn btn-xs btn-default" title="Eliminar archivo"><i class="glyphicon glyphicon-trash text-danger"></i></button>\n' },
        allowedFileExtensions: ['pdf', 'docx', 'doc', 'jpg', 'jpeg', 'png'],
    });

    gridFileLista();
    
    $("#subirArchivo").submit(function (e) {
        e.preventDefault();
        var idContenidoListaDSA = $("#subirArchivo #ID_CONTENIDO_LISTA_DSA").val();

        if (validaArchivo()) {
            $.ajax({
                url: '/InspeccionListaDSA/SaveFileLista',
                data: new FormData(this),
                method: 'POST',
                processData: false,
                contentType: false,
                beforeSend: function () {
                    bloquoteObject();
            },
                success: function (data) {
                    $('#divErrorFile').css('display', 'none');
                    if (!data.rpta) {
                        errorAddModelo('divErrorFile', 'ulListaErrorFile', data.errores);
                    } else {
                        console.log(data.cantidad);
                        if (data.cantidad == 0)
                        {
                            var $btnAdjuntar = $('#lbl_' + idContenidoListaDSA);
                            $btnAdjuntar.text('');

                        } else {
                            var $btnAdjuntar = $('#lbl_' + idContenidoListaDSA);
                            $btnAdjuntar.text('Archivos Cargados: ' + data.cantidad);
                        }
                        
                        $("#contenedor").modal("hide");
            }
                    desbloqObject();
            },
                error: function (request, status, error) {
                //alert('error');
                    desbloqObject();
            }
            });
        }
        

    });

    $("#btnEliminarFileLista").bind("click", function () {

        var idContenidoListaDSA = $("#subirArchivo #ID_CONTENIDO_LISTA_DSA").val();

        var url = $(this).attr("data-url");
        var gridData = $("#gridFilesListaDSA").data("kendoGrid");
        var itemData = gridData.dataItem(gridData.select());
        if (itemData != null) {
            $.ajax({
                type: "POST",
                datatype: 'json',
                url: url,
                data: JSON.stringify({ Index: itemData.XID_ARCHIVO_LISTA_DSA }),
                contentType: "application/json",
                beforeSend: function () {
                    bloquoteObject();
                    bloquoteModal();
                },
                success: function (data) {
                    desbloqModal();
                    if (!data.rpta) {
                        errorAddModelo("divErrorFile", "ulListaFile", data.errores);
                        desbloqObject();
                    } else {
                        $('#gridFilesListaDSA').data('kendoGrid').dataSource.read();
                        $('#gridFilesListaDSA').data('kendoGrid').refresh();

                        if (data.cantidad == 0) {
                            var $btnAdjuntar = $('#lbl_' + idContenidoListaDSA);
                            $btnAdjuntar.text('');

                        } else {
                            var $btnAdjuntar = $('#lbl_' + idContenidoListaDSA);
                            $btnAdjuntar.text('Archivos Cargados: ' + data.cantidad);
                        }

                    }
                    desbloqObject();
                }
            }).fail(function (jqxhr, textStatus, error) {
                var err = textStatus + ', ' + error;
                desbloqObject();
            });
        }
        else {
            bootbox.alert("Seleccione un registro!");
        }
    });

    $("#btnDescargarFileLista").bind("click", function () {

        var gridData = $("#gridFilesListaDSA").data("kendoGrid");
        var itemData = gridData.dataItem(gridData.select());
        if (itemData != null) {

            var strRuta = "/InspeccionListaDSA/DownloadArchivoLista?"
            strRuta += "Index=" + itemData.XID_ARCHIVO_LISTA_DSA;
            window.open(strRuta);

        }
        else {
            bootbox.alert("Seleccione un registro!");
        }

    });



});


function validaArchivo() {
    var objData = [];
    var flg = true;
    $(".valError").removeClass("valError");

    if ($("#file_solicitud").val().trim() == "") {
        flg = false;
        objData.push({ "file_solicitud": [{ ErrorMessage: "Debe adjuntar un archivo" }] })
    }

    if (flg) {
        $("#divErrorFile").hide();
    }
    else {
        $("#divErrorFile").html('<strong>No se puede grabar</strong><ul id="ulListaErrorFile"></ul>');
        errorAddJS("divErrorFile", "ulListaErrorFile", objData)
    }

    return flg;
}

function gridFileLista() {
    $("#gridFilesListaDSA").html('');

    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                type: "POST",
                url: "/InspeccionListaDSA/ConsultaArchivosLista",
                contentType: "application/json",
                dataType: 'json'
            },
            parameterMap: function (options, operation) {
                return JSON.stringify({ In_Contenido: $('#ID_CONTENIDO_LISTA_DSA').val(), In_Inspeccion: $('#XID_INSPECCION_LISTA_DSA').val() });
            }
        },
        schema: {
            data: "lista",
            type: 'json',
            model: {
                fields: {
                    XID_ARCHIVO_LISTA_DSA: { type: "string" },
                    ARCHIVO: { type: "string" },                    
                    DESCRIPCION: { type: "string" }
                }
            }
        }
    });

    var grid = $("#gridFilesListaDSA").kendoGrid({
        dataSource: dataSource,
        scrollable: true,
        selectable: "row",
        columns: [
            {
                field: "XID_ARCHIVO_LISTA_DSA",
                width: 90,
                title: "XID_ARCHIVO_LISTA_DSA",
                hidden: true
            }, {
                field: "ARCHIVO",
                width: 90,
                title: "ARCHIVO",
                hidden: true
            }, {
                field: "DESCRIPCION",
                flex: 1,
                title: "LISTADO DE ARCHIVOS SUBIDOS"
            }]
    }).data("kendoGrid");
}
