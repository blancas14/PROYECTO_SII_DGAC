$(document).ready(function () {

    var otro_titulo = $("#idOtroTitulo").val();

    var fecha = new Date();
    var aaaa = fecha.getFullYear();
    var mm = fecha.getMonth() + 1;
    var dia = fecha.getDate();

    $("#FECHA_SUCESO").css("width", "100%").kendoDatePicker({
        max: new Date(aaaa, parseInt(mm) - 1, parseInt(dia))
    });

    $('#datetimepickerHoraRegistro').clockpicker();

    $("#HOUR").autoNumeric('init', { vMin: 0, vMax: 24, aSep: '' });
    $("#MINUTES").autoNumeric('init', { vMin: 0, vMax: 59, aSep: '', lZero: 'keep' });

    //$("#ID_FABRICANTE_PA_").kendoComboBox();
    //$("#ID_MODELO_MOTOR_PA_").kendoComboBox();
    $("#ID_POSICION_MOTOR_PA_").kendoComboBox();

    //$("#ID_MODELO_HELICE_PA_").kendoComboBox();
    $("#ID_POSICION_HELICE_PA_").kendoComboBox();

    //$("#ID_MODELO_HELICOPTERO_PA_").kendoComboBox();
    $("#ID_TIPO_HELICOPTERO_PA_").kendoComboBox();

    $("#ID_COMPONENTE_PARTE_IDS_").kendoComboBox();
    $("#ID_CODIGO_ATA_").kendoComboBox();
    $("#ID_SUB_CODIGO_ATA_").kendoComboBox();

    $("#btnRefreshPerCorrec").hide();
    $("#btnRefreshPerPreven").hide();

    $("#XID_HABILITACION").kendoComboBox({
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

    $("#ID_AERODROMO").kendoComboBox({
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

    $("#ID_TITULO_SUCESO_NO").kendoComboBox({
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
                if (cmb.value() == otro_titulo) {
                    $("#DESC_TITULO").show("slow");
                    $("#DESC_TITULO").val('');
                    $("#DESC_TITULO").toggleEnable();
                } else {
                    $("#DESC_TITULO").show("slow");
                    $("#DESC_TITULO").val(cmb.text());
                    $("#DESC_TITULO").toggleDisable();
                }

            }
        }
    });

    $("#XID_AERONAVE_PA").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            $("#divErrorMatricula").hide();
            var cmb = this;
            // selectedIndex of -1 indicates custom value
            if (cmb.selectedIndex < 0) {
                cmb.value('');
                $("#divIDS").html('');
            } else {
                //LimpiarMatricula();
                if ($.trim($("#XID_AERONAVE_PA").data("kendoComboBox").value()) != "" && $("#XID_AERONAVE_PA").data("kendoComboBox").value() != null) {

                    $.ajax({
                        type: 'GET',
                        url: '/NotificacionObligatoria/CargarDatosIDS',
                        data: {
                            Index: $("#XID_AERONAVE_PA").data("kendoComboBox").value(),
                            Id_Suceso: $("#XID_SUCESO_NO").val()
                        },
                        datatype: "html",
                        beforeSend: function () {
                            bloquoteObject();
                        },
                        success: function (data) {
                            $('#divIDS').html(data);

                            CargarCampos();

                            desbloqObject();
                        },
                        error: function (request, status, error) {
                            alert('error');
                            desbloqObject();
                        }
                    });

                } else {
                    $("#XID_AERONAVE_PA").data("kendoComboBox").value('');
                    $("#divIDS").html('');
                }
            }
        }
    });

    $('#file_archivo').fileinput({
        language: 'es',
        showUpload: false,
        maxFileSize: 5242880,
        //maxFileCount: 5,
        showPreview: false,
        browseLabel: '',
        removeLabel: '',
        allowedFileExtensions: ['docx', 'xlsx', 'pptx', 'pdf', 'doc', 'xls', 'ppt', 'png', 'jpg', 'jpeg', 'txt', 'avi', 'mpeg', 'rar', 'zip', 'mp4']
    });

    //DATOS FASE Y NATURALEZA DE VUELO
    $("#XID_NATURALEZA_VUELO").kendoComboBox({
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

    $("#XID_FASE_VUELO").kendoComboBox({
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

    $("#XID_FASE_MANTENIMIENTO").kendoComboBox({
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

    $("#XID_CAUSA_FALLO_IDS").kendoComboBox({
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

    $("#ID_CARGO_IDS_CORREC").kendoComboBox({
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
                $("#divErrorTabCorrectiva").hide();

                if ($.trim($("#ID_CARGO_IDS_CORREC").data("kendoComboBox").value()) != 0 && $("#ID_CARGO_IDS_CORREC").data("kendoComboBox").value() != null) {
                    if ($("#ID_CARGO_IDS_CORREC").data("kendoComboBox").value() == $("#FLG_CARGO").val()) {
                        $("#divNombreCorrec").hide();
                        $("#divLicCorrec").hide();
                        $("#divOmaCorrec").show();
                        $("#divNumCorrec").show();

                        $("#ID_PERSONA_JURIDICA_CORREC").data("kendoComboBox").value("");
                        $("#NOMBRE_CORREC").val('');
                        $("#CERTIFICADO_CORREC").val('');
                        $("#NRO_LICENCIA_CORREC").val('');
                        $("#NUM_LICENCIA_CORREC").val('');
                        $("#XID_TIPO_LICENCIA_CORREC").data("kendoComboBox").value("");
                        $("#XID_PERSONAL_AERONAUTICO_CORREC").val('');
                        $("#CERTIFICADO_CORREC").toggleEnable();
                        $("#NRO_LICENCIA_CORREC").toggleDisable();
                        $("#NUM_LICENCIA_CORREC").toggleDisable();
                    } else {

                        if ($("#ID_CARGO_IDS_CORREC").data("kendoComboBox").value() == $("#FLG_CARGO_FAB").val()) {
                            $("#divNombreCorrec").show();
                            $("#divLicCorrec").hide();
                            $("#divOmaCorrec").hide();
                            $("#divNumCorrec").show();

                            $("#ID_PERSONA_JURIDICA_CORREC").data("kendoComboBox").value("");
                            $("#NOMBRE_CORREC").val('');
                            $("#CERTIFICADO_CORREC").val('');
                            $("#NRO_LICENCIA_CORREC").val('');
                            $("#NUM_LICENCIA_CORREC").val('');
                            $("#XID_TIPO_LICENCIA_CORREC").data("kendoComboBox").value("");
                            $("#XID_PERSONAL_AERONAUTICO_CORREC").val('');
                            $("#CERTIFICADO_CORREC").toggleDisable();
                            $("#NRO_LICENCIA_CORREC").toggleDisable();
                            $("#NOMBRE_CORREC").toggleEnable();
                            $("#NUM_LICENCIA_CORREC").toggleEnable();
                        }
                        else {
                            $("#divNombreCorrec").show();
                            $("#divLicCorrec").show();
                            $("#divOmaCorrec").hide();
                            $("#divNumCorrec").hide();

                            $("#ID_PERSONA_JURIDICA_CORREC").data("kendoComboBox").value("");
                            $("#NOMBRE_CORREC").val('');
                            $("#CERTIFICADO_CORREC").val('');
                            $("#NRO_LICENCIA_CORREC").val('');
                            $("#NUM_LICENCIA_CORREC").val('');
                            $("#XID_TIPO_LICENCIA_CORREC").data("kendoComboBox").value("");
                            $("#XID_PERSONAL_AERONAUTICO_CORREC").val('');
                            $("#CERTIFICADO_CORREC").toggleDisable();
                            $("#NRO_LICENCIA_CORREC").toggleEnable();
                            $("#NOMBRE_CORREC").toggleDisable();
                            $("#NUM_LICENCIA_CORREC").toggleDisable();
                            $("#XID_TIPO_LICENCIA_CORREC").data("kendoComboBox").enable(true);
                        }
                    }

                } else {
                    $("#divNombreCorrec").show();
                    $("#divLicCorrec").hide();
                    $("#divOmaCorrec").hide();
                    $("#divNumCorrec").show();

                    $("#ID_PERSONA_JURIDICA_CORREC").data("kendoComboBox").value("");
                    $("#NOMBRE_CORREC").val('');
                    $("#CERTIFICADO_CORREC").val('');
                    $("#NRO_LICENCIA_CORREC").val('');
                    $("#NUM_LICENCIA_CORREC").val('');
                    $("#XID_TIPO_LICENCIA_CORREC").data("kendoComboBox").value("");
                    $("#XID_PERSONAL_AERONAUTICO_CORREC").val('');
                    $("#CERTIFICADO_CORREC").toggleDisable();
                    $("#NRO_LICENCIA_CORREC").toggleDisable();
                    $("#NOMBRE_CORREC").toggleEnable();
                    $("#NUM_LICENCIA_CORREC").toggleEnable();
                }
            }
        }
    });

    $("#ID_PERSONA_JURIDICA_CORREC").kendoComboBox({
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
                if ($.trim($("#ID_PERSONA_JURIDICA_CORREC").data("kendoComboBox").value()) != 0 && $("#ID_PERSONA_JURIDICA_CORREC").data("kendoComboBox").value() != null) {
                    var array = $("#ID_PERSONA_JURIDICA_CORREC").data("kendoComboBox").value().split('^');
                    console.log(array[1]);
                    $("#CERTIFICADO_CORREC").val(array[1]);

                }
            }
        }
    });

    $("#XID_TIPO_LICENCIA_CORREC").kendoComboBox({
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

    $("#XID_TIPO_LICENCIA_PREVEN").kendoComboBox({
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
            } else {

                if ($.trim($("#XID_SITUACION_IDS").data("kendoComboBox").value()) != 0 && $("#XID_SITUACION_IDS").data("kendoComboBox").value() != null) {

                    if ($("#XID_SITUACION_IDS").data("kendoComboBox").value() == $("#FLG_SITUACION").val()) {
                        $("#DivComponenteCorrectiva").show();
                    }
                    else {
                        $("#DivComponenteCorrectiva").hide();
                    }
                } else {
                    $("#DivComponenteCorrectiva").hide();
                }

            }
        },
    });


    $("#ID_CARGO_IDS_PREVEN").kendoComboBox({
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
                $("#divErrorTabPreventiva").hide();
                if ($.trim($("#ID_CARGO_IDS_PREVEN").data("kendoComboBox").value()) != 0 && $("#ID_CARGO_IDS_PREVEN").data("kendoComboBox").value() != null) {

                    if ($("#ID_CARGO_IDS_PREVEN").data("kendoComboBox").value() == $("#FLG_CARGO").val()) {

                        $("#divNombrePreven").hide();
                        $("#divLicPreven").hide();
                        $("#divOmaPreven").show();
                        $("#divNumPreven").show();

                        $("#ID_PERSONA_JURIDICA_PREVEN").data("kendoComboBox").value("");
                        $("#NOMBRE_PREVEN").val('');
                        $("#CERTIFICADO_PREVEN").val('');
                        $("#NRO_LICENCIA_PREVEN").val('');
                        $("#NUM_LICENCIA_PREVEN").val('');
                        $("#XID_TIPO_LICENCIA_PREVEN").data("kendoComboBox").value("");
                        $("#XID_PERSONAL_AERONAUTICO_PREVEN").val('');
                        $("#CERTIFICADO_PREVEN").toggleEnable();
                        $("#NRO_LICENCIA_PREVEN").toggleDisable();
                        $("#NUM_LICENCIA_PREVEN").toggleDisable();
                    } else {
                        if ($("#ID_CARGO_IDS_PREVEN").data("kendoComboBox").value() == $("#FLG_CARGO_FAB").val()) {
                            $("#divNombrePreven").show();
                            $("#divLicPreven").hide();
                            $("#divOmaPreven").hide();
                            $("#divNumPreven").show();

                            $("#ID_PERSONA_JURIDICA_PREVEN").data("kendoComboBox").value("");
                            $("#NOMBRE_PREVEN").val('');
                            $("#CERTIFICADO_PREVEN").val('');
                            $("#NRO_LICENCIA_PREVEN").val('');
                            $("#NUM_LICENCIA_PREVEN").val('');
                            $("#XID_TIPO_LICENCIA_PREVEN").data("kendoComboBox").value("");
                            $("#XID_PERSONAL_AERONAUTICO_PREVEN").val('');
                            $("#CERTIFICADO_PREVEN").toggleDisable();
                            $("#NRO_LICENCIA_PREVEN").toggleDisable();
                            $("#NOMBRE_PREVEN").toggleEnable();
                            $("#NUM_LICENCIA_PREVEN").toggleEnable();
                        } else {
                            $("#divNombrePreven").show();
                            $("#divLicPreven").show();
                            $("#divOmaPreven").hide();
                            $("#divNumPreven").hide();

                            $("#ID_PERSONA_JURIDICA_PREVEN").data("kendoComboBox").value("");
                            $("#NOMBRE_PREVEN").val('');
                            $("#CERTIFICADO_PREVEN").val('');
                            $("#NRO_LICENCIA_PREVEN").val('');
                            $("#NUM_LICENCIA_PREVEN").val('');
                            $("#XID_TIPO_LICENCIA_PREVEN").data("kendoComboBox").value("");
                            $("#XID_PERSONAL_AERONAUTICO_PREVEN").val('');
                            $("#CERTIFICADO_PREVEN").toggleDisable();
                            $("#NRO_LICENCIA_PREVEN").toggleEnable();
                            $("#NOMBRE_PREVEN").toggleDisable();
                            $("#NUM_LICENCIA_PREVEN").toggleDisable();
                            $("#XID_TIPO_LICENCIA_PREVEN").data("kendoComboBox").enable(true);
                        }

                    }

                } else {
                    $("#divNombrePreven").show();
                    $("#divLicPreven").hide();
                    $("#divOmaPreven").hide();
                    $("#divNumPreven").show();

                    $("#ID_PERSONA_JURIDICA_PREVEN").data("kendoComboBox").value("");
                    $("#NOMBRE_PREVEN").val('');
                    $("#CERTIFICADO_PREVEN").val('');
                    $("#NRO_LICENCIA_PREVEN").val('');
                    $("#NUM_LICENCIA_PREVEN").val('');
                    $("#XID_TIPO_LICENCIA_PREVEN").data("kendoComboBox").value("");
                    $("#XID_PERSONAL_AERONAUTICO_PREVEN").val('');
                    $("#CERTIFICADO_PREVEN").toggleDisable();
                    $("#NRO_LICENCIA_PREVEN").toggleDisable();
                    $("#NOMBRE_PREVEN").toggleEnable();
                    $("#NUM_LICENCIA_PREVEN").toggleEnable();
                }
            }
        },
    });

    $("#ID_PERSONA_JURIDICA_PREVEN").kendoComboBox({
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
                if ($.trim($("#ID_PERSONA_JURIDICA_PREVEN").data("kendoComboBox").value()) != 0 && $("#ID_PERSONA_JURIDICA_PREVEN").data("kendoComboBox").value() != null) {
                    var array = $("#ID_PERSONA_JURIDICA_PREVEN").data("kendoComboBox").value().split('^');
                    console.log(array[1]);
                    $("#CERTIFICADO_PREVEN").val(array[1]);

                }


            }
        },
    });
    ///////////////////////


    $(".micombocomponente").kendoComboBox({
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

    $(".micombocomponentecorrec").kendoComboBox({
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

    $(".micombocodigoata").kendoComboBox({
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

    $(".micombosubcodigoata").kendoComboBox({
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

    $("#XID_CODIGO_ATA").kendoComboBox({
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

    CargarCampos();
    /////////

    if ($("#XID_SITUACION_IDS").data("kendoComboBox").value() == $("#FLG_SITUACION").val()) {
        $("#DivComponenteCorrectiva").show();
    }
    else {
        $("#DivComponenteCorrectiva").hide();
    }

    if ($("#ID_CARGO_IDS_CORREC").data("kendoComboBox").value() == $("#FLG_CARGO").val()) {
        $("#divNombreCorrec").hide();
        $("#divLicCorrec").hide();
        $("#divOmaCorrec").show();
        $("#divNumCorrec").show();

        $("#CERTIFICADO_CORREC").toggleEnable();
        $("#NRO_LICENCIA_CORREC").toggleDisable();
        $("#NUM_LICENCIA_CORREC").toggleDisable();
    } else {
        if ($("#ID_CARGO_IDS_CORREC").data("kendoComboBox").value() == $("#FLG_CARGO_FAB").val()) {
            $("#divNombreCorrec").show();
            $("#divLicCorrec").hide();
            $("#divOmaCorrec").hide();
            $("#divNumCorrec").show();

            $("#CERTIFICADO_CORREC").toggleDisable();
            $("#NRO_LICENCIA_CORREC").toggleDisable();
            $("#NOMBRE_CORREC").toggleEnable();
            $("#NUM_LICENCIA_CORREC").toggleEnable();

        } else {
            $("#divNombreCorrec").show();
            $("#divLicCorrec").show();
            $("#divOmaCorrec").hide();
            $("#divNumCorrec").hide();

            $("#CERTIFICADO_CORREC").toggleDisable();
            $("#NRO_LICENCIA_CORREC").toggleEnable();
            $("#NOMBRE_CORREC").toggleDisable();
            $("#NUM_LICENCIA_CORREC").toggleDisable();

        }

    }

    if ($("#ID_CARGO_IDS_PREVEN").data("kendoComboBox").value() == $("#FLG_CARGO").val()) {
        $("#divNombrePreven").hide();
        $("#divLicPreven").hide();
        $("#divOmaPreven").show();
        $("#divNumPreven").show();

        $("#CERTIFICADO_PREVEN").toggleEnable();
        $("#NRO_LICENCIA_PREVEN").toggleDisable();
        $("#NUM_LICENCIA_PREVEN").toggleDisable();

    } else {
        if ($("#ID_CARGO_IDS_PREVEN").data("kendoComboBox").value() == $("#FLG_CARGO_FAB").val()) {
            $("#divNombrePreven").show();
            $("#divLicPreven").hide();
            $("#divOmaPreven").hide();
            $("#divNumPreven").show();

            $("#CERTIFICADO_PREVEN").toggleDisable();
            $("#NRO_LICENCIA_PREVEN").toggleDisable();
            $("#NOMBRE_PREVEN").toggleEnable();
            $("#NUM_LICENCIA_PREVEN").toggleEnable();
        } else {
            $("#divNombrePreven").show();
            $("#divLicPreven").show();
            $("#divOmaPreven").hide();
            $("#divNumPreven").hide();

            $("#CERTIFICADO_PREVEN").toggleDisable();
            $("#NRO_LICENCIA_PREVEN").toggleEnable();
            $("#NOMBRE_PREVEN").toggleDisable();
            $("#NUM_LICENCIA_PREVEN").toggleDisable();
        }

    }

    ///////////

    $("#addComponenteAeronave").click(function () {
        if (validaAddComponente()) {
            actionRegComponente();
        }
    });

    $("#addComponenteAeronaveCorrectiva").click(function () {
        actionRegComponenteCorrectiva();
    });





    $("#btnSearchMatricula").click(function () {
        var matricula = $("#MATRICULA").val();
        console.log(matricula);
        if ($.trim(matricula) == "") {
            bootbox.alert("<b>Debe ingresar una matricula</b>");
        } else {
            $.ajax({
                type: 'GET',
                url: '/NotificacionObligatoria/CargarDatosIDS',
                data: {
                    Index: $("#XID_AERONAVE_PA").data("kendoComboBox").value(),
                    Id_Suceso: $("#XID_SUCESO_NO").val(),
                    Flg_Matricula: $('#FLG_MATRICULA_DGAC').is(':checked') == true ? '1' : '0',
                    Matricula: $("#MATRICULA").val()
                },
                datatype: "html",
                beforeSend: function () {
                    bloquoteObject();
                },
                success: function (data) {
                    $('#divIDS').html(data);

                    CargarCampos();

                    desbloqObject();
                },
                error: function (request, status, error) {
                    alert('error');
                    desbloqObject();
                }
            });
        }

    });


    //Guardar OPS
    $("#btnSaveNO").click(function () {

        if (validaDatosSuceso()) {
            if (validaDatosOtroSuceso()) {
                if (validaDatosFuncionamiento()) {
                    if (validaDatosMatricula()) {
                        if (validaMotor()) {
                            if (validaHelice()) {
                                //if (validaHelicoptero()) {
                                    if (validaRotorPrincipal()) {
                                        if (validaRotorCola()) {
                                            if (validaFalla()) {
                                                if (validaSistemaComponente()) {
                                                    if (validaDatosObs()) {
                                                        if (validaDatosFalla()) {
                                                            if (validaDatosCorrectiva()) {
                                                                //if (validaDatosPreventiva()) {
                                                                if (validaArchivo()) {
                                                                    saveGeneral();
                                                                }
                                                                //}
                                                            }
                                                        }
                                                    }
                                                }
                                            }
                                        }
                                    }
                                //}
                            }
                        }
                    }
                }
            }            
        }

    });

    $("#btnBack").bind("click", function () {
        url = "/BandejaSucesoNO/IndexIds";
        window.location = url;
    });

    $("#btnBackAdmin").bind("click", function () {
        url = "/BandejaSucesoNO/Index";
        window.location = url;
    });

    $("#btnSearchPerCorrec").click(function () {
        _GetInfoPerCorrec();
    });

    $("#btnRefreshPerCorrec").click(function () {
        LimpiarPerCorrec();
        $("#XID_TIPO_LICENCIA_CORREC").data("kendoComboBox").value('');
        $("#NRO_LICENCIA_CORREC").val('');
        $("#btnSearchPerCorrec").show();
        $("#btnRefreshPerCorrec").hide();
        $("#XID_TIPO_LICENCIA_CORREC").data("kendoComboBox").enable(true);
        $("#NRO_LICENCIA_CORREC").toggleEnable();
    });

    $("#btnSearchPerPreven").click(function () {
        _GetInfoPerPreven();
    });

    $("#btnRefreshPerPreven").click(function () {
        LimpiarPerPreven();
        $("#XID_TIPO_LICENCIA_PREVEN").data("kendoComboBox").value('');
        $("#NRO_LICENCIA_PREVEN").val('');
        $("#btnSearchPerPreven").show();
        $("#btnRefreshPerPreven").hide();
        $("#XID_TIPO_LICENCIA_PREVEN").data("kendoComboBox").enable(true);
        $("#NRO_LICENCIA_PREVEN").toggleEnable();
    });

    var maxLength = 4000;
    $('#OBS_SUCESO').keyup(function () {
        var length = $(this).val().length;
        var length = maxLength - length;
        $('#charsObSuceso').text(length + ' caracteres restantes');
    });

    $('#OBS_CORRECTIVA').keyup(function () {
        var length = $(this).val().length;
        var length = maxLength - length;
        $('#charsCorrectiva').text(length + ' caracteres restantes');
    });

    $('#OBS_PREVENTIVA').keyup(function () {
        var length = $(this).val().length;
        var length = maxLength - length;
        $('#charsPreventiva').text(length + ' caracteres restantes');
    });

    $("#FLG_MATRICULA_DGAC").bootstrapToggle({
        on: 'SI',
        off: 'NO'
    });

    $('#FLG_MATRICULA_DGAC').change(function () {
        var chk = $(this).prop('checked');
        $("#divErrorMatricula").hide();
        if (chk) {
            $("#divMatriculaOn").show();
            $("#divMatriculaOff").hide();

            $("#XID_AERONAVE_PA").data("kendoComboBox").value('');
            $("#divIDS").html('');
        }
        else {
            $("#divMatriculaOn").hide();
            $("#divMatriculaOff").show();

            $("#MATRICULA").val('');
            $("#divIDS").html('');
        }
    });

    $('#MINUTES').blur(function () {
        if ($('#MINUTES').val().length > 0) {
            var numCeros = '00'; // pon el nº de ceros que necesites
            var valor = $('#MINUTES').val();
            var valor2 = numCeros.substring(0, numCeros.length - valor.length) + valor;
            $('#MINUTES').val(valor2);  //obj.value = valor;   
        }
    });

    $('#MATRICULA').blur(function () {
        if ($('#MATRICULA').val().length == 0) {
            $("#MATRICULA").val('');
            $("#divIDS").html('');
        }
    });

});

function _GetInfoPerCorrec() {
    if (ValidaInfoPerCorrec()) {
        LimpiarPerCorrec();
        $.ajax({
            dataType: "json",
            url: "/NotificacionObligatoria/GetPersonalLicencia",
            data: {
                XID_TIPO_LICENCIA: $("#XID_TIPO_LICENCIA_CORREC").val(),
                NUMERO_LICENCIA: $("#NRO_LICENCIA_CORREC").val()
            },
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {

                //$('#FLG_RESULT').val(data.dato.FLAG_RESULT);
                if (!data.dato.FLAG_ACCESO) {

                    errorAddMessage("divErrorTabCorrectiva", "ulListaErrorTabCorrectiva", data.dato.MESSAGE);
                }
                else {
                    $("#XID_PERSONAL_AERONAUTICO_CORREC").val(data.dato.XID_PERSONAL_AERONAUTICO);
                    $('#NOMBRE_CORREC').val(data.dato.NOMBRES + ' ' + data.dato.APELLIDO_PATERNO + ' ' + data.dato.APELLIDO_MATERNO);

                    $("#btnSearchPerCorrec").hide();
                    $("#btnRefreshPerCorrec").show();
                    $("#XID_TIPO_LICENCIA_CORREC").data("kendoComboBox").enable(false);
                    $("#NRO_LICENCIA_CORREC").toggleDisable();
                    $("#NOMBRE_CORREC").toggleDisable();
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

function ValidaInfoPerCorrec() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;


    if ($("#XID_TIPO_LICENCIA_CORREC").data("kendoComboBox").value() == null || $("#XID_TIPO_LICENCIA_CORREC").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="XID_TIPO_LICENCIA_CORREC_listbox"]').parents("span").addClass("valError");
        objData.push({ "XID_TIPO_LICENCIA_CORREC": [{ ErrorMessage: "Debe seleccionar un tipo de licencia" }] })
    }
    if ($("#NRO_LICENCIA_CORREC").val().trim() == "") {
        flg = false;
        objData.push({ "NRO_LICENCIA_CORREC": [{ ErrorMessage: "Debe ingresar el número de licencia" }] })
    }

    if (flg) {
        $("#divErrorTabCorrectiva").hide();
    }
    else {
        $("#divErrorTabCorrectiva").html('<strong>No se puede grabar</strong><ul id="ulListaErrorTabCorrectiva"></ul>');
        errorAddJS("divErrorTabCorrectiva", "ulListaErrorTabCorrectiva", objData)
    }

    return flg;
}

function LimpiarPerCorrec() {
    $("#XID_PERSONAL_AERONAUTICO_CORREC").val('');
    $("#NOMBRE_CORREC").val('');
}

function _GetInfoPerPreven() {
    if (ValidaInfoPerPreven()) {
        LimpiarPerPreven();
        $.ajax({
            dataType: "json",
            url: "/NotificacionObligatoria/GetPersonalLicencia",
            data: {
                XID_TIPO_LICENCIA: $("#XID_TIPO_LICENCIA_PREVEN").val(),
                NUMERO_LICENCIA: $("#NRO_LICENCIA_PREVEN").val()
            },
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {

                //$('#FLG_RESULT').val(data.dato.FLAG_RESULT);
                if (!data.dato.FLAG_ACCESO) {

                    errorAddMessage("divErrorTabPreventiva", "ulListaErrorTabPreventiva", data.dato.MESSAGE);
                }
                else {
                    $("#XID_PERSONAL_AERONAUTICO_PREVEN").val(data.dato.XID_PERSONAL_AERONAUTICO);
                    $('#NOMBRE_PREVEN').val(data.dato.NOMBRES + ' ' + data.dato.APELLIDO_PATERNO + ' ' + data.dato.APELLIDO_MATERNO);

                    $("#btnSearchPerPreven").hide();
                    $("#btnRefreshPerPreven").show();
                    $("#XID_TIPO_LICENCIA_PREVEN").data("kendoComboBox").enable(false);
                    $("#NRO_LICENCIA_PREVEN").toggleDisable();
                    $("#NOMBRE_PREVEN").toggleDisable();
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

function ValidaInfoPerPreven() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;


    if ($("#XID_TIPO_LICENCIA_PREVEN").data("kendoComboBox").value() == null || $("#XID_TIPO_LICENCIA_PREVEN").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="XID_TIPO_LICENCIA_PREVEN_listbox"]').parents("span").addClass("valError");
        objData.push({ "XID_TIPO_LICENCIA_PREVEN": [{ ErrorMessage: "Debe seleccionar un tipo de licencia" }] })
    }
    if ($("#NRO_LICENCIA_PREVEN").val().trim() == "") {
        flg = false;
        objData.push({ "NRO_LICENCIA_PREVEN": [{ ErrorMessage: "Debe ingresar el número de licencia" }] })
    }

    if (flg) {
        $("#divErrorTabCorrectiva").hide();
    }
    else {
        $("#divErrorTabPreventiva").html('<strong>No se puede grabar</strong><ul id="ulListaErrorTabPreventiva"></ul>');
        errorAddJS("divErrorTabPreventiva", "ulListaErrorTabPreventiva", objData)
    }

    return flg;
}

function LimpiarPerPreven() {
    $("#XID_PERSONAL_AERONAUTICO_PREVEN").val('');
    $("#NOMBRE_PREVEN").val('');
}

function validaAddComponente() {

    $(".valError").removeClass("valError");
    var objData = [];

    var flg = true;

    if ($("#XID_CODIGO_ATA").data("kendoComboBox").value() == null || $("#XID_CODIGO_ATA").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="XID_CODIGO_ATA_listbox"]').parents("span").addClass("valError");
        objData.push({ "XID_CODIGO_ATA": [{ ErrorMessage: "Debe seleccionar el codigo ATA" }] })
        $("#XID_CODIGO_ATA").data("kendoComboBox").focus();
    }
    if ($("#SISTEMA").val() == null || $("#SISTEMA").val() == "") {
        flg = false;
        $("#SISTEMA").parents("span").addClass("valError");
        objData.push({ "SISTEMA": [{ ErrorMessage: "Debe ingresar una descripción" }] })
        $("#SISTEMA").focus();
    }

    if (flg) {
        $("#divErrorNaturaleza").hide();
    }
    else {
        $("#divErrorNaturaleza").html('<strong>No se puede grabar</strong><ul id="ulListaErrorNaturaleza"></ul>');
        errorAddJS("divErrorNaturaleza", "ulListaErrorNaturaleza", objData)
    }

    return flg;
}

function validaDatosFuncionamiento() {
    $(".valError").removeClass("valError");
    var objData = [];

    var flg = true;


    var flgOtro = false;
    var listTipo = [];
    $('input[name*="chkFuncionamiento"]').each(function () {
        if ($(this).is(':checked')) {
            var array = $(this).val().split('|');
            listTipo.push(array[1]);
            if (array[1] == 99999) {
                flgOtro = true;
            }
        }
    });
    //console.log(listTipo);

    if (flgOtro) {
        if ($("#DESC_FASE_SUCESO").val() == null || $("#DESC_FASE_SUCESO").val() == "") {
            flg = false;
            $("#DESC_FASE_SUCESO").parents("span").addClass("valError");
            objData.push({ "DESC_FASE_SUCESO": [{ ErrorMessage: "Debe ingresar una descripción" }] })
            $("#DESC_FASE_SUCESO").focus();
        }
    }


    if (flg) {
        $("#divErrorDatosFuncionamiento").hide();
    }
    else {
        $("#divErrorDatosFuncionamiento").html('<strong>No se puede grabar</strong><ul id="ulListaErrorDatosFuncionamiento"></ul>');
        errorAddJS("divErrorDatosFuncionamiento", "ulListaErrorDatosFuncionamiento", objData)
    }

    return flg;
}

function saveGeneral() {

    var formData = new FormData();

    var T_GENM_SUCESO_NO = {
        XID_SUCESO_NO: $("#XID_SUCESO_NO").val(),
        XID_PERSONA_JURIDICA: $("#XID_PERSONA_JURIDICA").val(),
        ID_TITULO_SUCESO_NO: $("#ID_TITULO_SUCESO_NO").val(),
        RAZON_SOCIAL: $("#divRazonSocial p").html(),
        XID_HABILITACION: $("#XID_HABILITACION").val(),
        FECHA_SUCESO: $("#FECHA_SUCESO").data("kendoDatePicker").value(),
        HORA_SUCESO: $("#HOUR").val() + ':' + $("#MINUTES").val(),
        ID_AERODROMO: $("#ID_AERODROMO").val(),
        LOCALIZACION_POSICION: $("#LOCALIZACION_POSICION").val(),
        NUMERO_VUELO: $("#NUMERO_VUELO").val(),
        OBS_SUCESO: $("#OBS_SUCESO").val(),
        DESC_TITULO: $("#DESC_TITULO").val()
    }

    var T_GENM_DATOS_BASICO_NO = {
        XID_DATOS_BASICO_NO: $("#XID_DATOS_BASICO_NO").val(),
        XID_SUCESO_NO: $("#XID_SUCESO_NO").val(),
        XID_AERONAVE_PA: $("#XID_AERONAVE_PA").data("kendoComboBox").value(),
        MATRICULA: $('#FLG_MATRICULA_DGAC').is(':checked') == true ? $("#XID_AERONAVE_PA").data("kendoComboBox").text() : $("#MATRICULA").val(),
        DESC_FABRICANTE: $("#DESC_FABRICANTE").val(),
        DESC_MODELO: $("#DESC_MODELO").val(),
        NRO_SERIE: $("#NRO_SERIE").val(),
        ID_AERODROMO_ORIGEN: $("#ID_AERODROMO_ORIGEN").val(),
        ID_AERODROMO_DESTINO: $("#ID_AERODROMO_DESTINO").val(),
        XID_FASE_VUELO: $("#XID_FASE_VUELO").val(),
        XID_FASE_MANTENIMIENTO: $("#XID_FASE_MANTENIMIENTO").val(),
        DESC_FASE_MANTENIMIENTO: $("#DESC_FASE_MANTENIMIENTO").val(),
        ID_PROCEDIMIENTO: $("#ID_PROCEDIMIENTO").val(),
        XID_CAUSA_FALLO_IDS: $("#XID_CAUSA_FALLO_IDS").val(),
        TSN_HORA: $("#TSN_HORA").val(),
        TSN_MINUTO: $("#TSN_MINUTO").val(),
        TSN_CICLO: $("#TSN_CICLO").val(),
        TSLMC_HORA: $("#TSLMC_HORA").val(),
        TSLMC_MINUTO: $("#TSLMC_MINUTO").val(),
        TSLMC_CICLO: $("#TSLMC_CICLO").val(),
        FLG_MATRICULA_DGAC: $('#FLG_MATRICULA_DGAC').is(':checked') == true ? true : false,
        DESC_CAUSA_FALLO: $("#DESC_CAUSA_FALLO").val()
    }


    var objMotorAjax = [];
    $("#tblMotor tr.recorrerfila").each(function (index, element) {

        var ident = $(this).attr("identificador");
        var dataMotor = {
            XID_DATOS_BASICO_NO: $("#XID_DATOS_BASICO_NO").val(),
            XID_DATOS_MOTOR_NO: $(element).find("#XID_DATOS_MOTOR_NO_" + ident).val(),
            ID_POSICION_MOTOR_PA: $(element).find("#ID_POSICION_MOTOR_" + ident + "  option:selected").val(),
            NUMERO_SERIE: $(element).find("#NUMERO_SERIE_MOTOR_" + ident).val(),
            DESC_FABRICANTE_MOT: $(element).find("#DESC_FABRICANTE_MOT_" + ident).val(),
            DESC_MODELO_MOT: $(element).find("#DESC_MODELO_MOT_" + ident).val(),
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
            XID_DATOS_BASICO_NO: $("#XID_DATOS_BASICO_NO").val(),
            XID_DATOS_HELICE_NO: $(element).find("#XID_DATOS_HELICE_NO_" + ident).val(),
            ID_POSICION_HELICES_PA: $(element).find("#ID_POSICION_HELICE_" + ident + "  option:selected").val(),
            NUMERO_SERIE: $(element).find("#NUMERO_SERIE_HELICE_" + ident).val(),
            DESC_FABRICANTE_HEL: $(element).find("#DESC_FABRICANTE_HEL_" + ident).val(),
            DESC_MODELO_HEL: $(element).find("#DESC_MODELO_HEL_" + ident).val(),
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
            XID_DATOS_BASICO_NO: $("#XID_DATOS_BASICO_NO").val(),
            XID_DATOS_HELICOPTERO_NO: $(element).find("#XID_DATOS_HELICOPTERO_NO_" + ident).val(),
            ID_TIPO_HELICOPTERO_PA: $(element).find("#ID_POSICION_HELICOPTERO_" + ident + "  option:selected").val(),
            NUMERO_SERIE: $(element).find("#NUMERO_SERIE_HELICOPTERO_" + ident).val(),
            DESC_FABRICANTE_HELICOP: $(element).find("#DESC_FABRICANTE_HELICOP_" + ident).val(),
            DESC_MODELO_HELICOP: $(element).find("#DESC_MODELO_HELICOP_" + ident).val(),
            TSN_HORA: $(element).find("#TSN_HORA_HELICOPTERO_" + ident).val(),
            TSN_MINUTO: $(element).find("#TSN_MINUTO_HELICOPTERO_" + ident).val(),
            TSN_CICLOS: $(element).find("#TSN_CICLO_HELICOPTERO_" + ident).val(),
            TSO_HORA: $(element).find("#TSO_HORA_HELICOPTERO_" + ident).val(),
            TSO_MINUTO: $(element).find("#TSO_MINUTO_HELICOPTERO_" + ident).val(),
            TSO_CICLOS: $(element).find("#TSO_CICLO_HELICOPTERO_" + ident).val()
        }

        objHelicopteroAjax.push(dataHelicoptero);
    });

    var objComponenteFalla = [];
    $("#tblComponente tr.recorrerfila").each(function (index, element) {

        var ident = $(this).attr("identificador");

        var dataComponente = {
            XID_COMPONENTE_FALLA_NO: $(element).find("#XID_COMPONENTE_FALLA_NO_" + ident).val(),
            //XID_CODIGO_ATA: $(element).find("#XID_CODIGO_ATA_" + ident + "  option:selected").val(),
            //XID_SUB_CODIGO_ATA: $(element).find("#XID_SUB_CODIGO_ATA_" + ident + "  option:selected").val(),
            //SISTEMA: $(element).find("#SISTEMA_" + ident).val(),
            NOMBRE: $(element).find("#NOMBRE_" + ident).val(),
            NUMERO_SERIE: $(element).find("#NUMERO_SERIE_" + ident).val(),
            NUMERO_PARTE: $(element).find("#NUMERO_PARTE_" + ident).val(),
            TSN_HORA: $(element).find("#TSN_HORA_" + ident).val(),
            TSN_MINUTO: $(element).find("#TSN_MINUTO_" + ident).val(),
            TSO_HORA: $(element).find("#TSO_HORA_" + ident).val(),
            TSO_MINUTO: $(element).find("#TSO_MINUTO_" + ident).val(),
            XID_COMPONENTE_PARTE_IDS: $(element).find("#XID_COMPONENTE_PARTE_IDS_" + ident + "  option:selected").val(),
            FABRICANTE: $(element).find("#FABRICANTE_" + ident).val(),
            MODELO: $(element).find("#MODELO_" + ident).val()
        }

        objComponenteFalla.push(dataComponente);
    });

    var T_GENM_ACCION_CORRECTIVA_NO = {
        XID_ACCION_CORRECTIVA_NO: $("#XID_ACCION_CORRECTIVA_NO").val(),
        XID_SUCESO_NO: $("#XID_SUCESO_NO").val(),
        XID_CARGO_IDS: $("#ID_CARGO_IDS_CORREC").data("kendoComboBox").value(),
        XID_SITUACION_IDS: $("#XID_SITUACION_IDS").data("kendoComboBox").value(),
        NRO_LICENCIA: $("#NRO_LICENCIA_CORREC").val(),
        CERTIFICADO: $("#CERTIFICADO_CORREC").val(),
        NOMBRE: $("#NOMBRE_CORREC").val(),
        DOCUMENTO_REFERENCIA: $("#DOCUMENTO_REFERENCIA_CORREC").val(),
        OBS_CORRECTIVA: $("#OBS_CORRECTIVA").val(),
        XID_PERSONA_JURIDICA: $("#ID_PERSONA_JURIDICA_CORREC").val(),
        XID_PERSONAL_AERONAUTICO: $("#XID_PERSONAL_AERONAUTICO_CORREC").val(),
        NUM_LICENCIA_CORREC: $("#NUM_LICENCIA_CORREC").val(),
        XID_TIPO_LICENCIA: $("#XID_TIPO_LICENCIA_CORREC").data("kendoComboBox").value()
    }

    var objComponenteCorrectiva = [];
    $("#tblComponenteCorrectiva tr.recorrerfila").each(function (index, element) {

        var ident = $(this).attr("identificador");
        var dataComponenteCorrectiva = {
            XID_COMPO_CORRECTIVA_NO: $(element).find("#CORRECTIVA_XID_COMPO_CORRECTIVA_NO_" + ident).val(),
            XID_SUCESO_NO: $("#XID_SUCESO_NO").val(),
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

    var objCondicionAjax = [];
    $("#tblDefecto tr.recorrerfila").each(function (index, element) {

        var ident = $(this).attr("identificador");
        var dataCondicion = {
            XID_CONDICION_AERONAVE_NO: $("#XID_CONDICION_AERONAVE_NO_" + ident).val(),
            XID_SUCESO_NO: $("#XID_SUCESO_NO").val(),
            XID_CONDICION_IDS: $(element).find("#XID_CONDICION_IDS_" + ident).val(),
            XID_SITUACION_IDS: $(element).find("#XID_SITUACION_IDS_" + ident + "  option:selected").val()
        }

        objCondicionAjax.push(dataCondicion);
    });

    var T_GENM_ACCION_PREVENTIVA_NO = {
        XID_ACCION_PREVENTIVA_NO: $("#XID_ACCION_PREVENTIVA_NO").val(),
        XID_SUCESO_NO: $("#XID_SUCESO_NO").val(),
        XID_CARGO_IDS: $("#ID_CARGO_IDS_PREVEN").data("kendoComboBox").value(),
        NRO_LICENCIA: $("#NRO_LICENCIA_PREVEN").val(),
        CERTIFICADO: $("#CERTIFICADO_PREVEN").val(),
        NOMBRE: $("#NOMBRE_PREVEN").val(),
        OBS_PREVENTIVA: $("#OBS_PREVENTIVA").val(),
        XID_PERSONA_JURIDICA: $("#ID_PERSONA_JURIDICA_PREVEN").val(),
        XID_PERSONAL_AERONAUTICO: $("#XID_PERSONAL_AERONAUTICO_PREVEN").val(),
        NUM_LICENCIA_CORREC: $("#NUM_LICENCIA_PREVEN").val(),
        XID_TIPO_LICENCIA: $("#XID_TIPO_LICENCIA_PREVEN").data("kendoComboBox").value()
    }

    var l_Funcionamiento = [];
    $('input[name*="chkFuncionamiento"]').each(function () {
        if ($(this).is(':checked')) {

            var idx = $(this).val();
            var array_inspeccion = idx.split('|');
            var T_GEND_FASE_SUCESO = {
                XID_FASE_SUCESO: array_inspeccion[0],
                ID_FASE_VUELO: array_inspeccion[1],
                DESCRIPCION: $("#DESC_FASE_SUCESO").val()
            }
            l_Funcionamiento.push(T_GEND_FASE_SUCESO);
        }
    });
    //console.log(l_Funcionamiento);

    var objRotorPrincipalAjax = [];
    $("#tblRotorPrincipal tr.recorrerfila").each(function (index, element) {

        var ident = $(this).attr("identificador");

        var dataRotorPrincipal = {
            XID_DATOS_BASICO_NO: $("#XID_DATOS_BASICO_NO").val(),
            XID_DATOS_ROT_PRIN_NO: $(element).find("#XID_DATOS_ROT_PRIN_NO_" + ident).val(),
            NUMERO_SERIE: $(element).find("#NUMERO_SERIE_RP_" + ident).val(),
            DESC_FABRICANTE_RP: $(element).find("#DESC_FABRICANTE_RP_" + ident).val(),
            DESC_MODELO_RP: $(element).find("#DESC_MODELO_RP_" + ident).val(),
            TSN_HORA: $(element).find("#TSN_HORA_RP_" + ident).val(),
            TSN_MINUTO: $(element).find("#TSN_MINUTO_RP_" + ident).val(),
            TSN_CICLOS: $(element).find("#TSN_CICLO_RP_" + ident).val(),
            TSO_HORA: $(element).find("#TSO_HORA_RP_" + ident).val(),
            TSO_MINUTO: $(element).find("#TSO_MINUTO_RP_" + ident).val(),
            TSO_CICLOS: $(element).find("#TSO_CICLO_RP_" + ident).val()
        }

        objRotorPrincipalAjax.push(dataRotorPrincipal);
    });

    var objRotorColaAjax = [];
    $("#tblRotorCola tr.recorrerfila").each(function (index, element) {

        var ident = $(this).attr("identificador");

        var dataRotorCola = {
            XID_DATOS_BASICO_NO: $("#XID_DATOS_BASICO_NO").val(),
            XID_DATOS_ROT_COLA_NO: $(element).find("#XID_DATOS_ROT_COLA_NO_" + ident).val(),
            NUMERO_SERIE: $(element).find("#NUMERO_SERIE_RC_" + ident).val(),
            DESC_FABRICANTE_RC: $(element).find("#DESC_FABRICANTE_RC_" + ident).val(),
            DESC_MODELO_RC: $(element).find("#DESC_MODELO_RC_" + ident).val(),
            TSN_HORA: $(element).find("#TSN_HORA_RC_" + ident).val(),
            TSN_MINUTO: $(element).find("#TSN_MINUTO_RC_" + ident).val(),
            TSN_CICLOS: $(element).find("#TSN_CICLO_RC_" + ident).val(),
            TSO_HORA: $(element).find("#TSO_HORA_RC_" + ident).val(),
            TSO_MINUTO: $(element).find("#TSO_MINUTO_RC_" + ident).val(),
            TSO_CICLOS: $(element).find("#TSO_CICLO_RC_" + ident).val()
        }

        objRotorColaAjax.push(dataRotorCola);
    });

    var T_GENM_NATURALEZA_NO = {
        XID_SUCESO_NO: $("#XID_SUCESO_NO").val(),
        XID_NATURALEZA_NO: $("#XID_NATURALEZA_NO").val(),
        XID_CODIGO_ATA: $("#XID_CODIGO_ATA").val(),
        SISTEMA: $("#SISTEMA").val()
    }

    console.log(T_GENM_SUCESO_NO);
    console.log(T_GENM_DATOS_BASICO_NO);
    console.log(objMotorAjax);
    console.log(objHeliceAjax);
    console.log(objHelicopteroAjax);
    console.log(objComponenteFalla);
    console.log(T_GENM_ACCION_CORRECTIVA_NO);
    console.log(objComponenteCorrectiva);
    console.log(objCondicionAjax);
    console.log(T_GENM_ACCION_PREVENTIVA_NO);
    console.log(l_Funcionamiento);
    console.log(objRotorPrincipalAjax);
    console.log(objRotorColaAjax);
    console.log(T_GENM_NATURALEZA_NO);

    var o_T_GENM_SUCESO_NO = JSON.stringify(T_GENM_SUCESO_NO);
    var o_T_GENM_DATOS_BASICO_NO = JSON.stringify(T_GENM_DATOS_BASICO_NO);
    var lDatosMotor = JSON.stringify(objMotorAjax);
    var lDatosHelice = JSON.stringify(objHeliceAjax);
    var lDatosHelicoptero = JSON.stringify(objHelicopteroAjax);
    var lDatosComponente = JSON.stringify(objComponenteFalla);
    var o_T_GENM_ACCION_CORRECTIVA_NO = JSON.stringify(T_GENM_ACCION_CORRECTIVA_NO);
    var lCorrectiva = JSON.stringify(objComponenteCorrectiva);
    var lCondicion = JSON.stringify(objCondicionAjax);
    var o_T_GENM_ACCION_PREVENTIVA_NO = JSON.stringify(T_GENM_ACCION_PREVENTIVA_NO);
    var lFuncionamiento = JSON.stringify(l_Funcionamiento);
    var lDatosRotorPrincipal = JSON.stringify(objRotorPrincipalAjax);
    var lDatosRotorCola = JSON.stringify(objRotorColaAjax);
    var o_T_GENM_NATURALEZA_NO = JSON.stringify(T_GENM_NATURALEZA_NO);

    formData.append("o_Suceso", o_T_GENM_SUCESO_NO);
    formData.append("o_Basico", o_T_GENM_DATOS_BASICO_NO);
    formData.append("lis_Motor", lDatosMotor);
    formData.append("lis_Helice", lDatosHelice);
    formData.append("lis_Helicoptero", lDatosHelicoptero);
    formData.append("lis_Falla", lDatosComponente);
    formData.append("ob_Correctiva", o_T_GENM_ACCION_CORRECTIVA_NO);
    formData.append("lis_Correctiva", lCorrectiva);
    formData.append("lis_Condicion", lCondicion);
    formData.append("ob_Preventiva", o_T_GENM_ACCION_PREVENTIVA_NO);
    formData.append("lis_Funcionamiento", lFuncionamiento);
    formData.append("lis_RotorPrincipal", lDatosRotorPrincipal);
    formData.append("lis_RotorCola", lDatosRotorCola);
    formData.append("o_Naturaleza", o_T_GENM_NATURALEZA_NO);

    var totalArchivo = document.getElementById("file_archivo").files.length;

    for (var i = 0; i < totalArchivo; i++) {
        var file = document.getElementById("file_archivo").files[i];
        formData.append("Documento", file);
    }

    $.ajax({
        datatype: 'json',
        contentType: "application/json",
        url: '/NotificacionObligatoria/SaveIdsNO',
        type: 'POST',
        contentType: false,
        processData: false,
        data: formData,
        beforeSend: function () {
            bloquoteObject();
        },
        success: function (data) {
            //console.log(data);

            if (!data.rpta) {
                errorAddModelo("divError", "ulListaError", data.errores);
            } else {
                window.location = "/BandejaSucesoNO/IndexIds";
            }

            desbloqObject();
        }
    }).fail(function (jqxhr, textStatus, error) {
        var err = textStatus + ', ' + error;
        console.log("Request Failed: " + err);
        desbloqObject();

    });

}

function CargarCampos() {

    $("#ID_AERODROMO_ORIGEN").kendoComboBox({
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

    $("#ID_AERODROMO_DESTINO").kendoComboBox({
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

    $("#XID_FASE_VUELO").kendoComboBox({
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

    $("#XID_FASE_MANTENIMIENTO").kendoComboBox({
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
    /*
    $("#XID_FABRICANTE_PA").kendoComboBox({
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
                if ($.trim($("#XID_FABRICANTE_PA").data("kendoComboBox").value()) != "" && $("#XID_FABRICANTE_PA").data("kendoComboBox").value() != null)
                {
                    $.ajax({
                        datatype: 'json',
                        url: '/NotificacionObligatoria/datoTipoModelo',
                        type: 'POST',
                        contentType: "application/json",
                        data: JSON.stringify({
                            Index: $.trim($("#XID_FABRICANTE_PA").data("kendoComboBox").value())
                        }),
                        beforeSend: function () {
                            bloquoteObject();
                        },
                        success: function (data) {

                            if (!data.rpta) {
                                errorAddModelo("divErrorDatosBasico", "ulListaErrorDatosBasico", data.errores);
                            } else {
                                var l_Tipo_Modelo = data.l_Tipo_Modelo;
                                console.log(l_Tipo_Modelo);

                                var lModelo = [];
                                var multiselect = $("#XID_MODELO_PA").data("kendoComboBox");
                                multiselect.setDataSource(lModelo);
                                multiselect.value([]);

                                $.each(l_Tipo_Modelo, function (index, value) {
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
                } else {
                    var lModelo = [];
                    var multiselect = $("#XID_MODELO_PA").data("kendoComboBox");
                    multiselect.setDataSource(lModelo);
                    multiselect.value([]);
                }
            }
        }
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
        }
    });
    */
    $("#ID_PROCEDIMIENTO").kendoComboBox({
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

    $(".clshora").autoNumeric('init', { vMin: 0, vMax: 9999999999999999999999999, aSep: '' });
    $(".clsminuto").autoNumeric('init', { vMin: 0, vMax: 59, aSep: '' });
    $(".clsciclo").autoNumeric('init', { vMin: 0, vMax: 9999999999999999999999999, aSep: '' });


    $(".micomboposmot").kendoComboBox({
        placeholder: "",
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
    /*
    $(".micombofabmot").kendoComboBox({
        placeholder: "",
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
        placeholder: "",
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
    */
    $(".micomboposheli").kendoComboBox({
        placeholder: "",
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
    /*
    $(".micombofabheli").kendoComboBox({
        placeholder: "",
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
        placeholder: "",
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
    */
    $(".micomboposhelicop").kendoComboBox({
        placeholder: "",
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
    /*
    $(".micombofabhelicop").kendoComboBox({
        placeholder: "",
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
        placeholder: "",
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
    */
}

//MOTOR

$(document).on("click", "#addMotorAeronave", function () {

    $("#divErrorTabMotor").hide();

    //var l_T_Genm_Fabricante = $('#ID_FABRICANTE_PA_').data('kendoComboBox').dataSource.view();
    //var l_T_Genm_Modelo_Motor = $('#ID_MODELO_MOTOR_PA_').data('kendoComboBox').dataSource.view();
    var l_Genm_Posicion_Motor = $('#ID_POSICION_MOTOR_PA_').data('kendoComboBox').dataSource.view();

    var objMotorAjax = [];

    $("#tblMotor tr.recorrerfila").each(function (index, element) {

        var ident = $(this).attr("identificador");

        var dataMotor = {
            XID_DATOS_BASICO_NO: $("#XID_DATOS_BASICO_NO").val(),
            XID_DATOS_MOTOR_NO: $(element).find("#XID_DATOS_MOTOR_NO_" + ident).val(),
            ID_POSICION_MOTOR_PA: $(element).find("#ID_POSICION_MOTOR_" + ident + "  option:selected").val(),
            NUMERO_SERIE: $(element).find("#NUMERO_SERIE_MOTOR_" + ident).val(),
            DESC_FABRICANTE_MOT: $(element).find("#DESC_FABRICANTE_MOT_" + ident).val(),
            DESC_MODELO_MOT: $(element).find("#DESC_MODELO_MOT_" + ident).val(),
            TSN_HORA: $(element).find("#TSN_HORA_MOTOR_" + ident).val(),
            TSN_MINUTO: $(element).find("#TSN_MINUTO_MOTOR_" + ident).val(),
            TSN_CICLOS: $(element).find("#TSN_CICLO_MOTOR_" + ident).val(),
            TSO_HORA: $(element).find("#TSO_HORA_MOTOR_" + ident).val(),
            TSO_MINUTO: $(element).find("#TSO_MINUTO_MOTOR_" + ident).val(),
            TSO_CICLOS: $(element).find("#TSO_CICLO_MOTOR_" + ident).val()
        }

        objMotorAjax.push(dataMotor);
    });

    console.log(objMotorAjax);

    $("#tblMotor tr.recorrerfila").remove();

    $.each(objMotorAjax, function (index, item) {

        var nFilas = $("#tblMotor tr").length - 1;


        var combopos = '<select class="form-control micomboposmot sltchangeposmot_' + nFilas + '" id="ID_POSICION_MOTOR_' + nFilas + '" name="ID_POSICION_MOTOR_' + nFilas + '" >';
        combopos += "<option value='0'></option>";
        $.each(l_Genm_Posicion_Motor, function (key, value) {
            if (item.ID_POSICION_MOTOR_PA == value.value) {
                combopos += "<option value='" + value.value + "' selected='selected' >" + value.text + "</option>";
            } else {
                combopos += "<option value='" + value.value + "'>" + value.text + "</option>";
            }

        });
        combopos += '</select>';
        /*
        var combofabri = '<select class="form-control micombofabmot sltchangefabricantemot_' + nFilas + '" id="XID_FABRICANTE_MOTOR_' + nFilas + '"  name="XID_FABRICANTE_MOTOR_' + nFilas + '" onchange="cargarComboMotor(' + nFilas + ')" >';
        combofabri += "<option value='0'></option>";
        $.each(l_T_Genm_Fabricante, function (key, value) {
            if (item.XID_FABRICANTE_PA == value.value) {
                combofabri += "<option value='" + value.value + "' selected='selected' >" + value.text + "</option>";
            } else {
                combofabri += "<option value='" + value.value + "'>" + value.text + "</option>";
            }
        });
        combofabri += '</select>';

        var combomodelo = '<select class="form-control micombomodmot sltchangemodelomot_' + nFilas + '"  id="XID_MODELO_MOTOR_' + nFilas + '" name="XID_MODELO_MOTOR_' + nFilas + '" >';
        combomodelo += "<option value='0'></option>";
        $.each(l_T_Genm_Modelo_Motor, function (key, value) {

            if (item.XID_MODELO_PA == value.value) {
                combomodelo += "<option value='" + value.value + "' selected='selected' >" + value.text + "</option>";
            } else {
                combomodelo += "<option value='" + value.value + "'>" + value.text + "</option>";
            }

        });
        combomodelo += '</select>';
        */
        var dataMotor = "<tr class='recorrerfila' id='filaMotor_" + nFilas + "' identificador='" + nFilas + "'    >"
            + "<td style='display:none;'><input type='text' class='form-control' id='XID_DATOS_MOTOR_NO_" + nFilas + "' name='XID_DATOS_MOTOR_NO_" + nFilas + "' value='" + item.XID_DATOS_MOTOR_NO + "' /></td>"
            + "<td style='text-align: center;'>" + nFilas + "</td>"
            + "<td>" + combopos + "</td>"
            + "<td><input type='text' class='form-control' id='NUMERO_SERIE_MOTOR_" + nFilas + "' name='NUMERO_SERIE_MOTOR_" + nFilas + "'  value='" + item.NUMERO_SERIE + "' /></td>"
            + "<td><input type='text' class='form-control' id='DESC_FABRICANTE_MOT_" + nFilas + "' name='DESC_FABRICANTE_MOT_" + nFilas + "'  value='" + item.DESC_FABRICANTE_MOT + "' /></td>"
            + "<td><input type='text' class='form-control' id='DESC_MODELO_MOT_" + nFilas + "' name='DESC_MODELO_MOT_" + nFilas + "'  value='" + item.DESC_MODELO_MOT + "' /></td>"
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
                if (cmb.selectedIndex < 0) {
                    cmb.value('');
                }
            }
        });
        /*
        $("#XID_FABRICANTE_MOTOR_" + nFilas).kendoComboBox({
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

        $("#XID_MODELO_MOTOR_" + nFilas).kendoComboBox({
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
        */
    });

    var nFilas = $("#tblMotor tr").length - 1;

    var combopos = '<select class="form-control micomboposmot sltchangeposmot_' + nFilas + '" id="ID_POSICION_MOTOR_' + nFilas + '" name="ID_POSICION_MOTOR_' + nFilas + '" >';
    combopos += "<option value='0'></option>";
    $.each(l_Genm_Posicion_Motor, function (key, value) {

        combopos += "<option value='" + value.value + "'>" + value.text + "</option>";

    });
    combopos += '</select>';
    /*
    var combofabri = '<select class="form-control micombofabmot sltchangefabricantemot_' + nFilas + '" id="XID_FABRICANTE_MOTOR_' + nFilas + '"  name="XID_FABRICANTE_MOTOR_' + nFilas + '" onchange="cargarComboMotor(' + nFilas + ')" >';
    combofabri += "<option value='0'></option>";
    $.each(l_T_Genm_Fabricante, function (key, value) {

        combofabri += "<option value='" + value.value + "'>" + value.text + "</option>";

    });
    combofabri += '</select>';

    var combomodelo = '<select class="form-control micombomodmot sltchangemodelomot_' + nFilas + '"  id="XID_MODELO_MOTOR_' + nFilas + '" name="XID_MODELO_MOTOR_' + nFilas + '" >';
    combomodelo += "<option value='0'></option>";
    combomodelo += '</select>';
    */
    var dataMotor = "<tr class='recorrerfila' id='filaMotor_" + nFilas + "' identificador='" + nFilas + "'    >"
        + "<td style='display:none;'><input type='text' class='form-control' id='XID_DATOS_MOTOR_NO_" + nFilas + "' name='XID_DATOS_MOTOR_NO_" + nFilas + "' /></td>"
        + "<td style='text-align: center;'>" + nFilas + "</td>"
        + "<td>" + combopos + "</td>"
        + "<td><input type='text' class='form-control' id='NUMERO_SERIE_MOTOR_" + nFilas + "' name='NUMERO_SERIE_MOTOR_" + nFilas + "'  /></td>"
        + "<td><input type='text' class='form-control' id='DESC_FABRICANTE_MOT_" + nFilas + "' name='DESC_FABRICANTE_MOT_" + nFilas + "' /></td>"
        + "<td><input type='text' class='form-control' id='DESC_MODELO_MOT_" + nFilas + "' name='DESC_MODELO_MOT_" + nFilas + "' /></td>"
        + "<td><input type='text' class='form-control clshora' id='TSN_HORA_MOTOR_" + nFilas + "' name='TSN_HORA_MOTOR_" + nFilas + "' value='0' /></td>"
        + "<td><input type='text' class='form-control clsminuto' id='TSN_MINUTO_MOTOR_" + nFilas + "' name='TSN_MINUTO_MOTOR_" + nFilas + "' value='0' /></td>"
        + "<td><input type='text' class='form-control clsciclo' id='TSN_CICLO_MOTOR_" + nFilas + "' name='TSN_CICLO_MOTOR_" + nFilas + "'  value='0' /></td>"
        + "<td><input type='text' class='form-control clshora' id='TSO_HORA_MOTOR_" + nFilas + "' name='TSO_HORA_MOTOR_" + nFilas + "' value='0' /></td>"
        + "<td><input type='text' class='form-control clsminuto' id='TSO_MINUTO_MOTOR_" + nFilas + "' name='TSO_MINUTO_MOTOR_" + nFilas + "' value='0' /></td>"
        + "<td><input type='text' class='form-control clsciclo' id='TSO_CICLO_MOTOR_" + nFilas + "' name='TSO_CICLO_MOTOR_" + nFilas + "' value='0' /></td>"
        + "<td><button type='button' id='btnEliminar' class='btn btn-default btn-xs' data-toggle='tooltip' data-placement='top' title='Eliminar Registro' onclick=eliminarfilaMotor('" + nFilas + "') > <span class='glyphicon glyphicon-trash'></span></button></td>"
        + "</tr>";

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
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
        }
    });
    /*
    $("#XID_FABRICANTE_MOTOR_" + nFilas).kendoComboBox({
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

    $("#XID_MODELO_MOTOR_" + nFilas).kendoComboBox({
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
    */
});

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
                        text: ""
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
            text: ""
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

function eliminarfilaMotor(index) {

    $("#divErrorTabMotor").hide();

    var id = $("#XID_DATOS_MOTOR_NO_" + index).val();

    if (id == "") {

        $("#filaMotor_" + index).remove();

        actulizarItem("tblMotor");

    } else {

        bootbox.confirm("¿Desea eliminar la fila seleccionada?", function (res) {
            if (res) {


                $.ajax({
                    datatype: 'json',
                    contentType: "application/json",
                    url: '/NotificacionObligatoria/EliminarFilaMotor',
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

};

//HELICE

$(document).on("click", "#addHeliceAeronave", function () {

    $("#divErrorTabHelice").hide();
    //var l_T_Genm_Fabricante = $('#ID_FABRICANTE_PA_').data('kendoComboBox').dataSource.view();
    //var l_T_Genm_Modelo_Helice = $('#ID_MODELO_HELICE_PA_').data('kendoComboBox').dataSource.view();
    var l_Genm_Posicion_Helice = $('#ID_POSICION_HELICE_PA_').data('kendoComboBox').dataSource.view();

    var objHeliceAjax = [];

    $("#tblHelice tr.recorrerfila").each(function (index, element) {

        var ident = $(this).attr("identificador");

        var dataHelice = {
            XID_DATOS_BASICO_NO: $("#XID_DATOS_BASICO_NO").val(),
            XID_DATOS_HELICE_NO: $(element).find("#XID_DATOS_HELICE_NO_" + ident).val(),
            ID_POSICION_HELICES_PA: $(element).find("#ID_POSICION_HELICE_" + ident + "  option:selected").val(),
            NUMERO_SERIE: $(element).find("#NUMERO_SERIE_HELICE_" + ident).val(),
            DESC_FABRICANTE_HEL: $(element).find("#DESC_FABRICANTE_HEL_" + ident).val(),
            DESC_MODELO_HEL: $(element).find("#DESC_MODELO_HEL_" + ident).val(),
            TSN_HORA: $(element).find("#TSN_HORA_HELICE_" + ident).val(),
            TSN_MINUTO: $(element).find("#TSN_MINUTO_HELICE_" + ident).val(),
            TSN_CICLOS: $(element).find("#TSN_CICLO_HELICE_" + ident).val(),
            TSO_HORA: $(element).find("#TSO_HORA_HELICE_" + ident).val(),
            TSO_MINUTO: $(element).find("#TSO_MINUTO_HELICE_" + ident).val(),
            TSO_CICLOS: $(element).find("#TSO_CICLO_HELICE_" + ident).val()
        }

        objHeliceAjax.push(dataHelice);
    });

    console.log(objHeliceAjax);

    $("#tblHelice tr.recorrerfila").remove();

    $.each(objHeliceAjax, function (index, item) {

        var nFilas = $("#tblHelice tr").length - 1;


        var combopos = '<select class="form-control micomboposheli sltchangeposheli_' + nFilas + '" id="ID_POSICION_HELICE_' + nFilas + '" name="ID_POSICION_HELICE_' + nFilas + '" >';
        combopos += "<option value='0'></option>";
        $.each(l_Genm_Posicion_Helice, function (key, value) {
            if (item.ID_POSICION_HELICES_PA == value.value) {
                combopos += "<option value='" + value.value + "' selected='selected' >" + value.text + "</option>";
            } else {
                combopos += "<option value='" + value.value + "'>" + value.text + "</option>";
            }

        });
        combopos += '</select>';
        /*
        var combofabri = '<select class="form-control micombofabheli sltchangefabricanteheli_' + nFilas + '" id="XID_FABRICANTE_HELICE_' + nFilas + '"  name="XID_FABRICANTE_HELICE_' + nFilas + '" onchange="cargarComboHelice(' + nFilas + ')" >';
        combofabri += "<option value='0'></option>";
        $.each(l_T_Genm_Fabricante, function (key, value) {
            if (item.XID_FABRICANTE_PA == value.value) {
                combofabri += "<option value='" + value.value + "' selected='selected' >" + value.text + "</option>";
            } else {
                combofabri += "<option value='" + value.value + "'>" + value.text + "</option>";
            }
        });
        combofabri += '</select>';

        var combomodelo = '<select class="form-control micombomodheli sltchangemodeloheli_' + nFilas + '"  id="XID_MODELO_HELICE_' + nFilas + '" name="XID_MODELO_HELICE_' + nFilas + '" >';
        combomodelo += "<option value='0'></option>";
        $.each(l_T_Genm_Modelo_Helice, function (key, value) {

            if (item.XID_MODELO_PA == value.value) {
                combomodelo += "<option value='" + value.value + "' selected='selected' >" + value.text + "</option>";
            } else {
                combomodelo += "<option value='" + value.value + "'>" + value.text + "</option>";
            }

        });
        combomodelo += '</select>';
        */
        var dataMotor = "<tr class='recorrerfila' id='filaHelice_" + nFilas + "' identificador='" + nFilas + "'    >"
            + "<td style='display:none;'><input type='text' class='form-control' id='XID_DATOS_HELICE_NO_" + nFilas + "' name='XID_DATOS_HELICE_NO_" + nFilas + "' value='" + item.XID_DATOS_HELICE_NO + "' /></td>"
            + "<td style='text-align: center;'>" + nFilas + "</td>"
            + "<td>" + combopos + "</td>"
            + "<td><input type='text' class='form-control' id='NUMERO_SERIE_HELICE_" + nFilas + "' name='NUMERO_SERIE_HELICE_" + nFilas + "'  value='" + item.NUMERO_SERIE + "' /></td>"
            + "<td><input type='text' class='form-control' id='DESC_FABRICANTE_HEL_" + nFilas + "' name='DESC_FABRICANTE_HEL_" + nFilas + "'  value='" + item.DESC_FABRICANTE_HEL + "' /></td>"
            + "<td><input type='text' class='form-control' id='DESC_MODELO_HEL_" + nFilas + "' name='DESC_MODELO_HEL_" + nFilas + "'  value='" + item.DESC_MODELO_HEL + "' /></td>"
            + "<td><input type='text' class='form-control clshora' id='TSN_HORA_HELICE_" + nFilas + "' name='TSN_HORA_HELICE_" + nFilas + "' value='" + item.TSN_HORA + "' /></td>"
            + "<td><input type='text' class='form-control clsminuto' id='TSN_MINUTO_HELICE_" + nFilas + "' name='TSN_MINUTO_HELICE_" + nFilas + "' value='" + item.TSN_MINUTO + "' /></td>"
            + "<td><input type='text' class='form-control clsciclo' id='TSN_CICLO_HELICE_" + nFilas + "' name='TSN_CICLO_HELICE_" + nFilas + "'  value='" + item.TSN_CICLOS + "' /></td>"
            + "<td><input type='text' class='form-control clshora' id='TSO_HORA_HELICE_" + nFilas + "' name='TSO_HORA_HELICE_" + nFilas + "' value='" + item.TSO_HORA + "' /></td>"
            + "<td><input type='text' class='form-control clsminuto' id='TSO_MINUTO_HELICE_" + nFilas + "' name='TSO_MINUTO_HELICE_" + nFilas + "' value='" + item.TSO_MINUTO + "' /></td>"
            + "<td><input type='text' class='form-control clsciclo' id='TSO_CICLO_HELICE_" + nFilas + "' name='TSO_CICLO_HELICE_" + nFilas + "' value='" + item.TSO_CICLOS + "' /></td>"
            + "<td><button type='button' id='btnEliminar' class='btn btn-default btn-xs' data-toggle='tooltip' data-placement='top' title='Eliminar Registro' onclick=eliminarfilaHelice('" + nFilas + "') > <span class='glyphicon glyphicon-trash'></span></button></td>"
            + "</tr>";

        $("#tblHelice").append(dataMotor);

        $("#ID_POSICION_HELICE_" + nFilas).kendoComboBox({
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
        /*
        $("#XID_FABRICANTE_HELICE_" + nFilas).kendoComboBox({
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

        $("#XID_MODELO_HELICE_" + nFilas).kendoComboBox({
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
        */
    });

    var nFilas = $("#tblHelice tr").length - 1;

    var combopos = '<select class="form-control micomboposheli sltchangeposheli_' + nFilas + '" id="ID_POSICION_HELICE_' + nFilas + '" name="ID_POSICION_HELICE_' + nFilas + '" >';
    combopos += "<option value='0'></option>";
    $.each(l_Genm_Posicion_Helice, function (key, value) {

        combopos += "<option value='" + value.value + "'>" + value.text + "</option>";

    });
    combopos += '</select>';
    /*
    var combofabri = '<select class="form-control micombofabheli sltchangefabricanteheli_' + nFilas + '" id="XID_FABRICANTE_HELICE_' + nFilas + '"  name="XID_FABRICANTE_HELICE_' + nFilas + '" onchange="cargarComboHelice(' + nFilas + ')" >';
    combofabri += "<option value='0'></option>";
    $.each(l_T_Genm_Fabricante, function (key, value) {

        combofabri += "<option value='" + value.value + "'>" + value.text + "</option>";

    });
    combofabri += '</select>';

    var combomodelo = '<select class="form-control micombomodheli sltchangemodeloheli_' + nFilas + '"  id="XID_MODELO_HELICE_' + nFilas + '" name="XID_MODELO_HELICE_' + nFilas + '" >';
    combomodelo += "<option value='0'></option>";
    combomodelo += '</select>';
    */
    var dataMotor = "<tr class='recorrerfila' id='filaHelice_" + nFilas + "' identificador='" + nFilas + "'    >"
        + "<td style='display:none;'><input type='text' class='form-control' id='XID_DATOS_HELICE_NO_" + nFilas + "' name='XID_DATOS_HELICE_NO_" + nFilas + "' /></td>"
        + "<td style='text-align: center;'>" + nFilas + "</td>"
        + "<td>" + combopos + "</td>"
        + "<td><input type='text' class='form-control' id='NUMERO_SERIE_HELICE_" + nFilas + "' name='NUMERO_SERIE_HELICE_" + nFilas + "'  /></td>"
        + "<td><input type='text' class='form-control' id='DESC_FABRICANTE_HEL_" + nFilas + "' name='DESC_FABRICANTE_HEL_" + nFilas + "'  /></td>"
        + "<td><input type='text' class='form-control' id='DESC_MODELO_HEL_" + nFilas + "' name='DESC_MODELO_HEL_" + nFilas + "'  /></td>"
        + "<td><input type='text' class='form-control clshora' id='TSN_HORA_HELICE_" + nFilas + "' name='TSN_HORA_HELICE_" + nFilas + "' value='0' /></td>"
        + "<td><input type='text' class='form-control clsminuto' id='TSN_MINUTO_HELICE_" + nFilas + "' name='TSN_MINUTO_HELICE_" + nFilas + "' value='0' /></td>"
        + "<td><input type='text' class='form-control clsciclo' id='TSN_CICLO_HELICE_" + nFilas + "' name='TSN_CICLO_HELICE_" + nFilas + "'  value='0' /></td>"
        + "<td><input type='text' class='form-control clshora' id='TSO_HORA_HELICE_" + nFilas + "' name='TSO_HORA_HELICE_" + nFilas + "' value='0' /></td>"
        + "<td><input type='text' class='form-control clsminuto' id='TSO_MINUTO_HELICE_" + nFilas + "' name='TSO_MINUTO_HELICE_" + nFilas + "' value='0' /></td>"
        + "<td><input type='text' class='form-control clsciclo' id='TSO_CICLO_HELICE_" + nFilas + "' name='TSO_CICLO_HELICE_" + nFilas + "' value='0' /></td>"
        + "<td><button type='button' id='btnEliminar' class='btn btn-default btn-xs' data-toggle='tooltip' data-placement='top' title='Eliminar Registro' onclick=eliminarfilaHelice('" + nFilas + "') > <span class='glyphicon glyphicon-trash'></span></button></td>"
        + "</tr>";

    $("#tblHelice").append(dataMotor);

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
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
        }
    });
    /*
    $("#XID_FABRICANTE_HELICE_" + nFilas).kendoComboBox({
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

    $("#XID_MODELO_HELICE_" + nFilas).kendoComboBox({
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
    */
});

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
                        text: ""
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
            text: ""
        });
        var multiselect = $("#XID_MODELO_HELICE_" + id).data("kendoComboBox");
        multiselect.setDataSource(lModelo);
        multiselectCT.value([]);

    }

};

function eliminarfilaHelice(index) {

    $("#divErrorTabHelice").hide();

    var id = $("#XID_DATOS_HELICE_NO_" + index).val();

    if (id == "") {

        $("#filaHelice_" + index).remove();
        actulizarItem("tblHelice");

    } else {

        bootbox.confirm("¿Desea eliminar la fila seleccionada?", function (res) {
            if (res) {


                $.ajax({
                    datatype: 'json',
                    contentType: "application/json",
                    url: '/NotificacionObligatoria/EliminarFilaHelice',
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

};

//HELICOPTERO
$(document).on("click", "#addHelicopteroAeronave", function () {

    $("#divErrorTabHelicoptero").hide();

    //var l_T_Genm_Fabricante = $('#ID_FABRICANTE_PA_').data('kendoComboBox').dataSource.view();
    //var l_T_Genm_Modelo_Helicoptero = $('#ID_MODELO_HELICOPTERO_PA_').data('kendoComboBox').dataSource.view();
    var l_T_Mae_Tipo_Helicoptero = $('#ID_TIPO_HELICOPTERO_PA_').data('kendoComboBox').dataSource.view();

    var objHelicopteroAjax = [];

    $("#tblHelicoptero tr.recorrerfila").each(function (index, element) {

        var ident = $(this).attr("identificador");

        var dataHelicoptero = {
            XID_DATOS_BASICO_NO: $("#XID_DATOS_BASICO_NO").val(),
            XID_DATOS_HELICOPTERO_NO: $(element).find("#XID_DATOS_HELICOPTERO_NO_" + ident).val(),
            ID_TIPO_HELICOPTERO_PA: $(element).find("#ID_POSICION_HELICOPTERO_" + ident + "  option:selected").val(),
            NUMERO_SERIE: $(element).find("#NUMERO_SERIE_HELICOPTERO_" + ident).val(),
            DESC_FABRICANTE_HELICOP: $(element).find("#DESC_FABRICANTE_HELICOP_" + ident).val(),
            DESC_MODELO_HELICOP: $(element).find("#DESC_MODELO_HELICOP_" + ident).val(),
            TSN_HORA: $(element).find("#TSN_HORA_HELICOPTERO_" + ident).val(),
            TSN_MINUTO: $(element).find("#TSN_MINUTO_HELICOPTERO_" + ident).val(),
            TSN_CICLOS: $(element).find("#TSN_CICLO_HELICOPTERO_" + ident).val(),
            TSO_HORA: $(element).find("#TSO_HORA_HELICOPTERO_" + ident).val(),
            TSO_MINUTO: $(element).find("#TSO_MINUTO_HELICOPTERO_" + ident).val(),
            TSO_CICLOS: $(element).find("#TSO_CICLO_HELICOPTERO_" + ident).val()
        }

        objHelicopteroAjax.push(dataHelicoptero);
    });

    console.log(objHelicopteroAjax);

    $("#tblHelicoptero tr.recorrerfila").remove();

    $.each(objHelicopteroAjax, function (index, item) {

        var nFilas = $("#tblHelicoptero tr").length - 1;


        var combopos = '<select class="form-control micomboposhelicop sltchangeposhelicop_' + nFilas + '" id="ID_POSICION_HELICOPTERO_' + nFilas + '" name="ID_POSICION_HELICOPTERO_' + nFilas + '" >';
        combopos += "<option value='0'></option>";
        $.each(l_T_Mae_Tipo_Helicoptero, function (key, value) {
            if (item.ID_TIPO_HELICOPTERO_PA == value.value) {
                combopos += "<option value='" + value.value + "' selected='selected' >" + value.text + "</option>";
            } else {
                combopos += "<option value='" + value.value + "'>" + value.text + "</option>";
            }

        });
        combopos += '</select>';
        /*
        var combofabri = '<select class="form-control micombofabhelicop sltchangefabricantehelicop_' + nFilas + '" id="XID_FABRICANTE_HELICOPTERO_' + nFilas + '"  name="XID_FABRICANTE_HELICOPTERO_' + nFilas + '" onchange="cargarComboHelicoptero(' + nFilas + ')" >';
        combofabri += "<option value='0'></option>";
        $.each(l_T_Genm_Fabricante, function (key, value) {
            if (item.XID_FABRICANTE_PA == value.value) {
                combofabri += "<option value='" + value.value + "' selected='selected' >" + value.text + "</option>";
            } else {
                combofabri += "<option value='" + value.value + "'>" + value.text + "</option>";
            }
        });
        combofabri += '</select>';

        var combomodelo = '<select class="form-control micombomodhelicop sltchangemodelohelicop_' + nFilas + '"  id="XID_MODELO_HELICOPTERO_' + nFilas + '" name="XID_MODELO_HELICOPTERO_' + nFilas + '" >';
        combomodelo += "<option value='0'></option>";
        $.each(l_T_Genm_Modelo_Helicoptero, function (key, value) {

            if (item.XID_MODELO_PA == value.value) {
                combomodelo += "<option value='" + value.value + "' selected='selected' >" + value.text + "</option>";
            } else {
                combomodelo += "<option value='" + value.value + "'>" + value.text + "</option>";
            }

        });
        combomodelo += '</select>';
        */
        var dataMotor = "<tr class='recorrerfila' id='filaHelicop_" + nFilas + "' identificador='" + nFilas + "'    >"
            + "<td style='display:none;'><input type='text' class='form-control' id='XID_DATOS_HELICOPTERO_NO_" + nFilas + "' name='XID_DATOS_HELICOPTERO_NO_" + nFilas + "' value='" + item.XID_DATOS_HELICOPTERO_NO + "' /></td>"
            + "<td style='text-align: center;'>" + nFilas + "</td>"
            + "<td>" + combopos + "</td>"
            + "<td><input type='text' class='form-control' id='NUMERO_SERIE_HELICOPTERO_" + nFilas + "' name='NUMERO_SERIE_HELICOPTERO_" + nFilas + "'  value='" + item.NUMERO_SERIE + "' /></td>"
            + "<td><input type='text' class='form-control' id='DESC_FABRICANTE_HELICOP_" + nFilas + "' name='DESC_FABRICANTE_HELICOP_" + nFilas + "'  value='" + item.DESC_FABRICANTE_HELICOP + "' /></td>"
            + "<td><input type='text' class='form-control' id='DESC_MODELO_HELICOP_" + nFilas + "' name='DESC_MODELO_HELICOP_" + nFilas + "'  value='" + item.DESC_MODELO_HELICOP + "' /></td>"
            + "<td><input type='text' class='form-control clshora' id='TSN_HORA_HELICOPTERO_" + nFilas + "' name='TSN_HORA_HELICOPTERO_" + nFilas + "' value='" + item.TSN_HORA + "' /></td>"
            + "<td><input type='text' class='form-control clsminuto' id='TSN_MINUTO_HELICOPTERO_" + nFilas + "' name='TSN_MINUTO_HELICOPTERO_" + nFilas + "' value='" + item.TSN_MINUTO + "' /></td>"
            + "<td><input type='text' class='form-control clsciclo' id='TSN_CICLO_HELICOPTERO_" + nFilas + "' name='TSN_CICLO_HELICOPTERO_" + nFilas + "'  value='" + item.TSN_CICLOS + "' /></td>"
            + "<td><input type='text' class='form-control clshora' id='TSO_HORA_HELICOPTERO_" + nFilas + "' name='TSO_HORA_HELICOPTERO_" + nFilas + "' value='" + item.TSO_HORA + "' /></td>"
            + "<td><input type='text' class='form-control clsminuto' id='TSO_MINUTO_HELICOPTERO_" + nFilas + "' name='TSO_MINUTO_HELICOPTERO_" + nFilas + "' value='" + item.TSO_MINUTO + "' /></td>"
            + "<td><input type='text' class='form-control clsciclo' id='TSO_CICLO_HELICOPTERO_" + nFilas + "' name='TSO_CICLO_HELICOPTERO_" + nFilas + "' value='" + item.TSO_CICLOS + "' /></td>"
            + "<td><button type='button' id='btnEliminar' class='btn btn-default btn-xs' data-toggle='tooltip' data-placement='top' title='Eliminar Registro' onclick=eliminarfilaHelicoptero('" + nFilas + "') > <span class='glyphicon glyphicon-trash'></span></button></td>"
            + "</tr>";

        $("#tblHelicoptero").append(dataMotor);

        $("#ID_POSICION_HELICOPTERO_" + nFilas).kendoComboBox({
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
        /*
        $("#XID_FABRICANTE_HELICOPTERO_" + nFilas).kendoComboBox({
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

        $("#XID_MODELO_HELICOPTERO_" + nFilas).kendoComboBox({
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
        */
    });

    var nFilas = $("#tblHelicoptero tr").length - 1;

    var combopos = '<select class="form-control micomboposhelicop sltchangeposhelicop_' + nFilas + '" id="ID_POSICION_HELICOPTERO_' + nFilas + '" name="ID_POSICION_HELICOPTERO_' + nFilas + '" >';
    combopos += "<option value='0'></option>";
    $.each(l_T_Mae_Tipo_Helicoptero, function (key, value) {

        combopos += "<option value='" + value.value + "'>" + value.text + "</option>";

    });
    combopos += '</select>';
    /*
    var combofabri = '<select class="form-control micombofabhelicop sltchangefabricantehelicop_' + nFilas + '" id="XID_FABRICANTE_HELICOPTERO_' + nFilas + '"  name="XID_FABRICANTE_HELICOPTERO_' + nFilas + '" onchange="cargarComboHelicoptero(' + nFilas + ')" >';
    combofabri += "<option value='0'></option>";
    $.each(l_T_Genm_Fabricante, function (key, value) {

        combofabri += "<option value='" + value.value + "'>" + value.text + "</option>";

    });
    combofabri += '</select>';

    var combomodelo = '<select class="form-control micombomodhelicop sltchangemodelohelicop_' + nFilas + '"  id="XID_MODELO_HELICOPTERO_' + nFilas + '" name="XID_MODELO_HELICOPTERO_' + nFilas + '" >';
    combomodelo += "<option value='0'></option>";
    combomodelo += '</select>';
    */
    var dataMotor = "<tr class='recorrerfila' id='filaHelicop_" + nFilas + "' identificador='" + nFilas + "'    >"
        + "<td style='display:none;'><input type='text' class='form-control' id='XID_DATOS_HELICOPTERO_NO_" + nFilas + "' name='XID_DATOS_HELICOPTERO_NO_" + nFilas + "' /></td>"
        + "<td style='text-align: center;'>" + nFilas + "</td>"
        + "<td>" + combopos + "</td>"
        + "<td><input type='text' class='form-control' id='NUMERO_SERIE_HELICOPTERO_" + nFilas + "' name='NUMERO_SERIE_HELICOPTERO_" + nFilas + "'  /></td>"
        + "<td><input type='text' class='form-control' id='DESC_FABRICANTE_HELICOP_" + nFilas + "' name='DESC_FABRICANTE_HELICOP_" + nFilas + "'  /></td>"
        + "<td><input type='text' class='form-control' id='DESC_MODELO_HELICOP_" + nFilas + "' name='DESC_MODELO_HELICOP_" + nFilas + "'  /></td>"
        + "<td><input type='text' class='form-control clshora' id='TSN_HORA_HELICOPTERO_" + nFilas + "' name='TSN_HORA_HELICOPTERO_" + nFilas + "' value='0' /></td>"
        + "<td><input type='text' class='form-control clsminuto' id='TSN_MINUTO_HELICOPTERO_" + nFilas + "' name='TSN_MINUTO_HELICOPTERO_" + nFilas + "' value='0' /></td>"
        + "<td><input type='text' class='form-control clsciclo' id='TSN_CICLO_HELICOPTERO_" + nFilas + "' name='TSN_CICLO_HELICOPTERO_" + nFilas + "'  value='0' /></td>"
        + "<td><input type='text' class='form-control clshora' id='TSO_HORA_HELICOPTERO_" + nFilas + "' name='TSO_HORA_HELICOPTERO_" + nFilas + "' value='0' /></td>"
        + "<td><input type='text' class='form-control clsminuto' id='TSO_MINUTO_HELICOPTERO_" + nFilas + "' name='TSO_MINUTO_HELICOPTERO_" + nFilas + "' value='0' /></td>"
        + "<td><input type='text' class='form-control clsciclo' id='TSO_CICLO_HELICOPTERO_" + nFilas + "' name='TSO_CICLO_HELICOPTERO_" + nFilas + "' value='0' /></td>"
        + "<td><button type='button' id='btnEliminar' class='btn btn-default btn-xs' data-toggle='tooltip' data-placement='top' title='Eliminar Registro' onclick=eliminarfilaHelicoptero('" + nFilas + "') > <span class='glyphicon glyphicon-trash'></span></button></td>"
        + "</tr>";

    $("#tblHelicoptero").append(dataMotor);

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
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
        }
    });
    /*
    $("#XID_FABRICANTE_HELICOPTERO_" + nFilas).kendoComboBox({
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

    $("#XID_MODELO_HELICOPTERO_" + nFilas).kendoComboBox({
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
    */
});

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
                        text: ""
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
            text: ""
        });

        var multiselect = $("#XID_MODELO_HELICOPTERO_" + id).data("kendoComboBox");
        multiselect.setDataSource(lModelo);
        multiselectCT.value([]);

    }

};

function eliminarfilaHelicoptero(index) {

    $("#divErrorTabHelicoptero").hide();

    var id = $("#XID_DATOS_HELICOPTERO_NO_" + index).val();

    if (id == "") {

        $("#filaHelicop_" + index).remove();
        actulizarItem("tblHelicoptero");

    } else {

        bootbox.confirm("¿Desea eliminar la fila seleccionada?", function (res) {
            if (res) {


                $.ajax({
                    datatype: 'json',
                    contentType: "application/json",
                    url: '/NotificacionObligatoria/EliminarFilaHelicoptero',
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
};

//Rotor Principal
$(document).on("click", "#addRotorPrincipal", function () {

    $("#divErrorTabRotoPrincipal").hide();

    var objRotorPrincipalAjax = [];

    $("#tblRotorPrincipal tr.recorrerfila").each(function (index, element) {

        var ident = $(this).attr("identificador");

        var dataRotorPrincipal = {
            XID_DATOS_BASICO_NO: $("#XID_DATOS_BASICO_NO").val(),
            XID_DATOS_ROT_PRIN_NO: $(element).find("#XID_DATOS_ROT_PRIN_NO_" + ident).val(),
            NUMERO_SERIE: $(element).find("#NUMERO_SERIE_RP_" + ident).val(),
            DESC_FABRICANTE_RP: $(element).find("#DESC_FABRICANTE_RP_" + ident).val(),
            DESC_MODELO_RP: $(element).find("#DESC_MODELO_RP_" + ident).val(),
            TSN_HORA: $(element).find("#TSN_HORA_RP_" + ident).val(),
            TSN_MINUTO: $(element).find("#TSN_MINUTO_RP_" + ident).val(),
            TSN_CICLOS: $(element).find("#TSN_CICLO_RP_" + ident).val(),
            TSO_HORA: $(element).find("#TSO_HORA_RP_" + ident).val(),
            TSO_MINUTO: $(element).find("#TSO_MINUTO_RP_" + ident).val(),
            TSO_CICLOS: $(element).find("#TSO_CICLO_RP_" + ident).val()
        }

        objRotorPrincipalAjax.push(dataRotorPrincipal);
    });

    console.log(objRotorPrincipalAjax);

    $("#tblRotorPrincipal tr.recorrerfila").remove();

    $.each(objRotorPrincipalAjax, function (index, item) {

        var nFilas = $("#tblRotorPrincipal tr").length - 1;


        var dataRotorPrincipal = "<tr class='recorrerfila' id='filaRP_" + nFilas + "' identificador='" + nFilas + "'    >"
            + "<td style='display:none;'><input type='text' class='form-control' id='XID_DATOS_ROT_PRIN_NO_" + nFilas + "' name='XID_DATOS_ROT_PRIN_NO_" + nFilas + "' value='" + item.XID_DATOS_ROT_PRIN_NO + "' /></td>"
            + "<td style='text-align: center;'>" + nFilas + "</td>"
            + "<td><input type='text' class='form-control' id='NUMERO_SERIE_RP_" + nFilas + "' name='NUMERO_SERIE_RP_" + nFilas + "'  value='" + item.NUMERO_SERIE + "' /></td>"
            + "<td><input type='text' class='form-control' id='DESC_FABRICANTE_RP_" + nFilas + "' name='DESC_FABRICANTE_RP_" + nFilas + "'  value='" + item.DESC_FABRICANTE_RP + "' /></td>"
            + "<td><input type='text' class='form-control' id='DESC_MODELO_RP_" + nFilas + "' name='DESC_MODELO_RP_" + nFilas + "'  value='" + item.DESC_MODELO_RP + "' /></td>"
            + "<td><input type='text' class='form-control clshora' id='TSN_HORA_RP_" + nFilas + "' name='TSN_HORA_RP_" + nFilas + "' value='" + item.TSN_HORA + "' /></td>"
            + "<td><input type='text' class='form-control clsminuto' id='TSN_MINUTO_RP_" + nFilas + "' name='TSN_MINUTO_RP_" + nFilas + "' value='" + item.TSN_MINUTO + "' /></td>"
            + "<td><input type='text' class='form-control clsciclo' id='TSN_CICLO_RP_" + nFilas + "' name='TSN_CICLO_RP_" + nFilas + "'  value='" + item.TSN_CICLOS + "' /></td>"
            + "<td><input type='text' class='form-control clshora' id='TSO_HORA_RP_" + nFilas + "' name='TSO_HORA_RP_" + nFilas + "' value='" + item.TSO_HORA + "' /></td>"
            + "<td><input type='text' class='form-control clsminuto' id='TSO_MINUTO_RP_" + nFilas + "' name='TSO_MINUTO_RP_" + nFilas + "' value='" + item.TSO_MINUTO + "' /></td>"
            + "<td><input type='text' class='form-control clsciclo' id='TSO_CICLO_RP_" + nFilas + "' name='TSO_CICLO_RP_" + nFilas + "' value='" + item.TSO_CICLOS + "' /></td>"
            + "<td><button type='button' id='btnEliminar' class='btn btn-default btn-xs' data-toggle='tooltip' data-placement='top' title='Eliminar Registro' onclick=eliminarfilaRP('" + nFilas + "') > <span class='glyphicon glyphicon-trash'></span></button></td>"
            + "</tr>";

        $("#tblRotorPrincipal").append(dataRotorPrincipal);

    });

    var nFilas = $("#tblRotorPrincipal tr").length - 1;


    var dataRotorPrincipal = "<tr class='recorrerfila' id='filaRP_" + nFilas + "' identificador='" + nFilas + "'    >"
        + "<td style='display:none;'><input type='text' class='form-control' id='XID_DATOS_ROT_PRIN_NO_" + nFilas + "' name='XID_DATOS_ROT_PRIN_NO_" + nFilas + "' /></td>"
        + "<td style='text-align: center;'>" + nFilas + "</td>"
        + "<td><input type='text' class='form-control' id='NUMERO_SERIE_RP_" + nFilas + "' name='NUMERO_SERIE_RP_" + nFilas + "'  /></td>"
        + "<td><input type='text' class='form-control' id='DESC_FABRICANTE_RP_" + nFilas + "' name='DESC_FABRICANTE_RP_" + nFilas + "'  /></td>"
        + "<td><input type='text' class='form-control' id='DESC_MODELO_RP_" + nFilas + "' name='DESC_MODELO_RP_" + nFilas + "'  /></td>"
        + "<td><input type='text' class='form-control clshora' id='TSN_HORA_RP_" + nFilas + "' name='TSN_HORA_RP_" + nFilas + "' value='0' /></td>"
        + "<td><input type='text' class='form-control clsminuto' id='TSN_MINUTO_RP_" + nFilas + "' name='TSN_MINUTO_RP_" + nFilas + "' value='0' /></td>"
        + "<td><input type='text' class='form-control clsciclo' id='TSN_CICLO_RP_" + nFilas + "' name='TSN_CICLO_RP_" + nFilas + "'  value='0' /></td>"
        + "<td><input type='text' class='form-control clshora' id='TSO_HORA_RP_" + nFilas + "' name='TSO_HORA_RP_" + nFilas + "' value='0' /></td>"
        + "<td><input type='text' class='form-control clsminuto' id='TSO_MINUTO_RP_" + nFilas + "' name='TSO_MINUTO_RP_" + nFilas + "' value='0' /></td>"
        + "<td><input type='text' class='form-control clsciclo' id='TSO_CICLO_RP_" + nFilas + "' name='TSO_CICLO_RP_" + nFilas + "' value='0' /></td>"
        + "<td><button type='button' id='btnEliminar' class='btn btn-default btn-xs' data-toggle='tooltip' data-placement='top' title='Eliminar Registro' onclick=eliminarfilaRP('" + nFilas + "') > <span class='glyphicon glyphicon-trash'></span></button></td>"
        + "</tr>";

    $("#tblRotorPrincipal").append(dataRotorPrincipal);

    $(".clshora").autoNumeric('init', { vMin: 0, vMax: 9999999999999999999999999, aSep: '' });
    $(".clsminuto").autoNumeric('init', { vMin: 0, vMax: 59, aSep: '' });
    $(".clsciclo").autoNumeric('init', { vMin: 0, vMax: 9999999999999999999999999, aSep: '' });


});

function eliminarfilaRP(index) {

    $("#divErrorTabRotoPrincipal").hide();

    var id = $("#XID_DATOS_ROT_PRIN_NO_" + index).val();

    if (id == "") {

        $("#filaRP_" + index).remove();
        actulizarItem("tblRotorPrincipal");

    } else {

        bootbox.confirm("¿Desea eliminar la fila seleccionada?", function (res) {
            if (res) {


                $.ajax({
                    datatype: 'json',
                    contentType: "application/json",
                    url: '/NotificacionObligatoria/EliminarFilaRP',
                    type: 'POST',
                    data: JSON.stringify({ objIndex: id }),
                    beforeSend: function () {
                        bloquoteObject();
                    },
                    success: function (data) {

                        if (!data.rpta) {
                            errorAddModelo("divErrorTabRotoPrincipal", "ulListaErrorTabRotoPrincipal", data.errores);
                        } else {

                            $("#filaRP_" + index).remove();
                            actulizarItem("tblRotorPrincipal");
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
};

//Rotor Cola
$(document).on("click", "#addRotorCola", function () {

    $("#divErrorTabRotoCola").hide();

    var objRotorColaAjax = [];

    $("#tblRotorCola tr.recorrerfila").each(function (index, element) {

        var ident = $(this).attr("identificador");

        var dataRotorCola = {
            XID_DATOS_BASICO_NO: $("#XID_DATOS_BASICO_NO").val(),
            XID_DATOS_ROT_COLA_NO: $(element).find("#XID_DATOS_ROT_COLA_NO_" + ident).val(),
            NUMERO_SERIE: $(element).find("#NUMERO_SERIE_RC_" + ident).val(),
            DESC_FABRICANTE_RC: $(element).find("#DESC_FABRICANTE_RC_" + ident).val(),
            DESC_MODELO_RC: $(element).find("#DESC_MODELO_RC_" + ident).val(),
            TSN_HORA: $(element).find("#TSN_HORA_RC_" + ident).val(),
            TSN_MINUTO: $(element).find("#TSN_MINUTO_RC_" + ident).val(),
            TSN_CICLOS: $(element).find("#TSN_CICLO_RC_" + ident).val(),
            TSO_HORA: $(element).find("#TSO_HORA_RC_" + ident).val(),
            TSO_MINUTO: $(element).find("#TSO_MINUTO_RC_" + ident).val(),
            TSO_CICLOS: $(element).find("#TSO_CICLO_RC_" + ident).val()
        }

        objRotorColaAjax.push(dataRotorCola);
    });

    console.log(objRotorColaAjax);

    $("#tblRotorCola tr.recorrerfila").remove();

    $.each(objRotorColaAjax, function (index, item) {

        var nFilas = $("#tblRotorCola tr").length - 1;


        var dataRotorCola = "<tr class='recorrerfila' id='filaRC_" + nFilas + "' identificador='" + nFilas + "'    >"
            + "<td style='display:none;'><input type='text' class='form-control' id='XID_DATOS_ROT_COLA_NO_" + nFilas + "' name='XID_DATOS_ROT_COLA_NO_" + nFilas + "' value='" + item.XID_DATOS_ROT_COLA_NO + "' /></td>"
            + "<td style='text-align: center;'>" + nFilas + "</td>"
            + "<td><input type='text' class='form-control' id='NUMERO_SERIE_RC_" + nFilas + "' name='NUMERO_SERIE_RC_" + nFilas + "'  value='" + item.NUMERO_SERIE + "' /></td>"
            + "<td><input type='text' class='form-control' id='DESC_FABRICANTE_RC_" + nFilas + "' name='DESC_FABRICANTE_RC_" + nFilas + "'  value='" + item.DESC_FABRICANTE_RC + "' /></td>"
            + "<td><input type='text' class='form-control' id='DESC_MODELO_RC_" + nFilas + "' name='DESC_MODELO_RC_" + nFilas + "'  value='" + item.DESC_MODELO_RC + "' /></td>"
            + "<td><input type='text' class='form-control clshora' id='TSN_HORA_RC_" + nFilas + "' name='TSN_HORA_RC_" + nFilas + "' value='" + item.TSN_HORA + "' /></td>"
            + "<td><input type='text' class='form-control clsminuto' id='TSN_MINUTO_RC_" + nFilas + "' name='TSN_MINUTO_RC_" + nFilas + "' value='" + item.TSN_MINUTO + "' /></td>"
            + "<td><input type='text' class='form-control clsciclo' id='TSN_CICLO_RC_" + nFilas + "' name='TSN_CICLO_RC_" + nFilas + "'  value='" + item.TSN_CICLOS + "' /></td>"
            + "<td><input type='text' class='form-control clshora' id='TSO_HORA_RC_" + nFilas + "' name='TSO_HORA_RC_" + nFilas + "' value='" + item.TSO_HORA + "' /></td>"
            + "<td><input type='text' class='form-control clsminuto' id='TSO_MINUTO_RC_" + nFilas + "' name='TSO_MINUTO_RC_" + nFilas + "' value='" + item.TSO_MINUTO + "' /></td>"
            + "<td><input type='text' class='form-control clsciclo' id='TSO_CICLO_RC_" + nFilas + "' name='TSO_CICLO_RC_" + nFilas + "' value='" + item.TSO_CICLOS + "' /></td>"
            + "<td><button type='button' id='btnEliminar' class='btn btn-default btn-xs' data-toggle='tooltip' data-placement='top' title='Eliminar Registro' onclick=eliminarfilaRC('" + nFilas + "') > <span class='glyphicon glyphicon-trash'></span></button></td>"
            + "</tr>";

        $("#tblRotorCola").append(dataRotorCola);

    });

    var nFilas = $("#tblRotorCola tr").length - 1;


    var dataRotorCola = "<tr class='recorrerfila' id='filaRC_" + nFilas + "' identificador='" + nFilas + "'    >"
        + "<td style='display:none;'><input type='text' class='form-control' id='XID_DATOS_ROT_COLA_NO_" + nFilas + "' name='XID_DATOS_ROT_COLA_NO_" + nFilas + "' /></td>"
        + "<td style='text-align: center;'>" + nFilas + "</td>"
        + "<td><input type='text' class='form-control' id='NUMERO_SERIE_RC_" + nFilas + "' name='NUMERO_SERIE_RC_" + nFilas + "'  /></td>"
        + "<td><input type='text' class='form-control' id='DESC_FABRICANTE_RC_" + nFilas + "' name='DESC_FABRICANTE_RC_" + nFilas + "'  /></td>"
        + "<td><input type='text' class='form-control' id='DESC_MODELO_RC_" + nFilas + "' name='DESC_MODELO_RC_" + nFilas + "'  /></td>"
        + "<td><input type='text' class='form-control clshora' id='TSN_HORA_RC_" + nFilas + "' name='TSN_HORA_RC_" + nFilas + "' value='0' /></td>"
        + "<td><input type='text' class='form-control clsminuto' id='TSN_MINUTO_RC_" + nFilas + "' name='TSN_MINUTO_RC_" + nFilas + "' value='0' /></td>"
        + "<td><input type='text' class='form-control clsciclo' id='TSN_CICLO_RC_" + nFilas + "' name='TSN_CICLO_RC_" + nFilas + "'  value='0' /></td>"
        + "<td><input type='text' class='form-control clshora' id='TSO_HORA_RC_" + nFilas + "' name='TSO_HORA_RC_" + nFilas + "' value='0' /></td>"
        + "<td><input type='text' class='form-control clsminuto' id='TSO_MINUTO_RC_" + nFilas + "' name='TSO_MINUTO_RC_" + nFilas + "' value='0' /></td>"
        + "<td><input type='text' class='form-control clsciclo' id='TSO_CICLO_RC_" + nFilas + "' name='TSO_CICLO_RC_" + nFilas + "' value='0' /></td>"
        + "<td><button type='button' id='btnEliminar' class='btn btn-default btn-xs' data-toggle='tooltip' data-placement='top' title='Eliminar Registro' onclick=eliminarfilaRC('" + nFilas + "') > <span class='glyphicon glyphicon-trash'></span></button></td>"
        + "</tr>";

    $("#tblRotorCola").append(dataRotorCola);

    $(".clshora").autoNumeric('init', { vMin: 0, vMax: 9999999999999999999999999, aSep: '' });
    $(".clsminuto").autoNumeric('init', { vMin: 0, vMax: 59, aSep: '' });
    $(".clsciclo").autoNumeric('init', { vMin: 0, vMax: 9999999999999999999999999, aSep: '' });


});

function eliminarfilaRC(index) {

    $("#divErrorTabRotoCola").hide();

    var id = $("#XID_DATOS_ROT_COLA_NO_" + index).val();

    if (id == "") {

        $("#filaRC_" + index).remove();
        actulizarItem("tblRotorCola");

    } else {

        bootbox.confirm("¿Desea eliminar la fila seleccionada?", function (res) {
            if (res) {


                $.ajax({
                    datatype: 'json',
                    contentType: "application/json",
                    url: '/NotificacionObligatoria/EliminarFilaRC',
                    type: 'POST',
                    data: JSON.stringify({ objIndex: id }),
                    beforeSend: function () {
                        bloquoteObject();
                    },
                    success: function (data) {

                        if (!data.rpta) {
                            errorAddModelo("divErrorTabRotoCola", "ulListaErrorTabRotoCola", data.errores);
                        } else {

                            $("#filaRC_" + index).remove();
                            actulizarItem("tblRotorCola");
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
};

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

};

function actionRegComponente() {

    $("#divErrorTabFalla").hide();

    var l_T_Mae_Componente = $('#ID_COMPONENTE_PARTE_IDS_').data('kendoComboBox').dataSource.view();
    var l_T_Mae_Codigo_Ata = $('#ID_CODIGO_ATA_').data('kendoComboBox').dataSource.view();
    var l_T_Mae_Sub_Codigo_Ata = $('#ID_SUB_CODIGO_ATA_').data('kendoComboBox').dataSource.view();


    var objComponenteFalla = [];

    $("#tblComponente tr.recorrerfila").each(function (index, element) {

        var ident = $(this).attr("identificador");

        var dataComponente = {
            XID_COMPONENTE_FALLA_NO: $(element).find("#XID_COMPONENTE_FALLA_NO_" + ident).val(),
            XID_CODIGO_ATA: $(element).find("#XID_CODIGO_ATA_" + ident + "  option:selected").val(),
            XID_SUB_CODIGO_ATA: $(element).find("#XID_SUB_CODIGO_ATA_" + ident + "  option:selected").val(),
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
            MODELO: $(element).find("#MODELO_" + ident).val()
        }

        objComponenteFalla.push(dataComponente);
    });

    console.log(objComponenteFalla);


    $("#tblComponente tr.recorrerfila").remove();

    $.each(objComponenteFalla, function (index, item) {

        var nFilas = $("#tblComponente tr").length;


        var combopos = '<select class="form-control micombocomponente"  id="XID_COMPONENTE_PARTE_IDS_' + nFilas + '" name="XID_COMPONENTE_PARTE_IDS_' + nFilas + '" >';
        combopos += "<option value='0'></option>";
        $.each(l_T_Mae_Componente, function (key, value) {

            if (item.XID_COMPONENTE_PARTE_IDS == value.value) {
                combopos += "<option value='" + value.value + "' selected='selected' >" + value.text + "</option>";
            } else {
                combopos += "<option value='" + value.value + "'>" + value.text + "</option>";
            }


        });
        combopos += '</select>';
        var combocodata = '<select class="form-control micombocodigoata"  id="XID_CODIGO_ATA_' + nFilas + '" name="XID_CODIGO_ATA_' + nFilas + '" onchange="cargarComboSubCodAta(' + nFilas + ')" >';
        combocodata += "<option value='0'></option>";
        $.each(l_T_Mae_Codigo_Ata, function (key, value) {

            if (item.XID_CODIGO_ATA == value.value) {
                combocodata += "<option value='" + value.value + "' selected='selected' >" + value.text + "</option>";
            } else {
                combocodata += "<option value='" + value.value + "'>" + value.text + "</option>";
            }


        });
        combocodata += '</select>';

        var combosubcodata = '<select class="form-control micombosubcodigoata"  id="XID_SUB_CODIGO_ATA_' + nFilas + '" name="XID_SUB_CODIGO_ATA_' + nFilas + '" >';
        combosubcodata += "<option value='0'></option>";
        $.each(l_T_Mae_Sub_Codigo_Ata, function (key, value) {

            if (item.XID_SUB_CODIGO_ATA == value.value) {
                combosubcodata += "<option value='" + value.value + "' selected='selected' >" + value.text + "</option>";
            } else {
                combosubcodata += "<option value='" + value.value + "'>" + value.text + "</option>";
            }


        });
        combosubcodata += '</select>';


        var dataComponente = "<tr class='recorrerfila' id='filaComponente_" + nFilas + "' identificador='" + nFilas + "'   >"
            + "<td style='display:none;'><input type='text' class='form-control' id='XID_COMPONENTE_FALLA_NO_" + nFilas + "' name='XID_COMPONENTE_FALLA_NO_" + nFilas + "' value='" + item.XID_COMPONENTE_FALLA_NO + "'  /></td>"
            + "<td style='text-align: center;'>" + nFilas + "</td>"
            + "<td style='display:none;'>" + combocodata + "</td>"
			+ "<td style='display:none;'>" + combosubcodata + "</td>"
            + "<td style='display:none;'><input type='text' class='form-control' id='SISTEMA_" + nFilas + "' name='SISTEMA_" + nFilas + "' value='" + item.SISTEMA + "' /></td>"
            + "<td><input type='text' class='form-control' id='NOMBRE_" + nFilas + "' name='NOMBRE_" + nFilas + "' value='" + item.NOMBRE + "' /></td>"
            + "<td><input type='text' class='form-control' id='FABRICANTE_" + nFilas + "' name='FABRICANTE_" + nFilas + "' value='" + item.FABRICANTE + "' /></td>"
            + "<td><input type='text' class='form-control' id='MODELO_" + nFilas + "' name='MODELO_" + nFilas + "' value='" + item.MODELO + "' /></td>"
            + "<td><input type='text' class='form-control' id='NUMERO_PARTE_" + nFilas + "' name='NUMERO_PARTE_" + nFilas + "' value='" + item.NUMERO_PARTE + "' /></td>"
            + "<td><input type='text' class='form-control' id='NUMERO_SERIE_" + nFilas + "' name='NUMERO_SERIE_" + nFilas + "' value='" + item.NUMERO_SERIE + "' /></td>"            
            + "<td><input type='text' class='form-control clshora' id='TSN_HORA_" + nFilas + "' name='TSN_HORA_" + nFilas + "' value='" + item.TSN_HORA + "' /></td>"
            + "<td><input type='text' class='form-control clsminuto' id='TSN_MINUTO_" + nFilas + "' name='TSN_MINUTO_" + nFilas + "' value='" + item.TSN_MINUTO + "' /></td>"
            + "<td><input type='text' class='form-control clshora' id='TSO_HORA_" + nFilas + "' name='TSO_HORA_" + nFilas + "' value='" + item.TSO_HORA + "' /></td>"
            + "<td><input type='text' class='form-control clsminuto' id='TSO_MINUTO_" + nFilas + "' name='TSO_MINUTO_" + nFilas + "' value='" + item.TSO_MINUTO + "' /></td>"
            + "<td>" + combopos + "</td>"
            + "<td><button type='button' id='btnEliminar' class='btn btn-default btn-xs' data-toggle='tooltip' data-placement='top' title='Eliminar Registro' onclick=eliminarfilaComponente('" + nFilas + "') > <span class='glyphicon glyphicon-trash'></span></button></td>"
            + "</tr>";

        $("#tblComponente").append(dataComponente);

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
    combopos += "<option value='0'></option>";
    $.each(l_T_Mae_Componente, function (key, value) {

        combopos += "<option value='" + value.value + "'>" + value.text + "</option>";

    });
    combopos += '</select>';

    var combocodata = '<select class="form-control micombocodigoata"  id="XID_CODIGO_ATA_' + nFilas + '" name="XID_CODIGO_ATA_' + nFilas + '" onchange="cargarComboSubCodAta(' + nFilas + ')" >';
    combocodata += "<option value='0'></option>";
    $.each(l_T_Mae_Codigo_Ata, function (key, value) {

        combocodata += "<option value='" + value.value + "'>" + value.text + "</option>";

    });
    combocodata += '</select>';

    var combosubcodata = '<select class="form-control micombosubcodigoata"  id="XID_SUB_CODIGO_ATA_' + nFilas + '" name="XID_SUB_CODIGO_ATA_' + nFilas + '" >';
    combosubcodata += "<option value='0'></option>";
    $.each(l_T_Mae_Sub_Codigo_Ata, function (key, value) {

        combosubcodata += "<option value='" + value.value + "'>" + value.text + "</option>";

    });
    combosubcodata += '</select>';


    var dataComponente = "<tr class='recorrerfila' id='filaComponente_" + nFilas + "' identificador='" + nFilas + "'   >"
        + "<td style='display:none;'><input type='text' class='form-control' id='XID_COMPONENTE_FALLA_NO_" + nFilas + "' name='XID_COMPONENTE_FALLA_NO_" + nFilas + "'  /></td>"
        + "<td style='text-align: center;'>" + nFilas + "</td>"
        /*+ "<td><input type='text' class='form-control' id='CODIGO_ATA_" + nFilas + "' name='CODIGO_ATA_" + nFilas + "' /></td>"*/
        + "<td style='display:none;'>" + combocodata + "</td>"
		+ "<td style='display:none;'>" + combosubcodata + "</td>"
        + "<td style='display:none;'><input type='text' class='form-control' id='SISTEMA_" + nFilas + "' name='SISTEMA_" + nFilas + "' /></td>"
        + "<td><input type='text' class='form-control' id='NOMBRE_" + nFilas + "' name='NOMBRE_" + nFilas + "' /></td>"
        + "<td><input type='text' class='form-control' id='FABRICANTE_" + nFilas + "' name='FABRICANTE_" + nFilas + "' /></td>"
        + "<td><input type='text' class='form-control' id='MODELO_" + nFilas + "' name='MODELO_" + nFilas + "' /></td>"        
        + "<td><input type='text' class='form-control' id='NUMERO_PARTE_" + nFilas + "' name='NUMERO_PARTE_" + nFilas + "' /></td>"
        + "<td><input type='text' class='form-control' id='NUMERO_SERIE_" + nFilas + "' name='NUMERO_SERIE_" + nFilas + "' /></td>"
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

};

function cargarComboSubCodAta(id) {

    var Id_Codigo_Ata = $("#XID_CODIGO_ATA_" + id).val();

    if (Id_Codigo_Ata != 0) {
        $.ajax({
            datatype: 'json',
            url: '/NotificacionObligatoria/datoSubCodigoAta',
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
                    errorAddModelo("divErrorTabFalla", "ulListaErrorTabFalla", data.errores);
                } else {

                    var l_T_Mae_Sub_Codigo_Ata = data.l_T_Mae_Sub_Codigo_Ata;

                    var lModelo = [];
                    var multiselectCT = $("#XID_SUB_CODIGO_ATA_" + id).data("kendoComboBox");
                    multiselectCT.setDataSource(lModelo);
                    multiselectCT.value([]);

                    lModelo.push({
                        value: 0,
                        text: ""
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
            text: ""
        });

        var multiselect = $("#XID_SUB_CODIGO_ATA_" + id).data("kendoComboBox");
        multiselect.setDataSource(lModelo);
        multiselectCT.value([]);


    }

};

function eliminarfilaComponente(index) {

    $("#divErrorTabFalla").hide();

    var id = $("#XID_COMPONENTE_FALLA_NO_" + index).val();

    if (id == "") {

        $("#filaComponente_" + index).remove();
        actulizarItem("tblComponente");

    } else {

        bootbox.confirm("¿Desea eliminar la fila seleccionada?", function (res) {
            if (res) {


                $.ajax({
                    datatype: 'json',
                    contentType: "application/json",
                    url: '/NotificacionObligatoria/EliminarFilaCompFalla',
                    type: 'POST',
                    data: JSON.stringify({ objIndex: id }),
                    beforeSend: function () {
                        bloquoteObject();
                    },
                    success: function (data) {

                        if (!data.rpta) {
                            errorAddModelo("divErrorTabFalla", "ulListaErrorTabFalla", data.errores);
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

};

function actionRegComponenteCorrectiva() {

    $("#divErrorTabCorrectiva").hide();

    var l_T_Mae_Componente = $('#ID_COMPONENTE_PARTE_IDS_').data('kendoComboBox').dataSource.view();

    var objComponenteCorrectiva = [];

    $("#tblComponenteCorrectiva tr.recorrerfila").each(function (index, element) {

        var ident = $(this).attr("identificador");

        var dataComponenteCorrectiva = {
            XID_COMPO_CORRECTIVA_NO: $(element).find("#CORRECTIVA_XID_COMPO_CORRECTIVA_NO_" + ident).val(),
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
        combopos += "<option value='0'></option>";
        $.each(l_T_Mae_Componente, function (key, value) {

            if (item.XID_COMPONENTE_PARTE_IDS == value.value) {
                combopos += "<option value='" + value.value + "' selected='selected' >" + value.text + "</option>";
            } else {
                combopos += "<option value='" + value.value + "'>" + value.text + "</option>";
            }



        });
        combopos += '</select>';

        var dataComponenteCorrectiva = "<tr class='recorrerfila' id='filaComponenteCorrectiva_" + nFilas + "' identificador='" + nFilas + "' >"
        + "<td style='display:none;'><input type='text' class='form-control' id='CORRECTIVA_XID_COMPO_CORRECTIVA_NO_" + nFilas + "' name='CORRECTIVA_XID_COMPO_CORRECTIVA_NO_" + nFilas + "'  value='" + item.XID_COMPO_CORRECTIVA_NO + "' /></td>"
        + "<td style='text-align: center;'>" + nFilas + "</td>"
        + "<td><input type='text' class='form-control' id='CORRECTIVA_NOMBRE_" + nFilas + "' name='CORRECTIVA_NOMBRE_" + nFilas + "' value='" + item.NOMBRE + "' /></td>"
        + "<td><input type='text' class='form-control' id='CORRECTIVA_FABRICANTE_" + nFilas + "' name='CORRECTIVA_FABRICANTE_" + nFilas + "' value='" + item.FABRICANTE + "' /></td>"
        + "<td><input type='text' class='form-control' id='CORRECTIVA_MODELO_" + nFilas + "' name='CORRECTIVA_MODELO_" + nFilas + "' value='" + item.MODELO + "' /></td>"
        + "<td><input type='text' class='form-control' id='CORRECTIVA_NUMERO_PARTE_" + nFilas + "' name='CORRECTIVA_NUMERO_PARTE_" + nFilas + "' value='" + item.NUMERO_PARTE + "' /></td>"
        + "<td><input type='text' class='form-control' id='CORRECTIVA_NUMERO_SERIE_" + nFilas + "' name='CORRECTIVA_NUMERO_SERIE_" + nFilas + "' value='" + item.NUMERO_SERIE + "' /></td>"        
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
    combopos += "<option value='0'></option>";
    $.each(l_T_Mae_Componente, function (key, value) {

        combopos += "<option value='" + value.value + "'>" + value.text + "</option>";

    });
    combopos += '</select>';

    var dataComponenteCorrectiva = "<tr class='recorrerfila' id='filaComponenteCorrectiva_" + nFilas + "' identificador='" + nFilas + "' >"
        + "<td style='display:none;'><input type='text' class='form-control' id='CORRECTIVA_XID_COMPO_CORRECTIVA_NO_" + nFilas + "' name='CORRECTIVA_XID_COMPO_CORRECTIVA_NO_" + nFilas + "'  /></td>"
        + "<td style='text-align: center;'>" + nFilas + "</td>"
        + "<td><input type='text' class='form-control' id='CORRECTIVA_NOMBRE_" + nFilas + "' name='CORRECTIVA_NOMBRE_" + nFilas + "' /></td>"
        + "<td><input type='text' class='form-control' id='CORRECTIVA_FABRICANTE_" + nFilas + "' name='CORRECTIVA_FABRICANTE_" + nFilas + "' /></td>"
        + "<td><input type='text' class='form-control' id='CORRECTIVA_MODELO_" + nFilas + "' name='CORRECTIVA_MODELO_" + nFilas + "' /></td>"
        + "<td><input type='text' class='form-control' id='CORRECTIVA_NUMERO_PARTE_" + nFilas + "' name='CORRECTIVA_NUMERO_PARTE_" + nFilas + "' /></td>"
        + "<td><input type='text' class='form-control' id='CORRECTIVA_NUMERO_SERIE_" + nFilas + "' name='CORRECTIVA_NUMERO_SERIE_" + nFilas + "' /></td>"        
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


};

function eliminarfilaComponenteCorrectiva(index) {

    $("#divErrorTabPreventiva").hide();
    var id = $("#CORRECTIVA_XID_COMPO_CORRECTIVA_NO_" + index).val();

    if (id == "") {

        $("#filaComponenteCorrectiva_" + index).remove();
        actulizarItem("tblComponenteCorrectiva");

    } else {

        bootbox.confirm("¿Desea eliminar la fila seleccionada?", function (res) {
            if (res) {


                $.ajax({
                    datatype: 'json',
                    contentType: "application/json",
                    url: '/NotificacionObligatoria/EliminarFilaCompCorrec',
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
};


function validaDatosSuceso() {
    
    $(".valError").removeClass("valError");
    var objData = [];

    var flg = true;

    if ($("#ID_TITULO_SUCESO_NO").data("kendoComboBox").value() == null || $("#ID_TITULO_SUCESO_NO").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="ID_TITULO_SUCESO_NO_listbox"]').parents("span").addClass("valError");
        objData.push({ "ID_TITULO_SUCESO_NO": [{ ErrorMessage: "Debe seleccionar el titulo del suceso" }] })
        $("#ID_TITULO_SUCESO_NO").data("kendoComboBox").focus();
    }
    /*
    if ($("#XID_HABILITACION").data("kendoComboBox").value() == null || $("#XID_HABILITACION").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="XID_HABILITACION_listbox"]').parents("span").addClass("valError");
        objData.push({ "XID_HABILITACION": [{ ErrorMessage: "Debe seleccionar la rap" }] })
        $("#XID_HABILITACION").data("kendoComboBox").focus();
    }
    */
    if ($("#FECHA_SUCESO").data("kendoDatePicker").value() == null) {
        flg = false;
        $("#FECHA_SUCESO").parents("span").addClass("valError");
        objData.push({ "FECHA_SUCESO": [{ ErrorMessage: "Debe ingresar una fecha de suceso valida" }] })
        $("#FECHA_SUCESO").focus();
    }

    if ($("#HOUR").val() == null || $("#HOUR").val() == "") {
        flg = false;
        $("#HOUR").parents("span").addClass("valError");
        objData.push({ "HOUR": [{ ErrorMessage: "Debe ingresar la hora de suceso" }] })
        $("#HOUR").focus();
    }

    if ($("#MINUTES").val() == null || $("#MINUTES").val() == "") {
        flg = false;
        $("#MINUTES").parents("span").addClass("valError");
        objData.push({ "MINUTES": [{ ErrorMessage: "Debe ingresar los minutos de la hora de suceso" }] })
        $("#MINUTES").focus();
    }
    /*
    if ($("#ID_AERODROMO").data("kendoComboBox").value() == null || $("#ID_AERODROMO").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="ID_AERODROMO_listbox"]').parents("span").addClass("valError");
        objData.push({ "ID_AERODROMO": [{ ErrorMessage: "Debe seleccionar el lugar" }] })
        $("#ID_AERODROMO").data("kendoComboBox").focus();
    }
    */
    if (flg) {
        $("#divErrorDatosSuceso").hide();
    }
    else {
        $("#divErrorDatosSuceso").html('<strong>No se puede grabar</strong><ul id="ulListaErrorDatosSuceso"></ul>');
        errorAddJS("divErrorDatosSuceso", "ulListaErrorDatosSuceso", objData)
    }

    return flg;
};

function validaDatosOtroSuceso() {
    
    $(".valError").removeClass("valError");
    var objData = [];

    var otro_titulo = $("#idOtroTitulo").val();

    var flg = true;

    if ($("#ID_TITULO_SUCESO_NO").data("kendoComboBox").value() == otro_titulo) {

        if ($("#DESC_TITULO").val() == null || $("#DESC_TITULO").val() == "") {
            flg = false;
            $("#DESC_TITULO").parents("span").addClass("valError");
            objData.push({ "DESC_TITULO": [{ ErrorMessage: "Debe ingresar una descripción" }] })
            $("#DESC_TITULO").focus();
        }

    }

    if (flg) {
        $("#divErrorDatosSuceso").hide();
    }
    else {
        $("#divErrorDatosSuceso").html('<strong>No se puede grabar</strong><ul id="ulListaErrorDatosSuceso"></ul>');
        errorAddJS("divErrorDatosSuceso", "ulListaErrorDatosSuceso", objData)
    }

    return flg;
}

function validaDatosMatricula() {
    $(".valError").removeClass("valError");
    var objData = [];

    var flg = true;

    var chkMatricula = $("#FLG_MATRICULA_DGAC").is(':checked');

    if (chkMatricula) {
        if ($("#XID_AERONAVE_PA").data("kendoComboBox").value() == null || $("#XID_AERONAVE_PA").data("kendoComboBox").value() == "") {
            flg = false;
            $('[aria-owns="XID_AERONAVE_PA_listbox"]').parents("span").addClass("valError");
            objData.push({ "XID_AERONAVE_PA": [{ ErrorMessage: "Debe seleccionar la matricula" }] })
            $("#XID_AERONAVE_PA").data("kendoComboBox").focus();
        }
    } else {
        if ($("#MATRICULA").val() == null || $("#MATRICULA").val() == "") {
            flg = false;
            $("#MATRICULA").parents("span").addClass("valError");
            objData.push({ "MATRICULA": [{ ErrorMessage: "Debe ingresar la matricula" }] })
            $("#MATRICULA").focus();
        }
    }



    if (flg) {
        $("#divErrorMatricula").hide();
    }
    else {
        $("#divErrorMatricula").html('<strong>No se puede grabar</strong><ul id="ulListaErrorMatricula"></ul>');
        errorAddJS("divErrorMatricula", "ulListaErrorMatricula", objData)
    }

    return flg;
};

function validaDatosBasico() {
    $(".valError").removeClass("valError");
    var objData = [];

    var flg = true;
    /*
    if ($("#XID_FABRICANTE_PA").data("kendoComboBox").value() == null || $("#XID_FABRICANTE_PA").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="XID_FABRICANTE_PA_listbox"]').parents("span").addClass("valError");
        objData.push({ "XID_FABRICANTE_PA": [{ ErrorMessage: "Debe seleccionar el fabricante de la aeronave" }] })
        $("#XID_FABRICANTE_PA").data("kendoComboBox").focus();
    }
    if ($("#XID_MODELO_PA").data("kendoComboBox").value() == null || $("#XID_MODELO_PA").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="XID_MODELO_PA_listbox"]').parents("span").addClass("valError");
        objData.push({ "XID_MODELO_PA": [{ ErrorMessage: "Debe seleccionar el modelo de la aeronave" }] })
        $("#XID_MODELO_PA").data("kendoComboBox").focus();
    }*/
    if ($("#ID_AERODROMO_ORIGEN").data("kendoComboBox").value() == null || $("#ID_AERODROMO_ORIGEN").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="ID_AERODROMO_ORIGEN_listbox"]').parents("span").addClass("valError");
        objData.push({ "ID_AERODROMO_ORIGEN": [{ ErrorMessage: "Debe seleccionar el origen" }] })
        $("#ID_AERODROMO_ORIGEN").data("kendoComboBox").focus();
    }
    if ($("#ID_AERODROMO_DESTINO").data("kendoComboBox").value() == null || $("#ID_AERODROMO_DESTINO").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="ID_AERODROMO_DESTINO_listbox"]').parents("span").addClass("valError");
        objData.push({ "ID_AERODROMO_DESTINO": [{ ErrorMessage: "Debe seleccionar el destino" }] })
        $("#ID_AERODROMO_DESTINO").data("kendoComboBox").focus();
    }
    if ($("#XID_FASE_VUELO").data("kendoComboBox").value() == null || $("#XID_FASE_VUELO").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="XID_FASE_VUELO_listbox"]').parents("span").addClass("valError");
        objData.push({ "XID_FASE_VUELO": [{ ErrorMessage: "Debe seleccionar la fase de vuelo" }] })
        $("#XID_FASE_VUELO").data("kendoComboBox").focus();
    }
    //if ($("#ID_PROCEDIMIENTO").data("kendoComboBox").value() == null || $("#ID_PROCEDIMIENTO").data("kendoComboBox").value() == "") {
    //    flg = false;
    //    $('[aria-owns="ID_PROCEDIMIENTO_listbox"]').parents("span").addClass("valError");
    //    objData.push({ "ID_PROCEDIMIENTO": [{ ErrorMessage: "Debe seleccionar el procedimiento de emergencia" }] })
    //    $("#ID_PROCEDIMIENTO").data("kendoComboBox").focus();
    //}


    if (flg) {
        $("#divErrorDatosBasico").hide();
    }
    else {
        $("#divErrorDatosBasico").html('<strong>No se puede grabar</strong><ul id="ulListaErrorDatosBasico"></ul>');
        errorAddJS("divErrorDatosBasico", "ulListaErrorDatosBasico", objData)
    }

    return flg;
};

function validaMotor() {
    $(".valError").removeClass("valError");
    var objDataMotor = [];

    var flg = true;

    $("#tblMotor tr.recorrerfila").each(function (index, element) {

        var ident = $(this).attr("identificador");

        var Item = $(element).find("td").eq(1).html();
        console.log(Item);

        if ($(element).find("#ID_POSICION_MOTOR_" + ident).val() == "0" || $(element).find("#ID_POSICION_MOTOR_" + ident).val() == "") {
            flg = false;
            $('[aria-owns="ID_POSICION_MOTOR_' + ident + '_listbox"]').parents("span").addClass("valError");
            objDataMotor.push({ "ID_POSICION_MOTOR_": [{ ErrorMessage: "En el Item " + Item + ": Debe seleccionar la Posición del Motor" }] })
            $("#ID_POSICION_MOTOR_" + ident).data("kendoComboBox").focus();
        }
        if ($(element).find("#NUMERO_SERIE_MOTOR_" + ident).val() == "") {
            flg = false;
            objDataMotor.push({ "NUMERO_SERIE_MOTOR_": [{ ErrorMessage: "En el Item " + Item + ": Debe ingresar el Número de Serie del Motor" }] })
            errorObject("NUMERO_SERIE_MOTOR_" + ident);
            $("#NUMERO_SERIE_MOTOR_" + ident).focus();
        }
        if ($(element).find("#XID_FABRICANTE_MOTOR_" + ident).val() == "0" || $(element).find("#XID_FABRICANTE_MOTOR_" + ident).val() == "") {
            flg = false;
            $('[aria-owns="XID_FABRICANTE_MOTOR_' + ident + '_listbox"]').parents("span").addClass("valError");
            objDataMotor.push({ "XID_FABRICANTE_MOTOR_": [{ ErrorMessage: "En el Item " + Item + ": Debe seleccionar el Fabricante del Motor" }] })
            $("#XID_FABRICANTE_MOTOR_" + ident).data("kendoComboBox").focus();
        }
        if ($(element).find("#XID_MODELO_MOTOR_" + ident).val() == "0" || $(element).find("#XID_MODELO_MOTOR_" + ident).val() == "") {
            flg = false;
            $('[aria-owns="XID_MODELO_MOTOR_' + ident + '_listbox"]').parents("span").addClass("valError");
            objDataMotor.push({ "XID_MODELO_MOTOR_": [{ ErrorMessage: "En el Item " + Item + ": Debe seleccionar el Modelo del Motor" }] })
            $("#XID_MODELO_MOTOR_" + ident).data("kendoComboBox").focus();
        }
        /*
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
        */
    });

    if (flg) {
        $("#divErrorTabMotor").hide();
    }
    else {
        $("#divErrorTabMotor").html('<strong>No se puede grabar</strong><ul id="ulListaErrorTabMotor"></ul>');
        errorAddJS("divErrorTabMotor", "ulListaErrorTabMotor", objDataMotor)
    }

    return flg;
};

function validaHelice() {
    $(".valError").removeClass("valError");
    var objDataHelice = [];

    var flg = true;

    $("#tblHelice tr.recorrerfila").each(function (index, element) {

        var ident = $(this).attr("identificador");

        var Item = $(element).find("td").eq(1).html();
        console.log(Item);

        if ($(element).find("#ID_POSICION_HELICE_" + ident).val() == "0" || $(element).find("#ID_POSICION_HELICE_" + ident).val() == "") {
            flg = false;
            $('[aria-owns="ID_POSICION_HELICE_' + ident + '_listbox"]').parents("span").addClass("valError");
            objDataHelice.push({ "ID_POSICION_HELICE_": [{ ErrorMessage: "En el Item " + Item + ": Debe seleccionar la Posición del Hélice" }] })
            $("#ID_POSICION_HELICE_" + ident).data("kendoComboBox").focus();
        }
        if ($(element).find("#NUMERO_SERIE_HELICE_" + ident).val() == "") {
            flg = false;
            objDataHelice.push({ "NUMERO_SERIE_HELICE_": [{ ErrorMessage: "En el Item " + Item + ": Debe ingresar el Número de Serie del Hélice" }] })
            errorObject("NUMERO_SERIE_HELICE_" + ident);
            $("#NUMERO_SERIE_HELICE_" + ident).focus();
        }
        if ($(element).find("#XID_FABRICANTE_HELICE_" + ident).val() == "0" || $(element).find("#XID_FABRICANTE_HELICE_" + ident).val() == "") {
            flg = false;
            $('[aria-owns="XID_FABRICANTE_HELICE_' + ident + '_listbox"]').parents("span").addClass("valError");
            objDataHelice.push({ "XID_FABRICANTE_HELICE_": [{ ErrorMessage: "En el Item " + Item + ": Debe seleccionar el Fabricante del Hélice" }] })
            $("#XID_FABRICANTE_HELICE_" + ident).data("kendoComboBox").focus();
        }
        if ($(element).find("#XID_MODELO_HELICE_" + ident).val() == "0" || $(element).find("#XID_MODELO_HELICE_" + ident).val() == "") {
            flg = false;
            $('[aria-owns="XID_MODELO_HELICE_' + ident + '_listbox"]').parents("span").addClass("valError");
            objDataHelice.push({ "XID_MODELO_HELICE_": [{ ErrorMessage: "En el Item " + Item + ": Debe seleccionar el Modelo del Hélice" }] })
            $("#XID_MODELO_HELICE_" + ident).data("kendoComboBox").focus();
        }
        /*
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
        */

    });

    if (flg) {
        $("#divErrorTabHelice").hide();
    }
    else {
        $("#divErrorTabHelice").html('<strong>No se puede grabar</strong><ul id="ulListaErrorTabHelice"></ul>');
        errorAddJS("divErrorTabHelice", "ulListaErrorTabHelice", objDataHelice)
    }

    return flg;
};

function validaHelicoptero() {
    $(".valError").removeClass("valError");
    var objDataHelicoptero = [];

    var flg = true;

    $("#tblHelicoptero tr.recorrerfila").each(function (index, element) {

        var ident = $(this).attr("identificador");

        var Item = $(element).find("td").eq(1).html();
        console.log(Item);

        if ($(element).find("#ID_POSICION_HELICOPTERO_" + ident).val() == "0" || $(element).find("#ID_POSICION_HELICOPTERO_" + ident).val() == "") {
            flg = false;
            $('[aria-owns="ID_POSICION_HELICOPTERO_' + ident + '_listbox"]').parents("span").addClass("valError");
            objDataHelicoptero.push({ "ID_POSICION_HELICOPTERO_": [{ ErrorMessage: "En el Item " + Item + ": Debe seleccionar la Posición del Helicóptero" }] })
            $("#ID_POSICION_HELICOPTERO_" + ident).data("kendoComboBox").focus();
        }
        if ($(element).find("#NUMERO_SERIE_HELICOPTERO_" + ident).val() == "") {
            flg = false;
            objDataHelicoptero.push({ "NUMERO_SERIE_HELICOPTERO_": [{ ErrorMessage: "En el Item " + Item + ": Debe ingresar el Número de Serie del Helicóptero" }] })
            errorObject("NUMERO_SERIE_HELICOPTERO_" + ident);
            $("#NUMERO_SERIE_HELICOPTERO_" + ident).focus();
        }
        if ($(element).find("#XID_FABRICANTE_HELICOPTERO_" + ident).val() == "0" || $(element).find("#XID_FABRICANTE_HELICOPTERO_" + ident).val() == "") {
            flg = false;
            $('[aria-owns="XID_FABRICANTE_HELICOPTERO_' + ident + '_listbox"]').parents("span").addClass("valError");
            objDataHelicoptero.push({ "XID_FABRICANTE_HELICOPTERO_": [{ ErrorMessage: "En el Item " + Item + ": Debe seleccionar el Fabricante del Helicóptero" }] })
            $("#XID_FABRICANTE_HELICOPTERO_" + ident).data("kendoComboBox").focus();
        }
        if ($(element).find("#XID_MODELO_HELICOPTERO_" + ident).val() == "0" || $(element).find("#XID_MODELO_HELICE_" + ident).val() == "") {
            flg = false;
            $('[aria-owns="XID_MODELO_HELICOPTERO_' + ident + '_listbox"]').parents("span").addClass("valError");
            objDataHelicoptero.push({ "XID_MODELO_HELICOPTERO_": [{ ErrorMessage: "En el Item " + Item + ": Debe seleccionar el Modelo del Helicóptero" }] })
            $("#XID_MODELO_HELICOPTERO_" + ident).data("kendoComboBox").focus();
        }
        /*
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
        */
    });

    if (flg) {
        $("#divErrorTabHelicoptero").hide();
    }
    else {
        $("#divErrorTabHelicoptero").html('<strong>No se puede grabar</strong><ul id="ulListaErrorTabHelicoptero"></ul>');
        errorAddJS("divErrorTabHelicoptero", "ulListaErrorTabHelicoptero", objDataHelicoptero)
    }

    return flg;
};

function validaRotorPrincipal() {
    $(".valError").removeClass("valError");
    var objDataHelicoptero = [];

    var flg = true;

    $("#tblRotorPrincipal tr.recorrerfila").each(function (index, element) {

        var ident = $(this).attr("identificador");

        var Item = $(element).find("td").eq(1).html();
        console.log(Item);

        if ($(element).find("#NUMERO_SERIE_RP_" + ident).val() == "") {
            flg = false;
            objDataHelicoptero.push({ "NUMERO_SERIE_RP_": [{ ErrorMessage: "En el Item " + Item + ": Debe ingresar el Número de Serie del Rotor Principal" }] })
            errorObject("NUMERO_SERIE_RP_" + ident);
            $("#NUMERO_SERIE_RP_" + ident).focus();
        }
    });

    if (flg) {
        $("#divErrorTabRotoPrincipal").hide();
    }
    else {
        $("#divErrorTabRotoPrincipal").html('<strong>No se puede grabar</strong><ul id="ulListaErrorTabRotoPrincipal"></ul>');
        errorAddJS("divErrorTabRotoPrincipal", "ulListaErrorTabRotoPrincipal", objDataHelicoptero)
    }

    return flg;
};

function validaRotorCola() {
    $(".valError").removeClass("valError");
    var objDataHelicoptero = [];

    var flg = true;

    $("#tblRotorCola tr.recorrerfila").each(function (index, element) {

        var ident = $(this).attr("identificador");

        var Item = $(element).find("td").eq(1).html();
        console.log(Item);

        if ($(element).find("#NUMERO_SERIE_RC_" + ident).val() == "") {
            flg = false;
            objDataHelicoptero.push({ "NUMERO_SERIE_RC_": [{ ErrorMessage: "En el Item " + Item + ": Debe ingresar el Número de Serie del Rotor Cola" }] })
            errorObject("NUMERO_SERIE_RC_" + ident);
            $("#NUMERO_SERIE_RC_" + ident).focus();
        }
    });

    if (flg) {
        $("#divErrorTabRotoCola").hide();
    }
    else {
        $("#divErrorTabRotoCola").html('<strong>No se puede grabar</strong><ul id="ulListaErrorTabRotoCola"></ul>');
        errorAddJS("divErrorTabRotoCola", "ulListaErrorTabRotoCola", objDataHelicoptero)
    }

    return flg;
};

function validaFalla() {
    $(".valError").removeClass("valError");
    var objData = [];

    var flg = true;

    $("#tblComponente tr.recorrerfila").each(function (index, element) {

        var ident = $(this).attr("identificador");

        var Item = $(element).find("td").eq(1).html();


        if ($(element).find("#NUMERO_SERIE_" + ident).val() == "") {
            flg = false;
            objData.push({ "NUMERO_SERIE_": [{ ErrorMessage: "En el Item " + Item + ": Debe ingresar el Número de serie" }] })
            errorObject("NUMERO_SERIE_" + ident);
            $("#NUMERO_SERIE_" + ident).focus();
        }


    });

    if (flg) {
        $("#divErrorTabFalla").hide();
    }
    else {
        $("#divErrorTabFalla").html('<strong>No se puede grabar</strong><ul id="ulListaErrorTabFalla"></ul>');
        errorAddJS("divErrorTabFalla", "ulListaErrorTabFalla", objData)
    }

    return flg;
};

function validaSistemaComponente() {
    $(".valError").removeClass("valError");
    var objData = [];

    var flg = true;

    var cant = 0;
    $("#tblComponente tr.recorrerfila").each(function (index, element) {

        cant = cant + 1;
    });
    console.log(cant);
    if (cant > 0) {
        if ($("#XID_CODIGO_ATA").data("kendoComboBox").value() == null || $("#XID_CODIGO_ATA").data("kendoComboBox").value() == "") {
            flg = false;
            $('[aria-owns="XID_CODIGO_ATA_listbox"]').parents("span").addClass("valError");
            objData.push({ "XID_CODIGO_ATA": [{ ErrorMessage: "Usted ha agregado un componente / parte, debe seleccionar el codigo ATA" }] })
            $("#XID_CODIGO_ATA").data("kendoComboBox").focus();
        }
        if ($("#SISTEMA").val() == null || $("#SISTEMA").val() == "") {
            flg = false;
            $("#SISTEMA").parents("span").addClass("valError");
            objData.push({ "SISTEMA": [{ ErrorMessage: "Usted ha agregado un componente / parte, debe ingresar una descripción" }] })
            $("#SISTEMA").focus();
        }
    }


    if (flg) {
        $("#divErrorNaturaleza").hide();
    }
    else {
        $("#divErrorNaturaleza").html('<strong>No se puede grabar</strong><ul id="ulListaErrorNaturaleza"></ul>');
        errorAddJS("divErrorNaturaleza", "ulListaErrorNaturaleza", objData)
    }

    return flg;
};

function validaDatosObs() {
    $(".valError").removeClass("valError");
    var objData = [];

    var flg = true;

    if ($("#OBS_SUCESO").val() == null || $("#OBS_SUCESO").val() == "") {
        flg = false;
        $("#OBS_SUCESO").parents("span").addClass("valError");
        objData.push({ "OBS_SUCESO": [{ ErrorMessage: "Debe ingresar una observación" }] })
        $("#OBS_SUCESO").focus();
    }

    if (flg) {
        $("#divErrorDatosObs").hide();
    }
    else {
        $("#divErrorDatosObs").html('<strong>No se puede grabar</strong><ul id="ulListaErrorDatosObs"></ul>');
        errorAddJS("divErrorDatosObs", "ulListaErrorDatosObs", objData)
    }

    return flg;
};

function validaDatosFalla() {
    $(".valError").removeClass("valError");
    var objData = [];

    var flg = true;
    /*
    if ($("#XID_CAUSA_FALLO_IDS").data("kendoComboBox").value() == null || $("#XID_CAUSA_FALLO_IDS").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="XID_CAUSA_FALLO_IDS_listbox"]').parents("span").addClass("valError");
        objData.push({ "XID_CAUSA_FALLO_IDS": [{ ErrorMessage: "Debe seleccionar la causa del fallo" }] })
        $("#XID_CAUSA_FALLO_IDS").data("kendoComboBox").focus();
    }
    */
    if (flg) {
        $("#divErrorDatosFalla").hide();
    }
    else {
        $("#divErrorDatosFalla").html('<strong>No se puede grabar</strong><ul id="ulListaErrorDatosFalla"></ul>');
        errorAddJS("divErrorMatricula", "ulListaErrorDatosFalla", objData)
    }

    return flg;
};

function validaDatosCorrectiva() {
    $(".valError").removeClass("valError");
    var objData = [];

    var flg = true;
    /*
    if ($("#ID_CARGO_IDS_CORREC").data("kendoComboBox").value() == null || $("#ID_CARGO_IDS_CORREC").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="ID_CARGO_IDS_CORREC_listbox"]').parents("span").addClass("valError");
        objData.push({ "ID_CARGO_IDS_CORREC": [{ ErrorMessage: "Debe seleccionar la persona que realizo la Acción Correctiva" }] })
        $("#ID_CARGO_IDS_CORREC").data("kendoComboBox").focus();
    }
    else {
        if ($("#ID_CARGO_IDS_CORREC").data("kendoComboBox").value() == $("#FLG_CARGO").val()) {
            if ($("#ID_PERSONA_JURIDICA_CORREC").data("kendoComboBox").value() == null || $("#ID_PERSONA_JURIDICA_CORREC").data("kendoComboBox").value() == "") {
                flg = false;
                $('[aria-owns="ID_PERSONA_JURIDICA_CORREC_listbox"]').parents("span").addClass("valError");
                objData.push({ "ID_PERSONA_JURIDICA_CORREC": [{ ErrorMessage: "Debe seleccionar la Razón Social" }] })
                $("#ID_PERSONA_JURIDICA_CORREC").data("kendoComboBox").focus();
            }
        }
        else {
            if ($("#NOMBRE_CORREC").val().trim() == "") {
                flg = false;
                objData.push({ "NOMBRE_CORREC": [{ ErrorMessage: "Debe ingresar el nombre" }] })
                $("#NOMBRE_CORREC").focus();
            }
        }
    }
    */
    if ($("#OBS_CORRECTIVA").val() == null || $("#OBS_CORRECTIVA").val() == "") {
        flg = false;
        $("#OBS_CORRECTIVA").parents("span").addClass("valError");
        objData.push({ "OBS_CORRECTIVA": [{ ErrorMessage: "Debe ingresar la observación correctiva" }] })
        $("#OBS_CORRECTIVA").focus();
    }
    /*
    if ($("#XID_SITUACION_IDS").data("kendoComboBox").value() == null || $("#XID_SITUACION_IDS").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="XID_SITUACION_IDS_listbox"]').parents("span").addClass("valError");
        objData.push({ "XID_SITUACION_IDS": [{ ErrorMessage: "Debe seleccionar el Cambio / Instalacion Componente" }] })
        $("#XID_SITUACION_IDS").data("kendoComboBox").focus();
    }
    */
    $("#tblComponenteCorrectiva tr.recorrerfila").each(function (index, element) {

        var ident = $(this).attr("identificador");

        var Item = $(element).find("td").eq(1).html();
        console.log(Item);

        if ($(element).find("#CORRECTIVA_NOMBRE_" + ident).val() == "") {
            flg = false;
            objData.push({ "CORRECTIVA_NOMBRE_": [{ ErrorMessage: "En el Item " + Item + ": Debe ingresar el Nombre" }] })
            errorObject("CORRECTIVA_NOMBRE_" + ident);
            $("#CORRECTIVA_NOMBRE_" + ident).focus();
        }
        if ($(element).find("#CORRECTIVA_FABRICANTE_" + ident).val() == "") {
            flg = false;
            objData.push({ "CORRECTIVA_FABRICANTE_": [{ ErrorMessage: "En el Item " + Item + ": Debe ingresar el Fabricante" }] })
            errorObject("CORRECTIVA_FABRICANTE_" + ident);
            $("#CORRECTIVA_FABRICANTE_" + ident).focus();
        }
        if ($(element).find("#CORRECTIVA_MODELO_" + ident).val() == "") {
            flg = false;
            objData.push({ "CORRECTIVA_MODELO_": [{ ErrorMessage: "En el Item " + Item + ": Debe ingresar el Modelo" }] })
            errorObject("CORRECTIVA_MODELO_" + ident);
            $("#CORRECTIVA_MODELO_" + ident).focus();
        }
        if ($(element).find("#CORRECTIVA_NUMERO_SERIE_" + ident).val() == "") {
            flg = false;
            objData.push({ "CORRECTIVA_NUMERO_SERIE_": [{ ErrorMessage: "En el Item " + Item + ": Debe ingresar el Número de Serie" }] })
            errorObject("CORRECTIVA_NUMERO_SERIE_" + ident);
            $("#CORRECTIVA_NUMERO_SERIE_" + ident).focus();
        }
        if ($(element).find("#CORRECTIVA_NUMERO_PARTE_" + ident).val() == "") {
            flg = false;
            objData.push({ "CORRECTIVA_NUMERO_PARTE_": [{ ErrorMessage: "En el Item " + Item + ": Debe ingresar el Número de Parte" }] })
            errorObject("CORRECTIVA_NUMERO_PARTE_" + ident);
            $("#CORRECTIVA_NUMERO_PARTE_" + ident).focus();
        }
        /*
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
        */
        if ($(element).find("#CORRECTIVA_XID_COMPONENTE_PARTE_IDS_" + ident).val() == "0" || $(element).find("#CORRECTIVA_XID_COMPONENTE_PARTE_IDS_" + ident).val() == "") {
            flg = false;
            $('[aria-owns="CORRECTIVA_XID_COMPONENTE_PARTE_IDS_' + ident + '_listbox"]').parents("span").addClass("valError");
            objData.push({ "CORRECTIVA_XID_COMPONENTE_PARTE_IDS_": [{ ErrorMessage: "En el Item " + Item + ": Debe seleccionar el Estado" }] })
            $("#CORRECTIVA_XID_COMPONENTE_PARTE_IDS_" + ident).data("kendoComboBox").focus();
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
};

function validaDatosPreventiva() {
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
            $("#XID_SITUACION_IDS_" + ident).focus();
        }


    });
    /*
    if ($("#ID_CARGO_IDS_PREVEN").data("kendoComboBox").value() == null || $("#ID_CARGO_IDS_PREVEN").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="ID_CARGO_IDS_PREVEN_listbox"]').parents("span").addClass("valError");
        objData.push({ "ID_CARGO_IDS_PREVEN": [{ ErrorMessage: "Debe seleccionar la persona que realizo la Acción Preventiva" }] })
        $("#ID_CARGO_IDS_PREVEN").data("kendoComboBox").focus();
    }
    else {
        if ($("#ID_CARGO_IDS_PREVEN").data("kendoComboBox").value() == $("#FLG_CARGO").val()) {
            if ($("#ID_PERSONA_JURIDICA_PREVEN").data("kendoComboBox").value() == null || $("#ID_PERSONA_JURIDICA_PREVEN").data("kendoComboBox").value() == "") {
                flg = false;
                $('[aria-owns="ID_PERSONA_JURIDICA_PREVEN_listbox"]').parents("span").addClass("valError");
                objData.push({ "ID_PERSONA_JURIDICA_PREVEN": [{ ErrorMessage: "Debe seleccionar la Razón Social" }] })
                $("#ID_PERSONA_JURIDICA_PREVEN").data("kendoComboBox").focus();
            }
        }
        else {
            if ($("#NOMBRE_PREVEN").val().trim() == "") {
                flg = false;
                objData.push({ "NOMBRE_PREVEN": [{ ErrorMessage: "Debe ingresar el nombre" }] })
                $("#NOMBRE_PREVEN").focus();
            }
        }
    }
    */
    if ($("#OBS_PREVENTIVA").val() == null || $("#OBS_PREVENTIVA").val() == "") {
        flg = false;
        $("#OBS_PREVENTIVA").parents("span").addClass("valError");
        objData.push({ "OBS_PREVENTIVA": [{ ErrorMessage: "Debe ingresar la observación preventiva" }] })
        $("#OBS_PREVENTIVA").focus();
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
};

function validaArchivo() {
    $(".valError").removeClass("valError");
    var objData = [];

    var flg = true;

    var totalArchivo = document.getElementById("file_archivo").files.length;
    console.log(totalArchivo);

    if (totalArchivo > 5) {

        flg = false;
        objData.push({ "file_archivo": [{ ErrorMessage: "El máximo número de archivos a adjuntar es 5 archivos" }] })

    }
    if (flg) {
        $("#divErrorArchivo").hide();
    }
    else {
        $("#divErrorArchivo").html('<strong>No se puede grabar</strong><ul id="ulListaErrorArchivo"></ul>');
        errorAddJS("divErrorArchivo", "ulListaErrorArchivo", objData)
    }

    return flg;
};

function activarCheck(elemento, nombreText) {

    var chk = $(elemento).prop('checked');
    var array_check = elemento.value.split('|');

    if (array_check[1] == 99999) {
        if (chk) {
            $("#" + nombreText).val('');
            $("#" + nombreText).removeClass("hidden");
        }
        else {
            $("#" + nombreText).val('');
            $("#" + nombreText).addClass("hidden");
        }
    }

}

function descargarArchivo(idx) {
    console.log(idx);
    var strRuta = "/NotificacionObligatoria/DownloadArchivo?"
    strRuta += "Index=" + idx;
    window.open(strRuta);
}

function KeepAlive() {
    http_request = new XMLHttpRequest();
    http_request.open('GET', keepAliveUrl);
    http_request.send(null);
    //console.log(keepAliveUrl);
    //console.log(':)');
};
setInterval(KeepAlive, 200000);