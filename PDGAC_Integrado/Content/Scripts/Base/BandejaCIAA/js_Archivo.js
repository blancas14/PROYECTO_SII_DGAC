$(document).ready(function () {

    
    $('#file_solicitud').fileinput({
        language: 'es',
        showUpload: false,
        //maxFileSize: 5242880,
        //maxFileCount: 3,
        showPreview: false,
        //layoutTemplates: { actions: '<div class="file-actions">\n' + ' <div class="file-footer-buttons">\n' + '{delete}' + ' </div>\n' + ' {drag}\n' + ' <div class="clearfix"></div>\n' + '</div>', actionDelete: '<button type="button" class="kv-file-remove btn btn-xs btn-default" title="Eliminar archivo"><i class="glyphicon glyphicon-trash text-danger"></i></button>\n' },
        //allowedFileExtensions: ['docx', 'xlsx', 'pptx', 'pdf', 'doc', 'xls', 'ppt', 'png', 'jpg', 'jpeg', 'txt'],
    });
    
    
    
    $("#ID_SITUACION_CIAA").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            } else {
                if ($("#ID_SITUACION_CIAA").data("kendoComboBox").value() == 4) {
                    $("#divArchivo").hide();
                    $("#file_solicitud").fileinput('clear');
                } else {
                    $("#divArchivo").show();
                }
            }
        }
    });

    $("#XID_PERSONA_JURIDICA").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            } else {

                $.ajax({
                    dataType: "json",
                    url: "/BandejaCIAA/ListarCorreo",
                    data: {
                        Index: $("#XID_PERSONA_JURIDICA").data("kendoComboBox").value()
                    },
                    beforeSend: function () {
                        bloquoteObject();
                    },
                    success: function (data) {
                        console.log(data.dato);
                        if (!data.valid) {

                            var lObjeto = [];
                            var multiselect = $("#ID_CORREO").data("kendoComboBox");
                            multiselect.setDataSource(lObjeto);
                            multiselect.value([]);

                            bootbox.alert("Ocurrio un problema, intentelo más tarde");
                        } else {
                            if ($.trim($("#XID_PERSONA_JURIDICA").data("kendoComboBox").value()) != "" && $("#XID_PERSONA_JURIDICA").data("kendoComboBox").value() != null) {

                                console.log(data.dato);

                                var lObjeto = [];
                                var multiselect = $("#ID_CORREO").data("kendoComboBox");
                                multiselect.setDataSource(lObjeto);
                                multiselect.value([]);

                                $.each(data.dato, function (index, value) {
                                    var Objeto = {
                                        value: value.ID_USUARIO,
                                        text: value.CORREO
                                    }
                                    lObjeto.push(Objeto);
                                });
                                multiselect = $("#ID_CORREO").data("kendoComboBox");
                                multiselect.setDataSource(lObjeto);
                            } else {
                                var lObjeto = [];
                                var multiselect = $("#ID_CORREO").data("kendoComboBox");
                                multiselect.setDataSource(lObjeto);
                                multiselect.value([]);
                            }
                            


                        }

                        desbloqObject();

                    }
                });

            }
        }
    });

    $("#ID_CORREO").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
        }
    });

    var pj = $("#XID_PERSONA_JURIDICA").data("kendoComboBox");
    pj.trigger("change");

    $("#FLG_ARCHIVO").bootstrapToggle({
        on: 'SI',
        off: 'NO'
    });

    $("#btnSaveArchivo").click(function () {

        if (valida()) {
            if (validFileType()) {
                if (validCantFile()) {
                    if (validSizeFile()) {
                        SaveArchivo();                        
                    }
                }
            }
        }

    });

});

function SaveArchivo() {

    var formData = new FormData();

    var totalPdf = document.getElementById("file_solicitud").files.length;

    var DESCRIPCION = $("#DESCRIPCION").val();
    var XID_SUCESO_AEREO = $("#XID_SUCESO_AEREO").val();
    var FLG_ARCHIVO = $("#FLG_ARCHIVO").is(":checked") == true ? true : false;
    var ID_SITUACION_CIAA = $("#ID_SITUACION_CIAA").val();
    var XID_PERSONA_JURIDICA = $("#XID_PERSONA_JURIDICA").val();
    var CORREO = $("#ID_CORREO").data("kendoComboBox").text();
    var FLG_PASO = $("#FLG_PASO").val();
    var CODIGO_CIAA = $("#divCodigo").text();
    
    formData.append("DESCRIPCION", DESCRIPCION);
    formData.append("XID_SUCESO_AEREO", XID_SUCESO_AEREO);
    formData.append("FLG_ARCHIVO", FLG_ARCHIVO);
    formData.append("ID_SITUACION_CIAA", ID_SITUACION_CIAA);
    formData.append("XID_PERSONA_JURIDICA", XID_PERSONA_JURIDICA);
    formData.append("CORREO", CORREO);
    formData.append("FLG_PASO", FLG_PASO);
    formData.append("CODIGO_CIAA", CODIGO_CIAA);

    for (var i = 0; i < totalPdf; i++) {
        var file = document.getElementById("file_solicitud").files[i];
        formData.append("file_solicitud", file);
    }
    
    $.ajax({
        type: 'POST',
        url: '/BandejaCIAA/SaveArchivo',
        data: formData,
        datatype: 'json',
        contentType: false,
        processData: false,
        beforeSend: function () {
            bloquoteObject();
        },
        success: function (data) {
            
            if (!data.rpta) {
                errorAddModelo("divErrorArchivo", "ulListaErrorArchivo", data.errores);
                desbloqObject();
                return;
            }            

            bootbox.alert({
                title: "Notificación de Formalización de Investigación de Suceso Aéreo",
                message: '<h4 class="text-center">' +
                        '<i class="fa fa-check-circle-o fa-4x text-success"></i>' +
                        '<br /><br />' +
                        data.errores +
                        '</h4>',
                callback: function () {
                    $("#FLG_ENVIADO").val(data.flg_enviado);
                    $("#contenedor").modal('hide');
                    loadObservacion();
                    if (data.flg_situacion == 4) {
                        $("#btnAddObs").hide();
                    }
                }
            });

            desbloqObject();
            
        }
    });
    
}

function countChar(ctrl, max) {
    var len = ctrl.value.length;
    if (len >= max) {
        ctrl.value = ctrl.value.substring(0, max);
        $(ctrl).parent().find(".char-num").text(0)
    } else {
        $(ctrl).parent().find(".char-num").text(max - len);
    }
}

function valida() {

    $(".valError").removeClass("valError");
    var objData = [];
    var flg_paso = $("#FLG_PASO").val();
    console.log(flg_paso);

    var flg = true;

    if ($("#DESCRIPCION").val() == "") {
        flg = false;
        $("#DESCRIPCION").parents("span").addClass("valError");
        objData.push({ "DESCRIPCION": [{ ErrorMessage: "Debe ingresar una descripción" }] })        
    }
    if (flg_paso == "False")
    {
        if ($("#XID_PERSONA_JURIDICA").data("kendoComboBox").value() == null || $("#XID_PERSONA_JURIDICA").data("kendoComboBox").value() == "") {
            flg = false;
            $('[aria-owns="XID_PERSONA_JURIDICA_listbox"]').parents("span").addClass("valError");
            objData.push({ "XID_PERSONA_JURIDICA": [{ ErrorMessage: "Debe seleccionar la empresa" }] })
        }
        if ($("#ID_CORREO").data("kendoComboBox").value() == null || $("#ID_CORREO").data("kendoComboBox").value() == "") {
            flg = false;
            $('[aria-owns="ID_CORREO_listbox"]').parents("span").addClass("valError");
            objData.push({ "ID_CORREO": [{ ErrorMessage: "Debe seleccionar el correo" }] })
        }

    }

    if (flg) {
        $("#divErrorArchivo").hide();
    }
    else {
        $("#divErrorArchivo").html('<strong>No se puede grabar</strong><ul id="ulListaErrorArchivo"></ul>');
        errorAddJS("divErrorArchivo", "ulListaErrorArchivo", objData)
    }

    return flg;
}

function validFileType() {

    $(".valError").removeClass("valError");
    var objData = [];

    var flg = true;
    var allowedExtensions = ['docx', 'xlsx', 'pptx', 'pdf', 'doc', 'xls', 'ppt', 'png', 'jpg', 'jpeg', 'txt'];
    var files = document.getElementById("file_solicitud").files;
    
    for (var i = 0; i < files.length; i++) {
        var file = files[i];
        var fileExtension = file.name.split('.').pop().toLowerCase();

        if (allowedExtensions.indexOf(fileExtension) === -1) {
            flg = false;
            objData.push({ "file_solicitud": [{ ErrorMessage: "El archivo " + file.name + " tiene una extensión no permitida." }] })
        }
    }


    if (flg) {
        $("#divErrorArchivo").hide();
    }
    else {
        $("#divErrorArchivo").html('<strong>No se puede grabar</strong><ul id="ulListaErrorArchivo"></ul>');
        errorAddJS("divErrorArchivo", "ulListaErrorArchivo", objData)
    }

    return flg;
}


function validCantFile() {

    $(".valError").removeClass("valError");
    var objData = [];

    var flg = true;
    var totalFiles = document.getElementById("file_solicitud").files.length;
    console.log(totalFiles);

    if (totalFiles > 3) {
        flg = false;
        objData.push({ "file_solicitud": [{ ErrorMessage: "Ha excedido el límite de archivos permitidos (3)." }] })
    }


    if (flg) {
        $("#divErrorArchivo").hide();
    }
    else {
        $("#divErrorArchivo").html('<strong>No se puede grabar</strong><ul id="ulListaErrorArchivo"></ul>');
        errorAddJS("divErrorArchivo", "ulListaErrorArchivo", objData)
    }

    return flg;
}

function validSizeFile() {

    $(".valError").removeClass("valError");
    var objData = [];

    var flg = true;
    var totalFiles = document.getElementById("file_solicitud").files.length;
    var maxSize = 5242880;

    for (var i = 0; i < totalFiles; i++) {
        var file = document.getElementById("file_solicitud").files[i];
        if (file.size > maxSize) {
            flg = false;
            objData.push({ "file_solicitud": [{ ErrorMessage: "El archivo " + file.name + " excede el tamaño máximo permitido." }] })
        }

    }


    if (flg) {
        $("#divErrorArchivo").hide();
    }
    else {
        $("#divErrorArchivo").html('<strong>No se puede grabar</strong><ul id="ulListaErrorArchivo"></ul>');
        errorAddJS("divErrorArchivo", "ulListaErrorArchivo", objData)
    }

    return flg;
}