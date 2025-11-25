$(document).ready(function () {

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
                if ($.trim($("#ID_PERSONA_JURIDICA").data("kendoComboBox").value()) != "" && $("#ID_PERSONA_JURIDICA").data("kendoComboBox").value() != null)
                {
                    $.ajax({
                        datatype: 'json',
                        url: '/RegistrarIDE/GetInspector',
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
                                errorAddModelo("divErrorUsuario", "ulListaErrorUsuario", data.errores);
                            } else {

                                var l_Inspector = data.data;
                                
                                var cant = l_Inspector.length;
                                console.log(cant);
                                var lObjetoInspector = [];
                                var multiselectInspector = $("#ID_INSPECTOR").data("kendoComboBox");
                                multiselectInspector.setDataSource(lObjetoInspector);
                                multiselectInspector.value([]);

                                if (cant > 0) {
                                    var lObjeto = [];

                                    $.each(l_Inspector, function (index, value) {
                                        var Objeto = {
                                            value: value.ID_INSPECTOR,
                                            text: value.XNOMBRECOMPLETO
                                        }
                                        lObjeto.push(Objeto);
                                    });
                                    var multiselect = $("#ID_INSPECTOR").data("kendoComboBox");
                                    multiselect.setDataSource(lObjeto);
                                    multiselect.value([]);
                                }

                                


                            }
                            desbloqObject();

                        }
                    }).fail(function (jqxhr, textStatus, error) {
                        var err = textStatus + ', ' + error;
                        desbloqObject();
                    });


                }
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

    $("#ID_MES").kendoComboBox({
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
    

    cargarProgramacion();

    $("#btnSaveProgramacion").bind("click", function () {
        GuardarProgramacion();
    });

    $("#btnModifyProgramacion").bind("click", function () {
        GuardarProgramacion();
    });

    $("#btnCancelProgramacion").bind("click", function () {
        $(".valError").removeClass("valError");
        ResetProgramacion();
    });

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

    if (validaProgramacion()) {

        var T_GENM_PROGRAMACION_IDE = {
            XID_PROGRAMACION_IDE: $("#XID_PROGRAMACION_IDE").val(),
            ID_PERSONA_JURIDICA: $("#ID_PERSONA_JURIDICA").val(),
            ID_LISTA_VERIFICACION_DSA: $("#ID_LISTA_VERIFICACION_DSA").val(),
            ID_TIPO_INSPECCION: $("#ID_TIPO_INSPECCION").val(),
            ID_GIRO: $("#ID_GIRO").val(),
            ID_HABILITACION: $("#ID_HABILITACION").val(),
            ID_MES: $("#ID_MES").val(),
            ID_PERSONA_NATURAL: $("#ID_PERSONA_NATURAL").val(),
            ID_INSPECTOR: $("#ID_INSPECTOR").val()
        }

        $.ajax({
            datatype: 'json',
            contentType: "application/json",
            url: '/RegistrarIDE/SaveProgramacionIDE',
            type: 'POST',
            data: JSON.stringify({ objProgramacion: T_GENM_PROGRAMACION_IDE}),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {


                if (!data.rpta) {
                    errorAddModelo("divErrorProgramar", "ulListaErrorProgramar", data.errores);
                } else {
                    ResetProgramacion()               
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

}

function validaProgramacion() {
    var objData = [];
    var flg = true;
    $(".valError").removeClass("valError");
    
    if ($("#ID_PERSONA_JURIDICA").data("kendoComboBox").value() == null || $("#ID_PERSONA_JURIDICA").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="ID_PERSONA_JURIDICA_listbox"]').parents("span").addClass("valError");
        objData.push({ "ID_PERSONA_JURIDICA": [{ ErrorMessage: "Debe seleccionar la empresa" }] })
    }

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

    if ($("#ID_MES").data("kendoComboBox").value() == null || $("#ID_MES").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="ID_MES_listbox"]').parents("span").addClass("valError");
        objData.push({ "ID_MES": [{ ErrorMessage: "Debe seleccionar el mes" }] })
    }

    if ($("#ID_INSPECTOR").data("kendoComboBox").value() == null || $("#ID_INSPECTOR").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="ID_INSPECTOR_listbox"]').parents("span").addClass("valError");
        objData.push({ "ID_INSPECTOR": [{ ErrorMessage: "Debe seleccionar el inspector encargado" }] })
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

function cargarProgramacion() {

    $("#gridProgramacion").html('');


    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                type: "POST",
                url: "/RegistrarIDE/ListarProgramacionIDE",
                contentType: "application/json",
                dataType: 'json'
            },
            parameterMap: function (options, operation) {
                return JSON.stringify({
                    Id_Persona_Natural: $('#ID_PERSONA_NATURAL').val(),
                    page: options.page,
                    pageSize: options.pageSize
                });
            }
        },
        schema: {
            data: "l_T_GENM_PROGRAMACION_IDE",
            total: "pageSize",
            type: 'json',
            model: {
                fields: {
                    XID_PROGRAMACION_IDE: { type: "string" },
                    DESC_LISTA: { type: "string" },
                    DESC_RAZON_SOCIAL: { type: "string" },
                    DESC_MES: { type: "string" },
                    DESC_ANIO: { type: "string" },
                    FLG_VIEW: { type: "string" },
                    NOMBRE_INSPECTOR: { type: "string" },
                    FLG_ESTADO: { type: "boolean" }
                }
            }
        },
        pageSize: 10,
        serverPaging: true,
        serverFiltering: true,
        serverSorting: true
    });

    var grid = $("#gridProgramacion").kendoGrid({

        dataSource: dataSource,
        scrollable: true,
        pageable: true,
        selectable: "simple",
        //height: 400,
        columns: [
            {
                field: "XID_PROGRAMACION_IDE",
                title: "XID_PROGRAMACION_IDE",
                hidden: true
            }, {
                field: "DESC_ANIO",
                title: "<div align='center'>AÑO</div>",
                width: 80
            }, {
                field: "DESC_MES",
                title: "<div align='center'>MES</div>",
                width: 80
            }, {
                field: "DESC_LISTA",
                title: "<div align='center'>LISTA</div>",
                width: 100
            }, {
                field: "DESC_RAZON_SOCIAL",
                title: "<div align='center'>EMPRESA</div>",
                width: 180
            }, {
                field: "NOMBRE_INSPECTOR",
                title: "<div align='center'>INSPECTOR ENCARGADO</div>",
                width: 180
            }, {
                field: "FLG_ESTADO",
                title: "ESTADO",
                template: "# if (FLG_ESTADO == true) {# <span class='badge badge-success'>Activo</span> # } else {# <span class='badge badge-light'>Inactivo</span> #} #",
                width: 80
            }, {
                title: "<div align=center>ACCIONES</div>",
                template: " # if (FLG_VIEW == 2) { #  <div align=center> " +
                            "<a class='btn btn-default btn-xs k-grid-EditarPrograma' data-toggle='tooltip' data-placement='bottom' title='Editar Programacion'><span class='fa fa-pencil'></span></a>" + "&nbsp;" +
                            "<a class='btn btn-danger btn-xs k-grid-BajaPrograma' data-toggle='tooltip' data-placement='bottom' title='Anular Programacion'><span class='fa fa-arrow-circle-down'></span></a>" +
                            "</div> # }" +
                            "else if (FLG_VIEW == 3) { #<div align=center> " +
                            "<a class='btn btn-success btn-xs k-grid-HabilitarPrograma' data-toggle='tooltip' data-placement='bottom' title='Habilitar Programacion'><span class='fa fa-arrow-circle-up'></span></a>" +
                            "</div> # } " +
                            "else if (FLG_VIEW == 1) { #<div align=center></div> #} #" ,                            
                width: 80
            }]
    }).data("kendoGrid");

}

function ResetProgramacion() {
    $("#XID_PROGRAMACION_IDE").val("");;
    $("#ID_PERSONA_JURIDICA").data("kendoComboBox").value("");;
    $("#ID_LISTA_VERIFICACION_DSA").data("kendoComboBox").value("");
    $("#ID_TIPO_INSPECCION").data("kendoComboBox").value("");
    $("#ID_GIRO").data("kendoComboBox").value("");
    $("#ID_HABILITACION").data("kendoComboBox").value("");
    $("#ID_MES").data("kendoComboBox").value("");
    $("#ID_INSPECTOR").data("kendoComboBox").value("");;

    $("#btnCancelChanges").hide();
    $("#btnSaveChanges").show();
        
}