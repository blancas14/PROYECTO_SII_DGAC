$(function () {
    $("#DivHelipuertoInicio").hide();
    $("#DivAerodromoInicio").hide();
    $("#DivHelipuertoFin").hide();
    $("#DivAerodromoFin").hide();
    $("#DivDepartamento").hide();
    $("#DivProvincia").hide();
    $("#DivDistrito").hide();
    $("#DivPais").hide();
    $("#DivCiudad").hide();
    $("#DivMatricula").hide();
    $("#DivTipoLugar").hide();
    $("#btnReiterativo").hide();
    $("#btnVerOficios").hide();

    inspecion = $("#XINSPECCION").val().trim();

    if (inspecion == "") {
        $("#FECHA_INSPECCION").val('');
    } else {
        if ($('input[name=FLG_SATISFACTORIA]:checked').val() == "true") {
            $("#SeccionDiscrepancias").hide();            
        } else {            
            $("#SeccionDiscrepancias").show();
            //ConsultaDiscrepancia();
        }
    }

    gridDiscrepancias('');

    var aaaa = $("#CT_GENM_ACTIVIDAD_DS_DESC_ANO").val();
    var mm = $("#CT_GENM_ACTIVIDAD_DS_ID_MES").val();
    var AnioMes = aaaa + '' + (mm < 10 ? '0' : '') + mm;

    var today = new Date();
    var year = today.getFullYear();
    var month = today.getMonth() + 1;
    var yearMonth = year + '' + (month < 10 ? '0' : '') + month;


    $("#FECHA_INSPECCION").css("width", "100%").kendoDatePicker({
        min: new Date(aaaa, parseInt(mm) - 1, 1),
        max: AnioMes >= yearMonth ? today : new Date(aaaa, mm, 0),
        change: function (e) {
            var dt = e.sender;
            var value = dt.value();
            console.log(value);
            if (value === null) {
                value = kendo.parseDate(dt.element.val(), dt.options.parseFormats);
            }

            if (value < dt.min()) {
                dt.value(dt.min());
            } else if (value > dt.max()) {
                dt.value(dt.max());
            }
        }
    });




    $('input:radio[name=FLG_SATISFACTORIA]').click(function () {
        if ($(this).val() == "true") {
            $("#SeccionDiscrepancias").hide();
            $("#divobservacion").show()
        }
        else {
            $("#divobservacion").hide()
            $("#SeccionDiscrepancias").show();
        }
    });

    $("#CT_MAE_TIPO_LUEGAR_DS_XTIPO_LUGAR_DS").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        select: onSelectTipoLugar,
        filter: "contains",
        change: function () {
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
            else {
                if ($.trim($("#CT_MAE_TIPO_LUEGAR_DS_XTIPO_LUGAR_DS").data("kendoComboBox").value()) != "" && $("#CT_MAE_TIPO_LUEGAR_DS_XTIPO_LUGAR_DS").data("kendoComboBox").value() != null) {
                    changeTipoLugar($.trim($("#CT_MAE_TIPO_LUEGAR_DS_XTIPO_LUGAR_DS").data("kendoComboBox").value()));
                }
            }
        }
    });

    $("#XMATRICULA").kendoComboBox({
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

            }
        },
    });


    $("#CT_GENM_PAIS_XPAIS").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        select: onSelectCiudad,
        change: function () {
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
            else {
                if ($.trim($("#CT_GENM_PAIS_XPAIS").data("kendoComboBox").value()) != "" && $("#CT_GENM_PAIS_XPAIS").data("kendoComboBox").value() != null) {
                    $.ajax({
                        datatype: 'json',
                        url: '/Ciudad/CargarCiudad',
                        type: 'POST',
                        contentType: "application/json",
                        data: JSON.stringify({
                            XPAIS: $.trim($("#CT_GENM_PAIS_XPAIS").data("kendoComboBox").value())
                        }),
                        beforeSend: function () {
                            bloquoteObject();
                        },
                        success: function (data) {

                            if (!data.rpta) {
                                errorAddModelo("divErrorInspeccion", "ulListaErrorInspeccion", data.errores);
                            } else {
                                var l_GENM_CIUDAD = data.l_GENM_CIUDAD;



                                var lCiudad = [];
                                $.each(l_GENM_CIUDAD, function (index, value) {
                                    var oCiudad = {
                                        value: value.XCIUDAD,
                                        text: value.DESCRIPCION
                                    }
                                    lCiudad.push(oCiudad);
                                });
                                $("#CT_GENM_CIUDAD_XCIUDAD").data("kendoComboBox").value('');


                                var multiselect = $("#CT_GENM_CIUDAD_XCIUDAD").data("kendoComboBox");
                                console.log(lCiudad);
                                multiselect.setDataSource(lCiudad);
                            }
                            desbloqObject();
                        }
                    }).fail(function (jqxhr, textStatus, error) {
                        var err = textStatus + ', ' + error;
                        desbloqObject();
                    });

                }
            }
        },
    });






    $("#XDEPARTAMENTO").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        select: onSelectProvincia,
        change: function () {
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
            else {
                if ($.trim($("#XDEPARTAMENTO").data("kendoComboBox").value()) != "" && $("#XDEPARTAMENTO").data("kendoComboBox").value() != null) {
                    $.ajax({
                        datatype: 'json',
                        url: '/Helipuerto/CargarProvincia',
                        type: 'POST',
                        contentType: "application/json",
                        data: JSON.stringify({
                            XDEPARTAMENTO: $.trim($("#XDEPARTAMENTO").data("kendoComboBox").value())
                        }),
                        beforeSend: function () {
                            bloquoteObject();
                        },
                        success: function (data) {

                            if (!data.rpta) {
                                errorAddModelo("divErrorInspeccion", "ulListaErrorInspeccion", data.errores);
                            } else {
                                var l_GENM_PROVINCIA = data.l_GENM_PROVINCIA;



                                var lProvincia = [];
                                $.each(l_GENM_PROVINCIA, function (index, value) {
                                    var oProvincia = {
                                        value: value.XPROVINCIA,
                                        text: value.DESCRIPCION
                                    }
                                    lProvincia.push(oProvincia);
                                });
                                $("#CT_GENM_PROVINCIA_XPROVINCIA").data("kendoComboBox").value('');
                                $("#CT_GENM_DISTRITO_XDISTRITO").data("kendoComboBox").value('');


                                var multiselect = $("#CT_GENM_PROVINCIA_XPROVINCIA").data("kendoComboBox");
                                console.log(lProvincia);
                                multiselect.setDataSource(lProvincia);
                            }
                            desbloqObject();
                        }
                    }).fail(function (jqxhr, textStatus, error) {
                        var err = textStatus + ', ' + error;
                        desbloqObject();
                    });

                }
            }
        },
    });

    $("#CT_GENM_PROVINCIA_XPROVINCIA").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        select: onSelectDistrito,
        change: function () {
            var cmb = this;
            // selectedIndex of -1 indicates custom value
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
            else {
                if ($.trim($("#CT_GENM_PROVINCIA_XPROVINCIA").data("kendoComboBox").value()) != "" && $("#CT_GENM_PROVINCIA_XPROVINCIA").data("kendoComboBox").value() != null) {
                    $.ajax({
                        datatype: 'json',
                        url: '/Helipuerto/CargarDistrito',
                        type: 'POST',
                        contentType: "application/json",
                        data: JSON.stringify({
                            XPROVINCIA: $.trim($("#CT_GENM_PROVINCIA_XPROVINCIA").data("kendoComboBox").value())
                        }),
                        beforeSend: function () {
                            bloquoteObject();
                        },
                        success: function (data) {

                            if (!data.rpta) {
                                errorAddModelo("divErrorInspeccion", "ulListaErrorInspeccion", data.errores);
                            } else {
                                var l_GENM_DISTRITO = data.l_GENM_DISTRITO;



                                var lDistrito = [];
                                $.each(l_GENM_DISTRITO, function (index, value) {
                                    var oDistrito = {
                                        value: value.XDISTRITO,
                                        text: value.DESCRIPCION
                                    }
                                    lDistrito.push(oDistrito);
                                });
                                $("#CT_GENM_DISTRITO_XDISTRITO").data("kendoComboBox").value('');
                                var multiselect = $("#CT_GENM_DISTRITO_XDISTRITO").data("kendoComboBox");
                                console.log(lDistrito);
                                multiselect.setDataSource(lDistrito);
                            }
                            desbloqObject();
                        }
                    }).fail(function (jqxhr, textStatus, error) {
                        var err = textStatus + ', ' + error;
                        desbloqObject();
                    });

                }

            }
        },
    });

    $("#CT_MAE_TIPO_LUEGAR_DS_XTIPO_LUGAR_DS").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        //select: onSelectDistrito,
        change: function () {
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
            else {
                ComboboxTipoLugar();
            }
        }
    });

    $("#CT_GENM_DISTRITO_XDISTRITO").kendoComboBox({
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
        },
    });

    $("#CT_GENM_ACTIVIDAD_DS_XID_GIRO").kendoComboBox({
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
                if ($.trim($("#CT_GENM_ACTIVIDAD_DS_XID_GIRO").data("kendoComboBox").value()) != "" && $("#CT_GENM_ACTIVIDAD_DS_XID_GIRO").data("kendoComboBox").value() != null) {
                    $.ajax({
                        datatype: 'json',
                        url: '/Inspeccion/CargarTipoInspeccionComplementaria',
                        type: 'POST',
                        contentType: "application/json",
                        data: JSON.stringify({
                            XID_GIRO: $.trim($("#CT_GENM_ACTIVIDAD_DS_XID_GIRO").data("kendoComboBox").value())
                        }),
                        beforeSend: function () {
                            bloquoteObject();
                        },
                        success: function (data) {

                            if (!data.rpta) {
                                errorAddModelo("divErrorInspeccion", "ulListaErrorInspeccion", data.errores);
                            } else {
                                var l_MAE_TIPO_INSPECCION = data.l_MAE_TIPO_INSPECCION;

                                var lTipoInspeccion = [];
                                var oPersona_Juridica = {
                                    value: "",
                                    text: ""
                                }
                                lTipoInspeccion.push(oPersona_Juridica);
                                $.each(l_MAE_TIPO_INSPECCION, function (index, value) {
                                    var oMatricula = {
                                        value: value.ID_TIPO_INSPECCION,
                                        text: value.DESCRIPCION
                                    }
                                    lTipoInspeccion.push(oMatricula);
                                });
                                $("#CT_GENM_ACTIVIDAD_DS_XID_TIPO_INSPECCION").data("kendoComboBox").value('');
                                var multiselect = $("#CT_GENM_ACTIVIDAD_DS_XID_TIPO_INSPECCION").data("kendoComboBox");
                                console.log(lTipoInspeccion);
                                multiselect.setDataSource(lTipoInspeccion);
                            }
                            desbloqObject();
                        }
                    }).fail(function (jqxhr, textStatus, error) {
                        var err = textStatus + ', ' + error;
                        desbloqObject();
                    });

                    $.ajax({
                        datatype: 'json',
                        url: '/Inspeccion/CargarMatricula',
                        type: 'POST',
                        contentType: "application/json",
                        data: JSON.stringify({
                            XPERSONA_JURIDICA: $.trim($("#CT_GENM_ACTIVIDAD_DS_ID_PERSONA_JURIDICA").data("kendoComboBox").value().split("^")[0])
                        }),
                        beforeSend: function () {
                            bloquoteObject();
                        },
                        success: function (data) {

                            if (!data.rpta) {
                                errorAddModelo("divErrorInspeccion", "ulListaErrorInspeccion", data.errores);
                            } else {
                                var l_GENM_MATRICULA = data.l_GENM_MATRICULA;

                                var lMatricula = [];
                                var oMatricula = {
                                    value: "",
                                    text: ""
                                }
                                lMatricula.push(oMatricula);
                                $.each(l_GENM_MATRICULA, function (index, value) {
                                    var oMatricula = {
                                        value: value.XAERONAVE_PA_BANDEJA,
                                        text: value.MATRICULA
                                    }
                                    lMatricula.push(oMatricula);
                                });
                                $("#XMATRICULA").data("kendoComboBox").value('');
                                var multiselect = $("#XMATRICULA").data("kendoComboBox");
                                console.log(lMatricula);
                                multiselect.setDataSource(lMatricula);
                            }
                            desbloqObject();
                        }
                    }).fail(function (jqxhr, textStatus, error) {
                        var err = textStatus + ', ' + error;
                        desbloqObject();
                    });

                } else {
                    $("#CT_GENM_ACTIVIDAD_DS_ID_PERSONA_JURIDICA").data("kendoComboBox").value('');
                    $("#CT_GENM_ACTIVIDAD_DS_XID_TIPO_INSPECCION").data("kendoComboBox").value('');
                }
            }
        },
    });


    $("#CT_GENM_ACTIVIDAD_DS_ID_PERSONA_JURIDICA").kendoComboBox({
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
                if ($.trim($("#CT_GENM_ACTIVIDAD_DS_ID_PERSONA_JURIDICA").data("kendoComboBox").value()) != "" && $("#CT_GENM_ACTIVIDAD_DS_ID_PERSONA_JURIDICA").data("kendoComboBox").value() != null) {
                    $.ajax({
                        datatype: 'json',
                        url: '/Inspeccion/ComboPersonaJuridicaXGiroAirOpe',
                        type: 'POST',
                        contentType: "application/json",
                        data: JSON.stringify({
                            XID_GIRO: $("#CT_GENM_ACTIVIDAD_DS_XID_GIROS").val(),
                            XID_PERSONA_JURIDICA: $.trim($("#CT_GENM_ACTIVIDAD_DS_ID_PERSONA_JURIDICA").data("kendoComboBox").value()),
                            XID_AERODROMO: $("#XID_AERODROMO_JUR").val(),
                            XID_HELIPUERTO: $("#XID_HELIPUERTO_JUR").val(),
                            HABILITACION: $("#CT_GENM_ACTIVIDAD_DS_XGIROS").val(),
                            XID_HABILITACION: $("#CT_GENM_ACTIVIDAD_DS_XID_HABILITACIONES").val()
                        }),
                        beforeSend: function () {
                            bloquoteObject();
                        },
                        success: function (data) {

                            if (!data.rpta) {
                                errorAddModelo("divErrorInspeccion", "ulListaErrorInspeccion", data.errores);
                            } else {
                                var T_GENM_GIRO = data.T_GENM_GIRO;

                                var lGiro = [];
                                /*
                                var oGiro = {
                                    value: "",
                                    text: "[SELECCIONE]"
                                }
                                lGiro.push(oGiro);
                                */
                                $.each(T_GENM_GIRO, function (index, value) {
                                    var oMatricula = {
                                        value: value.XGIRO,
                                        text: value.DESCRIPCION
                                    }
                                    lGiro.push(oMatricula);
                                });
                                $("#CT_GENM_ACTIVIDAD_DS_XID_GIRO").data("kendoComboBox").value('');
                                var multiselect = $("#CT_GENM_ACTIVIDAD_DS_XID_GIRO").data("kendoComboBox");
                                console.log(lGiro);
                                multiselect.setDataSource(lGiro);
                                multiselect.select(0);

                                multiselect.trigger("change");
                            }
                            desbloqObject();
                        }
                    }).fail(function (jqxhr, textStatus, error) {
                        var err = textStatus + ', ' + error;
                        desbloqObject();
                    });

                }
            }
        },
    });

    var pj_air = $("#CT_GENM_ACTIVIDAD_DS_ID_PERSONA_JURIDICA").data("kendoComboBox");
    pj_air.trigger("change");

    $("#CT_GENM_ACTIVIDAD_DS_XID_TIPO_INSPECCION").kendoComboBox({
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
                var selectedText = cmb.text();
                if ($.trim($("#CT_GENM_ACTIVIDAD_DS_XID_TIPO_INSPECCION").data("kendoComboBox").value()) != "" && $("#CT_GENM_ACTIVIDAD_DS_XID_TIPO_INSPECCION").data("kendoComboBox").value() != null) {
                    if (selectedText.includes("EVALUACI")) {                        
                        $("#labelTipoInspeccion").text("Tipo Evaluación:");
                        $("#labelFechaInspeccion").text("Fecha Evaluación:");
                        $("#labelRegistraInspeccion").text("Registra Evaluación:");
                    } else {                        
                        $("#labelTipoInspeccion").text("Tipo Inspección:");
                        $("#labelFechaInspeccion").text("Fecha Inspección:");
                        $("#labelRegistraInspeccion").text("Registra Inspección:");
                    }
                    changeTipoInspeccion($.trim($("#CT_GENM_ACTIVIDAD_DS_XID_TIPO_INSPECCION").data("kendoComboBox").value()));
                }
            }
        },
    });

    $("#CT_GENM_CIUDAD_XCIUDAD").kendoComboBox({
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
        },
    });


    $("#CT_MAE_AERODROMO_XAERODROMO").kendoComboBox({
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
        },
    });

    $("#CT_GENM_HELIPUERTO_XHELIPUERTO").kendoComboBox({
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
        },
    });

    $("#XAERODROMO_FIN").kendoComboBox({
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
        },
    });

    $("#XHELIPUERTO_FIN").kendoComboBox({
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
        },
    });

    $("#XINSPECTOR_REGISTRA").kendoComboBox({
        //placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            } else {

            }
        },
    });

    ConsultaDiscrepancia();

    $("#btnRegistrarInspeccion").click(function () {
        saveInspeccion(true);
    });

    $("#btnAddDiscrepancia").click(function () {
        
        //Abrir modal de la discrepancia sin registrar la inspeccion
        if (validaInspeccion()) {
            modalAjaxRequestGet2("/EvaluacionInsp/Observacion", "", "", "");
        }
    });

    $("#btnModifyDiscrepancia").click(function () {

        var dataDetalle = $("#gridDiscrepancia").data("kendoGrid");
        var itemDatadetalle = dataDetalle.dataItem(dataDetalle.select());
        if (itemDatadetalle != undefined) {

            modalAjaxRequestGet2("/EvaluacionInsp/Observacion", "", "", "Index=" + itemDatadetalle.XDISCREPANCIA);


        } else {
            bootbox.alert("Seleccione solo una observación");
        }

    });

    $("#gridDiscrepancia").on("click", ".k-grid-cancel", function (e) {
        e.preventDefault();
        var grid = $("#gridDiscrepancia").data("kendoGrid");
        var dataItem = grid.dataItem($(this).closest("tr"));
        //console.log(dataItem);

        bootbox.confirm("¿Desea eliminar la observación Nº " + dataItem.ORDEN + " ?", function (res) {
            if (res) {
                //console.log(dataItem.XDISCREPANCIA);

                var T_GENM_DISCREPANCIA = {
                    ID_USUARIO_ACT: null,
                    FEC_ACT: null,
                    XDISCREPANCIA: dataItem.XDISCREPANCIA,
                    ORDEN: dataItem.ORDEN,
                    XINSPECCION: $("#XINSPECCION").val().trim()

                }

                //console.log(T_GENM_DISCREPANCIA);

                $.ajax({
                    datatype: 'json',
                    contentType: "application/json",
                    url: '/EvaluacionInsp/SaveEstadoDiscrepancia',
                    type: 'POST',
                    data: JSON.stringify({ objDiscrepancia: T_GENM_DISCREPANCIA }),
                    beforeSend: function () {
                        bloquoteObject();
                    },
                    success: function (data) {

                        //console.log(data);
                        if (!data.rpta) {
                            errorAddModelo("divErrorInspeccion", "ulListaErrorInspeccion", data.errores);
                        } else {
                            ConsultaDiscrepancia();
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


function saveInspeccion(flgCloseModal) {
    if (flgCloseModal) {
        bootbox.confirm("¿Desea grabar la Inspección?", function (res) {
            if (res) {
                if ($('input[name=FLG_SATISFACTORIA]:checked').val() == 'false' && $("#gridDiscrepancia").data("kendoGrid").dataSource.total() == 0) {
                    bootbox.alert("Debe registrar minimo una discrepancia!");
                }
                else {
                    saveInspeccionTrans(flgCloseModal);
                }
            }
            $('body').css('padding-right', '');
        });
    }
    else {
        saveInspeccionTrans(flgCloseModal);
    }
}

function saveInspeccionTrans(flgCloseModal) {
    if (validaInspeccion()) {

        var KDPFECHA_INSPECCION = $("#FECHA_INSPECCION").data("kendoDatePicker");

        var FECHA_INICIO = new Date(1999, 1, 1);
        var FECHA_FIN = new Date(1999, 1, 1);
        var FECHA_INSPECCION = new Date(1999, 1, 1);

        FECHA_INSPECCION = KDPFECHA_INSPECCION.value();

        if ($("#CT_MAE_TIPO_LUEGAR_DS_XTIPO_LUGAR_DS").val() == $("#XCB_ID_HELIPUERTO").val()) {
            var LUGAR_INICIO = $("#CT_GENM_HELIPUERTO_XHELIPUERTO").val();
            var LUGAR_FIN = $("#XHELIPUERTO_FIN").val();

        } else if ($("#CT_MAE_TIPO_LUEGAR_DS_XTIPO_LUGAR_DS").val() == $("#XCB_ID_AERODROMO").val()) {
            var LUGAR_INICIO = $("#CT_MAE_AERODROMO_XAERODROMO").val();
            var LUGAR_FIN = $("#XAERODROMO_FIN").val();

        }

        var oInspeccion = {
            XINSPECCION: $("#XINSPECCION").val(),
            XACTIVIDAD_DS: $("#CT_GENM_ACTIVIDAD_DS_XID_ACTIVIDAD_DS").val(),
            XTIPO_ACTIVIDAD_DS: $("#CT_GENM_ACTIVIDAD_DS_XID_TIPO_ACTIVIDAD_DS").val(),
            XPERSONA_JURIDICA: $("#CT_GENM_ACTIVIDAD_DS_ID_PERSONA_JURIDICA").val().split('^')[0],
            XDIRECCION_COORDINACION: $("#CT_GENM_ACTIVIDAD_DS_XID_DIRECCION_COORDINACION").val(),
            XGIRO: $("#CT_GENM_ACTIVIDAD_DS_XID_GIRO").val(),
            XHABILITACION: $("#CT_GENM_ACTIVIDAD_DS_XID_HABILITACION").val(),
            XTIPO_INSPECCION: $("#CT_GENM_ACTIVIDAD_DS_XID_TIPO_INSPECCION").val(),
            XTIPO_LUGAR_DS: $("#CT_MAE_TIPO_LUEGAR_DS_XTIPO_LUGAR_DS").val(),
            XID_AERODROMO: $("#CT_GENM_ACTIVIDAD_DS_ID_PERSONA_JURIDICA").val().split('^')[1],
            XID_HELIPUERTO: $("#CT_GENM_ACTIVIDAD_DS_ID_PERSONA_JURIDICA").val().split('^')[2],
            XLUGAR_INICIO: LUGAR_INICIO,
            XLUGAR_FIN: LUGAR_FIN,
            FECHA_INICIO: FECHA_INSPECCION,
            FECHA_FIN: FECHA_INSPECCION,
            FECHA_INSPECCION: FECHA_INSPECCION,
            XDEPARTAMENTO: $("#XDEPARTAMENTO").val(),
            XPROVINCIA: $("#CT_GENM_PROVINCIA_XPROVINCIA").val(),
            XDISTRITO: $("#CT_GENM_DISTRITO_XDISTRITO").val(),
            XPAIS: $("#CT_GENM_PAIS_XPAIS").val(),
            XCIUDAD: $("#CT_GENM_CIUDAD_XCIUDAD").val(),
            OBSERVACION: $("#OBSERVACION").val(),
            FLG_SATISFACTORIA: $('input[name=FLG_SATISFACTORIA]:checked').val(),
            XMATRICULA: $("#XMATRICULA").val(),
            XTIPO_LUGAR: $("#CT_MAE_TIPO_LUEGAR_DS_XTIPO_LUGAR_DS").val(),
            XID_PLAN_VIGILANCIA_DS: $("#XID_PLAN_VIGILANCIA_DS").val(),
            XINSPECTOR_REGISTRA: $("#XINSPECTOR_REGISTRA").val()
        };


        var oActividad = {
            XID_PLAN_VIGILANCIA_DS: $("#CT_GENM_ACTIVIDAD_DS_XID_PLAN_VIGILANCIA_DS").val(),
            ID_GIRO: $("#CT_GENM_ACTIVIDAD_DS_ID_GIRO").val(),
            XID_GIRO: $("#CT_GENM_ACTIVIDAD_DS_XID_GIRO").val(),
            XID_DIRECCION_COORDINACION: $("#CT_GENM_ACTIVIDAD_DS_XID_DIRECCION_COORDINACION").val(),
            ID_HABILITACION: $("#CT_GENM_ACTIVIDAD_DS_ID_HABILITACION").val(),
            ID_MES: $("#CT_GENM_ACTIVIDAD_DS_ID_MES").val(),
            XID_ANO: $("#CT_GENM_ACTIVIDAD_DS_XID_ANO").val(),
            XID_PERSONA_JURIDICA: $("#CT_GENM_ACTIVIDAD_DS_ID_PERSONA_JURIDICA").val().split('^')[0],
            XID_ESTADO_ACTIVIDAD: $("#CT_GENM_ACTIVIDAD_DS_XID_ESTADO_ACTIVIDAD").val(),
            FECHA_INICIO: FECHA_INSPECCION,
            FECHA_FIN: FECHA_INSPECCION,
            XID_TIPO_INSPECCION: $("#CT_GENM_ACTIVIDAD_DS_XID_TIPO_INSPECCION").val(),
            XID_AERODROMO: $("#CT_GENM_ACTIVIDAD_DS_ID_PERSONA_JURIDICA").val().split('^')[1],
            XID_HELIPUERTO: $("#CT_GENM_ACTIVIDAD_DS_ID_PERSONA_JURIDICA").val().split('^')[2]
        };

        $.ajax({
            datatype: 'json',
            contentType: "application/json",
            url: '/EvaluacionInsp/SaveEvaluacion',
            type: 'POST',
            data: JSON.stringify({ oActividad: oActividad, oInspeccion: oInspeccion }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                if (!data.rpta) {
                    errorAddModelo("divErrorInspeccion", "ulListaErrorInspeccion", data.errores);
                    desbloqObject();
                } else {
                    ConsultaDiscrepancia();
                    $("#XINSPECCION").val(data.inspeccion);
                    $("#CT_GENM_ACTIVIDAD_DS_XID_ACTIVIDAD_DS").val(data.actividad);
                    $("#CT_GENM_ACTIVIDAD_DS_XID_TIPO_ACTIVIDAD_DS").val(data.tipo_inspeccion);
                    $("#CT_GENM_ACTIVIDAD_DS_XID_PERSONA_JURIDICA").val(data.persona_juridica);

                    if (flgCloseModal) {
                        $("#form0").submit();
                        bootbox.alert("Se registro la inspección!");
                        $("[data-dismiss=modal]").trigger({ type: "click" });
                    }
                    else {
                        modalAjaxRequestGet2("/EvaluacionInsp/Observacion", "", "", "");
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


function validaInspeccion() {
    var objData = [];
    var flg = true;
    $(".valError").removeClass("valError");
    var FechaInspeccion = isDate($("#FECHA_INSPECCION").val());
    var tipo_inspeccion = $("#CT_GENM_ACTIVIDAD_DS_XID_TIPO_INSPECCION").val();

    console.log(tipo_inspeccion);

    if ($("#CT_GENM_ACTIVIDAD_DS_XID_GIRO").val().trim() == "") {
        flg = false;
        $('[aria-owns="CT_GENM_ACTIVIDAD_DS_XID_GIRO_listbox"]').parents("span").addClass("valError");
        objData.push({ "CT_GENM_ACTIVIDAD_DS_XID_GIRO": [{ ErrorMessage: "Debe seleccionar un Giro" }] })
    }

    if ($("#CT_GENM_ACTIVIDAD_DS_ID_PERSONA_JURIDICA").val().trim() == "") {
        flg = false;
        $('[aria-owns="CT_GENM_ACTIVIDAD_DS_ID_PERSONA_JURIDICA_listbox"]').parents("span").addClass("valError");
        objData.push({ "CT_GENM_ACTIVIDAD_DS_ID_PERSONA_JURIDICA": [{ ErrorMessage: "Debe seleccionar una Empresa" }] })
    }

    if ($("#CT_GENM_ACTIVIDAD_DS_XID_TIPO_INSPECCION").val().trim() == "") {
        flg = false;
        $('[aria-owns="CT_GENM_ACTIVIDAD_DS_XID_TIPO_INSPECCION_listbox"]').parents("span").addClass("valError");
        objData.push({ "CT_GENM_ACTIVIDAD_DS_XID_TIPO_INSPECCION": [{ ErrorMessage: "Debe seleccionar un Tipo Inspección" }] })
    } 


    if (FechaInspeccion == false) {
        flg = false;
        $("#FECHA_INSPECCION").parents("span").addClass("valError");
        objData.push({ "FECHA_INSPECCION": [{ ErrorMessage: "Debe ingresar una Fecha Inspección Valida" }] })
    }

    

    if (tipo_inspeccion != 0 || tipo_inspeccion != "") {

        if ($("#CT_MAE_TIPO_LUEGAR_DS_XTIPO_LUGAR_DS").val().trim() == "") {
            flg = false;
            $('[aria-owns="CT_MAE_TIPO_LUEGAR_DS_XTIPO_LUGAR_DS_listbox"]').parents("span").addClass("valError");
            objData.push({ "CT_MAE_TIPO_LUEGAR_DS_XTIPO_LUGAR_DS": [{ ErrorMessage: "Debe seleccionar un Tipo Lugar" }] })
        } else {
            if ($("#CT_MAE_TIPO_LUEGAR_DS_XTIPO_LUGAR_DS").val() == $("#XCB_ID_HELIPUERTO").val())
            {
                if ($("#CT_GENM_HELIPUERTO_XHELIPUERTO").val().trim() == "") {
                    flg = false;
                    $('[aria-owns="CT_GENM_HELIPUERTO_XHELIPUERTO_listbox"]').parents("span").addClass("valError");
                    objData.push({ "CT_GENM_HELIPUERTO_XHELIPUERTO": [{ ErrorMessage: "Debe seleccionar un Lugar Inicio" }] })
                }
                if ($("#XHELIPUERTO_FIN").val().trim() == "") {
                    flg = false;
                    $('[aria-owns="XHELIPUERTO_FIN_listbox"]').parents("span").addClass("valError");
                    objData.push({ "XHELIPUERTO_FIN": [{ ErrorMessage: "Debe seleccionar un Lugar Fin" }] })
                }

            }
            else if ($("#CT_MAE_TIPO_LUEGAR_DS_XTIPO_LUGAR_DS").val() == $("#XCB_ID_AERODROMO").val())
            {
                if ($("#CT_MAE_AERODROMO_XAERODROMO").val().trim() == "") {
                    flg = false;
                    $('[aria-owns="CT_MAE_AERODROMO_XAERODROMO_listbox"]').parents("span").addClass("valError");
                    objData.push({ "CT_MAE_AERODROMO_XAERODROMO": [{ ErrorMessage: "Debe seleccionar un Lugar Inicio" }] })
                }
                if ($("#XAERODROMO_FIN").val().trim() == "") {
                    flg = false;
                    $('[aria-owns="XAERODROMO_FIN_listbox"]').parents("span").addClass("valError");
                    objData.push({ "XAERODROMO_FIN": [{ ErrorMessage: "Debe seleccionar un Lugar Fin" }] })
                }
            }
            else if ($("#CT_MAE_TIPO_LUEGAR_DS_XTIPO_LUGAR_DS").val() == $("#XCB_ID_UBIGEO").val())
            {

                if ($("#XDEPARTAMENTO").val().trim() == "") {
                    flg = false;
                    $('[aria-owns="XDEPARTAMENTO_listbox"]').parents("span").addClass("valError");
                    objData.push({ "XDEPARTAMENTO": [{ ErrorMessage: "Debe seleccionar un Departamento" }] })
                }

                if ($("#CT_GENM_PROVINCIA_XPROVINCIA").val().trim() == "") {
                    flg = false;
                    $('[aria-owns="CT_GENM_PROVINCIA_XPROVINCIA_listbox"]').parents("span").addClass("valError");
                    objData.push({ "CT_GENM_PROVINCIA_XPROVINCIA": [{ ErrorMessage: "Debe seleccionar una Provincia" }] })
                }

                if ($("#CT_GENM_DISTRITO_XDISTRITO").val().trim() == "") {
                    flg = false;
                    $('[aria-owns="CT_GENM_DISTRITO_XDISTRITO_listbox"]').parents("span").addClass("valError");
                    objData.push({ "CT_GENM_DISTRITO_XDISTRITO": [{ ErrorMessage: "Debe seleccionar una Distrito" }] })
                }

            } else {
                if ($("#CT_GENM_PAIS_XPAIS").val().trim() == "") {
                    flg = false;
                    $('[aria-owns="CT_GENM_PAIS_XPAIS_listbox"]').parents("span").addClass("valError");
                    objData.push({ "CT_GENM_PAIS_XPAIS": [{ ErrorMessage: "Debe seleccionar un País" }] })
                }

                if ($("#CT_GENM_CIUDAD_XCIUDAD").val().trim() == "") {
                    flg = false;
                    $('[aria-owns="CT_GENM_CIUDAD_XCIUDAD_listbox"]').parents("span").addClass("valError");
                    objData.push({ "CT_GENM_CIUDAD_XCIUDAD": [{ ErrorMessage: "Debe seleccionar una Ciudad" }] })
                }

            }
        } 

        


    }

    if ($("#XINSPECTOR_REGISTRA").val().trim() == "") {
        flg = false;
        $('[aria-owns="XINSPECTOR_REGISTRA_listbox"]').parents("span").addClass("valError");
        objData.push({ "XINSPECTOR_REGISTRA": [{ ErrorMessage: "Debe seleccionar al Inspector que registra la inspección" }] })
    }


    if (flg) {
        $("#divErrorInspeccion").hide();
    }
    else {
        $("#divErrorInspeccion").html('<strong>No se puede grabar</strong><ul id="ulListaErrorInspeccion"></ul>');
        errorAddJS("divErrorInspeccion", "ulListaErrorInspeccion", objData)
    }

    return flg;
}



function ComboboxTipoLugar() {
    if ($("#CT_MAE_TIPO_LUEGAR_DS_XTIPO_LUGAR_DS").val() == $("#XCB_ID_HELIPUERTO").val()) {
        $("#DivHelipuertoInicio").show();
        $("#DivAerodromoInicio").hide();
        $("#DivHelipuertoFin").show();
        $("#DivAerodromoFin").hide();
        $("#DivDepartamento").hide();
        $("#DivProvincia").hide();
        $("#DivDistrito").hide();
        $("#DivPais").hide();
        $("#DivCiudad").hide();

        $("#CT_GENM_HELIPUERTO_XHELIPUERTO").data("kendoComboBox").value('');
        $("#XHELIPUERTO_FIN").data("kendoComboBox").value('');
        $("#CT_MAE_AERODROMO_XAERODROMO").data("kendoComboBox").value('');
        $("#XAERODROMO_FIN").data("kendoComboBox").value('');
        $("#XDEPARTAMENTO").data("kendoComboBox").value('');
        $("#CT_GENM_PROVINCIA_XPROVINCIA").data("kendoComboBox").value('');
        $("#CT_GENM_DISTRITO_XDISTRITO").data("kendoComboBox").value('');
        $("#CT_GENM_PAIS_XPAIS").data("kendoComboBox").value('');
        $("#CT_GENM_CIUDAD_XCIUDAD").data("kendoComboBox").value('');

    } else if ($("#CT_MAE_TIPO_LUEGAR_DS_XTIPO_LUGAR_DS").val() == $("#XCB_ID_AERODROMO").val()) {
        $("#DivAerodromoInicio").show();
        $("#DivHelipuertoInicio").hide();
        $("#DivAerodromoFin").show();
        $("#DivHelipuertoFin").hide();
        $("#DivDepartamento").hide();
        $("#DivProvincia").hide();
        $("#DivDistrito").hide();
        $("#DivPais").hide();
        $("#DivCiudad").hide();

        $("#CT_GENM_HELIPUERTO_XHELIPUERTO").data("kendoComboBox").value('');
        $("#XHELIPUERTO_FIN").data("kendoComboBox").value('');
        $("#CT_MAE_AERODROMO_XAERODROMO").data("kendoComboBox").value('');
        $("#XAERODROMO_FIN").data("kendoComboBox").value('');
        $("#XDEPARTAMENTO").data("kendoComboBox").value('');
        $("#CT_GENM_PROVINCIA_XPROVINCIA").data("kendoComboBox").value('');
        $("#CT_GENM_DISTRITO_XDISTRITO").data("kendoComboBox").value('');
        $("#CT_GENM_PAIS_XPAIS").data("kendoComboBox").value('');
        $("#CT_GENM_CIUDAD_XCIUDAD").data("kendoComboBox").value('');

    } else if ($("#CT_MAE_TIPO_LUEGAR_DS_XTIPO_LUGAR_DS").val() == $("#XCB_ID_UBIGEO").val()) {
        $("#DivAerodromoInicio").hide();
        $("#DivHelipuertoInicio").hide();
        $("#DivAerodromoFin").hide();
        $("#DivHelipuertoFin").hide();
        $("#DivDepartamento").show();
        $("#DivProvincia").show();
        $("#DivDistrito").show();
        $("#DivPais").hide();
        $("#DivCiudad").hide();

        $("#CT_GENM_HELIPUERTO_XHELIPUERTO").data("kendoComboBox").value('');
        $("#XHELIPUERTO_FIN").data("kendoComboBox").value('');
        $("#CT_MAE_AERODROMO_XAERODROMO").data("kendoComboBox").value('');
        $("#XAERODROMO_FIN").data("kendoComboBox").value('');
        $("#XDEPARTAMENTO").data("kendoComboBox").value('');
        $("#CT_GENM_PROVINCIA_XPROVINCIA").data("kendoComboBox").value('');
        $("#CT_GENM_DISTRITO_XDISTRITO").data("kendoComboBox").value('');
        $("#CT_GENM_PAIS_XPAIS").data("kendoComboBox").value('');
        $("#CT_GENM_CIUDAD_XCIUDAD").data("kendoComboBox").value('');

    }
    else if ($("#CT_MAE_TIPO_LUEGAR_DS_XTIPO_LUGAR_DS").val() == $("#XCB_ID_LUGAR_EXTRANJERO").val()) {
        $("#DivAerodromoInicio").hide();
        $("#DivHelipuertoInicio").hide();
        $("#DivAerodromoFin").hide();
        $("#DivHelipuertoFin").hide();
        $("#DivDepartamento").hide();
        $("#DivProvincia").hide();
        $("#DivDistrito").hide();
        $("#DivPais").show();
        $("#DivCiudad").show();

        $("#CT_GENM_HELIPUERTO_XHELIPUERTO").data("kendoComboBox").value('');
        $("#XHELIPUERTO_FIN").data("kendoComboBox").value('');
        $("#CT_MAE_AERODROMO_XAERODROMO").data("kendoComboBox").value('');
        $("#XAERODROMO_FIN").data("kendoComboBox").value('');
        $("#XDEPARTAMENTO").data("kendoComboBox").value('');
        $("#CT_GENM_PROVINCIA_XPROVINCIA").data("kendoComboBox").value('');
        $("#CT_GENM_DISTRITO_XDISTRITO").data("kendoComboBox").value('');
        $("#CT_GENM_PAIS_XPAIS").data("kendoComboBox").value('');
        $("#CT_GENM_CIUDAD_XCIUDAD").data("kendoComboBox").value('');

    }
}



function onSelectProvincia(e) {
    var dataItem = this.dataItem(e.item);

    if (dataItem.value != "" && dataItem.value != null) {
        $.ajax({
            datatype: 'json',
            url: '/Helipuerto/CargarProvincia',
            type: 'POST',
            contentType: "application/json",
            data: JSON.stringify({
                XDEPARTAMENTO: dataItem.value
            }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {

                if (!data.rpta) {
                    errorAddModelo("divErrorInspeccion", "ulListaErrorInspeccion", data.errores);
                } else {
                    var l_GENM_PROVINCIA = data.l_GENM_PROVINCIA;

                    var lProvincia = [];
                    $.each(l_GENM_PROVINCIA, function (index, value) {
                        var oProvincia = {
                            value: value.XPROVINCIA,
                            text: value.DESCRIPCION
                        }
                        lProvincia.push(oProvincia);
                    });
                    $("#CT_GENM_PROVINCIA_XPROVINCIA").data("kendoComboBox").value('');

                    var multiselect = $("#CT_GENM_PROVINCIA_XPROVINCIA").data("kendoComboBox");
                    console.log(lProvincia);
                    multiselect.setDataSource(lProvincia);
                }

                desbloqObject();
            }
        }).fail(function (jqxhr, textStatus, error) {
            var err = textStatus + ', ' + error;
            desbloqObject();
        });


    }

}


function onSelectCiudad(e) {
    var dataItem = this.dataItem(e.item);
    //console.log(dataItem);

    if (dataItem.value != "" && dataItem.value != null) {
        $.ajax({
            datatype: 'json',
            url: '/Ciudad/CargarCiudad',
            type: 'POST',
            contentType: "application/json",
            data: JSON.stringify({
                XPAIS: dataItem.value
            }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {

                if (!data.rpta) {
                    errorAddModelo("divErrorInspeccion", "ulListaErrorInspeccion", data.errores);
                } else {
                    var l_GENM_CIUDAD = data.l_GENM_CIUDAD;

                    var lCiudad = [];
                    $.each(l_GENM_CIUDAD, function (index, value) {
                        var oCiudad = {
                            value: value.XCIUDAD,
                            text: value.DESCRIPCION
                        }
                        lCiudad.push(oCiudad);
                    });
                    $("#CT_GENM_CIUDAD_XCIUDAD").data("kendoComboBox").value('');

                    var multiselect = $("#CT_GENM_CIUDAD_XCIUDAD").data("kendoComboBox");
                    console.log(lCiudad);
                    multiselect.setDataSource(lCiudad);
                }

                desbloqObject();
            }
        }).fail(function (jqxhr, textStatus, error) {
            var err = textStatus + ', ' + error;
            desbloqObject();
        });

    }

}


function onSelectDistrito(e) {
    var dataItem = this.dataItem(e.item);
    //console.log(dataItem);

    if (dataItem.value != "" && dataItem.value != null) {
        $.ajax({
            datatype: 'json',
            url: '/Helipuerto/CargarDistrito',
            type: 'POST',
            contentType: "application/json",
            data: JSON.stringify({
                XPROVINCIA: dataItem.value
            }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {

                if (!data.rpta) {
                    errorAddModelo("divErrorInspeccion", "ulListaErrorInspeccion", data.errores);
                } else {
                    var l_GENM_DISTRITO = data.l_GENM_DISTRITO;

                    var lDistrito = [];
                    $.each(l_GENM_DISTRITO, function (index, value) {
                        var oDistrito = {
                            value: value.XDISTRITO,
                            text: value.DESCRIPCION
                        }
                        lDistrito.push(oDistrito);
                    });
                    $("#CT_GENM_DISTRITO_XDISTRITO").data("kendoComboBox").value('');

                    var multiselect = $("#CT_GENM_DISTRITO_XDISTRITO").data("kendoComboBox");
                    console.log(lDistrito);
                    multiselect.setDataSource(lDistrito);
                }

                desbloqObject();
            }
        }).fail(function (jqxhr, textStatus, error) {
            var err = textStatus + ', ' + error;
            desbloqObject();
        });
    }

}

function onSelectTipoLugar(e) {
    var dataItem = this.dataItem(e.item);
    if (dataItem.value != "" && dataItem.value != null) {
        changeTipoLugar(dataItem.value);
    }
}

function changeTipoLugar(valor) {
    $(".cbTipoLugar").hide();
    if ($("#ValAerodromo").val() == valor) {
        $("#DivAerodromo").show();
    }
    if ($("#ValHelipuerto").val() == valor) {
        $("#DivHelipuerto").show();
    }
    if ($("#ValUbigeo").val() == valor) {
        $("#DivUbigeo").show();
    }
}

function changeTipoInspeccion(valor) {
    EliminarComboTipoLuegar();
    var multiselect = $("#CT_MAE_TIPO_LUEGAR_DS_XTIPO_LUGAR_DS").data("kendoComboBox");


    $("#DivHelipuertoInicio").hide();
    $("#DivAerodromoInicio").hide();
    $("#DivHelipuertoFin").hide();
    $("#DivAerodromoFin").hide();
    $("#DivDepartamento").hide();
    $("#DivProvincia").hide();
    $("#DivDistrito").hide();
    $("#DivPais").hide();
    $("#DivCiudad").hide();
    $("#DivMatricula").hide();
    $("#DivTipoLugar").hide();

    var tipo_inspeccion = valor;

    $("#DivMatricula").show();
    $("#DivTipoLugar").show();
    $("#lblTipoLugar").addClass("asterisco");
    $("#lblAerodromoInicio").addClass("asterisco");
    $("#lblAerodromoFin").addClass("asterisco");
    $("#lblHelipuertoInicio").addClass("asterisco");
    $("#lblHelipuertoFin").addClass("asterisco");
    $("#lblDepartamento").addClass("asterisco");
    $("#lblProvincia").addClass("asterisco");
    $("#lblDistrito").addClass("asterisco");
    $("#lblPais").addClass("asterisco");
    $("#lblCiudad").addClass("asterisco");

    LimpiarTipoinspeccion(valor);

}

function LimpiarTipoinspeccion(idtipoinspeccion) {
    // alert(idtipoinspeccion)
    $("#XMATRICULA").data("kendoComboBox").value('');
    $("#CT_MAE_TIPO_LUEGAR_DS_XTIPO_LUGAR_DS").data("kendoComboBox").value('');

    $("#CT_GENM_PAIS_XPAIS").data("kendoComboBox").value('');
    $("#CT_GENM_CIUDAD_XCIUDAD").data("kendoComboBox").value('');


    $("#XDEPARTAMENTO").data("kendoComboBox").value('');
    $("#CT_GENM_PROVINCIA_XPROVINCIA").data("kendoComboBox").value('');
    $("#CT_GENM_DISTRITO_XDISTRITO").data("kendoComboBox").value('');

    $("#CT_GENM_HELIPUERTO_XHELIPUERTO").data("kendoComboBox").value('');
    $("#XHELIPUERTO_FIN").data("kendoComboBox").value('');

    $("#CT_MAE_AERODROMO_XAERODROMO").data("kendoComboBox").value('');
    $("#XAERODROMO_FIN").data("kendoComboBox").value('');

}

function EliminarComboTipoLuegar() {

    var multiselect = $("#CT_MAE_TIPO_LUEGAR_DS_XTIPO_LUGAR_DS").data("kendoComboBox");
    multiselect.setDataSource([]);

    var list = [
        { value: $("#XCB_ID_HELIPUERTO").val(), text: 'HELIPUERTO' },
        { value: $("#XCB_ID_AERODROMO").val(), text: 'AERODROMO' },
        { value: $("#XCB_ID_UBIGEO").val(), text: 'UBIGEO NACIONAL' },
        { value: $("#XCB_ID_LUGAR_EXTRANJERO").val(), text: 'LUGAR DEL EXTRANJERO' }
    ];


    $("#CT_GENM_DISTRITO_XDISTRITO").data("kendoComboBox").value('');

    console.log(list);
    multiselect.setDataSource(list);


}


function ConsultaDiscrepancia() {
    if ($("#XINSPECCION").val().trim().length > 0) {
        $.ajax({
            datatype: 'json',
            contentType: "application/json",
            url: '/EvaluacionInsp/ListarObservaciones',
            type: 'POST',
            data: JSON.stringify({ inspeccion: $("#XINSPECCION").val().trim() }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                console.log(data);

                gridDiscrepancias(data.l_Discrepancias);

                desbloqObject();


            }
        }).fail(function (jqxhr, textStatus, error) {
            var err = textStatus + ', ' + error;
            console.log("Request Failed: " + err);
            desbloqObject();
        });
    }
}


function gridDiscrepancias(data) {

    var grid = $("#gridDiscrepancia").kendoGrid({
        resizable: true,
        scrollable: true,
        columnResizeHandleWidth: 10,
        height: "150px",
        dataSource: {
            data: data,
            schema: {
                model: {
                    id: "XDISCREPANCIA",
                    fields: {
                        XDISCREPANCIA: { editable: false, nullable: true }
                    }
                }
            }
        },
        selectable: "simple",
        columns: [
            {
                field: "XDISCREPANCIA",
                title: "ID_DISCREPANCIA",
                hidden: true
            }, {
                field: "ORDEN",
                width: 20,
                title: "Nº"
            }, {
                field: "OBSERVACION_RESUMEN",
                width: 200,
                title: "OBSERVACIÓN",
                attributes: {
                    style: "text-align: justify; font-size: 10px"
                }
            }, {
                template: "<a class='k-button k-button-icontext k-grid-cancel' ><span class='k-icon k-cancel'></span>Eliminar</a>",
                width: 40
            }
        ]

    }).data("kendoGrid");

    

}