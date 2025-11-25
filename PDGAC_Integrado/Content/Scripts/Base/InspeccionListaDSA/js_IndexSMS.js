var internetAlertShown = false;
$(document).ready(function () {
    getLocation();
    var inspecion_lista = $("#XID_INSPECCION_LISTA_DSA").val();

    $("#signature").jSignature({ width: 250, height: 200, color: "#000000", lineWidth: 3, "background-color": "#BDBDBD" });
    $("#signatureInsp").jSignature({ width: 250, height: 200, color: "#000000", lineWidth: 3, "background-color": "#BDBDBD" });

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
        allowedFileExtensions: ['pdf', 'docx', 'doc', 'jpg', 'png']
    });

    $("#NUMERO_OI").autoNumeric('init', { vMin: 0, vMax: 9999999999999999999999999, aSep: '' });

    
    if ($('input[id=o_T_GEND_FIRMA_INSPECCIONADO_FLG_FIRMO_INSPECCION]:checked').val() == "true") {
        $(".divDatosInspeccion").addClass("col-lg-6").removeClass("col-lg-12");
        $(".divFirmaInspeccion").removeClass("hidden");
    }
    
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
                    if (validRepresentante()) {
                        if (validaContenido()) {
                            if (validAuditado()) {
                                saveGeneral();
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

    //enviar correo
    $("#btnSenMessage").click(function () {

        if (validGeneral()) { 
            if (validRepresentante()) {
                if (validaContenido()) {
                    if (validAuditado()) {
                        saveEnvioCorreo();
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

    $(".cmbListaInspeccion").each(function () {
        var identificador = $(this).attr("identificador");
        var dataColor = $(this).find(':selected').attr('data-color');

        // Establecer el color de fondo de la columna si hay un valor seleccionado
        if (dataColor) {
            $("#filaContenido_" + identificador + " td:nth-child(8)").css('background-color', dataColor);
        }
    });
    $(".cmbListaInspeccion").change(function () {
        
        var identi = $(this).attr("identificador");
        
        var dataColor = $(this).find(':selected').attr('data-color');
        console.log(dataColor);
        $("#filaContenido_" + identi).find('td:nth-child(8)').css('background-color', dataColor);

        
        var dataPuntaje = $(this).find(':selected').attr('data-puntaje');
        
        var peso = parseFloat($("#PESO_" + identi).val().replace(',', '.'));
        
        var resultado;

        
        if (peso === '' || isNaN(peso) || typeof dataPuntaje === 'undefined' ) {
            resultado = 0;
        } else {
            peso = parseFloat(peso);
            resultado = dataPuntaje * peso;

            if (!Number.isInteger(resultado)) {
                resultado = resultado.toFixed(2).replace('.', ',');
            }
        }

        $("#PUNTOS_" + identi).val(resultado);

        
        var cmbInspeccion = $("#cmbListaResutado_" + identi + " option:selected").val();
        
        if (cmbInspeccion != "" && cmbInspeccion != null) {

            if (validGeneral()) {                
                if (validRepresentante()) {
                    saveComboGeneral();
                    //if (dataMultiple === 1 || dataMultiple % 5 === 0) {                        
                    //    saveComboGeneral();
                    //} 
                } else {
                    $("#cmbListaResutado_" + identi).val('');
                }
            } else {
                $("#cmbListaResutado_" + identi).val('');
            }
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

    });

    //Deshabilitar botones
    $("#btnAddPersonal").toggleDisable();
    $("#btnAddRepresentante").toggleDisable();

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

    $(".inputDecimal").autoNumeric('init', { vMin: '0.00', vMax: '9999999999999999999999999.99', aSep: '', aDec: ',' });
   

    loadPersonalAeronautico();
    loadRepresentante();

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

    $("#ID_INSPECTOR_COLABORADOR").kendoMultiSelect({
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function (e) {
            if ($("#ID_INSPECTOR_COLABORADOR").data("kendoMultiSelect").value().indexOf(0) >= 0) {
                this.value([0]);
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

    
    $('#FLG_SATISFACTORIA').bootstrapToggle({
        on: 'SI',
        off: 'NO'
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
    
});

function descargarLista(In_Lista_Verificacion) {

    var Index = $("#XID_INSPECCION_LISTA_DSA").val(); 
    var strRuta = "/InspeccionListaDSA/PrintListaVerificacionBase?";
    strRuta += "In_Inspeccion_Lista=" + Index;
    strRuta += "&In_Lista_Verificacion=" + In_Lista_Verificacion;

    window.open(strRuta);
}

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
                        XFECHA_APTO_MEDICO: $.trim($("#XFECHA_APTO_MEDICO").val()),
                        FLG_VENCIDO_TRIPULANTE: $("#FLG_VENCIDO_TRIPULANTE").val()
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

        var gridRepresentante = $("#gridRepresentante").data("kendoGrid").dataSource.data();
        var flg = true;


        $.each(gridRepresentante, function (index, item) {
            if ($.trim(item.NUMERO_DOCUMENTO) == $.trim($("#NUMERO_DOCUMENTO").val())) {
                bootbox.alert("El representante ya está agregado");
                flg = false;
                return false;
            }
            if ($.trim(item.CORREO) == $.trim($("#CORREO").val())) {
                bootbox.alert("El correo ya se encuentra asociado a la persona con número de documento " + item.NUMERO_DOCUMENTO);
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

    if ($("#NUMERO_TELEFONO").val().trim() == "") {
        flg = false;
        objData.push({ "NUMERO_TELEFONO": [{ ErrorMessage: "Debe ingresar el número de teléfono" }] })
    }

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




//Function valida datos generales
function validGeneral() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    var flag_lugar = $("#FLG_LUGAR").val();
    var tipo_lugar = $("#ID_TIPO_LUGAR").data("kendoComboBox").value();
    var FechaInspeccion = isDate($("#FECHA_INSPECCION").val());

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
                    objData.push({ "ID_AERODROMO_INICIO": [{ ErrorMessage: "Debe seleccionar el aeródromo" }] });
                    $("#ID_AERODROMO_INICIO").data("kendoComboBox").focus();
                }
                if ($("#ID_AERODROMO_FIN").data("kendoComboBox").value() == null || $("#ID_AERODROMO_FIN").data("kendoComboBox").value() == "") {
                    flg = false;
                    $('[aria-owns="ID_AERODROMO_FIN_listbox"]').parents("span").addClass("valError");
                    objData.push({ "ID_AERODROMO_FIN": [{ ErrorMessage: "Debe seleccionar el aeródromo fin" }] });
                    $("#ID_AERODROMO_FIN").data("kendoComboBox").focus();
                }
            }
            else if (tipo_lugar == 941) {
                if ($("#XPAIS").data("kendoComboBox").value() == null || $("#XPAIS").data("kendoComboBox").value() == "") {
                    flg = false;
                    $('[aria-owns="XPAIS_listbox"]').parents("span").addClass("valError");
                    objData.push({ "XPAIS": [{ ErrorMessage: "Debe seleccionar el país" }] });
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
                    objData.push({ "ID_HELIPUERTO_INICIO": [{ ErrorMessage: "Debe seleccionar el helipuerto" }] });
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

    if ($("#ID_INSPECTOR_COLABORADOR").data("kendoMultiSelect").value() == null || $("#ID_INSPECTOR_COLABORADOR").data("kendoMultiSelect").value() == "") {
        flg = false;
        $('[aria-owns="ID_INSPECTOR_COLABORADOR_taglist ID_INSPECTOR_COLABORADOR_listbox"]').parent("div").addClass("valError");
        objData.push({ "ID_INSPECTOR_COLABORADOR_rpt1": [{ ErrorMessage: "Debe seleccionar una razón social como mínimo" }] })
        $("#ID_INSPECTOR_COLABORADOR").data("kendoMultiSelect").input.focus();
    }
    /*
    if ($("#TEMPERATURA_DESPEGUE").val().trim() == "") {
        flg = false;
        objData.push({ "TEMPERATURA_DESPEGUE": [{ ErrorMessage: "Debe ingresar la descripción" }] })
    }
    if ($("#ID_UNIDAD_DESPEGUE").val().trim() == "") {
        flg = false;
        objData.push({ "ID_UNIDAD_DESPEGUE": [{ ErrorMessage: "Debe ingresar la ID_UNIDAD_DESPEGUE" }] })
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
            
            var ident = $(this).attr("identificador");

            console.log(element);
            var valorTexto = $("#filaContenido_" +ident + " td:nth-child(3)").text();

            if ($(element).find("#cmbListaResutado_" + ident).val() == "0" || $(element).find("#cmbListaResutado_" + ident).val() == "") {
                flg = false;
                flagfila = false;
                errorObject("cmbListaResutado_" + ident);
                $("#cmbListaResutado_" + ident).focus();
            }
            if ($(element).find("#PESO_" + ident).val() == "") {
                flg = false;
                flagfila = false;
                errorObject("PESO_" + ident);
                $("#PESO_" + ident).focus();
            }
            if ($(element).find("#PUNTOS_" + ident).val() == "") {
                flg = false;
                flagfila = false;
                errorObject("PUNTOS_" + ident);
                $("#PUNTOS_" + ident).focus();
            }
            if ($(element).find("#OBS_LOGRO_" + ident).val() == "") {
                flg = false;
                flagfila = false;
                errorObject("OBS_LOGRO_" + ident);
                $("#OBS_LOGRO_" + ident).focus();
            }
            if ($(element).find("#OBSERVACION_" + ident).val() == "") {
                flg = false;
                flagfila = false;
                errorObject("OBSERVACION_" + ident);
                $("#OBSERVACION_" + ident).focus();
            }
           
            
            if (!flagfila) {
                objData.push({ "cmbListaResutado_": [{ ErrorMessage: "Debe seleccionar todas las opciones del item " + valorTexto + " a evaluar de la Lista de Verificación: " + panel }] })
                $("#accordion .listapanel").removeClass("collapse").addClass("collapse in");
                $("#cmbListaResutado_" + ident).focus();
                flagfila = true;
            }
            

        });




    });

    if (flg) {
        
        $("#divErrorContenido").hide();
    }
    else {
        $("#divErrorContenido").html('<strong>No se puede grabar</strong><ul id="ulListaErrorContenido"></ul>');
        errorAddJS("divErrorContenido", "ulListaErrorContenido", objData)
        
    }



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
        ID_INSPECTOR_COLABORADOR: $("#ID_INSPECTOR_COLABORADOR").data("kendoMultiSelect").value()

    }
    //console.log(T_GENM_INSPECCION_LISTA_DSA);
        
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
            ID_RAP_LISTA_DSA: $(element).find("#ID_RAP_LISTA_DSA_" + ident).val(),
            PESO: $(element).find("#PESO_" + ident).val(),
            PUNTOS: $(element).find("#PUNTOS_" + ident).val(),
            OBS_LOGRO: $(element).find("#OBS_LOGRO_" + ident).val()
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
    console.log(l_Contenido);
    

    var sumaTotalPesos = 0;
    $(".clspeso").each(function () {
        // Obtener el valor del campo
        var valorPeso = $(this).val().replace(',', '.'); // Eliminar comas si existen
        // Convertir el valor a número flotante
        var numeroPeso = parseFloat(valorPeso);

        // Verificar que el valor convertido es un número válido
        if (!isNaN(numeroPeso)) {
            sumaTotalPesos += numeroPeso;
        }
    });

    // Calcular la suma total de los valores en los campos con la clase clspuntos
    var sumaTotalPuntos = 0;
    $(".clspuntos").each(function () {
        // Obtener el valor del campo
        var valorPuntos = $(this).val().replace(',', '.'); // Eliminar comas si existen
        // Convertir el valor a número flotante
        var numeroPuntos = parseFloat(valorPuntos);

        // Verificar que el valor convertido es un número válido
        if (!isNaN(numeroPuntos)) {
            sumaTotalPuntos += numeroPuntos;
        }
    });


    var conteoOpciones = [
        { "ID_TIPO_ORIENTACION_LV": 1, "TOTAL": 0, "TOTAL_PESO": 0, "TOTAL_PUNTOS": 0}, // P
        { "ID_TIPO_ORIENTACION_LV": 2, "TOTAL": 0, "TOTAL_PESO": 0, "TOTAL_PUNTOS": 0 }, // S
        { "ID_TIPO_ORIENTACION_LV": 3, "TOTAL": 0, "TOTAL_PESO": 0, "TOTAL_PUNTOS": 0 }, // O
        { "ID_TIPO_ORIENTACION_LV": 4, "TOTAL": 0, "TOTAL_PESO": 0, "TOTAL_PUNTOS": 0 }, // E
        { "ID_TIPO_ORIENTACION_LV": 5, "TOTAL": 0, "TOTAL_PESO": 0, "TOTAL_PUNTOS": 0 }, // NI
        { "ID_TIPO_ORIENTACION_LV": 21, "TOTAL": 0, "TOTAL_PESO": 0, "TOTAL_PUNTOS": 0 } // NA
    ];

    for (var i = 0; i < conteoOpciones.length; i++) {
        conteoOpciones[i].TOTAL_PESO = parseFloat(sumaTotalPesos.toFixed(2));
        conteoOpciones[i].TOTAL_PUNTOS = parseFloat(sumaTotalPuntos.toFixed(2));
    }
    //console.log(conteoOpciones);

    $(".cmbListaInspeccion").each(function () {
        var valorSeleccionado = $(this).val();

        for (var i = 0; i < conteoOpciones.length; i++) {
            if (parseInt(valorSeleccionado) === conteoOpciones[i].ID_TIPO_ORIENTACION_LV) {
                conteoOpciones[i].TOTAL++;
                break;
            }
        }
    });
    




    $.ajax({
        datatype: 'json',
        contentType: "application/json",
        url: '/InspeccionListaDSA/SaveListaSMS',
        type: 'POST',
        data: JSON.stringify({
            o_T_GENM_INSPECCION_LISTA_DSA: T_GENM_INSPECCION_LISTA_DSA,           
            list_Representante: l_Representante,
            list_Contenido: l_Contenido,            
            list_Detalle_Contenido: l_Detalle_Contenido,
            l_Firma: l_Firma,
            o_T_GEND_FIRMA_INSPECCIONADO: T_GEND_FIRMA_INSPECCIONADO,
            l_Tipo_Orientacion: conteoOpciones,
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

                $(".btnadjuntararchivo").toggleEnable();
                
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

    var T_GENM_INSPECCION_LISTA_DSA = {
        XID_INSPECCION_LISTA_DSA: $("#XID_INSPECCION_LISTA_DSA").val(),
        XID_LISTA_VERIFICACION_DSA: $("#XID_LISTA_VERIFICACION_DSA").val(),
        XID_ACTIVIDAD_DS: $("#XID_ACTIVIDAD_DS").val(),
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
        NUMERO_OI: $("#NUMERO_OI").val(),
        LATITUD_GD: $("#LATITUD_GD").val(),
        LATITUD_GMS: $("#LATITUD_GMS").val(),
        LONGITUD_GD: $("#LONGITUD_GD").val(),
        LONGITUD_GMS: $("#LONGITUD_GMS").val(),
        ID_INSPECTOR_COLABORADOR: $("#ID_INSPECTOR_COLABORADOR").data("kendoMultiSelect").value(),
        ID_COORDINACION_TECNICA: $("#ID_COORDINACION_TECNICA").val()
    }
    //console.log(T_GENM_INSPECCION_LISTA_DSA);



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
            ID_RAP_LISTA_DSA: $(element).find("#ID_RAP_LISTA_DSA_" + ident).val(),
            PESO: $(element).find("#PESO_" + ident).val(),
            PUNTOS: $(element).find("#PUNTOS_" + ident).val(),
            OBS_LOGRO: $(element).find("#OBS_LOGRO_" + ident).val()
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

    //console.log(T_GEND_FIRMA_INSPECCIONADO);

    var sumaTotalPesos = 0;
    $(".clspeso").each(function () {
        // Obtener el valor del campo
        var valorPeso = $(this).val().replace(',', '.'); // Eliminar comas si existen
        // Convertir el valor a número flotante
        var numeroPeso = parseFloat(valorPeso);

        // Verificar que el valor convertido es un número válido
        if (!isNaN(numeroPeso)) {
            sumaTotalPesos += numeroPeso;
        }
    });

    // Calcular la suma total de los valores en los campos con la clase clspuntos
    var sumaTotalPuntos = 0;
    $(".clspuntos").each(function () {
        // Obtener el valor del campo
        var valorPuntos = $(this).val().replace(',', '.'); // Eliminar comas si existen
        // Convertir el valor a número flotante
        var numeroPuntos = parseFloat(valorPuntos);

        // Verificar que el valor convertido es un número válido
        if (!isNaN(numeroPuntos)) {
            sumaTotalPuntos += numeroPuntos;
        }
    });


    var conteoOpciones = [
        { "ID_TIPO_ORIENTACION_LV": 1, "TOTAL": 0, "TOTAL_PESO": 0, "TOTAL_PUNTOS": 0 }, // P
        { "ID_TIPO_ORIENTACION_LV": 2, "TOTAL": 0, "TOTAL_PESO": 0, "TOTAL_PUNTOS": 0 }, // S
        { "ID_TIPO_ORIENTACION_LV": 3, "TOTAL": 0, "TOTAL_PESO": 0, "TOTAL_PUNTOS": 0 }, // O
        { "ID_TIPO_ORIENTACION_LV": 4, "TOTAL": 0, "TOTAL_PESO": 0, "TOTAL_PUNTOS": 0 }, // E
        { "ID_TIPO_ORIENTACION_LV": 5, "TOTAL": 0, "TOTAL_PESO": 0, "TOTAL_PUNTOS": 0 }, // NI
        { "ID_TIPO_ORIENTACION_LV": 21, "TOTAL": 0, "TOTAL_PESO": 0, "TOTAL_PUNTOS": 0 } // NA
    ];

    for (var i = 0; i < conteoOpciones.length; i++) {
        conteoOpciones[i].TOTAL_PESO = parseFloat(sumaTotalPesos.toFixed(2));
        conteoOpciones[i].TOTAL_PUNTOS = parseFloat(sumaTotalPuntos.toFixed(2));
    }

    $(".cmbListaInspeccion").each(function () {
        var valorSeleccionado = $(this).val();

        for (var i = 0; i < conteoOpciones.length; i++) {
            if (parseInt(valorSeleccionado) === conteoOpciones[i].ID_TIPO_ORIENTACION_LV) {
                conteoOpciones[i].TOTAL++;
                break;
            }
        }
    });


    $.ajax({
        datatype: 'json',
        contentType: "application/json",
        url: '/InspeccionListaDSA/SaveListaSMS',
        type: 'POST',
        data: JSON.stringify({
            o_T_GENM_INSPECCION_LISTA_DSA: T_GENM_INSPECCION_LISTA_DSA,
            list_Representante: l_Representante,
            list_Contenido: l_Contenido,
            list_Detalle_Contenido: l_Detalle_Contenido,
            l_Firma: l_Firma,
            o_T_GEND_FIRMA_INSPECCIONADO: T_GEND_FIRMA_INSPECCIONADO,
            l_Tipo_Orientacion: conteoOpciones,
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

                if (data.flag_satis) {
                    //url = data.url + data.Id_Plan_DS;
                    url = data.url;
                    window.location = url;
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

function saveEnvioCorreo() {

    var datoflag = false;

    var T_GENM_INSPECCION_LISTA_DSA = {
        XID_INSPECCION_LISTA_DSA: $("#XID_INSPECCION_LISTA_DSA").val(),
        XID_LISTA_VERIFICACION_DSA: $("#XID_LISTA_VERIFICACION_DSA").val(),
        XID_ACTIVIDAD_DS: $("#XID_ACTIVIDAD_DS").val(),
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
        ID_INSPECTOR_COLABORADOR: $("#ID_INSPECTOR_COLABORADOR").data("kendoMultiSelect").value()
    }
    console.log(T_GENM_INSPECCION_LISTA_DSA);

    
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
            ID_RAP_LISTA_DSA: $(element).find("#ID_RAP_LISTA_DSA_" + ident).val(),
            PESO: $(element).find("#PESO_" + ident).val(),
            PUNTOS: $(element).find("#PUNTOS_" + ident).val(),
            OBS_LOGRO: $(element).find("#OBS_LOGRO_" + ident).val()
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

    var sumaTotalPesos = 0;
    $(".clspeso").each(function () {
        // Obtener el valor del campo
        var valorPeso = $(this).val().replace(',', '.'); // Eliminar comas si existen
        // Convertir el valor a número flotante
        var numeroPeso = parseFloat(valorPeso);

        // Verificar que el valor convertido es un número válido
        if (!isNaN(numeroPeso)) {
            sumaTotalPesos += numeroPeso;
        }
    });

    // Calcular la suma total de los valores en los campos con la clase clspuntos
    var sumaTotalPuntos = 0;
    $(".clspuntos").each(function () {
        // Obtener el valor del campo
        var valorPuntos = $(this).val().replace(',', '.'); // Eliminar comas si existen
        // Convertir el valor a número flotante
        var numeroPuntos = parseFloat(valorPuntos);

        // Verificar que el valor convertido es un número válido
        if (!isNaN(numeroPuntos)) {
            sumaTotalPuntos += numeroPuntos;
        }
    });


    var conteoOpciones = [
        { "ID_TIPO_ORIENTACION_LV": 1, "TOTAL": 0, "TOTAL_PESO": 0, "TOTAL_PUNTOS": 0 }, // P
        { "ID_TIPO_ORIENTACION_LV": 2, "TOTAL": 0, "TOTAL_PESO": 0, "TOTAL_PUNTOS": 0 }, // S
        { "ID_TIPO_ORIENTACION_LV": 3, "TOTAL": 0, "TOTAL_PESO": 0, "TOTAL_PUNTOS": 0 }, // O
        { "ID_TIPO_ORIENTACION_LV": 4, "TOTAL": 0, "TOTAL_PESO": 0, "TOTAL_PUNTOS": 0 }, // E
        { "ID_TIPO_ORIENTACION_LV": 5, "TOTAL": 0, "TOTAL_PESO": 0, "TOTAL_PUNTOS": 0 }, // NI
        { "ID_TIPO_ORIENTACION_LV": 21, "TOTAL": 0, "TOTAL_PESO": 0, "TOTAL_PUNTOS": 0 } // NA
    ];

    for (var i = 0; i < conteoOpciones.length; i++) {
        conteoOpciones[i].TOTAL_PESO = parseFloat(sumaTotalPesos.toFixed(2));
        conteoOpciones[i].TOTAL_PUNTOS = parseFloat(sumaTotalPuntos.toFixed(2));
    }

    $(".cmbListaInspeccion").each(function () {
        var valorSeleccionado = $(this).val();

        for (var i = 0; i < conteoOpciones.length; i++) {
            if (parseInt(valorSeleccionado) === conteoOpciones[i].ID_TIPO_ORIENTACION_LV) {
                conteoOpciones[i].TOTAL++;
                break;
            }
        }
    });
        

    $.ajax({
        datatype: 'json',
        contentType: "application/json",
        url: '/InspeccionListaDSA/SaveListaSMS',
        type: 'POST',
        data: JSON.stringify({
            o_T_GENM_INSPECCION_LISTA_DSA: T_GENM_INSPECCION_LISTA_DSA,
            list_Representante: l_Representante,
            list_Contenido: l_Contenido,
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




function comeBack() {
    //var Id_Plan_VG = $("#XID_PLAN_VIGILANCIA_DS").val()

    //url = "/Inspeccion/IndexAirOpe?Index=" + Id_Plan_VG;
    //url = "/PlanVigilanciaAnualAir/IndexInspectorAirOpe";
    //window.location = url;
    
    var href = $('.btncomeback').attr('href');
    if (href) {
        window.location.href = href;
    }
   

}


function ExportarLista() {

    //var Index = $("#XID_INSPECCION_LISTA_DSA").val();
    var Index = $("#XID_ACTIVIDAD_DS").val();
    
    var strRuta = "/InspeccionListaDSA/PrintListaVerificacionSMS?";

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
        
        if (validRepresentante()) {
            saveComboGeneral();
        } else {
            $("#accordion .listapanel").removeClass("collapse").addClass("collapse in");
        }            
       
    } else {
        
        $("#accordion .listapanel").removeClass("collapse").addClass("collapse in");
        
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




