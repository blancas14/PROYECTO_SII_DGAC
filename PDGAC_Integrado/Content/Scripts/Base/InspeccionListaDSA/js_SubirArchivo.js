$(document).ready(function () {
    
    $('#file_archivo').fileinput({
        language: 'es',
        showUpload: false,
        maxFileCount: 3,
        maxFileSize: 5242880,        
        showPreview: false,
        browseLabel: '',
        removeLabel: '',
        //layoutTemplates: { actions: '<div class="file-actions">\n' + ' <div class="file-footer-buttons">\n' + '{delete}' + ' </div>\n' + ' {drag}\n' + ' <div class="clearfix"></div>\n' + '</div>', actionDelete: '<button type="button" class="kv-file-remove btn btn-xs btn-default" title="Eliminar archivo"><i class="glyphicon glyphicon-trash text-danger"></i></button>\n' },
        //uploadUrl: "/InspeccionListaDSA/FileDiscrepancia",
        allowedFileExtensions: ['pdf', 'docx', 'doc', 'jpg', 'jpeg', 'png']
    });
    

    gridFileDiscrepancia();

    $("#btnRegistroArchivoDis").click(function () {
        if (validaSaveArchivo()) {

            var nFilas = $("#tblListaVerificacion tr.recorrerLista").length;
            console.log(nFilas);
            console.log($("#file_archivo").val());

            var formData = new FormData();

            var totalFiles = document.getElementById("file_archivo").files.length;
            console.log(totalFiles);
            for (var i = 0; i < totalFiles; i++) {
                var file = document.getElementById("file_archivo").files[i];
                console.log(file);
                formData.append("file_archivo", file);
            }
                   
            formData.append("XID_DISCREPANCIA", $("#XID_DISCREPANCIA").val());
            formData.append("XID_INSPECCION", $("#XID_INSPECCION").val());
            formData.append("XID_ACTIVIDAD_DS", $("#XID_ACTIVIDAD_DS").val());
            formData.append("XID_PERSONA_JURIDICA", $("#o_T_GEND_ACTIVIDAD_DS_XID_PERSONA_JURIDICA").val());
            formData.append("XID_TIPO_ACTIVIDAD_DS", $("#o_T_GEND_ACTIVIDAD_DS_XID_TIPO_ACTIVIDAD_DS").val());

            $.ajax({
                datatype: 'json',
                url: '/InspeccionListaDSA/SubirFileDiscrepancia',
                type: 'POST',
                //async: false,
                contentType: false,
                processData: false,
                data: formData,
                beforeSend: function () {
                    bloquoteModal();
                    bloquoteObject();
                },
                success: function (data) {
                    if (!data.rpta) {
                        errorAddModelo("divErrorFile", "ulListaFile", data.errores);
                    } else {

                        gridFileDiscrepancia();

                    }
                    desbloqModal();
                    desbloqObject();
                }
            }).fail(function (jqxhr, textStatus, error) {
                var err = textStatus + ', ' + error;
                console.log(err);
                desbloqModal();
                desbloqObject();
            });

        }

    });

    $("#btnEliminarFileD").bind("click", function () {
        var url = $(this).attr("data-url");
        var gridData = $("#gridFilesDiscrepancia").data("kendoGrid");
        var itemData = gridData.dataItem(gridData.select());
        if (itemData != null) {
            $.ajax({
                type: "POST",
                datatype: 'json',
                url: url,
                data: JSON.stringify({ fileName: itemData.XID_XARCHIVO, flg_archivo: itemData .FLG_ARCHIVO}),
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
                        $('#gridFilesDiscrepancia').data('kendoGrid').dataSource.read();
                        $('#gridFilesDiscrepancia').data('kendoGrid').refresh();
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

    $("#btnDescargarFileD").bind("click", function () {
        
        var gridData = $("#gridFilesDiscrepancia").data("kendoGrid");
        var itemData = gridData.dataItem(gridData.select());
        if (itemData != null) {

            var strRuta = "/InspeccionListaDSA/DownloadDocumento?"
            strRuta += "Index=" + itemData.XID_XARCHIVO;
            strRuta += "&flg_archivo=" + itemData.FLG_ARCHIVO;
            window.open(strRuta);

        }
        else {
            bootbox.alert("Seleccione un registro!");
        }
        
    });

});

function gridFileDiscrepancia() {
    $("#gridFilesDiscrepancia").html('');

    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                type: "POST",
                url: "/InspeccionListaDSA/ConsultaArchivos",
                contentType: "application/json",
                dataType: 'json'
            },
            parameterMap: function (options, operation) {
                return JSON.stringify({ Id_Inspeccion_Lista: $('#ID_INSPECCION_LISTA_DSA_ARCH').val(), Id_Contenido: $("#ID_CONTENIDO_LISTA_DSA_ARCH").val() });
            }
        },
        schema: {
            data: "lista",
            type: 'json',
            model: {
                fields: {
                    XID_XARCHIVO: { type: "string" },
                    ARCHIVO: { type: "string" },
                    FLG_ARCHIVO: { type: "string" },
                    DESCRIPCION: { type: "string" }
                }
            }
        }
    });

    var grid = $("#gridFilesDiscrepancia").kendoGrid({
        dataSource: dataSource,
        scrollable: true,
        selectable: "row",
        columns: [
            {
                field: "XID_XARCHIVO",
                width: 90,
                title: "XID_XARCHIVO",
                hidden: true
            }, {
                field: "ARCHIVO",
                width: 90,
                title: "ARCHIVO",
                hidden: true
            }, {
                field: "FLG_ARCHIVO",
                width: 90,
                title: "FLG_ARCHIVO",
                hidden: true
            }, {
                field: "DESCRIPCION",
                flex: 1,
                title: "LISTADO DE ARCHIVOS SUBIDOS"
            }]
    }).data("kendoGrid");
}

function validaSaveArchivo() {
    var objData = [];
    var flg = true;
    $(".valError").removeClass("valError");

    if ($("#file_archivo").val().trim() == "") {
        flg = false;
        objData.push({ "file_archivo": [{ ErrorMessage: "Debe adjuntar un archivo" }] })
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