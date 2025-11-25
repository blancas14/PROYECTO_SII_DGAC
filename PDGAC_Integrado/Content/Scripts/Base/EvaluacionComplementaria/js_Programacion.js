$(document).ready(function () {
    //var today = new Date();

    //$("#FECHA_PROGRAMACION").css("width", "100%").kendoDatePicker({
    //    max: new Date(today.setDate(today.getDate()))
    //});

    $("#FECHA_PROGRAMACION").css("width", "100%").kendoDatePicker();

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

    $("#ID_INSPECTOR").kendoComboBox({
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

    //$("#ID_MES").kendoComboBox({
    //    placeholder: "[SELECCIONE]",
    //    dataTextField: "text",
    //    dataValueField: "value",
    //    filter: "contains",
    //    change: function () {
    //        var cmb = this;
    //        // selectedIndex of -1 indicates custom value
    //        if (cmb.selectedIndex < 0) {
    //            cmb.value('');
    //        }
    //    }
    //});

    $("#XID_TIPO_LICENCIA").kendoComboBox({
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

            LimpiarPersonalAeronautico();
            $("#NRO_LICENCIA").val('');

        }
    });

    $("#XID_TIPO_DOCUMENTO").kendoComboBox({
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

            LimpiarRepresentante();
            $("#NUMERO_DOCUMENTO").val('');
            $("#NOMBRES_EVAL").toggleDisable();
            $("#APELLIDO_PATERNO_EVAL").toggleDisable();
            $("#APELLIDO_MATERNO_EVAL").toggleDisable();
        }
    });

    $("#ID_TIPO_CHEQUEO").kendoComboBox({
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
                LimpiarRepresentante();
                LimpiarPersonalAeronautico();
                $("#NUMERO_DOCUMENTO").val('');
                if ($("#ID_TIPO_CHEQUEO").data("kendoComboBox").value() == 1) {
                    $("#DivPersona").show();
                    $("#DivTripulante").hide();
                } else {
                    $("#DivTripulante").show();
                    $("#DivPersona").hide();
                }
            }
        }
    });

    if ($("#XID_PROGRAMACION_IDE").val().trim() != "") {

        if ($("#ID_TIPO_CHEQUEO").data("kendoComboBox").value() == 1) {
            $("#DivPersona").show();
            $("#DivTripulante").hide();
        } else {
            $("#DivTripulante").show();
            $("#DivPersona").hide();
        }

    }

    $("#btnSaveProgramacion").bind("click", function () {
        if (validaProgramacion()) {
            if ($("#ID_TIPO_CHEQUEO").data("kendoComboBox").value() == 1) {
                if (ValidaInfoRepresentante()) {
                    GuardarProgramacion();
                }
            } else {
                if (ValidaInfoPersonal()) {
                    GuardarProgramacion();
                }
            }
            
        }        
    });

    $("#btnSearchPersonal").click(function () {
        _GetInfoPersonal();
    });

    $('#NRO_LICENCIA').keypress(function (e) {
        if (e.keyCode == 13) {
            _GetInfoPersonal();
        }
    });

    //Representante
    $("#btnSearchRepresentante").click(function () {
        _GetInfoRepresentante();
    });

    $('#NUMERO_DOCUMENTO').keypress(function (e) {
        if (e.keyCode == 13) {
            _GetInfoRepresentante();
        }
    });

    //$("#btnModifyProgramacion").bind("click", function () {
    //    GuardarProgramacion();
    //});

    //$("#btnCancelProgramacion").bind("click", function () {
    //    $(".valError").removeClass("valError");
    //    ResetProgramacion();
    //});

    $("#gridProgramacion").on("click", ".k-grid-EditarPrograma", function (e) {
        e.preventDefault();


        var grid = $("#gridProgramacion").data("kendoGrid");
        var dataItem = grid.dataItem($(this).closest("tr"));

        $(".valError").removeClass("valError");
        $("#divErrorProgramar").hide();

        $.ajax({
            datatype: 'json',
            contentType: "application/json",
            url: '/RegistrarIDE/EditarPrograma',
            type: 'POST',
            data: JSON.stringify({ Index: dataItem.XID_PROGRAMACION_IDE }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {

                if (!data.rpta) {
                    errorAddModelo("divErrorProgramar", "ulListaErrorProgramar", data.errores);
                } else {

                    var obj = data.l_CargarProgramacionIde
                    console.log(obj);

                    $("#XID_PROGRAMACION_IDE").val(obj.XID_PROGRAMACION_IDE);
                    $("#ID_PERSONA_JURIDICA").data("kendoComboBox").value(obj.ID_PERSONA_JURIDICA);
                    $("#ID_LISTA_VERIFICACION_DSA").data("kendoComboBox").value(obj.ID_LISTA_VERIFICACION_DSA);
                    $("#ID_TIPO_INSPECCION").data("kendoComboBox").value(obj.ID_TIPO_INSPECCION);
                    $("#ID_TIPO_INSPECCION").data("kendoComboBox").text(obj.DESC_TIPO_INSPECCION);
                    $("#ID_GIRO").data("kendoComboBox").value(obj.ID_GIRO);
                    $("#ID_GIRO").data("kendoComboBox").text(obj.DESC_GIRO);
                    $("#ID_HABILITACION").data("kendoComboBox").value(obj.ID_HABILITACION);
                    $("#ID_HABILITACION").data("kendoComboBox").text(obj.DESC_HABILITACION);
                    $("#ID_MES").data("kendoComboBox").value(obj.ID_MES);
                    $("#ID_INSPECTOR").data("kendoComboBox").value(obj.ID_INSPECTOR);

                    $("#btnCancelChanges").show();
                    $("#btnSaveChanges").hide();

                    $("#btnChangePass").show();
                    $("#PASSWORD").toggleDisable();
                }

                desbloqObject();

            }
        }).fail(function (jqxhr, textStatus, error) {
            var err = textStatus + ', ' + error;
            console.log("Request Failed: " + err);
            desbloqObject();
        });

    });

    $("#gridProgramacion").on("click", ".k-grid-BajaPrograma", function (e) {
        e.preventDefault();


        var grid = $("#gridProgramacion").data("kendoGrid");
        var dataItem = grid.dataItem($(this).closest("tr"));

        $(".valError").removeClass("valError");
        $("#divErrorProgramar").hide();

        bootbox.confirm("¿Desea anular la inspección?", function (res) {
            if (res) {

                $.ajax({
                    datatype: 'json',
                    contentType: "application/json",
                    url: '/RegistrarIDE/SaveEstadoProgramacion',
                    type: 'POST',
                    data: JSON.stringify({ Index: dataItem.XID_PROGRAMACION_IDE, In_Tipo: false }),
                    beforeSend: function () {
                        bloquoteObject();
                    },
                    success: function (data) {

                        if (!data.rpta) {
                            errorAddModelo("divErrorProgramar", "ulListaErrorProgramar", data.errores);
                        } else {
                            cargarProgramacion();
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

    $("#gridProgramacion").on("click", ".k-grid-HabilitarPrograma", function (e) {
        e.preventDefault();


        var grid = $("#gridProgramacion").data("kendoGrid");
        var dataItem = grid.dataItem($(this).closest("tr"));

        $(".valError").removeClass("valError");
        $("#divErrorProgramar").hide();

        bootbox.confirm("¿Desea habilitar la inspección?", function (res) {
            if (res) {

                $.ajax({
                    datatype: 'json',
                    contentType: "application/json",
                    url: '/RegistrarIDE/SaveEstadoProgramacion',
                    type: 'POST',
                    data: JSON.stringify({ Index: dataItem.XID_PROGRAMACION_IDE, In_Tipo: true }),
                    beforeSend: function () {
                        bloquoteObject();
                    },
                    success: function (data) {

                        if (!data.rpta) {
                            errorAddModelo("divErrorProgramar", "ulListaErrorProgramar", data.errores);
                        } else {
                            cargarProgramacion();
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

function GuardarProgramacion() {

    //if (validaProgramacion()) {
        var Nombre;
        var ApellidoPaterno;
        var ApellidoMaterno;

        var T_GENM_PROGRAMACION_IDE = {
            XID_PROGRAMACION_IDE: $("#XID_PROGRAMACION_IDE").val(),
            ID_PERSONA_JURIDICA: $("#ID_PERSONA_JURIDICA").val(),
            ID_LISTA_VERIFICACION_DSA: $("#ID_LISTA_VERIFICACION_DSA").val(),
            ID_TIPO_INSPECCION: $("#ID_TIPO_INSPECCION").val(),
            ID_GIRO: $("#ID_GIRO").val(),
            ID_HABILITACION: $("#ID_HABILITACION").val(),
            ID_MES: $("#ID_MES").val(),
            ID_PERSONA_NATURAL: $("#ID_PERSONA_NATURAL").val(),
            ID_INSPECTOR: $("#ID_INSPECTOR").val(),
            ID_TIPO_CHEQUEO: $("#ID_TIPO_CHEQUEO").val(),
            FECHA_PROGRAMACION: $("#FECHA_PROGRAMACION").data("kendoDatePicker").value()
        }
        
        if ($("#ID_TIPO_CHEQUEO").data("kendoComboBox").value() == 1) {
            Nombre = $("#NOMBRES_PERSONA").val();
            ApellidoPaterno = $("#APELLIDO_PATERNO_PERSONA").val();
            ApellidoMaterno = $("#APELLIDO_MATERNO_PERSONA").val();
        } else {
            Nombre = $("#NOMBRES_EVAL").val();
            ApellidoPaterno = $("#APELLIDO_PATERNO_EVAL").val();
            ApellidoMaterno = $("#APELLIDO_MATERNO_EVAL").val();
        }
        
        var T_GENM_EVALUADOR_LICENCIA = {
            XID_PROGRAMACION_IDE: $("#XID_PROGRAMACION_IDE").val(),
            XID_EVALUADOR_LICENCIA: $("#XID_EVALUADOR_LICENCIA").val(),
            XID_PERSONAL_AERONAUTICO: $("#XID_PERSONAL_AERONAUTICO").val(),
            XID_LICENCIA: $("#XID_LICENCIA").val(),
            NOMBRES_EVAL: Nombre,
            APELLIDO_PATERNO_EVAL: ApellidoPaterno,
            APELLIDO_MATERNO_EVAL: ApellidoMaterno,
            XID_NACIONALIDAD: $("#XID_NACIONALIDAD").val(),
            DESC_NACIONALIDAD: $("#DESC_NACIONALIDAD").val(),
            XID_TIPO_FUNCION: $("#XID_TIPO_FUNCION").val(),
            DESC_TIPO_FUNCION: $("#DESC_TIPO_FUNCION").val(),
            XID_TIPO_LICENCIA: $("#XID_TIPO_LICENCIA").val(),
            DESC_TIPO_LICENCIA: $("#DESC_TIPO_LICENCIA").val(),
            NRO_LICENCIA: $("#NRO_LICENCIA").val(),
            XFECHA_APTO_MEDICO: $("#XFECHA_APTO_MEDICO").val(),
            FLG_VENCIDO_TRIPULANTE: $("#FLG_VENCIDO_TRIPULANTE").val(),
            XID_TIPO_DOCUMENTO: $("#XID_TIPO_DOCUMENTO").val(),
            NUMERO_DOCUMENTO: $("#NUMERO_DOCUMENTO").val()
        }

        $.ajax({
            datatype: 'json',
            contentType: "application/json",
            url: '/RegistrarIDE/SaveProgramacionIDE',
            type: 'POST',
            data: JSON.stringify({ objProgramacion: T_GENM_PROGRAMACION_IDE, objTripulante: T_GENM_EVALUADOR_LICENCIA }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {


                if (!data.rpta) {
                    errorAddModelo("divErrorProgramar", "ulListaErrorProgramar", data.errores);
                } else {
                    $(".contenedor").modal('hide');
                    ajaxGrid.Refresh();
                }

                desbloqObject();

            }
        }).fail(function (jqxhr, textStatus, error) {
            var err = textStatus + ', ' + error;
            console.log("Request Failed: " + err);

            desbloqObject();
        });

    //}

}

function validaProgramacion() {
    var objData = [];
    var flg = true;
    $(".valError").removeClass("valError");

    if ($("#ID_LISTA_VERIFICACION_DSA").data("kendoComboBox").value() == null || $("#ID_LISTA_VERIFICACION_DSA").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="ID_LISTA_VERIFICACION_DSA_listbox"]').parents("span").addClass("valError");
        objData.push({ "ID_LISTA_VERIFICACION_DSA": [{ ErrorMessage: "Debe seleccionar la lista de verificacion" }] })
    }

    if ($("#ID_TIPO_INSPECCION").data("kendoComboBox").value() == null || $("#ID_TIPO_INSPECCION").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="ID_TIPO_INSPECCION_listbox"]').parents("span").addClass("valError");
        objData.push({ "ID_TIPO_INSPECCION": [{ ErrorMessage: "Debe seleccionar el tipo de inspeccion" }] })
    }

    if ($("#ID_GIRO").data("kendoComboBox").value() == null || $("#ID_GIRO").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="ID_GIRO_listbox"]').parents("span").addClass("valError");
        objData.push({ "ID_GIRO": [{ ErrorMessage: "Debe seleccionar el giro" }] })
    }

    if ($("#ID_HABILITACION").data("kendoComboBox").value() == null || $("#ID_HABILITACION").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="ID_HABILITACION_listbox"]').parents("span").addClass("valError");
        objData.push({ "ID_HABILITACION": [{ ErrorMessage: "Debe seleccionar la habilitacion" }] })
    }

    if ($("#FECHA_PROGRAMACION").data("kendoDatePicker").value() == null) {
        flg = false;
        $("#FECHA_PROGRAMACION").parents("span").addClass("valError");
        objData.push({ "FECHA_PROGRAMACION": [{ ErrorMessage: "Debe ingresar una fecha valida" }] })
    }

    if ($("#ID_INSPECTOR").data("kendoComboBox").value() == null || $("#ID_INSPECTOR").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="ID_INSPECTOR_listbox"]').parents("span").addClass("valError");
        objData.push({ "ID_INSPECTOR": [{ ErrorMessage: "Debe seleccionar el inspector encargado" }] })
    }

    if ($("#ID_TIPO_CHEQUEO").data("kendoComboBox").value() == null || $("#ID_TIPO_CHEQUEO").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="ID_TIPO_CHEQUEO_listbox"]').parents("span").addClass("valError");
        objData.push({ "ID_TIPO_CHEQUEO": [{ ErrorMessage: "Debe seleccionar el tipo de chequeo" }] })
    }

    if (flg) {
        $("#divErrorProgramar").hide();
    }
    else {
        $("#divErrorProgramar").html('<strong>No se puede grabar</strong><ul id="ulListaErrorProgramar"></ul>');
        errorAddJS("divErrorProgramar", "ulListaErrorProgramar", objData)
    }

    return flg;
}

function _GetInfoPersonal() {
    if (ValidaInfoPersonal()) {
        LimpiarPersonalAeronautico();
        $.ajax({
            dataType: "json",
            url: "/EvaluacionComplementaria/GetDatosPersonal",
            data: {
                XID_TIPO_LICENCIA: $("#XID_TIPO_LICENCIA").val(),
                NUMERO_LICENCIA: $("#NRO_LICENCIA").val()
            },
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {

                $('#o_T_GENM_EVALUADOR_LICENCIA_FLG_RESULT').val(data.dato.FLAG_RESULT);
                if (!data.dato.FLAG_ACCESO) {                    
                    errorAddMessage("divErrorDatosTripulante", "ulListaErrorDatosTripulante", data.dato.MESSAGE);
                }
                else {
                    if (!data.dato.FLAG_RESULT) {

                        $("#XID_PERSONAL_AERONAUTICO").val(data.dato.XID_PERSONAL_AERONAUTICO);
                        $("#XID_LICENCIA").val(data.dato.o_Genm_Licencia.XID_LICENCIA);
                        $('#NOMBRES_EVAL').val(data.dato.NOMBRES);
                        $('#APELLIDO_PATERNO_EVAL').val(data.dato.APELLIDO_PATERNO);
                        $('#APELLIDO_MATERNO_EVAL').val(data.dato.APELLIDO_MATERNO);
                        $("#XID_NACIONALIDAD").val(data.dato.XID_NACIONALIDAD);
                        $("#DESC_NACIONALIDAD").val(data.dato.DESC_NACIONALIDAD);
                        $("#XID_TIPO_FUNCION").val(data.dato.o_Genm_Licencia.XID_TIPO_FUNCION);
                        $('#DESC_TIPO_FUNCION').val(data.dato.o_Genm_Licencia.DESC_TIPO_FUNCION);
                        $('#XFECHA_APTO_MEDICO').val(data.dato.XFECHA_APTO_MEDICO);                        
                        $('#FLG_VENCIDO_TRIPULANTE').val('0');
                        $('#DESC_TIPO_LICENCIA').val(data.dato.o_Genm_Licencia.DESCRIPCION_ESPANOL);
                        errorAddMessage("divErrorDatosTripulante", "ulListaErrorDatosTripulante", data.dato.MESSAGE);
                    }
                    else {
                        $("#XID_PERSONAL_AERONAUTICO").val(data.dato.XID_PERSONAL_AERONAUTICO);
                        $("#XID_LICENCIA").val(data.dato.o_Genm_Licencia.XID_LICENCIA);
                        $('#NOMBRES_EVAL').val(data.dato.NOMBRES);
                        $('#APELLIDO_PATERNO_EVAL').val(data.dato.APELLIDO_PATERNO);
                        $('#APELLIDO_MATERNO_EVAL').val(data.dato.APELLIDO_MATERNO);
                        $("#XID_NACIONALIDAD").val(data.dato.XID_NACIONALIDAD);
                        $("#DESC_NACIONALIDAD").val(data.dato.DESC_NACIONALIDAD);
                        $("#XID_TIPO_FUNCION").val(data.dato.o_Genm_Licencia.XID_TIPO_FUNCION);
                        $('#DESC_TIPO_FUNCION').val(data.dato.o_Genm_Licencia.DESC_TIPO_FUNCION);
                        $('#XFECHA_APTO_MEDICO').val(data.dato.XFECHA_APTO_MEDICO);
                        $('#FLG_VENCIDO_TRIPULANTE').val('1');
                        $('#DESC_TIPO_LICENCIA').val(data.dato.o_Genm_Licencia.DESCRIPCION_ESPANOL);
                    }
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

function LimpiarPersonalAeronautico() {
    $("#XID_PERSONAL_AERONAUTICO").val('');
    $("#XID_LICENCIA").val('');


    $("#NOMBRES_EVAL").val('');
    $("#APELLIDO_PATERNO_EVAL").val('');
    $("#APELLIDO_MATERNO_EVAL").val('');
    $("#XID_NACIONALIDAD").val('');
    $("#DESC_NACIONALIDAD").val('');
    $("#XID_TIPO_FUNCION").val('');
    $("#DESC_TIPO_FUNCION").val('');
    $("#o_T_GENM_EVALUADOR_LICENCIA_FLG_RESULT").val('');
    $("#XFECHA_APTO_MEDICO").val('');
    $("#FLG_VENCIDO_TRIPULANTE").val('');
    $("#DESC_TIPO_LICENCIA").val('');
}

function ValidaInfoPersonal() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;


    if ($("#XID_TIPO_LICENCIA").data("kendoComboBox").value() == null || $("#XID_TIPO_LICENCIA").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="XID_TIPO_LICENCIA_listbox"]').parents("span").addClass("valError");
        objData.push({ "XID_TIPO_LICENCIA": [{ ErrorMessage: "Debe seleccionar un tipo de licencia" }] })
    }
    if ($("#NRO_LICENCIA").val().trim() == "") {
        flg = false;
        objData.push({ "NRO_LICENCIA": [{ ErrorMessage: "Debe ingresar el número de licencia" }] })
    }

    if (flg) {
        $("#divErrorDatosTripulante").hide();
    }
    else {
        $("#divErrorDatosTripulante").html('<strong>No se puede grabar</strong><ul id="ulListaErrorDatosTripulante"></ul>');
        errorAddJS("divErrorDatosTripulante", "ulListaErrorDatosTripulante", objData)
    }

    return flg;
}

function LimpiarRepresentante() {

    $("#NOMBRES_PERSONA").val('');
    $("#APELLIDO_PATERNO_PERSONA").val('');
    $("#APELLIDO_MATERNO_PERSONA").val('');

}

function _GetInfoRepresentante() {
    if (ValidaInfoRepresentante()) {
        LimpiarRepresentante();
        $.ajax({
            dataType: "json",
            url: "/EvaluacionComplementaria/GetDatosRepresentante",
            data: {
                XID_TIPO_DOCUMENTO: $("#XID_TIPO_DOCUMENTO").val(),
                NUMERO_DOCUMENTO: $("#NUMERO_DOCUMENTO").val()
            },
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {

                if (!data.rpta) {
                    errorAddMessage("divErrorDatosTripulante", "ulListaErrorDatosTripulante", data.errores);
                    if (data.flg_conexion) {
                        
                    } else {
                        $("#NOMBRES_PERSONA").val('');
                        $("#APELLIDO_PATERNO_PERSONA").val('');
                        $("#APELLIDO_MATERNO_PERSONA").val('');
                        $("#NOMBRES_PERSONA").toggleEnable();
                        $("#APELLIDO_PATERNO_PERSONA").toggleEnable();
                        $("#APELLIDO_MATERNO_PERSONA").toggleEnable();
                    }

                }
                else {
                    $('#NOMBRES_PERSONA').val(data.dato.NOMBRE);
                    $('#APELLIDO_PATERNO_PERSONA').val(data.dato.APELLIDO_PATERNO);
                    $('#APELLIDO_MATERNO_PERSONA').val(data.dato.APELLIDO_MATERNO);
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

function ValidaInfoRepresentante() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;


    if ($("#XID_TIPO_DOCUMENTO").data("kendoComboBox").value() == null || $("#XID_TIPO_DOCUMENTO").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="XID_TIPO_DOCUMENTO_listbox"]').parents("span").addClass("valError");
        objData.push({ "XID_TIPO_DOCUMENTO": [{ ErrorMessage: "Debe seleccionar un tipo de documento" }] })
    }
    if ($("#NUMERO_DOCUMENTO").val().trim() == "") {
        flg = false;
        objData.push({ "NUMERO_DOCUMENTO": [{ ErrorMessage: "Debe ingresar el número de documento" }] })
    }

    if (flg) {
        $("#divErrorDatosTripulante").hide();
    }
    else {
        $("#divErrorDatosTripulante").html('<strong>No se puede grabar</strong><ul id="ulListaErrorDatosTripulante"></ul>');
        errorAddJS("divErrorDatosTripulante", "ulListaErrorDatosTripulante", objData)
    }

    return flg;
}