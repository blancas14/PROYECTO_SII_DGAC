$(document).ready(function () {

    $('[data-toggle="tooltip"]').tooltip();

    $('#file_solicitud').fileinput({
        language: 'es',
        showUpload: false,
        maxFileSize: 5242880,
        maxFilesNum: 15,
        layoutTemplates: { actions: '<div class="file-actions">\n' + ' <div class="file-footer-buttons">\n' + '{delete}' + ' </div>\n' + ' {drag}\n' + ' <div class="clearfix"></div>\n' + '</div>', actionDelete: '<button type="button" class="kv-file-remove btn btn-xs btn-default" title="Eliminar archivo"><i class="glyphicon glyphicon-trash text-danger"></i></button>\n' },
        allowedFileExtensions: ['docx', 'xlsx', 'pptx', 'pdf', 'doc', 'xls', 'ppt', 'png', 'jpg', 'jpeg', 'txt', 'avi', 'mpeg', 'rar', 'zip', 'mp4'],
    });

    $("#XID_GIRO").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            // selectedIndex of -1 indicates custom value
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            } else {
                
                if ($.trim($("#XID_GIRO").data("kendoComboBox").value()) != "" && $("#XID_GIRO").data("kendoComboBox").value() != null) {
                    $.ajax({
                        datatype: 'json',
                        url: '/ArchivosExtranet/getEmpresasArchivos',
                        type: 'POST',
                        contentType: "application/json",
                        data: JSON.stringify({
                            Index: $.trim($("#XID_GIRO").data("kendoComboBox").value())
                        }),
                        beforeSend: function () {
                            bloquoteObject();
                        },
                        success: function (data) {

                            if (!data.rpta) {
                                errorAddModelo("divError", "ulListaError", data.errores);
                            } else {
                                var l_T_Genm_Persona_Juridica = data.data;
                                console.log(l_T_Genm_Persona_Juridica);
                                
                                var lObjeto = [];
                                var multiselect = $("#XPERSONA_JURIDICA").data("kendoMultiSelect");
                                multiselect.setDataSource(lObjeto);
                                multiselect.value([]);

                                var lObjetoUser = [];
                                var multiselectUser = $("#XUSUARIO").data("kendoMultiSelect");
                                multiselectUser.setDataSource(lObjetoUser);
                                multiselectUser.value([]);

                                lObjeto.push({
                                    value: 0,
                                    text: "TODOS"
                                });
                                $.each(l_T_Genm_Persona_Juridica, function (index, value) {
                                    var Objeto = {
                                        value: value.ID_PERSONA_JURIDICA,
                                        text: value.RAZON_SOCIAL
                                    }
                                    lObjeto.push(Objeto);
                                });
                                var multiselect = $("#XPERSONA_JURIDICA").data("kendoMultiSelect");
                                multiselect.setDataSource(lObjeto);
                                multiselect.value([]);
                                
                            }
                            desbloqObject();
                        }
                    }).fail(function (jqxhr, textStatus, error) {
                        var err = textStatus + ', ' + error;
                        desbloqObject();
                    });

                } else {
                    var lObjeto = [];
                    var multiselect = $("#XPERSONA_JURIDICA").data("kendoMultiSelect");
                    multiselect.setDataSource(lObjeto);
                    multiselect.value([]);

                    var lObjetoUser = [];
                    var multiselectUser = $("#XUSUARIO").data("kendoMultiSelect");
                    multiselectUser.setDataSource(lObjetoUser);
                    multiselectUser.value([]);
                }
                
            }
        },
    });
       
    $("#XPERSONA_JURIDICA").kendoMultiSelect({
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function (e) {

            if ($("#XPERSONA_JURIDICA").data("kendoMultiSelect").value().indexOf(0) >= 0) {
                this.value([0]);

            }

            if ($.trim($("#XPERSONA_JURIDICA").data("kendoMultiSelect").value()) != "" && $("#XPERSONA_JURIDICA").data("kendoMultiSelect").value() != null) {
                $.ajax({
                    datatype: 'json',
                    url: '/ArchivosExtranet/GetUsuarioPJ',
                    type: 'POST',
                    contentType: "application/json",
                    data: JSON.stringify({
                        Id_Persona_Juridica: $.trim($("#XPERSONA_JURIDICA").data("kendoMultiSelect").value().join())
                    }),
                    beforeSend: function () {
                        bloquoteObject();
                    },
                    success: function (data) {

                        if (!data.rpta) {
                            errorAddModelo("divError", "ulListaError", data.errores);
                        } else {
                            var l_GENM_USUARIO = data.data;

                            var lObjeto = [];
                            var multiselect = $("#XUSUARIO").data("kendoMultiSelect");
                            multiselect.setDataSource(lObjeto);
                            multiselect.value([]);

                            $.each(l_GENM_USUARIO, function (index, value) {
                                var Objeto = {
                                    value: value.XUSUARIO,
                                    text: value.LOGIN
                                }
                                lObjeto.push(Objeto);
                            });
                            var multiselect = $("#XUSUARIO").data("kendoMultiSelect");
                            multiselect.setDataSource(lObjeto);
                            multiselect.value([]);
                        }
                        desbloqObject();
                    }
                }).fail(function (jqxhr, textStatus, error) {
                    var err = textStatus + ', ' + error;
                    desbloqObject();
                });

            } else {
                var lObjeto = [];
                var multiselect = $("#XUSUARIO").data("kendoMultiSelect");
                multiselect.setDataSource(lObjeto);
                multiselect.value([]);
            }

        }
    });
    
    $("#XUSUARIO").kendoMultiSelect({
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains"
    });

    $("#XID_ANO").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            // selectedIndex of -1 indicates custom value
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
        }
    });

    $("#XID_TIPO_ARCHIVO_EXTRANET").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            // selectedIndex of -1 indicates custom value
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            } 
        }
    });


    $("#btnGuardarRegArchivo").click(function () {
        saveArchivo();
    });

    $("#subirArchivo").submit(function (e) {
        e.preventDefault();
        $.ajax({
            url: '/ArchivosExtranet/FileDiscrepanciaGrupo',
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
                    $("#contenedor2").modal("hide");
                    cargarDocumentos();
                }
                desbloqObject();
            },
            error: function (request, status, error) {
                //alert('error');
                desbloqObject();
            }
        });

    });

    

});


function validaArchivo() {
    var objData = [];
    var flg = true;
    $(".valError").removeClass("valError");

    var totalFile = document.getElementById("file_solicitud").files.length;

    //var filex = document.getElementById("ARCHIVO").files[0];

    //console.log(filex);


    if ($("#XID_GIRO").data("kendoComboBox").value() == null || $("#XID_GIRO").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="XID_GIRO_listbox"]').parents("span").addClass("valError");
        objData.push({ "XID_GIRO": [{ ErrorMessage: "Debe seleccionar un giro" }] })
    }
    if ($("#XPERSONA_JURIDICA").data("kendoMultiSelect").value() == null || $("#XPERSONA_JURIDICA").data("kendoMultiSelect").value() == "") {
        flg = false;
        $('[aria-owns="XPERSONA_JURIDICA_taglist XPERSONA_JURIDICA_listbox"]').parent("div").addClass("valError");
        objData.push({ "XPERSONA_JURIDICA": [{ ErrorMessage: "Debe seleccionar una empresa como mínimo" }] })
    }
    if ($("#XUSUARIO").data("kendoMultiSelect").value() == null || $("#XUSUARIO").data("kendoMultiSelect").value() == "") {
        flg = false;
        $('[aria-owns="XUSUARIO_taglist XUSUARIO_listbox"]').parent("div").addClass("valError");
        objData.push({ "XUSUARIO": [{ ErrorMessage: "Debe seleccionar una usuario como mínimo" }] })
    }
    if ($("#XID_ANO").data("kendoComboBox").value() == null || $("#XID_ANO").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="XID_ANO_listbox"]').parents("span").addClass("valError");
        objData.push({ "XID_ANO": [{ ErrorMessage: "Debe seleccionar el año" }] })
    }
    if ($("#XID_TIPO_ARCHIVO_EXTRANET").data("kendoComboBox").value() == null || $("#XID_TIPO_ARCHIVO_EXTRANET").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="XID_TIPO_ARCHIVO_EXTRANET_listbox"]').parents("span").addClass("valError");
        objData.push({ "XID_TIPO_ARCHIVO_EXTRANET": [{ ErrorMessage: "Debe seleccionar el tipo de archivo" }] })
    }
    if ($("#file_solicitud").val().trim() == "") {
        flg = false;
        objData.push({ "file_solicitud": [{ ErrorMessage: "Debe adjuntar un archivo" }] })
    }
    else {
        if (totalFile > 5) {
            flg = false;
            objData.push({ "file_solicitud": [{ ErrorMessage: "Debe adjuntar 5 archivos máximo" }] })

        }

    }
    
    if (flg) {
        $("#divError").hide();
    }
    else {
        $("#divErrorFile").html('<strong>No se puede grabar</strong><ul id="ulListaErrorFile"></ul>');
        errorAddJS("divErrorFile", "ulListaErrorFile", objData)
    }

    return flg;
}

/*
function saveArchivo() {
    if (validaArchivo()) {
        var formData = new FormData();
       
       
        var totalFileFoto = document.getElementById("file_solicitud").files.length;
        console.log(totalFileFoto);

        for (var i = 0; i < totalFileFoto; i++) {
            var file = document.getElementById("file_solicitud").files[i];
            formData.append("ADJUNTO", file);
        }

        

        //formData.append("XID_PERSONA_JURIDICA", $("#XID_PERSONA_JURIDICA").val());
        formData.append("XID_GIRO", $("#XID_GIRO").val());
        formData.append("XID_USUARIO", $("#XUSUARIO").val().join());
        formData.append("TIPO_ARCHIVO", 1);
        formData.append("XID_ANO", $("#XID_ANO").val());
        formData.append("XID_TIPO_ARCHIVO_EXTRANET", $("#XID_TIPO_ARCHIVO_EXTRANET").val());
        formData.append("DESCRIPCION_ANO", $("#XID_ANO option:selected").text())
        console.log(formData);
        
        $.ajax({
            type: 'POST',
            url: '/ArchivosExtranet/FileDiscrepanciaGrupo',
            data: formData,
            datatype: 'json',
            contentType: false,
            processData: false,
            beforeSend: function () {
                bloquoteModal();
            },
            success: function (data) {
                desbloqModal();
                if (!data.rpta) {
                    errorAddModelo("divErrorFile", "ulListaErrorFile", data.errores);
                } else {
                    $("#contenedor2").modal("hide");
                    cargarDocumentos();
                    
                }
            }
        });
        
    }
}
*/

function saveArchivo() {
    if (validaArchivo()) {
        
       


    }
}

