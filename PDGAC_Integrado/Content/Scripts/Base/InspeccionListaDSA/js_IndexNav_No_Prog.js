var internetAlertShown = false;
$(document).ready(function () {
    getLocation();
    var inspecion_lista = $("#XID_INSPECCION_LISTA_DSA").val();

    $("#NUMERO_OFICIO").val('0');
    $("#signature").jSignature({ width: 250, height: 200, color: "#000000", lineWidth: 3, "background-color": "#BDBDBD" });
    $("#signatureInsp").jSignature({ width: 250, height: 200, color: "#000000", lineWidth: 3, "background-color": "#BDBDBD" });

    $("#btnOffDiscrepancia").hide();
    //$("#btnVerDiscrepancia").hide();
    $("#btnOnDiscrepancia").show();

    if (inspecion_lista == "") {
        $(".btnadjuntararchivo").toggleDisable();
    }

    $('[data-toggle="tooltip"]').tooltip();

    $('.fileevidencia').fileinput({
        language: 'es',
        //showUpload: true,
        maxFileSize: 5242880,
        maxFileCount: 3,
        showPreview: false,
        browseLabel: '',
        removeLabel: '',
        //layoutTemplates: { actions: '<div class="file-actions">\n' + ' <div class="file-footer-buttons">\n' + '{delete}' + ' </div>\n' + ' {drag}\n' + ' <div class="clearfix"></div>\n' + '</div>', actionDelete: '<button type="button" class="kv-file-remove btn btn-xs btn-default" title="Eliminar archivo"><i class="glyphicon glyphicon-trash text-danger"></i></button>\n' },
        //uploadUrl: "/InspeccionListaDSA/FileDiscrepancia",
        allowedFileExtensions: ['jpg', 'jpeg', 'gif', 'png', 'docx', 'xlsx', 'pptx', 'pdf']
    });

    //agregado para nav
    $("#DivConlusion").show();
    $("#DivParrafo1").show();

    var oficio_generado = $("#FLG_OFICIO_GENERADO").val();
    //var btn_oficio_generado = $("#BTN_OFICIO_GENERADO").val();

    $("#NUMERO_OFICIO").autoNumeric('init', { vMin: 0, vMax: 9999999999999999999999999, aSep: '' });
    $("#NUMERO_OI").autoNumeric('init', { vMin: 0, vMax: 9999999999999999999999999, aSep: '' });
    $("#NRO_PERSONAL").autoNumeric('init', { vMin: 0, vMax: 9999999999999999999999999, aSep: '' });

    if (oficio_generado == 1) {
        $("#btnLevExtension").show();
    } else {
        $("#btnLevExtension").hide();
    }

    if ($('input[id=o_T_GEND_FIRMA_INSPECCIONADO_FLG_FIRMO_INSPECCION]:checked').val() == "true") {
        $(".divDatosInspeccion").addClass("col-lg-6").removeClass("col-lg-12");
        $(".divFirmaInspeccion").removeClass("hidden");
    }
    /*
    if (btn_oficio_generado == 1) {
        $("#btnGenOficio").show();
    }
    else
    {
        $("#btnGenOficio").hide();
    }*/

    var tipo_lugar = $("#ID_TIPO_LUGAR").val();
    //console.log(tipo_lugar);

    if (tipo_lugar == 883) {
        //aerodromo
        $("#optAerodromoOrdenInspeccion").show();
        $("#optHelipuertoOrdenInspeccion").hide();
        $("#optPaisCiudad").hide();
        $("#optUbigeoNacionalOrdenInspeccion").hide();
        $("#optUbigeoNacionalOrdenInspeccion2").hide();
    }
    else if (tipo_lugar == 902) {
        //ubigeo
        $("#optAerodromoOrdenInspeccion").hide();
        $("#optHelipuertoOrdenInspeccion").hide();
        $("#optPaisCiudad").hide();
        $("#optUbigeoNacionalOrdenInspeccion").show();
        $("#optUbigeoNacionalOrdenInspeccion2").show();
    }
    else if (tipo_lugar == 901) {
        //helipuerto
        $("#optAerodromoOrdenInspeccion").hide();
        $("#optHelipuertoOrdenInspeccion").show();
        $("#optPaisCiudad").hide();
        $("#optUbigeoNacionalOrdenInspeccion").hide();
        $("#optUbigeoNacionalOrdenInspeccion2").hide();
    }
    else if (tipo_lugar == 941) {
        //lugar extranjero
        $("#optAerodromoOrdenInspeccion").hide();
        $("#optHelipuertoOrdenInspeccion").hide();
        $("#optPaisCiudad").show();
        $("#optUbigeoNacionalOrdenInspeccion").hide();
        $("#optUbigeoNacionalOrdenInspeccion2").hide();
    }


    var aaaa = $("#o_T_GEND_ACTIVIDAD_DS_DESC_ANO").val();
    var mm = $("#o_T_GEND_ACTIVIDAD_DS_ID_MES").val();
    var AnioMes = aaaa + '' + (mm < 10 ? '0' : '') + mm;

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
                    if (validMatricula()) {
                        if (validPersonalAeronautico()) {
                            if (validRepresentante()) {
                                if (validPersonal()) {
                                    if (validaContenido()) {
                                        if (validAuditado()) {
                                            saveGeneral();
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
                break;
            case 'discrepancia':
                if (validaGenOficio()) {
                    saveNextDiscrepancia();
                }
                break;
            case 'oficio':
                /*if (validCorrectiva()) {
                    saveCorrectiva();
                }*/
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
            case 'discrepancia':
                $("#tab2").removeClass('disabled').addClass('active');
                $("#tab3").removeClass('active').addClass('disabled');
                $("#rpt2").addClass('active');
                $("#rpt3").removeClass('active');
                loadDiscrepancia();
                break;
            case 'oficio':
                $("#tab3").removeClass('disabled').addClass('active');
                $("#tab4").removeClass('active').addClass('disabled');
                $("#rpt3").addClass('active');
                $("#rpt4").removeClass('active');
                break;
        }

    });

    $(".tabSiguiente").click(function () {

        $("#tab1").removeClass('active').addClass('disabled');
        $("#tab2").removeClass('disabled').addClass('active');
        $("#rpt1").removeClass('active');
        $("#rpt2").addClass('active');

    });

    $("#btnBackOficioDiscrep").click(function () {

        $("#tab2").removeClass('disabled').addClass('active');
        $("#tab3").removeClass('active').addClass('disabled');
        $("#rpt2").addClass('active');
        $("#rpt3").removeClass('active');

    });

    //enviar correo
    $("#btnSenMessage").click(function () {

        if (validGeneral()) {
            if (validMatricula()) {
                if (validPersonalAeronautico()) {
                    if (validRepresentante()) {
                        if (validPersonal()) {
                            if (validaContenido()) {
                                if (validAuditado()) {
                                    saveEnvioCorreo();
                                }
                            }
                        }
                    }
                }
            }
        }

    });

    //enviar correo again
    $("#btnSenMessageAgain").click(function () {

        if (validAuditado()) {
            saveSendCorreo();
        }

    });

    //clase combo
    $(".cmbListaInspeccion").change(function () {

        var identi = $(this).attr("identificador");

        var cmbInspeccion = $("#cmbListaResutado_" + identi + " option:selected").val();

        if (cmbInspeccion != "" && cmbInspeccion != null) {
            if (validGeneral()) {
                if (validMatricula()) {
                    if (validPersonalAeronautico()) {
                        if (validRepresentante()) {
                            if (validPersonal()) {
                                saveComboGeneral();
                            } else {
                                $("#cmbListaResutado_" + identi).val('');
                            }
                        } else {
                            $("#cmbListaResutado_" + identi).val('');
                        }
                    } else {
                        $("#cmbListaResutado_" + identi).val('');
                    }
                } else {
                    $("#cmbListaResutado_" + identi).val('');
                }
            } else {
                $("#cmbListaResutado_" + identi).val('');
            }
        }

        var flag = 0;

        $("#tblContenido tr.recorrerfila").each(function (index, element) {

            var ident = $(this).attr("identificador");
            if ($(element).find("#cmbListaResutado_" + ident + "  option:selected").val() == "2") {
                flag = 1;

            }

        });

        if (flag == 1) {
            $('#FLG_SATISFACTORIA').bootstrapToggle('on');
        } else {
            $('#FLG_SATISFACTORIA').bootstrapToggle('off');
        }


    });

    $("#btnUpdateInspeccionado").click(function () {

        $("#o_T_GEND_FIRMA_INSPECCIONADO_XID_TIPO_DOCUMENTO").val('');
        $("#o_T_GEND_FIRMA_INSPECCIONADO_NOMBRE_INSP").val('');
        $("#o_T_GEND_FIRMA_INSPECCIONADO_APELLIDO_PATERNO_INSP").val('');
        $("#o_T_GEND_FIRMA_INSPECCIONADO_APELLIDO_MATERNO_INSP").val('');
        $("#o_T_GEND_FIRMA_INSPECCIONADO_DESC_TIPO_DOCUMENTO").val('');
        $("#o_T_GEND_FIRMA_INSPECCIONADO_DESC_CARGO").val('');
        $("#o_T_GEND_FIRMA_INSPECCIONADO_NUMERO_DOCUMENTO").val('');
        $("#o_T_GEND_FIRMA_INSPECCIONADO_NUMERO_TELEFONO").val('');
        //$("#o_T_GEND_FIRMA_INSPECCIONADO_CORREO").val('');
        $("#o_T_GEND_FIRMA_INSPECCIONADO_OBSERVACION_INSP").val('');
        $("#btnUpdateFirmaInsp").click();

        var dataInspeccionado = $('#gridRepresentante').data("kendoGrid").dataSource.data();
        var dataPersonal = $('#gridPersonal').data("kendoGrid").dataSource.data();

        //Representante
        var lObjInspeccionado = [];
        var multiselect = $("#cmbInspeccionado").data("kendoComboBox");
        multiselect.setDataSource(lObjInspeccionado);
        multiselect.value([]);

        lObjInspeccionado.push({
            value: "",
            text: "[Seleccione]"
        });
        $.each(dataInspeccionado, function (index, item) {
            var Inspeccionado = {
                value: item.NUMERO_DOCUMENTO,
                text: item.NOMBRES_RESP + ' ' + item.APELLIDO_PATERNO_RESP + ' ' + item.APELLIDO_MATERNO_RESP
            }
            lObjInspeccionado.push(Inspeccionado);
        });

        //Personal       
        $.each(dataPersonal, function (index, item) {
            var Inspeccionado = {
                value: item.NUMERO_DOCUMENTO,
                text: item.NOMBRES + ' ' + item.APELLIDO_PATERNO + ' ' + item.APELLIDO_MATERNO
            }
            lObjInspeccionado.push(Inspeccionado);
        });


        //Correo      
        var lObjetoCorreo = [];
        var multiselectCorreo = $("#l_Correo_Idx").data("kendoMultiSelect");
        multiselectCorreo.setDataSource(lObjetoCorreo);
        multiselectCorreo.value([]);

        $.each(dataInspeccionado, function (index, item) {
            var Correos = {
                value: item.CORREO,
                text: item.CORREO
            }
            lObjetoCorreo.push(Correos);
        });

        $.each(dataPersonal, function (index, item) {
            var Correos = {
                value: item.CORREO,
                text: item.CORREO
            }
            lObjetoCorreo.push(Correos);
        });

    });

    //Deshabilitar botones
    $("#btnAddPersonal").toggleDisable();
    $("#btnAddRepresentante").toggleDisable();
    $("#btnAddPersonalInsp").toggleDisable();

    $("#btnSearchMatriucla").click(function () {
        _GetInfoMatricula($.trim($("#MATRICULA").val()))
    });

    //Personal Aeronautico
    $("#btnSearchPersonal").click(function () {
        _GetInfoPersonal();
    });

    $("#btnAddPersonal").click(function () {
        AddPersonal();
    });

    //Representante
    $("#btnSearchRepresentante").click(function () {
        _GetInfoRepresentante();
    });

    $("#btnAddRepresentante").click(function () {
        AddRepresentante();
    });

    //Personal
    $("#btnSearchPersonalInsp").click(function () {
        _GetInfoPersonalInsp();
    });

    $("#btnAddPersonalInsp").click(function () {
        AddPersonalInsp();
    });

    //key up
    $('#MATRICULA').keypress(function (e) {
        if (e.keyCode == 13) {
            _GetInfoMatricula($.trim($("#MATRICULA").val()));
        }
    });

    $('#NRO_LICENCIA').keypress(function (e) {
        if (e.keyCode == 13) {
            _GetInfoPersonal();
        }
    });

    $('#NUMERO_DOCUMENTO').keypress(function (e) {
        if (e.keyCode == 13) {
            _GetInfoRepresentante();
        }
    });

    //reloj
    $('#datetimepickerHoraInicio').clockpicker();
    $('#datetimepickerHoraSalida').clockpicker();
    $('#datetimepickerHoraLlegada').clockpicker();

    //NUMERIC
    $("#COMBUSTIBLE").autoNumeric('init', { vMin: '0.00', vMax: '9999999999999999999999999.99', aSep: '', aDec: '.' });
    $("#PESO_DESPEGUE").autoNumeric('init', { vMin: '0.00', vMax: '9999999999999999999999999.99', aSep: '', aDec: '.' });
    $("#TEMPERATURA_DESPEGUE").autoNumeric('init', { vMin: '0.00', vMax: '9999999999999999999999999.99', aSep: '', aDec: '.' });
    $("#HORA_VUELO").autoNumeric('init', { vMin: 0, vMax: 9999999999999999999999999, aSep: '' });
    $("#MINUTO_VUELO").autoNumeric('init', { vMin: 0, vMax: 59, aSep: '' });
    //Guardar
    $("#btnGuardarLista").click(function () {
        SaveListaVerificacion();
    });



    loadPersonalAeronautico();
    loadRepresentante();
    loadPersonal();

    //DISCREPANCIA
    loadDiscrepancia();

    //OFICIO
    loadOficio();

    //Disabled Discrepancia
    disabledDiscrepancia();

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
            //console.log(value);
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

    $("#XID_AERONAVE_PA").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            $("#divErrorDatosAeronave").hide();
            var cmb = this;
            // selectedIndex of -1 indicates custom value
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            } else {
                LimpiarMatricula();
                if ($.trim($("#XID_AERONAVE_PA").data("kendoComboBox").value()) != "" && $("#XID_AERONAVE_PA").data("kendoComboBox").value() != null) {
                    $.ajax({
                        dataType: "json",
                        url: "/InspeccionListaDSA/ListarMatricula",
                        data: {
                            Index: $("#XID_AERONAVE_PA").data("kendoComboBox").value()
                        },
                        beforeSend: function () {
                            bloquoteObject();
                        },
                        success: function (data) {

                            //console.log(data);
                            $('#o_GENM_INSPECCION_AERONAVE_FLG_RESULT').val(data.dato.FLAG_RESULT);
                            if (!data.dato.FLAG_RESULT) {

                                $('#MATRICULA').val(data.dato.MATRICULA);
                                $('#XID_FABRICANTE_PA').val(data.dato.XFABRICANTE_PA);
                                $('#DESC_FABRICANTE').val(data.dato.XFABRIMODEL);
                                $('#XID_MODELO_PA').val(data.dato.XMODELO_PA);
                                $('#DESC_MODELO').val(data.dato.XDESMODELO);
                                $('#XID_TIPO_AERONAVE_PA').val(data.dato.XTIPO_AERONAVE_PA);
                                $('#DESC_TIPO_AERONAVE').val(data.dato.DESC_TIPO_AERONAVE);
                                $('#PESO_VACIO').val(data.dato.PESO_VACIO);
                                $('#NRO_SERIE').val(data.dato.NUMERO_SERIE);
                                $('#XFECHA_CERTIFICADO').val(data.dato.XFECHA_CERTIFICADO);
                                $('#FLG_VENCIDO_AERONAVE').val('0');
                                errorAddMessage("divErrorDatosAeronave", "ulListaErrorDatosAeronave", data.dato.MESSAGE);

                            }

                            else {
                                //$('#XID_AERONAVE_PA').val(data.dato.XAERONAVE_PA);
                                $('#MATRICULA').val(data.dato.MATRICULA);
                                $('#XID_FABRICANTE_PA').val(data.dato.XFABRICANTE_PA);
                                $('#DESC_FABRICANTE').val(data.dato.XFABRIMODEL);
                                $('#XID_MODELO_PA').val(data.dato.XMODELO_PA);
                                $('#DESC_MODELO').val(data.dato.XDESMODELO);
                                $('#XID_TIPO_AERONAVE_PA').val(data.dato.XTIPO_AERONAVE_PA);
                                $('#DESC_TIPO_AERONAVE').val(data.dato.DESC_TIPO_AERONAVE);
                                $('#PESO_VACIO').val(data.dato.PESO_VACIO);
                                $('#NRO_SERIE').val(data.dato.NUMERO_SERIE);
                                $('#XFECHA_CERTIFICADO').val(data.dato.XFECHA_CERTIFICADO);
                                $('#FLG_VENCIDO_AERONAVE').val('1');
                            }

                            desbloqObject();

                        }
                    });
                }
            }
        }
    });

    $("#ID_TIPO_LUGAR").kendoComboBox({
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
                var selected = cmb.value();
                $(".optOrdenInspeccion").css("display", "none");

                switch (selected) {
                    case "883":
                        $("#optAerodromoOrdenInspeccion").css("display", "block");
                        break;
                    case "901":
                        $("#optHelipuertoOrdenInspeccion").css("display", "block");
                        break;
                    case "902":
                        $("#optUbigeoNacionalOrdenInspeccion").css("display", "block");
                        $("#optUbigeoNacionalOrdenInspeccion2").css("display", "block");
                        break;
                    case "941":
                        $("#optPaisCiudad").css("display", "block");
                        break;
                }

            }
        }
    });

    $("#ID_AERODROMO_INICIO").kendoComboBox({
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

    $("#ID_AERODROMO_FIN").kendoComboBox({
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

    $("#ID_HELIPUERTO_INICIO").kendoComboBox({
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

    $("#ID_HELIPUERTO_FIN").kendoComboBox({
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

    $("#XDEPARTAMENTO").kendoComboBox({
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
                if ($.trim($("#XDEPARTAMENTO").data("kendoComboBox").value()) != "" && $("#XDEPARTAMENTO").data("kendoComboBox").value() != null) {
                    $.ajax({
                        dataType: "json",
                        url: "/InspeccionListaDSA/ComboProvincia",
                        data: {
                            XDEPARTAMENTO: $("#XDEPARTAMENTO").data("kendoComboBox").value()
                        },
                        beforeSend: function () {
                            bloquoteObject();
                        },
                        success: function (data) {

                            if (!data.rpta) {
                                errorAddModelo("divErrorLista", "ulListaError", data.errores);
                            } else {
                                var T_GENM_PROVINCIA = data.T_GENM_PROVINCIA;

                                var lObjetoProvincia = [];
                                var multiselectProv = $("#XPROVINCIA").data("kendoComboBox");
                                multiselectProv.setDataSource(lObjetoProvincia);
                                multiselectProv.value([]);

                                var lObjetoDistrito = [];
                                var multiselectDis = $("#XDISTRITO").data("kendoComboBox");
                                multiselectDis.setDataSource(lObjetoDistrito);
                                multiselectDis.value([]);

                                lObjetoProvincia.push({
                                    value: "",
                                    text: "[SELECCIONE]"
                                });

                                $.each(T_GENM_PROVINCIA, function (index, value) {
                                    var Objeto = {
                                        value: value.XPROVINCIA,
                                        text: value.DESCRIPCION
                                    }
                                    lObjetoProvincia.push(Objeto);
                                });
                                var multiselect = $("#XPROVINCIA").data("kendoComboBox");
                                multiselect.setDataSource(lObjetoProvincia);
                                multiselect.value([]);
                            }

                            desbloqObject();
                        }
                    });
                }
            }
        }
    });

    $("#XPROVINCIA").kendoComboBox({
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

                if ($.trim($("#XPROVINCIA").data("kendoComboBox").value()) != "" && $("#XPROVINCIA").data("kendoComboBox").value() != null) {
                    $.ajax({
                        dataType: "json",
                        url: "/InspeccionListaDSA/ComboDistrito",
                        data: {
                            XPROVINCIA: $("#XPROVINCIA").data("kendoComboBox").value()
                        },
                        beforeSend: function () {
                            bloquoteObject();
                        },
                        success: function (data) {

                            if (!data.rpta) {
                                errorAddModelo("divErrorLista", "ulListaError", data.errores);
                            } else {
                                var T_GENM_DISTRITO = data.T_GENM_DISTRITO;

                                var lObjetoDistrito = [];
                                var multiselectDis = $("#XDISTRITO").data("kendoComboBox");
                                multiselectDis.setDataSource(lObjetoDistrito);
                                multiselectDis.value([]);

                                lObjetoDistrito.push({
                                    value: "",
                                    text: "[SELECCIONE]"
                                });

                                $.each(T_GENM_DISTRITO, function (index, value) {
                                    var Objeto = {
                                        value: value.XDISTRITO,
                                        text: value.DESCRIPCION
                                    }
                                    lObjetoDistrito.push(Objeto);
                                });
                                var multiselect = $("#XDISTRITO").data("kendoComboBox");
                                multiselect.setDataSource(lObjetoDistrito);
                                multiselect.value([]);
                            }

                            desbloqObject();
                        }
                    });
                }

            }
        }
    });

    $("#XDISTRITO").kendoComboBox({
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

    $("#XPAIS").kendoComboBox({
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
                if ($.trim($("#XPAIS").data("kendoComboBox").value()) != "" && $("#XPAIS").data("kendoComboBox").value() != null) {
                    $.ajax({
                        dataType: "json",
                        url: "/InspeccionListaDSA/CargarCiudad",
                        data: {
                            XPAIS: $("#XPAIS").data("kendoComboBox").value()
                        },
                        beforeSend: function () {
                            bloquoteObject();
                        },
                        success: function (data) {


                            if (!data.rpta) {
                                errorAddModelo("divErrorLista", "ulListaError", data.errores);
                            } else {
                                var T_GENM_CIUDAD = data.T_GENM_CIUDAD;

                                var lObjetoCiudad = [];
                                var multiselectCiu = $("#XCIUDAD").data("kendoComboBox");
                                multiselectCiu.setDataSource(lObjetoCiudad);
                                multiselectCiu.value([]);

                                lObjetoCiudad.push({
                                    value: "",
                                    text: "[SELECCIONE]"
                                });

                                $.each(T_GENM_CIUDAD, function (index, value) {
                                    var Objeto = {
                                        value: value.XCIUDAD,
                                        text: value.DESCRIPCION
                                    }
                                    lObjetoCiudad.push(Objeto);
                                });
                                var multiselect = $("#XCIUDAD").data("kendoComboBox");
                                multiselect.setDataSource(lObjetoCiudad);
                                multiselect.value([]);
                            }

                            desbloqObject();
                        }
                    });
                }
            }
        }
    });

    $("#XCIUDAD").kendoComboBox({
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
            $("#btnAddPersonal").toggleDisable();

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
            $("#NOMBRES_RESP").toggleDisable();
            $("#APELLIDO_PATERNO_RESP").toggleDisable();
            $("#APELLIDO_MATERNO_RESP").toggleDisable();
            $("#btnAddRepresentante").toggleDisable();
        }
    });

    $("#XID_TIPO_DOCUMENTO_PER").kendoComboBox({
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

            LimpiarPersonalInsp();
            $("#NUMERO_DOCUMENTO_PER").val('');
            $("#NOMBRES_PER").toggleDisable();
            $("#APELLIDO_PATERNO_PER").toggleDisable();
            $("#APELLIDO_MATERNO_PER").toggleDisable();
            $("#btnAddPersonal").toggleDisable();
        }
    });

    /*
    $("#XID_CARGO").kendoComboBox({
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
    $("#XID_TIPO_APROBACION").kendoComboBox({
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

    $("#XID_TIPO_CALIFICACION").kendoComboBox({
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

    $("#ID_INSPECTOR_REGISTRA").kendoComboBox({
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

    $("#ID_MODELOS").kendoMultiSelect({
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function (e) {
            if ($("#ID_MODELOS").data("kendoMultiSelect").value().indexOf(0) >= 0) {
                this.value([0]);

            }

        }
    });

    $("#ID_TIPO_MODALIDAD").kendoComboBox({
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

    $("#ID_TIPO_ENTREVISTA").kendoComboBox({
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

    $(".cmbDetContenido").kendoMultiSelect({
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains"/*,
        change: function (e) {
            if ($(".cmbDetContenido").data("kendoMultiSelect").value().indexOf(0) >= 0) {
                this.value([0]);

            }

        }*/
    });

    $("#cmbInspeccionado").kendoComboBox({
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
                if ($.trim($("#cmbInspeccionado").data("kendoComboBox").value()) != "" && $("#cmbInspeccionado").data("kendoComboBox").value() != null) {
                    var dataInspeccionado = $('#gridRepresentante').data("kendoGrid").dataSource.data();
                    var dataPersonal = $('#gridPersonal').data("kendoGrid").dataSource.data();

                    $.each(dataInspeccionado, function (index, item) {
                        if ($("#cmbInspeccionado").data("kendoComboBox").value() == item.NUMERO_DOCUMENTO) {
                            $("#o_T_GEND_FIRMA_INSPECCIONADO_XID_TIPO_DOCUMENTO").val(item.XID_TIPO_DOCUMENTO);
                            $("#o_T_GEND_FIRMA_INSPECCIONADO_NOMBRE_INSP").val(item.NOMBRES_RESP);
                            $("#o_T_GEND_FIRMA_INSPECCIONADO_APELLIDO_PATERNO_INSP").val(item.APELLIDO_PATERNO_RESP);
                            $("#o_T_GEND_FIRMA_INSPECCIONADO_APELLIDO_MATERNO_INSP").val(item.APELLIDO_MATERNO_RESP);
                            $("#o_T_GEND_FIRMA_INSPECCIONADO_DESC_TIPO_DOCUMENTO").val(item.DESC_TIPO_DOCUMENTO);
                            $("#o_T_GEND_FIRMA_INSPECCIONADO_DESC_CARGO").val(item.DESC_CARGO);
                            $("#o_T_GEND_FIRMA_INSPECCIONADO_NUMERO_DOCUMENTO").val(item.NUMERO_DOCUMENTO);
                            $("#o_T_GEND_FIRMA_INSPECCIONADO_NUMERO_TELEFONO").val(item.NUMERO_TELEFONO);
                            //$("#o_T_GEND_FIRMA_INSPECCIONADO_CORREO").val(item.CORREO);
                        }
                    });

                    $.each(dataPersonal, function (index, item) {
                        if ($("#cmbInspeccionado").data("kendoComboBox").value() == item.NUMERO_DOCUMENTO) {
                            $("#o_T_GEND_FIRMA_INSPECCIONADO_XID_TIPO_DOCUMENTO").val(item.XID_TIPO_DOCUMENTO);
                            $("#o_T_GEND_FIRMA_INSPECCIONADO_NOMBRE_INSP").val(item.NOMBRES);
                            $("#o_T_GEND_FIRMA_INSPECCIONADO_APELLIDO_PATERNO_INSP").val(item.APELLIDO_PATERNO);
                            $("#o_T_GEND_FIRMA_INSPECCIONADO_APELLIDO_MATERNO_INSP").val(item.APELLIDO_MATERNO);
                            $("#o_T_GEND_FIRMA_INSPECCIONADO_DESC_TIPO_DOCUMENTO").val(item.DESC_TIPO_DOCUMENTO);
                            $("#o_T_GEND_FIRMA_INSPECCIONADO_DESC_CARGO").val(item.DESC_CARGO);
                            $("#o_T_GEND_FIRMA_INSPECCIONADO_NUMERO_DOCUMENTO").val(item.NUMERO_DOCUMENTO);
                        }
                    });

                }
            }
        }
    });

    $("#l_Correo_Idx").kendoMultiSelect({
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains"
    });

    $(".checkboxFirma").click(function () {

        var chkFirma = $("#o_T_GEND_FIRMA_INSPECCIONADO_FLG_FIRMO_INSPECCION").is(':checked');
        if (chkFirma) {
            $(".divDatosInspeccion").addClass("col-lg-6").removeClass("col-lg-12");
            $(".divFirmaInspeccion").removeClass("hidden");
        }
        else {
            $(".divDatosInspeccion").addClass("col-lg-12").removeClass("col-lg-6");
            $(".divFirmaInspeccion").addClass("hidden");
        }

    });

    /*discrepancias*/

    $("#FECHA_VENCIMIENTO").css("width", "100%").kendoDatePicker();

    $("#XDISCREP_CRI_COORDI_DS").kendoComboBox({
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

    $("#XTIPO_SUSTENTO").kendoComboBox({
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

    /* oficios */
    $("#FECHA_OFICIO").css("width", "100%").kendoDatePicker();

    $("#ID_OFICIO_REF").kendoMultiSelect({
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains"
    });

    $("#XID_ACRONIMO_OFICIO").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            //selectedIndex of -1 indicates custom value
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            } else {
            }
        },
    });

    $("#XID_CONTACTO").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            //selectedIndex of -1 indicates custom value
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            } else {
            }
        },
    });

    $("#XID_FIRMA_OFICIO").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            //selectedIndex of -1 indicates custom value
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            } else {
            }
        },
    });

    $("#XID_CARGO_FIRMA").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            //selectedIndex of -1 indicates custom value
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            } else {
            }
        },
    });

    /* Documento Discrepancia*/

    $("#FEC_DOCUMENTO").css("width", "100%").kendoDatePicker();

    $("#FEC_EXTENSION").css("width", "100%").kendoDatePicker();

    $("#FEC_DOCUMENTO_EXT").css("width", "100%").kendoDatePicker();

    $("#XID_TIPO_DOCUMENTO_DS").kendoComboBox({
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



    $("#btnRegistrarInspeccion").bind("click", function () {
        saveEvaluacion();
    });

    $("#btnAddDiscrepancia").bind("click", function () {
        saveDiscrepancia();
    });

    $("#btnLevantar").bind("click", function () {
        openLevantamiento();
    });

    $("#btnExtension").bind("click", function () {
        openExtension();
    });

    $("#btnSubirDiscrepancia").click(function () {
        subirArchivo();
    });

    //OFICIO
    $("#btnGuardarOficio").bind("click", function () {
        if (validaGeneraOficio()) {
            if (validaConformidadOficio()) {
                saveOficioLista();
            }
        }
    });

    $("#btnCancelarOficio").bind("click", function () {
        LimpiarOficio();
        $("#btnEditOficio").hide();
        $("#btnGuardarOficio").show();
        $(".k-grid-ValidarOficio").show();
    });

    $("#btnModificarOficio").bind("click", function () {
        saveOficioLista();
    });

    $("#btnUpdateDiscrepancia").bind("click", function () {
        saveDiscrepancia();
        $("#btnOffDiscrepancia").hide();
        $("#btnOnDiscrepancia").show();
    });

    $("#btnCancelarDiscrepancia").bind("click", function () {
        LimpiarDiscrepancia();
        $("#btnOffDiscrepancia").hide();
        $("#btnOnDiscrepancia").show();
    });

    $("#btnModifyDiscrepancia").bind("click", function () {

        var grid = $("#gridDiscrepancia").data("kendoGrid");
        var selectedRows = $(".k-state-selected", "#gridDiscrepancia");


        if (selectedRows.length == 0 || selectedRows.length > 1) {
            bootbox.alert("Seleccione solo una discrepancia");
        }
        else {

            var itemDataDiscrepancia;
            $.each(checkedIds, function (index, item) {

                itemDataDiscrepancia = {
                    XDISCREPANCIA: item.XDISCREPANCIA
                }
            });

            $.ajax({
                datatype: 'json',
                contentType: "application/json",
                url: '/InspeccionListaDSA/EditarDiscrepancia',
                type: 'POST',
                data: JSON.stringify({ Index: itemDataDiscrepancia.XDISCREPANCIA }),
                beforeSend: function () {
                    bloquoteObject();
                },
                success: function (data) {

                    if (!data.rpta) {
                        errorAddModelo("divErrorInspeccion", "ulListaErrorInspeccion", data.errores);
                    } else {

                        var obj = data.l_Discrepancia
                        //console.log(obj);

                        $("#XDISCREPANCIA").val(obj.XDISCREPANCIA);

                        $("#FECHA_VENCIMIENTO").data("kendoDatePicker").value(obj.FECHA_VENCIMIENTO);
                        $("#XDISCREP_CRI_COORDI_DS").data("kendoComboBox").value(obj.XDISCREP_CRI_COORDI_DS);
                        $("#XTIPO_SUSTENTO").data("kendoComboBox").value(obj.XTIPO_SUSTENTO);

                        $("#OBSERVACION_DISC").val(obj.OBSERVACION_DISC);
                        $("#DOCUMENTO_SUSTENTO").val(obj.DOCUMENTO_SUSTENTO);

                        $("#ID_CONTENIDO_LISTA_DIS").val(obj.ID_CONTENIDO_LISTA_DSA);
                        $("#XID_INSPECCION_LISTA_DIS").val(obj.XID_INSPECCION_LISTA_DSA);

                        $("#btnOnDiscrepancia").hide();
                        $("#btnOffDiscrepancia").show();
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

    $("#gridPersonalAeronautico").on("click", ".k-grid-EliminarPersonal", function (e) {
        e.preventDefault();
        var grid = $("#gridPersonalAeronautico").data("kendoGrid");
        var dataItem = grid.dataItem($(this).closest("tr"));
        //var itemData = grid.dataItem(grid.select());

        bootbox.confirm("¿Está seguro de eliminar al personal aeronautico " + dataItem.NOMBRES_TRIP + " " + dataItem.APELLIDO_PATERNO_TRIP + " " + dataItem.APELLIDO_MATERNO_TRIP + " ?", function (res) {
            if (res) {
                grid.dataSource.remove(dataItem);

            }
        });

    });

    $("#gridRepresentante").on("click", ".k-grid-EliminarRepresentante", function (e) {
        e.preventDefault();
        var grid = $("#gridRepresentante").data("kendoGrid");
        var dataItem = grid.dataItem($(this).closest("tr"));
        //var itemData = grid.dataItem(grid.select());

        bootbox.confirm("¿Está seguro de eliminar al representante " + dataItem.NOMBRES_RESP + " " + dataItem.APELLIDO_PATERNO_RESP + " " + dataItem.APELLIDO_MATERNO_RESP + " ?", function (res) {
            if (res) {
                grid.dataSource.remove(dataItem);

            }
        });

    });

    $("#gridPersonal").on("click", ".k-grid-EliminarPersonalInsp", function (e) {
        e.preventDefault();
        var grid = $("#gridPersonal").data("kendoGrid");
        var dataItem = grid.dataItem($(this).closest("tr"));
        //var itemData = grid.dataItem(grid.select());

        bootbox.confirm("¿Está seguro de eliminar al personal " + dataItem.NOMBRES + " " + dataItem.APELLIDO_PATERNO + " " + dataItem.APELLIDO_MATERNO + " ?", function (res) {
            if (res) {
                grid.dataSource.remove(dataItem);

            }
        });

    });

    $("#gridDiscrepancia").on("click", ".k-grid-EliminarDiscrepancia", function (e) {
        e.preventDefault();
        var grid = $("#gridDiscrepancia").data("kendoGrid");
        var dataItem = grid.dataItem($(this).closest("tr"));
        //console.log(dataItem);

        bootbox.confirm("¿Desea eliminar la discrepancia Nº " + dataItem.ORDEN + " ?", function (res) {
            if (res) {
                //console.log(dataItem.XDISCREPANCIA);

                var T_GENM_DISCREPANCIA = {
                    ID_USUARIO_ACT: null,
                    FEC_ACT: null,
                    XDISCREPANCIA: dataItem.XDISCREPANCIA,
                    ORDEN: dataItem.ORDEN,
                    XINSPECCION: $("#XID_INSPECCION").val().trim()

                }

                //console.log(T_GENM_DISCREPANCIA);

                $.ajax({
                    datatype: 'json',
                    contentType: "application/json",
                    url: '/InspeccionListaDSA/SaveEstadoDiscrepancia',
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
                            $('#gridDiscrepancia').data('kendoGrid').dataSource.read();
                            $("#gridDiscrepancia").data("kendoGrid").refresh();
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

    $('#FLG_SATISFACTORIA').bootstrapToggle({
        on: 'SI',
        off: 'NO'
    });

    $("#gridVerOficios").on("click", ".k-grid-EditarOficio", function (e) {
        e.preventDefault();
        var grid = $("#gridVerOficios").data("kendoGrid");
        var dataItem = grid.dataItem($(this).closest("tr"));


        $.ajax({
            datatype: 'json',
            contentType: "application/json",
            url: '/InspeccionListaDSA/EditarOficio',
            type: 'POST',
            data: JSON.stringify({ Index: dataItem.XID_OFICIO_INSPECCION, Id_Inspeccion: $("#XID_INSPECCION").val() }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {

                //console.log(data);
                if (!data.rpta) {
                    errorAddModelo("divErrorOficio", "ulListaErrorOficio", data.errores);
                } else {
                    var obj = data.l_Oficio
                    console.log(obj);
                    //console.log(obj.FLG_CONCLUSION.toString());
                    $("#XID_OFICIO_INSPECCION").val(obj.XID_OFICIO_INSPECCION);
                    $("#NUMERO_OFICIO").val(obj.NUMERO_OFICIO);
                    $("#SIGLAS_OFICIO").val(obj.SIGLAS_OFICIO);
                    $("#FECHA_OFICIO").data("kendoDatePicker").value(obj.FECHA_OFICIO);
                    $("#XID_ACRONIMO_OFICIO").data("kendoComboBox").value(obj.XID_ACRONIMO_OFICIO);
                    $("#XID_CONTACTO").data("kendoComboBox").value(obj.XID_CONTACTO);
                    $("#DIRECCION_OFICIO").val(obj.DIRECCION_OFICIO);
                    $("#CONSIDERACION_1").val(obj.CONSIDERACION_1);
                    $("#CONSIDERACION_2").val(obj.CONSIDERACION_2);
                    $("#CONCLUSION_1").val(obj.CONCLUSION_1);
                    $("#CONCLUSION_2").val(obj.CONCLUSION_2);
                    $("#CONCLUSION_3").val(obj.CONCLUSION_3);
                    $("#XID_FIRMA_OFICIO").data("kendoComboBox").value(obj.XID_FIRMA_OFICIO);
                    $("#XID_CARGO_FIRMA").data("kendoComboBox").value(obj.XID_CARGO_FIRMA);
                    $(".FLG_CONCLUSION_" + obj.FLG_CONCLUSION.toString()).attr('checked', true);

                    $("#ID_OFICIO_REF").data("kendoMultiSelect").value(obj.ID_OFICIO_REF);
                    $("#btnEditOficio").show();
                    $("#btnGuardarOficio").hide();

                    var $validarOficioButton = $button.closest("tr").find(".k-grid-ValidarOficio");
                    $validarOficioButton.hide();
                }

                desbloqObject();

            }
        }).fail(function (jqxhr, textStatus, error) {
            var err = textStatus + ', ' + error;
            console.log("Request Failed: " + err);
            desbloqObject();
        });

    });

    $("#gridVerOficios").on("click", ".k-grid-ValidarOficio", function (e) {
        e.preventDefault();
        var grid = $("#gridVerOficios").data("kendoGrid");
        var dataItem = grid.dataItem($(this).closest("tr"));

        $("#divErrorOficio").hide();

        bootbox.confirm("¿Desea Validar la Inspección?", function (res) {
            if (res) {
                $.ajax({
                    datatype: 'json',
                    contentType: "application/json",
                    url: '/InspeccionListaDSA/ValidarOficio',
                    type: 'POST',
                    data: JSON.stringify({
                        Index: dataItem.XID_OFICIO_INSPECCION,
                        Inspeccion: $("#XID_INSPECCION").val(),
                        Flg_Base: $('#FLG_BASE').val() == "True" ? true : false,
                        ID_TIPO_INSP: $("#ID_TIPO_INSPECCION").val()
                    }),
                    beforeSend: function () {
                        bloquoteObject();
                    },
                    success: function (data) {

                        //console.log(data);
                        if (!data.rpta) {
                            errorAddModelo("divErrorOficio", "ulListaErrorOficio", data.errores);
                        } else {
                            loadDiscrepancia();
                            $('#gridVerOficios').data('kendoGrid').dataSource.read();
                            $("#gridVerOficios").data("kendoGrid").refresh();

                            //AGREGADO
                            $("#panelVerDiscrepancia").show();
                            $("#panelListaDiscrepancia").hide();
                            $("#divDiscrepanciaValida").show();
                            $("#divDiscrepNoValida").hide();
                            $("#divContenidoValida").show();
                            $("#divContenidoNoValida").hide();
                            $("#divOficioValida").show();
                            $("#divOficioNoValida").hide();

                            //Correo
                            $("#spanMessageIn").hide();
                            $("#spanMessageOut").show();
                            //var obj = data.l_Oficio
                            //console.log(obj);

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

    $("#gridVerOficios").on("click", ".k-grid-DescargarOficio", function (e) {
        e.preventDefault();
        var grid = $("#gridVerOficios").data("kendoGrid");
        var dataItem = grid.dataItem($(this).closest("tr"));

        var flag = $("#FLG_BASE").val() == "True" ? true : false;

        var strRuta = "/InspeccionListaDSA/DescargarOficio?"
        strRuta += "Index=" + dataItem.XID_OFICIO_INSPECCION;
        strRuta += "&Id_Tipo_Reporte=" + 0;
        strRuta += "&Flg_Base=" + flag; //$('#FLG_BASE').is(':checked') == true ? true : false;

        window.open(strRuta);

    });

    $("#btnRegistrarLevantamiento").bind("click", function () {
        saveLevantamiento();
    });

    $("#btnRegistrarExtension").bind("click", function () {
        saveExtension();
    });

    $("#btnCancelarLevantamiento").bind("click", function () {
        $("#panelLevantamiento").hide();
        $("#panelExtension").hide();
    });

    $("#btnCancelarExtension").bind("click", function () {
        $("#panelLevantamiento").hide();
        $("#panelExtension").hide();
    });

    $(".btncomeback").bind("click", function () {
        comeBack();
    });

    $("#tblContenido tr.recorrerfila button.btnSubirArchivo").on("click", function () {

        var ident = $(this).attr("identificador");
        console.log(ident);
        var formData = new FormData();

        var totalFiles = document.getElementById("file_evidencia_" + ident).files.length;
        console.log(totalFiles);

        for (var i = 0; i < totalFiles; i++) {
            var file = document.getElementById("file_evidencia_" + ident).files[i];
            console.log(file);
            formData.append("Documento_Adjunto", file);
        }
        //formData.append("XID_DISCREPANCIA", ident);
        console.log(formData);

    });

    $("#tblContenido tr.recorrerfila button.btnadjuntararchivo").click(function (e) {
        var ident = $(this).attr("identificador");

        var url = '/InspeccionListaDSA/ArchivosListaDSA?In_Contenido=' + ident + "&In_Inspeccion=" + $("#XID_INSPECCION_LISTA_DSA").val();

        var divModal = $(this).attr('data-div');
        var divContenedor = $(this).attr('data-contenedor');

        var seccionModal = ".seccionModal";
        var seccionContenedor = ".contenedor";

        if (divModal) {
            seccionModal = "#" + divModal;
        }

        if (divContenedor) {
            seccionContenedor = "#" + divContenedor;
        }

        $.ajax({
            url: url,
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                desbloqObject();
                $(seccionModal).html(data);
                $(seccionContenedor).modal('show');
            }
        });

    });

    /*
    $("#tblContenido tr.recorrerfila input.inputfiles").change(function (e) {
        
        var ident = $(this).attr("identificador");
        console.log(ident);

        var input = document.getElementById("file_evidencia_" + ident);
        var cnt = input.files.length;

        switch (cnt) {
            case 0:
                $("#btnadjuntar_" + ident).text("Seleccionar archivo...");
                break;
            case 1:
                $("#btnadjuntar_" + ident).text(truncateString(input.files.item(0).name, 40));
                break;
            default:
                $("#btnadjuntar_" + ident).text(cnt + " archivos seleccionados");
                break;
        }

        if (input.files.length > 0) {

            var files = document.getElementById("file_evidencia_" + ident).files;
            $.each(files, function (key, value) {
                var data = new FormData();
                data.append("DocumentoAdjunto", value);

                console.log(data);
                
                $.ajax({
                    url: '@Url.Action("GuardarArchivo")',
                    data: data,
                    method: 'POST',
                    processData: false,
                    contentType: false,
                    beforeSend: function () {
                        bloquoteObject();
                    },
                    success: function (data) {
                        if (!data.rpta) {
                            alert("Error");
                        } else {
                            if (files.length == (key + 1)) {
                                $("#btnFile").text("Seleccionar archivo...");
                                $("#btnUpload").prop("disabled", true);
                                $("#formUploadArchivo").trigger("reset");
                                $("#grid").data("kendoGrid").dataSource.page(1);
                            }
                        }
                        desbloqObject();
                    }
                });
                
            });

        }

    });
    */

    /*
    $("#tblContenido tr.recorrerfila button.btnadjuntar").click(function (e) {
        var ident = $(this).attr("identificador");        
        $("#file_evidencia_" + ident).trigger("click");
    });
    */

    $("#btnSaveDiscrepancia").click(function () {
        if (validaSaveDiscrepancia()) {

            var nFilas = $("#tblListaVerificacion tr.recorrerLista").length;
            console.log(nFilas);

            var formData = new FormData();
            var objConforAjax = [];

            $("#tblListaVerificacion tr.recorrerLista").each(function (index, element) {


                var ident = $(this).attr("identificador");




                var totalFiles = document.getElementById("file_evidencia_" + ident).files.length;
                console.log(totalFiles);


                for (var i = 0; i < totalFiles; i++) {
                    var file = document.getElementById("file_evidencia_" + ident).files[i];
                    console.log(file);
                    var names = file.name + '^' + ident;
                    console.log(names);
                    formData.append("Documento_Adjunto", file, names);
                }

                var dataConfor = {
                    XINSPECCION: $("#XID_INSPECCION").val(),
                    XACTIVIDAD_DS: $("#XID_ACTIVIDAD_DS").val(),
                    XPERSONA_JURIDICA: $("#o_T_GEND_ACTIVIDAD_DS_XID_PERSONA_JURIDICA").val(),
                    XFECHA_VENCIMIENTO: $("#FECHA_VENCIMIENTO_" + ident).val(),
                    XTIPO_SUSTENTO: $("#XID_TIPO_SUSTENTO_" + ident).val(),
                    DOCUMENTO_SUSTENTO: $("#DEC_RAP_" + ident).val(),
                    XDISCREP_CRI_COORDI_DS: $("#XDISCREP_CRITICIDAD_DS_" + ident + "  option:selected").val(),
                    OBSERVACION_DISC: $("#OBSERVACION_" + ident).val(),
                    XTIPO_ACTIVIDAD_DS: $("#o_T_GEND_ACTIVIDAD_DS_XID_TIPO_ACTIVIDAD_DS").val(),
                    ORDEN: ident,
                    XID_INSPECCION_LISTA_DSA: $("#XID_INSPECCION_LISTA_DSA").val(),
                    ID_CONTENIDO_LISTA_DSA: $("#ID_CONTENIDO_LISTA_" + ident).val()
                }

                objConforAjax.push(dataConfor);

            });

            console.log(objConforAjax);
            var l_Discrepancia = JSON.stringify(objConforAjax)

            formData.append("l_Discrepancia", l_Discrepancia);


            $.ajax({
                datatype: 'json',
                url: '/InspeccionListaDSA/FileDiscrepancia',
                type: 'POST',
                contentType: false,
                processData: false,
                data: formData,
                beforeSend: function () {
                    bloquoteObject();
                },
                success: function (data) {
                    if (!data.rpta) {
                        errorAddModelo("divErrorRegDiscrepancia", "ulListaRegDiscrepancia", data.errores);
                        desbloqObject();
                    } else {
                        var texto = "";
                        var locacion = "";
                        saveNextDiscrepancia();
                    }
                    desbloqObject();
                }
            }).fail(function (jqxhr, textStatus, error) {
                var err = textStatus + ', ' + error;
                console.log(err);
                desbloqObject();
            });
        }

    });

    //Firma Inspector
    $("#btnResetFirma").click(function () {
        $('#signature').jSignature('clear');
        $("#flgfirma").val('0');
    });

    $("#btnSaveFirma").click(function () {
        console.log($('#signature').jSignature('getData', 'image'))
    });

    $("#btnUpdateFirma").click(function () {
        $("#divFirmaEdit").hide();
        $("#divFirmaNew").show();
    });

    $("#signature").bind('change', function (e) {
        $("#flgfirma").val('1');
    });

    $("#btnCancelFirma").click(function () {
        $('#signature').jSignature('clear');
        $("#flgfirma").val('0');
        $("#divFirmaEdit").show();
        $("#divFirmaNew").hide();
    });

    //Firma Inspeccionado
    $("#btnResetFirmaInsp").click(function () {
        $('#signatureInsp').jSignature('clear');
        $("#flgfirmaInsp").val('0');
    });

    $("#btnUpdateFirmaInsp").click(function () {
        $("#divFirmaEditInsp").hide();
        $("#divFirmaNewInsp").show();
    });

    $("#signatureInsp").bind('change', function (e) {
        $("#flgfirmaInsp").val('1');
    });

    $("#btnCancelFirmaInsp").click(function () {
        $('#signatureInsp').jSignature('clear');
        $("#flgfirmaInsp").val('0');
        $("#divFirmaEditInsp").show();
        $("#divFirmaNewInsp").hide();
    });

    $("#btnPrintLista").click(function () {
        ExportarLista()
    });

    $("#btnPrintListaDiscrepancia1").click(function () {
        ExportarLista()
    });

    $("#btnPrintListaDiscrepancia2").click(function () {
        ExportarLista()
    });

    /*
    $(".btnPrintLista").click(function () {
        var url = $(this).attr("data-url");

        var seccionModal = ".seccionModalReporte";
        var seccionContenedor = ".contenedorReporte";

        $.ajax({
            url: url,
            beforeSend: function () {
                bloquoteObject();
                bloquoteModal();
            },
            success: function (data) {
                $(seccionModal).html(data);
                $(seccionContenedor).modal('show');
                desbloqObject();
                desbloqModal();
            },
            error: function (xhr, ajaxOptions, thrownError) {
                //console.log(xhr.status);
                //console.log(xhr.responseText);
                //console.log(thrownError);
                desbloqObject();
                desbloqModal();
            }
        });
    });
    */

    //Parte Navegacion

    $('input:radio[name=FLG_CONCLUSION]').click(function () {

        $("#CONCLUSION_1").val('');

        $.ajax({
            datatype: 'json',
            url: '/OficioInspeccion/ConclusionParrafo',
            type: 'POST',
            contentType: "application/json",
            data: JSON.stringify({
                Index: $(this).val()
            }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {

                //console.log(data);
                var Parrafo = data.data;
                //console.log(Parrafo);

                $("#CONCLUSION_1").val(Parrafo);

                desbloqObject();
            }
        }).fail(function (jqxhr, textStatus, error) {
            var err = textStatus + ', ' + error;
            desbloqObject();
        });


    });

});


function _GetInfoMatricula(str) {
    //$("#divErrorDatosAeronave").hide();
    if (ValidaInfoMatricula()) {
        LimpiarMatricula();
        $.ajax({
            dataType: "json",
            url: "/InspeccionListaDSA/GetDatosMatricula",
            data: {
                MATRICULA: str
            },
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                //console.log(data);
                $('#o_GENM_INSPECCION_AERONAVE_FLG_RESULT').val(data.dato.FLAG_RESULT);
                if (!data.dato.FLAG_RESULT) {
                    //console.log('1112');
                    errorAddMessage("divErrorDatosAeronave", "ulListaErrorDatosAeronave", data.dato.MESSAGE);

                    /*
                    $("#DESC_FABRICANTE").removeAttr("disabled");
                    $("#DESC_MODELO").removeAttr("disabled");
                    $('#PESO_VACIO').removeAttr("disabled");
                    $("#DESC_FABRICANTE").focus();
                    */
                }

                else {
                    $('#XID_AERONAVE_PA').val(data.dato.XAERONAVE_PA);
                    $('#XID_FABRICANTE_PA').val(data.dato.XFABRICANTE_PA);
                    $('#DESC_FABRICANTE').val(data.dato.XFABRIMODEL);
                    $('#XID_MODELO_PA').val(data.dato.XMODELO_PA);
                    $('#DESC_MODELO').val(data.dato.XDESMODELO);
                    $('#XID_TIPO_AERONAVE_PA').val(data.dato.XTIPO_AERONAVE_PA);
                    $('#DESC_TIPO_AERONAVE').val(data.dato.DESC_TIPO_AERONAVE);
                    $('#PESO_VACIO').val(data.dato.PESO_VACIO);
                    $('#NRO_SERIE').val(data.dato.NUMERO_SERIE);
                    $('#XFECHA_CERTIFICADO').val(data.dato.XFECHA_CERTIFICADO);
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

function ValidaInfoMatricula() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($("#MATRICULA").val().trim() == "") {
        flg = false;
        objData.push({ "MATRICULA": [{ ErrorMessage: "Debe ingresar la matricula" }] })
    }

    if (flg) {
        $("#divErrorDatosAeronave").hide();
    }
    else {
        $("#divErrorDatosAeronave").html('<strong>No se puede grabar</strong><ul id="ulListaErrorDatosAeronave"></ul>');
        errorAddJS("divErrorDatosAeronave", "ulListaErrorDatosAeronave", objData)
    }

    return flg;
}

function LimpiarMatricula() {
    //$("#XID_AERONAVE_PA").val('');
    $("#MATRICULA").val('');
    $("#XID_FABRICANTE_PA").val('');
    $("#DESC_FABRICANTE").val('');
    $("#XID_MODELO_PA").val('');
    $("#DESC_MODELO").val('');
    $("#XID_TIPO_AERONAVE_PA").val('');
    $("#DESC_TIPO_AERONAVE").val('');
    $("#PESO_VACIO").val('');
    $("#NRO_SERIE").val('');
    $("#XFECHA_CERTIFICADO").val('');
    $("#o_GENM_INSPECCION_AERONAVE_FLG_RESULT").val('');
}

function _GetInfoPersonal() {
    if (ValidaInfoPersonal()) {
        LimpiarPersonalAeronautico();
        $.ajax({
            dataType: "json",
            url: "/InspeccionListaDSA/GetDatosPersonal",
            data: {
                XID_TIPO_LICENCIA: $("#XID_TIPO_LICENCIA").val(),
                NUMERO_LICENCIA: $("#NRO_LICENCIA").val()
            },
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {

                $('#o_GEND_TRIPULANTE_INSPECCION_FLG_RESULT').val(data.dato.FLAG_RESULT);
                if (!data.dato.FLAG_ACCESO) {
                    $("#btnAddPersonal").toggleDisable();
                    errorAddMessage("divErrorDatosTripulante", "ulListaErrorDatosTripulante", data.dato.MESSAGE);
                }
                else {
                    if (!data.dato.FLAG_RESULT) {

                        $("#XID_PERSONAL_AERONAUTICO").val(data.dato.XID_PERSONAL_AERONAUTICO);
                        $("#XID_LICENCIA").val(data.dato.o_Genm_Licencia.XID_LICENCIA);
                        $('#NOMBRES_TRIP').val(data.dato.NOMBRES);
                        $('#APELLIDO_PATERNO_TRIP').val(data.dato.APELLIDO_PATERNO);
                        $('#APELLIDO_MATERNO_TRIP').val(data.dato.APELLIDO_MATERNO);
                        $("#XID_NACIONALIDAD").val(data.dato.XID_NACIONALIDAD);
                        $("#DESC_NACIONALIDAD").val(data.dato.DESC_NACIONALIDAD);
                        $("#XID_TIPO_FUNCION").val(data.dato.o_Genm_Licencia.XID_TIPO_FUNCION);
                        $('#DESC_TIPO_FUNCION').val(data.dato.o_Genm_Licencia.DESC_TIPO_FUNCION);
                        $('#XFECHA_APTO_MEDICO').val(data.dato.XFECHA_APTO_MEDICO);
                        $("#btnAddPersonal").toggleEnable();
                        $('#FLG_VENCIDO_TRIPULANTE').val('0');
                        errorAddMessage("divErrorDatosTripulante", "ulListaErrorDatosTripulante", data.dato.MESSAGE);
                    }
                    else {
                        $("#XID_PERSONAL_AERONAUTICO").val(data.dato.XID_PERSONAL_AERONAUTICO);
                        $("#XID_LICENCIA").val(data.dato.o_Genm_Licencia.XID_LICENCIA);
                        $('#NOMBRES_TRIP').val(data.dato.NOMBRES);
                        $('#APELLIDO_PATERNO_TRIP').val(data.dato.APELLIDO_PATERNO);
                        $('#APELLIDO_MATERNO_TRIP').val(data.dato.APELLIDO_MATERNO);
                        $("#XID_NACIONALIDAD").val(data.dato.XID_NACIONALIDAD);
                        $("#DESC_NACIONALIDAD").val(data.dato.DESC_NACIONALIDAD);
                        $("#XID_TIPO_FUNCION").val(data.dato.o_Genm_Licencia.XID_TIPO_FUNCION);
                        $('#DESC_TIPO_FUNCION').val(data.dato.o_Genm_Licencia.DESC_TIPO_FUNCION);
                        $('#XFECHA_APTO_MEDICO').val(data.dato.XFECHA_APTO_MEDICO);
                        $('#FLG_VENCIDO_TRIPULANTE').val('1');
                        $("#btnAddPersonal").toggleEnable();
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
        $("#divErrorDatosTripulante").html('<strong>Observación</strong><ul id="ulListaErrorDatosTripulante"></ul>');
        errorAddJS("divErrorDatosTripulante", "ulListaErrorDatosTripulante", objData)
    }

    return flg;
}

function loadPersonalAeronautico() {

    $("#gridPersonalAeronautico").html('');

    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                type: "POST",
                url: "/InspeccionListaDSA/ListarInspPersonal",
                contentType: "application/json",
                dataType: 'json'
            },
            parameterMap: function (options, operation) {
                return JSON.stringify({ Index: $('#XID_INSPECCION_LISTA_DSA').val() });
            }
        },
        schema: {
            data: "l_TRIPULANTE",
            total: "pageSize",
            type: 'json',
            model: {
                fields: {
                    XID_TRIPULANTE_INSPECCION: { type: "string" },
                    XID_PERSONAL_AERONAUTICO: { type: "string" },
                    XID_LICENCIA: { type: "string" },
                    XID_TIPO_LICENCIA: { type: "string" },
                    XID_NACIONALIDAD: { type: "string" },
                    XID_TIPO_FUNCION: { type: "string" },
                    NOMBRES_TRIP: { type: "string" },
                    APELLIDO_PATERNO_TRIP: { type: "string" },
                    APELLIDO_MATERNO_TRIP: { type: "string" },
                    DESC_TIPO_LICENCIA: { type: "string" },
                    NRO_LICENCIA: { type: "string" },
                    DESC_NACIONALIDAD: { type: "string" },
                    DESC_TIPO_FUNCION: { type: "string" },
                    FLG_VENCIDO_TRIPULANTE: { type: "string" }
                }
            }
        }

    });



    var grid = $("#gridPersonalAeronautico").kendoGrid({

        dataSource: dataSource,
        selectable: true,
        columns: [
            {
                field: "XID_TRIPULANTE_INSPECCION",
                title: "XID_TRIPULANTE_INSPECCION",
                hidden: true
            }, {
                field: "XID_PERSONAL_AERONAUTICO",
                title: "XID_PERSONAL_AERONAUTICO",
                hidden: true
            }, {
                field: "XID_LICENCIA",
                title: "XID_CARPETA_COMPARTIDA",
                hidden: true
            }, {
                field: "XID_TIPO_LICENCIA",
                title: "XID_TIPO_LICENCIA",
                hidden: true
            }, {
                field: "XID_NACIONALIDAD",
                title: "XID_NACIONALIDAD",
                hidden: true
            }, {
                field: "XID_TIPO_FUNCION",
                title: "XID_TIPO_FUNCION",
                hidden: true
            }, {
                field: "NOMBRES_TRIP",
                title: "NOMBRES",
                flex: 1
            }, {
                field: "APELLIDO_PATERNO_TRIP",
                title: "APELLIDO PATERNO",
                flex: 1
            }, {
                field: "APELLIDO_MATERNO_TRIP",
                title: "APELLIDO MATERNO",
                flex: 1
            }, {
                field: "DESC_TIPO_LICENCIA",
                title: "TIPO LICENCIA",
                flex: 1
            }, {
                field: "NRO_LICENCIA",
                title: "NRO LICENCIA",
                flex: 1
            }, {
                field: "DESC_NACIONALIDAD",
                title: "NACIONALIDAD",
                flex: 1
            }, {
                field: "DESC_TIPO_FUNCION",
                title: "TIPO FUNCION",
                flex: 1
            }, {
                field: "FLG_VENCIDO_TRIPULANTE",
                title: "APTO MÉDICO",
                template: "# if (FLG_VENCIDO_TRIPULANTE == 0) {# <div align=center style='color:red' >#: 'VENCIDO' #</div> # } else {# <div align=center >#: 'VIGENTE' #</div> #}  #",
                flex: 1
            }, {
                title: "<div align=center>ACCIONES</div>",
                template: " <div align=center> " +
                            "<a class='btn btn-primary btn-xs k-grid-EliminarPersonal' data-toggle='tooltip' data-placement='bottom' title='Eliminar Personal'><span class='glyphicon glyphicon-trash'></span></a> " +
                            "</div>",
                width: 100
            }
        ]
    }).data("kendoGrid");

}

function AddPersonal() {
    //if (ValidaPersonal()) {

    var gridPersonal = $("#gridPersonalAeronautico").data("kendoGrid").dataSource.data();
    var flg = true;


    $.each(gridPersonal, function (index, item) {
        if ($.trim(item.XID_LICENCIA) == $.trim($("#XID_LICENCIA").val())) {
            bootbox.alert("El personal aeronautico ya esta agregado");
            flg = false;
            return false;
        }
    })


    if (flg) {
        $("#gridPersonalAeronautico")
                    .data("kendoGrid")
                    .dataSource
                    .insert({
                        XID_TRIPULANTE_INSPECCION: "",
                        XID_PERSONAL_AERONAUTICO: $("#XID_PERSONAL_AERONAUTICO").val(),
                        XID_LICENCIA: $("#XID_LICENCIA").val(),
                        NOMBRES_TRIP: $("#NOMBRES_TRIP").val(),
                        APELLIDO_PATERNO_TRIP: $.trim($("#APELLIDO_PATERNO_TRIP").val()),
                        APELLIDO_MATERNO_TRIP: $.trim($("#APELLIDO_MATERNO_TRIP").val()),
                        XID_NACIONALIDAD: $.trim($("#XID_NACIONALIDAD").val()),
                        DESC_NACIONALIDAD: $.trim($("#DESC_NACIONALIDAD").val()),
                        XID_TIPO_FUNCION: $.trim($("#XID_TIPO_FUNCION").val()),
                        DESC_TIPO_FUNCION: $.trim($("#DESC_TIPO_FUNCION").val()),
                        XID_TIPO_LICENCIA: $.trim($("#XID_TIPO_LICENCIA").data("kendoComboBox").value()),
                        DESC_TIPO_LICENCIA: $.trim($("#XID_TIPO_LICENCIA").data("kendoComboBox").text()),
                        NRO_LICENCIA: $.trim($("#NRO_LICENCIA").val()),
                        XFECHA_APTO_MEDICO: $.trim($("#XFECHA_APTO_MEDICO").val())
                    });
        LimpiarPersonalAeronautico();
        $("#XID_TIPO_LICENCIA").data("kendoComboBox").value("");
        $("#NRO_LICENCIA").val("");
        $("#divErrorDatosTripulante").hide();
        $("#btnAddPersonal").toggleDisable();
    }
    //}
}

function LimpiarPersonalAeronautico() {
    $("#XID_PERSONAL_AERONAUTICO").val('');
    $("#XID_LICENCIA").val('');


    $("#NOMBRES_TRIP").val('');
    $("#APELLIDO_PATERNO_TRIP").val('');
    $("#APELLIDO_MATERNO_TRIP").val('');
    $("#XID_NACIONALIDAD").val('');
    $("#DESC_NACIONALIDAD").val('');
    $("#XID_TIPO_FUNCION").val('');
    $("#DESC_TIPO_FUNCION").val('');
    $("#o_GEND_TRIPULANTE_INSPECCION_FLG_RESULT").val('');
    $("#XFECHA_APTO_MEDICO").val('');
    $("#FLG_VENCIDO_TRIPULANTE").val('');
}

function ValidaPersonal() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($("#o_GEND_TRIPULANTE_INSPECCION_FLG_RESULT").val().trim() != "true") {
        flg = false;
    }

    if (flg) {
        $("#divErrorDatosTripulante").hide();
    }
    else {
        $("#divErrorDatosTripulante").html('<strong>No se puede grabar</strong><ul id="ulListaErrorDatosTripulante"></ul>');
        errorAddMessage("divErrorDatosTripulante", "ulListaErrorDatosTripulante", "No se puede agregar al perosnal aeronautico");
    }

    return flg;

}

function _GetInfoRepresentante() {
    if (ValidaInfoRepresentante()) {
        LimpiarRepresentante();
        $.ajax({
            dataType: "json",
            url: "/InspeccionListaDSA/GetDatosRepresentante",
            data: {
                XID_TIPO_DOCUMENTO: $("#XID_TIPO_DOCUMENTO").val(),
                NUMERO_DOCUMENTO: $("#NUMERO_DOCUMENTO").val()
            },
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {

                if (!data.rpta) {
                    errorAddMessage("divErrorDatosResponsable", "ulListaErrorDatosResponsable", data.errores);
                    if (data.flg_conexion) {
                        $("#btnAddRepresentante").toggleDisable();
                    } else {
                        $("#NOMBRES_RESP").val('');
                        $("#APELLIDO_PATERNO_RESP").val('');
                        $("#APELLIDO_MATERNO_RESP").val('');
                        $("#NOMBRES_RESP").toggleEnable();
                        $("#APELLIDO_PATERNO_RESP").toggleEnable();
                        $("#APELLIDO_MATERNO_RESP").toggleEnable();
                        $("#btnAddRepresentante").toggleEnable();
                    }

                }
                else {
                    $('#NOMBRES_RESP').val(data.dato.NOMBRE);
                    $('#APELLIDO_PATERNO_RESP').val(data.dato.APELLIDO_PATERNO);
                    $('#APELLIDO_MATERNO_RESP').val(data.dato.APELLIDO_MATERNO);
                    $("#btnAddRepresentante").toggleEnable();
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
        $("#divErrorDatosResponsable").hide();
    }
    else {
        $("#divErrorDatosResponsable").html('<strong>No se puede grabar</strong><ul id="ulListaErrorDatosResponsable"></ul>');
        errorAddJS("divErrorDatosResponsable", "ulListaErrorDatosResponsable", objData)
    }

    return flg;
}

function loadRepresentante() {

    $("#gridRepresentante").html('');

    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                type: "POST",
                url: "/InspeccionListaDSA/ListarInspResponsable",
                contentType: "application/json",
                dataType: 'json'
            },
            parameterMap: function (options, operation) {
                return JSON.stringify({ Index: $('#XID_INSPECCION_LISTA_DSA').val() });
            }
        },
        schema: {
            data: "l_RESPONSABLE",
            total: "pageSize",
            type: 'json',
            model: {
                fields: {
                    XID_RESPONSABLE_INSPECCION: { type: "string" },
                    XID_TIPO_DOCUMENTO: { type: "string" },
                    //XID_CARGO: { type: "string" },
                    NOMBRES_RESP: { type: "string" },
                    APELLIDO_PATERNO_RESP: { type: "string" },
                    APELLIDO_MATERNO_RESP: { type: "string" },
                    DESC_TIPO_DOCUMENTO: { type: "string" },
                    NUMERO_DOCUMENTO: { type: "string" },
                    DESC_CARGO: { type: "string" },
                    NUMERO_TELEFONO: { type: "string" },
                    CORREO: { type: "string" }
                }
            }
        }

    });

    var grid = $("#gridRepresentante").kendoGrid({

        dataSource: dataSource,
        selectable: true,
        columns: [
            {
                field: "XID_RESPONSABLE_INSPECCION",
                title: "XID_RESPONSABLE_INSPECCION",
                hidden: true
            }, {
                field: "XID_TIPO_DOCUMENTO",
                title: "XID_TIPO_DOCUMENTO",
                hidden: true
            }, /*{
                field: "XID_CARGO",
                title: "XID_CARGO",
                hidden: true
            }, */{
                field: "NOMBRES_RESP",
                title: "NOMBRES",
                flex: 1
            }, {
                field: "APELLIDO_PATERNO_RESP",
                title: "APELLIDO PATERNO",
                flex: 1
            }, {
                field: "APELLIDO_MATERNO_RESP",
                title: "APELLIDO MATERNO",
                flex: 1
            }, {
                field: "DESC_TIPO_DOCUMENTO",
                title: "TIPO DOCUMENTO",
                flex: 1
            }, {
                field: "NUMERO_DOCUMENTO",
                title: "NUMERO DOCUMENTO",
                flex: 1
            }, {
                field: "DESC_CARGO",
                title: "CARGO",
                flex: 1
            }, {
                field: "NUMERO_TELEFONO",
                title: "NUMERO_TELEFONO",
                hidden: true
            }, {
                field: "CORREO",
                title: "CORREO",
                hidden: true
            }, {
                title: "<div align=center>ACCIONES</div>",
                template: " <div align=center> " +
                            "<a class='btn btn-primary btn-xs k-grid-EliminarRepresentante' data-toggle='tooltip' data-placement='bottom' title='Eliminar Representante'><span class='glyphicon glyphicon-trash'></span></a> " +
                            "</div>",
                width: 100
            }
        ]
    }).data("kendoGrid");

}

function LimpiarRepresentante() {

    $("#NOMBRES_RESP").val('');
    $("#APELLIDO_PATERNO_RESP").val('');
    $("#APELLIDO_MATERNO_RESP").val('');
    $("#DESC_CARGO").val('');
    //$("#XID_CARGO").data("kendoComboBox").value("");
    $("#CORREO").val('');
    $("#NUMERO_TELEFONO").val('');

}

function AddRepresentante() {
    if (ValidaRepresentante()) {

        var flg = true;
        var gridRepresentante = $("#gridRepresentante").data("kendoGrid").dataSource.data();

        $.each(gridRepresentante, function (index, item) {
            if ($.trim(item.NUMERO_DOCUMENTO) == $.trim($("#NUMERO_DOCUMENTO").val())) {
                bootbox.alert("El representante ya esta agregado");
                flg = false;
                return false;
            }

        });

        var gridPersonal = $("#gridPersonal").data("kendoGrid").dataSource.data();
        $.each(gridPersonal, function (index, item) {
            if ($.trim(item.NUMERO_DOCUMENTO) == $.trim($("#NUMERO_DOCUMENTO").val())) {
                bootbox.alert("La persona ya se encuentra agregado en la sección: Datos del Personal que atiende la inspección.");
                flg = false;
                return false;
            }
            if ($.trim(item.CORREO) == $.trim($("#CORREO").val())) {
                bootbox.alert("El correo ya se encuentra asociado a la persona con número de documento " + item.NUMERO_DOCUMENTO + " en la sección: Datos del Personal que atiende la inspección.");
                flg = false;
                return false;
            }
        });


        if (flg) {
            $("#gridRepresentante")
                        .data("kendoGrid")
                        .dataSource
                        .insert({
                            XID_RESPONSABLE_INSPECCION: "",
                            NOMBRES_RESP: $("#NOMBRES_RESP").val(),
                            APELLIDO_PATERNO_RESP: $.trim($("#APELLIDO_PATERNO_RESP").val()),
                            APELLIDO_MATERNO_RESP: $.trim($("#APELLIDO_MATERNO_RESP").val()),
                            XID_TIPO_DOCUMENTO: $.trim($("#XID_TIPO_DOCUMENTO").data("kendoComboBox").value()),
                            DESC_TIPO_DOCUMENTO: $.trim($("#XID_TIPO_DOCUMENTO").data("kendoComboBox").text()),
                            //XID_CARGO: $.trim($("#XID_CARGO").data("kendoComboBox").value()),
                            //DESC_CARGO: $.trim($("#XID_CARGO").data("kendoComboBox").text()),
                            DESC_CARGO: $("#DESC_CARGO").val(),
                            NUMERO_DOCUMENTO: $.trim($("#NUMERO_DOCUMENTO").val()),
                            NUMERO_TELEFONO: $("#NUMERO_TELEFONO").val(),
                            CORREO: $("#CORREO").val()
                        });
            LimpiarRepresentante();
            $("#XID_TIPO_DOCUMENTO").data("kendoComboBox").value("");
            $("#NUMERO_DOCUMENTO").val("");
            $("#NOMBRES_RESP").toggleDisable();
            $("#APELLIDO_PATERNO_RESP").toggleDisable();
            $("#APELLIDO_MATERNO_RESP").toggleDisable();
            $("#btnAddRepresentante").toggleDisable();
        }
    }
}

function ValidaRepresentante() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    var regex = /[\w-\.]{2,}@([\w-]{2,}\.)*([\w-]{2,}\.)[\w-]{2,4}/;

    if ($("#XID_TIPO_DOCUMENTO").data("kendoComboBox").value() == null || $("#XID_TIPO_DOCUMENTO").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="XID_TIPO_DOCUMENTO_listbox"]').parents("span").addClass("valError");
        objData.push({ "XID_TIPO_DOCUMENTO": [{ ErrorMessage: "Debe seleccionar un tipo de documento" }] })
    }
    if ($("#NUMERO_DOCUMENTO").val().trim() == "") {
        flg = false;
        objData.push({ "NUMERO_DOCUMENTO": [{ ErrorMessage: "Debe ingresar el número de documento" }] })
    }

    /*if ($("#XID_CARGO").data("kendoComboBox").value() == null || $("#XID_CARGO").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="XID_CARGO_listbox"]').parents("span").addClass("valError");
        objData.push({ "XID_CARGO": [{ ErrorMessage: "Debe seleccionar un cargo" }] })
    }*/

    if ($("#DESC_CARGO").val().trim() == "") {
        flg = false;
        objData.push({ "DESC_CARGO": [{ ErrorMessage: "Debe ingresar el cargo" }] })
    }

    if (!regex.test($('#CORREO').val().trim())) {
        flg = false;
        objData.push({ "CORREO": [{ ErrorMessage: "Debe ingresar un correo válido" }] })
    }

    //if ($("#NUMERO_TELEFONO").val().trim() == "") {
    //    flg = false;
    //    objData.push({ "NUMERO_TELEFONO": [{ ErrorMessage: "Debe ingresar el número de telefono" }] })
    //}

    if ($("#NOMBRES_RESP").val().trim() == "") {
        flg = false;
        objData.push({ "NOMBRES_RESP": [{ ErrorMessage: "Debe ingresar el nombre" }] })
    }

    if ($("#APELLIDO_PATERNO_RESP").val().trim() == "") {
        flg = false;
        objData.push({ "APELLIDO_PATERNO_RESP": [{ ErrorMessage: "Debe ingresar el apellido paterno" }] })
    }

    if (flg) {
        $("#divErrorDatosResponsable").hide();
    }
    else {
        $("#divErrorDatosResponsable").html('<strong>No se puede grabar</strong><ul id="ulListaErrorDatosResponsable"></ul>');
        errorAddJS("divErrorDatosResponsable", "ulListaErrorDatosResponsable", objData)
    }

    return flg;

}

function _GetInfoPersonalInsp() {
    if (ValidaInfoPersonalInsp()) {
        LimpiarPersonalInsp();
        $.ajax({
            dataType: "json",
            url: "/InspeccionListaDSA/GetDatosRepresentante",
            data: {
                XID_TIPO_DOCUMENTO: $("#XID_TIPO_DOCUMENTO_PER").val(),
                NUMERO_DOCUMENTO: $("#NUMERO_DOCUMENTO_PER").val()
            },
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {

                if (!data.rpta) {
                    errorAddMessage("divErrorDatosPersonal", "ulListaErrorDatosPersonal", data.errores);
                    if (data.flg_conexion) {
                        $("#btnAddPersonalInsp").toggleDisable();
                    } else {
                        $("#NOMBRES_PER").val('');
                        $("#APELLIDO_PATERNO_PER").val('');
                        $("#APELLIDO_MATERNO_PER").val('');
                        $("#NOMBRES_PER").toggleEnable();
                        $("#APELLIDO_PATERNO_PER").toggleEnable();
                        $("#APELLIDO_MATERNO_PER").toggleEnable();
                        $("#btnAddPersonalInsp").toggleEnable();
                    }

                }
                else {
                    $('#NOMBRES_PER').val(data.dato.NOMBRE);
                    $('#APELLIDO_PATERNO_PER').val(data.dato.APELLIDO_PATERNO);
                    $('#APELLIDO_MATERNO_PER').val(data.dato.APELLIDO_MATERNO);
                    $("#btnAddPersonalInsp").toggleEnable();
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

function ValidaInfoPersonalInsp() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;


    if ($("#XID_TIPO_DOCUMENTO_PER").data("kendoComboBox").value() == null || $("#XID_TIPO_DOCUMENTO_PER").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="XID_TIPO_DOCUMENTO_PER_listbox"]').parents("span").addClass("valError");
        objData.push({ "XID_TIPO_DOCUMENTO_PER": [{ ErrorMessage: "Debe seleccionar un tipo de documento" }] })
    }
    if ($("#NUMERO_DOCUMENTO_PER").val().trim() == "") {
        flg = false;
        objData.push({ "NUMERO_DOCUMENTO_PER": [{ ErrorMessage: "Debe ingresar el número de documento" }] })
    }

    if (flg) {
        $("#divErrorDatosPersonal").hide();
    }
    else {
        $("#divErrorDatosPersonal").html('<strong>No se puede grabar</strong><ul id="ulListaErrorDatosPersonal"></ul>');
        errorAddJS("divErrorDatosPersonal", "ulListaErrorDatosPersonal", objData)
    }

    return flg;
}


function LimpiarPersonalInsp() {

    $("#NOMBRES_PER").val('');
    $("#APELLIDO_PATERNO_PER").val('');
    $("#APELLIDO_MATERNO_PER").val('');
    $("#DESC_CARGO_PER").val('');
    $("#CORREO_PER").val('');

}

function loadPersonal() {

    $("#gridPersonal").html('');

    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                type: "POST",
                url: "/InspeccionListaDSA/ListarPersonal",
                contentType: "application/json",
                dataType: 'json'
            },
            parameterMap: function (options, operation) {
                return JSON.stringify({ Index: $('#XID_INSPECCION_LISTA_DSA').val() });
            }
        },
        schema: {
            data: "l_PERSONAL",
            total: "pageSize",
            type: 'json',
            model: {
                fields: {
                    XID_PERSONAL_INSPECCION: { type: "string" },
                    XID_TIPO_DOCUMENTO: { type: "string" },
                    NOMBRES: { type: "string" },
                    APELLIDO_PATERNO: { type: "string" },
                    APELLIDO_MATERNO: { type: "string" },
                    DESC_TIPO_DOCUMENTO: { type: "string" },
                    NUMERO_DOCUMENTO: { type: "string" },
                    DESC_CARGO: { type: "string" },
                    CORREO: { type: "string" }
                }
            }
        }

    });

    var grid = $("#gridPersonal").kendoGrid({

        dataSource: dataSource,
        selectable: true,
        columns: [
            {
                field: "XID_PERSONAL_INSPECCION",
                title: "XID_PERSONAL_INSPECCION",
                hidden: true
            }, {
                field: "XID_TIPO_DOCUMENTO",
                title: "XID_TIPO_DOCUMENTO",
                hidden: true
            }, {
                field: "NOMBRES",
                title: "NOMBRES",
                flex: 1
            }, {
                field: "APELLIDO_PATERNO",
                title: "APELLIDO PATERNO",
                flex: 1
            }, {
                field: "APELLIDO_MATERNO",
                title: "APELLIDO MATERNO",
                flex: 1
            }, {
                field: "DESC_TIPO_DOCUMENTO",
                title: "TIPO DOCUMENTO",
                flex: 1
            }, {
                field: "NUMERO_DOCUMENTO",
                title: "NRO DOCUMENTO",
                flex: 1
            }, {
                field: "DESC_CARGO",
                title: "CARGO",
                flex: 1
            }, {
                field: "CORREO",
                title: "CORREO",
                hidden: true
            }, {
                title: "<div align=center>ACCIONES</div>",
                template: " <div align=center> " +
                            "<a class='btn btn-primary btn-xs k-grid-EliminarPersonalInsp' data-toggle='tooltip' data-placement='bottom' title='Eliminar Personal'><span class='glyphicon glyphicon-trash'></span></a> " +
                            "</div>",
                width: 100
            }
        ]
    }).data("kendoGrid");

}


function AddPersonalInsp() {
    if (ValidaPersonalInsp()) {

        var flg = true;

        var gridPersonal = $("#gridPersonal").data("kendoGrid").dataSource.data();
        $.each(gridPersonal, function (index, item) {
            if ($.trim(item.NUMERO_DOCUMENTO) == $.trim($("#NUMERO_DOCUMENTO_PER").val())) {
                bootbox.alert("El personal ya esta agregado");
                flg = false;
                return false;
            }
        });


        var gridRepresentante = $("#gridRepresentante").data("kendoGrid").dataSource.data();
        $.each(gridRepresentante, function (index, item) {
            if ($.trim(item.NUMERO_DOCUMENTO) == $.trim($("#NUMERO_DOCUMENTO_PER").val())) {
                bootbox.alert("La persona ya se encuentra agregado en la sección: Datos del Jefe de Operaciones y/o responsable por cada área / especialidad verificada.");
                flg = false;
                return false;
            }
            if ($.trim(item.CORREO) == $.trim($("#CORREO_PER").val())) {
                bootbox.alert("El correo ya se encuentra asociado a la persona con número de documento " + item.NUMERO_DOCUMENTO + " en la sección: Datos del Jefe de Operaciones y/o responsable por cada área / especialidad verificada.");
                flg = false;
                return false;
            }

        });


        if (flg) {
            $("#gridPersonal")
                        .data("kendoGrid")
                        .dataSource
                        .insert({
                            XID_PERSONAL_INSPECCION: "",
                            NOMBRES: $("#NOMBRES_PER").val(),
                            APELLIDO_PATERNO: $.trim($("#APELLIDO_PATERNO_PER").val()),
                            APELLIDO_MATERNO: $.trim($("#APELLIDO_MATERNO_PER").val()),
                            XID_TIPO_DOCUMENTO: $.trim($("#XID_TIPO_DOCUMENTO_PER").data("kendoComboBox").value()),
                            DESC_TIPO_DOCUMENTO: $.trim($("#XID_TIPO_DOCUMENTO_PER").data("kendoComboBox").text()),
                            NUMERO_DOCUMENTO: $.trim($("#NUMERO_DOCUMENTO_PER").val()),
                            DESC_CARGO: $.trim($("#DESC_CARGO_PER").val()),
                            CORREO: $("#CORREO_PER").val()
                        });
            LimpiarPersonalInsp();
            $("#XID_TIPO_DOCUMENTO_PER").data("kendoComboBox").value("");
            $("#NUMERO_DOCUMENTO_PER").val("");
            $("#NOMBRES_PER").toggleDisable();
            $("#APELLIDO_PATERNO_PER").toggleDisable();
            $("#APELLIDO_MATERNO_PER").toggleDisable();
            $("#btnAddPersonal").toggleDisable();
        }
    }
}

function ValidaPersonalInsp() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    var regex = /[\w-\.]{2,}@([\w-]{2,}\.)*([\w-]{2,}\.)[\w-]{2,4}/;

    if ($("#XID_TIPO_DOCUMENTO_PER").data("kendoComboBox").value() == null || $("#XID_TIPO_DOCUMENTO_PER").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="XID_TIPO_DOCUMENTO_PER_listbox"]').parents("span").addClass("valError");
        objData.push({ "XID_TIPO_DOCUMENTO_PER": [{ ErrorMessage: "Debe seleccionar un tipo de documento" }] })
    }
    if ($("#NUMERO_DOCUMENTO_PER").val().trim() == "") {
        flg = false;
        objData.push({ "NUMERO_DOCUMENTO_PER": [{ ErrorMessage: "Debe ingresar el número de documento" }] })
    }

    if ($("#DESC_CARGO_PER").val().trim() == "") {
        flg = false;
        objData.push({ "DESC_CARGO_PER": [{ ErrorMessage: "Debe ingresar el cargo" }] })
    }

    if (!regex.test($('#CORREO_PER').val().trim())) {
        flg = false;
        objData.push({ "CORREO_PER": [{ ErrorMessage: "Debe ingresar un correo válido" }] })
    }

    if ($("#NOMBRES_PER").val().trim() == "") {
        flg = false;
        objData.push({ "NOMBRES_PER": [{ ErrorMessage: "Debe ingresar el nombre" }] })
    }

    if ($("#APELLIDO_PATERNO_PER").val().trim() == "") {
        flg = false;
        objData.push({ "APELLIDO_PATERNO_PER": [{ ErrorMessage: "Debe ingresar el apellido paterno" }] })
    }

    if (flg) {
        $("#divErrorDatosPersonal").hide();
    }
    else {
        $("#divErrorDatosPersonal").html('<strong>No se puede grabar</strong><ul id="ulListaErrorDatosPersonal"></ul>');
        errorAddJS("divErrorDatosPersonal", "ulListaErrorDatosPersonal", objData)
    }

    return flg;

}

function loadDiscrepancia() {

    $("#gridDiscrepancia").html('');

    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                type: "POST",
                url: "/InspeccionListaDSA/ListarDiscrepancias",
                contentType: "application/json",
                dataType: 'json'
            },
            parameterMap: function (options, operation) {
                return JSON.stringify({ Index: $('#XID_INSPECCION').val() });
            }
        },
        schema: {
            data: "l_Discrepancias",
            total: "pageSize",
            type: 'json',
            model: {
                id: "XDISCREPANCIA",
                fields: {
                    XDISCREPANCIA: { editable: false, nullable: true }
                }
            }
        }

    });



    var grid = $("#gridDiscrepancia").kendoGrid({
        resizable: true,
        dataSource: dataSource,
        //selectable: true,
        columns: [
            {
                title: "<input type='checkbox' class='selectAll' />",
                width: 8,
                //template: "<input type='checkbox' class='checkbox' />",
                template: "#if (XVALIDA_LEVANTAMIENTO == 0 ) {# <input type='checkbox' class='checkbox' /> #} # "
            }, {
                field: "XDISCREPANCIA",
                title: "ID_DISCREPANCIA",
                hidden: true
            }, {
                field: "XESTADO_DISCREPANCIA_DS",
                title: "ID_ESTADO_DISCREPANCIA_DS",
                hidden: true
            }, {
                field: "XDISCREP_CRI_COORDI_DS",
                title: "XDISCREP_CRI_COORDI_DS",
                hidden: true
            }, {
                field: "DOCUMENTO_SUSTENTO",
                title: "DOCUMENTO_SUSTENTO",
                hidden: true
            }, {
                field: "ORDEN",
                width: 10,
                title: "Nº"
            }, {
                field: "OBSERVACION_RESUMEN",
                width: 200,
                title: "DISCREPANCIA",
                attributes: {
                    style: "text-align: justify; font-size: 10px"
                }
            }, {
                field: "DESCRIPCION_ESTADO_DISC",
                width: 80,
                title: "ESTADO",
                attributes: {
                    style: "text-align: justify; font-size: 10px"
                }
            }, {
                field: "XFECHA_VENCIMIENTO",
                title: "VENCE",
                width: 30,
                attributes: {
                    style: "text-align: justify; font-size: 10px"
                }
            }, {
                field: "DESCRIPCION_CRIPTICIDAD",
                width: 40,
                title: "CRITICIDAD"
            }, {
                field: "XVALIDA_LEVANTAMIENTO",
                hidden: true
            }, {
                field: "XVALIDA_VENCIMIENTO",
                hidden: true
            }, {
                field: "XVALIDA_ESTADO",
                hidden: true
            }, {
                field: "XVALIDA_DISCREPANCIA",
                hidden: true
            }, {
                field: "XID_INSPECCION_LISTA_DSA",
                hidden: true
            }, {
                field: "ID_CONTENIDO_LISTA_DSA",
                hidden: true
            }/*, {
                title: "<div align=center>ACCIONES</div>",
                //template: "#if (XVALIDA_DISCREPANCIA == 0 && XVALIDA_ESTADO == 0) {# <a class='btn btn-primary btn-xs k-grid-EliminarDiscrepancia' data-toggle='tooltip' data-placement='bottom' title='Eliminar Personal'><span class='glyphicon glyphicon-trash'></span></a> #} # ",
                template: " <div align=center> " +
                            "#if (XVALIDA_DISCREPANCIA == 0 && XVALIDA_ESTADO == 0) {# <a class='btn btn-primary btn-xs k-grid-EliminarDiscrepancia' data-toggle='tooltip' data-placement='bottom' title='Eliminar Discrepancia'><span class='glyphicon glyphicon-trash'></span></a> #} # " +
                            "</div>",
                width: 50
            }*/
        ]
    }).data("kendoGrid");

    grid.table.on("change", ".checkbox", selectRow);

    $(".selectAll").click(function () {
        grid.refresh();
        var checkbox = $(this);
        checkAllCheck(checkbox);

    });


}

var checkedIds = {};

function selectRow() {
    var checked = this.checked,
    row = $(this).closest("tr"),
    grid = $("#gridDiscrepancia").data("kendoGrid"),
    dataItem = grid.dataItem(row);


    if (checked) {
        //-select the row
        row.addClass("k-state-selected");
        checkedIds[dataItem.id] = {
            "XDISCREPANCIA": dataItem.XDISCREPANCIA,
            "XESTADO_DISCREPANCIA_DS": dataItem.XESTADO_DISCREPANCIA_DS,
            "XDISCREP_CRI_COORDI_DS": dataItem.XDISCREP_CRI_COORDI_DS,
            "DESCRIPCION_ESTADO_DISC": dataItem.DESCRIPCION_ESTADO_DISC,
            "ORDEN": dataItem.ORDEN,
            "XFECHA_VENCIMIENTO": dataItem.XFECHA_VENCIMIENTO,
            "DESCRIPCION_CRIPTICIDAD": dataItem.DESCRIPCION_CRIPTICIDAD,
            "DOCUMENTO_SUSTENTO": dataItem.DOCUMENTO_SUSTENTO,
            "OBSERVACION_DISC": dataItem.OBSERVACION_DISC,
            "XVALIDA_LEVANTAMIENTO": dataItem.XVALIDA_LEVANTAMIENTO,
            "XVALIDA_VENCIMIENTO": dataItem.XVALIDA_VENCIMIENTO,
            "XID_INSPECCION_LISTA_DSA": dataItem.XID_INSPECCION_LISTA_DSA,
            "ID_CONTENIDO_LISTA_DSA": dataItem.ID_CONTENIDO_LISTA_DSA
        };
        //console.log(checkedIds);
    } else {
        //-remove selection
        delete checkedIds[dataItem.id];
        row.removeClass("k-state-selected");
        //console.log(checkedIds);
    }
}

function checkAllCheck(ele) {
    //console.log(ele);
    var grid = $('#gridDiscrepancia').data('kendoGrid');
    grid.table.find("tr")
                .find("td:first input")
                .attr("checked", ele.is(":checked"))
                .trigger("change")
    ;
}

function LimpiarChecks() {
    checkedIds = {};
    $(".k-state-selected input[type=checkbox]").each(function () {
        if (typeof this.checked != "undefined") {
            if (this.checked) {
                this.checked = false;
            }
        }
    });

    $(".k-state-selected").removeClass("k-state-selected");

}

//Function valida datos generales
function validGeneral() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    var flag_lugar = $("#FLG_LUGAR").val();
    var tipo_lugar = $("#ID_TIPO_LUGAR").data("kendoComboBox").value();
    var FechaInspeccion = isDate($("#FECHA_INSPECCION").val());

    //console.log(flag_lugar);

    if (FechaInspeccion == false) {
        flg = false;
        $("#FECHA_INSPECCION").parents("span").addClass("valError");
        objData.push({ "FECHA_INSPECCION": [{ ErrorMessage: "Debe ingresar una fecha de inspección válida" }] });
        $("#FECHA_INSPECCION").focus();
    }

    if ($("#NUMERO_OI").val().trim() == "") {
        flg = false;
        objData.push({ "NUMERO_OI": [{ ErrorMessage: "Debe ingresar el número de la Orden de Inspección" }] })
        $("#NUMERO_OI").focus();
    }

    if ($("#ID_INSPECTOR_REGISTRA").data("kendoComboBox").value() == null || $("#ID_INSPECTOR_REGISTRA").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="ID_INSPECTOR_REGISTRA_listbox"]').parents("span").addClass("valError");
        objData.push({ "ID_INSPECTOR_REGISTRA": [{ ErrorMessage: "Debe seleccionar inspector que registra la inspección" }] });
        $("#ID_INSPECTOR_REGISTRA").data("kendoComboBox").focus();
    }

    if ($("#ID_TIPO_LUGAR").data("kendoComboBox").value() == null || $("#ID_TIPO_LUGAR").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="ID_TIPO_LUGAR_listbox"]').parents("span").addClass("valError");
        objData.push({ "ID_TIPO_LUGAR": [{ ErrorMessage: "Debe seleccionar el tipo lugar" }] });
        $("#ID_TIPO_LUGAR").data("kendoComboBox").focus();
    }
    else {
        if (flag_lugar == "True") {
            if (tipo_lugar == 883) {

                if ($("#ID_AERODROMO_INICIO").data("kendoComboBox").value() == null || $("#ID_AERODROMO_INICIO").data("kendoComboBox").value() == "") {
                    flg = false;
                    $('[aria-owns="ID_AERODROMO_INICIO_listbox"]').parents("span").addClass("valError");
                    objData.push({ "ID_AERODROMO_INICIO": [{ ErrorMessage: "Debe seleccionar el aerodromo inicio" }] });
                    $("#ID_AERODROMO_INICIO").data("kendoComboBox").focus();
                }
                if ($("#ID_AERODROMO_FIN").data("kendoComboBox").value() == null || $("#ID_AERODROMO_FIN").data("kendoComboBox").value() == "") {
                    flg = false;
                    $('[aria-owns="ID_AERODROMO_FIN_listbox"]').parents("span").addClass("valError");
                    objData.push({ "ID_AERODROMO_FIN": [{ ErrorMessage: "Debe seleccionar el aerodromo fin" }] });
                    $("#ID_AERODROMO_FIN").data("kendoComboBox").focus();
                }
            }
            else if (tipo_lugar == 941) {
                if ($("#XPAIS").data("kendoComboBox").value() == null || $("#XPAIS").data("kendoComboBox").value() == "") {
                    flg = false;
                    $('[aria-owns="XPAIS_listbox"]').parents("span").addClass("valError");
                    objData.push({ "XPAIS": [{ ErrorMessage: "Debe seleccionar el pais" }] });
                    $("#XPAIS").data("kendoComboBox").focus();
                }
                if ($("#XCIUDAD").data("kendoComboBox").value() == null || $("#XCIUDAD").data("kendoComboBox").value() == "") {
                    flg = false;
                    $('[aria-owns="XCIUDAD_listbox"]').parents("span").addClass("valError");
                    objData.push({ "XCIUDAD": [{ ErrorMessage: "Debe seleccionar la ciudad" }] });
                    $("#XCIUDAD").data("kendoComboBox").focus();
                }
            }
            else if (tipo_lugar == 901) {
                if ($("#ID_HELIPUERTO_INICIO").data("kendoComboBox").value() == null || $("#ID_HELIPUERTO_INICIO").data("kendoComboBox").value() == "") {
                    flg = false;
                    $('[aria-owns="ID_HELIPUERTO_INICIO_listbox"]').parents("span").addClass("valError");
                    objData.push({ "ID_HELIPUERTO_INICIO": [{ ErrorMessage: "Debe seleccionar el helipuerto de inicio" }] });
                    $("#ID_HELIPUERTO_INICIO").data("kendoComboBox").focus();
                }
                if ($("#ID_HELIPUERTO_FIN").data("kendoComboBox").value() == null || $("#ID_HELIPUERTO_FIN").data("kendoComboBox").value() == "") {
                    flg = false;
                    $('[aria-owns="ID_HELIPUERTO_FIN_listbox"]').parents("span").addClass("valError");
                    objData.push({ "ID_HELIPUERTO_FIN": [{ ErrorMessage: "Debe seleccionar el helipuerto de fin" }] });
                    $("#ID_HELIPUERTO_FIN").data("kendoComboBox").focus();
                }
            }
            else if (tipo_lugar == 902) {
                if ($("#XDEPARTAMENTO").data("kendoComboBox").value() == null || $("#XDEPARTAMENTO").data("kendoComboBox").value() == "") {
                    flg = false;
                    $('[aria-owns="XDEPARTAMENTO_listbox"]').parents("span").addClass("valError");
                    objData.push({ "XDEPARTAMENTO": [{ ErrorMessage: "Debe seleccionar el departamento" }] });
                    $("#XDEPARTAMENTO").data("kendoComboBox").focus();
                }
                if ($("#XPROVINCIA").data("kendoComboBox").value() == null || $("#XPROVINCIA").data("kendoComboBox").value() == "") {
                    flg = false;
                    $('[aria-owns="XPROVINCIA_listbox"]').parents("span").addClass("valError");
                    objData.push({ "XPROVINCIA": [{ ErrorMessage: "Debe seleccionar la provincia" }] });
                    $("#XPROVINCIA").data("kendoComboBox").focus();
                }
                if ($("#XDISTRITO").data("kendoComboBox").value() == null || $("#XDISTRITO").data("kendoComboBox").value() == "") {
                    flg = false;
                    $('[aria-owns="XDISTRITO_listbox"]').parents("span").addClass("valError");
                    objData.push({ "XDISTRITO": [{ ErrorMessage: "Debe seleccionar el distrito" }] });
                    $("#XDISTRITO").data("kendoComboBox").focus();
                }
            }


        }
        else {
            if (tipo_lugar == 883) {

                if ($("#ID_AERODROMO_INICIO").data("kendoComboBox").value() == null || $("#ID_AERODROMO_INICIO").data("kendoComboBox").value() == "") {
                    flg = false;
                    $('[aria-owns="ID_AERODROMO_INICIO_listbox"]').parents("span").addClass("valError");
                    objData.push({ "ID_AERODROMO_INICIO": [{ ErrorMessage: "Debe seleccionar el aerodromo inicio" }] });
                    $("#ID_AERODROMO_INICIO").data("kendoComboBox").focus();
                }
            }
            else if (tipo_lugar == 941) {
                if ($("#XPAIS").data("kendoComboBox").value() == null || $("#XPAIS").data("kendoComboBox").value() == "") {
                    flg = false;
                    $('[aria-owns="XPAIS_listbox"]').parents("span").addClass("valError");
                    objData.push({ "XPAIS": [{ ErrorMessage: "Debe seleccionar el pais" }] });
                    $("#XPAIS").data("kendoComboBox").focus();
                }
                if ($("#XCIUDAD").data("kendoComboBox").value() == null || $("#XCIUDAD").data("kendoComboBox").value() == "") {
                    flg = false;
                    $('[aria-owns="XCIUDAD_listbox"]').parents("span").addClass("valError");
                    objData.push({ "XCIUDAD": [{ ErrorMessage: "Debe seleccionar la ciudad" }] });
                    $("#XCIUDAD").data("kendoComboBox").focus();
                }
            }
            else if (tipo_lugar == 901) {
                if ($("#ID_HELIPUERTO_INICIO").data("kendoComboBox").value() == null || $("#ID_HELIPUERTO_INICIO").data("kendoComboBox").value() == "") {
                    flg = false;
                    $('[aria-owns="ID_HELIPUERTO_INICIO_listbox"]').parents("span").addClass("valError");
                    objData.push({ "ID_HELIPUERTO_INICIO": [{ ErrorMessage: "Debe seleccionar el helipuerto de inicio" }] });
                    $("#ID_HELIPUERTO_INICIO").data("kendoComboBox").focus();
                }
            }
            else if (tipo_lugar == 902) {
                if ($("#XDEPARTAMENTO").data("kendoComboBox").value() == null || $("#XDEPARTAMENTO").data("kendoComboBox").value() == "") {
                    flg = false;
                    $('[aria-owns="XDEPARTAMENTO_listbox"]').parents("span").addClass("valError");
                    objData.push({ "XDEPARTAMENTO": [{ ErrorMessage: "Debe seleccionar el departamento" }] });
                    $("#XDEPARTAMENTO").data("kendoComboBox").focus();
                }
                if ($("#XPROVINCIA").data("kendoComboBox").value() == null || $("#XPROVINCIA").data("kendoComboBox").value() == "") {
                    flg = false;
                    $('[aria-owns="XPROVINCIA_listbox"]').parents("span").addClass("valError");
                    objData.push({ "XPROVINCIA": [{ ErrorMessage: "Debe seleccionar la provincia" }] });
                    $("#XPROVINCIA").data("kendoComboBox").focus();
                }
                if ($("#XDISTRITO").data("kendoComboBox").value() == null || $("#XDISTRITO").data("kendoComboBox").value() == "") {
                    flg = false;
                    $('[aria-owns="XDISTRITO_listbox"]').parents("span").addClass("valError");
                    objData.push({ "XDISTRITO": [{ ErrorMessage: "Debe seleccionar el distrito" }] });
                    $("#XDISTRITO").data("kendoComboBox").focus();
                }
            }
        }
    }
    
    if ($("#NRO_PERSONAL").val().trim() == "") {
        flg = false;
        objData.push({ "NRO_PERSONAL": [{ ErrorMessage: "Debe ingresar el número de personal asignado" }] })
        $("#NRO_PERSONAL").focus();
    }

    if ($("#ID_TIPO_MODALIDAD").data("kendoComboBox").value() == null || $("#ID_TIPO_MODALIDAD").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="ID_TIPO_MODALIDAD_listbox"]').parents("span").addClass("valError");
        objData.push({ "ID_TIPO_MODALIDAD": [{ ErrorMessage: "Debe seleccionar la modalidad" }] });
        $("#ID_TIPO_MODALIDAD").data("kendoComboBox").focus();
    }
    /*
    if ($("#ID_TIPO_ENTREVISTA").data("kendoComboBox").value() == null || $("#ID_TIPO_ENTREVISTA").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="ID_TIPO_ENTREVISTA_listbox"]').parents("span").addClass("valError");
        objData.push({ "ID_TIPO_ENTREVISTA": [{ ErrorMessage: "Debe seleccionar el tipo de entrevista" }] });
        $("#ID_TIPO_ENTREVISTA").data("kendoComboBox").focus();
    }
    */
    if (flg) {
        $("#divErrorDatosInspeccion").hide();
    }
    else {
        $("#divErrorDatosInspeccion").html('<strong>No se puede grabar</strong><ul id="ulListaErrorDatosInspeccion"></ul>');
        errorAddJS("divErrorDatosInspeccion", "ulListaErrorDatosInspeccion", objData)
    }



    return flg;
}


function validMatricula() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    var cant_matricula = $("#XID_AERONAVE_PA").length;

    if (cant_matricula > 0) {

        if ($("#XID_AERONAVE_PA").data("kendoComboBox").value() == null || $("#XID_AERONAVE_PA").data("kendoComboBox").value() == "") {
            flg = false;
            $('[aria-owns="XID_AERONAVE_PA_listbox"]').parents("span").addClass("valError");
            objData.push({ "XID_AERONAVE_PA": [{ ErrorMessage: "Debe seleccionar la matricula" }] });
            $("#XID_AERONAVE_PA").data("kendoComboBox").focus();
        }
        /*if ($("#o_GENM_INSPECCION_AERONAVE_FLG_RESULT").val() == "false") {
            flg = false;
            $('[aria-owns="XID_AERONAVE_PA_listbox"]').parents("span").addClass("valError");
            objData.push({ "XID_AERONAVE_PA": [{ ErrorMessage: "El certificado de aeronavegavilidad de la matricula esta vencido" }] });
            $("#XID_AERONAVE_PA").data("kendoComboBox").focus();
        }*/

    }


    if (flg) {
        $("#divErrorDatosAeronave").hide();
    }
    else {
        $("#divErrorDatosAeronave").html('<strong>No se puede grabar</strong><ul id="ulListaErrorDatosAeronave"></ul>');
        errorAddJS("divErrorDatosAeronave", "ulListaErrorDatosAeronave", objData)
    }



    return flg;
}

function validPersonalAeronautico() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    var cant_pa = $("#XID_TIPO_LICENCIA").length;

    if (cant_pa > 0) {

        var count_grid_pa = $("#gridPersonalAeronautico").data("kendoGrid").dataSource.view().length;

        if (count_grid_pa == 0) {
            flg = false;
            $("#btnSearchPersonal").removeClass("valError").addClass("valError");
            $("#btnSearchPersonal").focus();
            errorAddMessage("divErrorDatosTripulante", "ulListaErrorDatosTripulante", "Debe agregar a la tabla al menos un personal aeronautico");
        }
    }

    return flg;
}

function validRepresentante() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    var cant_re = $("#XID_TIPO_DOCUMENTO").length;

    if (cant_re > 0) {

        var count_grid_re = $("#gridRepresentante").data("kendoGrid").dataSource.view().length;

        if (count_grid_re == 0) {
            flg = false;
            $("#btnSearchRepresentante").removeClass("valError").addClass("valError");
            $("#btnSearchRepresentante").focus();
            errorAddMessage("divErrorDatosResponsable", "ulListaErrorDatosResponsable", "Debe agregar a la tabla al menos un representante");
        }
    }

    return flg;
}

function validPersonal() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    var cant_re = $("#XID_TIPO_DOCUMENTO_PER").length;

    if (cant_re > 0) {

        var count_grid_re = $("#gridPersonal").data("kendoGrid").dataSource.view().length;

        if (count_grid_re == 0) {
            flg = false;
            $("#btnSearchPersonalInsp").removeClass("valError").addClass("valError");
            $("#btnSearchPersonalInsp").focus();
            errorAddMessage("divErrorDatosPersonal", "ulListaErrorDatosPersonal", "Debe agregar a la tabla al menos un personal");
        }
    }

    return flg;
}

function validaContenido() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;
    var panel = "";

    $('#accordion .listapanel').each(function (idx, el) {


        /*console.log(
            'El elemento ' + idx +
            'contiene el siguiente HTML: ' +
            $(el).html() );*/
        panel = $(this).attr("id");


        var flagfila = true;

        $("#accordion tr.fila_" + panel).each(function (index, element) {
            //console.log("fila_" + panel);

            var ident = $(this).attr("identificador");

            var Item = $(element).find("td").eq(1).html();
            //console.log(Item);
            //console.log(ident);

            if ($(element).find("#cmbListaResutado_" + ident).val() == "0" || $(element).find("#cmbListaResutado_" + ident).val() == "") {
                flg = false;
                flagfila = false;
                errorObject("cmbListaResutado_" + ident);
                $("#cmbListaResutado_" + ident).focus();
                //console.log(panel);

            } else {
                //console.log($(element).find("#cmbListaResutado_" + ident).val());
                var text = $(element).find("#OBSERVACION_" + ident).val();
                var cmblist = $(element).find("#cmbListaResutado_" + ident).val();
                if ($.trim(text) == "" && cmblist == "2") {
                    flg = false;
                    flagfila = false;
                    errorObject("OBSERVACION_" + ident);
                    $("#OBSERVACION_" + ident).focus();
                }
            }

            if (!flagfila) {
                objData.push({ "cmbListaResutado_": [{ ErrorMessage: "Debe seleccionar todas las opciones de la Lista de Verificación: " + panel }] })
                flagfila = true;
            }


        });



        //$('#'+panel).show();
        //$(".listapanel").removeClass("class");
        //$("#" + panel + ".collapse").collapse()
        //$("#" + panel).find('.listapanel').toggle();


        //console.log(panel);
        //objData.push({ "cmbListaResutado_": [{ ErrorMessage: "Debe seleccionar todas las opciones de la Lista de Verificación: " + panel }] })
        //errorAddMessage("divErrorContenido", "ulListaErrorContenido", "Debe seleccionar todas las opciones de la Lista de Verificación: " + panel);
        //return flg;

    });

    //console.log(flg);


    if (flg) {
        //console.log('1');
        $("#divErrorContenido").hide();
    }
    else {
        $("#divErrorContenido").html('<strong>No se puede grabar</strong><ul id="ulListaErrorContenido"></ul>');
        errorAddJS("divErrorContenido", "ulListaErrorContenido", objData)
        //errorAddMessage("divErrorContenido", "ulListaErrorContenido", "Debe seleccionar todas las opciones de la Lista de Verificación: " + panel);
    }



    //console.log(flg+'aa');
    return flg;
}

function validAuditado() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($("#cmbInspeccionado").data("kendoComboBox").value() == null || $("#cmbInspeccionado").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="cmbInspeccionado_listbox"]').parents("span").addClass("valError");
        objData.push({ "cmbInspeccionado": [{ ErrorMessage: "Debe seleccionar al menos un inspeccionado" }] });
        $("#cmbInspeccionado").data("kendoComboBox").focus();
    }
    if ($("#l_Correo_Idx").data("kendoMultiSelect").value() == null || $("#l_Correo_Idx").data("kendoMultiSelect").value() == "") {
        flg = false;
        $('[aria-owns="l_Correo_Idx_taglist l_Correo_Idx_listbox"]').parent("div").addClass("valError");
        objData.push({ "l_Correo_Idx": [{ ErrorMessage: "Debe seleccionar al menos un correo" }] })
    }

    if (flg) {
        $("#divErrorInspeccionado").hide();
    }
    else {
        $("#divErrorInspeccionado").html('<strong>No se puede grabar</strong><ul id="ulListaErrorInspeccionado"></ul>');
        errorAddJS("divErrorInspeccionado", "ulListaErrorInspeccionado", objData)
    }
    return flg;
}

function saveComboGeneral() {

    var datoflag = false;

    var T_GENM_INSPECCION_LISTA_DSA = {
        XID_INSPECCION_LISTA_DSA: $("#XID_INSPECCION_LISTA_DSA").val(),
        XID_LISTA_VERIFICACION_DSA: $("#XID_LISTA_VERIFICACION_DSA").val(),
        XID_ACTIVIDAD_DS: $("#XID_ACTIVIDAD_DS").val(),
        //
        XID_PERSONA_JURIDICA: $("#o_T_GEND_ACTIVIDAD_DS_XID_PERSONA_JURIDICA").val(),
        ID_GIRO: $("#ID_GIRO").val(),
        ID_HABILITACION: $("#ID_HABILITACION").val(),
        ID_TIPO_INSPECCION: $("#ID_TIPO_INSPECCION").val(),
        ID_AERODROMO: $("#ID_AERODROMO").val(),
        ID_HELIPUERTO: $("#ID_HELIPUERTO").val(),
        ID_CIUDAD: $("#ID_CIUDAD").val(),
        XID_TIPO_ACTIVIDAD_DS: $("#o_T_GEND_ACTIVIDAD_DS_XID_TIPO_ACTIVIDAD_DS").val(),
        ID_COORDINACION_TECNICA: $("#ID_COORDINACION_TECNICA").val(),
        ID_DIRECCION_COORDINACION: $("#ID_DIRECCION_COORDINACION").val(),
        ID_INSPECTOR: $("#ID_INSPECTOR").val(),
        ID_MES: $("#o_T_GEND_ACTIVIDAD_DS_ID_MES").val(),
        DESC_ANIO_PV: $("#o_T_GEND_ACTIVIDAD_DS_DESC_ANO").val(),
        //
        ID_TIPO_LUGAR: $("#ID_TIPO_LUGAR").val(),
        ID_AERODROMO_INICIO: $("#ID_AERODROMO_INICIO").val(),
        ID_AERODROMO_FIN: $("#ID_AERODROMO_FIN").val(),
        ID_HELIPUERTO_INICIO: $("#ID_HELIPUERTO_INICIO").val(),
        ID_HELIPUERTO_FIN: $("#ID_HELIPUERTO_FIN").val(),
        XID_PAIS: $("#XPAIS").val(),
        XID_LUGAR_CIUDAD: $("#XCIUDAD").val(),
        XDEPARTAMENTO: $("#XDEPARTAMENTO").val(),
        XPROVINCIA: $("#XPROVINCIA").val(),
        XDISTRITO: $("#XDISTRITO").val(),
        FECHA_INSPECCION: $("#FECHA_INSPECCION").data("kendoDatePicker").value(),
        HORA_INICIO: $("#HORA_INICIO").val(),
        XID_TIPO_APROBACION: $("#XID_TIPO_APROBACION").val(),
        XID_TIPO_CALIFICACION: $("#XID_TIPO_CALIFICACION").val(),
        ID_INSPECTOR_REGISTRA: $("#ID_INSPECTOR_REGISTRA").val(),
        XID_INSPECCION: $("#XID_INSPECCION").val(),
        OBSERVACION_INSPECCION: $("#OBSERVACION_INSPECCION").val(),
        FLG_SATISFACTORIA: $('#FLG_SATISFACTORIA').is(':checked') == true ? false : true,
        XID_PLAN_VIGILANCIA_DS: $("#XID_PLAN_VIGILANCIA_DS").val(),
        FLG_FIRMA_LISTA: $('#flgfirma').val() == "1" ? true : false,
        FLG_INSERTAR: 0,
        NUMERO_OI: $("#NUMERO_OI").val(),
        LATITUD_GD: $("#LATITUD_GD").val(),
        LATITUD_GMS: $("#LATITUD_GMS").val(),
        LONGITUD_GD: $("#LONGITUD_GD").val(),
        LONGITUD_GMS: $("#LONGITUD_GMS").val(),
        ID_TIPO_MODALIDAD: $("#ID_TIPO_MODALIDAD").val(),
        NRO_PERSONAL: $("#NRO_PERSONAL").val(),
        ID_TIPO_ENTREVISTA: $("#ID_TIPO_ENTREVISTA").val()
    }
    //console.log(T_GENM_INSPECCION_LISTA_DSA);

    //Datos Matricula
    var T_GENM_INSPECCION_AERONAVE = {
        XID_INSPECCION_AERONAVE: $("#XID_INSPECCION_AERONAVE").val(),
        XID_INSPECCION_LISTA_DSA: $("#XID_INSPECCION_LISTA_DSA").val(),
        MATRICULA: $("#MATRICULA").val(),
        XID_AERONAVE_PA: $("#XID_AERONAVE_PA").val(),
        NRO_SERIE: $("#NRO_SERIE").val(),
        XID_FABRICANTE_PA: $("#XID_FABRICANTE_PA").val(),
        XID_MODELO_PA: $("#XID_MODELO_PA").val(),
        XID_TIPO_AERONAVE_PA: $("#XID_TIPO_AERONAVE_PA").val(),
        DESC_FABRICANTE: $("#DESC_FABRICANTE").val(),
        DESC_MODELO: $("#DESC_MODELO").val(),
        DESC_TIPO_AERONAVE: $("#DESC_TIPO_AERONAVE").val(),
        NRO_VUELO: $("#NRO_VUELO").val(),
        COMBUSTIBLE: $("#COMBUSTIBLE").val(),
        ID_UNIDAD_COMBUSTIBLE: $("#ID_UNIDAD_COMBUSTIBLE").val(),
        PESO_DESPEGUE: $("#PESO_DESPEGUE").val(),
        ID_UNIDAD_PESO: $("#ID_UNIDAD_PESO").val(),
        TEMPERATURA_DESPEGUE: $("#TEMPERATURA_DESPEGUE").val(),
        ID_UNIDAD_DESPEGUE: $("#ID_UNIDAD_DESPEGUE").val(),
        HORA_VUELO: $("#HORA_VUELO").val(),
        MINUTO_VUELO: $("#MINUTO_VUELO").val(),
        HORA_SALIDA: $("#HORA_SALIDA").val(),
        HORA_LLEGADA: $("#HORA_LLEGADA").val(),
        XFECHA_CERTIFICADO: $("#XFECHA_CERTIFICADO").val(),
        FLG_VENCIDO_AERONAVE: $("#FLG_VENCIDO_AERONAVE").val()
    }
    //console.log(T_GENM_INSPECCION_AERONAVE);

    //Grid Personal Aeronautico
    var l_Personal_Aeronautico = [];
    var gridPersonal_Aeronautico = $("#gridPersonalAeronautico").data("kendoGrid");
    if (gridPersonal_Aeronautico != null) {

        var gridPersonal_Aeronautico = $("#gridPersonalAeronautico").data("kendoGrid").dataSource.data();
        $.each(gridPersonal_Aeronautico, function (index, item) {
            var objPersonalAeronautico = {
                XID_TRIPULANTE_INSPECCION: item.XID_TRIPULANTE_INSPECCION,
                XID_INSPECCION_LISTA_DSA: $("#XID_INSPECCION_LISTA_DSA").val(),
                XID_PERSONAL_AERONAUTICO: item.XID_PERSONAL_AERONAUTICO,
                XID_LICENCIA: item.XID_LICENCIA,
                NOMBRES_TRIP: item.NOMBRES_TRIP,
                APELLIDO_PATERNO_TRIP: item.APELLIDO_PATERNO_TRIP,
                APELLIDO_MATERNO_TRIP: item.APELLIDO_MATERNO_TRIP,
                XID_NACIONALIDAD: item.XID_NACIONALIDAD,
                DESC_NACIONALIDAD: item.DESC_NACIONALIDAD,
                XID_TIPO_FUNCION: item.XID_TIPO_FUNCION,
                DESC_TIPO_FUNCION: item.DESC_TIPO_FUNCION,
                XID_TIPO_LICENCIA: item.XID_TIPO_LICENCIA,
                DESC_TIPO_LICENCIA: item.DESC_TIPO_LICENCIA,
                NRO_LICENCIA: item.NRO_LICENCIA,
                XFECHA_APTO_MEDICO: item.XFECHA_APTO_MEDICO,
                FLG_VENCIDO_TRIPULANTE: item.FLG_VENCIDO_TRIPULANTE
            }
            l_Personal_Aeronautico.push(objPersonalAeronautico);
        });
    }
    console.log(l_Personal_Aeronautico);

    //Grid Representante
    var l_Representante = [];
    var gridRepresentante = $("#gridRepresentante").data("kendoGrid");
    if (gridRepresentante != null) {

        var gridRepresentante = $("#gridRepresentante").data("kendoGrid").dataSource.data();
        $.each(gridRepresentante, function (index, item) {
            var objRepresentante = {
                XID_RESPONSABLE_INSPECCION: item.XID_RESPONSABLE_INSPECCION,
                XID_INSPECCION_LISTA_DSA: $("#XID_INSPECCION_LISTA_DSA").val(),
                NOMBRES_RESP: item.NOMBRES_RESP,
                APELLIDO_PATERNO_RESP: item.APELLIDO_PATERNO_RESP,
                APELLIDO_MATERNO_RESP: item.APELLIDO_MATERNO_RESP,
                XID_TIPO_DOCUMENTO: item.XID_TIPO_DOCUMENTO,
                DESC_TIPO_DOCUMENTO: item.DESC_TIPO_DOCUMENTO,
                //XID_CARGO: item.XID_CARGO,
                DESC_CARGO: item.DESC_CARGO,
                NUMERO_DOCUMENTO: item.NUMERO_DOCUMENTO,
                NUMERO_TELEFONO: item.NUMERO_TELEFONO,
                CORREO: item.CORREO
            }
            l_Representante.push(objRepresentante);
        });

    }

    console.log(l_Representante);

    //Grid Personal
    var l_Personal = [];
    var gridPersonal = $("#gridPersonal").data("kendoGrid");
    if (gridPersonal != null) {

        var gridPersonal = $("#gridPersonal").data("kendoGrid").dataSource.data();
        $.each(gridPersonal, function (index, item) {
            var objPersonal = {
                XID_PERSONAL_INSPECCION: item.XID_PERSONAL_INSPECCION,
                XID_INSPECCION_LISTA_DSA: $("#XID_INSPECCION_LISTA_DSA").val(),
                NOMBRES: item.NOMBRES,
                APELLIDO_PATERNO: item.APELLIDO_PATERNO,
                APELLIDO_MATERNO: item.APELLIDO_MATERNO,
                XID_TIPO_DOCUMENTO: item.XID_TIPO_DOCUMENTO,
                DESC_TIPO_DOCUMENTO: item.DESC_TIPO_DOCUMENTO,
                NUMERO_DOCUMENTO: item.NUMERO_DOCUMENTO,
                DESC_CARGO: item.DESC_CARGO,
                CORREO: item.CORREO
            }
            l_Personal.push(objPersonal);
        });
    }

    console.log(l_Personal);

    //Tipo Aeronave
    var l_ModeloAeronave = [];
    var lModeloAeronave = $("#ID_MODELOS").data('kendoMultiSelect');
    if (lModeloAeronave != null) {
        $.each(lModeloAeronave.value(), function (index, value) {
            var oModelo = {
                ID_MODELO_TIPO_AERONAVE: value,
                XID_INSPECCION_LISTA_DSA: $("#XID_INSPECCION_LISTA_DSA").val(),
            }
            l_ModeloAeronave.push(oModelo);
        });
    }



    var l_Contenido = [];
    var l_Detalle_Contenido = [];

    $("#tblContenido tr.recorrerfila").each(function (index, element) {

        var ident = $(this).attr("identificador");

        var dataContenido = {
            ID_RESULTADO_LISTA_DSA: $(element).find("#cmbListaResutado_" + ident + "  option:selected").val(),
            XID_INSPECCION_LISTA_DSA: $("#XID_INSPECCION_LISTA_DSA").val(),
            XID_CONTENIDO_LISTA_DSA: $(element).find("#XID_CONTENIDO_LISTA_DSA_" + ident).val(),
            XID_ITEM_INSP_LISTA_DSA: $(element).find("#XID_ITEM_INSP_LISTA_DSA_" + ident).val(),
            OBSERVACION: $(element).find("#OBSERVACION_" + ident).val(),
            ID_RAP_LISTA_DSA: $(element).find("#ID_RAP_LISTA_DSA_" + ident).val()
            //DET: $(element).find("#ID_DETALLE_CONTENIDO_" + ident).val()
        }
        l_Contenido.push(dataContenido);


        $(".chkContenido_" + ident).each(function () {
            if (this.checked) {
                var oDetContenido = {
                    XID_ITEM_INSP_LISTA_DSA: $(element).find("#XID_ITEM_INSP_LISTA_DSA_" + ident).val(),
                    ID_DET_CONTENEDOR_DSA: $(this).val(),
                    XID_CONTENIDO_LISTA_DSA: $(element).find("#XID_CONTENIDO_LISTA_DSA_" + ident).val(),
                }
                l_Detalle_Contenido.push(oDetContenido);
            }

        });

    });

    var l_Firma = [];

    l_Firma = $('#signature').jSignature('getData', 'image');

    var T_GEND_FIRMA_INSPECCIONADO = {
        XID_TIPO_DOCUMENTO: $("#o_T_GEND_FIRMA_INSPECCIONADO_XID_TIPO_DOCUMENTO").val(),
        NOMBRE_INSP: $("#o_T_GEND_FIRMA_INSPECCIONADO_NOMBRE_INSP").val(),
        APELLIDO_PATERNO_INSP: $("#o_T_GEND_FIRMA_INSPECCIONADO_APELLIDO_PATERNO_INSP").val(),
        APELLIDO_MATERNO_INSP: $("#o_T_GEND_FIRMA_INSPECCIONADO_APELLIDO_MATERNO_INSP").val(),
        DESC_TIPO_DOCUMENTO: $("#o_T_GEND_FIRMA_INSPECCIONADO_DESC_TIPO_DOCUMENTO").val(),
        DESC_CARGO: $("#o_T_GEND_FIRMA_INSPECCIONADO_DESC_CARGO").val(),
        NUMERO_DOCUMENTO: $("#o_T_GEND_FIRMA_INSPECCIONADO_NUMERO_DOCUMENTO").val(),
        NUMERO_TELEFONO: $("#o_T_GEND_FIRMA_INSPECCIONADO_NUMERO_TELEFONO").val(),
        OBSERVACION_INSP: $("#o_T_GEND_FIRMA_INSPECCIONADO_OBSERVACION_INSP").val(),
        CORREO: $("#l_Correo_Idx").data("kendoMultiSelect").value().join(),
        FLG_FIRMA_INSPECCIONADO: $('#flgfirmaInsp').val() == "1" ? true : false,
        FLG_FIRMO_INSPECCION: $('#o_T_GEND_FIRMA_INSPECCIONADO_FLG_FIRMO_INSPECCION').is(':checked') == true ? true : false,
        FOTO_INSPECCIONADO: $('#signatureInsp').jSignature('getData', 'image')[1]
    }



    $.ajax({
        datatype: 'json',
        contentType: "application/json",
        url: '/InspeccionListaDSA/SaveLVNoProgNav',
        type: 'POST',
        data: JSON.stringify({
            o_T_GENM_INSPECCION_LISTA_DSA: T_GENM_INSPECCION_LISTA_DSA,
            o_T_GENM_INSPECCION_AERONAVE: T_GENM_INSPECCION_AERONAVE,
            list_Personal_Aeronautico: l_Personal_Aeronautico,
            list_Representante: l_Representante,
            list_Personal: l_Personal,
            list_Contenido: l_Contenido,
            list_Modelo: l_ModeloAeronave,
            list_Detalle_Contenido: l_Detalle_Contenido,
            l_Firma: l_Firma,
            o_T_GEND_FIRMA_INSPECCIONADO: T_GEND_FIRMA_INSPECCIONADO,
            flg_correo: false
        }),
        beforeSend: function () {
            bloquoteObject();
        },
        success: function (data) {
            //console.log(data);

            if (!data.rpta) {
                errorAddModelo("divErrorContenido", "ulListaErrorContenido", data.errores);
            } else {
                datoflag = true;

                $("#XID_INSPECCION_LISTA_DSA").val(data.Id_Inspeccion_Lista);
                $("#XID_INSPECCION").val(data.Id_Inspeccion);
                $("#XID_INSPECCION_AERONAVE").val(data.Id_Inspeccion_Aeronave);
                $("#XID_ACTIVIDAD_DS").val(data.Id_Actividad);

                $(".btnadjuntararchivo").toggleEnable();
                //Personal Aeronautico
                var flgGridPA = $('#gridPersonalAeronautico').data('kendoGrid');
                if (flgGridPA) {
                    $('#gridPersonalAeronautico').data('kendoGrid').dataSource.read();
                    $("#gridPersonalAeronautico").data("kendoGrid").refresh();
                }

                //Representante
                var flgGridRepre = $('#gridRepresentante').data('kendoGrid');
                if (flgGridRepre) {
                    $('#gridRepresentante').data('kendoGrid').dataSource.read();
                    $("#gridRepresentante").data("kendoGrid").refresh();
                }
            }

            desbloqObject();
        }
    }).fail(function (jqxhr, textStatus, error) {
        var err = textStatus + ', ' + error;
        console.log("Request Failed: " + err);
        desbloqObject();
        return datoflag;
    });

    return datoflag;
}

function saveGeneral() {

    var datoflag = false;

    var flag = false;
    $("#tblContenido tr.recorrerfila").each(function (index, element) {

        var ident = $(this).attr("identificador");
        if ($(element).find("#cmbListaResutado_" + ident + "  option:selected").val() == "2") {
            flag = true;
        }

    });
    

    var T_GENM_INSPECCION_LISTA_DSA = {
        XID_INSPECCION_LISTA_DSA: $("#XID_INSPECCION_LISTA_DSA").val(),
        XID_LISTA_VERIFICACION_DSA: $("#XID_LISTA_VERIFICACION_DSA").val(),
        XID_ACTIVIDAD_DS: $("#XID_ACTIVIDAD_DS").val(),
        //
        XID_PERSONA_JURIDICA: $("#o_T_GEND_ACTIVIDAD_DS_XID_PERSONA_JURIDICA").val(),
        ID_GIRO: $("#ID_GIRO").val(),
        ID_HABILITACION: $("#ID_HABILITACION").val(),
        ID_TIPO_INSPECCION: $("#ID_TIPO_INSPECCION").val(),
        ID_AERODROMO: $("#ID_AERODROMO").val(),
        ID_HELIPUERTO: $("#ID_HELIPUERTO").val(),
        ID_CIUDAD: $("#ID_CIUDAD").val(),
        XID_TIPO_ACTIVIDAD_DS: $("#o_T_GEND_ACTIVIDAD_DS_XID_TIPO_ACTIVIDAD_DS").val(),
        ID_COORDINACION_TECNICA: $("#ID_COORDINACION_TECNICA").val(),
        ID_DIRECCION_COORDINACION: $("#ID_DIRECCION_COORDINACION").val(),
        ID_INSPECTOR: $("#ID_INSPECTOR").val(),
        ID_MES: $("#o_T_GEND_ACTIVIDAD_DS_ID_MES").val(),
        DESC_ANIO_PV: $("#o_T_GEND_ACTIVIDAD_DS_DESC_ANO").val(),
        //
        ID_TIPO_LUGAR: $("#ID_TIPO_LUGAR").val(),
        ID_AERODROMO_INICIO: $("#ID_AERODROMO_INICIO").val(),
        ID_AERODROMO_FIN: $("#ID_AERODROMO_FIN").val(),
        ID_HELIPUERTO_INICIO: $("#ID_HELIPUERTO_INICIO").val(),
        ID_HELIPUERTO_FIN: $("#ID_HELIPUERTO_FIN").val(),
        XID_PAIS: $("#XPAIS").val(),
        XID_LUGAR_CIUDAD: $("#XCIUDAD").val(),
        XDEPARTAMENTO: $("#XDEPARTAMENTO").val(),
        XPROVINCIA: $("#XPROVINCIA").val(),
        XDISTRITO: $("#XDISTRITO").val(),
        FECHA_INSPECCION: $("#FECHA_INSPECCION").data("kendoDatePicker").value(),
        HORA_INICIO: $("#HORA_INICIO").val(),
        XID_TIPO_APROBACION: $("#XID_TIPO_APROBACION").val(),
        XID_TIPO_CALIFICACION: $("#XID_TIPO_CALIFICACION").val(),
        ID_INSPECTOR_REGISTRA: $("#ID_INSPECTOR_REGISTRA").val(),
        XID_INSPECCION: $("#XID_INSPECCION").val(),
        OBSERVACION_INSPECCION: $("#OBSERVACION_INSPECCION").val(),
        FLG_SATISFACTORIA: flag == true ? false : true,
        XID_PLAN_VIGILANCIA_DS: $("#XID_PLAN_VIGILANCIA_DS").val(),
        FLG_FIRMA_LISTA: $('#flgfirma').val() == "1" ? true : false,
        FLG_INSERTAR: 1,
        NUMERO_OI: $("#NUMERO_OI").val(),
        LATITUD_GD: $("#LATITUD_GD").val(),
        LATITUD_GMS: $("#LATITUD_GMS").val(),
        LONGITUD_GD: $("#LONGITUD_GD").val(),
        LONGITUD_GMS: $("#LONGITUD_GMS").val(),
        ID_TIPO_MODALIDAD: $("#ID_TIPO_MODALIDAD").val(),
        NRO_PERSONAL: $("#NRO_PERSONAL").val(),
        ID_TIPO_ENTREVISTA: $("#ID_TIPO_ENTREVISTA").val()
    }
    console.log(T_GENM_INSPECCION_LISTA_DSA);

    //Datos Matricula
    var T_GENM_INSPECCION_AERONAVE = {
        XID_INSPECCION_AERONAVE: $("#XID_INSPECCION_AERONAVE").val(),
        XID_INSPECCION_LISTA_DSA: $("#XID_INSPECCION_LISTA_DSA").val(),
        MATRICULA: $("#MATRICULA").val(),
        XID_AERONAVE_PA: $("#XID_AERONAVE_PA").val(),
        NRO_SERIE: $("#NRO_SERIE").val(),
        XID_FABRICANTE_PA: $("#XID_FABRICANTE_PA").val(),
        XID_MODELO_PA: $("#XID_MODELO_PA").val(),
        XID_TIPO_AERONAVE_PA: $("#XID_TIPO_AERONAVE_PA").val(),
        DESC_FABRICANTE: $("#DESC_FABRICANTE").val(),
        DESC_MODELO: $("#DESC_MODELO").val(),
        DESC_TIPO_AERONAVE: $("#DESC_TIPO_AERONAVE").val(),
        NRO_VUELO: $("#NRO_VUELO").val(),
        COMBUSTIBLE: $("#COMBUSTIBLE").val(),
        ID_UNIDAD_COMBUSTIBLE: $("#ID_UNIDAD_COMBUSTIBLE").val(),
        PESO_DESPEGUE: $("#PESO_DESPEGUE").val(),
        ID_UNIDAD_PESO: $("#ID_UNIDAD_PESO").val(),
        TEMPERATURA_DESPEGUE: $("#TEMPERATURA_DESPEGUE").val(),
        ID_UNIDAD_DESPEGUE: $("#ID_UNIDAD_DESPEGUE").val(),
        HORA_VUELO: $("#HORA_VUELO").val(),
        MINUTO_VUELO: $("#MINUTO_VUELO").val(),
        HORA_SALIDA: $("#HORA_SALIDA").val(),
        HORA_LLEGADA: $("#HORA_LLEGADA").val(),
        XFECHA_CERTIFICADO: $("#XFECHA_CERTIFICADO").val(),
        FLG_VENCIDO_AERONAVE: $("#FLG_VENCIDO_AERONAVE").val()
    }
    //console.log(T_GENM_INSPECCION_AERONAVE);

    //Grid Personal Aeronautico
    var l_Personal_Aeronautico = [];
    var gridPersonal_Aeronautico = $("#gridPersonalAeronautico").data("kendoGrid");
    if (gridPersonal_Aeronautico != null) {

        var gridPersonal_Aeronautico = $("#gridPersonalAeronautico").data("kendoGrid").dataSource.data();
        $.each(gridPersonal_Aeronautico, function (index, item) {
            var objPersonalAeronautico = {
                XID_TRIPULANTE_INSPECCION: item.XID_TRIPULANTE_INSPECCION,
                XID_INSPECCION_LISTA_DSA: $("#XID_INSPECCION_LISTA_DSA").val(),
                XID_PERSONAL_AERONAUTICO: item.XID_PERSONAL_AERONAUTICO,
                XID_LICENCIA: item.XID_LICENCIA,
                NOMBRES_TRIP: item.NOMBRES_TRIP,
                APELLIDO_PATERNO_TRIP: item.APELLIDO_PATERNO_TRIP,
                APELLIDO_MATERNO_TRIP: item.APELLIDO_MATERNO_TRIP,
                XID_NACIONALIDAD: item.XID_NACIONALIDAD,
                DESC_NACIONALIDAD: item.DESC_NACIONALIDAD,
                XID_TIPO_FUNCION: item.XID_TIPO_FUNCION,
                DESC_TIPO_FUNCION: item.DESC_TIPO_FUNCION,
                XID_TIPO_LICENCIA: item.XID_TIPO_LICENCIA,
                DESC_TIPO_LICENCIA: item.DESC_TIPO_LICENCIA,
                NRO_LICENCIA: item.NRO_LICENCIA,
                XFECHA_APTO_MEDICO: item.XFECHA_APTO_MEDICO,
                FLG_VENCIDO_TRIPULANTE: item.FLG_VENCIDO_TRIPULANTE
            }
            l_Personal_Aeronautico.push(objPersonalAeronautico);
        });
    }
    console.log(l_Personal_Aeronautico);

    //Grid Representante
    var l_Representante = [];
    var gridRepresentante = $("#gridRepresentante").data("kendoGrid");
    if (gridRepresentante != null) {

        var gridRepresentante = $("#gridRepresentante").data("kendoGrid").dataSource.data();
        $.each(gridRepresentante, function (index, item) {
            var objRepresentante = {
                XID_RESPONSABLE_INSPECCION: item.XID_RESPONSABLE_INSPECCION,
                XID_INSPECCION_LISTA_DSA: $("#XID_INSPECCION_LISTA_DSA").val(),
                NOMBRES_RESP: item.NOMBRES_RESP,
                APELLIDO_PATERNO_RESP: item.APELLIDO_PATERNO_RESP,
                APELLIDO_MATERNO_RESP: item.APELLIDO_MATERNO_RESP,
                XID_TIPO_DOCUMENTO: item.XID_TIPO_DOCUMENTO,
                DESC_TIPO_DOCUMENTO: item.DESC_TIPO_DOCUMENTO,
                //XID_CARGO: item.XID_CARGO,
                DESC_CARGO: item.DESC_CARGO,
                NUMERO_DOCUMENTO: item.NUMERO_DOCUMENTO,
                NUMERO_TELEFONO: item.NUMERO_TELEFONO,
                CORREO: item.CORREO
            }
            l_Representante.push(objRepresentante);
        });

    }

    console.log(l_Representante);

    //Grid Personal
    var l_Personal = [];
    var gridPersonal = $("#gridPersonal").data("kendoGrid");
    if (gridPersonal != null) {

        var gridPersonal = $("#gridPersonal").data("kendoGrid").dataSource.data();
        $.each(gridPersonal, function (index, item) {
            var objPersonal = {
                XID_PERSONAL_INSPECCION: item.XID_PERSONAL_INSPECCION,
                XID_INSPECCION_LISTA_DSA: $("#XID_INSPECCION_LISTA_DSA").val(),
                NOMBRES: item.NOMBRES,
                APELLIDO_PATERNO: item.APELLIDO_PATERNO,
                APELLIDO_MATERNO: item.APELLIDO_MATERNO,
                XID_TIPO_DOCUMENTO: item.XID_TIPO_DOCUMENTO,
                DESC_TIPO_DOCUMENTO: item.DESC_TIPO_DOCUMENTO,
                NUMERO_DOCUMENTO: item.NUMERO_DOCUMENTO,
                DESC_CARGO: item.DESC_CARGO,
                CORREO: item.CORREO
            }
            l_Personal.push(objPersonal);
        });
    }

    console.log(l_Personal);

    //Tipo Aeronave
    var l_ModeloAeronave = [];
    var lModeloAeronave = $("#ID_MODELOS").data('kendoMultiSelect');
    if (lModeloAeronave != null) {
        $.each(lModeloAeronave.value(), function (index, value) {
            var oModelo = {
                ID_MODELO_TIPO_AERONAVE: value,
                XID_INSPECCION_LISTA_DSA: $("#XID_INSPECCION_LISTA_DSA").val(),
            }
            l_ModeloAeronave.push(oModelo);
        });
    }



    var l_Contenido = [];
    var l_Detalle_Contenido = [];

    $("#tblContenido tr.recorrerfila").each(function (index, element) {

        var ident = $(this).attr("identificador");

        var dataContenido = {
            ID_RESULTADO_LISTA_DSA: $(element).find("#cmbListaResutado_" + ident + "  option:selected").val(),
            XID_INSPECCION_LISTA_DSA: $("#XID_INSPECCION_LISTA_DSA").val(),
            XID_CONTENIDO_LISTA_DSA: $(element).find("#XID_CONTENIDO_LISTA_DSA_" + ident).val(),
            XID_ITEM_INSP_LISTA_DSA: $(element).find("#XID_ITEM_INSP_LISTA_DSA_" + ident).val(),
            OBSERVACION: $(element).find("#OBSERVACION_" + ident).val(),
            ID_RAP_LISTA_DSA: $(element).find("#ID_RAP_LISTA_DSA_" + ident).val()
            //DET: $(element).find("#ID_DETALLE_CONTENIDO_" + ident).val()
        }
        l_Contenido.push(dataContenido);


        $(".chkContenido_" + ident).each(function () {
            if (this.checked) {
                var oDetContenido = {
                    XID_ITEM_INSP_LISTA_DSA: $(element).find("#XID_ITEM_INSP_LISTA_DSA_" + ident).val(),
                    ID_DET_CONTENEDOR_DSA: $(this).val(),
                    XID_CONTENIDO_LISTA_DSA: $(element).find("#XID_CONTENIDO_LISTA_DSA_" + ident).val(),
                }
                l_Detalle_Contenido.push(oDetContenido);
            }

        });

    });
    var l_Firma = [];

    l_Firma = $('#signature').jSignature('getData', 'image');

    //console.log(l_Firma);

    var T_GEND_FIRMA_INSPECCIONADO = {
        XID_TIPO_DOCUMENTO: $("#o_T_GEND_FIRMA_INSPECCIONADO_XID_TIPO_DOCUMENTO").val(),
        NOMBRE_INSP: $("#o_T_GEND_FIRMA_INSPECCIONADO_NOMBRE_INSP").val(),
        APELLIDO_PATERNO_INSP: $("#o_T_GEND_FIRMA_INSPECCIONADO_APELLIDO_PATERNO_INSP").val(),
        APELLIDO_MATERNO_INSP: $("#o_T_GEND_FIRMA_INSPECCIONADO_APELLIDO_MATERNO_INSP").val(),
        DESC_TIPO_DOCUMENTO: $("#o_T_GEND_FIRMA_INSPECCIONADO_DESC_TIPO_DOCUMENTO").val(),
        DESC_CARGO: $("#o_T_GEND_FIRMA_INSPECCIONADO_DESC_CARGO").val(),
        NUMERO_DOCUMENTO: $("#o_T_GEND_FIRMA_INSPECCIONADO_NUMERO_DOCUMENTO").val(),
        NUMERO_TELEFONO: $("#o_T_GEND_FIRMA_INSPECCIONADO_NUMERO_TELEFONO").val(),
        OBSERVACION_INSP: $("#o_T_GEND_FIRMA_INSPECCIONADO_OBSERVACION_INSP").val(),
        CORREO: $("#l_Correo_Idx").data("kendoMultiSelect").value().join(),
        FLG_FIRMA_INSPECCIONADO: $('#flgfirmaInsp').val() == "1" ? true : false,
        FLG_FIRMO_INSPECCION: $('#o_T_GEND_FIRMA_INSPECCIONADO_FLG_FIRMO_INSPECCION').is(':checked') == true ? true : false,
        FOTO_INSPECCIONADO: $('#signatureInsp').jSignature('getData', 'image')[1]
    }

    $.ajax({
        datatype: 'json',
        contentType: "application/json",
        url: '/InspeccionListaDSA/SaveLVNoProgNav',
        type: 'POST',
        data: JSON.stringify({
            o_T_GENM_INSPECCION_LISTA_DSA: T_GENM_INSPECCION_LISTA_DSA,
            o_T_GENM_INSPECCION_AERONAVE: T_GENM_INSPECCION_AERONAVE,
            list_Personal_Aeronautico: l_Personal_Aeronautico,
            list_Representante: l_Representante,
            list_Personal: l_Personal,
            list_Contenido: l_Contenido,
            list_Modelo: l_ModeloAeronave,
            list_Detalle_Contenido: l_Detalle_Contenido,
            l_Firma: l_Firma,
            o_T_GEND_FIRMA_INSPECCIONADO: T_GEND_FIRMA_INSPECCIONADO,
            flg_correo: false
        }),
        beforeSend: function () {
            bloquoteObject();
        },
        success: function (data) {
            //console.log(data);

            if (!data.rpta) {
                errorAddModelo("divErrorContenido", "ulListaErrorContenido", data.errores);
            } else {
                datoflag = true;

                $("#XID_INSPECCION_LISTA_DSA").val(data.Id_Inspeccion_Lista);
                $("#XID_INSPECCION").val(data.Id_Inspeccion);
                $("#XID_ACTIVIDAD_DS").val(data.Id_Actividad);

                if (data.flag_satis) {
                    url = "/Inspeccion/Index?Index=" + data.Id_Plan_DS;
                    window.location = url;
                } else {

                    $("#tab1").removeClass('active').addClass('disabled');
                    $("#tab2").removeClass('disabled').addClass('active');
                    $("#rpt1").removeClass('active');
                    $("#rpt2").addClass('active');

                    tableListaVerificacion();
                    /*
                    var count = $("#gridDiscrepancia").data("kendoGrid").dataSource.view().length;
                    if (count == 0) {
                        tableListaVerificacion();
                        //$("#btnNextOficio").hide();
                        //$("#btnSaveDiscrepancia").show();
                        //$("#btnBackOficio").hide();
                    } else {
                        $("#panelVerDiscrepancia").show();
                        //$("#btnNextOficio").show();
                        //$("#btnSaveDiscrepancia").hide();
                        //$("#btnBackOficio").show();
                    }
                    */

                }

                //datosTablas();



            }

            desbloqObject();
        }
    }).fail(function (jqxhr, textStatus, error) {
        var err = textStatus + ', ' + error;
        console.log("Request Failed: " + err);
        desbloqObject();
        return datoflag;
    });

    return datoflag;
}

function saveEnvioCorreo() {

    var datoflag = false;

    var T_GENM_INSPECCION_LISTA_DSA = {
        XID_INSPECCION_LISTA_DSA: $("#XID_INSPECCION_LISTA_DSA").val(),
        XID_LISTA_VERIFICACION_DSA: $("#XID_LISTA_VERIFICACION_DSA").val(),
        XID_ACTIVIDAD_DS: $("#XID_ACTIVIDAD_DS").val(),
        //
        XID_PERSONA_JURIDICA: $("#o_T_GEND_ACTIVIDAD_DS_XID_PERSONA_JURIDICA").val(),
        ID_GIRO: $("#ID_GIRO").val(),
        ID_HABILITACION: $("#ID_HABILITACION").val(),
        ID_TIPO_INSPECCION: $("#ID_TIPO_INSPECCION").val(),
        ID_AERODROMO: $("#ID_AERODROMO").val(),
        ID_HELIPUERTO: $("#ID_HELIPUERTO").val(),
        ID_CIUDAD: $("#ID_CIUDAD").val(),
        XID_TIPO_ACTIVIDAD_DS: $("#o_T_GEND_ACTIVIDAD_DS_XID_TIPO_ACTIVIDAD_DS").val(),
        ID_COORDINACION_TECNICA: $("#ID_COORDINACION_TECNICA").val(),
        ID_DIRECCION_COORDINACION: $("#ID_DIRECCION_COORDINACION").val(),
        ID_INSPECTOR: $("#ID_INSPECTOR").val(),
        ID_MES: $("#o_T_GEND_ACTIVIDAD_DS_ID_MES").val(),
        DESC_ANIO_PV: $("#o_T_GEND_ACTIVIDAD_DS_DESC_ANO").val(),
        //
        ID_TIPO_LUGAR: $("#ID_TIPO_LUGAR").val(),
        ID_AERODROMO_INICIO: $("#ID_AERODROMO_INICIO").val(),
        ID_AERODROMO_FIN: $("#ID_AERODROMO_FIN").val(),
        ID_HELIPUERTO_INICIO: $("#ID_HELIPUERTO_INICIO").val(),
        ID_HELIPUERTO_FIN: $("#ID_HELIPUERTO_FIN").val(),
        XID_PAIS: $("#XPAIS").val(),
        XID_LUGAR_CIUDAD: $("#XCIUDAD").val(),
        XDEPARTAMENTO: $("#XDEPARTAMENTO").val(),
        XPROVINCIA: $("#XPROVINCIA").val(),
        XDISTRITO: $("#XDISTRITO").val(),
        FECHA_INSPECCION: $("#FECHA_INSPECCION").data("kendoDatePicker").value(),
        HORA_INICIO: $("#HORA_INICIO").val(),
        XID_TIPO_APROBACION: $("#XID_TIPO_APROBACION").val(),
        XID_TIPO_CALIFICACION: $("#XID_TIPO_CALIFICACION").val(),
        ID_INSPECTOR_REGISTRA: $("#ID_INSPECTOR_REGISTRA").val(),
        XID_INSPECCION: $("#XID_INSPECCION").val(),
        OBSERVACION_INSPECCION: $("#OBSERVACION_INSPECCION").val(),
        FLG_SATISFACTORIA: $('#FLG_SATISFACTORIA').is(':checked') == true ? false : true,
        XID_PLAN_VIGILANCIA_DS: $("#XID_PLAN_VIGILANCIA_DS").val(),
        FLG_FIRMA_LISTA: $('#flgfirma').val() == "1" ? true : false,
        FLG_INSERTAR: 1,
        DESC_TIPO_INSPECCION: $("#divDescTipoInspeccion p").html().trim(),
        NUMERO_OI: $("#NUMERO_OI").val(),
        LATITUD_GD: $("#LATITUD_GD").val(),
        LATITUD_GMS: $("#LATITUD_GMS").val(),
        LONGITUD_GD: $("#LONGITUD_GD").val(),
        LONGITUD_GMS: $("#LONGITUD_GMS").val(),
        ID_TIPO_MODALIDAD: $("#ID_TIPO_MODALIDAD").val(),
        NRO_PERSONAL: $("#NRO_PERSONAL").val(),
        ID_TIPO_ENTREVISTA: $("#ID_TIPO_ENTREVISTA").val()
    }
    console.log(T_GENM_INSPECCION_LISTA_DSA);

    //Datos Matricula
    var T_GENM_INSPECCION_AERONAVE = {
        XID_INSPECCION_AERONAVE: $("#XID_INSPECCION_AERONAVE").val(),
        XID_INSPECCION_LISTA_DSA: $("#XID_INSPECCION_LISTA_DSA").val(),
        MATRICULA: $("#MATRICULA").val(),
        XID_AERONAVE_PA: $("#XID_AERONAVE_PA").val(),
        NRO_SERIE: $("#NRO_SERIE").val(),
        XID_FABRICANTE_PA: $("#XID_FABRICANTE_PA").val(),
        XID_MODELO_PA: $("#XID_MODELO_PA").val(),
        XID_TIPO_AERONAVE_PA: $("#XID_TIPO_AERONAVE_PA").val(),
        DESC_FABRICANTE: $("#DESC_FABRICANTE").val(),
        DESC_MODELO: $("#DESC_MODELO").val(),
        DESC_TIPO_AERONAVE: $("#DESC_TIPO_AERONAVE").val(),
        NRO_VUELO: $("#NRO_VUELO").val(),
        COMBUSTIBLE: $("#COMBUSTIBLE").val(),
        ID_UNIDAD_COMBUSTIBLE: $("#ID_UNIDAD_COMBUSTIBLE").val(),
        PESO_DESPEGUE: $("#PESO_DESPEGUE").val(),
        ID_UNIDAD_PESO: $("#ID_UNIDAD_PESO").val(),
        TEMPERATURA_DESPEGUE: $("#TEMPERATURA_DESPEGUE").val(),
        ID_UNIDAD_DESPEGUE: $("#ID_UNIDAD_DESPEGUE").val(),
        HORA_VUELO: $("#HORA_VUELO").val(),
        MINUTO_VUELO: $("#MINUTO_VUELO").val(),
        HORA_SALIDA: $("#HORA_SALIDA").val(),
        HORA_LLEGADA: $("#HORA_LLEGADA").val(),
        XFECHA_CERTIFICADO: $("#XFECHA_CERTIFICADO").val(),
        FLG_VENCIDO_AERONAVE: $("#FLG_VENCIDO_AERONAVE").val()
    }
    //console.log(T_GENM_INSPECCION_AERONAVE);

    //Grid Personal Aeronautico
    var l_Personal_Aeronautico = [];
    var gridPersonal_Aeronautico = $("#gridPersonalAeronautico").data("kendoGrid");
    if (gridPersonal_Aeronautico != null) {

        var gridPersonal_Aeronautico = $("#gridPersonalAeronautico").data("kendoGrid").dataSource.data();
        $.each(gridPersonal_Aeronautico, function (index, item) {
            var objPersonalAeronautico = {
                XID_TRIPULANTE_INSPECCION: item.XID_TRIPULANTE_INSPECCION,
                XID_INSPECCION_LISTA_DSA: $("#XID_INSPECCION_LISTA_DSA").val(),
                XID_PERSONAL_AERONAUTICO: item.XID_PERSONAL_AERONAUTICO,
                XID_LICENCIA: item.XID_LICENCIA,
                NOMBRES_TRIP: item.NOMBRES_TRIP,
                APELLIDO_PATERNO_TRIP: item.APELLIDO_PATERNO_TRIP,
                APELLIDO_MATERNO_TRIP: item.APELLIDO_MATERNO_TRIP,
                XID_NACIONALIDAD: item.XID_NACIONALIDAD,
                DESC_NACIONALIDAD: item.DESC_NACIONALIDAD,
                XID_TIPO_FUNCION: item.XID_TIPO_FUNCION,
                DESC_TIPO_FUNCION: item.DESC_TIPO_FUNCION,
                XID_TIPO_LICENCIA: item.XID_TIPO_LICENCIA,
                DESC_TIPO_LICENCIA: item.DESC_TIPO_LICENCIA,
                NRO_LICENCIA: item.NRO_LICENCIA,
                XFECHA_APTO_MEDICO: item.XFECHA_APTO_MEDICO,
                FLG_VENCIDO_TRIPULANTE: item.FLG_VENCIDO_TRIPULANTE
            }
            l_Personal_Aeronautico.push(objPersonalAeronautico);
        });
    }
    console.log(l_Personal_Aeronautico);

    //Grid Representante
    var l_Representante = [];
    var gridRepresentante = $("#gridRepresentante").data("kendoGrid");
    if (gridRepresentante != null) {

        var gridRepresentante = $("#gridRepresentante").data("kendoGrid").dataSource.data();
        $.each(gridRepresentante, function (index, item) {
            var objRepresentante = {
                XID_RESPONSABLE_INSPECCION: item.XID_RESPONSABLE_INSPECCION,
                XID_INSPECCION_LISTA_DSA: $("#XID_INSPECCION_LISTA_DSA").val(),
                NOMBRES_RESP: item.NOMBRES_RESP,
                APELLIDO_PATERNO_RESP: item.APELLIDO_PATERNO_RESP,
                APELLIDO_MATERNO_RESP: item.APELLIDO_MATERNO_RESP,
                XID_TIPO_DOCUMENTO: item.XID_TIPO_DOCUMENTO,
                DESC_TIPO_DOCUMENTO: item.DESC_TIPO_DOCUMENTO,
                //XID_CARGO: item.XID_CARGO,
                DESC_CARGO: item.DESC_CARGO,
                NUMERO_DOCUMENTO: item.NUMERO_DOCUMENTO,
                NUMERO_TELEFONO: item.NUMERO_TELEFONO,
                CORREO: item.CORREO
            }
            l_Representante.push(objRepresentante);
        });

    }

    console.log(l_Representante);

    //Grid Personal
    var l_Personal = [];
    var gridPersonal = $("#gridPersonal").data("kendoGrid");
    if (gridPersonal != null) {

        var gridPersonal = $("#gridPersonal").data("kendoGrid").dataSource.data();
        $.each(gridPersonal, function (index, item) {
            var objPersonal = {
                XID_PERSONAL_INSPECCION: item.XID_PERSONAL_INSPECCION,
                XID_INSPECCION_LISTA_DSA: $("#XID_INSPECCION_LISTA_DSA").val(),
                NOMBRES: item.NOMBRES,
                APELLIDO_PATERNO: item.APELLIDO_PATERNO,
                APELLIDO_MATERNO: item.APELLIDO_MATERNO,
                XID_TIPO_DOCUMENTO: item.XID_TIPO_DOCUMENTO,
                DESC_TIPO_DOCUMENTO: item.DESC_TIPO_DOCUMENTO,
                NUMERO_DOCUMENTO: item.NUMERO_DOCUMENTO,
                DESC_CARGO: item.DESC_CARGO,
                CORREO: item.CORREO
            }
            l_Personal.push(objPersonal);
        });
    }

    console.log(l_Personal);

    //Tipo Aeronave
    var l_ModeloAeronave = [];
    var lModeloAeronave = $("#ID_MODELOS").data('kendoMultiSelect');
    if (lModeloAeronave != null) {
        $.each(lModeloAeronave.value(), function (index, value) {
            var oModelo = {
                ID_MODELO_TIPO_AERONAVE: value,
                XID_INSPECCION_LISTA_DSA: $("#XID_INSPECCION_LISTA_DSA").val(),
            }
            l_ModeloAeronave.push(oModelo);
        });
    }



    var l_Contenido = [];
    var l_Detalle_Contenido = [];

    $("#tblContenido tr.recorrerfila").each(function (index, element) {

        var ident = $(this).attr("identificador");

        var dataContenido = {
            ID_RESULTADO_LISTA_DSA: $(element).find("#cmbListaResutado_" + ident + "  option:selected").val(),
            XID_INSPECCION_LISTA_DSA: $("#XID_INSPECCION_LISTA_DSA").val(),
            XID_CONTENIDO_LISTA_DSA: $(element).find("#XID_CONTENIDO_LISTA_DSA_" + ident).val(),
            XID_ITEM_INSP_LISTA_DSA: $(element).find("#XID_ITEM_INSP_LISTA_DSA_" + ident).val(),
            OBSERVACION: $(element).find("#OBSERVACION_" + ident).val(),
            ID_RAP_LISTA_DSA: $(element).find("#ID_RAP_LISTA_DSA_" + ident).val()
            //DET: $(element).find("#ID_DETALLE_CONTENIDO_" + ident).val()
        }
        l_Contenido.push(dataContenido);


        $(".chkContenido_" + ident).each(function () {
            if (this.checked) {
                var oDetContenido = {
                    XID_ITEM_INSP_LISTA_DSA: $(element).find("#XID_ITEM_INSP_LISTA_DSA_" + ident).val(),
                    ID_DET_CONTENEDOR_DSA: $(this).val(),
                    XID_CONTENIDO_LISTA_DSA: $(element).find("#XID_CONTENIDO_LISTA_DSA_" + ident).val(),
                }
                l_Detalle_Contenido.push(oDetContenido);
            }

        });

    });
    var l_Firma = [];

    l_Firma = $('#signature').jSignature('getData', 'image');

    console.log(l_Firma);

    var T_GEND_FIRMA_INSPECCIONADO = {
        XID_TIPO_DOCUMENTO: $("#o_T_GEND_FIRMA_INSPECCIONADO_XID_TIPO_DOCUMENTO").val(),
        NOMBRE_INSP: $("#o_T_GEND_FIRMA_INSPECCIONADO_NOMBRE_INSP").val(),
        APELLIDO_PATERNO_INSP: $("#o_T_GEND_FIRMA_INSPECCIONADO_APELLIDO_PATERNO_INSP").val(),
        APELLIDO_MATERNO_INSP: $("#o_T_GEND_FIRMA_INSPECCIONADO_APELLIDO_MATERNO_INSP").val(),
        DESC_TIPO_DOCUMENTO: $("#o_T_GEND_FIRMA_INSPECCIONADO_DESC_TIPO_DOCUMENTO").val(),
        DESC_CARGO: $("#o_T_GEND_FIRMA_INSPECCIONADO_DESC_CARGO").val(),
        NUMERO_DOCUMENTO: $("#o_T_GEND_FIRMA_INSPECCIONADO_NUMERO_DOCUMENTO").val(),
        NUMERO_TELEFONO: $("#o_T_GEND_FIRMA_INSPECCIONADO_NUMERO_TELEFONO").val(),
        OBSERVACION_INSP: $("#o_T_GEND_FIRMA_INSPECCIONADO_OBSERVACION_INSP").val(),
        CORREO: $("#l_Correo_Idx").data("kendoMultiSelect").value().join(),
        FLG_FIRMA_INSPECCIONADO: $('#flgfirmaInsp').val() == "1" ? true : false,
        FLG_FIRMO_INSPECCION: $('#o_T_GEND_FIRMA_INSPECCIONADO_FLG_FIRMO_INSPECCION').is(':checked') == true ? true : false,
        FOTO_INSPECCIONADO: $('#signatureInsp').jSignature('getData', 'image')[1]
    }

    console.log(T_GEND_FIRMA_INSPECCIONADO);

    $.ajax({
        datatype: 'json',
        contentType: "application/json",
        url: '/InspeccionListaDSA/SaveLVNoProgNav',
        type: 'POST',
        data: JSON.stringify({
            o_T_GENM_INSPECCION_LISTA_DSA: T_GENM_INSPECCION_LISTA_DSA,
            o_T_GENM_INSPECCION_AERONAVE: T_GENM_INSPECCION_AERONAVE,
            list_Personal_Aeronautico: l_Personal_Aeronautico,
            list_Representante: l_Representante,
            list_Personal: l_Personal,
            list_Contenido: l_Contenido,
            list_Modelo: l_ModeloAeronave,
            list_Detalle_Contenido: l_Detalle_Contenido,
            l_Firma: l_Firma,
            o_T_GEND_FIRMA_INSPECCIONADO: T_GEND_FIRMA_INSPECCIONADO,
            flg_correo: true
        }),
        beforeSend: function () {
            bloquoteObject();
        },
        success: function (data) {
            //console.log(data);

            if (!data.rpta) {
                errorAddModelo("divErrorContenido", "ulListaErrorContenido", data.errores);
            } else {
                datoflag = true;
                bootbox.alert(data.message);
            }

            desbloqObject();
        }
    }).fail(function (jqxhr, textStatus, error) {
        var err = textStatus + ', ' + error;
        console.log("Request Failed: " + err);
        desbloqObject();
        return datoflag;
    });

    return datoflag;
}

function saveDiscrepancia() {
    if (validaDiscrepancia()) {

        //Datos Discrepancia
        var dataDiscrepancias = {
            XINSPECCION: $("#XID_INSPECCION").val(),
            XDISCREPANCIA: $("#XDISCREPANCIA").val(),
            XACTIVIDAD_DS: $("#XID_ACTIVIDAD_DS").val(),
            XPERSONA_JURIDICA: $("#o_T_GEND_ACTIVIDAD_DS_XID_PERSONA_JURIDICA").val(),
            XESTADO_DISCREPANCIA_DS: $("#XESTADO_DISCREPANCIA_DS").val(),
            FECHA_VENCIMIENTO: $("#FECHA_VENCIMIENTO").data("kendoDatePicker").value(),
            XTIPO_SUSTENTO: $("#XTIPO_SUSTENTO option:selected").val(),
            DOCUMENTO_SUSTENTO: $("#DOCUMENTO_SUSTENTO").val(),
            XDISCREP_CRI_COORDI_DS: $("#XDISCREP_CRI_COORDI_DS option:selected").val(),
            OBSERVACION_DISC: $("#OBSERVACION_DISC").val(),
            XTIPO_ACTIVIDAD_DS: $("#o_T_GEND_ACTIVIDAD_DS_XID_TIPO_ACTIVIDAD_DS").val(),
            ORDEN: $("#ORDEN").val(),
            XID_INSPECCION_LISTA_DSA: $("#XID_INSPECCION_LISTA_DIS").val(),
            ID_CONTENIDO_LISTA_DSA: $("#ID_CONTENIDO_LISTA_DIS").val()
        }


        $.ajax({
            datatype: 'json',
            contentType: "application/json",
            url: '/InspeccionListaDSA/SaveDiscrepancia',
            type: 'POST',
            data: JSON.stringify({
                Discrepancia: dataDiscrepancias
            }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                if (!data.rpta) {
                    errorAddModelo("divErrorDiscrepancia", "ulListaErrorDiscrepancia", data.errores);
                    desbloqObject();
                } else {
                    //console.log(data.flg_oficio);
                    $('#gridDiscrepancia').data('kendoGrid').dataSource.read();
                    $("#gridDiscrepancia").data("kendoGrid").refresh();
                    LimpiarDiscrepancia();
                    /*
                    if (data.flg_oficio == 1) {
                        $("btnGenOficio").show();
                    } else {
                        $("btnGenOficio").hide();
                    }
                    */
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

function validaDiscrepancia() {
    $(".valError").removeClass("valError");

    var objData = [];
    var flg = true;

    $("#divValidaDiscrepancia").hide();

    var fechainspeccion = $("#FECHA_INSPECCION").val();

    if ($("#XDISCREP_CRI_COORDI_DS").val().trim() == "") {
        flg = false;
        $('[aria-owns="XDISCREP_CRI_COORDI_DS_listbox"]').parents("span").addClass("valError");
        objData.push({ "XDISCREP_CRI_COORDI_DS": [{ ErrorMessage: "Debe seleccionar un nivel de gravedad" }] })
    }
    if ($("#DOCUMENTO_SUSTENTO").val().trim() == "") {
        flg = false;
        objData.push({ "DOCUMENTO_SUSTENTO": [{ ErrorMessage: "Debe ingresar el documento sustento" }] })
    }
    if ($("#OBSERVACION_DISC").val().trim() == "") {
        flg = false;
        objData.push({ "OBSERVACION_DISC": [{ ErrorMessage: "Debe ingresar la discrepancia" }] })
    }
    if ($("#XTIPO_SUSTENTO").val().trim() == "") {
        flg = false;
        $('[aria-owns="XTIPO_SUSTENTO_listbox"]').parents("span").addClass("valError");
        objData.push({ "XTIPO_SUSTENTO": [{ ErrorMessage: "Debe seleccionar un tipo de sustento" }] })
    }
    if ($("#FECHA_VENCIMIENTO").data("kendoDatePicker").value() == null) {
        flg = false;
        $("#FECHA_VENCIMIENTO").parents("span").addClass("valError");
        objData.push({ "FECHA_VENCIMIENTO": [{ ErrorMessage: "Debe ingresar una fecha de vencimiento Valida" }] })
    }
    else {

        if ($("#FECHA_INSPECCION").data("kendoDatePicker").value() > $("#FECHA_VENCIMIENTO").data("kendoDatePicker").value()) {
            flg = false;
            $("#FECHA_VENCIMIENTO").parents("span").addClass("valError");
            objData.push({ "FECHA_VENCIMIENTO": [{ ErrorMessage: "La fecha de vencimiento no puede ser menor a la fecha de inspección (" + fechainspeccion + ") " }] })
        }

    }

    if (flg) {
        $("#divErrorDiscrepancia").hide();
    }
    else {
        $("#divErrorDiscrepancia").html('<strong>No se puede grabar</strong><ul id="ulListaErrorDiscrepancia"></ul>');
        errorAddJS("divErrorDiscrepancia", "ulListaErrorDiscrepancia", objData)
    }

    return flg;

}

function LimpiarDiscrepancia() {
    $("#XDISCREPANCIA").val('');
    $("#XDISCREP_CRI_COORDI_DS").data("kendoComboBox").value('');
    $("#XTIPO_SUSTENTO").data("kendoComboBox").value('');
    $("#DOCUMENTO_SUSTENTO").val('');
    $("#OBSERVACION_DISC").val('');
    $("#FECHA_VENCIMIENTO").val('');
}

function saveNextDiscrepancia() {
    //bloquoteObject();    
    var meses = ["Enero", "Febrero", "Marzo", "Abril", "Mayo", "Junio", "Julio", "Agosto", "Septiembre", "Octubre", "Noviembre", "Diciembre"];

    var fecha = $("#FECHA_INSPECCION").val();
    var from = fecha.split("/")
    var date = new Date(from[2], from[1] - 1, from[0])
    var fechaNum = date.getDate();
    var mes_name = date.getMonth();

    $("#divFechaInspeccion").html(fechaNum + " de " + meses[mes_name] + " de " + date.getFullYear());

    $("#tab2").removeClass('active').addClass('disabled');
    $("#tab3").removeClass('disabled').addClass('active');
    $("#rpt2").removeClass('active');
    $("#rpt3").addClass('active');

    var fulltoday = new Date();

    $("#FECHA_OFICIO").css("width", "100%").kendoDatePicker({
        min: date,
        max: fulltoday,
        change: function (e) {
            var dt = e.sender;
            var value = dt.value();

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
}

function loadOficio() {

    $("#gridVerOficios").html('');

    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                type: "POST",
                url: "/InspeccionListaDSA/ListarVerOficios",
                contentType: "application/json",
                dataType: 'json'
            },
            parameterMap: function (options, operation) {
                return JSON.stringify({ objInspeccionBase: $("#ID_INSPECCION_BASE").val(), objInspeccion: $("#XID_INSPECCION").val(), objCT: $("#ID_COORDINACION_TECNICA").val(), page: options.page, pageSize: options.pageSize });
            }
        },
        schema: {
            data: "l_T_GENM_VER_OFICIOS",
            total: "pageSize",
            type: 'json',
            model: {
                fields: {
                    XID_OFICIO_INSPECCION: { type: "string" },
                    XID_INSPECCION: { type: "string" },
                    XID_TIPO_INSPECCION: { type: "string" },
                    NUMERO_OFICIO_COMPLETO: { type: "string" },
                    XFECHA_OFICIO: { type: "string" },
                    NUMERO_OFICIO_REFERENCIA: { type: "string" },
                    FLG_VALIDA_OFI: { type: "number" }
                }
            }
        },
        pageSize: 10,
        serverPaging: true,
        serverFiltering: true,
        serverSorting: true
    });

    var grid = $("#gridVerOficios").kendoGrid({

        dataSource: dataSource,
        scrollable: true,
        pageable: true,
        //selectable: true,
        //height: 400,
        columns: [
            {
                field: "XID_OFICIO_INSPECCION",
                title: "ID_OFICIO_INSPECCION",
                hidden: true
            }, {
                field: "XID_INSPECCION",
                title: "ID_INSPECCION",
                hidden: true
            }, {
                field: "NUMERO_OFICIO_COMPLETO",
                title: "Nº OFICIO",
                width: 170
            }, {
                field: "XFECHA_OFICIO",
                title: "FECHA OFICIO",
                width: 170
            }, {
                field: "NUMERO_OFICIO_REFERENCIA",
                title: "Nº OFICIO REFERENCIA",
                width: 170
            }, {
                field: "FLG_VALIDA_OFI",
                title: "FLG_VALIDA_OFI",
                hidden: true
            }, {
                title: "<div align=center>ACCIONES</div>",
                template: " <div align=center> " +
                            "#if (FLG_VALIDA_OFI == 0) {# <a class='btn btn-primary btn-xs k-grid-EditarOficio' data-toggle='tooltip' data-placement='bottom' title='Editar Oficio'><span class='glyphicon glyphicon-pencil'></span></a> #} # " +
                            "#if (FLG_VALIDA_OFI == 0) {# <a class='btn btn-primary btn-xs k-grid-ValidarOficio' data-toggle='tooltip' data-placement='bottom' title='Validar Oficio'><span class='glyphicon glyphicon-ok'></span></a> #} # " +
                            "<a class='btn btn-primary btn-xs k-grid-DescargarOficio' data-toggle='tooltip' data-placement='bottom' title='Descargar Oficio'><span class='glyphicon glyphicon-download-alt'></span></a> " +
                            "</div>",
                width: 50
            }]
    }).data("kendoGrid");

}

function saveOficioLista() {
    if (validaOficio()) {
        bootbox.confirm("¿Desea grabar el oficio?", function (res) {
            if (res) {

                var counta = $("#gridVerOficios").data("kendoGrid").dataSource.view().length;

                var KDPFECHA_OFICIO = $("#FECHA_OFICIO").data("kendoDatePicker");
                var FECHA_OFICIO = new Date(1999, 1, 1);
                FECHA_OFICIO = KDPFECHA_OFICIO.value();

                var KDPFECHA_INSPECCION = $("#FECHA_INSPECCION").data("kendoDatePicker");
                var FECHA_INSPECCION = new Date(1999, 1, 1);
                FECHA_INSPECCION = KDPFECHA_INSPECCION.value();

                //Datos Discrepancia
                var dataOficios = {
                    XID_OFICIO_INSPECCION: $("#XID_OFICIO_INSPECCION").val(),
                    ID_OFICIO_REF: $("#ID_OFICIO_REF").data('kendoMultiSelect').value().join(),
                    XID_ACRONIMO_OFICIO: $("#XID_ACRONIMO_OFICIO").val(),
                    XID_PERSONA_JURIDICA: $("#o_T_GEND_ACTIVIDAD_DS_XID_PERSONA_JURIDICA").val(),
                    XID_CONTACTO: $("#XID_CONTACTO").val(),
                    XID_INSPECTOR: $("#XID_INSPECTOR_OFICIO").val(),
                    ID_COORDINACION_TECNICA: $("#ID_COORDINACION_TECNICA").val(),
                    ID_DIRECCION_COORDINACION: $("#ID_DIRECCION_COORDINACION").val(),
                    NUMERO_OFICIO: $("#NUMERO_OFICIO").val(),
                    FECHA_INSPECCION: FECHA_INSPECCION,
                    FECHA_OFICIO: FECHA_OFICIO,
                    CONSIDERACION_1: $("#CONSIDERACION_1").val(),
                    CONSIDERACION_2: $("#CONSIDERACION_2").val(),
                    CONCLUSION_1: $("#CONCLUSION_1").val(),
                    CONCLUSION_2: $("#CONCLUSION_2").val(),
                    CONCLUSION_3: $("#CONCLUSION_3").val(),
                    DESCRIPCION_CARGO: $("#DESCRIPCION_CARGO").val(),
                    SIGLAS_OFICIO: $("#SIGLAS_OFICIO").val(),
                    COMENTARIOS: $("#COMENTARIOS").val(),
                    FLG_FECHA_DOC: $('input[name=FLG_FECHA_DOC]:checked').val(),
                    XID_INSPECCION: $("#XID_INSPECCION").val(),
                    XID_FIRMA_OFICIO: $("#XID_FIRMA_OFICIO option:selected").val(),
                    DIRECCION_OFICIO: $("#DIRECCION_OFICIO").val(),
                    XID_CARGO_FIRMA: $("#XID_CARGO_FIRMA option:selected").val(),
                    FLG_CONCLUSION: $('input[name=FLG_CONCLUSION]:checked').val(),
                    PARRAFO_1: $("#PARRAFO_1").val(),
                    FLG_BASE_OFICIO: $('#FLG_BASE').val() == "True" ? true : false, //$('#FLG_BASE').is(':checked') == true ? true : false
                    PASO: counta,
                    ID_TIPO_INSP: $("#ID_TIPO_INSPECCION").val()
                }

                var lOficios = $("#ID_OFICIO_REF").data('kendoMultiSelect');
                var objDataReiterativoajax = [];
                $.each(lOficios.value(), function (index, value) {
                    var oDataOficio = {
                        ID_OFICIO_REFERENCIA: value,
                        XID_INSPECCION: $("#XID_INSPECCION").val(),
                    }
                    objDataReiterativoajax.push(oDataOficio);
                });

                var objDiscrepanciaAjax = [];
                var gridDiscrepancias = $("#gridDiscrepancia").data("kendoGrid").dataSource.data();

                $.each(gridDiscrepancias, function (index, item) {

                    var dataDiscrepancias = {
                        XID_DISCREPANCIA: item.XDISCREPANCIA,
                        XID_PERSONA_JURIDICA: $("#o_T_GEND_ACTIVIDAD_DS_XID_PERSONA_JURIDICA").val(),
                        XID_ACTIVIDAD_DS: $("#XID_ACTIVIDAD_DS").val(),
                        XID_TIPO_ACTIVIDAD_DS: $("#o_T_GEND_ACTIVIDAD_DS_XID_TIPO_ACTIVIDAD_DS").val(),
                        XID_INSPECCION: $("#XID_INSPECCION").val(),
                        XID_ESTADO_DISCREPANCIA_DS: item.XESTADO_DISCREPANCIA_DS

                    }
                    objDiscrepanciaAjax.push(dataDiscrepancias);
                });

                //console.log(dataOficios);
                //console.log(objDiscrepanciaAjax);

                $.ajax({
                    datatype: 'json',
                    contentType: "application/json",
                    url: '/InspeccionListaDSA/SaveOficio',
                    type: 'POST',
                    data: JSON.stringify({
                        Oficios: dataOficios,
                        ListOficios: objDataReiterativoajax,
                        ListDiscrepancia: objDiscrepanciaAjax
                    }),
                    beforeSend: function () {
                        bloquoteObject();
                    },
                    success: function (data) {
                        if (!data.rpta) {
                            errorAddModelo("divErrorOficio", "ulListaErrorOficio", data.errores);
                            desbloqObject();
                        } else {
                            $('#gridVerOficios').data('kendoGrid').dataSource.read();
                            $("#gridVerOficios").data("kendoGrid").refresh();
                            $("#btnLevExtension").show();
                            $("#btnGuardarOficio").show();
                            $("#btnEditOficio").hide();
                            LimpiarOficio();
                            $(".k-grid-ValidarOficio").show();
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

function LimpiarOficio() {
    $("#XID_OFICIO_INSPECCION").val('');
    $("#NUMERO_OFICIO").val('0');
    $("#ID_OFICIO_REF").data("kendoMultiSelect").value('');
    $("#XID_ACRONIMO_OFICIO").data("kendoComboBox").value('');
    $("#XID_CONTACTO").data("kendoComboBox").value('');
    $("#XID_FIRMA_OFICIO").data("kendoComboBox").value('');
    $("#XID_CARGO_FIRMA").data("kendoComboBox").value('');
}

function showBtnLevExt() {
    $("#btnLevantar").show();
    $("#btnExtension").show();
}

function validaOficio() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;
    var FechaOficio = isDate($("#FECHA_OFICIO").val());

    if ($("#NUMERO_OFICIO").val().trim() == "") {
        flg = false;
        objData.push({ "NUMERO_OFICIO": [{ ErrorMessage: "Debe ingresar el número oficio" }] })
    }
    if ($("#SIGLAS_OFICIO").val().trim() == "") {
        flg = false;
        objData.push({ "SIGLAS_OFICIO": [{ ErrorMessage: "Debe ingresar la sigla del oficio" }] })
    }
    if (FechaOficio == false) {
        flg = false;
        $("#FECHA_OFICIO").parents("span").addClass("valError");
        objData.push({ "FECHA_OFICIO": [{ ErrorMessage: "Debe ingresar una Fecha Oficio Valida" }] })
    }
    if ($("#XID_ACRONIMO_OFICIO").val().trim() == "") {
        flg = false;
        $('[aria-owns="XID_ACRONIMO_OFICIO_listbox"]').parents("span").addClass("valError");
        objData.push({ "XID_ACRONIMO_OFICIO": [{ ErrorMessage: "Debe seleccionar un titulo" }] })
    }
    if ($("#XID_CONTACTO").val().trim() == "") {
        flg = false;
        $('[aria-owns="XID_CONTACTO_listbox"]').parents("span").addClass("valError");
        objData.push({ "XID_CONTACTO": [{ ErrorMessage: "Debe seleccionar un contacto" }] })
    }
    if ($("#DIRECCION_OFICIO").val().trim() == "") {
        flg = false;
        objData.push({ "DIRECCION_OFICIO": [{ ErrorMessage: "Debe ingresar la direccion" }] })
    }
    if ($("#CONSIDERACION_1").val().trim() == "") {
        flg = false;
        objData.push({ "CONSIDERACION_1": [{ ErrorMessage: "Debe ingresar la primera consideración" }] })
    }
    if ($("#CONSIDERACION_2").val().trim() == "") {
        flg = false;
        objData.push({ "CONSIDERACION_2": [{ ErrorMessage: "Debe ingresar la segunda consideración" }] })
    }
    if ($("#XID_FIRMA_OFICIO").val().trim() == "") {
        flg = false;
        $('[aria-owns="XID_FIRMA_OFICIO_listbox"]').parents("span").addClass("valError");
        objData.push({ "XID_FIRMA_OFICIO": [{ ErrorMessage: "Debe seleccionar a la persona que firmará el oficio " }] })
    }
    if ($("#XID_CARGO_FIRMA").val().trim() == "") {
        flg = false;
        $('[aria-owns="XID_CARGO_FIRMA_listbox"]').parents("span").addClass("valError");
        objData.push({ "XID_CARGO_FIRMA": [{ ErrorMessage: "Debe seleccionar el cargo" }] })
    }

    if (flg) {
        $("#divErrorOficio").hide();
    }
    else {
        $("#divErrorOficio").html('<strong>No se puede grabar</strong><ul id="ulListaErrorOficio"></ul>');
        errorAddJS("divErrorOficio", "ulListaErrorOficio", objData)
    }

    return flg;

}

function openLevantamiento() {

    var grid = $("#gridDiscrepancia").data("kendoGrid");
    var selectedRows = $(".k-state-selected", "#gridDiscrepancia");

    var LEVANTADO = 1;
    var flag = 0;
    var num_dis = "";

    $.each(checkedIds, function (index, item) {

        if (LEVANTADO == item.XVALIDA_LEVANTAMIENTO) {
            flag = 1;
        }
        num_dis += item.ORDEN + "; ";
    });

    if (!selectedRows.length > 0) {
        bootbox.alert("Seleccione al menos una discrepancia para realizar el levantamiento");
    }
    else {

        if (flag == 0) {

            LimpiarDocDiscrepancia();
            $("#panelLevantamiento").show();
            $(".numLevdiscrepancia").html("Usted va realizar un levantamiento a la(s) discrepancia(s): " + num_dis);
            $("#panelExtension").hide();

        }
        else {
            bootbox.alert("Seleccione solo lo discrepancias que no esten levantadas!!!");
        }

    }

}

function openExtension() {

    var grid = $("#gridDiscrepancia").data("kendoGrid");
    var selectedRows = $(".k-state-selected", "#gridDiscrepancia");

    var LEVANTADO = 1;
    var VENCIMIENTO = 1;
    var flag = 0;
    var flagFecha = 0;
    var num_dis = "";

    $.each(checkedIds, function (index, item) {

        if (LEVANTADO == item.XVALIDA_LEVANTAMIENTO) {
            flag = 1;
        }
        num_dis += item.ORDEN + "; ";
    });

    $.each(checkedIds, function (index, item) {

        if (VENCIMIENTO == item.XVALIDA_VENCIMIENTO) {
            flagFecha = 1;
        }
    });


    if (!selectedRows.length > 0) {
        bootbox.alert("Seleccione al menos una discrepancia para realizar la extension");
    }
    else {

        if (flag == 0) {

            if (flagFecha == 0) {

                LimpiarDocDiscrepancia();
                $("#panelLevantamiento").hide();
                $("#panelExtension").show();
                $(".numExtdiscrepancia").html("Usted va realizar una extensión a la(s) discrepancia(s): " + num_dis);

            }
            else {
                bootbox.alert("Seleccione solo las discrepancias que están vencidas!!!");
            }
        }
        else {
            bootbox.alert("Seleccione solo las discrepancias que no esten levantadas!!!");
        }

    }

}

function saveLevantamiento() {

    var grid = $("#gridDiscrepancia").data("kendoGrid");
    var selectedRows = $(".k-state-selected", "#gridDiscrepancia");

    var LEVANTADO = 1;
    var flag = 0;

    $.each(checkedIds, function (index, item) {

        if (LEVANTADO == item.XVALIDA_LEVANTAMIENTO) {
            flag = 1;
        }
        //console.log(LEVANTADO);
        //console.log(item.XVALIDA_LEVANTAMIENTO);

    });

    if (!selectedRows.length > 0) {
        bootbox.alert("Seleccione al menos una discrepancia para realizar el levantamiento");
    }
    else {

        if (flag == 0) {


            if (validDatosLevantamiento()) {

                var ListDiscrepancia = [];

                $.each(checkedIds, function (index, item) {
                    var itemDataDiscrepancia = {
                        XID_DISCREPANCIA: item.XDISCREPANCIA
                    }
                    ListDiscrepancia.push(itemDataDiscrepancia);
                });
                console.log(ListDiscrepancia);

                var T_GENM_DOCUMENTO_DISCREPANCIA = {
                    ID_DOCUMENTO_DISCREPANCIA: 0,
                    XID_TIPO_DOCUMENTO_DS: $("#XID_TIPO_DOCUMENTO_DS").data("kendoComboBox").value(),
                    XNRO_DOC: $("#XNRO_DOC").val().trim(),
                    FEC_DOCUMENTO: $("#FEC_DOCUMENTO").val(),
                    DESCRIPCION: "",
                    ID_TIPO_DOCU_DISCREPANCIA: 1/*                    
                    XINSPECCION_BASE: $("#XINSPECCION_BASE").val().trim()*/
                }
                //console.log(T_GENM_DOCUMENTO_DISCREPANCIA);

                $.ajax({
                    datatype: 'json',
                    contentType: "application/json",
                    url: '/InspeccionListaDSA/SaveDocDiscrep',
                    type: 'POST',
                    data: JSON.stringify({ listDiscrepancia: ListDiscrepancia, objDocDiscrepancia: T_GENM_DOCUMENTO_DISCREPANCIA, objFlgBase: $("#FLG_BASE").val() == "True" ? true : false }),
                    beforeSend: function () {
                        bloquoteObject();
                    },
                    success: function (data) {

                        //console.log(data);
                        if (!data.rpta) {
                            errorAddModelo("divErrorLevantamiento", "ulListaLevantamiento", data.errores);
                        } else {

                            LimpiarChecks();
                            $('#gridDiscrepancia').data('kendoGrid').dataSource.read();
                            $("#gridDiscrepancia").data("kendoGrid").refresh();

                            $("#panelLevantamiento").hide();
                            $("#panelExtension").hide();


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
        else {
            bootbox.alert("Seleccione solo lo discrepancias que no esten levantadas!!!");
        }

    }

}

function saveExtension() {

    var grid = $("#gridDiscrepancia").data("kendoGrid");
    var selectedRows = $(".k-state-selected", "#gridDiscrepancia");

    var LEVANTADO = 1;
    var VENCIMIENTO = 1;
    var flag = 0;
    var flagFecha = 0;

    $.each(checkedIds, function (index, item) {

        if (LEVANTADO == item.XVALIDA_LEVANTAMIENTO) {
            flag = 1;
        }

    });

    $.each(checkedIds, function (index, item) {

        if (VENCIMIENTO == item.XVALIDA_VENCIMIENTO) {
            flagFecha = 1;
        }
    });


    if (!selectedRows.length > 0) {
        bootbox.alert("Seleccione al menos una discrepancia para realizar la extension");
    }
    else {

        if (flag == 0) {

            if (flagFecha == 0) {

                if (validDatosExtension()) {

                    var ListDiscrepancia = [];

                    $.each(checkedIds, function (index, item) {
                        var itemDataDiscrepancia = {
                            XID_DISCREPANCIA: item.XDISCREPANCIA
                        }
                        ListDiscrepancia.push(itemDataDiscrepancia);
                    });
                    console.log(ListDiscrepancia);

                    var T_GENM_DOCUMENTO_DISCREPANCIA = {
                        ID_DOCUMENTO_DISCREPANCIA: 0,
                        XNRO_DOC: $("#XNRO_DOC_EXT").val().trim(),
                        DESCRIPCION: $("#DESCRIPCION_EXTENSION").val().trim(),
                        FEC_DOCUMENTO: $("#FEC_DOCUMENTO_EXT").val(),
                        XFEC_EXTENSION: $("#FEC_EXTENSION").val(),
                        ID_TIPO_DOCU_DISCREPANCIA: 2/*                    
                        XINSPECCION_BASE: $("#XINSPECCION_BASE").val().trim()*/
                    }
                    //console.log(T_GENM_DOCUMENTO_DISCREPANCIA);

                    $.ajax({
                        datatype: 'json',
                        contentType: "application/json",
                        url: '/InspeccionListaDSA/SaveDocDiscrep',
                        type: 'POST',
                        data: JSON.stringify({ listDiscrepancia: ListDiscrepancia, objDocDiscrepancia: T_GENM_DOCUMENTO_DISCREPANCIA, objFlgBase: $("#FLG_BASE").val() == "True" ? true : false }),
                        beforeSend: function () {
                            bloquoteObject();
                        },
                        success: function (data) {

                            //console.log(data);
                            if (!data.rpta) {
                                errorAddModelo("divErrorExtension", "ulListaExtension", data.errores);
                            } else {

                                LimpiarChecks();
                                $('#gridDiscrepancia').data('kendoGrid').dataSource.read();
                                $("#gridDiscrepancia").data("kendoGrid").refresh();

                                $("#panelLevantamiento").hide();
                                $("#panelExtension").hide();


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
            else {
                bootbox.alert("Seleccione solo las discrepancias que están vencidas!!!");
            }
        }
        else {
            bootbox.alert("Seleccione solo las discrepancias que no esten levantadas!!!");
        }

    }



}

function validDatosLevantamiento() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($("#XID_TIPO_DOCUMENTO_DS").data("kendoComboBox").value() == null || $("#XID_TIPO_DOCUMENTO_DS").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="XID_TIPO_DOCUMENTO_DS_listbox"]').parents("span").addClass("valError");
        objData.push({ "XID_TIPO_DOCUMENTO_DS": [{ ErrorMessage: "Debe seleccionar el tipo documento" }] })
    }
    if ($("#XNRO_DOC").val().trim() == "") {
        flg = false;
        objData.push({ "XNRO_DOC": [{ ErrorMessage: "Debe ingresar el número" }] })
    }
    if ($("#FEC_DOCUMENTO").data("kendoDatePicker").value() == null) {
        flg = false;
        $("#FEC_DOCUMENTO").parents("span").addClass("valError");
        objData.push({ "FEC_DOCUMENTO": [{ ErrorMessage: "Debe ingresar una fecha valida para la fecha del documento" }] })
    }
    if (flg) {
        $("#divErrorLevantamiento").hide();
    }
    else {
        $("#divErrorLevantamiento").html('<strong>No se puede grabar</strong><ul id="ulListaLevantamiento"></ul>');
        errorAddJS("divErrorLevantamiento", "ulListaLevantamiento", objData)
    }

    return flg;
}

function validDatosExtension() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;


    if ($("#XNRO_DOC_EXT").val().trim() == "") {
        flg = false;
        objData.push({ "XNRO_DOC_EXT": [{ ErrorMessage: "Debe ingresar el número" }] })
    }
    if ($("#DESCRIPCION_EXTENSION").val().trim() == "") {
        flg = false;
        objData.push({ "DESCRIPCION_EXTENSION": [{ ErrorMessage: "Debe ingresar la sigla" }] })
    }
    if ($("#FEC_DOCUMENTO_EXT").data("kendoDatePicker").value() == null) {
        flg = false;
        $("#FEC_DOCUMENTO_EXT").parents("span").addClass("valError");
        objData.push({ "FEC_DOCUMENTO_EXT": [{ ErrorMessage: "Debe ingresar una fecha valida para la fecha del documento" }] })
    }
    if ($("#FEC_EXTENSION").data("kendoDatePicker").value() == null) {
        flg = false;
        $("#FEC_EXTENSION").parents("span").addClass("valError");
        objData.push({ "FEC_EXTENSION": [{ ErrorMessage: "Debe ingresar una fecha valida para la fecha de extensión" }] })
    }

    if (flg) {
        $("#divErrorExtension").hide();
    }
    else {
        $("#divErrorExtension").html('<strong>No se puede grabar</strong><ul id="ulListaExtension"></ul>');
        errorAddJS("divErrorExtension", "ulListaExtension", objData)
    }


    return flg;
}

function LimpiarDocDiscrepancia() {
    $("#XID_TIPO_DOCUMENTO_DS").data("kendoComboBox").value("");
    $("#XNRO_DOC").val("");
    $("#XNRO_DOC_EXT").val("");
    $("#FEC_DOCUMENTO").data("kendoDatePicker").value("");
    $("#FEC_DOCUMENTO_EXT").data("kendoDatePicker").value("");
    $("#FEC_EXTENSION").data("kendoDatePicker").value("");

    $("#btnModifyDocumentoDiscrepancia").hide();

}

function validaGenOficio() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    var flag_base = $('#FLG_BASE').val() == "True" ? 1 : 0
    var id_actividad = $("#XID_ACTIVIDAD_DS").val();
    var count = $("#gridDiscrepancia").data("kendoGrid").dataSource.view().length;

    if (flag_base == 0) {
        if (count == 0) {
            flg = false;
            errorAddMessage("divValidaDiscrepancia", "ulListaValidaDiscrepancia", "Para generar el Oficio debe registrar al menos una discrepancia");
        }
    } else {
        $.ajax({
            datatype: 'json',
            contentType: "application/json",
            url: '/InspeccionListaDSA/ValidaGenOficio',
            type: 'POST',
            async: false,
            data: JSON.stringify({ In_Flag: flag_base, Index: id_actividad }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {


                if (!data.rpta) {
                    errorAddModelo("divErrorDiscrepancia", "ulListaErrorDiscrepancia", data.errores);
                } else {

                    if (data.result == 1) {
                        flg = true;
                    } else {
                        console.log('2');
                        flg = false;
                        errorAddMessage("divValidaDiscrepancia", "ulListaValidaDiscrepancia", "Para generar el Oficio la C.T. Ops y Air deben de registrar las discrepancias");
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

    return flg;
}

function validaGeneraOficio() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    var flag_base = $('#FLG_BASE').val() == "True" ? 1 : 0
    var id_actividad = $("#XID_ACTIVIDAD_DS").val();
    var count = $("#gridDiscrepancia").data("kendoGrid").dataSource.view().length;

    if (flag_base == 0) {
        flg = true;
        /*
        if (count == 0) {
            flg = false;
            errorAddMessage("divErrorOficio", "ulListaErrorOficio", "Para generar el Oficio debe registrar al menos una discrepancia");
        }
        */
    } else {
        $.ajax({
            datatype: 'json',
            contentType: "application/json",
            url: '/InspeccionListaDSA/ValidaGenOficio',
            type: 'POST',
            async: false,
            data: JSON.stringify({ In_Flag: flag_base, Index: id_actividad }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {


                if (!data.rpta) {
                    errorAddModelo("divErrorOficio", "ulListaErrorOficio", data.errores);
                } else {

                    if (data.result == 1) {
                        flg = true;
                    } else {
                        console.log('2');
                        flg = false;
                        errorAddMessage("divErrorOficio", "ulListaErrorOficio", "Para generar el Oficio la C.T. Ops y Air deben de registrar las discrepancias");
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

    return flg;
}

function validaConformidadOficio() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = false;

    var flag_base = $('#FLG_BASE').val() == "True" ? 1 : 0
    var count = $("#gridVerOficios").data("kendoGrid").dataSource.view().length;
    var grid = $("#gridVerOficios").data("kendoGrid").dataSource.data();
    console.log(count);
    if (count > 0) {
        console.log('44');
        var contador = 0;
        $.each(grid, function (index, item) {

            contador = contador + item.FLG_VALIDA_OFI;

        });

        if (count == contador) {
            flg = true;

        } else {
            flg = false;

        }

        //flg = false;
        //errorAddMessage("divValidaDiscrepancia", "ulListaValidaDiscrepancia", "Para generar el Oficio debe registrar al menos una discrepancia");
    } else {
        if (count == 0) {
            flg = true;
        } else {
            flg = false;
        }
    }


    if (flg) {
        $("#divErrorOficio").hide();
    }
    else {
        errorAddMessage("divErrorOficio", "ulListaErrorOficio", "Para generar un nuevo oficio debe validar el oficio anterior");
    }

    return flg;

}

function comeBack() {
    var Id_Plan_VG = $("#XID_PLAN_VIGILANCIA_DS").val()

    //url = "/Inspeccion/Index?Index=" + Id_Plan_VG;
    url = "/PlanVigilanciaAnualAir/IndexInspector";
    window.location = url;

}

function tableListaVerificacion() {

    var cmbCriticidad = $('#XDISCREP_CRI_COORDI_DS').data('kendoComboBox').dataSource.view();

    var dataDiscrepancia = $('#gridDiscrepancia').data("kendoGrid").dataSource.data();

    var objDiscrepancia = [];
    $.each(dataDiscrepancia, function (index, item) {

        var Discrepancia = {
            XID_DISCREPANCIA: item.XDISCREPANCIA,
            XFECHA_VENCIMIENTO: item.XFECHA_VENCIMIENTO,
            XDISCREP_CRI_COORDI_DS: item.XDISCREP_CRI_COORDI_DS,
            ID_CONTENIDO_LISTA: item.ID_CONTENIDO_LISTA_DSA
        }
        objDiscrepancia.push(Discrepancia);

    });

    var lCriticidad = [];
    $.each(cmbCriticidad, function (index, value) {

        var oCriticidad = {
            XDISCREP_CRITICIDAD_DS: value.value,
            DESCRIPCION: value.text

        }

        if (oCriticidad.XDISCREP_CRITICIDAD_DS != "") {
            lCriticidad.push(oCriticidad);
        }

    });
    console.log(lCriticidad);


    var objListaVerificacion = [];

    $("#tblContenido tr.recorrerfila").each(function (index, element) {

        var ident = $(this).attr("identificador");
        /*var Item = $(element).find("td").eq(4).html();
        console.log(Item);*/
        if ($(element).find("#cmbListaResutado_" + ident + "  option:selected").val() == 2) {
            var dataInsatisfactorio = {
                OBSERVACION: $(element).find("#OBSERVACION_" + ident).val(),
                ID_RAP: $(element).find("#ID_RAP_LISTA_DSA_" + ident).val(),
                DEC_RAP: $(element).find("#DESC_RAP_LISTA_" + ident).val(),
                ID_CONTENIDO_LISTA: ident,
                DES_DETALLE: $(element).find("td").eq(5).html(),
                XID_TIPO_SUSTENTO: $(element).find("#XID_TIPO_SUSTENTO_RAP_" + ident).val()
            }

            objListaVerificacion.push(dataInsatisfactorio);
        }

    });

    console.log(objListaVerificacion);
    $("#tblListaVerificacion tr.recorrerLista").remove();

    $.each(objListaVerificacion, function (index, item) {

        var nFilas = $("#tblListaVerificacion tr").length;


        var comboCriticidad = '<select class="form-control micombocriticidad"  id="XDISCREP_CRITICIDAD_DS_' + nFilas + '" name="XDISCREP_CRITICIDAD_DS_' + nFilas + '" >';
        comboCriticidad += "<option value='0'>[SELECCIONE]</option>";
        $.each(lCriticidad, function (key, value) {

            comboCriticidad += "<option value='" + value.XDISCREP_CRITICIDAD_DS + "'>" + value.DESCRIPCION + "</option>";

        });
        comboCriticidad += '</select>';

        var fecha = "";
        $.each(objDiscrepancia, function (index_d, item_d) {
            console.log(item_d.XDISCREP_CRI_COORDI_DS);

            if (item_d.ID_CONTENIDO_LISTA == item.ID_CONTENIDO_LISTA) {
                fecha = item_d.XFECHA_VENCIMIENTO;

                comboCriticidad = '<select class="form-control micombocriticidad"  id="XDISCREP_CRITICIDAD_DS_' + nFilas + '" name="XDISCREP_CRITICIDAD_DS_' + nFilas + '" >';
                comboCriticidad += "<option value='0'>[SELECCIONE]</option>";
                $.each(lCriticidad, function (key, value) {

                    if (item_d.XDISCREP_CRI_COORDI_DS == value.XDISCREP_CRITICIDAD_DS) {
                        comboCriticidad += "<option value='" + value.XDISCREP_CRITICIDAD_DS + "' selected='selected' >" + value.DESCRIPCION + "</option>";
                    } else {
                        comboCriticidad += "<option value='" + value.XDISCREP_CRITICIDAD_DS + "'>" + value.DESCRIPCION + "</option>";
                    }

                });
                comboCriticidad += '</select>';

            }
        });

        var dataListaVerificacion = "<tr class='recorrerLista' id='filaLista_" + nFilas + "' identificador='" + nFilas + "'   >"
            + "<td style='text-align: center;'>" + nFilas + "</td>"
            + "<td style='display: none;'><input type='text' class='form-control' id='ID_CONTENIDO_LISTA_" + nFilas + "' name='ID_CONTENIDO_LISTA_" + nFilas + "' value='" + item.ID_CONTENIDO_LISTA + "' disabled /></td>"
            + "<td style='display: none;'><input type='text' class='form-control' id='ID_RAP_" + nFilas + "' name='ID_RAP_" + nFilas + "' value='" + item.ID_RAP + "' disabled /></td>"
            + "<td style='display: none;'><input type='text' class='form-control' id='XID_TIPO_SUSTENTO_" + nFilas + "' name='XID_TIPO_SUSTENTO_" + nFilas + "' value='" + item.XID_TIPO_SUSTENTO + "' disabled /></td>"
            /*+ "<td>" + comboTipoSustento + "</td>"     */
            + "<td><input type='text' class='form-control' id='DEC_RAP_" + nFilas + "' name='DEC_RAP_" + nFilas + "' value='" + item.DEC_RAP + "' disabled /></td>"
            + "<td>" + item.DES_DETALLE + "</td>"
            + "<td><textarea class='form-control' style='text-transform: none;' id='OBSERVACION_" + nFilas + "' name='OBSERVACION_" + nFilas + "' rows='10' maxlength='3999' >" + item.OBSERVACION + "</textarea></td>"
            + "<td>" + comboCriticidad + "</td>"
            + "<td><input type='text' class='form-control clsfechavenc' id='FECHA_VENCIMIENTO_" + nFilas + "' name='FECHA_VENCIMIENTO_" + nFilas + "' value='" + fecha + "' /></td>"
            + "<td>"
                + "<div class='btn-group'>"
                + "<input type='file' class='filearchivo' id='file_evidencia_" + nFilas + "' name='file_evidencia_" + nFilas + "' identificador='" + nFilas + "' multiple = 'multiple' accept = 'image/*' capture = 'camera' />"
                + "</div>"
            + "</td>"
            + "</tr>";

        $("#tblListaVerificacion").append(dataListaVerificacion);


    });

    $("#panelListaDiscrepancia").show();

    $(".clsfechavenc").css("width", "100%").kendoDatePicker();

    $('.filearchivo').fileinput({
        language: 'es',
        showUpload: false,
        maxFileSize: 5242880,
        maxFileCount: 3,
        showPreview: false,
        browseLabel: '',
        removeLabel: '',
        //layoutTemplates: { actions: '<div class="file-actions">\n' + ' <div class="file-footer-buttons">\n' + '{delete}' + ' </div>\n' + ' {drag}\n' + ' <div class="clearfix"></div>\n' + '</div>', actionDelete: '<button type="button" class="kv-file-remove btn btn-xs btn-default" title="Eliminar archivo"><i class="glyphicon glyphicon-trash text-danger"></i></button>\n' },
        //uploadUrl: "/InspeccionListaDSA/FileDiscrepancia",
        allowedFileExtensions: ['pdf', 'docx', 'doc', 'jpg', 'jpeg', 'png'],
    });

    $("#tblListaVerificacion tr.recorrerLista input.inputfiles").change(function (e) {

        var ident = $(this).attr("identificador");
        console.log(ident);

        var input = document.getElementById("file_evidencia_" + ident);
        var cnt = input.files.length;

        switch (cnt) {
            case 0:
                $("#btnadjuntar_" + ident).text("Seleccionar archivo...");
                break;
            case 1:
                $("#btnadjuntar_" + ident).text(truncateString(input.files.item(0).name, 40));
                break;
            default:
                $("#btnadjuntar_" + ident).text(cnt + " archivos seleccionados");
                break;
        }
        /*
        if (input.files.length > 0) {

            var files = document.getElementById("file_evidencia_" + ident).files;
            console.log(files);

           
        }
        */
    });

    $("#tblListaVerificacion tr.recorrerLista button.btnadjuntar").click(function (e) {
        var ident = $(this).attr("identificador");
        $("#file_evidencia_" + ident).trigger("click");
    });

}

function validaSaveDiscrepancia() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    $("#tblListaVerificacion tr.recorrerLista").each(function (index, element) {

        var ident = $(this).attr("identificador");

        var Item = $(element).find("td").eq(0).html();
        console.log(Item);

        if ($(element).find("#XDISCREP_CRITICIDAD_DS_" + ident).val() == "0" || $(element).find("#XDISCREP_CRITICIDAD_DS_" + ident).val() == "") {
            flg = false;
            objData.push({ "XDISCREP_CRITICIDAD_DS_": [{ ErrorMessage: "En el Item " + Item + ": Debe seleccionar la criticidad" }] })
            errorObject("XDISCREP_CRITICIDAD_DS_" + ident);
        }

        if ($("#FECHA_VENCIMIENTO_" + ident).data("kendoDatePicker").value() == null) {
            flg = false;
            $("#FECHA_VENCIMIENTO_" + ident).parents("span").addClass("valError");
            objData.push({ "FECHA_VENCIMIENTO_": [{ ErrorMessage: "En el Item " + Item + ": Debe seleccionar una fecha de vencimiento" }] })
        }

    });

    if (flg) {
        $("#divErrorRegDiscrepancia").hide();
    }
    else {
        $("#divErrorRegDiscrepancia").html('<strong>No se puede grabar</strong><ul id="ulListaRegDiscrepancia"></ul>');
        errorAddJS("divErrorRegDiscrepancia", "ulListaRegDiscrepancia", objData)
    }


    return flg;
}

function subirArchivo() {

    var grid = $("#gridDiscrepancia").data("kendoGrid");
    var selectedRows = $(".k-state-selected", "#gridDiscrepancia");

    if (selectedRows.length == 0 || selectedRows.length > 1) {
        bootbox.alert("Seleccione solo una discrepancia");
    }
    else {

        var itemDataDiscrepancia = [];
        $.each(checkedIds, function (index, item) {

            itemDataDiscrepancia = {
                XID_INSPECCION_LISTA_DSA: item.XID_INSPECCION_LISTA_DSA,
                ID_CONTENIDO_LISTA_DSA: item.ID_CONTENIDO_LISTA_DSA,
                XDISCREPANCIA: item.XDISCREPANCIA
            }
        });
        //console.log(itemDataDiscrepancia);
        var url = "/InspeccionListaDSA/SubirArchivo";

        modalAjaxRequestGet2(url, "", "", 'Id_Inspeccion_Lista=' + itemDataDiscrepancia.XID_INSPECCION_LISTA_DSA + '&Id_Contenido=' + itemDataDiscrepancia.ID_CONTENIDO_LISTA_DSA + '&Id_Discrepancia=' + itemDataDiscrepancia.XDISCREPANCIA);

    }

}

function disabledDiscrepancia() {
    $("#XDISCREP_CRI_COORDI_DS").toggleDisable();
    $("#OBSERVACION_DISC").toggleDisable();
    $("#XTIPO_SUSTENTO").toggleDisable();
    $("#DOCUMENTO_SUSTENTO").toggleDisable();
    $("#FECHA_VENCIMIENTO").toggleDisable();
}

function ExportarLista() {

    var Index = $("#XID_INSPECCION_LISTA_DSA").val();
    var strRuta = "/InspeccionListaDSA/PrintListaVerificacionNav?";

    strRuta += "Index=" + Index;
    window.open(strRuta);
}

function saveSendCorreo() {

    var Url = "/InspeccionListaDSA/EnviarCorreo";

    var T_GEND_FIRMA_INSPECCIONADO = {
        XID_INSPECCION_LISTA_DSA: $("#XID_INSPECCION_LISTA_DSA").val(),
        XID_ACTIVIDAD_DS: $("#XID_ACTIVIDAD_DS").val(),
        CORREO: $("#l_Correo_Idx").data("kendoMultiSelect").value().join()
    }

    bootbox.confirm("¿Esta seguro de enviar una constancia al correo seleccionado?", function (result) {
        if (result) {

            $.ajax({
                datatype: 'json',
                contentType: "application/json",
                url: Url,
                type: 'POST',
                data: JSON.stringify({
                    o_T_GEND_FIRMA_INSPECCIONADO: T_GEND_FIRMA_INSPECCIONADO
                }),
                beforeSend: function () {
                    bloquoteObject();
                },
                success: function (data) {

                    if (!data.rpta) {
                        errorAddModelo("divErrorContenido", "ulListaErrorContenido", data.errores);
                    } else {
                        bootbox.alert(data.message);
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

function getLocation() {
    if (navigator.geolocation) {
        navigator.geolocation.getCurrentPosition(showPosition);
    } else {
        bootbox.alert("No se pudo obtener su geolocalización");
    }
}

function showPosition(position) {

    var point = new GeoPoint(position.coords.longitude, position.coords.latitude);
    $("#LATITUD_GD").val(position.coords.latitude);
    $("#LONGITUD_GD").val(position.coords.longitude);
    $("#LATITUD_GMS").val(point.getLatDeg());
    $("#LONGITUD_GMS").val(point.getLonDeg());

}

function validComboDescrip(Id) {
    //debugger;
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    var cmbInspeccion = $("#cmbListaResutado_" + Id + " option:selected").val();
    //console.log(cmbInspeccion);
    if (cmbInspeccion == 2) {
        if ($("#OBSERVACION_" + Id).val().trim() == "") {
            flg = false;
            $("#OBSERVACION_" + Id).focus();
        }
    }
    if (flg) {
        $("#divErrorObs_" + Id).hide();
    }
    else {
        errorObject("OBSERVACION_" + Id);
    }

    return flg;
}

function descargarLista() {


    if (validGeneral()) {
        if (validMatricula()) {
            if (validPersonalAeronautico()) {
                if (validRepresentante()) {
                    if (validPersonal()) {
                        saveComboGeneral();
                    } else {
                        $("#accordion .listapanel").removeClass("collapse").addClass("collapse in");
                    }
                } else {
                    $("#accordion .listapanel").removeClass("collapse").addClass("collapse in");
                }
            } else {
                $("#accordion .listapanel").removeClass("collapse").addClass("collapse in");
            }
        } else {
            $("#accordion .listapanel").removeClass("collapse").addClass("collapse in");
        }
    } else {
        console.log('44949');
        $("#accordion .listapanel").removeClass("collapse").addClass("collapse in");
        //$(".divFirmaInspeccion").removeClass("hidden");
    }


}

function KeepAlive() {
    http_request = new XMLHttpRequest();
    http_request.open('GET', keepAliveUrl);
    http_request.send(null);
    //console.log(keepAliveUrl);
    //console.log(':)');
};
//setInterval(KeepAlive, 200000);



function verificarConexionInternet() {
    if (navigator.onLine) {
        console.log('Conexión a Internet activa');
        if (internetAlertShown) {
            internetAlertShown = false;
        }
    } else {
        console.log('No se pudo establecer conexión a Internet');
        if (!internetAlertShown) {
            bootbox.alert("No hay conexión a Internet. Por favor, cierre sesión y vuelva a iniciar sesión cuando tenga conexión a Internet.", function () {
                window.location.href = 'https://siidgac.mtc.gob.pe/';
            });
            internetAlertShown = true;
        }
    }
}
setInterval(verificarConexionInternet, 10000); 

