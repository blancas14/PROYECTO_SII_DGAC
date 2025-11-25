var l_T_Genm_Fabricante = [];
var l_Genm_Posicion_Motor = [];
var l_Genm_Posicion_Helice = [];
var l_Genm_Posicion_Helicoptero = [];
var l_T_Mae_Tipo_Helicoptero = [];
var l_T_Mae_Componente = [];
var l_T_Genm_Modelo_Motor = [];
var l_T_Genm_Modelo_Helice = [];
var l_T_Genm_Modelo_Helicoptero = [];
var l_T_Mae_Codigo_Ata = [];
var l_T_Mae_Sub_Codigo_Ata = [];
var maxLength = 3800;

$(document).ready(function () {

    ajaxComponente();
    

    $("#FECH_REGISTRO").kendoDatePicker();

    if ($("#FECH_REGISTRO").data("kendoDatePicker").value() == null || $("#FECH_REGISTRO").val() == "01/01/1900")
    {
        $("#FECH_REGISTRO").data("kendoDatePicker").value("");
        $("#FECH_REGISTRO").val('');
    }
   
    $(".clshora").autoNumeric('init', { vMin: 0, vMax: 9999999999999999999999999, aSep: '' });
    $(".clsminuto").autoNumeric('init', { vMin: 0, vMax: 59, aSep: '' });
    $(".clsciclo").autoNumeric('init', { vMin: 0, vMax: 9999999999999999999999999, aSep: '' });


    $('#datetimepickerHora').clockpicker();

    $("#XID_PERSONA_JURIDICA").kendoComboBox({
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

    $("#XID_TIPO_AERONAVE_PA").kendoComboBox({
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
                if ($.trim($("#XID_TIPO_AERONAVE_PA").data("kendoComboBox").value()) != 0 && $("#XID_TIPO_AERONAVE_PA").data("kendoComboBox").value() != null) {
                    if ($.trim($("#XID_FABRICANTE_PA").data("kendoComboBox").value()) != "" && $("#XID_FABRICANTE_PA").data("kendoComboBox").value() != null) {
                        $.ajax({
                            datatype: 'json',
                            url: '/AeronavePADM/datoTipoModelo',
                            type: 'POST',
                            contentType: "application/json",
                            data: JSON.stringify({
                                XTIPOMODELO: $.trim($("#XID_TIPO_AERONAVE_PA").data("kendoComboBox").value()),
                                XFABRICANTE: $.trim($("#XID_FABRICANTE_PA").data("kendoComboBox").value())
                            }),
                            beforeSend: function () {
                                bloquoteObject();
                            },
                            success: function (data) {

                                if (!data.rpta) {
                                    errorAddModelo("divErrorTab1", "ulListaErrorTab1", data.errores);
                                } else {
                                    var l_Genm_Correccion_PA = data.l_Genm_Correccion_PA;

                                    var lModelo = [];
                                    var multiselectModelo = $("#XID_MODELO_PA").data("kendoComboBox");
                                    multiselectModelo.setDataSource(lModelo);
                                    multiselectModelo.value([]);

                                    lModelo.push({
                                        value: 0,
                                        text: ""
                                    });

                                    $.each(l_Genm_Correccion_PA, function (index, value) {
                                        var oModelo = {
                                            value: value.XTIPOMODELOPA,
                                            text: value.DESCRIPCION
                                        }
                                        lModelo.push(oModelo);
                                    });
                                    var multiselect = $("#XID_MODELO_PA").data("kendoComboBox");
                                    multiselect.setDataSource(lModelo);
                                    multiselectModelo.value([]);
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
        },
    });
    
    $("#XID_FABRICANTE_PA").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function (e) {
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
            else {
                if ($.trim($("#XID_TIPO_AERONAVE_PA").data("kendoComboBox").value()) != 0 && $("#XID_TIPO_AERONAVE_PA").data("kendoComboBox").value() != null) {
                    if ($.trim($("#XID_FABRICANTE_PA").data("kendoComboBox").value()) != "" && $("#XID_FABRICANTE_PA").data("kendoComboBox").value() != null) {
                        $.ajax({
                            datatype: 'json',
                            url: '/AeronavePADM/datoTipoModelo',
                            type: 'POST',
                            contentType: "application/json",
                            data: JSON.stringify({
                                XTIPOMODELO: $.trim($("#XID_TIPO_AERONAVE_PA").data("kendoComboBox").value()),
                                XFABRICANTE: $.trim($("#XID_FABRICANTE_PA").data("kendoComboBox").value())
                            }),
                            beforeSend: function () {
                                bloquoteObject();
                            },
                            success: function (data) {

                                if (!data.rpta) {
                                    errorAddModelo("divErrorTab1", "ulListaErrorTab1", data.errores);
                                } else {
                                    var l_Genm_Correccion_PA = data.l_Genm_Correccion_PA;

                                    var lModelo = [];
                                    var multiselectModelo = $("#XID_MODELO_PA").data("kendoComboBox");
                                    multiselectModelo.setDataSource(lModelo);
                                    multiselectModelo.value([]);

                                    lModelo.push({
                                        value: 0,
                                        text: ""
                                    });
                                    
                                    $.each(l_Genm_Correccion_PA, function (index, value) {
                                        var oModelo = {
                                            value: value.XTIPOMODELOPA,
                                            text: value.DESCRIPCION
                                        }
                                        lModelo.push(oModelo);
                                    });
                                    var multiselect = $("#XID_MODELO_PA").data("kendoComboBox");
                                    multiselect.setDataSource(lModelo);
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
        },
    });

    $("#XID_MODELO_PA").kendoComboBox({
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

    $("#XMATRICULA").kendoDropDownList({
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
                if ($.trim($("#XMATRICULA").data("kendoDropDownList").value()) != 0 && $("#XMATRICULA").data("kendoDropDownList").value() != null)
                {

                    $.ajax({
                        datatype: 'json',
                        url: '/InfoDificultadServicio/DatosAeronave',
                        type: 'POST',
                        contentType: "application/json",
                        data: JSON.stringify({
                            Index: $("#XMATRICULA").data("kendoDropDownList").value()
                        }),
                        beforeSend: function () {
                            bloquoteObject();
                        },
                        success: function (data) {
                            if (!data.rpta) {
                                errorAddModelo("divErrorTab1", "ulListaErrorTab1", data.errores);
                            } else {
                                //campos aeronave
                                $("#MATRICULA").val($("#XMATRICULA").data("kendoDropDownList").text());
                                $("#NUMERO_SERIE").val(data.var_Numero_Serie);
                                $("#XID_PERSONA_JURIDICA").data("kendoComboBox").value(data.var_Id_Persona_Juridica);
                                $("#XID_TIPO_AERONAVE_PA").data("kendoComboBox").value(data.var_Id_Tipo_Aeronave);
                                $("#XID_FABRICANTE_PA").data("kendoComboBox").value(data.var_Id_Fabricante);

                                l_T_Genm_Fabricante = data.l_T_Genm_Fabricante;

                                var l_T_GENM_MODELO = data.l_Mae_Tipo_Modelo;

                                //Modelo Aeronave
                                var lObjetoModeloAeronave = [];
                                var multiselectModelo = $("#XID_MODELO_PA").data("kendoComboBox");
                                multiselectModelo.setDataSource(lObjetoModeloAeronave);
                                multiselectModelo.value([]);

                                lObjetoModeloAeronave.push({
                                    value: 0,
                                    text: ""
                                });

                                $.each(l_T_GENM_MODELO, function (index, value) {
                                    var Objeto = {
                                        value: value.XTIPOMODELOPA,
                                        text: value.DESCRIPCION
                                    }
                                    lObjetoModeloAeronave.push(Objeto);
                                });
                                var multiselect = $("#XID_MODELO_PA").data("kendoComboBox");
                                multiselect.setDataSource(lObjetoModeloAeronave);
                                multiselect.value(data.var_Id_Modelo);


                                //Carga Motor
                                $("#gridDataMotores").html(data.StrMotor);
                                l_Genm_Posicion_Motor = data.l_Genm_Posicion_Motor;
                                l_T_Genm_Modelo_Motor = data.l_T_Genm_Modelo_Motor;

                                //Carga Helice
                                $("#gridDataHelices").html(data.StrHelice);
                                l_Genm_Posicion_Helice = data.l_Genm_Posicion_Helice;
                                l_T_Genm_Modelo_Helice = data.l_T_Genm_Modelo_Helice;

                                //Carga Helicoptero
                                $("#gridDataHelicoptero").html(data.StrHelicoptero);
                                l_Genm_Posicion_Helicoptero = data.l_Genm_Posicion_Helicoptero;
                                l_T_Mae_Tipo_Helicoptero = data.l_T_Mae_Tipo_Helicoptero
                                l_T_Genm_Modelo_Helicoptero = data.l_T_Genm_Modelo_Helicoptero

                                //valida campos                        
                                $(".clshora").autoNumeric('init', { vMin: 0, vMax: 9999999999999999999999999, aSep: '' });
                                $(".clsminuto").autoNumeric('init', { vMin: 0, vMax: 59, aSep: '' });
                                $(".clsciclo").autoNumeric('init', { vMin: 0, vMax: 9999999999999999999999999, aSep: '' });

                                $(".micomboposmot").kendoComboBox();
                                $(".micombofabmot").kendoComboBox();
                                $(".micombomodmot").kendoComboBox();

                                $(".micomboposheli").kendoComboBox();
                                $(".micombofabheli").kendoComboBox();
                                $(".micombomodheli").kendoComboBox();

                                $(".micomboposhelicop").kendoComboBox();
                                $(".micombofabhelicop").kendoComboBox();
                                $(".micombomodhelicop").kendoComboBox();


                                $("#divDatosAeronave").show();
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


    $('#MATRICULAx').typeahead({
        source: function (query, process) {

            $("#XMATRICULA").val('');

            return $.ajax({
                datatype: 'json',
                url: '/InfoDificultadServicio/ListaMatricula',
                type: 'GET',
                contentType: "application/json",
                data: { filtro: query },
                beforeSend: function () {
                    $("#span_consulta").show();
                },
                success: function (data) {
                    $("#span_consulta").hide();
                    var dato = [];
                    $.each(data.l_Autocomplete, function (index, item) {
                        dato.push({
                            label: item.label,
                            value: item.value
                        });

                    });
                    return process(dato);
                }
            });

        },
        displayText: function (item) { return item.label; },
        afterSelect: function (item) {
            
            //console.log(item.value);
            
            //$("#XMATRICULA").val(item.value);

            $.ajax({
                datatype: 'json',
                url: '/InfoDificultadServicio/DatosAeronave',
                type: 'POST',
                contentType: "application/json",
                data: JSON.stringify({
                    Index: item.value
                }),
                beforeSend: function () {
                    bloquoteObject();
                },
                success: function (data) {
                    if (!data.rpta) {
                        errorAddModelo("divErrorTab1", "ulListaErrorTab1", data.errores);
                    } else {
                        //campos aeronave
                        $("#NUMERO_SERIE").val(data.var_Numero_Serie);
                        $("#XID_PERSONA_JURIDICA").data("kendoComboBox").value(data.var_Id_Persona_Juridica);
                        $("#XID_TIPO_AERONAVE_PA").data("kendoComboBox").value(data.var_Id_Tipo_Aeronave);
                        $("#XID_FABRICANTE_PA").data("kendoComboBox").value(data.var_Id_Fabricante);
                        
                        l_T_Genm_Fabricante = data.l_T_Genm_Fabricante;

                        var l_T_GENM_MODELO = data.l_Mae_Tipo_Modelo;

                        //Modelo Aeronave
                        var lObjetoModeloAeronave = [];
                        var multiselectModelo = $("#XID_MODELO_PA").data("kendoComboBox");
                        multiselectModelo.setDataSource(lObjetoModeloAeronave);
                        multiselectModelo.value([]);

                        lObjetoModeloAeronave.push({
                            value: 0,
                            text: ""
                        });

                        $.each(l_T_GENM_MODELO, function (index, value) {
                            var Objeto = {
                                value: value.XTIPOMODELOPA,
                                text: value.DESCRIPCION
                            }
                            lObjetoModeloAeronave.push(Objeto);
                        });
                        var multiselect = $("#XID_MODELO_PA").data("kendoComboBox");
                        multiselect.setDataSource(lObjetoModeloAeronave);
                        multiselect.value(data.var_Id_Modelo);

                        
                        //Carga Motor
                        $("#gridDataMotores").html(data.StrMotor);
                        l_Genm_Posicion_Motor = data.l_Genm_Posicion_Motor;
                        l_T_Genm_Modelo_Motor = data.l_T_Genm_Modelo_Motor;

                        //Carga Helice
                        $("#gridDataHelices").html(data.StrHelice);
                        l_Genm_Posicion_Helice = data.l_Genm_Posicion_Helice;
                        l_T_Genm_Modelo_Helice = data.l_T_Genm_Modelo_Helice;

                        //Carga Helicoptero
                        $("#gridDataHelicoptero").html(data.StrHelicoptero);
                        l_Genm_Posicion_Helicoptero = data.l_Genm_Posicion_Helicoptero;
                        l_T_Mae_Tipo_Helicoptero = data.l_T_Mae_Tipo_Helicoptero
                        l_T_Genm_Modelo_Helicoptero = data.l_T_Genm_Modelo_Helicoptero

                        //valida campos                        
                        $(".clshora").autoNumeric('init', { vMin: 0, vMax: 9999999999999999999999999, aSep: '' });
                        $(".clsminuto").autoNumeric('init', { vMin: 0, vMax: 59, aSep: '' });
                        $(".clsciclo").autoNumeric('init', { vMin: 0, vMax: 9999999999999999999999999, aSep: '' });
                        
                        $(".micomboposmot").kendoComboBox();
                        $(".micombofabmot").kendoComboBox();
                        $(".micombomodmot").kendoComboBox();

                        $(".micomboposheli").kendoComboBox();
                        $(".micombofabheli").kendoComboBox();
                        $(".micombomodheli").kendoComboBox();

                        $(".micomboposhelicop").kendoComboBox();
                        $(".micombofabhelicop").kendoComboBox();
                        $(".micombomodhelicop").kendoComboBox();
                        

                        $("#divDatosAeronave").show();
                    }
                    desbloqObject();
                }

            }).fail(function (jqxhr, textStatus, error) {
                var err = textStatus + ', ' + error;
                desbloqObject();
            });
            

        }
    });

    $("#XID_ORIGEN_IDS").kendoComboBox({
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

    $("#XID_DESTINO_IDS").kendoComboBox({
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

    $("#XID_FUNCIONAMIENTO_IDS").kendoComboBox({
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

    $("#XID_SITUACION_IDS").kendoComboBox({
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

    $("#T_GENM_SUCESO_AERONAVE_IDS_XID_CAUSA_FALLO_IDS").kendoComboBox({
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

    $("#T_GENM_ACCION_CORRECTIVA_IDS_XID_CARGO_IDS").kendoComboBox({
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
            else {
                if ($.trim($("#T_GENM_ACCION_CORRECTIVA_IDS_XID_CARGO_IDS").data("kendoComboBox").value()) != 0 && $("#T_GENM_ACCION_CORRECTIVA_IDS_XID_CARGO_IDS").data("kendoComboBox").value() != null) {
                    if ($("#T_GENM_ACCION_CORRECTIVA_IDS_XID_CARGO_IDS").data("kendoComboBox").value() == $("#FLG_CARGO").val()) {
                        $("#divNombreCorrec").hide();
                        $("#divOmaCorrec").show();

                        $("#T_GENM_ACCION_CORRECTIVA_IDS_XID_PERSONA_JURIDICA").data("kendoComboBox").value("");
                        $("#T_GENM_ACCION_CORRECTIVA_IDS_NOMBRE").val('');
                        $("#T_GENM_ACCION_CORRECTIVA_IDS_CERTIFICADO").val('');
                        $("#T_GENM_ACCION_CORRECTIVA_IDS_NRO_LICENCIA").val('');
                        $("#T_GENM_ACCION_CORRECTIVA_IDS_CERTIFICADO").toggleEnable();
                        $("#T_GENM_ACCION_CORRECTIVA_IDS_NRO_LICENCIA").toggleDisable();
                    } else {
                        $("#divNombreCorrec").show();
                        $("#divOmaCorrec").hide();

                        $("#T_GENM_ACCION_CORRECTIVA_IDS_XID_PERSONA_JURIDICA").data("kendoComboBox").value("");
                        $("#T_GENM_ACCION_CORRECTIVA_IDS_NOMBRE").val('');
                        $("#T_GENM_ACCION_CORRECTIVA_IDS_CERTIFICADO").val('');
                        $("#T_GENM_ACCION_CORRECTIVA_IDS_NRO_LICENCIA").val('');
                        $("#T_GENM_ACCION_CORRECTIVA_IDS_CERTIFICADO").toggleDisable();
                        $("#T_GENM_ACCION_CORRECTIVA_IDS_NRO_LICENCIA").toggleEnable();

                    }
                    
                }
            }
        },
    });

    $("#T_GENM_ACCION_CORRECTIVA_IDS_XID_PERSONA_JURIDICA").kendoComboBox({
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
                if ($.trim($("#T_GENM_ACCION_CORRECTIVA_IDS_XID_PERSONA_JURIDICA").data("kendoComboBox").value()) != 0 && $("#T_GENM_ACCION_CORRECTIVA_IDS_XID_PERSONA_JURIDICA").data("kendoComboBox").value() != null) {
                    var array = $("#T_GENM_ACCION_CORRECTIVA_IDS_XID_PERSONA_JURIDICA").data("kendoComboBox").value().split('^');
                    console.log(array[1]);
                    $("#T_GENM_ACCION_CORRECTIVA_IDS_CERTIFICADO").val(array[1]);

                }
            }
        },
    });

    $("#T_GENM_ACCION_CORRECTIVA_IDS_XID_SITUACION_IDS").kendoComboBox({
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
                
                if ($.trim($("#T_GENM_ACCION_CORRECTIVA_IDS_XID_SITUACION_IDS").data("kendoComboBox").value()) != 0 && $("#T_GENM_ACCION_CORRECTIVA_IDS_XID_SITUACION_IDS").data("kendoComboBox").value() != null)
                {

                    if ($("#T_GENM_ACCION_CORRECTIVA_IDS_XID_SITUACION_IDS").data("kendoComboBox").value() == $("#FLG_SITUACION").val())
                    {
                        $("#DivComponenteCorrectiva").show();
                    }
                    else
                    {
                        $("#DivComponenteCorrectiva").hide();
                    }
                }
                
            }
        },
    });

    $("#T_GENM_ACCION_PREVENTIVA_IDS_XID_CARGO_IDS").kendoComboBox({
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
            else {
                if ($.trim($("#T_GENM_ACCION_PREVENTIVA_IDS_XID_CARGO_IDS").data("kendoComboBox").value()) != 0 && $("#T_GENM_ACCION_PREVENTIVA_IDS_XID_CARGO_IDS").data("kendoComboBox").value() != null) {

                    if ($("#T_GENM_ACCION_PREVENTIVA_IDS_XID_CARGO_IDS").data("kendoComboBox").value() == $("#FLG_CARGO").val()) {
                        $("#divNombrePreven").hide();
                        $("#divOmaPreven").show();

                        $("#T_GENM_ACCION_PREVENTIVA_IDS_XID_PERSONA_JURIDICA").data("kendoComboBox").value("");
                        $("#T_GENM_ACCION_PREVENTIVA_IDS_NOMBRE").val('');
                        $("#T_GENM_ACCION_PREVENTIVA_IDS_CERTIFICADO").val('');
                        $("#T_GENM_ACCION_PREVENTIVA_IDS_NRO_LICENCIA").val('');
                        $("#T_GENM_ACCION_PREVENTIVA_IDS_CERTIFICADO").toggleEnable();
                        $("#T_GENM_ACCION_PREVENTIVA_IDS_NRO_LICENCIA").toggleDisable();
                        
                    } else {
                        $("#divNombrePreven").show();
                        $("#divOmaPreven").hide();

                        $("#T_GENM_ACCION_PREVENTIVA_IDS_XID_PERSONA_JURIDICA").data("kendoComboBox").value("");
                        $("#T_GENM_ACCION_PREVENTIVA_IDS_NOMBRE").val('');
                        $("#T_GENM_ACCION_PREVENTIVA_IDS_CERTIFICADO").val('');
                        $("#T_GENM_ACCION_PREVENTIVA_IDS_NRO_LICENCIA").val('');
                        $("#T_GENM_ACCION_PREVENTIVA_IDS_CERTIFICADO").toggleDisable();
                        $("#T_GENM_ACCION_PREVENTIVA_IDS_NRO_LICENCIA").toggleEnable();
                    }

                }
            }
        },
    });

    $("#T_GENM_ACCION_PREVENTIVA_IDS_XID_PERSONA_JURIDICA").kendoComboBox({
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
                if ($.trim($("#T_GENM_ACCION_PREVENTIVA_IDS_XID_PERSONA_JURIDICA").data("kendoComboBox").value()) != 0 && $("#T_GENM_ACCION_PREVENTIVA_IDS_XID_PERSONA_JURIDICA").data("kendoComboBox").value() != null)
                {
                    var array = $("#T_GENM_ACCION_PREVENTIVA_IDS_XID_PERSONA_JURIDICA").data("kendoComboBox").value().split('^');
                    console.log(array[1]);
                    $("#T_GENM_ACCION_PREVENTIVA_IDS_CERTIFICADO").val(array[1]);

                }
                

            }
        },
    });
    

  $('a[data-toggle="tab"]').on('click', function () {
        if ($(this).parent('li').hasClass('disabled')) {
            return false;
        };
  });

  $(".tabNext").click(function () {
      
      var valid = $(this).attr("valida-dato");
      var flgNext = true;
      
      switch (valid) {
          case 'general':             
            if (validGeneral()) {
                saveGeneral();
            }
            break;
          case 'suceso':              
            if (validSuceso()) {
                saveSuceso();
            }
            break;        
          case 'correctiva':             
            if (validCorrectiva()) {
                saveCorrectiva();
            }
            break;
      }
      
  });

  $(".tabBack").click(function () {
      var back = $(this).attr("back-tab");
      switch (back) {
          case 'general':
              $("#tab1").removeClass('disabled').addClass('active');
              $("#tab2").removeClass('active').addClass('disabled');
              $("#rpt1").addClass('active');
              $("#rpt2").removeClass('active');
              break;
          case 'suceso':              
              $("#tab2").removeClass('disabled').addClass('active');
              $("#tab3").removeClass('active').addClass('disabled');
              $("#rpt2").addClass('active');
              $("#rpt3").removeClass('active');
              break;
          case 'correctiva':
              $("#tab3").removeClass('disabled').addClass('active');
              $("#tab4").removeClass('active').addClass('disabled');
              $("#rpt3").addClass('active');
              $("#rpt4").removeClass('active');
              break;
      }
      
  });

  if ($("#XID_AERONAVE_IDS").val() == "")
  {
      
  } else {
      $("#MATRICULA").toggleDisable();
      datosTablas();

      if ($("#T_GENM_ACCION_CORRECTIVA_IDS_XID_CARGO_IDS").data("kendoComboBox").value() == $("#FLG_CARGO").val()) {
          $("#divNombreCorrec").hide();
          $("#divOmaCorrec").show();

          $("#T_GENM_ACCION_CORRECTIVA_IDS_CERTIFICADO").toggleEnable();
          $("#T_GENM_ACCION_CORRECTIVA_IDS_NRO_LICENCIA").toggleDisable();
      } else {
          $("#divNombreCorrec").show();
          $("#divOmaCorrec").hide();

          $("#T_GENM_ACCION_CORRECTIVA_IDS_CERTIFICADO").toggleDisable();
          $("#T_GENM_ACCION_CORRECTIVA_IDS_NRO_LICENCIA").toggleEnable();

      }

      if ($("#T_GENM_ACCION_PREVENTIVA_IDS_XID_CARGO_IDS").data("kendoComboBox").value() == $("#FLG_CARGO").val()) {
          $("#divNombrePreven").hide();
          $("#divOmaPreven").show();

          $("#T_GENM_ACCION_PREVENTIVA_IDS_CERTIFICADO").toggleEnable();
          $("#T_GENM_ACCION_PREVENTIVA_IDS_NRO_LICENCIA").toggleDisable();

      } else {
          $("#divNombrePreven").show();
          $("#divOmaPreven").hide();

          $("#T_GENM_ACCION_PREVENTIVA_IDS_CERTIFICADO").toggleDisable();
          $("#T_GENM_ACCION_PREVENTIVA_IDS_NRO_LICENCIA").toggleEnable();
      }

      
      $("#divDatosAeronave").show();
  }



    $("#btnNextTab1").click(function () {

        $("#tab1").removeClass('active').addClass('disabled');
        $("#tab2").removeClass('disabled').addClass('active');
        $("#rpt1").removeClass('active');
        $("#rpt2").addClass('active');
    });

    $("#btnPrevtTab2").click(function () {

        $("#tab1").removeClass('disabled').addClass('active');
        $("#tab2").removeClass('active').addClass('disabled');
        $("#rpt1").addClass('active');
        $("#rpt2").removeClass('active');

    });


    $("#btnNextTab2").click(function () {

        $("#tab2").removeClass('active').addClass('disabled');
        $("#tab3").removeClass('disabled').addClass('active');
        $("#rpt2").removeClass('active');
        $("#rpt3").addClass('active');
        
    });

    $("#btnPrevtTab3").click(function () {

        $("#tab2").removeClass('disabled').addClass('active');
        $("#tab3").removeClass('active').addClass('disabled');
        $("#rpt2").addClass('active');
        $("#rpt3").removeClass('active');

    });


    $("#btnNextTab3").click(function () {

        $("#tab3").removeClass('active').addClass('disabled');
        $("#tab4").removeClass('disabled').addClass('active');
        $("#rpt3").removeClass('active');
        $("#rpt4").addClass('active');

    });

    $("#btnPrevTab4").click(function () {

        $("#tab3").removeClass('disabled').addClass('active');
        $("#tab4").removeClass('active').addClass('disabled');
        $("#rpt3").addClass('active');
        $("#rpt4").removeClass('active');

    });


    $("#addMotorAeronave").click(function () {
        actionRegMotor();
    });
    
    $("#addHeliceAeronave").click(function () {
        actionRegHelice();
    });

    $("#addHelicopteroAeronave").click(function () {
        actionRegHelicoptero();
    });

    $("#addComponenteAeronave").click(function () {
        actionRegComponente();
    });

    $("#addComponenteAeronaveCorrectiva").click(function () {
        actionRegComponenteCorrectiva();
    });


    $("#btnGuardarAeronave").click(function () {
        if (validPreventiva()) {

            var objCondicionAjax = [];

            $("#tblDefecto tr.recorrerfila").each(function (index, element) {

                var ident = $(this).attr("identificador");                
                var dataCondicion = {
                    XID_CONDICION_AERONAVE_IDS: $("#XID_CONDICION_AERONAVE_IDS_" + ident).val(),
                    XID_CONDICION_IDS: $(element).find("#XID_CONDICION_IDS_" + ident).val(),
                    XID_SITUACION_IDS: $(element).find("#XID_SITUACION_IDS_" + ident + "  option:selected").val()
                }

                objCondicionAjax.push(dataCondicion);
            });

            var objPreventiva = {
                XID_ACCION_PREVENTIVA_IDS: $("#T_GENM_ACCION_PREVENTIVA_IDS_XID_ACCION_PREVENTIVA_IDS").val(),
                XID_CARGO_IDS: $("#T_GENM_ACCION_PREVENTIVA_IDS_XID_CARGO_IDS").data("kendoComboBox").value(),
                NRO_LICENCIA: $("#T_GENM_ACCION_PREVENTIVA_IDS_NRO_LICENCIA").val(),
                CERTIFICADO: $("#T_GENM_ACCION_PREVENTIVA_IDS_CERTIFICADO").val(),
                NOMBRE: $("#T_GENM_ACCION_PREVENTIVA_IDS_NOMBRE").val(),
                OBS_PREVENTIVA_1: $("#T_GENM_ACCION_PREVENTIVA_IDS_OBS_PREVENTIVA_1").val(),
                XID_PERSONA_JURIDICA: $("#T_GENM_ACCION_PREVENTIVA_IDS_XID_PERSONA_JURIDICA").val()
            }

            console.log(objCondicionAjax);
            console.log(objPreventiva);

            
            $.ajax({
                datatype: 'json',
                url: '/InfoDificultadServicio/SavePreventiva',
                type: 'POST',
                contentType: "application/json",
                data: JSON.stringify({
                    ListCondicion: objCondicionAjax,
                    objPreventiva: objPreventiva,
                    objAeronaveIDS: $("#XID_AERONAVE_IDS").val()
                }),
                beforeSend: function () {
                    bloquoteObject();
                },
                success: function (data) {
                    if (!data.rpta) {
                        errorAddModelo("divErrorTabPreventiva", "ulListaErrorTabPreventiva", data.errores);
                    } else {
                        bootbox.alert("El registro de la aeronave esta completo!", function () {
                            window.location = "/ConsultaAeronaveIDS/Index";
                        });
                    }
                    desbloqObject();
                }
            }).fail(function (jqxhr, textStatus, error) {
                var err = textStatus + ', ' + error;
                desbloqObject();
            });
            
        }
    });

    $('#T_GENM_SUCESO_AERONAVE_IDS_OBS_SUCESO_1').keyup(function () {
        var length = $(this).val().length;
        var length = maxLength - length;
        $('#charsSuceso').text(length + ' caracteres restantes');
    });       
    
    $('#T_GENM_ACCION_CORRECTIVA_IDS_OBS_CORRECTIVA_1').keyup(function () {
        var length = $(this).val().length;
        var length = maxLength - length;
        $('#charsCorrectiva').text(length + ' caracteres restantes');
    });

    $('#T_GENM_ACCION_PREVENTIVA_IDS_OBS_PREVENTIVA_1').keyup(function () {
        var length = $(this).val().length;
        var length = maxLength - length;
        $('#charsPreventiva').text(length + ' caracteres restantes');
    });

   
});






function actionRegMotor()
{

    var objMotorAjax = [];

    $("#tblMotor tr.recorrerfila").each(function (index, element) {

        var ident = $(this).attr("identificador");

        var dataMotor = {
            XID_AERONAVE_IDS: $("#XID_AERONAVE_IDS").val(),
            XID_MOTOR_AERONAVE_IDS: $(element).find("#XID_MOTOR_AERONAVE_IDS_" + ident).val(),
            ID_POSICION_MOTOR_PA: $(element).find("#ID_POSICION_MOTOR_" + ident + "  option:selected").val(),
            NUMERO_SERIE: $(element).find("#NUMERO_SERIE_MOTOR_" + ident).val(),
            XID_FABRICANTE_PA: $(element).find(".sltchangefabricantemot_" + ident + "  option:selected").val(),
            XID_MODELO_PA: $(element).find(".sltchangemodelomot_" + ident + "  option:selected").val(),
            TSN_HORA: $(element).find("#TSN_HORA_MOTOR_" + ident).val(),
            TSN_MINUTO: $(element).find("#TSN_MINUTO_MOTOR_" + ident).val(),
            TSN_CICLOS: $(element).find("#TSN_CICLO_MOTOR_" + ident).val(),
            TSO_HORA: $(element).find("#TSO_HORA_MOTOR_" + ident).val(),
            TSO_MINUTO: $(element).find("#TSO_MINUTO_MOTOR_" + ident).val(),
            TSO_CICLOS: $(element).find("#TSO_CICLO_MOTOR_" + ident).val()
        }

        objMotorAjax.push(dataMotor);
    });

    $("#tblMotor tr.recorrerfila").remove();

    $.each(objMotorAjax, function (index, item) {

        var nFilas = $("#tblMotor tr").length - 1;


        var combopos = '<select class="form-control micomboposmot sltchangeposmot_' + nFilas + '" id="ID_POSICION_MOTOR_' + nFilas + '" name="ID_POSICION_MOTOR_' + nFilas + '" >';
        combopos += "<option value='0'>[SELECCIONE]</option>";
        $.each(l_Genm_Posicion_Motor, function (key, value) {
            if (item.ID_POSICION_MOTOR_PA == value.ID_POSICION_MOTOR_PA) {
                combopos += "<option value='" + value.ID_POSICION_MOTOR_PA + "' selected='selected' >" + value.DESCRIPCION_POSICION + "</option>";
            } else {
                combopos += "<option value='" + value.ID_POSICION_MOTOR_PA + "'>" + value.DESCRIPCION_POSICION + "</option>";
            }

        });
        combopos += '</select>';

        var combofabri = '<select class="form-control micombofabmot sltchangefabricantemot_' + nFilas + '" id="XID_FABRICANTE_MOTOR_' + nFilas + '"  name="XID_FABRICANTE_MOTOR_' + nFilas + '" onchange="cargarComboMotor(' + nFilas + ')" >';
        combofabri += "<option value='0'>[SELECCIONE]</option>";
        $.each(l_T_Genm_Fabricante, function (key, value) {
            if (item.XID_FABRICANTE_PA == value.XFABRICANTEPA) {
                combofabri += "<option value='" + value.XFABRICANTEPA + "' selected='selected' >" + value.DESCRIPCION + "</option>";
            } else {
                combofabri += "<option value='" + value.XFABRICANTEPA + "'>" + value.DESCRIPCION + "</option>";
            }
        });
        combofabri += '</select>';

        var combomodelo = '<select class="form-control micombomodmot sltchangemodelomot_' + nFilas + '"  id="XID_MODELO_MOTOR_' + nFilas + '" name="XID_MODELO_MOTOR_' + nFilas + '" >';
        combomodelo += "<option value='0'>[SELECCIONE]</option>";
        $.each(l_T_Genm_Modelo_Motor, function (key, value) {

            if (item.XID_MODELO_PA == value.XMODELOPA) {
                combomodelo += "<option value='" + value.XMODELOPA + "' selected='selected' >" + value.DESCRIPCION + "</option>";
            } else {
                combomodelo += "<option value='" + value.XMODELOPA + "'>" + value.DESCRIPCION + "</option>";
            }

        });
        combomodelo += '</select>';

        var dataMotor = "<tr class='recorrerfila' id='filaMotor_" + nFilas + "' identificador='" + nFilas + "'    >"
            + "<td style='display:none;'><input type='text' class='form-control' id='XID_MOTOR_AERONAVE_IDS_" + nFilas + "' name='XID_MOTOR_AERONAVE_IDS_" + nFilas + "' value='" + item.XID_MOTOR_AERONAVE_IDS + "' /></td>"
            + "<td style='text-align: center;'>" + nFilas + "</td>"
            + "<td>" + combopos + "</td>"
            + "<td><input type='text' class='form-control' id='NUMERO_SERIE_MOTOR_" + nFilas + "' name='NUMERO_SERIE_MOTOR_" + nFilas + "'  value='" + item.NUMERO_SERIE + "' /></td>"
            + "<td>" + combofabri + "</td>"
            + "<td>" + combomodelo + "</td>"
            + "<td><input type='text' class='form-control clshora' id='TSN_HORA_MOTOR_" + nFilas + "' name='TSN_HORA_MOTOR_" + nFilas + "' value='" + item.TSN_HORA + "' /></td>"
            + "<td><input type='text' class='form-control clsminuto' id='TSN_MINUTO_MOTOR_" + nFilas + "' name='TSN_MINUTO_MOTOR_" + nFilas + "' value='" + item.TSN_MINUTO + "' /></td>"
            + "<td><input type='text' class='form-control clsciclo' id='TSN_CICLO_MOTOR_" + nFilas + "' name='TSN_CICLO_MOTOR_" + nFilas + "'  value='" + item.TSN_CICLOS + "' /></td>"
            + "<td><input type='text' class='form-control clshora' id='TSO_HORA_MOTOR_" + nFilas + "' name='TSO_HORA_MOTOR_" + nFilas + "' value='" + item.TSO_HORA + "' /></td>"
            + "<td><input type='text' class='form-control clsminuto' id='TSO_MINUTO_MOTOR_" + nFilas + "' name='TSO_MINUTO_MOTOR_" + nFilas + "' value='" + item.TSO_MINUTO + "' /></td>"
            + "<td><input type='text' class='form-control clsciclo' id='TSO_CICLO_MOTOR_" + nFilas + "' name='TSO_CICLO_MOTOR_" + nFilas + "' value='" + item.TSO_CICLOS + "' /></td>"
            + "<td><button type='button' id='btnEliminar' class='btn btn-default btn-xs' data-toggle='tooltip' data-placement='top' title='Eliminar Registro' onclick=eliminarfilaMotor('" + nFilas + "') > <span class='glyphicon glyphicon-trash'></span></button></td>"
            + "</tr>";

        $("#tblMotor").append(dataMotor);

        $("#ID_POSICION_MOTOR_" + nFilas).kendoComboBox({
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

        $("#XID_FABRICANTE_MOTOR_" + nFilas).kendoComboBox({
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

        $("#XID_MODELO_MOTOR_" + nFilas).kendoComboBox({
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

    });

    var nFilas = $("#tblMotor tr").length - 1;


    var combopos = '<select class="form-control micomboposmot sltchangeposmot_' + nFilas + '" id="ID_POSICION_MOTOR_' + nFilas + '" name="ID_POSICION_MOTOR_' + nFilas + '" >';
    combopos += "<option value='0'>[SELECCIONE]</option>";
    $.each(l_Genm_Posicion_Motor, function (key, value) {

        combopos += "<option value='" + value.ID_POSICION_MOTOR_PA + "'>" + value.DESCRIPCION_POSICION + "</option>";

    });
    combopos += '</select>';

    var combofabri = '<select class="form-control micombofabmot sltchangefabricantemot_' + nFilas + '" id="XID_FABRICANTE_MOTOR_' + nFilas + '"  name="XID_FABRICANTE_MOTOR_' + nFilas + '" onchange="cargarComboMotor(' + nFilas + ')" >';
    combofabri += "<option value='0'>[SELECCIONE]</option>";
    $.each(l_T_Genm_Fabricante, function (key, value) {

        combofabri += "<option value='" + value.XFABRICANTEPA + "'>" + value.DESCRIPCION + "</option>";

    });
    combofabri += '</select>';

    var combomodelo = '<select class="form-control micombomodmot sltchangemodelomot_' + nFilas + '"  id="XID_MODELO_MOTOR_' + nFilas + '" name="XID_MODELO_MOTOR_' + nFilas + '" >';
    combomodelo += "<option value='0'>[SELECCIONE]</option>";
    combomodelo += '</select>';

    var dataMotor = "<tr class='recorrerfila' id='filaMotor_" + nFilas + "' identificador='" + nFilas + "'    >"
        + "<td style='display:none;'><input type='text' class='form-control' id='XID_MOTOR_AERONAVE_IDS_" + nFilas + "' name='XID_MOTOR_AERONAVE_IDS_" + nFilas + "' /></td>"
        + "<td style='text-align: center;'>" + nFilas + "</td>"
        + "<td>" + combopos + "</td>"
        + "<td><input type='text' class='form-control' id='NUMERO_SERIE_MOTOR_" + nFilas + "' name='NUMERO_SERIE_MOTOR_" + nFilas + "'  /></td>"
        + "<td>" + combofabri + "</td>"
        + "<td>" + combomodelo + "</td>"
        + "<td><input type='text' class='form-control clshora' id='TSN_HORA_MOTOR_" + nFilas + "' name='TSN_HORA_MOTOR_" + nFilas + "' value='0' /></td>"
        + "<td><input type='text' class='form-control clsminuto' id='TSN_MINUTO_MOTOR_" + nFilas + "' name='TSN_MINUTO_MOTOR_" + nFilas + "' value='0' /></td>"
        + "<td><input type='text' class='form-control clsciclo' id='TSN_CICLO_MOTOR_" + nFilas + "' name='TSN_CICLO_MOTOR_" + nFilas + "'  value='0' /></td>"
        + "<td><input type='text' class='form-control clshora' id='TSO_HORA_MOTOR_" + nFilas + "' name='TSO_HORA_MOTOR_" + nFilas + "' value='0' /></td>"
        + "<td><input type='text' class='form-control clsminuto' id='TSO_MINUTO_MOTOR_" + nFilas + "' name='TSO_MINUTO_MOTOR_" + nFilas + "' value='0' /></td>"
        + "<td><input type='text' class='form-control clsciclo' id='TSO_CICLO_MOTOR_" + nFilas + "' name='TSO_CICLO_MOTOR_" + nFilas + "' value='0' /></td>"
        + "<td><button type='button' id='btnEliminar' class='btn btn-default btn-xs' data-toggle='tooltip' data-placement='top' title='Eliminar Registro' onclick=eliminarfilaMotor('" + nFilas + "') > <span class='glyphicon glyphicon-trash'></span></button></td>"
        +"</tr>";

    $("#tblMotor").append(dataMotor);

    $(".clshora").autoNumeric('init', { vMin: 0, vMax: 9999999999999999999999999, aSep: '' });
    $(".clsminuto").autoNumeric('init', { vMin: 0, vMax: 59, aSep: '' });
    $(".clsciclo").autoNumeric('init', { vMin: 0, vMax: 9999999999999999999999999, aSep: '' });
    
    $("#ID_POSICION_MOTOR_" + nFilas).kendoComboBox({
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

    $("#XID_FABRICANTE_MOTOR_" + nFilas).kendoComboBox({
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

    $("#XID_MODELO_MOTOR_" + nFilas).kendoComboBox({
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
    
}


function actionRegHelice() {

    var objHeliceAjax = [];

    $("#tblHelice tr.recorrerfila").each(function (index, element) {

        var ident = $(this).attr("identificador");

        var dataHelice = {
            XID_AERONAVE_IDS: $("#XID_AERONAVE_IDS").val(),
            XID_HELICE_AERONAVE_IDS: $(element).find("#XID_HELICE_AERONAVE_IDS_" + ident).val(),
            ID_POSICION_HELICES_PA: $(element).find("#ID_POSICION_HELICE_" + ident + "  option:selected").val(),
            NUMERO_SERIE: $(element).find("#NUMERO_SERIE_HELICE_" + ident).val(),
            XID_FABRICANTE_PA: $(element).find(".sltchangefabricanteheli_" + ident + "  option:selected").val(),
            XID_MODELO_PA: $(element).find(".sltchangemodeloheli_" + ident + "  option:selected").val(),
            TSN_HORA: $(element).find("#TSN_HORA_HELICE_" + ident).val(),
            TSN_MINUTO: $(element).find("#TSN_MINUTO_HELICE_" + ident).val(),
            TSN_CICLOS: $(element).find("#TSN_CICLO_HELICE_" + ident).val(),
            TSO_HORA: $(element).find("#TSO_HORA_HELICE_" + ident).val(),
            TSO_MINUTO: $(element).find("#TSO_MINUTO_HELICE_" + ident).val(),
            TSO_CICLOS: $(element).find("#TSO_CICLO_HELICE_" + ident).val()
        }

        objHeliceAjax.push(dataHelice);
    });

    $("#tblHelice tr.recorrerfila").remove();

    $.each(objHeliceAjax, function (index, item) {

        var nFilas = $("#tblHelice tr").length - 1;


        var combopos = '<select class="form-control micomboposheli sltchangeposheli_' + nFilas + '" id="ID_POSICION_HELICE_' + nFilas + '" name="ID_POSICION_HELICE_' + nFilas + '" >';
        combopos += "<option value='0'>[SELECCIONE]</option>";
        $.each(l_Genm_Posicion_Helice, function (key, value) {
            if (item.ID_POSICION_HELICES_PA == value.ID_POSICION_HELICES_PA) {
                combopos += "<option value='" + value.ID_POSICION_HELICES_PA + "' selected='selected' >" + value.DESCRIPCION + "</option>";
            } else {
                combopos += "<option value='" + value.ID_POSICION_HELICES_PA + "'>" + value.DESCRIPCION + "</option>";
            }

        });
        combopos += '</select>';

        var combofabri = '<select class="form-control micombofabheli sltchangefabricanteheli_' + nFilas + '"  id="XID_FABRICANTE_HELICE_' + nFilas + '" name="XID_FABRICANTE_HELICE_' + nFilas + '" onchange="cargarComboHelice(' + nFilas + ')" >';
        combofabri += "<option value='0'>[SELECCIONE]</option>";
        $.each(l_T_Genm_Fabricante, function (key, value) {
            if (item.XID_FABRICANTE_PA == value.XFABRICANTEPA) {
                combofabri += "<option value='" + value.XFABRICANTEPA + "' selected='selected' >" + value.DESCRIPCION + "</option>";
            } else {
                combofabri += "<option value='" + value.XFABRICANTEPA + "'>" + value.DESCRIPCION + "</option>";
            }
        });        
        combofabri += '</select>';

        var combomodelo = '<select class="form-control micombomodheli sltchangemodeloheli_' + nFilas + '" id="XID_MODELO_HELICE_' + nFilas + '" name="XID_MODELO_HELICE_' + nFilas + '" >';
        combomodelo += "<option value='0'>[SELECCIONE]</option>";
        $.each(l_T_Genm_Modelo_Helice, function (key, value) {

            if (item.XID_MODELO_PA == value.XMODELOPA) {
                combomodelo += "<option value='" + value.XMODELOPA + "' selected='selected' >" + value.DESCRIPCION + "</option>";
            } else {
                combomodelo += "<option value='" + value.XMODELOPA + "'>" + value.DESCRIPCION + "</option>";
            }

        });
        combomodelo += '</select>';

        var dataHelice = "<tr class='recorrerfila' id='filaHelice_" + nFilas + "'  identificador='" + nFilas + "'  >"
            + "<td style='display:none;'><input type='text' class='form-control' id='XID_HELICE_AERONAVE_IDS_" + nFilas + "' name='XID_HELICE_AERONAVE_IDS_" + nFilas + "' value='" + item.XID_HELICE_AERONAVE_IDS + "' /></td>"
            + "<td style='text-align: center;'>" + nFilas + "</td>"
            + "<td>" + combopos + "</td>"
            + "<td><input type='text' class='form-control' id='NUMERO_SERIE_HELICE_" + nFilas + "' name='NUMERO_SERIE_HELICE_" + nFilas + "' value='" + item.NUMERO_SERIE + "' /></td>"
            + "<td>" + combofabri + "</td>"
            + "<td>" + combomodelo + "</td>"
            + "<td><input type='text' class='form-control clshora' id='TSN_HORA_HELICE_" + nFilas + "' name='TSN_HORA_HELICE_" + nFilas + "' value='" + item.TSN_HORA + "' /></td>"
            + "<td><input type='text' class='form-control clsminuto' id='TSN_MINUTO_HELICE_" + nFilas + "' name='TSN_MINUTO_HELICE_" + nFilas + "' value='" + item.TSN_MINUTO + "' /></td>"
            + "<td><input type='text' class='form-control clsciclo' id='TSN_CICLO_HELICE_" + nFilas + "' name='TSN_CICLO_HELICE_" + nFilas + "' value='" + item.TSN_CICLOS + "' /></td>"
            + "<td><input type='text' class='form-control clshora' id='TSO_HORA_HELICE_" + nFilas + "' name='TSO_HORA_HELICE_" + nFilas + "' value='" + item.TSO_HORA + "' /></td>"
            + "<td><input type='text' class='form-control clsminuto' id='TSO_MINUTO_HELICE_" + nFilas + "' name='TSO_MINUTO_HELICE_" + nFilas + "' value='" + item.TSO_MINUTO + "' /></td>"
            + "<td><input type='text' class='form-control clsciclo' id='TSO_CICLO_HELICE_" + nFilas + "' name='TSO_CICLO_HELICE_" + nFilas + "' value='" + item.TSO_CICLOS + "' /></td>"
            + "<td><button type='button' id='btnEliminar' class='btn btn-default btn-xs' data-toggle='tooltip' data-placement='top' title='Eliminar Registro' onclick=eliminarfilaHelice('" + nFilas + "') > <span class='glyphicon glyphicon-trash'></span></button></td>"
            + "</tr>";

        $("#tblHelice").append(dataHelice);


        $("#ID_POSICION_HELICE_" + nFilas).kendoComboBox({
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

        $("#XID_FABRICANTE_HELICE_" + nFilas).kendoComboBox({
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

        $("#XID_MODELO_HELICE_" + nFilas).kendoComboBox({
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

    });
  
    var nFilas = $("#tblHelice tr").length - 1;


    var combopos = '<select class="form-control micomboposheli sltchangeposheli_' + nFilas + '" id="ID_POSICION_HELICE_' + nFilas + '" name="ID_POSICION_HELICE_' + nFilas + '" >';
    combopos += "<option value='0'>[SELECCIONE]</option>";
    $.each(l_Genm_Posicion_Helice, function (key, value) {

        combopos += "<option value='" + value.ID_POSICION_HELICES_PA + "'>" + value.DESCRIPCION + "</option>";

    });
    combopos += '</select>';

    var combofabri = '<select class="form-control micombofabheli sltchangefabricanteheli_' + nFilas + '"  id="XID_FABRICANTE_HELICE_' + nFilas + '" name="XID_FABRICANTE_HELICE_' + nFilas + '" onchange="cargarComboHelice(' + nFilas + ')" >';
    combofabri += "<option value='0'>[SELECCIONE]</option>";
    $.each(l_T_Genm_Fabricante, function (key, value) {
        
        combofabri += "<option value='" + value.XFABRICANTEPA + "'>" + value.DESCRIPCION + "</option>";
       
    });
    combofabri += '</select>';

    var combomodelo = '<select class="form-control micombomodheli sltchangemodeloheli_' + nFilas + '" id="XID_MODELO_HELICE_' + nFilas + '" name="XID_MODELO_HELICE_' + nFilas + '" >';
    combomodelo += "<option value='0'>[SELECCIONE]</option>";    
    combomodelo += '</select>';

    var dataHelice = "<tr class='recorrerfila' id='filaHelice_" + nFilas + "'  identificador='" + nFilas + "'  >"
        + "<td style='display:none;'><input type='text' class='form-control' id='XID_HELICE_AERONAVE_IDS_" + nFilas + "' name='XID_HELICE_AERONAVE_IDS_" + nFilas + "' /></td>"
        + "<td style='text-align: center;'>" + nFilas + "</td>"
        + "<td>" + combopos + "</td>"
        + "<td><input type='text' class='form-control' id='NUMERO_SERIE_HELICE_" + nFilas + "' name='NUMERO_SERIE_HELICE_" + nFilas + "' /></td>"
        + "<td>" + combofabri + "</td>"
        + "<td>" + combomodelo + "</td>"
        + "<td><input type='text' class='form-control clshora' id='TSN_HORA_HELICE_" + nFilas + "' name='TSN_HORA_HELICE_" + nFilas + "' value='0' /></td>"
        + "<td><input type='text' class='form-control clsminuto' id='TSN_MINUTO_HELICE_" + nFilas + "' name='TSN_MINUTO_HELICE_" + nFilas + "' value='0' /></td>"
        + "<td><input type='text' class='form-control clsciclo' id='TSN_CICLO_HELICE_" + nFilas + "' name='TSN_CICLO_HELICE_" + nFilas + "' value='0' /></td>"
        + "<td><input type='text' class='form-control clshora' id='TSO_HORA_HELICE_" + nFilas + "' name='TSO_HORA_HELICE_" + nFilas + "' value='0' /></td>"
        + "<td><input type='text' class='form-control clsminuto' id='TSO_MINUTO_HELICE_" + nFilas + "' name='TSO_MINUTO_HELICE_" + nFilas + "' value='0' /></td>"
        + "<td><input type='text' class='form-control clsciclo' id='TSO_CICLO_HELICE_" + nFilas + "' name='TSO_CICLO_HELICE_" + nFilas + "' value='0' /></td>"
        + "<td><button type='button' id='btnEliminar' class='btn btn-default btn-xs' data-toggle='tooltip' data-placement='top' title='Eliminar Registro' onclick=eliminarfilaHelice('" + nFilas + "') > <span class='glyphicon glyphicon-trash'></span></button></td>"
        + "</tr>";

    $("#tblHelice").append(dataHelice);

    $(".clshora").autoNumeric('init', { vMin: 0, vMax: 9999999999999999999999999, aSep: '' });
    $(".clsminuto").autoNumeric('init', { vMin: 0, vMax: 59, aSep: '' });
    $(".clsciclo").autoNumeric('init', { vMin: 0, vMax: 9999999999999999999999999, aSep: '' });
        
    $("#ID_POSICION_HELICE_" + nFilas).kendoComboBox({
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

    $("#XID_FABRICANTE_HELICE_" + nFilas).kendoComboBox({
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

    $("#XID_MODELO_HELICE_" + nFilas).kendoComboBox({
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

}

function actionRegHelicoptero() {

    var objHelicopteroAjax = [];

    $("#tblHelicoptero tr.recorrerfila").each(function (index, element) {

        var ident = $(this).attr("identificador");

        var dataHelicoptero = {
            XID_AERONAVE_IDS: $("#XID_AERONAVE_IDS").val(),
            XID_HELICOPTERO_AERONAVE_IDS: $(element).find("#XID_HELICOPTERO_AERONAVE_IDS_" + ident).val(),
            ID_TIPO_HELICOPTERO_PA: $(element).find("#ID_POSICION_HELICOPTERO_" + ident + "  option:selected").val(),
            NUMERO_SERIE: $(element).find("#NUMERO_SERIE_HELICOPTERO_" + ident).val(),
            XID_FABRICANTE_PA: $(element).find(".sltchangefabricantehelicop_" + ident + "  option:selected").val(),
            XID_MODELO_PA: $(element).find(".sltchangemodelohelicop_" + ident + "  option:selected").val(),
            TSN_HORA: $(element).find("#TSN_HORA_HELICOPTERO_" + ident).val(),
            TSN_MINUTO: $(element).find("#TSN_MINUTO_HELICOPTERO_" + ident).val(),
            TSN_CICLOS: $(element).find("#TSN_CICLO_HELICOPTERO_" + ident).val(),
            TSO_HORA: $(element).find("#TSO_HORA_HELICOPTERO_" + ident).val(),
            TSO_MINUTO: $(element).find("#TSO_MINUTO_HELICOPTERO_" + ident).val(),
            TSO_CICLOS: $(element).find("#TSO_CICLO_HELICOPTERO_" + ident).val()
        }

        objHelicopteroAjax.push(dataHelicoptero);
    });


    $("#tblHelicoptero tr.recorrerfila").remove();

    $.each(objHelicopteroAjax, function (index, item) {

        var nFilas = $("#tblHelicoptero tr").length - 1;

        var combopos = '<select class="form-control micomboposhelicop sltchangeposhelicop_' + nFilas + '" id="ID_POSICION_HELICOPTERO_' + nFilas + '" name="ID_POSICION_HELICOPTERO_' + nFilas + '" >';
        combopos += "<option value='0'>[SELECCIONE]</option>";
        $.each(l_T_Mae_Tipo_Helicoptero, function (key, value) {

            if (item.ID_TIPO_HELICOPTERO_PA == value.ID_TIPO_HELICOPTERO_PA) {                
                combopos += "<option value='" + value.ID_TIPO_HELICOPTERO_PA + "' selected='selected' >" + value.DESCRIPCION + "</option>";
            } else {
                combopos += "<option value='" + value.ID_TIPO_HELICOPTERO_PA + "'>" + value.DESCRIPCION + "</option>";
            }

        });
        combopos += '</select>';

        var combofabri = '<select class="form-control micombofabhelicop sltchangefabricantehelicop_' + nFilas + '" id="XID_FABRICANTE_HELICOPTERO_' + nFilas + '" name="XID_FABRICANTE_HELICOPTERO_' + nFilas + '"  onchange="cargarComboHelicoptero(' + nFilas + ')" >';
        combofabri += "<option value='0'>[SELECCIONE]</option>";
        $.each(l_T_Genm_Fabricante, function (key, value) {

            if (item.XID_FABRICANTE_PA == value.XFABRICANTEPA) {                
                combofabri += "<option value='" + value.XFABRICANTEPA + "' selected='selected' >" + value.DESCRIPCION + "</option>";
            } else {
                combofabri += "<option value='" + value.XFABRICANTEPA + "'>" + value.DESCRIPCION + "</option>";
            }
            
        });
        combofabri += '</select>';

        var combomodelo = '<select class="form-control micombomodhelicop sltchangemodelohelicop_' + nFilas + '" id="XID_MODELO_HELICOPTERO_' + nFilas + '" name="XID_MODELO_HELICOPTERO_' + nFilas + '" >';
        combomodelo += "<option value='0'>[SELECCIONE]</option>";
        $.each(l_T_Genm_Modelo_Helicoptero, function (key, value) {

            if (item.XID_MODELO_PA == value.XMODELOPA) {
                combomodelo += "<option value='" + value.XMODELOPA + "' selected='selected' >" + value.DESCRIPCION + "</option>";
            } else {
                combomodelo += "<option value='" + value.XMODELOPA + "'>" + value.DESCRIPCION + "</option>";
            }

        });
        combomodelo += '</select>';

        var dataHelicoptero = "<tr class='recorrerfila' id='filaHelicop_" + nFilas + "' identificador='" + nFilas + "' >"
            + "<td style='display:none;'><input type='text' class='form-control' id='XID_HELICOPTERO_AERONAVE_IDS_" + nFilas + "' name='XID_HELICOPTERO_AERONAVE_IDS_" + nFilas + "' value='" + item.XID_HELICOPTERO_AERONAVE_IDS + "' /></td>"
            + "<td style='text-align: center;'>" + nFilas + "</td>"
            + "<td>" + combopos + "</td>"
            + "<td><input type='text' class='form-control' id='NUMERO_SERIE_HELICOPTERO_" + nFilas + "' name='NUMERO_SERIE_HELICOPTERO_" + nFilas + "' value='" + item.NUMERO_SERIE + "' /></td>"
            + "<td>" + combofabri + "</td>"
            + "<td>" + combomodelo + "</td>"
            + "<td><input type='text' class='form-control clshora' id='TSN_HORA_HELICOPTERO_" + nFilas + "' name='TSN_HORA_HELICOPTERO_" + nFilas + "' value='" + item.TSN_HORA + "' /></td>"
            + "<td><input type='text' class='form-control clsminuto' id='TSN_MINUTO_HELICOPTERO_" + nFilas + "' name='TSN_MINUTO_HELICOPTERO_" + nFilas + "' value='" + item.TSN_MINUTO + "' /></td>"
            + "<td><input type='text' class='form-control clsciclo' id='TSN_CICLO_HELICOPTERO_" + nFilas + "' name='TSN_CICLO_HELICOPTERO_" + nFilas + "' value='" + item.TSN_CICLOS + "' /></td>"
            + "<td><input type='text' class='form-control clshora' id='TSO_HORA_HELICOPTERO_" + nFilas + "' name='TSO_HORA_HELICOPTERO_" + nFilas + "' value='" + item.TSO_HORA + "' /></td>"
            + "<td><input type='text' class='form-control clsminuto' id='TSO_MINUTO_HELICOPTERO_" + nFilas + "' name='TSO_MINUTO_HELICOPTERO_" + nFilas + "' value='" + item.TSO_MINUTO + "' /></td>"
            + "<td><input type='text' class='form-control clsciclo' id='TSO_CICLO_HELICOPTERO_" + nFilas + "' name='TSO_CICLO_HELICOPTERO_" + nFilas + "' value='" + item.TSO_CICLOS + "' /></td>"
            + "<td><button type='button' id='btnEliminar' class='btn btn-default btn-xs' data-toggle='tooltip' data-placement='top' title='Eliminar Registro' onclick=eliminarfilaHelicoptero('" + nFilas + "') > <span class='glyphicon glyphicon-trash'></span></button></td>"
            + "</tr>";

        $("#tblHelicoptero").append(dataHelicoptero);

        $("#ID_POSICION_HELICOPTERO_" + nFilas).kendoComboBox({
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

        $("#XID_FABRICANTE_HELICOPTERO_" + nFilas).kendoComboBox({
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

        $("#XID_MODELO_HELICOPTERO_" + nFilas).kendoComboBox({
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

    });


    var nFilas = $("#tblHelicoptero tr").length - 1;

    var combopos = '<select class="form-control micomboposhelicop sltchangeposhelicop_' + nFilas + '" id="ID_POSICION_HELICOPTERO_' + nFilas + '" name="ID_POSICION_HELICOPTERO_' + nFilas + '" >';
    combopos += "<option value='0'>[SELECCIONE]</option>";
    $.each(l_T_Mae_Tipo_Helicoptero, function (key, value) {

        combopos += "<option value='" + value.ID_TIPO_HELICOPTERO_PA + "'>" + value.DESCRIPCION + "</option>";

    });
    combopos += '</select>';

    var combofabri = '<select class="form-control micombofabhelicop sltchangefabricantehelicop_' + nFilas + '" id="XID_FABRICANTE_HELICOPTERO_' + nFilas + '" name="XID_FABRICANTE_HELICOPTERO_' + nFilas + '"  onchange="cargarComboHelicoptero(' + nFilas + ')" >';
    combofabri += "<option value='0'>[SELECCIONE]</option>";
    $.each(l_T_Genm_Fabricante, function (key, value) {

        combofabri += "<option value='" + value.XFABRICANTEPA + "'>" + value.DESCRIPCION + "</option>";

    });
    combofabri += '</select>';

    var combomodelo = '<select class="form-control micombomodhelicop sltchangemodelohelicop_' + nFilas + '" id="XID_MODELO_HELICOPTERO_' + nFilas + '" name="XID_MODELO_HELICOPTERO_' + nFilas + '" >';
    combomodelo += "<option value='0'>[SELECCIONE]</option>";
    combomodelo += '</select>';

    var dataHelicoptero = "<tr class='recorrerfila' id='filaHelicop_" + nFilas + "' identificador='" + nFilas + "' >"
        + "<td style='display:none;'><input type='text' class='form-control' id='XID_HELICOPTERO_AERONAVE_IDS_" + nFilas + "' name='XID_HELICOPTERO_AERONAVE_IDS_" + nFilas + "' /></td>"
        + "<td style='text-align: center;'>" + nFilas + "</td>"
        + "<td>" + combopos + "</td>"
        + "<td><input type='text' class='form-control' id='NUMERO_SERIE_HELICOPTERO_" + nFilas + "' name='NUMERO_SERIE_HELICOPTERO_" + nFilas + "' /></td>"
        + "<td>" + combofabri + "</td>"
        + "<td>" + combomodelo + "</td>"
        + "<td><input type='text' class='form-control clshora' id='TSN_HORA_HELICOPTERO_" + nFilas + "' name='TSN_HORA_HELICOPTERO_" + nFilas + "' value='0' /></td>"
        + "<td><input type='text' class='form-control clsminuto' id='TSN_MINUTO_HELICOPTERO_" + nFilas + "' name='TSN_MINUTO_HELICOPTERO_" + nFilas + "' value='0' /></td>"
        + "<td><input type='text' class='form-control clsciclo' id='TSN_CICLO_HELICOPTERO_" + nFilas + "' name='TSN_CICLO_HELICOPTERO_" + nFilas + "' value='0' /></td>"
        + "<td><input type='text' class='form-control clshora' id='TSO_HORA_HELICOPTERO_" + nFilas + "' name='TSO_HORA_HELICOPTERO_" + nFilas + "' value='0' /></td>"
        + "<td><input type='text' class='form-control clsminuto' id='TSO_MINUTO_HELICOPTERO_" + nFilas + "' name='TSO_MINUTO_HELICOPTERO_" + nFilas + "' value='0' /></td>"
        + "<td><input type='text' class='form-control clsciclo' id='TSO_CICLO_HELICOPTERO_" + nFilas + "' name='TSO_CICLO_HELICOPTERO_" + nFilas + "' value='0' /></td>"
        + "<td><button type='button' id='btnEliminar' class='btn btn-default btn-xs' data-toggle='tooltip' data-placement='top' title='Eliminar Registro' onclick=eliminarfilaHelicoptero('" + nFilas + "') > <span class='glyphicon glyphicon-trash'></span></button></td>"
        + "</tr>";

    $("#tblHelicoptero").append(dataHelicoptero);

    $(".clshora").autoNumeric('init', { vMin: 0, vMax: 9999999999999999999999999, aSep: '' });
    $(".clsminuto").autoNumeric('init', { vMin: 0, vMax: 59, aSep: '' });
    $(".clsciclo").autoNumeric('init', { vMin: 0, vMax: 9999999999999999999999999, aSep: '' });
        
    $("#ID_POSICION_HELICOPTERO_" + nFilas).kendoComboBox({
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
        
    $("#XID_FABRICANTE_HELICOPTERO_" + nFilas).kendoComboBox({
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
    
    $("#XID_MODELO_HELICOPTERO_" + nFilas).kendoComboBox({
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


}

function actionRegComponente() {

    var objComponenteFalla = [];

    $("#tblComponente tr.recorrerfila").each(function (index, element) {

        var ident = $(this).attr("identificador");

        var dataComponente = {
            XID_COMPONENTE_FALLA_IDS: $(element).find("#XID_COMPONENTE_FALLA_IDS_" + ident).val(),
            //CODIGO_ATA: $(element).find("#CODIGO_ATA_" + ident).val(),
            SISTEMA: $(element).find("#SISTEMA_" + ident).val(),
            NOMBRE: $(element).find("#NOMBRE_" + ident).val(),
            NUMERO_SERIE: $(element).find("#NUMERO_SERIE_" + ident).val(),
            NUMERO_PARTE: $(element).find("#NUMERO_PARTE_" + ident).val(),
            TSN_HORA: $(element).find("#TSN_HORA_" + ident).val(),
            TSN_MINUTO: $(element).find("#TSN_MINUTO_" + ident).val(),
            TSO_HORA: $(element).find("#TSO_HORA_" + ident).val(),
            TSO_MINUTO: $(element).find("#TSO_MINUTO_" + ident).val(),
            XID_COMPONENTE_PARTE_IDS: $(element).find("#XID_COMPONENTE_PARTE_IDS_" + ident + "  option:selected").val(),
            FABRICANTE: $(element).find("#FABRICANTE_" + ident).val(),
            MODELO: $(element).find("#MODELO_" + ident).val(),
            XID_CODIGO_ATA: $(element).find("#XID_CODIGO_ATA_" + ident + "  option:selected").val(),
            XID_SUB_CODIGO_ATA: $(element).find("#XID_SUB_CODIGO_ATA_" + ident + "  option:selected").val()
        }

        objComponenteFalla.push(dataComponente);
    });

    console.log(objComponenteFalla);


    $("#tblComponente tr.recorrerfila").remove();

    $.each(objComponenteFalla, function (index, item) {

        var nFilas = $("#tblComponente tr").length;


        var combopos = '<select class="form-control micombocomponente"  id="XID_COMPONENTE_PARTE_IDS_' + nFilas + '" name="XID_COMPONENTE_PARTE_IDS_' + nFilas + '" >';
        combopos += "<option value='0'>[SELECCIONE]</option>";
        $.each(l_T_Mae_Componente, function (key, value) {

            if (item.XID_COMPONENTE_PARTE_IDS == value.XID_COMPONENTE_PARTE_IDS) {
                combopos += "<option value='" + value.XID_COMPONENTE_PARTE_IDS + "' selected='selected' >" + value.DESCRIPCION + "</option>";
            } else {
                combopos += "<option value='" + value.XID_COMPONENTE_PARTE_IDS + "'>" + value.DESCRIPCION + "</option>";
            }


        });
        combopos += '</select>';
        var combocodata = '<select class="form-control micombocodigoata"  id="XID_CODIGO_ATA_' + nFilas + '" name="XID_CODIGO_ATA_' + nFilas + '" onchange="cargarComboSubCodAta(' + nFilas + ')" >';
        combocodata += "<option value='0'>[SELECCIONE]</option>";
        $.each(l_T_Mae_Codigo_Ata, function (key, value) {

            if (item.XID_CODIGO_ATA == value.XID_CODIGO_ATA) {
                combocodata += "<option value='" + value.XID_CODIGO_ATA + "' selected='selected' >" + value.CODIGO + "</option>";
            } else {
                combocodata += "<option value='" + value.XID_CODIGO_ATA + "'>" + value.CODIGO + "</option>";
            }


        });
        combocodata += '</select>';

        var combosubcodata = '<select class="form-control micombosubcodigoata"  id="XID_SUB_CODIGO_ATA_' + nFilas + '" name="XID_SUB_CODIGO_ATA_' + nFilas + '" >';
        combosubcodata += "<option value='0'>[SELECCIONE]</option>";
        $.each(l_T_Mae_Sub_Codigo_Ata, function (key, value) {
            
            if (item.XID_SUB_CODIGO_ATA == value.XID_SUB_CODIGO_ATA) {
                combosubcodata += "<option value='" + value.XID_SUB_CODIGO_ATA + "' selected='selected' >" + value.SUB_CODIGO + "</option>";
            } else {
                combosubcodata += "<option value='" + value.XID_SUB_CODIGO_ATA + "'>" + value.SUB_CODIGO + "</option>";
            }


        });
        combosubcodata += '</select>';


        var dataComponente = "<tr class='recorrerfila' id='filaComponente_" + nFilas + "' identificador='" + nFilas + "'   >"
            + "<td style='display:none;'><input type='text' class='form-control' id='XID_COMPONENTE_FALLA_IDS_" + nFilas + "' name='XID_COMPONENTE_FALLA_IDS_" + nFilas + "' value='" + item.XID_COMPONENTE_FALLA_IDS + "'  /></td>"
            + "<td style='text-align: center;'>" + nFilas + "</td>"
            /*+ "<td><input type='text' class='form-control' id='CODIGO_ATA_" + nFilas + "' name='CODIGO_ATA_" + nFilas + "' value='" + item.CODIGO_ATA + "' /></td>"*/
            + "<td>" + combocodata + "</td>"
			+ "<td>" + combosubcodata + "</td>"
            + "<td><input type='text' class='form-control' id='SISTEMA_" + nFilas + "' name='SISTEMA_" + nFilas + "' value='" + item.SISTEMA + "' /></td>"
            + "<td><input type='text' class='form-control' id='NOMBRE_" + nFilas + "' name='NOMBRE_" + nFilas + "' value='" + item.NOMBRE + "' /></td>"
            + "<td><input type='text' class='form-control' id='FABRICANTE_" + nFilas + "' name='FABRICANTE_" + nFilas + "' value='" + item.FABRICANTE + "' /></td>"
            + "<td><input type='text' class='form-control' id='MODELO_" + nFilas + "' name='MODELO_" + nFilas + "' value='" + item.MODELO + "' /></td>"
            + "<td><input type='text' class='form-control' id='NUMERO_SERIE_" + nFilas + "' name='NUMERO_SERIE_" + nFilas + "' value='" + item.NUMERO_SERIE + "' /></td>"
            + "<td><input type='text' class='form-control' id='NUMERO_PARTE_" + nFilas + "' name='NUMERO_PARTE_" + nFilas + "' value='" + item.NUMERO_PARTE + "' /></td>"
            + "<td><input type='text' class='form-control clshora' id='TSN_HORA_" + nFilas + "' name='TSN_HORA_" + nFilas + "' value='" + item.TSN_HORA + "' /></td>"
            + "<td><input type='text' class='form-control clsminuto' id='TSN_MINUTO_" + nFilas + "' name='TSN_MINUTO_" + nFilas + "' value='" + item.TSN_MINUTO + "' /></td>"
            + "<td><input type='text' class='form-control clshora' id='TSO_HORA_" + nFilas + "' name='TSO_HORA_" + nFilas + "' value='" + item.TSO_HORA + "' /></td>"
            + "<td><input type='text' class='form-control clsminuto' id='TSO_MINUTO_" + nFilas + "' name='TSO_MINUTO_" + nFilas + "' value='" + item.TSO_MINUTO + "' /></td>"
            + "<td>" + combopos + "</td>"
            + "<td><button type='button' id='btnEliminar' class='btn btn-default btn-xs' data-toggle='tooltip' data-placement='top' title='Eliminar Registro' onclick=eliminarfilaComponente('" + nFilas + "') > <span class='glyphicon glyphicon-trash'></span></button></td>"
            + "</tr>";

        $("#tblComponente").append(dataComponente);

        //$("#XID_COMPONENTE_PARTE_IDS_" + nFilas).kendoComboBox();

        $("#XID_COMPONENTE_PARTE_IDS_" + nFilas).kendoComboBox({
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

        $("#XID_CODIGO_ATA_" + nFilas).kendoComboBox({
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

        $("#XID_SUB_CODIGO_ATA_" + nFilas).kendoComboBox({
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



    });


    var nFilas = $("#tblComponente tr").length;


    var combopos = '<select class="form-control micombocomponente"  id="XID_COMPONENTE_PARTE_IDS_' + nFilas + '" name="XID_COMPONENTE_PARTE_IDS_' + nFilas + '" >';
    combopos += "<option value='0'>[SELECCIONE]</option>";
    $.each(l_T_Mae_Componente, function (key, value) {

        combopos += "<option value='" + value.XID_COMPONENTE_PARTE_IDS + "'>" + value.DESCRIPCION + "</option>";

    });
    combopos += '</select>';

    var combocodata = '<select class="form-control micombocodigoata"  id="XID_CODIGO_ATA_' + nFilas + '" name="XID_CODIGO_ATA_' + nFilas + '" onchange="cargarComboSubCodAta(' + nFilas + ')" >';    
    combocodata += "<option value='0'>[SELECCIONE]</option>";
    $.each(l_T_Mae_Codigo_Ata, function (key, value) {

        combocodata += "<option value='" + value.XID_CODIGO_ATA + "'>" + value.CODIGO + "</option>";

    });
    combocodata += '</select>';

    var combosubcodata = '<select class="form-control micombosubcodigoata"  id="XID_SUB_CODIGO_ATA_' + nFilas + '" name="XID_SUB_CODIGO_ATA_' + nFilas + '" >';
    combosubcodata += "<option value='0'>[SELECCIONE]</option>";
    $.each(l_T_Mae_Sub_Codigo_Ata, function (key, value) {

        combosubcodata += "<option value='" + value.XID_SUB_CODIGO_ATA + "'>" + value.SUB_CODIGO + "</option>";

    });
    combosubcodata += '</select>';


    var dataComponente = "<tr class='recorrerfila' id='filaComponente_" + nFilas + "' identificador='" + nFilas + "'   >"
        + "<td style='display:none;'><input type='text' class='form-control' id='XID_COMPONENTE_FALLA_IDS_" + nFilas + "' name='XID_COMPONENTE_FALLA_IDS_" + nFilas + "'  /></td>"
        + "<td style='text-align: center;'>" + nFilas + "</td>"
        /*+ "<td><input type='text' class='form-control' id='CODIGO_ATA_" + nFilas + "' name='CODIGO_ATA_" + nFilas + "' /></td>"*/
        + "<td>" + combocodata + "</td>"
		+ "<td>" + combosubcodata + "</td>"
        + "<td><input type='text' class='form-control' id='SISTEMA_" + nFilas + "' name='SISTEMA_" + nFilas + "' /></td>"
        + "<td><input type='text' class='form-control' id='NOMBRE_" + nFilas + "' name='NOMBRE_" + nFilas + "' /></td>"
        + "<td><input type='text' class='form-control' id='FABRICANTE_" + nFilas + "' name='FABRICANTE_" + nFilas + "' /></td>"
        + "<td><input type='text' class='form-control' id='MODELO_" + nFilas + "' name='MODELO_" + nFilas + "' /></td>"
        + "<td><input type='text' class='form-control' id='NUMERO_SERIE_" + nFilas + "' name='NUMERO_SERIE_" + nFilas + "' /></td>"
        + "<td><input type='text' class='form-control' id='NUMERO_PARTE_" + nFilas + "' name='NUMERO_PARTE_" + nFilas + "' /></td>"
        + "<td><input type='text' class='form-control clshora' id='TSN_HORA_" + nFilas + "' name='TSN_HORA_" + nFilas + "' value='0' /></td>"
        + "<td><input type='text' class='form-control clsminuto' id='TSN_MINUTO_" + nFilas + "' name='TSN_MINUTO_" + nFilas + "' value='0' /></td>"
        + "<td><input type='text' class='form-control clshora' id='TSO_HORA_" + nFilas + "' name='TSO_HORA_" + nFilas + "' value='0' /></td>"
        + "<td><input type='text' class='form-control clsminuto' id='TSO_MINUTO_" + nFilas + "' name='TSO_MINUTO_" + nFilas + "' value='0' /></td>"
        + "<td>" + combopos + "</td>"
        + "<td><button type='button' id='btnEliminar' class='btn btn-default btn-xs' data-toggle='tooltip' data-placement='top' title='Eliminar Registro' onclick=eliminarfilaComponente('" + nFilas + "') > <span class='glyphicon glyphicon-trash'></span></button></td>"
        + "</tr>";

    $("#tblComponente").append(dataComponente);

    $(".clshora").autoNumeric('init', { vMin: 0, vMax: 9999999999999999999999999, aSep: '' });
    $(".clsminuto").autoNumeric('init', { vMin: 0, vMax: 59, aSep: '' });

    $("#XID_COMPONENTE_PARTE_IDS_" + nFilas).kendoComboBox({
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

    $("#XID_CODIGO_ATA_" + nFilas).kendoComboBox({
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

    $("#XID_SUB_CODIGO_ATA_" + nFilas).kendoComboBox({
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

}

function actionRegComponenteCorrectiva() {

    

    var objComponenteCorrectiva = [];

    $("#tblComponenteCorrectiva tr.recorrerfila").each(function (index, element) {

        var ident = $(this).attr("identificador");
        var dataComponenteCorrectiva = {
            XID_COMPO_CORRECTIVA_IDS: $(element).find("#CORRECTIVA_XID_COMPONENTE_CORRECTIVA_IDS_" + ident).val(),
            NOMBRE: $(element).find("#CORRECTIVA_NOMBRE_" + ident).val(),
            NUMERO_SERIE: $(element).find("#CORRECTIVA_NUMERO_SERIE_" + ident).val(),
            NUMERO_PARTE: $(element).find("#CORRECTIVA_NUMERO_PARTE_" + ident).val(),
            TSN_HORA: $(element).find("#CORRECTIVA_TSN_HORA_" + ident).val(),
            TSN_MINUTO: $(element).find("#CORRECTIVA_TSN_MINUTO_" + ident).val(),
            TSO_HORA: $(element).find("#CORRECTIVA_TSO_HORA_" + ident).val(),
            TSO_MINUTO: $(element).find("#CORRECTIVA_TSO_MINUTO_" + ident).val(),
            XID_COMPONENTE_PARTE_IDS: $(element).find("#CORRECTIVA_XID_COMPONENTE_PARTE_IDS_" + ident + "  option:selected").val(),
            FABRICANTE: $(element).find("#CORRECTIVA_FABRICANTE_" + ident).val(),
            MODELO: $(element).find("#CORRECTIVA_MODELO_" + ident).val()
        }

        objComponenteCorrectiva.push(dataComponenteCorrectiva);
    });


    $("#tblComponenteCorrectiva tr.recorrerfila").remove();

    $.each(objComponenteCorrectiva, function (index, item) {
                
        var nFilas = $("#tblComponenteCorrectiva tr").length;

        var combopos = '<select class="form-control micombocomponentecorrec" id="CORRECTIVA_XID_COMPONENTE_PARTE_IDS_' + nFilas + '" name="CORRECTIVA_XID_COMPONENTE_PARTE_IDS_' + nFilas + '" >';
        combopos += "<option value='0'>[SELECCIONE]</option>";
        $.each(l_T_Mae_Componente, function (key, value) {

            if (item.XID_COMPONENTE_PARTE_IDS == value.XID_COMPONENTE_PARTE_IDS) {
                combopos += "<option value='" + value.XID_COMPONENTE_PARTE_IDS + "' selected='selected' >" + value.DESCRIPCION + "</option>";
            }else{
                combopos += "<option value='" + value.XID_COMPONENTE_PARTE_IDS + "'>" + value.DESCRIPCION + "</option>";
            }

            

        });
        combopos += '</select>';

        var dataComponenteCorrectiva = "<tr class='recorrerfila' id='filaComponenteCorrectiva_" + nFilas + "' identificador='" + nFilas + "' >"
        + "<td style='display:none;'><input type='text' class='form-control' id='CORRECTIVA_XID_COMPONENTE_CORRECTIVA_IDS_" + nFilas + "' name='CORRECTIVA_XID_COMPONENTE_CORRECTIVA_IDS_" + nFilas + "'  value='" + item.XID_COMPO_CORRECTIVA_IDS + "' /></td>"
        + "<td style='text-align: center;'>" + nFilas + "</td>"
        + "<td><input type='text' class='form-control' id='CORRECTIVA_NOMBRE_" + nFilas + "' name='CORRECTIVA_NOMBRE_" + nFilas + "' value='" + item.NOMBRE + "' /></td>"
        + "<td><input type='text' class='form-control' id='CORRECTIVA_FABRICANTE_" + nFilas + "' name='CORRECTIVA_FABRICANTE_" + nFilas + "' value='" + item.FABRICANTE + "' /></td>"
        + "<td><input type='text' class='form-control' id='CORRECTIVA_MODELO_" + nFilas + "' name='CORRECTIVA_MODELO_" + nFilas + "' value='" + item.MODELO + "' /></td>"
        + "<td><input type='text' class='form-control' id='CORRECTIVA_NUMERO_SERIE_" + nFilas + "' name='CORRECTIVA_NUMERO_SERIE_" + nFilas + "' value='" + item.NUMERO_SERIE + "' /></td>"
        + "<td><input type='text' class='form-control' id='CORRECTIVA_NUMERO_PARTE_" + nFilas + "' name='CORRECTIVA_NUMERO_PARTE_" + nFilas + "' value='" + item.NUMERO_PARTE + "' /></td>"
        + "<td><input type='text' class='form-control clshora' id='CORRECTIVA_TSN_HORA_" + nFilas + "' name='CORRECTIVA_TSN_HORA_" + nFilas + "' value='" + item.TSN_HORA + "' /></td>"
        + "<td><input type='text' class='form-control clsminuto' id='CORRECTIVA_TSN_MINUTO_" + nFilas + "' name='CORRECTIVA_TSN_MINUTO_" + nFilas + "' value='" + item.TSN_MINUTO + "' /></td>"
        + "<td><input type='text' class='form-control clshora' id='CORRECTIVA_TSO_HORA_" + nFilas + "' name='CORRECTIVA_TSO_HORA_" + nFilas + "' value='" + item.TSO_HORA + "' /></td>"
        + "<td><input type='text' class='form-control clsminuto' id='CORRECTIVA_TSO_MINUTO_" + nFilas + "' name='CORRECTIVA_TSO_MINUTO_" + nFilas + "' value='" + item.TSO_MINUTO + "' /></td>"
        + "<td>" + combopos + "</td>"
        + "<td><button type='button' id='btnEliminar' class='btn btn-default btn-xs' data-toggle='tooltip' data-placement='top' title='Eliminar Registro' onclick=eliminarfilaComponenteCorrectiva('" + nFilas + "') > <span class='glyphicon glyphicon-trash'></span></button></td>"
        + "</tr>";

        $("#tblComponenteCorrectiva").append(dataComponenteCorrectiva);

        $("#CORRECTIVA_XID_COMPONENTE_PARTE_IDS_" + nFilas).kendoComboBox({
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


    });
    
    var nFilas = $("#tblComponenteCorrectiva tr").length;


    var combopos = '<select class="form-control micombocomponentecorrec" id="CORRECTIVA_XID_COMPONENTE_PARTE_IDS_' + nFilas + '" name="CORRECTIVA_XID_COMPONENTE_PARTE_IDS_' + nFilas + '" >';
    combopos += "<option value='0'>[SELECCIONE]</option>";
    $.each(l_T_Mae_Componente, function (key, value) {

        combopos += "<option value='" + value.XID_COMPONENTE_PARTE_IDS + "'>" + value.DESCRIPCION + "</option>";

    });
    combopos += '</select>';
    
    var dataComponenteCorrectiva = "<tr class='recorrerfila' id='filaComponenteCorrectiva_" + nFilas + "' identificador='" + nFilas + "' >"
        + "<td style='display:none;'><input type='text' class='form-control' id='CORRECTIVA_XID_COMPONENTE_CORRECTIVA_IDS_" + nFilas + "' name='CORRECTIVA_XID_COMPONENTE_CORRECTIVA_IDS_" + nFilas + "'  /></td>"
        + "<td style='text-align: center;'>" + nFilas + "</td>"
        + "<td><input type='text' class='form-control' id='CORRECTIVA_NOMBRE_" + nFilas + "' name='CORRECTIVA_NOMBRE_" + nFilas + "' /></td>"
        + "<td><input type='text' class='form-control' id='CORRECTIVA_FABRICANTE_" + nFilas + "' name='CORRECTIVA_FABRICANTE_" + nFilas + "' /></td>"
        + "<td><input type='text' class='form-control' id='CORRECTIVA_MODELO_" + nFilas + "' name='CORRECTIVA_MODELO_" + nFilas + "' /></td>"
        + "<td><input type='text' class='form-control' id='CORRECTIVA_NUMERO_SERIE_" + nFilas + "' name='CORRECTIVA_NUMERO_SERIE_" + nFilas + "' /></td>"
        + "<td><input type='text' class='form-control' id='CORRECTIVA_NUMERO_PARTE_" + nFilas + "' name='CORRECTIVA_NUMERO_PARTE_" + nFilas + "' /></td>"
        + "<td><input type='text' class='form-control clshora' id='CORRECTIVA_TSN_HORA_" + nFilas + "' name='CORRECTIVA_TSN_HORA_" + nFilas + "' value='0' /></td>"
        + "<td><input type='text' class='form-control clsminuto' id='CORRECTIVA_TSN_MINUTO_" + nFilas + "' name='CORRECTIVA_TSN_MINUTO_" + nFilas + "' value='0' /></td>"
        + "<td><input type='text' class='form-control clshora' id='CORRECTIVA_TSO_HORA_" + nFilas + "' name='CORRECTIVA_TSO_HORA_" + nFilas + "' value='0' /></td>"
        + "<td><input type='text' class='form-control clsminuto' id='CORRECTIVA_TSO_MINUTO_" + nFilas + "' name='CORRECTIVA_TSO_MINUTO_" + nFilas + "' value='0' /></td>"
        + "<td>" + combopos + "</td>"
        + "<td><button type='button' id='btnEliminar' class='btn btn-default btn-xs' data-toggle='tooltip' data-placement='top' title='Eliminar Registro' onclick=eliminarfilaComponenteCorrectiva('" + nFilas + "') > <span class='glyphicon glyphicon-trash'></span></button></td>"
        + "</tr>";

    $("#tblComponenteCorrectiva").append(dataComponenteCorrectiva);
    
    $(".clshora").autoNumeric('init', { vMin: 0, vMax: 9999999999999999999999999, aSep: '' });
    $(".clsminuto").autoNumeric('init', { vMin: 0, vMax: 59, aSep: '' });
        
    $("#CORRECTIVA_XID_COMPONENTE_PARTE_IDS_" + nFilas).kendoComboBox({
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
    

}

function eliminarfilaMotor(index) {
    
    var id = $("#XID_MOTOR_AERONAVE_IDS_" + index).val();
    
    if(id == ""){

        $("#filaMotor_" + index).remove();

        actulizarItem("tblMotor");

    } else {

        bootbox.confirm("¿Desea eliminar la fila seleccionada?", function (res) {
            if (res) {


                $.ajax({
                    datatype: 'json',
                    contentType: "application/json",
                    url: '/InfoDificultadServicio/EliminarFilaMotor',
                    type: 'POST',
                    data: JSON.stringify({ objIndex: id }),
                    beforeSend: function () {
                        bloquoteObject();
                    },
                    success: function (data) {
                                                
                        if (!data.rpta) {
                            errorAddModelo("divErrorTabMotor", "ulListaErrorTabMotor", data.errores);
                        } else {
                            
                            $("#filaMotor_" + index).remove();
                            actulizarItem("tblMotor");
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

    }

    

    

}
function eliminarfilaHelice(index) {

    var id = $("#XID_HELICE_AERONAVE_IDS_" + index).val();

    if (id == "") {

        $("#filaHelice_" + index).remove();
        actulizarItem("tblHelice");

    } else {

        bootbox.confirm("¿Desea eliminar la fila seleccionada?", function (res) {
            if (res) {


                $.ajax({
                    datatype: 'json',
                    contentType: "application/json",
                    url: '/InfoDificultadServicio/EliminarFilaHelice',
                    type: 'POST',
                    data: JSON.stringify({ objIndex: id }),
                    beforeSend: function () {
                        bloquoteObject();
                    },
                    success: function (data) {

                        if (!data.rpta) {
                            errorAddModelo("divErrorTabHelice", "ulListaErrorTabHelice", data.errores);
                        } else {
                            
                            $("#filaHelice_" + index).remove();
                            actulizarItem("tblHelice");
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

    }

}

function eliminarfilaHelicoptero(index) {

    var id = $("#XID_HELICOPTERO_AERONAVE_IDS_" + index).val();

    if (id == "") {

        $("#filaHelicop_" + index).remove();
        actulizarItem("tblHelicoptero");

    } else {

        bootbox.confirm("¿Desea eliminar la fila seleccionada?", function (res) {
            if (res) {


                $.ajax({
                    datatype: 'json',
                    contentType: "application/json",
                    url: '/InfoDificultadServicio/EliminarFilaHelicoptero',
                    type: 'POST',
                    data: JSON.stringify({ objIndex: id }),
                    beforeSend: function () {
                        bloquoteObject();
                    },
                    success: function (data) {

                        if (!data.rpta) {
                            errorAddModelo("divErrorTabHelicoptero", "ulListaErrorTabHelicoptero", data.errores);
                        } else {

                            $("#filaHelicop_" + index).remove();
                            actulizarItem("tblHelicoptero");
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

    }
}

function eliminarfilaComponente(index) {

    var id = $("#XID_COMPONENTE_FALLA_IDS_" + index).val();

    if (id == "") {

        $("#filaComponente_" + index).remove();
        actulizarItem("tblComponente");

    } else {

        bootbox.confirm("¿Desea eliminar la fila seleccionada?", function (res) {
            if (res) {


                $.ajax({
                    datatype: 'json',
                    contentType: "application/json",
                    url: '/InfoDificultadServicio/EliminarFilaCompFalla',
                    type: 'POST',
                    data: JSON.stringify({ objIndex: id }),
                    beforeSend: function () {
                        bloquoteObject();
                    },
                    success: function (data) {

                        if (!data.rpta) {
                            errorAddModelo("divErrorTabSuceso", "ulListaErrorTabSuceso", data.errores);
                        } else {

                            $("#filaComponente_" + index).remove();
                            actulizarItem("tblComponente");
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

    }

}

function eliminarfilaComponenteCorrectiva(index) {

    var id = $("#CORRECTIVA_XID_COMPONENTE_CORRECTIVA_IDS_" + index).val();

    if (id == "") {

        $("#filaComponenteCorrectiva_" + index).remove();
        actulizarItem("tblComponenteCorrectiva");

    } else {

        bootbox.confirm("¿Desea eliminar la fila seleccionada?", function (res) {
            if (res) {


                $.ajax({
                    datatype: 'json',
                    contentType: "application/json",
                    url: '/InfoDificultadServicio/EliminarFilaCompCorrec',
                    type: 'POST',
                    data: JSON.stringify({ objIndex: id }),
                    beforeSend: function () {
                        bloquoteObject();
                    },
                    success: function (data) {

                        if (!data.rpta) {
                            errorAddModelo("divErrorTabCorrectiva", "ulListaErrorTabCorrectiva", data.errores);
                        } else {

                            $("#filaComponenteCorrectiva_" + index).remove();
                            actulizarItem("tblComponenteCorrectiva");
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

    }
}

function cargarComboMotor(id) {
       
    var Id_Fabricante = $("#XID_FABRICANTE_MOTOR_" + id).val();
    
    if (Id_Fabricante != 0) {
        $.ajax({
            datatype: 'json',
            url: '/AeronavePADM/datoModeloMotor',
            type: 'POST',
            contentType: "application/json",
            data: JSON.stringify({
                XFABRICANTE: Id_Fabricante
            }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {

                if (!data.rpta) {
                    errorAddModelo("divErrorTab1", "ulListaErrorTab1", data.errores);
                } else {
                    
                    var l_T_Genm_Modelo_PA = data.l_T_Genm_Modelo_PA;
                    
                    var lModelo = [];
                    var multiselectCT = $("#XID_MODELO_MOTOR_" + id).data("kendoComboBox");
                    multiselectCT.setDataSource(lModelo);
                    multiselectCT.value([]);

                    lModelo.push({
                        value: 0,
                        text: "[SELECCIONE]"
                    });
                    $.each(l_T_Genm_Modelo_PA, function (index, value) {
                        var oModelo = {
                            value: value.XMODELOPA,
                            text: value.DESCRIPCION
                        }
                        lModelo.push(oModelo);
                    });
                    var multiselect = $("#XID_MODELO_MOTOR_" + id).data("kendoComboBox");
                    
                    multiselect.setDataSource(lModelo);
                    multiselectCT.value([]);

                }
                desbloqObject();
            }
        }).fail(function (jqxhr, textStatus, error) {
            var err = textStatus + ', ' + error;
            desbloqObject();
        });
    } else {
        
        var lModelo = [];
        var multiselectCT = $("#XID_MODELO_MOTOR_" + id).data("kendoComboBox");
        multiselectCT.setDataSource(lModelo);
        multiselectCT.value([]);

        lModelo.push({
            value: 0,
            text: "[SELECCIONE]"
        });

        var multiselect = $("#XID_MODELO_MOTOR_" + id).data("kendoComboBox");
        multiselect.setDataSource(lModelo);
        multiselectCT.value([]);
        /*
        $(".sltchangemodelomot_" + id).empty();
        $(".sltchangemodelomot_" + id).append('<option value="0">[SELECCIONE]</option>');
        */


    }



};


function cargarComboHelice(id) {

    var Id_Fabricante = $("#XID_FABRICANTE_HELICE_" + id).val();

    if (Id_Fabricante != 0) {
        $.ajax({
            datatype: 'json',
            url: '/AeronavePADM/datoModeloHelice',
            type: 'POST',
            contentType: "application/json",
            data: JSON.stringify({
                XFABRICANTE: Id_Fabricante
            }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {

                if (!data.rpta) {
                    errorAddModelo("divErrorTab1", "ulListaErrorTab1", data.errores);
                } else {

                    var l_T_Genm_Modelo_PA = data.l_T_Genm_Modelo_PA;

                    var lModelo = [];
                    var multiselectCT = $("#XID_MODELO_HELICE_" + id).data("kendoComboBox");
                    multiselectCT.setDataSource(lModelo);
                    multiselectCT.value([]);

                    lModelo.push({
                        value: 0,
                        text: "[SELECCIONE]"
                    });
                    $.each(l_T_Genm_Modelo_PA, function (index, value) {
                        var oModelo = {
                            value: value.XMODELOPA,
                            text: value.DESCRIPCION
                        }
                        lModelo.push(oModelo);
                    });
                    var multiselect = $("#XID_MODELO_HELICE_" + id).data("kendoComboBox");
                    multiselect.setDataSource(lModelo);
                    multiselectCT.value([]);

                }
                desbloqObject();
            }
        }).fail(function (jqxhr, textStatus, error) {
            var err = textStatus + ', ' + error;
            desbloqObject();
        });
    } else {
        var lModelo = [];
        var multiselectCT = $("#XID_MODELO_HELICE_" + id).data("kendoComboBox");
        multiselectCT.setDataSource(lModelo);
        multiselectCT.value([]);

        lModelo.push({
            value: 0,
            text: "[SELECCIONE]"
        });
        var multiselect = $("#XID_MODELO_HELICE_" + id).data("kendoComboBox");
        multiselect.setDataSource(lModelo);
        multiselectCT.value([]);

    }
    
};


function cargarComboHelicoptero(id) {
        
    var Id_Fabricante = $("#XID_FABRICANTE_HELICOPTERO_" + id).val();

    if (Id_Fabricante != 0) {
        $.ajax({
            datatype: 'json',
            url: '/AeronavePADM/datoModeloHelicoptero',
            type: 'POST',
            contentType: "application/json",
            data: JSON.stringify({
                XFABRICANTE: Id_Fabricante
            }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {

                if (!data.rpta) {
                    errorAddModelo("divErrorTab1", "ulListaErrorTab1", data.errores);
                } else {

                    var l_T_Genm_Modelo_PA = data.l_T_Genm_Modelo_PA;

                    var lModelo = [];
                    var multiselectCT = $("#XID_MODELO_HELICOPTERO_" + id).data("kendoComboBox");
                    multiselectCT.setDataSource(lModelo);
                    multiselectCT.value([]);

                    lModelo.push({
                        value: 0,
                        text: "[SELECCIONE]"
                    });
                    $.each(l_T_Genm_Modelo_PA, function (index, value) {
                        var oModelo = {
                            value: value.XMODELOPA,
                            text: value.DESCRIPCION
                        }
                        lModelo.push(oModelo);
                    });
                    var multiselect = $("#XID_MODELO_HELICOPTERO_" + id).data("kendoComboBox");
                    multiselect.setDataSource(lModelo);
                    multiselectCT.value([]);

                }
                desbloqObject();
            }
        }).fail(function (jqxhr, textStatus, error) {
            var err = textStatus + ', ' + error;
            desbloqObject();
        });
    } else {
        var lModelo = [];
        var multiselectCT = $("#XID_MODELO_HELICOPTERO_" + id).data("kendoComboBox");
        multiselectCT.setDataSource(lModelo);
        multiselectCT.value([]);

        lModelo.push({
            value: 0,
            text: "[SELECCIONE]"
        });

        var multiselect = $("#XID_MODELO_HELICOPTERO_" + id).data("kendoComboBox");
        multiselect.setDataSource(lModelo);
        multiselectCT.value([]);

    }

};

function cargarComboSubCodAta(id) {

    var Id_Codigo_Ata = $("#XID_CODIGO_ATA_" + id).val();

    if (Id_Codigo_Ata != 0) {
        $.ajax({
            datatype: 'json',
            url: '/InfoDificultadServicio/datoSubCodigoAta',
            type: 'POST',
            contentType: "application/json",
            data: JSON.stringify({
                Index: Id_Codigo_Ata
            }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {

                if (!data.rpta) {
                    errorAddModelo("divErrorTabSuceso", "ulListaErrorTabSuceso", data.errores);
                } else {

                    var l_T_Mae_Sub_Codigo_Ata = data.l_T_Mae_Sub_Codigo_Ata;

                    var lModelo = [];
                    var multiselectCT = $("#XID_SUB_CODIGO_ATA_" + id).data("kendoComboBox");
                    multiselectCT.setDataSource(lModelo);
                    multiselectCT.value([]);

                    lModelo.push({
                        value: 0,
                        text: "[SELECCIONE]"
                    });
                    $.each(l_T_Mae_Sub_Codigo_Ata, function (index, value) {
                        var oModelo = {
                            value: value.XID_SUB_CODIGO_ATA,
                            text: value.SUB_CODIGO
                        }
                        lModelo.push(oModelo);
                    });
                    var multiselect = $("#XID_SUB_CODIGO_ATA_" + id).data("kendoComboBox");

                    multiselect.setDataSource(lModelo);
                    multiselectCT.value([]);

                }
                desbloqObject();
            }
        }).fail(function (jqxhr, textStatus, error) {
            var err = textStatus + ', ' + error;
            desbloqObject();
        });
    } else {

        var lModelo = [];
        var multiselectCT = $("#XID_SUB_CODIGO_ATA_" + id).data("kendoComboBox");
        multiselectCT.setDataSource(lModelo);
        multiselectCT.value([]);

        lModelo.push({
            value: 0,
            text: "[SELECCIONE]"
        });

        var multiselect = $("#XID_SUB_CODIGO_ATA_" + id).data("kendoComboBox");
        multiselect.setDataSource(lModelo);
        multiselectCT.value([]);
        /*
        $(".sltchangemodelomot_" + id).empty();
        $(".sltchangemodelomot_" + id).append('<option value="0">[SELECCIONE]</option>');
        */


    }



};

function ajaxComponente() {
    $.ajax({
        datatype: 'json',
        url: '/InfoDificultadServicio/ListarMaestras',
        type: 'POST',
        contentType: "application/json",
        beforeSend: function () {
            bloquoteObject();
        },
        success: function (data) {
            var lObjeto = [];
            if (!data.rpta) {
                errorAddModelo("divErrorTipoInspectorEmpCoordiDS", "ulListaErrorTipoInspectorEmpCooridDS", data.errores);
            } else {
                l_T_Mae_Componente = data.l_MAE_COMPONENTE_PARTE_IDS;
                l_T_Mae_Codigo_Ata = data.l_T_Mae_Codigo_ATA;
                l_T_Mae_Sub_Codigo_Ata = data.l_T_Mae_Sub_Codigo_ATA;
                
                //Carga Helice
                $("#gridDataDefecto").html(data.StrCondicion);


            }
            desbloqObject();
            return lObjeto;
        }
    }).fail(function (jqxhr, textStatus, error) {
        var err = textStatus + ', ' + error;
        desbloqObject();
    });

}

//Function valida datos generales
function validGeneral() {
    var id = $("#XID_AERONAVE_IDS").val();
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;
    
    /*
    if ($("#MATRICULA").val().trim() == "") {
        flg = false;
        objData.push({ "MATRICULA": [{ ErrorMessage: "Debe ingresar la Matricula" }] })
    }*/
    console.log(id);
    if (id == "")
    {
       if ($("#XMATRICULA").data("kendoDropDownList").value() == null || $("#XMATRICULA").data("kendoDropDownList").value() == "") {
            flg = false;
            $('[aria-owns="XMATRICULA_listbox"]').addClass("valError");
            objData.push({ "XMATRICULA": [{ ErrorMessage: "Debe seleccionar la Matricula" }] })
        }        
    }
    
    if ($("#XID_PERSONA_JURIDICA").data("kendoComboBox").value() == null || $("#XID_PERSONA_JURIDICA").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="XID_PERSONA_JURIDICA_listbox"]').parents("span").addClass("valError");
        objData.push({ "XID_PERSONA_JURIDICA": [{ ErrorMessage: "Debe seleccionar la Razón Social" }] })
    }
    if ($("#FECH_REGISTRO").data("kendoDatePicker").value() == null) {
        flg = false;
        $("#FECH_REGISTRO").parents("span").addClass("valError");
        objData.push({ "FECH_REGISTRO": [{ ErrorMessage: "Debe ingresar una fecha valida para la Fecha de Registro" }] })
    }
    if ($("#HORA_REGISTRO").val().trim() == "") {
        flg = false;
        objData.push({ "HORA_REGISTRO": [{ ErrorMessage: "Debe ingresar la Hora" }] })
    }
    if ($("#NUMERO_VUELO").val().trim() == "") {
        flg = false;
        objData.push({ "NUMERO_VUELO": [{ ErrorMessage: "Debe ingresar el Número de Vuelo" }] })
    }
    /*if ($("#XID_ORIGEN_IDS").data("kendoComboBox").value() == null || $("#XID_ORIGEN_IDS").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="XID_ORIGEN_IDS_listbox"]').parents("span").addClass("valError");
        objData.push({ "XID_ORIGEN_IDS": [{ ErrorMessage: "Debe seleccionar el Origen" }] })
    }
    if ($("#XID_DESTINO_IDS").data("kendoComboBox").value() == null || $("#XID_DESTINO_IDS").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="XID_DESTINO_IDS_listbox"]').parents("span").addClass("valError");
        objData.push({ "XID_DESTINO_IDS": [{ ErrorMessage: "Debe seleccionar el Destino" }] })
    }*/
    if ($("#XID_FUNCIONAMIENTO_IDS").data("kendoComboBox").value() == null || $("#XID_FUNCIONAMIENTO_IDS").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="XID_FUNCIONAMIENTO_IDS_listbox"]').parents("span").addClass("valError");
        objData.push({ "XID_FUNCIONAMIENTO_IDS": [{ ErrorMessage: "Debe seleccionar el Funcionamiento / Mantenimiento" }] })
    }
    if ($("#XID_SITUACION_IDS").data("kendoComboBox").value() == null || $("#XID_SITUACION_IDS").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="XID_SITUACION_IDS_listbox"]').parents("span").addClass("valError");
        objData.push({ "XID_SITUACION_IDS": [{ ErrorMessage: "Debe seleccionar el Procedimiento de Emergencia" }] })
    }
    if ($("#NUMERO_SERIE").val().trim() == "") {
        flg = false;
        objData.push({ "NUMERO_SERIE": [{ ErrorMessage: "Debe ingresar el Número de Serie" }] })
    }
    if ($("#XID_TIPO_AERONAVE_PA").data("kendoComboBox").value() == null || $("#XID_TIPO_AERONAVE_PA").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="XID_TIPO_AERONAVE_PA_listbox"]').parents("span").addClass("valError");
        objData.push({ "XID_TIPO_AERONAVE_PA": [{ ErrorMessage: "Debe seleccionar el Tipo de Aeronave" }] })
    }
    if ($("#XID_FABRICANTE_PA").data("kendoComboBox").value() == null || $("#XID_FABRICANTE_PA").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="XID_FABRICANTE_PA_listbox"]').parents("span").addClass("valError");
        objData.push({ "XID_FABRICANTE_PA": [{ ErrorMessage: "Debe seleccionar el Fabricante" }] })
    }
    if ($("#XID_MODELO_PA").data("kendoComboBox").value() == null || $("#XID_MODELO_PA").data("kendoComboBox").value() == "" || $("#XID_MODELO_PA").data("kendoComboBox").value() == "0") {
        flg = false;
        $('[aria-owns="XID_MODELO_PA_listbox"]').parents("span").addClass("valError");
        objData.push({ "XID_MODELO_PA": [{ ErrorMessage: "Debe seleccionar el Modelo" }] })
    }/*
    if ($("#TSN_HORA").val().trim() == "") {
        flg = false;
        objData.push({ "TSN_HORA": [{ ErrorMessage: "Debe ingresar el TSN HORA" }] })
    }
    if ($("#TSN_MINUTO").val().trim() == "") {
        flg = false;
        objData.push({ "TSN_MINUTO": [{ ErrorMessage: "Debe ingresar el TSN MINUTO" }] })
    }
    if ($("#TSN_CICLO").val().trim() == "") {
        flg = false;
        objData.push({ "TSN_CICLO": [{ ErrorMessage: "Debe ingresar el TSN CICLO" }] })
    }
    if ($("#TSLMC_HORA").val().trim() == "") {
        flg = false;
        objData.push({ "TSLMC_HORA": [{ ErrorMessage: "Debe ingresar el TSLMC HORA" }] })
    }
    if ($("#TSLMC_MINUTO").val().trim() == "") {
        flg = false;
        objData.push({ "TSLMC_MINUTO": [{ ErrorMessage: "Debe ingresar el TSLMC MINUTO" }] })
    }
    if ($("#TSLMC_CICLO").val().trim() == "") {
        flg = false;
        objData.push({ "TSLMC_CICLO": [{ ErrorMessage: "Debe ingresar el TSLMC CICLO" }] })
    }*/
    
    if (flg) {
        $("#divErrorTabAeronave").hide();
    }
    else {
        $("#divErrorTabAeronave").html('<strong>No se puede grabar</strong><ul id="ulListaErrorTabAeronave"></ul>');
        errorAddJS("divErrorTabAeronave", "ulListaErrorTabAeronave", objData)
    }

    var objDataMotor = [];
    

    $("#tblMotor tr.recorrerfila").each(function (index, element) {

        var ident = $(this).attr("identificador");

        var Item = $(element).find("td").eq(1).html();
        console.log(Item);

        if ($(element).find("#ID_POSICION_MOTOR_" + ident).val() == "0" || $(element).find("#ID_POSICION_MOTOR_" + ident).val() == "") {
            flg = false;
            $('[aria-owns="ID_POSICION_MOTOR_' + ident + '_listbox"]').parents("span").addClass("valError");
            objDataMotor.push({ "ID_POSICION_MOTOR_": [{ ErrorMessage: "En el Item " + Item + ": Debe seleccionar la Posición del Motor" }] })
        }        
        if ($(element).find("#NUMERO_SERIE_MOTOR_" + ident).val() == "") {
            flg = false;
            objDataMotor.push({ "NUMERO_SERIE_MOTOR_": [{ ErrorMessage: "En el Item " + Item + ": Debe ingresar el Número de Serie del Motor" }] })
            errorObject("NUMERO_SERIE_MOTOR_" + ident);
        }
        if ($(element).find("#XID_FABRICANTE_MOTOR_" + ident).val() == "0" || $(element).find("#XID_FABRICANTE_MOTOR_" + ident).val() == "") {
            flg = false;
            $('[aria-owns="XID_FABRICANTE_MOTOR_' + ident + '_listbox"]').parents("span").addClass("valError");
            objDataMotor.push({ "XID_FABRICANTE_MOTOR_": [{ ErrorMessage: "En el Item " + Item + ": Debe seleccionar el Fabricante del Motor" }] })
        }
        if ($(element).find("#XID_MODELO_MOTOR_" + ident).val() == "0" || $(element).find("#XID_MODELO_MOTOR_" + ident).val() == "") {
            flg = false;
            $('[aria-owns="XID_MODELO_MOTOR_' + ident + '_listbox"]').parents("span").addClass("valError");
            objDataMotor.push({ "XID_MODELO_MOTOR_": [{ ErrorMessage: "En el Item " + Item + ": Debe seleccionar el Modelo del Motor" }] })
        }
        if ($(element).find("#TSN_HORA_MOTOR_" + ident).val() == "") {
            flg = false;
            objDataMotor.push({ "TSN_HORA_MOTOR_": [{ ErrorMessage: "En el Item " + Item + ": Debe ingresar el TSN HORA del Motor" }] })
            errorObject("TSN_HORA_MOTOR_" + ident);
        }
        if ($(element).find("#TSN_MINUTO_MOTOR_" + ident).val() == "") {
            flg = false;
            objDataMotor.push({ "TSN_MINUTO_MOTOR_": [{ ErrorMessage: "En el Item " + Item + ": Debe ingresar el TSN MINUTO del Motor" }] })
            errorObject("TSN_MINUTO_MOTOR_" + ident);
        }
        if ($(element).find("#TSN_CICLO_MOTOR_" + ident).val() == "") {
            flg = false;
            objDataMotor.push({ "TSN_CICLO_MOTOR_": [{ ErrorMessage: "En el Item " + Item + ": Debe ingresar el TSN CICLO del Motor" }] })
            errorObject("TSN_CICLO_MOTOR_" + ident);
        }
        if ($(element).find("#TSO_HORA_MOTOR_" + ident).val() == "") {
            flg = false;
            objDataMotor.push({ "TSO_HORA_MOTOR_": [{ ErrorMessage: "En el Item " + Item + ": Debe ingresar el TSO HORA del Motor" }] })
            errorObject("TSO_HORA_MOTOR_" + ident);
        }
        if ($(element).find("#TSO_MINUTO_MOTOR_" + ident).val() == "") {
            flg = false;
            objDataMotor.push({ "TSO_MINUTO_MOTOR_": [{ ErrorMessage: "En el Item " + Item + ": Debe ingresar el TSO MINUTO del Motor" }] })
            errorObject("TSO_MINUTO_MOTOR_" + ident);
        }
        if ($(element).find("#TSO_CICLO_MOTOR_" + ident).val() == "") {
            flg = false;
            objDataMotor.push({ "TSO_CICLO_MOTOR_": [{ ErrorMessage: "En el Item " + Item + ": Debe ingresar el TSO CICLO del Motor" }] })
            errorObject("TSO_CICLO_MOTOR_" + ident);
        }


    });

    if (flg) {
        $("#divErrorTabMotor").hide();
    }
    else {
        $("#divErrorTabMotor").html('<strong>No se puede grabar</strong><ul id="ulListaErrorTabMotor"></ul>');
        errorAddJS("divErrorTabMotor", "ulListaErrorTabMotor", objDataMotor)
    }


    var objDataHelice = [];
    
    $("#tblHelice tr.recorrerfila").each(function (index, element) {

        var ident = $(this).attr("identificador");

        var Item = $(element).find("td").eq(1).html();
        console.log(Item);

        if ($(element).find("#ID_POSICION_HELICE_" + ident).val() == "0" || $(element).find("#ID_POSICION_HELICE_" + ident).val() == "") {
            flg = false;
            $('[aria-owns="ID_POSICION_HELICE_' + ident + '_listbox"]').parents("span").addClass("valError");
            objDataHelice.push({ "ID_POSICION_HELICE_": [{ ErrorMessage: "En el Item " + Item + ": Debe seleccionar la Posición del Hélice" }] })
        }
        if ($(element).find("#NUMERO_SERIE_HELICE_" + ident).val() == "") {
            flg = false;
            objDataHelice.push({ "NUMERO_SERIE_HELICE_": [{ ErrorMessage: "En el Item " + Item + ": Debe ingresar el Número de Serie del Hélice" }] })
            errorObject("NUMERO_SERIE_HELICE_" + ident);
        }
        if ($(element).find("#XID_FABRICANTE_HELICE_" + ident).val() == "0" || $(element).find("#XID_FABRICANTE_HELICE_" + ident).val() == "") {
            flg = false;
            $('[aria-owns="XID_FABRICANTE_HELICE_' + ident + '_listbox"]').parents("span").addClass("valError");
            objDataHelice.push({ "XID_FABRICANTE_HELICE_": [{ ErrorMessage: "En el Item " + Item + ": Debe seleccionar el Fabricante del Hélice" }] })
        }
        if ($(element).find("#XID_MODELO_HELICE_" + ident).val() == "0" || $(element).find("#XID_MODELO_HELICE_" + ident).val() == "") {
            flg = false;
            $('[aria-owns="XID_MODELO_HELICE_' + ident + '_listbox"]').parents("span").addClass("valError");
            objDataHelice.push({ "XID_MODELO_HELICE_": [{ ErrorMessage: "En el Item " + Item + ": Debe seleccionar el Modelo del Hélice" }] })
        }
        if ($(element).find("#TSN_HORA_HELICE_" + ident).val() == "") {
            flg = false;
            objDataHelice.push({ "TSN_HORA_HELICE_": [{ ErrorMessage: "En el Item " + Item + ": Debe ingresar el TSN HORA del Hélice" }] })
            errorObject("TSN_HORA_HELICE_" + ident);
        }
        if ($(element).find("#TSN_MINUTO_HELICE_" + ident).val() == "") {
            flg = false;
            objDataHelice.push({ "TSN_MINUTO_HELICE_": [{ ErrorMessage: "En el Item " + Item + ": Debe ingresar el TSN MINUTO del Hélice" }] })
            errorObject("TSN_MINUTO_HELICE_" + ident);
        }
        if ($(element).find("#TSN_CICLO_HELICE_" + ident).val() == "") {
            flg = false;
            objDataHelice.push({ "TSN_CICLO_HELICE_": [{ ErrorMessage: "En el Item " + Item + ": Debe ingresar el TSN CICLO del Hélice" }] })
            errorObject("TSN_CICLO_HELICE_" + ident);
        }
        if ($(element).find("#TSO_HORA_HELICE_" + ident).val() == "") {
            flg = false;
            objDataHelice.push({ "TSO_HORA_HELICE_": [{ ErrorMessage: "En el Item " + Item + ": Debe ingresar el TSO HORA del Hélice" }] })
            errorObject("TSO_HORA_HELICE_" + ident);
        }
        if ($(element).find("#TSO_MINUTO_HELICE_" + ident).val() == "") {
            flg = false;
            objDataHelice.push({ "TSO_MINUTO_HELICE_": [{ ErrorMessage: "En el Item " + Item + ": Debe ingresar el TSO MINUTO del Hélice" }] })
            errorObject("TSO_MINUTO_HELICE_" + ident);
        }
        if ($(element).find("#TSO_CICLO_HELICE_" + ident).val() == "") {
            flg = false;
            objDataHelice.push({ "TSO_CICLO_HELICE_": [{ ErrorMessage: "En el Item " + Item + ": Debe ingresar el TSO CICLO del Hélice" }] })
            errorObject("TSO_CICLO_HELICE_" + ident);
        }


    });

    if (flg) {
        $("#divErrorTabHelice").hide();
    }
    else {
        $("#divErrorTabHelice").html('<strong>No se puede grabar</strong><ul id="ulListaErrorTabHelice"></ul>');
        errorAddJS("divErrorTabHelice", "ulListaErrorTabHelice", objDataHelice)
    }

    var objDataHelicoptero = [];

    $("#tblHelicoptero tr.recorrerfila").each(function (index, element) {

        var ident = $(this).attr("identificador");

        var Item = $(element).find("td").eq(1).html();
        console.log(Item);

        if ($(element).find("#ID_POSICION_HELICOPTERO_" + ident).val() == "0" || $(element).find("#ID_POSICION_HELICOPTERO_" + ident).val() == "") {
            flg = false;
            $('[aria-owns="ID_POSICION_HELICOPTERO_' + ident + '_listbox"]').parents("span").addClass("valError");
            objDataHelicoptero.push({ "ID_POSICION_HELICOPTERO_": [{ ErrorMessage: "En el Item " + Item + ": Debe seleccionar la Posición del Helicóptero" }] })
        }
        if ($(element).find("#NUMERO_SERIE_HELICOPTERO_" + ident).val() == "") {
            flg = false;
            objDataHelicoptero.push({ "NUMERO_SERIE_HELICOPTERO_": [{ ErrorMessage: "En el Item " + Item + ": Debe ingresar el Número de Serie del Helicóptero" }] })
            errorObject("NUMERO_SERIE_HELICOPTERO_" + ident);
        }
        if ($(element).find("#XID_FABRICANTE_HELICOPTERO_" + ident).val() == "0" || $(element).find("#XID_FABRICANTE_HELICOPTERO_" + ident).val() == "") {
            flg = false;
            $('[aria-owns="XID_FABRICANTE_HELICOPTERO_' + ident + '_listbox"]').parents("span").addClass("valError");
            objDataHelicoptero.push({ "XID_FABRICANTE_HELICOPTERO_": [{ ErrorMessage: "En el Item " + Item + ": Debe seleccionar el Fabricante del Helicóptero" }] })
        }
        if ($(element).find("#XID_MODELO_HELICOPTERO_" + ident).val() == "0" || $(element).find("#XID_MODELO_HELICE_" + ident).val() == "") {
            flg = false;
            $('[aria-owns="XID_MODELO_HELICOPTERO_' + ident + '_listbox"]').parents("span").addClass("valError");
            objDataHelicoptero.push({ "XID_MODELO_HELICOPTERO_": [{ ErrorMessage: "En el Item " + Item + ": Debe seleccionar el Modelo del Helicóptero" }] })
        }
        if ($(element).find("#TSN_HORA_HELICOPTERO_" + ident).val() == "") {
            flg = false;
            objDataHelicoptero.push({ "TSN_HORA_HELICOPTERO_": [{ ErrorMessage: "En el Item " + Item + ": Debe ingresar el TSN HORA del Helicóptero" }] })
            errorObject("TSN_HORA_HELICOPTERO_" + ident);
        }
        if ($(element).find("#TSN_MINUTO_HELICOPTERO_" + ident).val() == "") {
            flg = false;
            objDataHelicoptero.push({ "TSN_MINUTO_HELICOPTERO_": [{ ErrorMessage: "En el Item " + Item + ": Debe ingresar el TSN MINUTO del Helicóptero" }] })
            errorObject("TSN_MINUTO_HELICOPTERO_" + ident);
        }
        if ($(element).find("#TSN_CICLO_HELICOPTERO_" + ident).val() == "") {
            flg = false;
            objDataHelicoptero.push({ "TSN_CICLO_HELICOPTERO_": [{ ErrorMessage: "En el Item " + Item + ": Debe ingresar el TSN CICLO del Helicóptero" }] })
            errorObject("TSN_CICLO_HELICOPTERO_" + ident);
        }
        if ($(element).find("#TSO_HORA_HELICOPTERO_" + ident).val() == "") {
            flg = false;
            objDataHelicoptero.push({ "TSO_HORA_HELICOPTERO_": [{ ErrorMessage: "En el Item " + Item + ": Debe ingresar el TSO HORA del Helicóptero" }] })
            errorObject("TSO_HORA_HELICOPTERO_" + ident);
        }
        if ($(element).find("#TSO_MINUTO_HELICOPTERO_" + ident).val() == "") {
            flg = false;
            objDataHelicoptero.push({ "TSO_MINUTO_HELICOPTERO_": [{ ErrorMessage: "En el Item " + Item + ": Debe ingresar el TSO MINUTO del Helicóptero" }] })
            errorObject("TSO_MINUTO_HELICOPTERO_" + ident);
        }
        if ($(element).find("#TSO_CICLO_HELICOPTERO_" + ident).val() == "") {
            flg = false;
            objDataHelicoptero.push({ "TSO_CICLO_HELICOPTERO_": [{ ErrorMessage: "En el Item " + Item + ": Debe ingresar el TSO CICLO del Helicóptero" }] })
            errorObject("TSO_CICLO_HELICOPTERO_" + ident);
        }


    });

    if (flg) {
        $("#divErrorTabHelicoptero").hide();
    }
    else {
        $("#divErrorTabHelicoptero").html('<strong>No se puede grabar</strong><ul id="ulListaErrorTabHelicoptero"></ul>');
        errorAddJS("divErrorTabHelicoptero", "ulListaErrorTabHelicoptero", objDataHelicoptero)
    }
    
    return flg;
}

function validSuceso() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;
    var objAtributo = "";


    $("#tblComponente tr.recorrerfila").each(function (index, element) {
        
        var ident = $(this).attr("identificador");

        var Item = $(element).find("td").eq(1).html();

        if ($(element).find("#XID_CODIGO_ATA_" + ident).val() == "0" || $(element).find("#XID_CODIGO_ATA_" + ident).val() == "") {
            flg = false;
            $('[aria-owns="XID_CODIGO_ATA_' + ident + '_listbox"]').parents("span").addClass("valError");
            objData.push({ "XID_CODIGO_ATA_": [{ ErrorMessage: "En el Item " + Item + ": Debe seleccionar el Código ATA" }] })
        }
        /*
        if ($(element).find("#CODIGO_ATA_" + ident).val() == "") {
            objAtributo = "CODIGO_ATA_" + ident;
            flg = false;
            objData.push({ "CODIGO_ATA_": [{ ErrorMessage: "En el Item " + Item + ": Debe ingresar un Codigo ATA" }] })            
            errorObject("CODIGO_ATA_" + ident);
        }
        if ($(element).find("#SISTEMA_" + ident).val() == "") {
            flg = false;
            objData.push({ "SISTEMA_": [{ ErrorMessage: "En el Item " + Item + ": Debe ingresar el Sistema" }] })
            errorObject("SISTEMA_" + ident);
        }
        if ($(element).find("#NOMBRE_" + ident).val() == "") {
            flg = false;
            objData.push({ "NOMBRE_": [{ ErrorMessage: "En el Item " + Item + ": Debe ingresar el Nombre" }] })
            errorObject("NOMBRE_" + ident);
        }
        if ($(element).find("#FABRICANTE_" + ident).val() == "") {
            flg = false;
            objData.push({ "FABRICANTE_": [{ ErrorMessage: "En el Item " + Item + ": Debe ingresar el Fabricante" }] })
            errorObject("FABRICANTE_" + ident);
        }
        if ($(element).find("#MODELO_" + ident).val() == "") {
            flg = false;
            objData.push({ "MODELO_": [{ ErrorMessage: "En el Item " + Item + ": Debe ingresar el Modelo" }] })
            errorObject("MODELO_" + ident);
        }
        if ($(element).find("#NUMERO_SERIE_" + ident).val() == "") {
            flg = false;
            objData.push({ "NUMERO_SERIE_": [{ ErrorMessage: "En el Item " + Item + ": Debe ingresar el Número de Serie" }] })
            errorObject("NUMERO_SERIE_" + ident);
        }
        if ($(element).find("#NUMERO_PARTE_" + ident).val() == "") {
            flg = false;
            objData.push({ "NUMERO_PARTE_": [{ ErrorMessage: "En el Item " + Item + ": Debe ingresar el Número de Parte" }] })
            errorObject("NUMERO_PARTE_" + ident);
        }
        if ($(element).find("#TSN_HORA_" + ident).val() == "") {
            flg = false;
            objData.push({ "TSN_HORA_": [{ ErrorMessage: "En el Item " + Item + ": Debe ingresar el TSN HORA" }] })
            errorObject("TSN_HORA_" + ident);
        }
        if ($(element).find("#TSN_MINUTO_" + ident).val() == "") {
            flg = false;
            objData.push({ "TSN_MINUTO_": [{ ErrorMessage: "En el Item " + Item + ": Debe ingresar el TSN MINUTO" }] })
            errorObject("TSN_MINUTO_" + ident);
        }
        if ($(element).find("#TSO_HORA_" + ident).val() == "") {
            flg = false;
            objData.push({ "TSO_HORA_": [{ ErrorMessage: "En el Item " + Item + ": Debe ingresar el TSO HORA" }] })
            errorObject("TSO_HORA_" + ident);
        }
        if ($(element).find("#TSO_MINUTO_" + ident).val() == "") {
            flg = false;
            objData.push({ "TSO_MINUTO_": [{ ErrorMessage: "En el Item " + Item + ": Debe ingresar el TSO MINUTO" }] })
            errorObject("TSO_MINUTO_" + ident);
        }*/
        if ($(element).find("#XID_COMPONENTE_PARTE_IDS_" + ident).val() == "0" || $(element).find("#XID_COMPONENTE_PARTE_IDS_" + ident).val() == "") {
            flg = false;            
            $('[aria-owns="XID_COMPONENTE_PARTE_IDS_' + ident + '_listbox"]').parents("span").addClass("valError");
            objData.push({ "XID_COMPONENTE_PARTE_IDS_": [{ ErrorMessage: "En el Item " + Item + ": Debe seleccionar el Estado" }] })
        }

       
    });

    if ($("#T_GENM_SUCESO_AERONAVE_IDS_XID_CAUSA_FALLO_IDS").data("kendoComboBox").value() == null || $("#T_GENM_SUCESO_AERONAVE_IDS_XID_CAUSA_FALLO_IDS").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="T_GENM_SUCESO_AERONAVE_IDS_XID_CAUSA_FALLO_IDS_listbox"]').parents("span").addClass("valError");
        objData.push({ "T_GENM_SUCESO_AERONAVE_IDS_XID_CAUSA_FALLO_IDS": [{ ErrorMessage: "Debe seleccionar la Causa del Fallo, Defecto o Mal Funcionamiento" }] })
    }
    if ($("#T_GENM_SUCESO_AERONAVE_IDS_OBS_SUCESO_1").val().trim() == "") {
        flg = false;
        objData.push({ "T_GENM_SUCESO_AERONAVE_IDS_OBS_SUCESO_1": [{ ErrorMessage: "Debe ingresar la descripción del Suceso" }] })
    }

    if (flg) {
        $("#divErrorTabSuceso").hide();
    }
    else {
        $("#divErrorTabSuceso").html('<strong>No se puede grabar</strong><ul id="ulListaErrorTabSuceso"></ul>');
        errorAddJS("divErrorTabSuceso", "ulListaErrorTabSuceso", objData)
    }


    return flg;
}

function validCorrectiva() {
    console.log('qq');
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($("#T_GENM_ACCION_CORRECTIVA_IDS_XID_CARGO_IDS").data("kendoComboBox").value() == null || $("#T_GENM_ACCION_CORRECTIVA_IDS_XID_CARGO_IDS").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="T_GENM_ACCION_CORRECTIVA_IDS_XID_CARGO_IDS_listbox"]').parents("span").addClass("valError");
        objData.push({ "T_GENM_ACCION_CORRECTIVA_IDS_XID_CARGO_IDS": [{ ErrorMessage: "Debe seleccionar la persona que realizo la Acción Correctiva" }] })
    }
    else {
        if ($("#T_GENM_ACCION_CORRECTIVA_IDS_XID_CARGO_IDS").data("kendoComboBox").value() == $("#FLG_CARGO").val())
        {
            if ($("#T_GENM_ACCION_CORRECTIVA_IDS_XID_PERSONA_JURIDICA").data("kendoComboBox").value() == null || $("#T_GENM_ACCION_CORRECTIVA_IDS_XID_PERSONA_JURIDICA").data("kendoComboBox").value() == "")
            {
                flg = false;
                $('[aria-owns="T_GENM_ACCION_CORRECTIVA_IDS_XID_PERSONA_JURIDICA_listbox"]').parents("span").addClass("valError");
                objData.push({ "T_GENM_ACCION_CORRECTIVA_IDS_XID_PERSONA_JURIDICA": [{ ErrorMessage: "Debe seleccionar la Razón Social" }] })
            }
        }
        else
        {
            if ($("#T_GENM_ACCION_CORRECTIVA_IDS_NOMBRE").val().trim() == "") {
                flg = false;
                objData.push({ "T_GENM_ACCION_CORRECTIVA_IDS_NOMBRE": [{ ErrorMessage: "Debe ingresar el nombre" }] })
            }
        }
    }
    /*
    if ($("#T_GENM_ACCION_CORRECTIVA_IDS_NRO_LICENCIA").val().trim() == "") {
        flg = false;
        objData.push({ "T_GENM_ACCION_CORRECTIVA_IDS_NRO_LICENCIA": [{ ErrorMessage: "Debe ingresar el Número de Licencia" }] })
    }
    if ($("#T_GENM_ACCION_CORRECTIVA_IDS_CERTIFICADO").val().trim() == "") {
        flg = false;
        objData.push({ "T_GENM_ACCION_CORRECTIVA_IDS_CERTIFICADO": [{ ErrorMessage: "Debe ingresar el Número de Certificado" }] })
    }
    
    if ($("#T_GENM_ACCION_CORRECTIVA_IDS_OBS_CORRECTIVA_1").val().trim() == "") {
        flg = false;
        objData.push({ "T_GENM_ACCION_CORRECTIVA_IDS_OBS_CORRECTIVA_1": [{ ErrorMessage: "Debe ingresar la Descrìpcion de la Accion Correctiva" }] })
    }
    if ($("#T_GENM_ACCION_CORRECTIVA_IDS_DOCUMENTO_REFERENCIA").val().trim() == "") {
        flg = false;
        objData.push({ "T_GENM_ACCION_CORRECTIVA_IDS_DOCUMENTO_REFERENCIA": [{ ErrorMessage: "Debe ingresar el Documento de Referencia" }] })
    }
    */
    if ($("#T_GENM_ACCION_CORRECTIVA_IDS_XID_SITUACION_IDS").data("kendoComboBox").value() == null || $("#T_GENM_ACCION_CORRECTIVA_IDS_XID_SITUACION_IDS").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="T_GENM_ACCION_CORRECTIVA_IDS_XID_SITUACION_IDS_listbox"]').parents("span").addClass("valError");
        objData.push({ "T_GENM_ACCION_CORRECTIVA_IDS_XID_SITUACION_IDS": [{ ErrorMessage: "Debe seleccionar el Cambio / Instalacion Componente" }] })
    }
    

    $("#tblComponenteCorrectiva tr.recorrerfila").each(function (index, element) {

        var ident = $(this).attr("identificador");

        var Item = $(element).find("td").eq(1).html();
        console.log(Item);
                
        if ($(element).find("#CORRECTIVA_NOMBRE_" + ident).val() == "") {
            flg = false;
            objData.push({ "CORRECTIVA_NOMBRE_": [{ ErrorMessage: "En el Item " + Item + ": Debe ingresar el Nombre" }] })
            errorObject("CORRECTIVA_NOMBRE_" + ident);
        }
        if ($(element).find("#CORRECTIVA_FABRICANTE_" + ident).val() == "") {
            flg = false;
            objData.push({ "CORRECTIVA_FABRICANTE_": [{ ErrorMessage: "En el Item " + Item + ": Debe ingresar el Fabricante" }] })
            errorObject("CORRECTIVA_FABRICANTE_" + ident);
        }
        if ($(element).find("#CORRECTIVA_MODELO_" + ident).val() == "") {
            flg = false;
            objData.push({ "CORRECTIVA_MODELO_": [{ ErrorMessage: "En el Item " + Item + ": Debe ingresar el Modelo" }] })
            errorObject("CORRECTIVA_MODELO_" + ident);
        }
        if ($(element).find("#CORRECTIVA_NUMERO_SERIE_" + ident).val() == "") {
            flg = false;
            objData.push({ "CORRECTIVA_NUMERO_SERIE_": [{ ErrorMessage: "En el Item " + Item + ": Debe ingresar el Número de Serie" }] })
            errorObject("CORRECTIVA_NUMERO_SERIE_" + ident);
        }
        if ($(element).find("#CORRECTIVA_NUMERO_PARTE_" + ident).val() == "") {
            flg = false;
            objData.push({ "CORRECTIVA_NUMERO_PARTE_": [{ ErrorMessage: "En el Item " + Item + ": Debe ingresar el Número de Parte" }] })
            errorObject("CORRECTIVA_NUMERO_PARTE_" + ident);
        }
        if ($(element).find("#CORRECTIVA_TSN_HORA_" + ident).val() == "") {
            flg = false;
            objData.push({ "CORRECTIVA_TSN_HORA_": [{ ErrorMessage: "En el Item " + Item + ": Debe ingresar el TSN HORA" }] })
            errorObject("CORRECTIVA_TSN_HORA_" + ident);
        }
        if ($(element).find("#CORRECTIVA_TSN_MINUTO_" + ident).val() == "") {
            flg = false;
            objData.push({ "CORRECTIVA_TSN_MINUTO_": [{ ErrorMessage: "En el Item " + Item + ": Debe ingresar el TSN MINUTO" }] })
            errorObject("CORRECTIVA_TSN_MINUTO_" + ident);
        }
        if ($(element).find("#CORRECTIVA_TSO_HORA_" + ident).val() == "") {
            flg = false;
            objData.push({ "CORRECTIVA_TSO_HORA_": [{ ErrorMessage: "En el Item " + Item + ": Debe ingresar el TSO HORA" }] })
            errorObject("CORRECTIVA_TSO_HORA_" + ident);
        }
        if ($(element).find("#CORRECTIVA_TSO_MINUTO_" + ident).val() == "") {
            flg = false;
            objData.push({ "CORRECTIVA_TSO_MINUTO_": [{ ErrorMessage: "En el Item " + Item + ": Debe ingresar el TSO MINUTO" }] })
            errorObject("CORRECTIVA_TSO_MINUTO_" + ident);
        }
        if ($(element).find("#CORRECTIVA_XID_COMPONENTE_PARTE_IDS_" + ident).val() == "0" || $(element).find("#CORRECTIVA_XID_COMPONENTE_PARTE_IDS_" + ident).val() == "") {
            flg = false;
            $('[aria-owns="CORRECTIVA_XID_COMPONENTE_PARTE_IDS_' + ident + '_listbox"]').parents("span").addClass("valError");
            objData.push({ "CORRECTIVA_XID_COMPONENTE_PARTE_IDS_": [{ ErrorMessage: "En el Item " + Item + ": Debe seleccionar el Estado" }] })
        }

    });

    

    if (flg) {
        $("#divErrorTabCorrectiva").hide();
    }
    else {
        $("#divErrorTabCorrectiva").html('<strong>No se puede grabar</strong><ul id="ulListaErrorTabCorrectiva"></ul>');
        errorAddJS("divErrorTabCorrectiva", "ulListaErrorTabCorrectiva", objData)
    }


    return flg;
}

function validPreventiva() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;


    $("#tblDefecto tr.recorrerfila").each(function (index, element) {

        var ident = $(this).attr("identificador");

        var Item = $(element).find("td").eq(2).html();
                
        if ($(element).find("#XID_SITUACION_IDS_" + ident).val() == "0" || $(element).find("#XID_SITUACION_IDS_" + ident).val() == "") {
            flg = false;
            objData.push({ "XID_SITUACION_IDS_": [{ ErrorMessage: "En el Item " + Item + ": Debe seleccionar el Estado" }] })
            errorObject("XID_SITUACION_IDS_" + ident);
        }


    });

    if ($("#T_GENM_ACCION_PREVENTIVA_IDS_XID_CARGO_IDS").data("kendoComboBox").value() == null || $("#T_GENM_ACCION_PREVENTIVA_IDS_XID_CARGO_IDS").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="T_GENM_ACCION_PREVENTIVA_IDS_XID_CARGO_IDS_listbox"]').parents("span").addClass("valError");
        objData.push({ "T_GENM_ACCION_PREVENTIVA_IDS_XID_CARGO_IDS": [{ ErrorMessage: "Debe seleccionar la persona que realizo la Acción Preventiva" }] })
    }
    else
    {
        if ($("#T_GENM_ACCION_PREVENTIVA_IDS_XID_CARGO_IDS").data("kendoComboBox").value() == $("#FLG_CARGO").val()) {
            if ($("#T_GENM_ACCION_PREVENTIVA_IDS_XID_PERSONA_JURIDICA").data("kendoComboBox").value() == null || $("#T_GENM_ACCION_PREVENTIVA_IDS_XID_PERSONA_JURIDICA").data("kendoComboBox").value() == "")
            {
                flg = false;
                $('[aria-owns="T_GENM_ACCION_PREVENTIVA_IDS_XID_PERSONA_JURIDICA_listbox"]').parents("span").addClass("valError");
                objData.push({ "T_GENM_ACCION_PREVENTIVA_IDS_XID_PERSONA_JURIDICA": [{ ErrorMessage: "Debe seleccionar la Razón Social" }] })
            }
        }
        else {
            if ($("#T_GENM_ACCION_PREVENTIVA_IDS_NOMBRE").val().trim() == "") {
                flg = false;
                objData.push({ "T_GENM_ACCION_PREVENTIVA_IDS_NOMBRE": [{ ErrorMessage: "Debe ingresar el nombre" }] })
            }
        }
    }
    /*
    if ($("#T_GENM_ACCION_PREVENTIVA_IDS_NOMBRE").val().trim() == "") {
        flg = false;
        objData.push({ "T_GENM_ACCION_PREVENTIVA_IDS_NOMBRE": [{ ErrorMessage: "Debe ingresar el nombre" }] })
    }
    if ($("#T_GENM_ACCION_PREVENTIVA_IDS_NRO_LICENCIA").val().trim() == "") {
        flg = false;
        objData.push({ "T_GENM_ACCION_PREVENTIVA_IDS_NRO_LICENCIA": [{ ErrorMessage: "Debe ingresar el Número de Licencia" }] })
    }
    if ($("#T_GENM_ACCION_PREVENTIVA_IDS_CERTIFICADO").val().trim() == "") {
        flg = false;
        objData.push({ "T_GENM_ACCION_PREVENTIVA_IDS_CERTIFICADO": [{ ErrorMessage: "Debe ingresar el Número de Certificado" }] })
    }
    if ($("#T_GENM_ACCION_PREVENTIVA_IDS_OBS_PREVENTIVA_1").val().trim() == "") {
        flg = false;
        objData.push({ "T_GENM_ACCION_PREVENTIVA_IDS_OBS_PREVENTIVA_1": [{ ErrorMessage: "Debe ingresar la Descrìpcion de la Accion Preventiva" }] })
    }
    */

    if (flg) {
        $("#divErrorTabPreventiva").hide();
    }
    else {
        $("#divErrorTabPreventiva").html('<strong>No se puede grabar</strong><ul id="ulListaErrorTabPreventiva"></ul>');
        errorAddJS("divErrorTabPreventiva", "ulListaErrorTabPreventiva", objData)
    }


    return flg;
}

function saveGeneral() {
    
    var datoflag = false;

    var objAeronaveAjax = {
        XID_AERONAVE_IDS: $("#XID_AERONAVE_IDS").val(),
        MATRICULA: $("#MATRICULA").val(),        
        XID_PERSONA_JURIDICA: $("#XID_PERSONA_JURIDICA").data("kendoComboBox").value(),
        FECH_REGISTRO: $("#FECH_REGISTRO").val(),
        HORA_REGISTRO: $("#HORA_REGISTRO").val(),
        NUMERO_VUELO: $("#NUMERO_VUELO").val(),
        XID_ORIGEN_IDS: $("#XID_ORIGEN_IDS").data("kendoComboBox").value(),
        XID_DESTINO_IDS: $("#XID_DESTINO_IDS").data("kendoComboBox").value(),
        XID_FUNCIONAMIENTO_IDS: $("#XID_FUNCIONAMIENTO_IDS").data("kendoComboBox").value(),
        XID_SITUACION_IDS: $("#XID_SITUACION_IDS").data("kendoComboBox").value(),
        NUMERO_SERIE: $("#NUMERO_SERIE").val(),
        XID_TIPO_AERONAVE_PA: $("#XID_TIPO_AERONAVE_PA").data("kendoComboBox").value(),
        XID_FABRICANTE_PA: $("#XID_FABRICANTE_PA").data("kendoComboBox").value(),
        XID_MODELO_PA: $("#XID_MODELO_PA").data("kendoComboBox").value(),
        TSN_HORA: $("#TSN_HORA").val(),
        TSN_MINUTO: $("#TSN_MINUTO").val(),
        TSN_CICLO: $("#TSN_CICLO").val(),
        TSLMC_HORA: $("#TSLMC_HORA").val(),
        TSLMC_MINUTO: $("#TSLMC_MINUTO").val(),
        TSLMC_CICLO: $("#TSLMC_CICLO").val()
    }

    var objMotorAjax = [];

    $("#tblMotor tr.recorrerfila").each(function (index, element) {       
        
        var ident = $(this).attr("identificador");

        var dataMotor = {            
            XID_AERONAVE_IDS: $("#XID_AERONAVE_IDS").val(),
            XID_MOTOR_AERONAVE_IDS: $(element).find("#XID_MOTOR_AERONAVE_IDS_" + ident).val(),
            ID_POSICION_MOTOR_PA: $(element).find("#ID_POSICION_MOTOR_" + ident + "  option:selected").val(),
            NUMERO_SERIE: $(element).find("#NUMERO_SERIE_MOTOR_" + ident).val(),
            XID_FABRICANTE_PA: $(element).find(".sltchangefabricantemot_" + ident + "  option:selected").val(),
            XID_MODELO_PA: $(element).find(".sltchangemodelomot_" + ident + "  option:selected").val(),
            TSN_HORA: $(element).find("#TSN_HORA_MOTOR_" + ident).val(),
            TSN_MINUTO: $(element).find("#TSN_MINUTO_MOTOR_" + ident).val(),
            TSN_CICLOS: $(element).find("#TSN_CICLO_MOTOR_" + ident).val(),
            TSO_HORA: $(element).find("#TSO_HORA_MOTOR_" + ident).val(),
            TSO_MINUTO: $(element).find("#TSO_MINUTO_MOTOR_" + ident).val(),
            TSO_CICLOS: $(element).find("#TSO_CICLO_MOTOR_" + ident).val()
        }

        objMotorAjax.push(dataMotor);
    });

    var objHeliceAjax = [];

    $("#tblHelice tr.recorrerfila").each(function (index, element) {

        var ident = $(this).attr("identificador");

        var dataHelice = {
            XID_AERONAVE_IDS: $("#XID_AERONAVE_IDS").val(),
            XID_HELICE_AERONAVE_IDS: $(element).find("#XID_HELICE_AERONAVE_IDS_" + ident).val(),
            ID_POSICION_HELICES_PA: $(element).find("#ID_POSICION_HELICE_" + ident + "  option:selected").val(),
            NUMERO_SERIE: $(element).find("#NUMERO_SERIE_HELICE_" + ident).val(),
            XID_FABRICANTE_PA: $(element).find(".sltchangefabricanteheli_" + ident + "  option:selected").val(),
            XID_MODELO_PA: $(element).find(".sltchangemodeloheli_" + ident + "  option:selected").val(),
            TSN_HORA: $(element).find("#TSN_HORA_HELICE_" + ident).val(),
            TSN_MINUTO: $(element).find("#TSN_MINUTO_HELICE_" + ident).val(),
            TSN_CICLOS: $(element).find("#TSN_CICLO_HELICE_" + ident).val(),
            TSO_HORA: $(element).find("#TSO_HORA_HELICE_" + ident).val(),
            TSO_MINUTO: $(element).find("#TSO_MINUTO_HELICE_" + ident).val(),
            TSO_CICLOS: $(element).find("#TSO_CICLO_HELICE_" + ident).val()
        }

        objHeliceAjax.push(dataHelice);
    });

    var objHelicopteroAjax = [];

    $("#tblHelicoptero tr.recorrerfila").each(function (index, element) {

        var ident = $(this).attr("identificador");

        var dataHelicoptero = {
            XID_AERONAVE_IDS: $("#XID_AERONAVE_IDS").val(),
            XID_HELICOPTERO_AERONAVE_IDS: $(element).find("#XID_HELICOPTERO_AERONAVE_IDS_" + ident).val(),
            ID_TIPO_HELICOPTERO_PA: $(element).find("#ID_POSICION_HELICOPTERO_" + ident + "  option:selected").val(),
            NUMERO_SERIE: $(element).find("#NUMERO_SERIE_HELICOPTERO_" + ident).val(),
            XID_FABRICANTE_PA: $(element).find(".sltchangefabricantehelicop_" + ident + "  option:selected").val(),
            XID_MODELO_PA: $(element).find(".sltchangemodelohelicop_" + ident + "  option:selected").val(),
            TSN_HORA: $(element).find("#TSN_HORA_HELICOPTERO_" + ident).val(),
            TSN_MINUTO: $(element).find("#TSN_MINUTO_HELICOPTERO_" + ident).val(),
            TSN_CICLOS: $(element).find("#TSN_CICLO_HELICOPTERO_" + ident).val(),
            TSO_HORA: $(element).find("#TSO_HORA_HELICOPTERO_" + ident).val(),
            TSO_MINUTO: $(element).find("#TSO_MINUTO_HELICOPTERO_" + ident).val(),
            TSO_CICLOS: $(element).find("#TSO_CICLO_HELICOPTERO_" + ident).val()
        }

        objHelicopteroAjax.push(dataHelicoptero);
    });

    console.log(objAeronaveAjax);
    console.log(objMotorAjax);
    console.log(objHeliceAjax);
    console.log(objHelicopteroAjax);
    

    
    $.ajax({
        datatype: 'json',
        url: '/InfoDificultadServicio/SaveGeneral',
        type: 'POST',
        contentType: "application/json",
        data: JSON.stringify({
            objAeronave: objAeronaveAjax,
            ListMotor: objMotorAjax,
            ListHelice: objHeliceAjax,
            ListHelicoptero: objHelicopteroAjax
        }),
        beforeSend: function () {
            bloquoteObject()
        },
        success: function (data) {
            if (!data.rpta) {
                errorAddModelo("divErrorTabAeronave", "ulListaErrorTabAeronave", data.errores);
            } else {
                datoflag = true;
                $("#XID_AERONAVE_IDS").val(data.aeronave);

                datosTablas();
                
                $("#tab1").removeClass('active').addClass('disabled');
                $("#tab2").removeClass('disabled').addClass('active');
                $("#rpt1").removeClass('active');
                $("#rpt2").addClass('active');

            }
            desbloqObject();
        }
    }).fail(function (jqxhr, textStatus, error) {
        var err = textStatus + ', ' + error;
        desbloqObject();
        return datoflag;
    });
    
    
    return datoflag;
    
}

function saveSuceso() {
    var datoflag = false;

    var objComponenteFalla = [];

    $("#tblComponente tr.recorrerfila").each(function (index, element) {

        var ident = $(this).attr("identificador");

        var dataComponente = {
            XID_COMPONENTE_FALLA_IDS: $(element).find("#XID_COMPONENTE_FALLA_IDS_" + ident).val(),
            XID_CODIGO_ATA: $(element).find("#XID_CODIGO_ATA_" + ident + "  option:selected").val(),
            SISTEMA: $(element).find("#SISTEMA_" + ident).val(),
            NOMBRE: $(element).find("#NOMBRE_" + ident).val(),
            NUMERO_SERIE: $(element).find("#NUMERO_SERIE_" + ident).val(),
            NUMERO_PARTE: $(element).find("#NUMERO_PARTE_" + ident).val(),            
            TSN_HORA: $(element).find("#TSN_HORA_" + ident).val(),
            TSN_MINUTO: $(element).find("#TSN_MINUTO_" + ident).val(),
            TSO_HORA: $(element).find("#TSO_HORA_" + ident).val(),
            TSO_MINUTO: $(element).find("#TSO_MINUTO_" + ident).val(),
            XID_COMPONENTE_PARTE_IDS: $(element).find("#XID_COMPONENTE_PARTE_IDS_" + ident + "  option:selected").val(),
            FABRICANTE: $(element).find("#FABRICANTE_" + ident).val(),
            MODELO: $(element).find("#MODELO_" + ident).val(),
            XID_SUB_CODIGO_ATA: $(element).find("#XID_SUB_CODIGO_ATA_" + ident + "  option:selected").val()
        }

        objComponenteFalla.push(dataComponente);
    });

    var objSuceso = {
        XID_SUCESO_AERONAVE_IDS: $("#T_GENM_SUCESO_AERONAVE_IDS_XID_SUCESO_AERONAVE_IDS").val(),
        OBS_SUCESO_1: $("#T_GENM_SUCESO_AERONAVE_IDS_OBS_SUCESO_1").val(),
        XID_CAUSA_FALLO_IDS: $("#T_GENM_SUCESO_AERONAVE_IDS_XID_CAUSA_FALLO_IDS").data("kendoComboBox").value()
    }

    console.log(objComponenteFalla);
    console.log(objSuceso);
    
    $.ajax({
        datatype: 'json',
        url: '/InfoDificultadServicio/SaveSuceso',
        type: 'POST',
        contentType: "application/json",
        data: JSON.stringify({  
            ListComponenteFalla: objComponenteFalla,
            objSuceso: objSuceso,
            objAeronaveIDS: $("#XID_AERONAVE_IDS").val()
        }),
        beforeSend: function () {
            bloquoteObject()
        },
        success: function (data) {
            if (!data.rpta) {
                errorAddModelo("divErrorTabSuceso", "ulListaErrorTabSuceso", data.errores);
            } else {
                datoflag = true;
                $("#T_GENM_SUCESO_AERONAVE_IDS_XID_SUCESO_AERONAVE_IDS").val(data.suceso);

                datosTablas();

                $("#tab2").removeClass('active').addClass('disabled');
                $("#tab3").removeClass('disabled').addClass('active');
                $("#rpt2").removeClass('active');
                $("#rpt3").addClass('active');

            }
            desbloqObject();
        }
    }).fail(function (jqxhr, textStatus, error) {
        var err = textStatus + ', ' + error;
        desbloqObject();
        return datoflag;
    });
    


    return datoflag;
}

function saveCorrectiva() {
    var datoflag = false;

    var objCorrectiva = {
        XID_ACCION_CORRECTIVA_IDS: $("#T_GENM_ACCION_CORRECTIVA_IDS_XID_ACCION_CORRECTIVA_IDS").val(),
        XID_CARGO_IDS: $("#T_GENM_ACCION_CORRECTIVA_IDS_XID_CARGO_IDS").data("kendoComboBox").value(),
        XID_SITUACION_IDS: $("#T_GENM_ACCION_CORRECTIVA_IDS_XID_SITUACION_IDS").data("kendoComboBox").value(),
        NRO_LICENCIA: $("#T_GENM_ACCION_CORRECTIVA_IDS_NRO_LICENCIA").val(),
        CERTIFICADO: $("#T_GENM_ACCION_CORRECTIVA_IDS_CERTIFICADO").val(),
        NOMBRE: $("#T_GENM_ACCION_CORRECTIVA_IDS_NOMBRE").val(),
        DOCUMENTO_REFERENCIA: $("#T_GENM_ACCION_CORRECTIVA_IDS_DOCUMENTO_REFERENCIA").val(),
        OBS_CORRECTIVA_1: $("#T_GENM_ACCION_CORRECTIVA_IDS_OBS_CORRECTIVA_1").val(),
        XID_PERSONA_JURIDICA: $("#T_GENM_ACCION_CORRECTIVA_IDS_XID_PERSONA_JURIDICA").val()
    }

    var objComponenteCorrectiva = [];

    $("#tblComponenteCorrectiva tr.recorrerfila").each(function (index, element) {

        var ident = $(this).attr("identificador");
        var dataComponenteCorrectiva = {
            XID_COMPO_CORRECTIVA_IDS: $(element).find("#CORRECTIVA_XID_COMPONENTE_CORRECTIVA_IDS_" + ident).val(),
            NOMBRE: $(element).find("#CORRECTIVA_NOMBRE_" + ident).val(),
            NUMERO_SERIE: $(element).find("#CORRECTIVA_NUMERO_SERIE_" + ident).val(),
            NUMERO_PARTE: $(element).find("#CORRECTIVA_NUMERO_PARTE_" + ident).val(),
            TSN_HORA: $(element).find("#CORRECTIVA_TSN_HORA_" + ident).val(),
            TSN_MINUTO: $(element).find("#CORRECTIVA_TSN_MINUTO_" + ident).val(),
            TSO_HORA: $(element).find("#CORRECTIVA_TSO_HORA_" + ident).val(),
            TSO_MINUTO: $(element).find("#CORRECTIVA_TSO_MINUTO_" + ident).val(),
            XID_COMPONENTE_PARTE_IDS: $(element).find("#CORRECTIVA_XID_COMPONENTE_PARTE_IDS_" + ident + "  option:selected").val(),
            FABRICANTE: $(element).find("#CORRECTIVA_FABRICANTE_" + ident).val(),
            MODELO: $(element).find("#CORRECTIVA_MODELO_" + ident).val()
        }

        objComponenteCorrectiva.push(dataComponenteCorrectiva);
    });

    console.log(objCorrectiva);
    console.log(objComponenteCorrectiva);

    
    $.ajax({
        datatype: 'json',
        url: '/InfoDificultadServicio/SaveCorrectiva',
        type: 'POST',
        contentType: "application/json",
        data: JSON.stringify({
            objCorrectiva: objCorrectiva,
            ListCompoCorrectiva: objComponenteCorrectiva,
            objAeronaveIDS: $("#XID_AERONAVE_IDS").val()
        }),
        beforeSend: function () {
            bloquoteObject()
        },
        success: function (data) {
            if (!data.rpta) {
                errorAddModelo("divErrorTabCorrectiva", "ulListaErrorTabCorrectiva", data.errores);
            } else {
                datoflag = true;
                $("#T_GENM_ACCION_CORRECTIVA_IDS_XID_ACCION_CORRECTIVA_IDS").val(data.correctiva);

                datosTablas();

                $("#tab3").removeClass('active').addClass('disabled');
                $("#tab4").removeClass('disabled').addClass('active');
                $("#rpt3").removeClass('active');
                $("#rpt4").addClass('active');

            }
            desbloqObject();
        }
    }).fail(function (jqxhr, textStatus, error) {
        var err = textStatus + ', ' + error;
        desbloqObject();
        return datoflag;
    });
    

    return datoflag;
}

function datosTablas() {
    
    $.ajax({
        datatype: 'json',
        url: '/InfoDificultadServicio/tablesAeronave',
        type: 'POST',
        contentType: "application/json",
        data: JSON.stringify({
            Index: $("#XID_AERONAVE_IDS").val()
        }),
        beforeSend: function () {
            bloquoteObject();
        },
        success: function (data) {
            if (!data.rpta) {
                errorAddModelo("divErrorTabAeronave", "ulListaErrorTabAeronave", data.errores);
            } else {
                //carga fabricantes
                l_T_Genm_Fabricante = data.l_T_Genm_Fabricante;
                l_Genm_Posicion_Motor = data.l_Genm_Posicion_Motor;
                l_Genm_Posicion_Helice = data.l_Genm_Posicion_Helice;
                l_Genm_Posicion_Helicoptero = data.l_Genm_Posicion_Helicoptero;
                l_T_Mae_Tipo_Helicoptero = data.l_T_Mae_Tipo_Helicoptero;
                l_T_Genm_Modelo_Motor = data.l_T_Genm_Modelo_Motor;
                l_T_Genm_Modelo_Helice = data.l_T_Genm_Modelo_Helice;
                l_T_Genm_Modelo_Helicoptero = data.l_T_Genm_Modelo_Helicoptero;

                //carga motores
                $("#gridDataMotores").html("");
                $("#gridDataMotores").html(data.StrMotor);


                //Carga Helice
                $("#gridDataHelices").html("");
                $("#gridDataHelices").html(data.StrHelice);

                //Carga Helicoptero
                $("#gridDataHelicoptero").html("");
                $("#gridDataHelicoptero").html(data.StrHelicoptero);

                //Carga Componente
                $("#gridDataComponente").html("");
                $("#gridDataComponente").html(data.StrComponenteFalla);

                //Carga Componente Correctiva
                $("#gridDataComponenteCorrectiva").html("");
                $("#gridDataComponenteCorrectiva").html(data.StrCompCorrectiva);

                //Carga Condicion
                $("#gridDataDefecto").html("");
                $("#gridDataDefecto").html(data.StrCondicion);
                
                //valida campos                        
                $(".clshora").autoNumeric('init', { vMin: 0, vMax: 9999999999999999999999999, aSep: '' });
                $(".clsminuto").autoNumeric('init', { vMin: 0, vMax: 59, aSep: '' });
                $(".clsciclo").autoNumeric('init', { vMin: 0, vMax: 9999999999999999999999999, aSep: '' });
                
                
                $(".micomboposmot").kendoComboBox({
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
                
                $(".micombofabmot").kendoComboBox({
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
                
                $(".micombomodmot").kendoComboBox({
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

                $(".micomboposheli").kendoComboBox({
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
                
                $(".micombofabheli").kendoComboBox({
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
                
                $(".micombomodheli").kendoComboBox({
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

                
                $(".micomboposhelicop").kendoComboBox({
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

                
                $(".micombofabhelicop").kendoComboBox({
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

                
                $(".micombomodhelicop").kendoComboBox({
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


                $(".micombocomponente").kendoComboBox({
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

                $(".micombocomponentecorrec").kendoComboBox({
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

                $(".micombocodigoata").kendoComboBox({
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

                $(".micombosubcodigoata").kendoComboBox({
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

            }
            desbloqObject();
        }
    }).fail(function (jqxhr, textStatus, error) {
        var err = textStatus + ', ' + error;
        desbloqObject();
    });
}

function actulizarItem(id) {
   
    $("#" + id + " tr.recorrerfila").each(function (index, element) {

        $(element).find("td").each(function (i, e) {
            
            if (i == 1) {

                $(e).html(index + 1);

            }
            /*
            if (i == 11) {
                

                var nFilas = index + 1

                console.log(nFilas)
                //$(e).html(index + 1);
                console.log($(e).find("input").removeAttr("id"));
                $(e).find("input").removeAttr("id");
                $(e).find("select").attr("id", "CORRECTIVA_XID_COMPONENTE_PARTE_IDS_" + nFilas);
                //$("#CORRECTIVA_XID_COMPONENTE_PARTE_IDS_" + index + 1).removeAttr("id");
               
            }
            */
            

        });

    });

}
