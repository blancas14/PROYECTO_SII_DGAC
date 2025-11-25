$(document).ready(function () {
   
    $('[data-toggle="tooltip"]').tooltip();

    $('#file_solicitud').fileinput({
        language: 'es',
        showUpload: false,
        maxFileSize: 5242880,
        maxFileCount: 3,
        layoutTemplates: { actions: '<div class="file-actions">\n' + ' <div class="file-footer-buttons">\n' + '{delete}' + ' </div>\n' + ' {drag}\n' + ' <div class="clearfix"></div>\n' + '</div>', actionDelete: '<button type="button" class="kv-file-remove btn btn-xs btn-default" title="Eliminar archivo"><i class="glyphicon glyphicon-trash text-danger"></i></button>\n' },
        allowedFileExtensions: ['pdf'],
    });

    $("#FECHA_CADUCIDAD").css("width", "100%").kendoDatePicker();

    $("#XPERSONA_JURIDICA").kendoComboBox({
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

    

    $("#ID_LISTA_VERIFICACION_DSA").kendoComboBox({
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
                if ($.trim($("#ID_LISTA_VERIFICACION_DSA").data("kendoComboBox").value()) != "" && $("#ID_LISTA_VERIFICACION_DSA").data("kendoComboBox").value() != null) {
                    $.ajax({
                        datatype: 'json',
                        url: '/RegistrarIDE/GetTipoInspeccionIDE',
                        type: 'POST',
                        contentType: "application/json",
                        data: JSON.stringify({
                            In_Lista_Verificacion: $.trim($("#ID_LISTA_VERIFICACION_DSA").data("kendoComboBox").value())
                        }),
                        beforeSend: function () {
                            bloquoteObject();
                        },
                        success: function (data) {

                            if (!data.rpta) {
                                errorAddModelo("divErrorUsuario", "ulListaErrorUsuario", data.errores);
                            } else {

                                var l_T_MAE_TIPO_INSPECCION = data.data;

                                var lObjetoTipo = [];
                                var multiselectTipo = $("#ID_TIPO_INSPECCION").data("kendoComboBox");
                                multiselectTipo.setDataSource(lObjetoTipo);
                                multiselectTipo.value([]);

                                var lObjetoGiro = [];
                                var multiselectGiro = $("#ID_GIRO").data("kendoComboBox");
                                multiselectGiro.setDataSource(lObjetoGiro);
                                multiselectGiro.value([]);

                                var lObjetoHabilita = [];
                                var multiselectHabilita = $("#ID_HABILITACION").data("kendoComboBox");
                                multiselectHabilita.setDataSource(lObjetoHabilita);
                                multiselectHabilita.value([]);

                                var lObjeto = [];
                                lObjeto.push({
                                    value: "",
                                    text: ""
                                });
                                $.each(l_T_MAE_TIPO_INSPECCION, function (index, value) {
                                    var Objeto = {
                                        value: value.ID_TIPO_INSPECCION,
                                        text: value.DESCRIPCION
                                    }
                                    lObjeto.push(Objeto);
                                });
                                var multiselect = $("#ID_TIPO_INSPECCION").data("kendoComboBox");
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
                    var lObjetoTipo = [];
                    var multiselectTipo = $("#ID_TIPO_INSPECCION").data("kendoComboBox");
                    multiselectTipo.setDataSource(lObjetoTipo);
                    multiselectTipo.value([]);

                    var lObjetoGiro = [];
                    var multiselectGiro = $("#ID_GIRO").data("kendoComboBox");
                    multiselectGiro.setDataSource(lObjetoGiro);
                    multiselectGiro.value([]);

                    var lObjetoHabilita = [];
                    var multiselectHabilita = $("#ID_HABILITACION").data("kendoComboBox");
                    multiselectHabilita.setDataSource(lObjetoHabilita);
                    multiselectHabilita.value([]);
                }
            }

        }
    });

    $("#ID_TIPO_INSPECCION").kendoComboBox({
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
                if ($.trim($("#ID_TIPO_INSPECCION").data("kendoComboBox").value()) != "" && $("#ID_TIPO_INSPECCION").data("kendoComboBox").value() != null) {
                    $.ajax({
                        datatype: 'json',
                        url: '/RegistrarIDE/GetGiroIDE',
                        type: 'POST',
                        contentType: "application/json",
                        data: JSON.stringify({
                            In_Lista_Verificacion: $.trim($("#ID_LISTA_VERIFICACION_DSA").data("kendoComboBox").value()),
                            In_Tipo_Inspeccion: $.trim($("#ID_TIPO_INSPECCION").data("kendoComboBox").value())
                        }),
                        beforeSend: function () {
                            bloquoteObject();
                        },
                        success: function (data) {

                            if (!data.rpta) {
                                errorAddModelo("divErrorUsuario", "ulListaErrorUsuario", data.errores);
                            } else {

                                var l_T_GENM_GIRO = data.data;

                                var lObjetoGiro = [];
                                var multiselectGiro = $("#ID_GIRO").data("kendoComboBox");
                                multiselectGiro.setDataSource(lObjetoGiro);
                                multiselectGiro.value([]);

                                var lObjetoHabilita = [];
                                var multiselectHabilita = $("#ID_HABILITACION").data("kendoComboBox");
                                multiselectHabilita.setDataSource(lObjetoHabilita);
                                multiselectHabilita.value([]);

                                var lObjeto = [];
                                lObjeto.push({
                                    value: "",
                                    text: ""
                                });
                                $.each(l_T_GENM_GIRO, function (index, value) {
                                    var Objeto = {
                                        value: value.ID_GIRO,
                                        text: value.DESCRIPCION
                                    }
                                    lObjeto.push(Objeto);
                                });
                                var multiselect = $("#ID_GIRO").data("kendoComboBox");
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
                    
                    var lObjetoGiro = [];
                    var multiselectGiro = $("#ID_GIRO").data("kendoComboBox");
                    multiselectGiro.setDataSource(lObjetoGiro);
                    multiselectGiro.value([]);

                    var lObjetoHabilita = [];
                    var multiselectHabilita = $("#ID_HABILITACION").data("kendoComboBox");
                    multiselectHabilita.setDataSource(lObjetoHabilita);
                    multiselectHabilita.value([]);
                }
            }
        }
    });

    $("#ID_GIRO").kendoComboBox({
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
                if ($.trim($("#ID_GIRO").data("kendoComboBox").value()) != "" && $("#ID_GIRO").data("kendoComboBox").value() != null) {
                    $.ajax({
                        datatype: 'json',
                        url: '/RegistrarIDE/GetHabilitacionIDE',
                        type: 'POST',
                        contentType: "application/json",
                        data: JSON.stringify({
                            In_Lista_Verificacion: $.trim($("#ID_LISTA_VERIFICACION_DSA").data("kendoComboBox").value()),
                            In_Tipo_Inspeccion: $.trim($("#ID_TIPO_INSPECCION").data("kendoComboBox").value()),
                            In_Giro: $.trim($("#ID_GIRO").data("kendoComboBox").value())
                        }),
                        beforeSend: function () {
                            bloquoteObject();
                        },
                        success: function (data) {

                            if (!data.rpta) {
                                errorAddModelo("divErrorUsuario", "ulListaErrorUsuario", data.errores);
                            } else {

                                var l_T_GENM_HABILITACION = data.data;

                                var lObjetoHabilita = [];
                                var multiselectHabilita = $("#ID_HABILITACION").data("kendoComboBox");
                                multiselectHabilita.setDataSource(lObjetoHabilita);
                                multiselectHabilita.value([]);

                                var lObjeto = [];
                                lObjeto.push({
                                    value: "",
                                    text: ""
                                });
                                $.each(l_T_GENM_HABILITACION, function (index, value) {
                                    var Objeto = {
                                        value: value.ID_HABILITACION,
                                        text: value.DESCRIPCION
                                    }
                                    lObjeto.push(Objeto);
                                });
                                var multiselect = $("#ID_HABILITACION").data("kendoComboBox");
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
                    var lObjetoHabilita = [];
                    var multiselectHabilita = $("#ID_HABILITACION").data("kendoComboBox");
                    multiselectHabilita.setDataSource(lObjetoHabilita);
                    multiselectHabilita.value([]);
                }
            }
        }
    });

    $("#ID_HABILITACION").kendoComboBox({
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

    $("#ID_CARGO").kendoComboBox({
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

    $("#ID_CARGO_IDE").kendoComboBox({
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


    cargarUsuario();

    $("#btnNewUser").bind("click", function () {
        GuardarUser();
    });

    $("#btnModifyUser").bind("click", function () {
        GuardarUser();
    });

    $("#btnCancelUser").bind("click", function () {
        $(".valError").removeClass("valError");
        ResetForm();
    });

    $("#btnChangePass").click(function () {
        $("#PASSWORD").toggleEnable();
        $("#PASSWORD").focus();
        $("#FLG_CLAVE").val(1);
    });

    $("#gridUsuarios").on("click", ".k-grid-EditarUsuario", function (e) {
        e.preventDefault();


        var grid = $("#gridUsuarios").data("kendoGrid");
        var dataItem = grid.dataItem($(this).closest("tr"));
        
        $(".valError").removeClass("valError");
        $("#divErrorUsuario").hide();

        $.ajax({
            datatype: 'json',
            contentType: "application/json",
            url: '/RegistrarIDE/EditarUsuario',
            type: 'POST',
            data: JSON.stringify({ Index: dataItem.XID_INS_EMPRESA_IDE }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {

                if (!data.rpta) {
                    errorAddModelo("divErrorUsuario", "ulListaErrorUsuario", data.errores);
                } else {

                    var obj = data.l_CargarUsuarioIde

                    var Id_Cargo_Ide = obj[0].ID_CARGO_IDE == 0 ? "" : obj[0].ID_CARGO_IDE;

                    console.log(obj);

                    actualizarAcceso();

                    $("#XID_INS_EMPRESA_IDE").val(obj[0].XID_INS_EMPRESA_IDE);
                    

                    $("#XPERSONA_JURIDICA").data("kendoComboBox").value(obj[0].XID_PERSONA_JURIDICA);
                    $("#LOGIN").val(obj[0].LOGIN);
                    $("#ID_CARGO").data("kendoComboBox").value(obj[0].ID_CARGO);
                    $("#ID_CARGO_IDE").data("kendoComboBox").value(Id_Cargo_Ide);

                    $("#btnCancelChanges").show();
                    $("#btnSaveChanges").hide();
                                        
                    $("#btnChangePass").show();
                    $("#PASSWORD").toggleDisable();

                    $("#FECHA_CADUCIDAD").data("kendoDatePicker").value(obj[0].FECHA_CADUCIDAD);
                    $("#NRO_CORRELATIVO").val(obj[0].NRO_CORRELATIVO);

                    $("#archivosSubidos ul").empty();                    
                    if (obj[0].NOMBRE_ARCHIVO.trim() === "") {                        
                        $("#archivosSubidos ul").append('<li>No se ha adjuntado ningún archivo.</li>');
                    } else {
                        var archivos = obj[0].NOMBRE_ARCHIVO.split(',');
                        archivos.forEach(function (archivo) {
                            var partes = archivo.split('^');
                            var id = partes[0];
                            var nombreArchivo = partes[1];
                            $("#archivosSubidos ul").append('<li>' +
                                '<a href="javascript:void(0)" onclick="descargarArchivo(' + id + ')"><i class="fa fa-download"></i>' + nombreArchivo + '</a>' +
                                '<a href="javascript:void(0)" onclick="eliminarArchivo(' + id + ')"><i class="fa fa-trash icono-eliminar"></i></a>' +
                                '</li>');
                        });
                    }

                    $("#archivosSubidos").show();

                    var permisos = obj[0].PERMISOS_IDE.split(',');
                    

                    $('.checkbox input[type="checkbox"]').each(function (index, checkbox) {
                        var descripcionCheckbox = $(this).parent().text().trim();
                        

                        var valorCheckbox = $(checkbox).val();
                        var valorCheckbox01 = valorCheckbox.split('|')[0];
                        var valorCheckbox02 = valorCheckbox.split('|')[1];

                        console.log(valorCheckbox);
                        console.log(valorCheckbox01);
                        console.log(valorCheckbox02);
                        var tienePermiso = permisos.some(function (permiso) {
                            return permiso.indexOf(descripcionCheckbox) !== -1;
                        });

                        console.log(tienePermiso);
                        
                        if (tienePermiso) {
                            
                            var partes = permisos[index].split('|')[0];
                            console.log(partes);
                            
                            if (partes != valorCheckbox01) {
                                $(checkbox).val(partes + '|' + valorCheckbox02);
                                $(checkbox).prop('checked', true);

                            } 
                            
                        }
                    });
                    
                    
                }

                desbloqObject();

            }
        }).fail(function (jqxhr, textStatus, error) {
            var err = textStatus + ', ' + error;
            console.log("Request Failed: " + err);
            desbloqObject();
        });
        
    });
    
    $("#gridUsuarios").on("click", ".k-grid-EliminarUsuario", function (e) {
        e.preventDefault();


        var grid = $("#gridUsuarios").data("kendoGrid");
        var dataItem = grid.dataItem($(this).closest("tr"));

        $(".valError").removeClass("valError");
        $("#divErrorUsuario").hide();

        bootbox.confirm("¿Desea enviar el usuario a histórico?", function (res) {
            if (res) {

                $.ajax({
                    datatype: 'json',
                    contentType: "application/json",
                    url: '/RegistrarIDE/SaveBajaUsuario',
                    type: 'POST',
                    data: JSON.stringify({ Index: dataItem.XID_INS_EMPRESA_IDE, In_Tipo: false }),
                    beforeSend: function () {
                        bloquoteObject();
                    },
                    success: function (data) {

                        if (!data.rpta) {
                            errorAddModelo("divErrorUsuario", "ulListaErrorUsuario", data.errores);
                        } else {
                            cargarUsuario();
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

    $("#gridUsuarios").on("click", ".k-grid-HabilitarUsuario", function (e) {
        e.preventDefault();


        var grid = $("#gridUsuarios").data("kendoGrid");
        var dataItem = grid.dataItem($(this).closest("tr"));

        $(".valError").removeClass("valError");
        $("#divErrorUsuario").hide();

        bootbox.confirm("¿Desea habilitar el usuario?", function (res) {
            if (res) {

                $.ajax({
                    datatype: 'json',
                    contentType: "application/json",
                    url: '/RegistrarIDE/SaveBajaUsuario',
                    type: 'POST',
                    data: JSON.stringify({ Index: dataItem.XID_INS_EMPRESA_IDE, In_Tipo: true }),
                    beforeSend: function () {
                        bloquoteObject();
                    },
                    success: function (data) {

                        if (!data.rpta) {
                            errorAddModelo("divErrorUsuario", "ulListaErrorUsuario", data.errores);
                        } else {
                            cargarUsuario();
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

function GuardarUser() {

    if (validaUser()) {

        var formData = new FormData();

        var T_GENM_USUARIO = {
            XPERSONA_JURIDICA: $("#XPERSONA_JURIDICA").val(),
            LOGIN: $("#LOGIN").val(),
            PASSWORD: $("#PASSWORD").val(),
            XCARGO: $("#ID_CARGO").val(),
            XID_PERSONA_NATURAL: $("#XID_PERSONA_NATURAL").val(),
            ClaveTexto: $("#FLG_CLAVE").val(),
            FECHA_CADUCIDAD: $("#FECHA_CADUCIDAD").val(),
            ID_CARGO_IDE: $("#ID_CARGO_IDE").val(),
        }
        console.log(T_GENM_USUARIO);

        var T_GEND_INSP_EMPRESA_IDE = {
            XID_INS_EMPRESA_IDE: $("#XID_INS_EMPRESA_IDE").val(),
            XID_BANDEJA_IDE: $("#XID_BANDEJA_IDE").val()            
        }
        console.log(T_GEND_INSP_EMPRESA_IDE);

        var o_T_GENM_USUARIO = JSON.stringify(T_GENM_USUARIO);
        var o_T_GEND_INSP_EMPRESA_IDE = JSON.stringify(T_GEND_INSP_EMPRESA_IDE);

        formData.append("o_Usuario", o_T_GENM_USUARIO);
        formData.append("o_Empresa", o_T_GEND_INSP_EMPRESA_IDE);

        var totalArchivo = document.getElementById("file_solicitud").files.length;
        for (var i = 0; i < totalArchivo; i++) {
            var file = document.getElementById("file_solicitud").files[i];
            formData.append("Documento", file);
        }

        var l_Acceso = [];
        $('input[name*="checkboxList"]').each(function () {
            if ($(this).is(':checked')) {

                var idx = $(this).val();
                var array_inspeccion = idx.split('|');
                var T_GEND_PERMISO_LISTA_IDE = {    
                    ID_PERMISO_LISTA_IDE: array_inspeccion[0],
                    ID_ACCESO_LISTA_IDE: array_inspeccion[1]                  
                }
                l_Acceso.push(T_GEND_PERMISO_LISTA_IDE);
            }
        });
        
        var lAcceso = JSON.stringify(l_Acceso);
        formData.append("lis_Acceso", lAcceso);

        


        $.ajax({
            datatype: 'json',
            contentType: "application/json",
            url: '/RegistrarIDE/SaveUsuario',
            type: 'POST',
            contentType: false,
            processData: false,
            data: formData,
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {


                if (!data.rpta) {
                    errorAddModelo("divErrorUsuario", "ulListaErrorUsuario", data.errores);
                } else {
                   
                    ResetForm();
                    $("#divErrorUsuario").hide();
                    cargarUsuario();
                }

                desbloqObject();

            }
        }).fail(function (jqxhr, textStatus, error) {
            var err = textStatus + ', ' + error;
            console.log("Request Failed: " + err);

            desbloqObject();
        });

    }

}

function validaUser() {
    var objData = [];
    var flg = true;
    $(".valError").removeClass("valError");
    var Id = $("#XID_INS_EMPRESA_IDE").val();

    

    if ($("#XPERSONA_JURIDICA").data("kendoComboBox").value() == null || $("#XPERSONA_JURIDICA").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="XPERSONA_JURIDICA_listbox"]').parents("span").addClass("valError");
        objData.push({ "XPERSONA_JURIDICA": [{ ErrorMessage: "Debe seleccionar la empresa" }] })
    }

    if ($("#LOGIN").val().trim() == "") {
        flg = false;
        objData.push({ "LOGIN": [{ ErrorMessage: "Debe ingresar el login" }] })
    }

    
    if ((Id == "" && $("#FLG_CLAVE").val().trim() == 0) || (Id != "" && $("#FLG_CLAVE").val().trim() == 1)) {
        if ($("#PASSWORD").val().trim() == "") {
            flg = false;
            objData.push({ "PASSWORD": [{ ErrorMessage: "Debe ingresar la clave" }] })
        }
    }

    if ($("#ID_CARGO").data("kendoComboBox").value() == null || $("#ID_CARGO").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="ID_CARGO_listbox"]').parents("span").addClass("valError");
        objData.push({ "ID_CARGO": [{ ErrorMessage: "Debe seleccionar el cargo" }] })
    }

    if ($("#ID_CARGO_IDE").data("kendoComboBox").value() == null || $("#ID_CARGO_IDE").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="ID_CARGO_IDE_listbox"]').parents("span").addClass("valError");
        objData.push({ "ID_CARGO_IDE": [{ ErrorMessage: "Debe seleccionar el tipo de IDE " }] })
    }

    if ($("#FECHA_CADUCIDAD").data("kendoDatePicker").value() == null) {
        flg = false;
        $("#FECHA_CADUCIDAD").parents("span").addClass("valError");
        objData.push({ "FECHA_CADUCIDAD": [{ ErrorMessage: "Debe ingresar una fecha de vencimiento válida" }] })
    }
    

    if (flg) {
        $("#divErrorUsuario").hide();

    }
    else {
        $("#divErrorUsuario").html('<strong>No se puede grabar</strong><ul id="ulListaErrorUsuario"></ul>');
        errorAddJS("divErrorUsuario", "ulListaErrorUsuario", objData)
    }

    return flg;
}

function cargarUsuario() {

    $("#gridUsuarios").html('');


    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                type: "POST",
                url: "/RegistrarIDE/ListarUsuarioIDE",
                contentType: "application/json",
                dataType: 'json'
            },
            parameterMap: function (options, operation) {
                return JSON.stringify({
                    Id_Persona_Natural: $('#XID_PERSONA_NATURAL').val(),                    
                    page: options.page,
                    pageSize: options.pageSize
                });
            }
        },
        schema: {
            data: "l_T_GEND_INSP_EMPRESA_IDE",
            total: "pageSize",
            type: 'json',
            model: {
                fields: {
                    XID_INS_EMPRESA_IDE: { type: "string" },
                    XID_USUARIO: { type: "string" },
                    LOGIN: { type: "string" },
                    RAZON_SOCIAL: { type: "string" },
                    FLG_ESTADO: { type: "boolean" }
                }
            }
        },
        pageSize: 10,
        serverPaging: true,
        serverFiltering: true,
        serverSorting: true
    });

    var grid = $("#gridUsuarios").kendoGrid({

        dataSource: dataSource,
        scrollable: true,
        pageable: true,
        selectable: "simple",
        //height: 400,
        columns: [
            {
                field: "XID_INS_EMPRESA_IDE",
                title: "XID_INS_EMPRESA_IDE",
                hidden: true
            }, {
                field: "XID_USUARIO",
                title: "XID_USUARIO",
                hidden: true
            }, {
                field: "LOGIN",
                title: "<div align='center'>LOGIN</div>",
                width: 120
            }, {
                field: "RAZON_SOCIAL",
                title: "<div align='center'>EMPRESA</div>",
                width: 180
            }, {
                field: "FLG_ESTADO",
                title: "ESTADO",
                template: "# if (FLG_ESTADO == true) {# <span class='badge badge-success'>Activo</span> # } else {# <span class='badge badge-light'>Inactivo</span> #} #",
                width: 60
            }, {
                title: "<div align=center>ACCIONES</div>",
                //template: " <div align=center> " +
                //            "<a class='btn btn-default btn-xs k-grid-EditarUsuario' data-toggle='tooltip' data-placement='bottom' title='Editar Curso'><span class='fa fa-pencil'></span></a>" + "&nbsp;" +
                //            "<a class='btn btn-danger btn-xs k-grid-EliminarUsuario' data-toggle='tooltip' data-placement='bottom' title='Enviar a Historico'><span class='glyphicon glyphicon-sort-by-attributes'></span></a>" +
                //            "</div>",
                template: " # if (FLG_ESTADO == true) { #  <div align=center> " +                                               
                            "<a class='btn btn-default btn-xs k-grid-EditarUsuario' data-toggle='tooltip' data-placement='bottom' title='Editar Usuario'><span class='fa fa-pencil'></span></a>" + "&nbsp;" +                            
                            "<a class='btn btn-danger btn-xs k-grid-EliminarUsuario' data-toggle='tooltip' data-placement='bottom' title='Enviar a Historico'><span class='fa fa-arrow-circle-down'></span></a>" +
                            "</div> # } else { #<div align=center> " +
                            "<a class='btn btn-success btn-xs k-grid-HabilitarUsuario' data-toggle='tooltip' data-placement='bottom' title='Habilitar Usuario'><span class='fa fa-arrow-circle-up'></span></a>" + "&nbsp;" +
                            "</div> # } # ",
                width: 80
            }]
    }).data("kendoGrid");

}

function ResetForm() {
    $("#XID_INS_EMPRESA_IDE").val("");
    $("#XPERSONA_JURIDICA").data("kendoComboBox").value("");
    $("#ID_CARGO").data("kendoComboBox").value("");
    $("#ID_CARGO_IDE").data("kendoComboBox").value("");
    $("#LOGIN").val("");
    $("#PASSWORD").val("");

    $("#btnCancelChanges").hide();
    $("#btnSaveChanges").show();

    $("#btnChangePass").hide();
    $("#PASSWORD").toggleEnable();
    $("#FLG_CLAVE").val(0);

    $("#XID_INS_EMPRESA_IDE").val(0);

    $('#file_solicitud').fileinput('clear');
    $("#FECHA_CADUCIDAD").data("kendoDatePicker").value("");
    $("#archivosSubidos").hide();

    actualizarAcceso();
    
}

function actualizarAcceso() {

    $('.checkbox input[type="checkbox"]').each(function (index, checkbox) {
        
        var valorCheckbox = $(checkbox).val();
        var valorCheckbox02 = valorCheckbox.split('|')[1];

        $(checkbox).val('0|' + valorCheckbox02);
        $(checkbox).prop('checked', false);
        

    });

}

function descargarArchivo(idArchivo) {
    
    var strRuta = "/RegistrarIDE/DownloadPDF?"
    strRuta += "Id_Archivo=" + idArchivo;

    window.open(strRuta);
}

function eliminarArchivo(idArchivo) {
    console.log(idArchivo);

    $.ajax({
        datatype: 'json',
        url: '/RegistrarIDE/EliminarFila',
        type: 'POST',
        contentType: "application/json",
        data: JSON.stringify({
            Id_Archivo: idArchivo
        }),
        beforeSend: function () {
            bloquoteObject();
        },
        success: function (data) {

            if (!data.rpta) {
                errorAddModelo("divErrorUsuario", "ulListaErrorUsuario", data.errores);
            } else {

                $("#archivosSubidos ul li").each(function () {
                    var nombreArchivo = $(this).find('a').text();
                    if (nombreArchivo.indexOf(idArchivo) !== -1) {
                        $(this).remove();
                    }
                });

            }
            desbloqObject();
        }
    }).fail(function (jqxhr, textStatus, error) {
        var err = textStatus + ', ' + error;
        desbloqObject();
    });


}