var l_Codigo_Suceso;
var correosAgregados = [];
$(function () {

    $('#file_solicitud').fileinput({
        language: 'es',
        showUpload: false,
        //maxFileSize: 5242880,
        //maxFileCount: 3,
        showPreview: false,
        //layoutTemplates: { actions: '<div class="file-actions">\n' + ' <div class="file-footer-buttons">\n' + '{delete}' + ' </div>\n' + ' {drag}\n' + ' <div class="clearfix"></div>\n' + '</div>', actionDelete: '<button type="button" class="kv-file-remove btn btn-xs btn-default" title="Eliminar archivo"><i class="glyphicon glyphicon-trash text-danger"></i></button>\n' },
        //allowedFileExtensions: ['docx', 'xlsx', 'pptx', 'pdf', 'doc', 'xls', 'ppt', 'png', 'jpg', 'jpeg', 'txt'],
    });

    $("#ID_PERSONA_JURIDICA").kendoComboBox({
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

                if ($.trim($("#ID_PERSONA_JURIDICA").data("kendoComboBox").value()) != "" && $("#ID_PERSONA_JURIDICA").data("kendoComboBox").value() != null) {
                    $.ajax({
                        datatype: 'json',
                        url: '/NotificacionFO/GetAnioRai',
                        type: 'POST',
                        contentType: "application/json",
                        data: JSON.stringify({
                            Id_Persona_Juridica: $.trim($("#ID_PERSONA_JURIDICA").data("kendoComboBox").value())
                        }),
                        beforeSend: function () {
                            bloquoteObject();
                        },
                        success: function (data) {

                            if (!data.rpta) {
                                errorAddModelo("divError", "ulListaError", data.errores);
                            } else {
                                l_Ano = data.data;
                                l_Correo = data.datacorreo;
                                

                                var lObjeto = [];
                                var multiselect = $("#ID_ANO").data("kendoComboBox");
                                multiselect.setDataSource(lObjeto);
                                multiselect.value([]);

                                var lObjetoTaxo = [];
                                var multiselect = $("#l_ID_TAXONOMIA_SUCESO").data("kendoMultiSelect");
                                multiselect.setDataSource(lObjetoTaxo);
                                multiselect.value([]);

                                var lObjetoCodigo = [];
                                var multiselectSuceso = $("#ID_CODIGO_RAI_l").data("kendoMultiSelect");
                                multiselectSuceso.setDataSource(lObjetoCodigo);
                                multiselectSuceso.value([]);

                                var lObjetoCorreo = [];
                                var multiselectSuceso = $("#CORREO_1").data("kendoComboBox");
                                multiselectSuceso.setDataSource(lObjetoCorreo);
                                multiselectSuceso.value([]);

                                console.log(l_Ano);
                                console.log(l_Correo);

                                $.each(l_Ano, function (index, value) {
                                    var Objeto = {
                                        value: value.ID_ANO,
                                        text: value.DESCRIPCION
                                    }
                                    lObjeto.push(Objeto);
                                });
                                console.log(lObjeto);
                                var multiselect = $("#ID_ANO").data("kendoComboBox");
                                multiselect.setDataSource(lObjeto);
                                multiselect.value([]);

                                console.log(l_Correo);
                                $.each(l_Correo, function (index, value) {
                                    var Objeto = {
                                        value: value.ID_USUARIO,
                                        text: value.CORREO
                                    };
                                    lObjetoCorreo.push(Objeto);
                                });
                                console.log(lObjetoCorreo);
                                var multiselect = $("#CORREO_1").data("kendoComboBox");
                                multiselect.setDataSource(lObjetoCorreo);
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
                    var multiselect = $("#ID_ANO").data("kendoComboBox");
                    multiselect.setDataSource(lObjeto);
                    multiselect.value([]);

                    var lObjetoTaxo = [];
                    var multiselect = $("#l_ID_TAXONOMIA_SUCESO").data("kendoMultiSelect");
                    multiselect.setDataSource(lObjetoTaxo);
                    multiselect.value([]);

                    var lObjetoCodigo = [];
                    var multiselectSuceso = $("#ID_CODIGO_RAI_l").data("kendoMultiSelect");
                    multiselectSuceso.setDataSource(lObjetoCodigo);
                    multiselectSuceso.value([]);

                    var lObjetoCorreo = [];
                    var multiselectSuceso = $("#CORREO_1").data("kendoComboBox");
                    multiselectSuceso.setDataSource(lObjetoCorreo);
                    multiselectSuceso.value([]);
                }

            }
        }
    });

    $("#ID_ANO").kendoComboBox({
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

                if ($.trim($("#ID_ANO").data("kendoComboBox").value()) != "" && $("#ID_ANO").data("kendoComboBox").value() != null) {
                    $.ajax({
                        datatype: 'json',
                        url: '/NotificacionFO/GetTaxonomiaRai',
                        type: 'POST',
                        contentType: "application/json",
                        data: JSON.stringify({
                            Id_Persona_Juridica: $.trim($("#ID_PERSONA_JURIDICA").data("kendoComboBox").value()),
                            Id_Ano: $.trim($("#ID_ANO").data("kendoComboBox").text()),
                        }),
                        beforeSend: function () {
                            bloquoteObject();
                        },
                        success: function (data) {

                            if (!data.rpta) {
                                errorAddModelo("divError", "ulListaError", data.errores);
                            } else {
                                l_Taxanomia = data.data;


                                var lObjeto = [];
                                var multiselect = $("#l_ID_TAXONOMIA_SUCESO").data("kendoMultiSelect");
                                multiselect.setDataSource(lObjeto);
                                multiselect.value([]);

                                var lObjetoCodigo = [];
                                var multiselectSuceso = $("#ID_CODIGO_RAI_l").data("kendoMultiSelect");
                                multiselectSuceso.setDataSource(lObjetoCodigo);
                                multiselectSuceso.value([]);




                                console.log(l_Taxanomia);

                                $.each(l_Taxanomia, function (index, value) {
                                    var Objeto = {
                                        ID_TAXONOMIA_SUCESO: value.ID_TAXONOMIA_SUCESO,
                                        DESCRIPCION: value.DESCRIPCION,
                                        NOMBRE_COMPLETO: value.NOMBRE_COMPLETO
                                    }
                                    lObjeto.push(Objeto);
                                });

                                var multiselect = $("#l_ID_TAXONOMIA_SUCESO").data("kendoMultiSelect");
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
                    var multiselect = $("#l_ID_TAXONOMIA_SUCESO").data("kendoMultiSelect");
                    multiselect.setDataSource(lObjeto);
                    multiselect.value([]);

                    var lObjetoCodigo = [];
                    var multiselectSuceso = $("#ID_CODIGO_RAI_l").data("kendoMultiSelect");
                    multiselectSuceso.setDataSource(lObjetoCodigo);
                    multiselectSuceso.value([]);
                }





            }
        }
    });

    

    $("#l_ID_TAXONOMIA_SUCESO").css("width", "100%").kendoMultiSelect({
        dataTextField: "NOMBRE_COMPLETO",
        dataValueField: "ID_TAXONOMIA_SUCESO",
        itemTemplate: '<div class="categoria-list">' +
            '<h5 class="fw-semibold">#: data.NOMBRE_COMPLETO.split("|")[0] #</h5>' +
            '<p class="small">#: data.NOMBRE_COMPLETO.split("|")[1] #</p>' +
            '</div>',
        //tagTemplate: '#: data.NOMBRE_COMPLETO.split(" |")[0] #',
        filter: "contains",
        maxSelectedItems: 1,
        change: function () {

            if ($.trim($("#l_ID_TAXONOMIA_SUCESO").data("kendoMultiSelect").value()) != "" && $("#l_ID_TAXONOMIA_SUCESO").data("kendoMultiSelect").value() != null)
            {
                $.ajax({
                    datatype: 'json',
                    url: '/NotificacionFO/GetCodigoRai',
                    type: 'POST',
                    contentType: "application/json",
                    data: JSON.stringify({
                        Id_Persona_Juridica: $.trim($("#ID_PERSONA_JURIDICA").data("kendoComboBox").value()),
                        Id_Ano: $.trim($("#ID_ANO").data("kendoComboBox").text()),
                        Id_Taxanomia: $.trim($("#l_ID_TAXONOMIA_SUCESO").data("kendoMultiSelect").value().join(","))
                    }),
                    beforeSend: function () {
                        bloquoteObject();
                    },
                    success: function (data) {

                        if (!data.rpta) {
                            errorAddModelo("divError", "ulListaError", data.errores);
                        } else {
                            l_Codigo_Rai = data.data;
                            console.log(l_Codigo_Rai);

                            var lObjeto = [];
                            var multiselect = $("#ID_CODIGO_RAI_l").data("kendoMultiSelect");
                            multiselect.setDataSource(lObjeto);
                            multiselect.value([]);


                            $.each(l_Codigo_Rai, function (index, value) {
                                var Objeto = {
                                    value: value.ID_DATOS_RAI,
                                    text: value.NOMBRE_ARCHIVO
                                }
                                lObjeto.push(Objeto);
                            });


                        }
                        desbloqObject();
                    }
                }).fail(function (jqxhr, textStatus, error) {
                    var err = textStatus + ', ' + error;
                    desbloqObject();
                });
            }
            else
            {
                var lObjeto = [];
                var multiselectSuceso = $("#ID_CODIGO_RAI_l").data("kendoMultiSelect");
                multiselectSuceso.setDataSource(lObjeto);
                multiselectSuceso.value([]);
            }
            

        }
    });

    

    $("#ID_CODIGO_RAI_l").kendoMultiSelect({
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            var selectedValues = cmb.value(); 
            
        }
    });

    

    $("#CORREO_1").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            var selectedValue = cmb.value();
            var correos = cmb.dataSource.data();
            // Filtrar valores no seleccionados
            var filteredCorreos = correos.filter(function (correo) {
                return String(correo.value) !== String(selectedValue);
            });
            // Actualizar la fuente de datos de CORREO_3
            var multiSelect = $("#CORREO_3").data("kendoMultiSelect");
            multiSelect.setDataSource(filteredCorreos);
            multiSelect.value([]); // Limpia cualquier selección previa
        }
    });



    $("#CORREO_3").kendoMultiSelect({
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            var selectedValues = cmb.value();

        }
    });



    $("#agregarCorreo").click(function () {
        var correoAdjunto = $("#CORREO_2").val().trim();
        if (validaEmail(correoAdjunto)) {
            if (!correoYaAgregado(correoAdjunto)) {
                $("#correoAdjuntoContainer").append("<div class='correo-item'>" + correoAdjunto + " <i class='eliminar-correo fa fa-times eliminar-icono-rojo'></i></div>");
                $("#CORREO_2").val('');
            } else {
                bootbox.alert("Este correo ya ha sido agregado");
            }
        }
        else {
            bootbox.alert("Debe ingresar un correo válido");
        }
    });


    $("#ID_SITUACION_FO").kendoComboBox({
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

    $("#btnSaveArchivo").click(function () {
        
        if (valida()) {
            if (validFileType()) {
                if (validCantFile()) {
                    if (validSizeFile()) {
                        SaveNotificacionRai();
                    }
                }
            }
        }

    });


});


$(document).on('click', '.eliminar-correo', function () {
    $(this).parent('.correo-item').remove();
});

function countChar(ctrl, max) {
    var len = ctrl.value.length;
    if (len >= max) {
        ctrl.value = ctrl.value.substring(0, max);
        $(ctrl).parent().find(".char-num").text(0)
    } else {
        $(ctrl).parent().find(".char-num").text(max - len);
    }
}


function SaveNotificacionRai() {

    var correosSet = new Set();

    var formData = new FormData();

    var totalPdf = document.getElementById("file_solicitud").files.length;

    var correosSeleccionadosCORREO1 = $.trim($("#CORREO_1").data("kendoComboBox").text());
    if (correosSeleccionadosCORREO1.length > 0) {
        correosSet.add(normalizarCorreo(correosSeleccionadosCORREO1));
    }

    var correoIdCORREO1 = $("#CORREO_1").data("kendoComboBox").value();
    var correosIds = [correoIdCORREO1];

    var correosSeleccionadosCORREO3 = $("#CORREO_3").data("kendoMultiSelect").dataItems();
    if (correosSeleccionadosCORREO3.length > 0) {
        correosSeleccionadosCORREO3.forEach(function (item) {
            correosSet.add(normalizarCorreo(item.text));
            correosIds.push(item.value);
        });
    }

    $("#correoAdjuntoContainer").children().each(function () {
        correosSet.add(normalizarCorreo($.trim($(this).text())));
    });
        
    var correosConcatenados = Array.from(correosSet).join(";");
    var correosIdsConcatenados = correosIds.join(",");

    console.log(correosConcatenados);
    console.log(correosIdsConcatenados);
    var XID_ENVIOS_RAI = $("#XID_ENVIOS_RAI").val();
    var XID_NOTIFICACION_RAI = $("#XID_NOTIFICACION_RAI").val();
    var ID_CODIGO_RAI_l = $("#ID_CODIGO_RAI_l").data("kendoMultiSelect").value().join();
    var ID_PERSONA_JURIDICA = $("#ID_PERSONA_JURIDICA").val();
    var ID_TAXONOMIA_RAI_l = $("#l_ID_TAXONOMIA_SUCESO").data("kendoMultiSelect").value().join();
    var ID_SITUACION_FO = $("#ID_SITUACION_FO").val();
    var DESCRIPCION = $("#DESCRIPCION").val();
    var CORREO = correosConcatenados;
    var ID_CORREOS_USUARIOS = correosIdsConcatenados;

    formData.append("XID_ENVIOS_RAI", XID_ENVIOS_RAI);
    formData.append("XID_NOTIFICACION_RAI", XID_NOTIFICACION_RAI);
    formData.append("ID_CODIGO_RAI_l", ID_CODIGO_RAI_l);
    formData.append("ID_PERSONA_JURIDICA", ID_PERSONA_JURIDICA);
    formData.append("ID_TAXONOMIA_RAI_l", ID_TAXONOMIA_RAI_l);
    formData.append("ID_SITUACION_FO", ID_SITUACION_FO);
    formData.append("DESCRIPCION", DESCRIPCION);
    formData.append("CORREO", CORREO);
    formData.append("ID_CORREOS_USUARIOS", ID_CORREOS_USUARIOS);

    for (var i = 0; i < totalPdf; i++) {
        var file = document.getElementById("file_solicitud").files[i];
        formData.append("file_solicitud", file);
    }

    
    $.ajax({
        type: 'POST',
        url: '/NotificacionFO/SaveNotificacionRai',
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
                errorAddModelo("divErrorMensaje", "ulListaErrorMensaje", data.errores);
                desbloqObject();
            } else {
                $("#contenedor").modal('hide');
                CargargridNotificacion();
            }
            desbloqObject();
        }
    }).fail(function (jqxhr, textStatus, error) {
        var err = textStatus + ', ' + error;
        console.log("Request Failed: " + err);
    });
    
}

function normalizarCorreo(correo) {
    return correo.toLowerCase().trim();
}
function valida() {

    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($("#ID_PERSONA_JURIDICA").data("kendoComboBox").value() == null || $("#ID_PERSONA_JURIDICA").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="ID_PERSONA_JURIDICA_listbox"]').parents("span").addClass("valError");
        objData.push({ "ID_PERSONA_JURIDICA": [{ ErrorMessage: "Debe seleccionar la empresa" }] })
    }
    if ($("#ID_ANO").data("kendoComboBox").value() == null || $("#ID_ANO").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="ID_ANO_listbox"]').parents("span").addClass("valError");
        objData.push({ "ID_ANO": [{ ErrorMessage: "Debe seleccionar el año" }] })
    }
    if ($("#l_ID_TAXONOMIA_SUCESO").data("kendoMultiSelect").value() == null || $("#l_ID_TAXONOMIA_SUCESO").data("kendoMultiSelect").value() == "") {
        flg = false;
        $('[aria-owns="l_ID_TAXONOMIA_SUCESO_taglist l_ID_TAXONOMIA_SUCESO_listbox"]').parent("div").addClass("valError");
        objData.push({ "ID_CODIGO_RAI_l": [{ ErrorMessage: "Debe seleccionar una categoría ADREP como mínimo" }] })
    }
    if ($("#ID_CODIGO_RAI_l").data("kendoMultiSelect").value() == null || $("#ID_CODIGO_RAI_l").data("kendoMultiSelect").value() == "") {
        flg = false;
        $('[aria-owns="ID_CODIGO_RAI_l_taglist ID_CODIGO_RAI_l_listbox"]').parent("div").addClass("valError");
        objData.push({ "ID_CODIGO_RAI_l": [{ ErrorMessage: "Debe seleccionar un suceso RAI como mínimo" }] })
    }    
    if ($("#DESCRIPCION").val() == "") {
        flg = false;
        $("#DESCRIPCION").parents("span").addClass("valError");
        objData.push({ "DESCRIPCION": [{ ErrorMessage: "Debe ingresar un mensaje" }] })
    }
    if ($("#ID_SITUACION_FO").data("kendoComboBox").value() == null || $("#ID_SITUACION_FO").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="ID_SITUACION_FO_listbox"]').parents("span").addClass("valError");
        objData.push({ "ID_SITUACION_FO": [{ ErrorMessage: "Debe seleccionar la situación" }] })
    }
    if ($("#CORREO_1").data("kendoComboBox").value() == null || $("#CORREO_1").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="CORREO_1_listbox"]').parents("span").addClass("valError");
        objData.push({ "CORREO_1": [{ ErrorMessage: "Debe seleccionar un correo" }] })
    }

    if (flg) {
        $("#divErrorMensaje").hide();
    }
    else {
        $("#divErrorMensaje").html('<strong>No se puede grabar</strong><ul id="ulListaErrorMensaje"></ul>');
        errorAddJS("divErrorMensaje", "ulListaErrorMensaje", objData)
    }

    return flg;
}


function validaEmail(email) {

    var re = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;
    return re.test(email);
}


function correoYaAgregado(correo) {

    var correosAgregados = false;
    $("#correoAdjuntoContainer div").each(function () {

        if ($(this).text().trim() === correo) {
            correosAgregados = true;
            return false;
        }
    });
    return correosAgregados;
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
        $("#divErrorMensaje").hide();
    }
    else {
        $("#divErrorMensaje").html('<strong>No se puede grabar</strong><ul id="ulListaErrorMensaje"></ul>');
        errorAddJS("divErrorMensaje", "ulListaErrorMensaje", objData)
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
        $("#divErrorMensaje").hide();
    }
    else {
        $("#divErrorMensaje").html('<strong>No se puede grabar</strong><ul id="ulListaErrorMensaje"></ul>');
        errorAddJS("divErrorMensaje", "ulListaErrorMensaje", objData)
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
        $("#divErrorMensaje").hide();
    }
    else {
        $("#divErrorMensaje").html('<strong>No se puede grabar</strong><ul id="ulListaErrorMensaje"></ul>');
        errorAddJS("divErrorMensaje", "ulListaErrorMensaje", objData)
    }

    return flg;
}