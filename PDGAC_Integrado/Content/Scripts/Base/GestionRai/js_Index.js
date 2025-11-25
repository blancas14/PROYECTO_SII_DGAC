$(document).ready(function () {

    var currentDataItem = null;

    var fecha = new Date();
    var aaaa = fecha.getFullYear();
    var mm = fecha.getMonth() + 1;;
    var dia = fecha.getDate();

    $("#FECHA_SUCESO").css("width", "100%").kendoDatePicker({
        max: new Date(aaaa, parseInt(mm) - 1, parseInt(dia))
    });

    $('[data-tool="tooltip"]').tooltip();
    $('#datetimepickerHoraRegistro').clockpicker();
    $("#btnRefreshMatricula").toggleDisable();
    $("#btnRefreshPersonal").hide();

    $("#l_ID_TAXONOMIA_SUCESO").css("width", "100%").kendoMultiSelect({
        dataTextField: "DESCRIPCION",
        dataValueField: "ID_TAXONOMIA_SUCESO",
        placeholder: "[SELECCIONE]",
        itemTemplate: '<div class="categoria-list">' +
            '<h5 class="fw-semibold">#: data.DESCRIPCION.split("|")[0] #</h5>' +
            '<p class="small">#: data.DESCRIPCION.split("|")[1] #</p>' +
            '</div>',
        //tagTemplate: '#: data.DESCRIPCION.split(" |")[0] #',
        filter: "contains",
        maxSelectedItems: 1
    });

    $('#file_archivo').fileinput({
        language: 'es',
        showUpload: false,
        maxFileSize: 5242880,
        maxFileCount: 5,
        showPreview: false,
        browseLabel: '',
        removeLabel: '',
        allowedFileExtensions: ['docx', 'xlsx', 'pptx', 'pdf', 'doc', 'xls', 'ppt', 'png', 'jpg', 'jpeg', 'txt', 'avi', 'mpeg', 'rar', 'zip', 'mp4']
    });

    $("#ID_LUGAR_OCURRENCIA").kendoComboBox({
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

    $("#XID_TIPO_LICENCIA").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            // selectedIndex of -1 indicates custom value
            $("#divErrorDatosTripulante").hide();
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }

            LimpiarPersonalAeronautico();
            $("#NRO_LICENCIA").val('');

        }
    });

    $("#l_ID_AREA_RESTRICTIVA_RAI").kendoMultiSelect({
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {

            var selectedValues = this.value();
            var selectedItems = this.dataItems();

            var itemsCoordinacion50 = selectedItems.filter(function (item) {
                var parts = item.value.split("^");
                return parts.length === 2 && parts[1] === "50";
            });

            var itemsNoCoordinacion50 = selectedItems.filter(function (item) {
                var parts = item.value.split("^");
                return parts.length === 2 && parts[1] !== "50";
            });

            var itemsZeroOrEmpty = selectedItems.filter(function (item) {
                var parts = item.value.split("^");
                return parts.length === 2 && (parts[1] === "0" || parts[1] === "");
            });


            if (itemsZeroOrEmpty.length > 0) {
                this.value([itemsZeroOrEmpty[itemsZeroOrEmpty.length - 1].value]);
                this.enable(false);
                $("#btnSaveRai").show();
                $("#btnDesaprobarRai").show();
                $("#btnProcesarRai").hide();

            } else {
                if (itemsNoCoordinacion50.length > 0) {
                    // Si hay al menos un ítem que no es de coordinación 50, limpiar y mantener solo ese ítem
                    this.value([itemsNoCoordinacion50[itemsNoCoordinacion50.length - 1].value]); // Seleccionar el último ítem no 50
                    this.enable(false);
                    $("#btnProcesarRai").show();
                    $("#btnSaveRai").hide();
                    $("#btnDesaprobarRai").hide();
                } else if (itemsCoordinacion50.length > 0) {

                    $("#btnSaveRai").show();
                    $("#btnDesaprobarRai").show();
                    $("#btnProcesarRai").hide();
                    this.enable(true);
                }
            }



        }
    });

    $("#l_ID_TIPO_OCURRENCIA_RAI").kendoMultiSelect({
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            var selectedValues = cmb.value();

        }
    });

    $("#XID_PRECATEGORIZACION_RAI").kendoComboBox({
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

    $("#XID_FASE_VUELO_RAI").kendoComboBox({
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
    //Datos Basicos

    $("#gridDatosBasico").on("click", ".k-grid-EliminarInfo", function (e) {
        e.preventDefault();
        var grid = $("#gridDatosBasico").data("kendoGrid");
        var dataItem = grid.dataItem($(this).closest("tr"));
        //var itemData = grid.dataItem(grid.select());

        bootbox.confirm("¿Está seguro de eliminar la matricula " + dataItem.MATRICULA + " ?", function (res) {
            if (res) {
                grid.dataSource.remove(dataItem);

            }
        });

    });

    $(".clscomboRap").kendoComboBox({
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

    //Datos Aeronave
    loadDatosBasico();

    $("#MATRICULA").blur(function (e) {
        if ($("#MATRICULA").val() != "") {

            $("#divErrorDatosBasico").hide();
            LimpiarMatricula();

            $.ajax({
                dataType: "json",
                url: "/NotificacionObligatoria/getNameMatricula",
                data: {
                    Index: $("#MATRICULA").val()
                },
                beforeSend: function () {
                    bloquoteObject();
                },
                success: function (data) {

                    if (!data.valid) {

                        errorAddMessage("divErrorDatosBasico", "ulListaErrorDatosBasico", data.message);

                    }
                    else {

                        if (!data.valid2) {
                            $('#ID_AERONAVE_PA').val(0);
                            $('#ID_PERSONA_JURIDICA_RAI').val(0);
                            $('#XID_MODELO_PA').val('');
                            $('#DESC_MODELO').val('');
                            $('#NRO_SERIE').val('');
                            $('#DESC_EMPRESA').val('');
                            $('#XID_FABRICANTE_PA').val('');
                            $('#DESC_FABRICANTE').val('');
                            $("#DESC_MODELO").toggleEnable();
                            $("#DESC_EMPRESA").toggleEnable();
                            $('#FLG_MATRICULA_DGAC').bootstrapToggle('off');
                            $('#matTrue').hide();
                            $('#matFalse').show();
                            $("#btnRefreshMatricula").toggleEnable();
                            $("#MATRICULA").toggleDisable();
                        }
                        else {
                            $('#ID_AERONAVE_PA').val(data.dato.ID_AERONAVE_PA);
                            $('#ID_PERSONA_JURIDICA_RAI').val(data.dato.ID_PERSONA_JURIDICA);
                            $('#XID_MODELO_PA').val(data.dato.XMODELO_PA);
                            $('#DESC_MODELO').val(data.dato.XDESMODELO);
                            $('#NRO_SERIE').val(data.dato.NUMERO_SERIE);
                            $('#DESC_EMPRESA').val(data.dato.RAZON_SOCIAL);
                            $('#XID_FABRICANTE_PA').val(data.dato.XFABRICANTE_PA);
                            $('#DESC_FABRICANTE').val(data.dato.XFABRIMODEL);
                            $("#DESC_MODELO").toggleDisable();
                            $("#DESC_EMPRESA").toggleDisable();
                            $('#FLG_MATRICULA_DGAC').bootstrapToggle('on');
                            $('#matFalse').hide();
                            $('#matTrue').show();
                            $("#btnRefreshMatricula").toggleEnable();
                            $("#MATRICULA").toggleDisable();
                        }

                    }

                    desbloqObject();

                }
            });
        }
    });

    $("#FLG_OCURRENCIA").bootstrapToggle({
        on: 'OACI',
        off: 'OTRO'
    });

    $('#FLG_OCURRENCIA').change(function () {
        var chk = $(this).prop('checked');
        //$("#divErrorMatricula").hide();
        if (chk) {
            $("#divOcurrenciaOn").show();
            $("#divOcurrenciaOff").hide();

            $("#ID_LUGAR_OCURRENCIA").data("kendoComboBox").value('');
            $("#LUGAR_OCURRENCIA").val('');
        }
        else {
            $("#divOcurrenciaOn").hide();
            $("#divOcurrenciaOff").show();

            $("#ID_LUGAR_OCURRENCIA").data("kendoComboBox").value('');
            $("#LUGAR_OCURRENCIA").val('');
        }
    });

    $("#FLG_ORIGEN").bootstrapToggle({
        on: 'OACI',
        off: 'OTRO'
    });

    $('#FLG_ORIGEN').change(function () {
        var chk = $(this).prop('checked');
        //$("#divErrorMatricula").hide();
        if (chk) {
            $("#divOrigenOn").show();
            $("#divOrigenOff").hide();

            $("#ID_AERODROMO_ORIGEN").data("kendoComboBox").value('');
            $("#DESC_ORIGEN").val('');
        }
        else {
            $("#divOrigenOn").hide();
            $("#divOrigenOff").show();

            $("#ID_AERODROMO_ORIGEN").data("kendoComboBox").value('');
            $("#DESC_ORIGEN").val('');
        }
    });

    $("#FLG_DESTINO").bootstrapToggle({
        on: 'OACI',
        off: 'OTRO'
    });

    $('#FLG_DESTINO').change(function () {
        var chk = $(this).prop('checked');
        if (chk) {
            $("#divDestinoOn").show();
            $("#divDestinoOff").hide();

            $("#ID_AERODROMO_DESTINO").data("kendoComboBox").value('');
            $("#DESC_DESTINO").val('');
        }
        else {
            $("#divDestinoOn").hide();
            $("#divDestinoOff").show();

            $("#ID_AERODROMO_DESTINO").data("kendoComboBox").value('');
            $("#DESC_DESTINO").val('');
        }
    });

    var maxLength = 4000;
    $("#OBS_SUCESO").keyup(function () {
        var length = $(this).val().length;
        var length = maxLength - length;
        $('#charsObSuceso').text(length + ' caracteres restantes');
    });

    $(".clsradio").click(function () {
        var radioValue = $("input[name='inlineRadioBus']:checked").val();
        console.log(radioValue);
        $("#divErrorDatosTripulante").hide();
        if (radioValue == "1") {

            $("#divNombreAeronautico").show();
            $("#divTipoLicencia").hide();

            $("#NRO_LICENCIA").val('');
            $("#XID_TIPO_LICENCIA").data("kendoComboBox").value('');
            $("#NOMBRE_COMPLETO").val('');

            $("#ID_PERSONAL_AERONAUTICO").val('0');
            $("#NOMBRES").val('');
            $("#APELLIDO_PATERNO").val('');
            $("#APELLIDO_MATERNO").val('');
            $("#DESC_TIPO_LICENCIA").val('');
            $("#ID_LICENCIA").val('0');
            $("#ID_TIPO_LICENCIA").val('0');

            $("#NOMBRE_COMPLETO").toggleEnable();
            $("#btnClearPersonaLic").toggleEnable();

        } else {

            $("#divNombreAeronautico").show();
            $("#divTipoLicencia").show();

            $("#NRO_LICENCIA").val('');
            $("#XID_TIPO_LICENCIA").data("kendoComboBox").value('');
            $("#NOMBRE_COMPLETO").val('');

            $("#ID_PERSONAL_AERONAUTICO").val('0');
            $("#NOMBRES").val('');
            $("#APELLIDO_PATERNO").val('');
            $("#APELLIDO_MATERNO").val('');
            $("#DESC_TIPO_LICENCIA").val('');
            $("#ID_LICENCIA").val('0');
            $("#ID_TIPO_LICENCIA").val('0');

            $("#NOMBRE_COMPLETO").toggleDisable();
            $("#btnClearPersonaLic").toggleDisable();
        }
    });

    $('#NOMBRE_COMPLETO').typeahead({
        source: function (query, process) {
            if (query.length > 2) {
                return $.getJSON(
                    '/NotificacionObligatoria/ListarPersonal',
                    { In_Criterio: query },
                    function (data) {
                        var dato = [];
                        $.each(data.l_Autocomplete, function (index, item) {
                            dato.push({
                                NOMBRE_COMPLETO: item.NOMBRE_COMPLETO,
                                ID_PERSONAL_AERONAUTICO: item.ID_PERSONAL_AERONAUTICO,
                                ID_LICENCIA: item.ID_LICENCIA,
                                NOMBRES: item.NOMBRES,
                                APELLIDO_PATERNO: item.APELLIDO_PATERNO,
                                APELLIDO_MATERNO: item.APELLIDO_MATERNO,
                                DESC_TIPO_LICENCIA: item.DESCRIPCION_ESPANOL,
                                NRO_LICENCIA: item.NRO_LICENCIA,
                                ID_TIPO_LICENCIA: item.ID_TIPO_LICENCIA
                            });
                        });
                        return process(dato);

                    });
            }
        },
        displayText: function (item) { return item.NOMBRE_COMPLETO; },
        updater: function (item) {

            $("#ID_PERSONAL_AERONAUTICO").val(item.ID_PERSONAL_AERONAUTICO);
            $("#NOMBRES").val(item.NOMBRES);
            $("#APELLIDO_PATERNO").val(item.APELLIDO_PATERNO);
            $("#APELLIDO_MATERNO").val(item.APELLIDO_MATERNO);
            $("#ID_TIPO_LICENCIA").val(item.ID_TIPO_LICENCIA);
            $("#ID_LICENCIA").val(item.ID_LICENCIA);
            $("#NRO_LICENCIA").val(item.NRO_LICENCIA);
            $("#DESC_TIPO_LICENCIA").val(item.DESC_TIPO_LICENCIA);
            $("#NOMBRE_COMPLETO").toggleDisable();
            return item.NOMBRE_COMPLETO;


        }
    });


    $('#NOMBRE_SUPERVISOR').typeahead({
        source: function (query, process) {
            if (query.length > 2) {
                return $.getJSON(
                    '/NotificacionObligatoria/ListarPersonalNav',
                    { In_Criterio: query },
                    function (data) {
                        var dato = [];
                        $.each(data.l_Autocomplete, function (index, item) {
                            dato.push({
                                ID_LICENCIA: item.ID_LICENCIA,
                                ID_TIPO_DOCUMENTO: item.ID_TIPO_DOCUMENTO,
                                NUMERO_DOCUMENTO: item.NUMERO_DOCUMENTO,
                                NOMBRE_COMPLETO: item.NOMBRE_COMPLETO,
                                NOMBRES: item.NOMBRES,
                                APELLIDO_PATERNO: item.APELLIDO_PATERNO,
                                APELLIDO_MATERNO: item.APELLIDO_MATERNO,
                                DESC_TIPO_LICENCIA: item.DESCRIPCION_ESPANOL,
                                NRO_LICENCIA: item.NRO_LICENCIA
                            });
                        });
                        return process(dato);

                    });
            }
        },
        displayText: function (item) { return item.NOMBRE_COMPLETO; },
        updater: function (item) {
            console.log(item)
            $("#ID_LICENCIA_NOT").val(item.ID_LICENCIA);
            //$("#ID_TIPO_DOCUMENTO_NOT").val(item.ID_TIPO_DOCUMENTO);
            //$("#NUMERO_DOCUMENTO_NOT").val(item.NUMERO_DOCUMENTO);
            //$("#NOMBRE_SUPERVISOR").val(item.NOMBRE_COMPLETO)
            //$("#NOMBRES_NOT").val(item.NOMBRES);
            //$("#APELLIDO_PATERNO_NOT").val(item.APELLIDO_PATERNO);
            //$("#APELLIDO_MATERNO_NOT").val(item.APELLIDO_MATERNO);
            //$("#NRO_LICENCIA_NOT").val(item.NRO_LICENCIA);
            //$("#DESC_TIPO_LICENCIA_NOT").val(item.DESC_TIPO_LICENCIA);
            $("#NOMBRE_SUPERVISOR").toggleDisable();
            return item.NOMBRE_COMPLETO;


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

    $("#btnAddInfo").click(function () {
        AddAddInfo();
    });

    $("#btnRefreshPersonal").click(function () {
        LimpiarPersonalAeronautico();
        $("#XID_TIPO_LICENCIA").data("kendoComboBox").value('');
        $("#NRO_LICENCIA").val('');
        $("#btnSearchPersonal").show();
        $("#btnRefreshPersonal").hide();
        $("#XID_TIPO_LICENCIA").data("kendoComboBox").enable(true);
        $("#NRO_LICENCIA").toggleEnable();
    });

    $("#btnRefreshMatricula").click(function () {
        LimpiarMatricula();

        $('#MATRICULA').val('');
        $("#DESC_MODELO").toggleDisable();
        $("#DESC_EMPRESA").toggleDisable();
        $('#FLG_MATRICULA_DGAC').bootstrapToggle('on');
        $('#matTrue').hide();
        $('#matFalse').hide();
        $("#btnRefreshMatricula").toggleDisable();
        $("#MATRICULA").toggleEnable();
    });


    $("#btnClearPersonaLic").bind("click", function () {

        $("#NRO_LICENCIA").val('');
        $("#XID_TIPO_LICENCIA").data("kendoComboBox").value('');
        $("#NOMBRE_COMPLETO").val('');

        $("#ID_PERSONAL_AERONAUTICO").val('0');
        $("#NOMBRES").val('');
        $("#APELLIDO_PATERNO").val('');
        $("#APELLIDO_MATERNO").val('');
        $("#DESC_TIPO_LICENCIA").val('');
        $("#ID_LICENCIA").val('0');
        $("#ID_TIPO_LICENCIA").val('0');

        $("#NOMBRE_COMPLETO").toggleEnable();
    });

    $("#btnClearPersona").bind("click", function () {
        $("#ID_TIPO_DOCUMENTO_NOT").val(0);
        $("#NUMERO_DOCUMENTO_NOT").val('');
        $("#NOMBRE_SUPERVISOR").val('')
        $("#NOMBRES_NOT").val('');
        $("#APELLIDO_PATERNO_NOT").val('');
        $("#APELLIDO_MATERNO_NOT").val('');
        $("#NRO_LICENCIA_NOT").val('');
        $("#DESC_TIPO_LICENCIA_NOT").val('');
        $("#NOMBRE_SUPERVISOR").toggleEnable();

    });

    //Guardar
    $("#btnSaveRai").click(function () {

        if (validSuceso()) {
            if (validBasico()) {
                if (validDatosAdicionales()) {
                    if (validCategorizacion()) {
                        if (validarCamposVacios()) {
                            saveGeneral();
                        }
                    }
                }
            }
        }


    });

    $("#btnDescargar").click(function () {
        var Idx = $("#XID_REPORTE_RAI").val();
        descargarArchivo(Idx);
    });

    $("#btnBack").bind("click", function () {
        url = "/CargaReportesRAI/Index";
        window.location = url;
    });

    $("#btnBackBandeja").bind("click", function () {
        url = "/Notificacion/ReportesRai";
        window.location = url;
    });

    $("#btnAddAeronavePiloto").click(function () {

        $('#divDatoAeronave').show();
        $('#divDatoPiloto').show();
        $('#divListado').show();
        $('#btnAddAeronavePiloto').hide();
        $('#btnCancelAeronavePiloto').show();
        $('#FLG_DATA_AIR_PILOT').val(1);
    });

    $("#btnCancelAeronavePiloto").click(function () {

        $('#divDatoAeronave').hide();
        $('#divDatoPiloto').hide();
        $('#divListado').hide();
        $('#btnAddAeronavePiloto').show();
        $('#btnCancelAeronavePiloto').hide();
        $('#FLG_DATA_AIR_PILOT').val(0);
    });

    $("#btnProcesarRai").click(function () {

        var Id_Area_Restrictiva = $("#l_ID_AREA_RESTRICTIVA_RAI").data("kendoMultiSelect").value().map(id => id.split("^")[1]).join(",");
        console.log(Id_Area_Restrictiva);

        if (Id_Area_Restrictiva != 50) {
            if (validTrasladoCategoriza()) {
                trasladarRai();
            }

        } else {
            if (validSuceso()) {
                if (validBasico()) {
                    if (validDatosAdicionales()) {
                        if (validCategorizacion()) {
                            procesarRai();
                        }
                    }
                }
            }
        }



    });

    $("#btnDesaprobarRai").click(function () {

        if (validSuceso()) {
            if (validBasico()) {
                if (validDatosAdicionales()) {
                    if (validCategorizacion()) {
                        if (validarCamposVacios()) {
                            desaprobarRai();
                        }
                    }
                }
            }
        }

    });

    $("#btnHabilitarRai").click(function () {

        habilitarRai();

    });


    $("#agregarPersonal").click(function () {

        var id_licencia = $("#ID_LICENCIA_NOT").val().trim();
        var nombre_supervisor = $.trim($("#NOMBRE_SUPERVISOR").val()).toUpperCase();


        var existe = false;
        $("#personalContainer .personal-item").each(function () {
            var personal = $(this).text().trim().replace(' ×', '');
            if (personal === nombre_supervisor) {
                existe = true;
                return false;
            }
        });

        if (existe) {
            bootbox.alert("El Personal en posición ATS <b>" + nombre_supervisor + "</b> ya fue agregado.");
            return;
        } else {
            $("#personalContainer").append("<div id = '0' class='personal-item' data-licencia='" + id_licencia + "'>" + nombre_supervisor + " <i class='eliminar-personal fa fa-times eliminar-icono-rojo'></i></div>");
            $("#NOMBRE_SUPERVISOR").val('');
            $("#ID_LICENCIA_NOT").val('');
            $("#NOMBRE_SUPERVISOR").toggleEnable();
        }




        /*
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
        }*/
    });


    $("#btnAddOcurrencia").click(function () {

        var url = $(this).attr('data-url');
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

    $("#gridDatosBasico").on("click", ".k-grid-EditarInfo", function (e) {
        e.preventDefault();

        $('#FLG_ORIGEN').bootstrapToggle('off');
        var grid = $("#gridDatosBasico").data("kendoGrid");
        currentDataItem = grid.dataItem($(this).closest("tr"));
        console.log(currentDataItem);


        $("#ID_AERONAVE_PA").val(currentDataItem.ID_AERONAVE_PA);

        var flgMatricula = (currentDataItem.FLG_MATRICULA_DGAC === true || currentDataItem.FLG_MATRICULA_DGAC === "true");
        if (flgMatricula) {
            $('#FLG_MATRICULA_DGAC').bootstrapToggle('on');
        } else {
            $('#FLG_MATRICULA_DGAC').bootstrapToggle('off');
        }

        $("#ID_PERSONA_JURIDICA_RAI").val(currentDataItem.ID_PERSONA_JURIDICA);
        $("#MATRICULA").val(currentDataItem.MATRICULA);
        $("#NRO_VUELO").val(currentDataItem.NRO_VUELO);
        $("#NRO_SERIE").val(currentDataItem.NRO_SERIE);
        $("#XID_MODELO_PA").val(currentDataItem.XID_MODELO_PA);
        $("#DESC_MODELO").val(currentDataItem.DESC_MODELO);
        $("#DESC_EMPRESA").val(currentDataItem.DESC_EMPRESA);
        $("#XID_FABRICANTE_PA").val(currentDataItem.XID_FABRICANTE_PA);
        $("#DESC_FABRICANTE").val(currentDataItem.DESC_FABRICANTE);

        var flgOrigen = (currentDataItem.FLG_ORIGEN === true || currentDataItem.FLG_ORIGEN === "true");

        if (flgOrigen) {
            $('#FLG_ORIGEN').bootstrapToggle('on');
        } else {
            $('#FLG_ORIGEN').bootstrapToggle('off');
        }

        $("#ID_AERODROMO_ORIGEN").data("kendoComboBox").value(currentDataItem.ID_AERODROMO_ORIGEN);
        $("#DESC_ORIGEN").val(currentDataItem.DESC_ORIGEN);

        var flgDestino = (currentDataItem.FLG_DESTINO === true || currentDataItem.FLG_DESTINO === "true");
        if (flgDestino) {
            $('#FLG_DESTINO').bootstrapToggle('on');
        } else {
            $('#FLG_DESTINO').bootstrapToggle('off');
        }


        $("#ID_AERODROMO_DESTINO").data("kendoComboBox").value(currentDataItem.ID_AERODROMO_DESTINO);
        $("#DESC_DESTINO").val(currentDataItem.DESC_DESTINO);
        $("#RUTA").val(currentDataItem.RUTA);
        $("#NRO_PASAJERO").val(currentDataItem.NRO_PASAJERO);
        $("#ID_PERSONAL_AERONAUTICO").val(currentDataItem.ID_PERSONAL_AERONAUTICO);
        $("#ID_TIPO_LICENCIA").val(currentDataItem.ID_TIPO_LICENCIA);
        $("#ID_LICENCIA").val(currentDataItem.ID_LICENCIA);
        $("#DESC_TIPO_LICENCIA").val(currentDataItem.DESC_TIPO_LICENCIA);
        $("#NRO_LICENCIA").val(currentDataItem.NRO_LICENCIA);
        $("#NOMBRES").val(currentDataItem.NOMBRES);
        $("#APELLIDO_PATERNO").val(currentDataItem.APELLIDO_PATERNO);
        $("#APELLIDO_MATERNO").val(currentDataItem.APELLIDO_MATERNO);
        $("#NOMBRE_COMPLETO").val(currentDataItem.NOMBRE_COMPLETO);

        $("#divErrorDatosBasico").hide();
        $("#divErrorDatosTripulante").hide();

        $("#btnAddInfo").hide();
        $("#divUpdate").show();

    });

    $("#btnUpdateInfo").on("click", function (e) {
        e.preventDefault();
        if (ValidaMatricula()) {


            var matricula = $("#MATRICULA").val().toUpperCase();
            var grid = $("#gridDatosBasico").data("kendoGrid");
            var data = grid.dataSource.data();
            var flg = true;

            $.each(data, function (index, item) {
                if (item.MATRICULA === matricula && item.uid !== currentDataItem.uid) {
                    bootbox.alert("La matricula ya esta agregada");
                    flg = false;
                    return false;
                }
            });



            if (flg) {
                if (currentDataItem) {

                    currentDataItem.set("ID_AERONAVE_PA", $("#ID_AERONAVE_PA").val());
                    currentDataItem.set("ID_PERSONA_JURIDICA", $("#ID_PERSONA_JURIDICA_RAI").val());
                    currentDataItem.set("FLG_MATRICULA_DGAC", $('#FLG_MATRICULA_DGAC').is(':checked'));
                    currentDataItem.set("MATRICULA", $("#MATRICULA").val().toUpperCase());
                    currentDataItem.set("NRO_VUELO", $("#NRO_VUELO").val().toUpperCase());
                    currentDataItem.set("NRO_SERIE", $("#NRO_SERIE").val().toUpperCase());
                    currentDataItem.set("XID_MODELO_PA", $("#XID_MODELO_PA").val());
                    currentDataItem.set("DESC_MODELO", $("#DESC_MODELO").val().toUpperCase());
                    currentDataItem.set("DESC_EMPRESA", $("#DESC_EMPRESA").val().toUpperCase());
                    currentDataItem.set("XID_FABRICANTE_PA", $("#XID_FABRICANTE_PA").val());
                    currentDataItem.set("DESC_FABRICANTE", $("#DESC_FABRICANTE").val().toUpperCase());
                    currentDataItem.set("FLG_ORIGEN", $('#FLG_ORIGEN').is(':checked'));
                    currentDataItem.set("ID_AERODROMO_ORIGEN", $('#FLG_ORIGEN').is(':checked') ? $.trim($("#ID_AERODROMO_ORIGEN").data("kendoComboBox").value()) : 0);
                    currentDataItem.set("DESC_ORIGEN", $('#FLG_ORIGEN').is(':checked') ? $.trim($("#ID_AERODROMO_ORIGEN").data("kendoComboBox").text()) : $("#DESC_ORIGEN").val().toUpperCase());
                    currentDataItem.set("FLG_DESTINO", $('#FLG_DESTINO').is(':checked'));
                    currentDataItem.set("ID_AERODROMO_DESTINO", $('#FLG_DESTINO').is(':checked') ? $.trim($("#ID_AERODROMO_DESTINO").data("kendoComboBox").value()) : 0);
                    currentDataItem.set("DESC_DESTINO", $('#FLG_DESTINO').is(':checked') ? $.trim($("#ID_AERODROMO_DESTINO").data("kendoComboBox").text()) : $("#DESC_DESTINO").val().toUpperCase());
                    currentDataItem.set("RUTA", $("#RUTA").val());
                    currentDataItem.set("NRO_PASAJERO", $("#NRO_PASAJERO").val());
                    currentDataItem.set("ID_PERSONAL_AERONAUTICO", $("#ID_PERSONAL_AERONAUTICO").val());
                    currentDataItem.set("ID_TIPO_LICENCIA", $("#ID_TIPO_LICENCIA").val());
                    currentDataItem.set("ID_LICENCIA", $("#ID_LICENCIA").val());
                    currentDataItem.set("DESC_TIPO_LICENCIA", $("#DESC_TIPO_LICENCIA").val());
                    currentDataItem.set("NRO_LICENCIA", $("#NRO_LICENCIA").val());
                    currentDataItem.set("NOMBRES", $("#NOMBRES").val());
                    currentDataItem.set("APELLIDO_PATERNO", $("#APELLIDO_PATERNO").val());
                    currentDataItem.set("APELLIDO_MATERNO", $("#APELLIDO_MATERNO").val());
                    currentDataItem.set("NOMBRE_COMPLETO", $("#NOMBRE_COMPLETO").val().toUpperCase());

                    IniciaAeronaves();

                    $("#divUpdate").hide();
                    $("#btnAddInfo").show();

                }
            }
        }



    });

    $("#btnCancelInfo").on("click", function (e) {
        e.preventDefault();

        IniciaAeronaves();

        $("#divUpdate").hide();
        $("#btnAddInfo").show();



    });

    $("#btnClearArea").bind("click", function () {

        $("#l_ID_AREA_RESTRICTIVA_RAI").data("kendoMultiSelect").value('');
        $("#l_ID_AREA_RESTRICTIVA_RAI").data("kendoMultiSelect").enable(true);

    });


    //if ($('.error-label').length > 0) {
    //    setInterval(function () {
    //        $('.error-label').toggleClass('error-label'); // Alterna la clase de error
    //    }, 500); // Cambia cada 500 ms
    //}
    $("#agregarFila").click(function () {
        $("#divErrorDatosCategoria").hide();
        addNuevaFila();
    });

});


function addNuevaFila() {

    var objDataAjax = [];

    $("#tblData tr.recorrerfila").each(function (index, element) {


        var ident = $(this).attr("identificador");

        var datos = {
            XID_DET_RAP_RAI: $(element).find("#txtDetalle_" + ident).val(),
            IDENTIFICADOR: ident,
            ID_RAP_RAI: $(element).find("#ID_RAP_RAI_" + ident + "  option:selected").val(),
            ID_EDICION_RAP: $(element).find("#ID_EDICION_RAP_" + ident + "  option:selected").val(),
            ID_REVISION_RAP: $(element).find("#ID_REVISION_RAP_" + ident + "  option:selected").val(),
            ID_CAPITULO_RAP: $(element).find("#ID_CAPITULO_RAP_" + ident + "  option:selected").val(),
            ID_NUMERO_I_RAP: $(element).find("#ID_NUMERO_I_RAP_" + ident + "  option:selected").val(),
            PUNTO_RAP: $(element).find("#PUNTO_RAP_" + ident).val(),
            ID_NUMERO_F_RAP: $(element).find("#ID_NUMERO_F_RAP_" + ident + "  option:selected").val(),
            ID_LETRA_RAP: $(element).find("#ID_LETRA_RAP_" + ident + "  option:selected").val(),
            ID_SECUENCIA_RAP: $(element).find("#ID_SECUENCIA_RAP_" + ident + "  option:selected").val()
        }

        objDataAjax.push(datos);
    });

    $("#tblData tr.recorrerfila").remove();

    var dataSourceRap = JSON.parse($("#dataSourceRap").val());
    var dataSourceEdicion = JSON.parse($("#dataSourceEdicion").val());
    var dataSourceRevision = JSON.parse($("#dataSourceRevision").val());
    var dataSourceCapitulo = JSON.parse($("#dataSourceCapitulo").val());
    var dataSourceNumero = JSON.parse($("#dataSourceNumero").val());
    var dataSourceLetra = JSON.parse($("#dataSourceLetra").val());
    var dataSourceSecuencia = JSON.parse($("#dataSourceSecuencia").val());

    $.each(objDataAjax, function (index, item) {

        var nFilas = $("#tblData tr.recorrerfila").length + 1;

        var comboRap = '<select class="form-control clscomboRap"  id="ID_RAP_RAI_' + nFilas + '" name="ID_RAP_RAI_' + nFilas + '" >';
        comboRap += "<option value='0'></option>";
        $.each(dataSourceRap, function (key, value) {

            if (item.ID_RAP_RAI == value.value) {
                comboRap += "<option value='" + value.value + "' selected='selected' >" + value.text + "</option>";
            } else {
                comboRap += "<option value='" + value.value + "'>" + value.text + "</option>";
            }


        });
        comboRap += '</select>';

        var comboEdicion = '<select class="form-control clscomboRap"  id="ID_EDICION_RAP_' + nFilas + '" name="ID_EDICION_RAP_' + nFilas + '" >';
        comboEdicion += "<option value='0'></option>";
        $.each(dataSourceEdicion, function (key, value) {

            if (item.ID_EDICION_RAP == value.value) {
                comboEdicion += "<option value='" + value.value + "' selected='selected' >" + value.text + "</option>";
            } else {
                comboEdicion += "<option value='" + value.value + "'>" + value.text + "</option>";
            }


        });
        comboEdicion += '</select>';

        var comboRevision = '<select class="form-control clscomboRap"  id="ID_REVISION_RAP_' + nFilas + '" name="ID_REVISION_RAP_' + nFilas + '" >';
        comboRevision += "<option value='0'></option>";
        $.each(dataSourceRevision, function (key, value) {

            if (item.ID_REVISION_RAP == value.value) {
                comboRevision += "<option value='" + value.value + "' selected='selected' >" + value.text + "</option>";
            } else {
                comboRevision += "<option value='" + value.value + "'>" + value.text + "</option>";
            }


        });
        comboRevision += '</select>';

        var comboCapitulo = '<select class="form-control clscomboRap"  id="ID_CAPITULO_RAP_' + nFilas + '" name="ID_CAPITULO_RAP_' + nFilas + '" >';
        comboCapitulo += "<option value='0'></option>";
        $.each(dataSourceCapitulo, function (key, value) {

            if (item.ID_CAPITULO_RAP == value.value) {
                comboCapitulo += "<option value='" + value.value + "' selected='selected' >" + value.text + "</option>";
            } else {
                comboCapitulo += "<option value='" + value.value + "'>" + value.text + "</option>";
            }


        });
        comboCapitulo += '</select>';

        var comboNumeroI = '<select class="form-control clscomboRap"  id="ID_NUMERO_I_RAP_' + nFilas + '" name="ID_NUMERO_I_RAP_' + nFilas + '" >';
        comboNumeroI += "<option value='0'></option>";
        $.each(dataSourceNumero, function (key, value) {

            if (item.ID_NUMERO_I_RAP == value.value) {
                comboNumeroI += "<option value='" + value.value + "' selected='selected' >" + value.text + "</option>";
            } else {
                comboNumeroI += "<option value='" + value.value + "'>" + value.text + "</option>";
            }


        });
        comboNumeroI += '</select>';

        var comboNumeroF = '<select class="form-control clscomboRap"  id="ID_NUMERO_F_RAP_' + nFilas + '" name="ID_NUMERO_F_RAP_' + nFilas + '" >';
        comboNumeroF += "<option value='0'></option>";
        $.each(dataSourceNumero, function (key, value) {

            if (item.ID_NUMERO_F_RAP == value.value) {
                comboNumeroF += "<option value='" + value.value + "' selected='selected' >" + value.text + "</option>";
            } else {
                comboNumeroF += "<option value='" + value.value + "'>" + value.text + "</option>";
            }


        });
        comboNumeroF += '</select>';

        var comboLetra = '<select class="form-control clscomboRap"  id="ID_LETRA_RAP_' + nFilas + '" name="ID_LETRA_RAP_' + nFilas + '" >';
        comboLetra += "<option value='0'></option>";
        $.each(dataSourceLetra, function (key, value) {

            if (item.ID_LETRA_RAP == value.value) {
                comboLetra += "<option value='" + value.value + "' selected='selected' >" + value.text + "</option>";
            } else {
                comboLetra += "<option value='" + value.value + "'>" + value.text + "</option>";
            }


        });
        comboLetra += '</select>';

        var comboSecuencia = '<select class="form-control clscomboRap"  id="ID_SECUENCIA_RAP_' + nFilas + '" name="ID_SECUENCIA_RAP_' + nFilas + '" >';
        comboSecuencia += "<option value='0'></option>";
        $.each(dataSourceSecuencia, function (key, value) {

            if (item.ID_SECUENCIA_RAP == value.value) {
                comboSecuencia += "<option value='" + value.value + "' selected='selected' >" + value.text + "</option>";
            } else {
                comboSecuencia += "<option value='" + value.value + "'>" + value.text + "</option>";
            }


        });
        comboSecuencia += '</select>';


        var data = `
            <tr class="recorrerfila" identificador="${item.IDENTIFICADOR}">
                <td style='display: none;'><input type="text" class="form-control" id="txtDetalle_${item.IDENTIFICADOR}" name="txtDetalle_${item.IDENTIFICADOR}" /></td>
                <td>${nFilas}</td>
                <td>${comboRap}</td>
                <td>${comboEdicion}</td>
                <td>${comboRevision}</td>
                <td>${comboCapitulo}</td>
                <td>${comboNumeroI}</td>
                <td style='display: none;'>
                    <input type="text" class="form-control" id="PUNTO_RAP_${item.IDENTIFICADOR}" name="PUNTO_RAP_$${item.IDENTIFICADOR}" value="." readonly/>
                </td>
                <td>${comboNumeroF}</td>
                <td>${comboLetra}</td>
                <td>${comboSecuencia}</td>
                <td>
                    <button type="button" class="btn btn-default btn-xs" data-toggle="tooltip" data-placement="top" title="Eliminar Registro" onclick="eliminarfila('${item.IDENTIFICADOR}')">
                        <span class='glyphicon glyphicon-trash'></span>
                    </button>
                </td>
            </tr>
        `;


        $("#tblData").append(data);

        //inicializarRapComboBox();
        $("#ID_RAP_RAI_" + nFilas).kendoComboBox({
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

        $("#ID_EDICION_RAP_" + nFilas).kendoComboBox({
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

        $("#ID_REVISION_RAP_" + nFilas).kendoComboBox({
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

        $("#ID_CAPITULO_RAP_" + nFilas).kendoComboBox({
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

        $("#ID_NUMERO_I_RAP_" + nFilas).kendoComboBox({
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

        $("#ID_NUMERO_F_RAP_" + nFilas).kendoComboBox({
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

        $("#ID_LETRA_RAP_" + nFilas).kendoComboBox({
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

        $("#ID_SECUENCIA_RAP_" + nFilas).kendoComboBox({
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

    var nFilas = $("#tblData tr.recorrerfila").length + 1;

    var maxIdentificador = getMaxIdentificador();
    var nextIdentificador = maxIdentificador + 1;

    var comboRap = '<select class="form-control clscomboRap"  id="ID_RAP_RAI_' + nFilas + '" name="ID_RAP_RAI_' + nFilas + '" >';
    comboRap += "<option value='0'></option>";
    $.each(dataSourceRap, function (key, value) {
        comboRap += "<option value='" + value.value + "'>" + value.text + "</option>";
    });
    comboRap += '</select>';

    var comboEdicion = '<select class="form-control clscomboRap"  id="ID_EDICION_RAP_' + nFilas + '" name="ID_EDICION_RAP_' + nFilas + '" >';
    comboEdicion += "<option value='0'></option>";
    $.each(dataSourceEdicion, function (key, value) {
        comboEdicion += "<option value='" + value.value + "'>" + value.text + "</option>";
    });
    comboEdicion += '</select>';

    var comboRevision = '<select class="form-control clscomboRap"  id="ID_REVISION_RAP_' + nFilas + '" name="ID_REVISION_RAP_' + nFilas + '" >';
    comboRevision += "<option value='0'></option>";
    $.each(dataSourceRevision, function (key, value) {
        comboRevision += "<option value='" + value.value + "'>" + value.text + "</option>";
    });
    comboRevision += '</select>';

    var comboCapitulo = '<select class="form-control clscomboRap"  id="ID_CAPITULO_RAP_' + nFilas + '" name="ID_CAPITULO_RAP_' + nFilas + '" >';
    comboCapitulo += "<option value='0'></option>";
    $.each(dataSourceCapitulo, function (key, value) {
        comboCapitulo += "<option value='" + value.value + "'>" + value.text + "</option>";
    });
    comboCapitulo += '</select>';

    var comboNumeroI = '<select class="form-control clscomboRap"  id="ID_NUMERO_I_RAP_' + nFilas + '" name="ID_NUMERO_I_RAP_' + nFilas + '" >';
    comboNumeroI += "<option value='0'></option>";
    $.each(dataSourceNumero, function (key, value) {
        comboNumeroI += "<option value='" + value.value + "'>" + value.text + "</option>";
    });
    comboNumeroI += '</select>';

    var comboNumeroF = '<select class="form-control clscomboRap"  id="ID_NUMERO_F_RAP_' + nFilas + '" name="ID_NUMERO_F_RAP_' + nFilas + '" >';
    comboNumeroF += "<option value='0'></option>";
    $.each(dataSourceNumero, function (key, value) {
        comboNumeroF += "<option value='" + value.value + "'>" + value.text + "</option>";
    });
    comboNumeroF += '</select>';

    var comboLetra = '<select class="form-control clscomboRap"  id="ID_LETRA_RAP_' + nFilas + '" name="ID_LETRA_RAP_' + nFilas + '" >';
    comboLetra += "<option value='0'></option>";
    $.each(dataSourceLetra, function (key, value) {
        comboLetra += "<option value='" + value.value + "'>" + value.text + "</option>";
    });
    comboLetra += '</select>';

    var comboSecuencia = '<select class="form-control clscomboRap"  id="ID_SECUENCIA_RAP_' + nFilas + '" name="ID_SECUENCIA_RAP_' + nFilas + '" >';
    comboSecuencia += "<option value='0'></option>";
    $.each(dataSourceSecuencia, function (key, value) {
        comboSecuencia += "<option value='" + value.value + "'>" + value.text + "</option>";
    });
    comboSecuencia += '</select>';

    var data = `
            <tr class="recorrerfila" identificador="${nextIdentificador}">
                <td style='display: none;'><input type="text" class="form-control" id="txtDetalle_${nextIdentificador}" name="txtDetalle_${nextIdentificador}" /></td>
                <td>${nFilas}</td>
                <td>${comboRap}</td>
                <td>${comboEdicion}</td>
                <td>${comboRevision}</td>
                <td>${comboCapitulo}</td>
                <td>${comboNumeroI}</td>
                <td style='display: none;'>
                    <input type="text" class="form-control" id="PUNTO_RAP_${nextIdentificador}" name="PUNTO_RAP_$${nextIdentificador}" value="." readonly/>
                </td>
                <td>${comboNumeroF}</td>
                <td>${comboLetra}</td>
                <td>${comboSecuencia}</td>
                <td>
                    <button type="button" class="btn btn-default btn-xs" data-toggle="tooltip" data-placement="top" title="Eliminar Registro" onclick="eliminarfila('${nextIdentificador}')">
                        <span class='glyphicon glyphicon-trash'></span>
                    </button>
                </td>
            </tr>
        `;
    $("#tblData").append(data);

    $("#ID_RAP_RAI_" + nFilas).kendoComboBox({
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

    $("#ID_EDICION_RAP_" + nFilas).kendoComboBox({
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

    $("#ID_REVISION_RAP_" + nFilas).kendoComboBox({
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

    $("#ID_CAPITULO_RAP_" + nFilas).kendoComboBox({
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

    $("#ID_NUMERO_I_RAP_" + nFilas).kendoComboBox({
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

    $("#ID_NUMERO_F_RAP_" + nFilas).kendoComboBox({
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

    $("#ID_LETRA_RAP_" + nFilas).kendoComboBox({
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

    $("#ID_SECUENCIA_RAP_" + nFilas).kendoComboBox({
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
function eliminarfila(id) {
    $(`tr[identificador="${id}"]`).remove();

    $("#tblData tr.recorrerfila").each(function (index) {
        $(this).find("td:nth-child(2)").text(index + 1);
    });
}

function getMaxIdentificador() {
    var maxIdentificador = 0;
    $("#tblData tr.recorrerfila").each(function () {
        var identificador = parseInt($(this).attr("identificador"));
        if (!isNaN(identificador) && identificador > maxIdentificador) {
            maxIdentificador = identificador;
        }
    });
    return maxIdentificador;
}

$(document).on('click', '.eliminar-personal', function () {
    $(this).closest('.personal-item').remove();
});

function LimpiarMatricula() {

    $("#XID_DATOS_BASICO_NO").val('');
    $("#ID_AERONAVE_PA").val('');
    $("#ID_PERSONA_JURIDICA_RAI").val('');
    $("#XID_MODELO_PA").val('');
    $("#DESC_MODELO").val('');
    $("#NRO_SERIE").val('');
    $("#DESC_EMPRESA").val('');
    $("#XID_FABRICANTE_PA").val('');
    $("#DESC_FABRICANTE").val('');

}


function _GetInfoPersonal() {
    if (ValidaInfoPersonal()) {
        LimpiarPersonalAeronautico();
        $.ajax({
            dataType: "json",
            url: "/NotificacionObligatoria/GetPersonalLicencia",
            data: {
                XID_TIPO_LICENCIA: $("#XID_TIPO_LICENCIA").val(),
                NUMERO_LICENCIA: $("#NRO_LICENCIA").val()
            },
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                console.log(data.dato);
                if (!data.dato.FLAG_ACCESO) {

                    errorAddMessage("divErrorDatosTripulante", "ulListaErrorDatosTripulante", data.dato.MESSAGE);
                }
                else {
                    $("#ID_PERSONAL_AERONAUTICO").val(data.dato.ID_PERSONAL_AERONAUTICO);
                    $('#NOMBRES').val(data.dato.NOMBRES);
                    $('#APELLIDO_PATERNO').val(data.dato.APELLIDO_PATERNO);
                    $('#APELLIDO_MATERNO').val(data.dato.APELLIDO_MATERNO);
                    $('#NOMBRE_COMPLETO').val(data.dato.NOMBRES + ' ' + data.dato.APELLIDO_PATERNO + ' ' + data.dato.APELLIDO_MATERNO);
                    $("#ID_TIPO_LICENCIA").val(data.dato.o_Genm_Licencia.ID_TIPO_LICENCIA);
                    $("#ID_LICENCIA").val(data.dato.o_Genm_Licencia.ID_LICENCIA);
                    $("#DESC_TIPO_LICENCIA").val(data.dato.o_Genm_Licencia.DESC_TIPO_LICENCIA);

                    $("#btnSearchPersonal").hide();
                    $("#btnRefreshPersonal").show();
                    $("#XID_TIPO_LICENCIA").data("kendoComboBox").enable(false);
                    $("#NRO_LICENCIA").toggleDisable();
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
    $("#NOMBRES").val('');
    $("#APELLIDO_PATERNO").val('');
    $("#APELLIDO_MATERNO").val('');
    $("#DESC_TIPO_LICENCIA").val('');
    $("#NOMBRE_COMPLETO").val('');

    $("#FLG_RESULT").val('');
    $("#XFECHA_APTO_MEDICO").val('');
    $("#FLG_VENCIDO_TRIPULANTE").val('');

    $("#ID_PERSONAL_AERONAUTICO").val(0);
    $("#ID_TIPO_LICENCIA").val(0);
    $("#ID_LICENCIA").val(0);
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



function loadDatosBasico() {

    $("#gridDatosBasico").html('');

    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                type: "POST",
                url: "/GestionRai/ListarDatosAeroLic",
                contentType: "application/json",
                dataType: 'json'
            },
            parameterMap: function (options, operation) {
                return JSON.stringify({ Index: $('#XID_DATOS_RAI').val(), In_Reporte: $('#XID_REPORTE_RAI').val() });
            }
        },
        schema: {
            data: "l_DATOS_BASICO",
            total: "pageSize",
            type: 'json',
            model: {
                fields: {
                    XID_AERONAVE_RAI: { type: "string" },
                    ID_AERONAVE_PA: { type: "string" },
                    ID_PERSONA_JURIDICA: { type: "string" },
                    FLG_MATRICULA_DGAC: { type: "string" },
                    MATRICULA: { type: "string" },
                    NRO_VUELO: { type: "string" },
                    NRO_SERIE: { type: "string" },
                    XID_MODELO_PA: { type: "string" },
                    DESC_MODELO: { type: "string" },
                    DESC_EMPRESA: { type: "string" },
                    XID_FABRICANTE_PA: { type: "string" },
                    DESC_FABRICANTE: { type: "string" },
                    FLG_ORIGEN: { type: "string" },
                    ID_AERODROMO_ORIGEN: { type: "string" },
                    DESC_ORIGEN: { type: "string" },
                    FLG_DESTINO: { type: "string" },
                    ID_AERODROMO_DESTINO: { type: "string" },
                    DESC_DESTINO: { type: "string" },
                    RUTA: { type: "string" },
                    NRO_PASAJERO: { type: "string" },
                    XID_LICENCIA_RAI: { type: "string" },
                    ID_PERSONAL_AERONAUTICO: { type: "string" },
                    ID_TIPO_LICENCIA: { type: "string" },
                    ID_LICENCIA: { type: "string" },
                    DESC_TIPO_LICENCIA: { type: "string" },
                    NRO_LICENCIA: { type: "string" },
                    NOMBRES: { type: "string" },
                    APELLIDO_PATERNO: { type: "string" },
                    APELLIDO_MATERNO: { type: "string" },
                    NOMBRE_COMPLETO: { type: "string" }
                }
            }
        }

    });
    console.log(dataSource);
    var grid = $("#gridDatosBasico").kendoGrid({

        dataSource: dataSource,
        //selectable: true,
        columns: [
            {
                field: "XID_AERONAVE_RAI",
                title: "XID_AERONAVE_RAI",
                hidden: true
            }, {
                field: "ID_AERONAVE_PA",
                title: "ID_AERONAVE_PA",
                hidden: true
            }, {
                field: "ID_PERSONA_JURIDICA",
                title: "ID_PERSONA_JURIDICA",
                hidden: true
            }, {
                field: "FLG_MATRICULA_DGAC",
                title: "FLG_MATRICULA_DGAC",
                hidden: true
            }, {
                field: "NRO_VUELO",
                title: "IDENTIFICACIÓN VUELO",
                flex: 1
            }, {
                field: "MATRICULA",
                title: "MATRICULA",
                width: 110
            }, {
                field: "NRO_SERIE",
                title: "NRO SERIE",
                hidden: true
            }, {
                field: "XID_MODELO_PA",
                title: "XID_MODELO_PA",
                hidden: true
            }, {
                field: "DESC_MODELO",
                title: "MODELO",
                width: 120
            }, {
                field: "DESC_EMPRESA",
                title: "EMPRESA",
                flex: 1
            }, {
                field: "XID_FABRICANTE_PA",
                title: "XID_FABRICANTE_PA",
                hidden: true
            }, {
                field: "DESC_FABRICANTE",
                title: "DESC_FABRICANTE",
                hidden: true
            }, {
                field: "FLG_ORIGEN",
                title: "FLG_ORIGEN",
                hidden: true
            }, {
                field: "ID_AERODROMO_ORIGEN",
                title: "ID_AERODROMO_ORIGEN",
                hidden: true
            }, {
                field: "DESC_ORIGEN",
                title: "ORIGEN",
                flex: 1
            }, {
                field: "FLG_DESTINO",
                title: "FLG_DESTINO",
                hidden: true
            }, {
                field: "ID_AERODROMO_DESTINO",
                title: "ID_AERODROMO_DESTINO",
                hidden: true
            }, {
                field: "DESC_DESTINO",
                title: "DESTINO",
                flex: 1
            }, {
                field: "RUTA",
                title: "RUTA",
                hidden: true
            }, {
                field: "NRO_PASAJERO",
                title: "NRO_PASAJERO",
                hidden: true
            }, {
                field: "XID_LICENCIA_RAI",
                title: "XID_LICENCIA_RAI",
                hidden: true
            }, {
                field: "ID_PERSONAL_AERONAUTICO",
                title: "ID_PERSONAL_AERONAUTICO",
                hidden: true
            }, {
                field: "ID_TIPO_LICENCIA",
                title: "ID_TIPO_LICENCIA",
                hidden: true
            }, {
                field: "ID_LICENCIA",
                title: "ID_LICENCIA",
                hidden: true
            }, {
                field: "DESC_TIPO_LICENCIA",
                title: "TIPO LICENCIA",
                hidden: true
            }, {
                field: "NRO_LICENCIA",
                title: "NRO",
                hidden: true
            }, {
                field: "NOMBRES",
                title: "NOMBRES",
                hidden: true
            }, {
                field: "APELLIDO_PATERNO",
                title: "APELLIDO_PATERNO",
                hidden: true
            }, {
                field: "APELLIDO_MATERNO",
                title: "APELLIDO_MATERNO",
                hidden: true
            }, {
                field: "NOMBRE_COMPLETO",
                title: "PILOTO",
                flex: 1
            }, {
                title: "<div align=center>ACCIONES</div>",
                template: " <div align=center> " +
                    "<a class='btn btn-primary btn-xs k-grid-EditarInfo' data-toggle='tooltip' data-placement='bottom' title='Editar Matricula'><span class='glyphicon glyphicon-pencil'></span></a> " +
                    "<a class='btn btn-danger btn-xs k-grid-EliminarInfo' data-toggle='tooltip' data-placement='bottom' title='Eliminar Matricula'><span class='glyphicon glyphicon-trash'></span></a> " +
                    "</div>",
                width: 100
            }
        ]
    }).data("kendoGrid");

}


function AddAddInfo() {
    if (ValidaMatricula()) {

        var gridDatosBasico = $("#gridDatosBasico").data("kendoGrid").dataSource.data();
        var flg = true;


        $.each(gridDatosBasico, function (index, item) {
            if ($.trim(item.MATRICULA).toUpperCase() == $.trim($("#MATRICULA").val()).toUpperCase()) {
                bootbox.alert("La matricula ya esta agregada");
                flg = false;
                return false;
            }
        });


        if (flg) {
            $("#gridDatosBasico")
                .data("kendoGrid")
                .dataSource
                .insert({
                    XID_AERONAVE_RAI: "",
                    ID_AERONAVE_PA: $("#ID_AERONAVE_PA").val(),
                    ID_PERSONA_JURIDICA: $("#ID_PERSONA_JURIDICA_RAI").val(),
                    FLG_MATRICULA_DGAC: $('#FLG_MATRICULA_DGAC').is(':checked') == true ? true : false,
                    MATRICULA: $("#MATRICULA").val().toUpperCase(),
                    NRO_VUELO: $("#NRO_VUELO").val().toUpperCase(),
                    NRO_SERIE: $("#NRO_SERIE").val().toUpperCase(),
                    XID_MODELO_PA: $("#XID_MODELO_PA").val(),
                    DESC_MODELO: $("#DESC_MODELO").val().toUpperCase(),
                    DESC_EMPRESA: $("#DESC_EMPRESA").val().toUpperCase(),
                    XID_FABRICANTE_PA: $("#XID_FABRICANTE_PA").val(),
                    DESC_FABRICANTE: $("#DESC_FABRICANTE").val().toUpperCase(),
                    FLG_ORIGEN: $('#FLG_ORIGEN').is(':checked') == true ? true : false,
                    ID_AERODROMO_ORIGEN: $('#FLG_ORIGEN').is(':checked') == true ? $.trim($("#ID_AERODROMO_ORIGEN").data("kendoComboBox").value()) : 0,
                    DESC_ORIGEN: $('#FLG_ORIGEN').is(':checked') == true ? $.trim($("#ID_AERODROMO_ORIGEN").data("kendoComboBox").text()) : $("#DESC_ORIGEN").val().toUpperCase(),
                    FLG_DESTINO: $('#FLG_DESTINO').is(':checked') == true ? true : false,
                    ID_AERODROMO_DESTINO: $('#FLG_DESTINO').is(':checked') == true ? $.trim($("#ID_AERODROMO_DESTINO").data("kendoComboBox").value()) : 0,
                    DESC_DESTINO: $('#FLG_DESTINO').is(':checked') == true ? $.trim($("#ID_AERODROMO_DESTINO").data("kendoComboBox").text()) : $("#DESC_DESTINO").val().toUpperCase(),
                    RUTA: $("#RUTA").val(),
                    NRO_PASAJERO: $("#NRO_PASAJERO").val(),
                    XID_LICENCIA_RAI: "",
                    ID_PERSONAL_AERONAUTICO: $("#ID_PERSONAL_AERONAUTICO").val(),
                    ID_TIPO_LICENCIA: $("#ID_TIPO_LICENCIA").val(),
                    ID_LICENCIA: $("#ID_LICENCIA").val(),
                    DESC_TIPO_LICENCIA: $("#DESC_TIPO_LICENCIA").val(),
                    NRO_LICENCIA: $("#NRO_LICENCIA").val(),
                    NOMBRES: $("#NOMBRES").val(),
                    APELLIDO_PATERNO: $("#APELLIDO_PATERNO").val(),
                    APELLIDO_MATERNO: $("#APELLIDO_MATERNO").val(),
                    NOMBRE_COMPLETO: $("#ID_LICENCIA").val() == 0 ? $("#NOMBRE_COMPLETO").val().toUpperCase() : ($("#NOMBRES").val() + ' ' + $("#APELLIDO_PATERNO").val() + ' ' + $("#APELLIDO_MATERNO").val())
                });
            LimpiarMatricula();
            $('#MATRICULA').val('');
            $("#NRO_VUELO").val('');
            $("#ID_AERODROMO_ORIGEN").data("kendoComboBox").value('');
            $("#ID_AERODROMO_DESTINO").data("kendoComboBox").value('');
            $("#RUTA").val('');
            $("#NRO_PASAJERO").val('');
            $("#DESC_ORIGEN").val('');
            $("#DESC_DESTINO").val('');

            $('#FLG_MATRICULA_DGAC').bootstrapToggle('on');
            $('#matTrue').hide();
            $('#matFalse').hide();
            $("#btnRefreshMatricula").toggleDisable();
            $("#MATRICULA").toggleEnable();

            LimpiarPersonalAeronautico();

            $("#XID_TIPO_LICENCIA").data("kendoComboBox").value('');
            $("#NRO_LICENCIA").val('');
            $("#btnSearchPersonal").show();
            $("#btnRefreshPersonal").hide();
            $("#XID_TIPO_LICENCIA").data("kendoComboBox").enable(true);
            $("#NRO_LICENCIA").toggleEnable();
            $("#NOMBRE_COMPLETO").toggleEnable();
            $("#divErrorDatosTripulante").hide();
        }
    }
}


function validSuceso() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($("#FECHA_SUCESO").val() == null || $("#FECHA_SUCESO").val() == "") {
        flg = false;
        $("#FECHA_SUCESO").parents("span").addClass("valError");
        objData.push({ "FECHA_SUCESO": [{ ErrorMessage: "Debe seleccionar una fecha de suceso" }] })
        $("#FECHA_SUCESO").focus();
    }

    if ($("#HORA_SUCESO").val() == null || $("#HORA_SUCESO").val() == "") {
        flg = false;
        $("#HORA_SUCESO").parents("span").addClass("valError");
        objData.push({ "HORA_SUCESO": [{ ErrorMessage: "Debe ingresar la hora del suceso" }] })
        $("#HORA_SUCESO").focus();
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

function ValidaMatricula() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($("#MATRICULA").val() == null || $("#MATRICULA").val() == "") {
        flg = false;
        $("#MATRICULA").parents("span").addClass("valError");
        objData.push({ "MATRICULA": [{ ErrorMessage: "Debe ingresar una matricula" }] })
    }

    if ($("#NRO_VUELO").val() == null || $("#NRO_VUELO").val() == "") {
        flg = false;
        $("#NRO_VUELO").parents("span").addClass("valError");
        objData.push({ "NRO_VUELO": [{ ErrorMessage: "Debe ingresar la identificación del vuelo" }] })
    }


    if (flg) {
        $("#divErrorDatosBasico").hide();
    }
    else {
        $("#divErrorDatosBasico").html('<strong>No se puede grabar</strong><ul id="ulListaErrorDatosBasico"></ul>');
        errorAddJS("divErrorDatosBasico", "ulListaErrorDatosBasico", objData)
    }

    return flg;

}


function validDatosAdicionales() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($("#personalContainer").html().trim() === "") {
        flg = false;
        $("#personalContainer").addClass("valError");
        objData.push({ "personalContainer": [{ ErrorMessage: "Debe ingresar al personal que notifica" }] })
        $("#personalContainer").focus();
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


function validCategorizacion() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($("#l_ID_AREA_RESTRICTIVA_RAI").data("kendoMultiSelect").value() == null || $("#l_ID_AREA_RESTRICTIVA_RAI").data("kendoMultiSelect").value() == "") {
        flg = false;
        $('[aria-owns="l_ID_AREA_RESTRICTIVA_RAI_taglist l_ID_AREA_RESTRICTIVA_RAI_listbox"]').parent("div").addClass("valError");
        objData.push({ "l_ID_AREA_RESTRICTIVA_RAI": [{ ErrorMessage: "Debe seleccionar una área involucrada como mínimo" }] })
        $("#l_ID_AREA_RESTRICTIVA_RAI").data("kendoMultiSelect").input.focus();
    }

    if ($("#l_ID_TAXONOMIA_SUCESO").data("kendoMultiSelect").value() == null || $("#l_ID_TAXONOMIA_SUCESO").data("kendoMultiSelect").value() == "") {
        flg = false;
        $('[aria-owns="l_ID_TAXONOMIA_SUCESO_taglist l_ID_TAXONOMIA_SUCESO_listbox"]').parent("div").addClass("valError");
        objData.push({ "l_ID_TAXONOMIA_SUCESO": [{ ErrorMessage: "Debe seleccionar una posible categoría ADREP como mínimo" }] })
        $("#l_ID_TAXONOMIA_SUCESO").data("kendoMultiSelect").input.focus();
    }

    //if ($("#l_ID_TIPO_OCURRENCIA_RAI").data("kendoMultiSelect").value() == null || $("#l_ID_TIPO_OCURRENCIA_RAI").data("kendoMultiSelect").value() == "") {
    //    flg = false;
    //    $('[aria-owns="l_ID_TIPO_OCURRENCIA_RAI_taglist l_ID_TIPO_OCURRENCIA_RAI_listbox"]').parent("div").addClass("valError");
    //    objData.push({ "l_ID_AREA_RESTRICTIVA_RAI": [{ ErrorMessage: "Debe seleccionar una tipo de ocurrencia como mínimo" }] })
    //    $("#l_ID_TIPO_OCURRENCIA_RAI").data("kendoMultiSelect").input.focus();
    //}

    if (flg) {
        $("#divErrorDatosCategoria").hide();
    }
    else {
        $("#divErrorDatosCategoria").html('<strong>No se puede grabar</strong><ul id="ulListaErrorDatosCategoria"></ul>');
        errorAddJS("divErrorDatosCategoria", "ulListaErrorDatosCategoria", objData)
    }

    return flg;
}

function validTrasladoCategoriza() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($("#l_ID_AREA_RESTRICTIVA_RAI").data("kendoMultiSelect").value() == null || $("#l_ID_AREA_RESTRICTIVA_RAI").data("kendoMultiSelect").value() == "") {
        flg = false;
        $('[aria-owns="l_ID_AREA_RESTRICTIVA_RAI_taglist l_ID_AREA_RESTRICTIVA_RAI_listbox"]').parent("div").addClass("valError");
        objData.push({ "l_ID_AREA_RESTRICTIVA_RAI": [{ ErrorMessage: "Debe seleccionar una área involucrada como mínimo" }] })
        $("#l_ID_AREA_RESTRICTIVA_RAI").data("kendoMultiSelect").input.focus();
    }

    if (flg) {
        $("#divErrorDatosCategoria").hide();
    }
    else {
        $("#divErrorDatosCategoria").html('<strong>No se puede grabar</strong><ul id="ulListaErrorDatosCategoria"></ul>');
        errorAddJS("divErrorDatosCategoria", "ulListaErrorDatosCategoria", objData)
    }

    return flg;
}


function validBasico() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    var flg_dato = $("#FLG_DATA_AIR_PILOT").val();

    if (flg_dato == 1) {
        var count = $("#gridDatosBasico").data("kendoGrid").dataSource.view().length;
        if (count == 0) {
            flg = false;
        }
    }



    if (flg) {
        $("#divValidaBasico").hide();
    }
    else {
        errorAddMessage("divValidaBasico", "ulListaValidaasico", "Debe ingresar al menos un registro");
    }

    return flg;
}


function validarCamposVacios() {
    $(".valError").removeClass("valError");
    var objDataMensaje = [];
    var flg = true;
    var combinaciones = {};

    if ($("#tblData tr.recorrerfila").length === 0) {
        flg = false;
        objDataMensaje.push({ "ID_RAP_RAI_": [{ ErrorMessage: "Debe haber al menos una fila en la tabla" }] })
    } else {
        $("#tblData tr.recorrerfila").each(function (index, fila) {
            var ident = $(fila).attr("identificador");
            var Item = $(fila).find("td").eq(1).html();

            var valoresFila = {
                ID_RAP_RAI: $(fila).find("#ID_RAP_RAI_" + ident).val(),
                ID_EDICION_RAP: $(fila).find("#ID_EDICION_RAP_" + ident).val(),
                ID_REVISION_RAP: $(fila).find("#ID_REVISION_RAP_" + ident).val(),
                ID_CAPITULO_RAP: $(fila).find("#ID_CAPITULO_RAP_" + ident).val(),
                ID_NUMERO_I_RAP: $(fila).find("#ID_NUMERO_I_RAP_" + ident).val(),
                ID_NUMERO_F_RAP: $(fila).find("#ID_NUMERO_F_RAP_" + ident).val(),
                ID_LETRA_RAP: $(fila).find("#ID_LETRA_RAP_" + ident).val(),
                ID_SECUENCIA_RAP: $(fila).find("#ID_SECUENCIA_RAP_" + ident).val(),
            };

            var claveFila = Object.values(valoresFila).join("|");

            if (combinaciones[claveFila]) {
                flg = false;
                objDataMensaje.push({
                    duplicado: [
                        { ErrorMessage: "La fila " + Item + " tiene valores duplicados con otra fila." }
                    ]
                });
                $(fila).addClass("valError");
            } else {
                combinaciones[claveFila] = true;
            }

            if (valoresFila.ID_RAP_RAI == "0") {
                flg = false;
                $('[aria-owns="ID_RAP_RAI_' + ident + '_listbox"]').parents("span").addClass("valError");
                objDataMensaje.push({ "ID_RAP_RAI_": [{ ErrorMessage: "En el Item " + Item + ": Debe seleccionar el campo Rap" }] })
                $("#ID_RAP_RAI_" + ident).data("kendoComboBox").focus();
            }

            if (valoresFila.ID_EDICION_RAP == "0") {
                flg = false;
                $('[aria-owns="ID_EDICION_RAP_' + ident + '_listbox"]').parents("span").addClass("valError");
                objDataMensaje.push({ "ID_EDICION_RAP_": [{ ErrorMessage: "En el Item " + Item + ": Debe seleccionar el campo Edición" }] })
                $("#ID_EDICION_RAP_" + ident).data("kendoComboBox").focus();
            }

            if (valoresFila.ID_REVISION_RAP == "0") {
                flg = false;
                $('[aria-owns="ID_REVISION_RAP_' + ident + '_listbox"]').parents("span").addClass("valError");
                objDataMensaje.push({ "ID_REVISION_RAP_": [{ ErrorMessage: "En el Item " + Item + ": Debe seleccionar el campo Revisión" }] })
                $("#ID_REVISION_RAP_" + ident).data("kendoComboBox").focus();
            }

            if (valoresFila.ID_CAPITULO_RAP == "0") {
                flg = false;
                $('[aria-owns="ID_CAPITULO_RAP_' + ident + '_listbox"]').parents("span").addClass("valError");
                objDataMensaje.push({ "ID_CAPITULO_RAP_": [{ ErrorMessage: "En el Item " + Item + ": Debe seleccionar el campo Capítulo" }] })
                $("#ID_CAPITULO_RAP_" + ident).data("kendoComboBox").focus();
            }

            if (valoresFila.ID_NUMERO_I_RAP == "0") {
                flg = false;
                $('[aria-owns="ID_NUMERO_I_RAP_' + ident + '_listbox"]').parents("span").addClass("valError");
                objDataMensaje.push({ "ID_NUMERO_I_RAP_": [{ ErrorMessage: "En el Item " + Item + ": Debe seleccionar el campo Número" }] })
                $("#ID_NUMERO_I_RAP_" + ident).data("kendoComboBox").focus();
            }

            if (valoresFila.ID_NUMERO_F_RAP == "0") {
                flg = false;
                $('[aria-owns="ID_NUMERO_F_RAP_' + ident + '_listbox"]').parents("span").addClass("valError");
                objDataMensaje.push({ "ID_NUMERO_F_RAP_": [{ ErrorMessage: "En el Item " + Item + ": Debe seleccionar el campo Número" }] })
                $("#ID_NUMERO_F_RAP_" + ident).data("kendoComboBox").focus();
            }

            if (valoresFila.ID_LETRA_RAP == "0") {
                flg = false;
                $('[aria-owns="ID_LETRA_RAP_' + ident + '_listbox"]').parents("span").addClass("valError");
                objDataMensaje.push({ "ID_LETRA_RAP_": [{ ErrorMessage: "En el Item " + Item + ": Debe seleccionar el campo Letra" }] })
                $("#ID_LETRA_RAP_" + ident).data("kendoComboBox").focus();
            }

            if (valoresFila.ID_SECUENCIA_RAP == "0") {
                flg = false;
                $('[aria-owns="ID_SECUENCIA_RAP_' + ident + '_listbox"]').parents("span").addClass("valError");
                objDataMensaje.push({ "ID_SECUENCIA_RAP_": [{ ErrorMessage: "En el Item " + Item + ": Debe seleccionar el campo Secuencia" }] })
                $("#ID_SECUENCIA_RAP_" + ident).data("kendoComboBox").focus();
            }

        });


    }
    if (flg) {
        $("#divErrorDatosCategoria").hide();
    }
    else {
        $("#divErrorDatosCategoria").html('<strong>No se puede grabar</strong><ul id="ulListaErrorDatosCategoria"></ul>');
        errorAddJS("divErrorDatosCategoria", "ulListaErrorDatosCategoria", objDataMensaje)
    }

    return flg;

}
function saveGeneral() {

    bootbox.confirm("¿Esta seguro de finalizar con el registro del suceso RAI?", function (result) {
        if (result) {

            var formData = new FormData();

            //Datos Suceso
            var T_GENM_DATOS_RAI = {
                XID_DATOS_RAI: $("#XID_DATOS_RAI").val(),
                XID_REPORTE_RAI: $("#XID_REPORTE_RAI").val(),
                ID_PERSONA_JURIDICA: $("#ID_PERSONA_JURIDICA").val(),
                FECHA_SUCESO: $("#FECHA_SUCESO").data("kendoDatePicker").value(),
                HORA_SUCESO: $("#HORA_SUCESO").val(),
                OBS_SUCESO: $("#OBS_SUCESO").val(),
                XID_PRECATEGORIZACION_RAI: $("#XID_PRECATEGORIZACION_RAI").val(),
                XID_FASE_VUELO_RAI: $("#XID_FASE_VUELO_RAI").val(),
                ID_AREA_RESTRICTIVA_RAI_l: $("#l_ID_AREA_RESTRICTIVA_RAI").data("kendoMultiSelect").value().map(id => id.split("^")[0]).join(","),
                ID_TIPO_OCURRENCIA_RAI_l: $("#l_ID_TIPO_OCURRENCIA_RAI").data("kendoMultiSelect").value().join(),
                FLG_OCURRENCIA: $('#FLG_OCURRENCIA').is(':checked') == true ? true : false,
                LUGAR_OCURRENCIA: $('#FLG_OCURRENCIA').is(':checked') == true ? $.trim($("#ID_LUGAR_OCURRENCIA").data("kendoComboBox").text()) : $("#LUGAR_OCURRENCIA").val().toUpperCase(),
                ID_LUGAR_OCURRENCIA: $('#FLG_OCURRENCIA').is(':checked') == true ? $.trim($("#ID_LUGAR_OCURRENCIA").data("kendoComboBox").value()) : 0,
                ID_TAXONOMIA_SUCESO_l: $("#l_ID_TAXONOMIA_SUCESO").data("kendoMultiSelect").value().join(),
                ID_BOTON_ESTADO: $("#btnSaveRai").data("btnestado")
            }
            console.log(T_GENM_DATOS_RAI);

            var personalConcatenados = "";

            $("#personalContainer .personal-item").each(function () {
                var nuevoPersonal = $(this).attr('id') + "^" + $(this).data('licencia') + "^" + $(this).text();

                if (personalConcatenados) {
                    personalConcatenados += ";";
                }

                personalConcatenados += nuevoPersonal;
            });



            var T_GENM_ADICIONALES_RAI = {
                XID_ADICIONALES_RAI: $("#XID_ADICIONALES_RAI").val(),
                XID_DATOS_RAI: $("#XID_DATOS_RAI").val(),
                SUPERVISORES: personalConcatenados,
                OBS_ADICIONAL: $("#OBS_ADICIONAL").val()
            }
            console.log(T_GENM_ADICIONALES_RAI);

            //Grid Datos Basico
            var l_Datos_Basico = [];
            var gridDatosBasico = $("#gridDatosBasico").data("kendoGrid");
            if (gridDatosBasico != null) {

                var gridDatosBasico = $("#gridDatosBasico").data("kendoGrid").dataSource.data();
                $.each(gridDatosBasico, function (index, item) {
                    var objDatosBasico = {
                        XID_AERONAVE_RAI: item.XID_AERONAVE_RAI,
                        XID_DATOS_RAI: $("#XID_DATOS_RAI").val(),
                        ID_AERONAVE_PA: item.ID_AERONAVE_PA,
                        ID_PERSONA_JURIDICA: item.ID_PERSONA_JURIDICA,
                        FLG_MATRICULA_DGAC: item.FLG_MATRICULA_DGAC,
                        MATRICULA: item.MATRICULA,
                        NRO_VUELO: item.NRO_VUELO,
                        XID_MODELO_PA: item.XID_MODELO_PA,
                        DESC_MODELO: item.DESC_MODELO,
                        XID_FABRICANTE_PA: item.XID_FABRICANTE_PA,
                        DESC_FABRICANTE: item.DESC_FABRICANTE,
                        NRO_SERIE: item.NRO_SERIE,
                        DESC_EMPRESA: item.DESC_EMPRESA,
                        FLG_ORIGEN: item.FLG_ORIGEN,
                        ID_AERODROMO_ORIGEN: item.ID_AERODROMO_ORIGEN,
                        DESC_ORIGEN: item.DESC_ORIGEN,
                        FLG_DESTINO: item.FLG_DESTINO,
                        ID_AERODROMO_DESTINO: item.ID_AERODROMO_DESTINO,
                        DESC_DESTINO: item.DESC_DESTINO,
                        RUTA: item.RUTA,
                        NRO_PASAJERO: item.NRO_PASAJERO,
                        XID_LICENCIA_RAI: item.XID_LICENCIA_RAI,
                        ID_PERSONAL_AERONAUTICO: item.ID_PERSONAL_AERONAUTICO,
                        NOMBRES: item.NOMBRES,
                        APELLIDO_PATERNO: item.APELLIDO_PATERNO,
                        APELLIDO_MATERNO: item.APELLIDO_MATERNO,
                        DESC_TIPO_LICENCIA: item.DESC_TIPO_LICENCIA,
                        ID_TIPO_LICENCIA: item.ID_TIPO_LICENCIA,
                        ID_LICENCIA: item.ID_LICENCIA,
                        NRO_LICENCIA: item.NRO_LICENCIA,
                        NOMBRE_COMPLETO: item.NOMBRE_COMPLETO,
                    }
                    l_Datos_Basico.push(objDatosBasico);
                });
            }
            console.log(l_Datos_Basico);

            var l_DataRapAjax = [];
            $("#tblData tr.recorrerfila").each(function (index, element) {


                var ident = $(this).attr("identificador");

                var datos = {
                    XID_DET_RAP_RAI: $(element).find("#txtDetalle_" + ident).val(),
                    IDENTIFICADOR: ident,
                    ID_RAP_RAI: $(element).find("#ID_RAP_RAI_" + ident + "  option:selected").val(),
                    ID_EDICION_RAP: $(element).find("#ID_EDICION_RAP_" + ident + "  option:selected").val(),
                    ID_REVISION_RAP: $(element).find("#ID_REVISION_RAP_" + ident + "  option:selected").val(),
                    ID_CAPITULO_RAP: $(element).find("#ID_CAPITULO_RAP_" + ident + "  option:selected").val(),
                    ID_NUMERO_I_RAP: $(element).find("#ID_NUMERO_I_RAP_" + ident + "  option:selected").val(),
                    PUNTO_RAP: $(element).find("#PUNTO_RAP_" + ident).val(),
                    ID_NUMERO_F_RAP: $(element).find("#ID_NUMERO_F_RAP_" + ident + "  option:selected").val(),
                    ID_LETRA_RAP: $(element).find("#ID_LETRA_RAP_" + ident + "  option:selected").val(),
                    ID_SECUENCIA_RAP: $(element).find("#ID_SECUENCIA_RAP_" + ident + "  option:selected").val()
                }

                l_DataRapAjax.push(datos);
            });
            console.log(l_DataRapAjax);

            var o_T_GENM_DATOS_RAI = JSON.stringify(T_GENM_DATOS_RAI);
            var o_T_GENM_ADICIONALES_RAI = JSON.stringify(T_GENM_ADICIONALES_RAI);
            var lDatosBasico = JSON.stringify(l_Datos_Basico);
            var lDataRapAjax = JSON.stringify(l_DataRapAjax);

            //var lDatosLicencia = JSON.stringify(l_Datos_Licencia);

            formData.append("o_Datos_Rai", o_T_GENM_DATOS_RAI);
            formData.append("o_Adicionales_Rai", o_T_GENM_ADICIONALES_RAI);
            formData.append("l_Basico", lDatosBasico);
            //formData.append("l_Licencia", lDatosLicencia);
            formData.append("l_Rap", lDataRapAjax);

            var totalArchivo = document.getElementById("file_archivo").files.length;

            for (var i = 0; i < totalArchivo; i++) {
                var file = document.getElementById("file_archivo").files[i];
                formData.append("Documento", file);
            }

            $.ajax({
                datatype: 'json',
                contentType: "application/json",
                url: '/GestionRai/SaveRai',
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

                        bootbox.alert({
                            message: "<b>LA INFORMACIÓN FUE INGRESADA CON ÉXITO</b>",
                            callback: function () {
                                window.location = "/CargaReportesRai/Index";
                            }
                        })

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

function descargarArchivo(idx) {
    console.log(idx);
    var strRuta = "/GestionRai/DownloadRai?"
    strRuta += "Index=" + idx;
    window.open(strRuta);
}

function descargarAdjuntos(idx) {
    console.log(idx);
    var strRuta = "/GestionRai/DownloadAdjuntos?"
    strRuta += "Index=" + idx;
    window.open(strRuta);
}




function procesarRai() {

    bootbox.confirm("¿Esta seguro de trasladar el suceso RAI?", function (result) {
        if (result) {

            var formData = new FormData();

            //Datos Suceso
            var T_GENM_DATOS_RAI = {
                XID_DATOS_RAI: $("#XID_DATOS_RAI").val(),
                XID_REPORTE_RAI: $("#XID_REPORTE_RAI").val(),
                ID_PERSONA_JURIDICA: $("#ID_PERSONA_JURIDICA").val(),
                FECHA_SUCESO: $("#FECHA_SUCESO").data("kendoDatePicker").value(),
                HORA_SUCESO: $("#HORA_SUCESO").val(),
                OBS_SUCESO: $("#OBS_SUCESO").val(),
                DESC_MOTIVO: "",
                XID_PRECATEGORIZACION_RAI: $("#XID_PRECATEGORIZACION_RAI").val(),
                XID_FASE_VUELO_RAI: $("#XID_FASE_VUELO_RAI").val(),
                ID_AREA_RESTRICTIVA_RAI_l: $("#l_ID_AREA_RESTRICTIVA_RAI").data("kendoMultiSelect").value().map(id => id.split("^")[0]).join(","),
                ID_TIPO_OCURRENCIA_RAI_l: $("#l_ID_TIPO_OCURRENCIA_RAI").data("kendoMultiSelect").value().join(),
                FLG_OCURRENCIA: $('#FLG_OCURRENCIA').is(':checked') == true ? true : false,
                LUGAR_OCURRENCIA: $('#FLG_OCURRENCIA').is(':checked') == true ? $.trim($("#ID_LUGAR_OCURRENCIA").data("kendoComboBox").text()) : $("#LUGAR_OCURRENCIA").val().toUpperCase(),
                ID_LUGAR_OCURRENCIA: $('#FLG_OCURRENCIA').is(':checked') == true ? $.trim($("#ID_LUGAR_OCURRENCIA").data("kendoComboBox").value()) : 0,
                ID_TAXONOMIA_SUCESO_l: $("#l_ID_TAXONOMIA_SUCESO").data("kendoMultiSelect").value().join(),
                ID_BOTON_ESTADO: $("#btnProcesarRai").data("btnestado")
            }
            console.log(T_GENM_DATOS_RAI);

            var personalConcatenados = "";

            $("#personalContainer .personal-item").each(function () {
                var nuevoPersonal = $(this).attr('id') + "^" + $(this).data('licencia') + "^" + $(this).text();

                if (personalConcatenados) {
                    personalConcatenados += ";";
                }

                personalConcatenados += nuevoPersonal;
            });



            var T_GENM_ADICIONALES_RAI = {
                XID_ADICIONALES_RAI: $("#XID_ADICIONALES_RAI").val(),
                XID_DATOS_RAI: $("#XID_DATOS_RAI").val(),
                SUPERVISORES: personalConcatenados,
                OBS_ADICIONAL: $("#OBS_ADICIONAL").val()
            }
            console.log(T_GENM_ADICIONALES_RAI);

            //Grid Datos Basico
            var l_Datos_Basico = [];
            var gridDatosBasico = $("#gridDatosBasico").data("kendoGrid");
            if (gridDatosBasico != null) {

                var gridDatosBasico = $("#gridDatosBasico").data("kendoGrid").dataSource.data();
                $.each(gridDatosBasico, function (index, item) {
                    var objDatosBasico = {
                        XID_AERONAVE_RAI: item.XID_AERONAVE_RAI,
                        XID_DATOS_RAI: $("#XID_DATOS_RAI").val(),
                        ID_AERONAVE_PA: item.ID_AERONAVE_PA,
                        ID_PERSONA_JURIDICA: item.ID_PERSONA_JURIDICA,
                        FLG_MATRICULA_DGAC: item.FLG_MATRICULA_DGAC,
                        MATRICULA: item.MATRICULA,
                        NRO_VUELO: item.NRO_VUELO,
                        XID_MODELO_PA: item.XID_MODELO_PA,
                        DESC_MODELO: item.DESC_MODELO,
                        XID_FABRICANTE_PA: item.XID_FABRICANTE_PA,
                        DESC_FABRICANTE: item.DESC_FABRICANTE,
                        NRO_SERIE: item.NRO_SERIE,
                        DESC_EMPRESA: item.DESC_EMPRESA,
                        FLG_ORIGEN: item.FLG_ORIGEN,
                        ID_AERODROMO_ORIGEN: item.ID_AERODROMO_ORIGEN,
                        DESC_ORIGEN: item.DESC_ORIGEN,
                        FLG_DESTINO: item.FLG_DESTINO,
                        ID_AERODROMO_DESTINO: item.ID_AERODROMO_DESTINO,
                        DESC_DESTINO: item.DESC_DESTINO,
                        RUTA: item.RUTA,
                        NRO_PASAJERO: item.NRO_PASAJERO,
                        XID_LICENCIA_RAI: item.XID_LICENCIA_RAI,
                        ID_PERSONAL_AERONAUTICO: item.ID_PERSONAL_AERONAUTICO,
                        NOMBRES: item.NOMBRES,
                        APELLIDO_PATERNO: item.APELLIDO_PATERNO,
                        APELLIDO_MATERNO: item.APELLIDO_MATERNO,
                        DESC_TIPO_LICENCIA: item.DESC_TIPO_LICENCIA,
                        ID_TIPO_LICENCIA: item.ID_TIPO_LICENCIA,
                        ID_LICENCIA: item.ID_LICENCIA,
                        NRO_LICENCIA: item.NRO_LICENCIA,
                        NOMBRE_COMPLETO: item.NOMBRE_COMPLETO,
                    }
                    l_Datos_Basico.push(objDatosBasico);
                });
            }
            console.log(l_Datos_Basico);

            var o_T_GENM_DATOS_RAI = JSON.stringify(T_GENM_DATOS_RAI);
            var o_T_GENM_ADICIONALES_RAI = JSON.stringify(T_GENM_ADICIONALES_RAI);
            var lDatosBasico = JSON.stringify(l_Datos_Basico);

            //var lDatosLicencia = JSON.stringify(l_Datos_Licencia);

            formData.append("o_Datos_Rai", o_T_GENM_DATOS_RAI);
            formData.append("o_Adicionales_Rai", o_T_GENM_ADICIONALES_RAI);
            formData.append("l_Basico", lDatosBasico);
            //formData.append("l_Licencia", lDatosLicencia);

            var totalArchivo = document.getElementById("file_archivo").files.length;

            for (var i = 0; i < totalArchivo; i++) {
                var file = document.getElementById("file_archivo").files[i];
                formData.append("Documento", file);
            }

            $.ajax({
                datatype: 'json',
                contentType: "application/json",
                url: '/GestionRai/SaveRai',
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

                        bootbox.alert({
                            message: "<b>LA INFORMACIÓN FUE PROCESADA CON ÉXITO</b>",
                            callback: function () {
                                window.location = "/CargaReportesRai/Index";
                            }
                        })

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


function trasladarRai() {

    bootbox.confirm("¿Esta seguro de trasladar el suceso RAI?", function (result) {
        if (result) {

            var formData = new FormData();

            //Datos Suceso
            var T_GENM_DATOS_RAI = {
                XID_REPORTE_RAI: $("#XID_REPORTE_RAI").val(),
                ID_AREA_RESTRICTIVA_RAI_l: $("#l_ID_AREA_RESTRICTIVA_RAI").data("kendoMultiSelect").value().map(id => id.split("^")[0]).join(",")
            }
            console.log(T_GENM_DATOS_RAI);

            var o_T_GENM_DATOS_RAI = JSON.stringify(T_GENM_DATOS_RAI);
            formData.append("o_Datos_Rai", o_T_GENM_DATOS_RAI);

            $.ajax({
                datatype: 'json',
                contentType: "application/json",
                url: '/GestionRai/SaveTrasladarRai',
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

                        bootbox.alert({
                            message: "<b>LA INFORMACIÓN FUE TRASLADADA CON ÉXITO</b>",
                            callback: function () {
                                window.location = "/CargaReportesRai/Index";
                            }
                        })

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

function desaprobarRai() {

    bootbox.dialog({
        title: "¿Está seguro de desaprobar el suceso RAI?",
        message: '<div class="form-group">' +
            '<label class="control-label fuente">Motivo</label>' +
            '<textarea id="DESC_MOTIVO" name="DESC_MOTIVO" class="form-control fuente" style="width:100%; text-transform: none;" autocomplete="off" placeholder="Ingrese una observación." rows="3" maxlength="2500"></textarea>' +
            '</div>',
        buttons: {
            cancel: {
                label: '<i class="fa fa-times"></i> Cancelar',
                className: 'btn-default',
                callback: function () {
                    // Acción en caso de cancelar
                }
            },
            confirm: {
                label: '<i class="fa fa-check"></i> Desaprobar',
                className: 'btn-danger',
                callback: function () {
                    var descripcion = $('#DESC_MOTIVO').val().trim();

                    if (!descripcion) {
                        bootbox.alert('Debe ingresar el motivo');
                        return false;
                    }
                    else {


                        var formData = new FormData();

                        //Datos Suceso
                        var T_GENM_DATOS_RAI = {
                            XID_DATOS_RAI: $("#XID_DATOS_RAI").val(),
                            XID_REPORTE_RAI: $("#XID_REPORTE_RAI").val(),
                            ID_PERSONA_JURIDICA: $("#ID_PERSONA_JURIDICA").val(),
                            FECHA_SUCESO: $("#FECHA_SUCESO").data("kendoDatePicker").value(),
                            HORA_SUCESO: $("#HORA_SUCESO").val(),
                            OBS_SUCESO: $("#OBS_SUCESO").val(),
                            DESC_MOTIVO: descripcion,
                            XID_PRECATEGORIZACION_RAI: $("#XID_PRECATEGORIZACION_RAI").val(),
                            XID_FASE_VUELO_RAI: $("#XID_FASE_VUELO_RAI").val(),
                            ID_AREA_RESTRICTIVA_RAI_l: $("#l_ID_AREA_RESTRICTIVA_RAI").data("kendoMultiSelect").value().map(id => id.split("^")[0]).join(","),
                            ID_TIPO_OCURRENCIA_RAI_l: $("#l_ID_TIPO_OCURRENCIA_RAI").data("kendoMultiSelect").value().join(),
                            FLG_OCURRENCIA: $('#FLG_OCURRENCIA').is(':checked') == true ? true : false,
                            LUGAR_OCURRENCIA: $('#FLG_OCURRENCIA').is(':checked') == true ? $.trim($("#ID_LUGAR_OCURRENCIA").data("kendoComboBox").text()) : $("#LUGAR_OCURRENCIA").val().toUpperCase(),
                            ID_LUGAR_OCURRENCIA: $('#FLG_OCURRENCIA').is(':checked') == true ? $.trim($("#ID_LUGAR_OCURRENCIA").data("kendoComboBox").value()) : 0,
                            ID_TAXONOMIA_SUCESO_l: $("#l_ID_TAXONOMIA_SUCESO").data("kendoMultiSelect").value().join(),
                            ID_BOTON_ESTADO: $("#btnDesaprobarRai").data("btnestado")
                        }
                        console.log(T_GENM_DATOS_RAI);

                        var personalConcatenados = "";

                        $("#personalContainer .personal-item").each(function () {
                            var nuevoPersonal = $(this).attr('id') + "^" + $(this).data('licencia') + "^" + $(this).text();

                            if (personalConcatenados) {
                                personalConcatenados += ";";
                            }

                            personalConcatenados += nuevoPersonal;
                        });



                        var T_GENM_ADICIONALES_RAI = {
                            XID_ADICIONALES_RAI: $("#XID_ADICIONALES_RAI").val(),
                            XID_DATOS_RAI: $("#XID_DATOS_RAI").val(),
                            SUPERVISORES: personalConcatenados,
                            OBS_ADICIONAL: $("#OBS_ADICIONAL").val()
                        }
                        console.log(T_GENM_ADICIONALES_RAI);

                        //Grid Datos Basico
                        var l_Datos_Basico = [];
                        var gridDatosBasico = $("#gridDatosBasico").data("kendoGrid");
                        if (gridDatosBasico != null) {

                            var gridDatosBasico = $("#gridDatosBasico").data("kendoGrid").dataSource.data();
                            $.each(gridDatosBasico, function (index, item) {
                                var objDatosBasico = {
                                    XID_AERONAVE_RAI: item.XID_AERONAVE_RAI,
                                    XID_DATOS_RAI: $("#XID_DATOS_RAI").val(),
                                    ID_AERONAVE_PA: item.ID_AERONAVE_PA,
                                    ID_PERSONA_JURIDICA: item.ID_PERSONA_JURIDICA,
                                    FLG_MATRICULA_DGAC: item.FLG_MATRICULA_DGAC,
                                    MATRICULA: item.MATRICULA,
                                    NRO_VUELO: item.NRO_VUELO,
                                    XID_MODELO_PA: item.XID_MODELO_PA,
                                    DESC_MODELO: item.DESC_MODELO,
                                    XID_FABRICANTE_PA: item.XID_FABRICANTE_PA,
                                    DESC_FABRICANTE: item.DESC_FABRICANTE,
                                    NRO_SERIE: item.NRO_SERIE,
                                    DESC_EMPRESA: item.DESC_EMPRESA,
                                    FLG_ORIGEN: item.FLG_ORIGEN,
                                    ID_AERODROMO_ORIGEN: item.ID_AERODROMO_ORIGEN,
                                    DESC_ORIGEN: item.DESC_ORIGEN,
                                    FLG_DESTINO: item.FLG_DESTINO,
                                    ID_AERODROMO_DESTINO: item.ID_AERODROMO_DESTINO,
                                    DESC_DESTINO: item.DESC_DESTINO,
                                    RUTA: item.RUTA,
                                    NRO_PASAJERO: item.NRO_PASAJERO,
                                    XID_LICENCIA_RAI: item.XID_LICENCIA_RAI,
                                    ID_PERSONAL_AERONAUTICO: item.ID_PERSONAL_AERONAUTICO,
                                    NOMBRES: item.NOMBRES,
                                    APELLIDO_PATERNO: item.APELLIDO_PATERNO,
                                    APELLIDO_MATERNO: item.APELLIDO_MATERNO,
                                    DESC_TIPO_LICENCIA: item.DESC_TIPO_LICENCIA,
                                    ID_TIPO_LICENCIA: item.ID_TIPO_LICENCIA,
                                    ID_LICENCIA: item.ID_LICENCIA,
                                    NRO_LICENCIA: item.NRO_LICENCIA,
                                    NOMBRE_COMPLETO: item.NOMBRE_COMPLETO,
                                }
                                l_Datos_Basico.push(objDatosBasico);
                            });
                        }
                        console.log(l_Datos_Basico);

                        var l_DataRapAjax = [];
                        $("#tblData tr.recorrerfila").each(function (index, element) {


                            var ident = $(this).attr("identificador");

                            var datos = {
                                XID_DET_RAP_RAI: $(element).find("#txtDetalle_" + ident).val(),
                                IDENTIFICADOR: ident,
                                ID_RAP_RAI: $(element).find("#ID_RAP_RAI_" + ident + "  option:selected").val(),
                                ID_EDICION_RAP: $(element).find("#ID_EDICION_RAP_" + ident + "  option:selected").val(),
                                ID_REVISION_RAP: $(element).find("#ID_REVISION_RAP_" + ident + "  option:selected").val(),
                                ID_CAPITULO_RAP: $(element).find("#ID_CAPITULO_RAP_" + ident + "  option:selected").val(),
                                ID_NUMERO_I_RAP: $(element).find("#ID_NUMERO_I_RAP_" + ident + "  option:selected").val(),
                                PUNTO_RAP: $(element).find("#PUNTO_RAP_" + ident).val(),
                                ID_NUMERO_F_RAP: $(element).find("#ID_NUMERO_F_RAP_" + ident + "  option:selected").val(),
                                ID_LETRA_RAP: $(element).find("#ID_LETRA_RAP_" + ident + "  option:selected").val(),
                                ID_SECUENCIA_RAP: $(element).find("#ID_SECUENCIA_RAP_" + ident + "  option:selected").val()
                            }

                            l_DataRapAjax.push(datos);
                        });
                        console.log(l_DataRapAjax);

                        var o_T_GENM_DATOS_RAI = JSON.stringify(T_GENM_DATOS_RAI);
                        var o_T_GENM_ADICIONALES_RAI = JSON.stringify(T_GENM_ADICIONALES_RAI);
                        var lDatosBasico = JSON.stringify(l_Datos_Basico);
                        var lDataRapAjax = JSON.stringify(l_DataRapAjax);

                        //var lDatosLicencia = JSON.stringify(l_Datos_Licencia);

                        formData.append("o_Datos_Rai", o_T_GENM_DATOS_RAI);
                        formData.append("o_Adicionales_Rai", o_T_GENM_ADICIONALES_RAI);
                        formData.append("l_Basico", lDatosBasico);
                        //formData.append("l_Licencia", lDatosLicencia);
                        formData.append("l_Rap", lDataRapAjax);

                        var totalArchivo = document.getElementById("file_archivo").files.length;

                        for (var i = 0; i < totalArchivo; i++) {
                            var file = document.getElementById("file_archivo").files[i];
                            formData.append("Documento", file);
                        }

                        $.ajax({
                            datatype: 'json',
                            contentType: "application/json",
                            //url: '/GestionRai/SaveDesaprobarRai',
                            url: '/GestionRai/SaveRai',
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

                                    bootbox.alert({
                                        message: "<b>LA INFORMACIÓN FUE OBSERVADA</b>",
                                        callback: function () {
                                            window.location = "/CargaReportesRai/Index";
                                        }
                                    })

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
            }
        }
    });


}


function habilitarRai() {


    bootbox.confirm("¿Esta seguro de habilitar nuevamente el suceso RAI?", function (result) {
        if (result) {

            var T_GENM_DATOS_RAI = {
                XID_DATOS_RAI: $("#XID_DATOS_RAI").val(),
                XID_REPORTE_RAI: $("#XID_REPORTE_RAI").val()
            }

            $.ajax({
                datatype: 'json',
                contentType: "application/json",
                url: '/GestionRai/SaveHabilitarRai',
                type: 'POST',
                data: JSON.stringify({ o_Rai: T_GENM_DATOS_RAI }),
                beforeSend: function () {
                    bloquoteObject();
                },
                success: function (data) {
                    console.log(data);
                    if (!data.rpta) {
                        errorAddModelo("divError", "ulListaError", data.errores);
                    } else {

                        bootbox.alert({
                            message: "<b>SE HABILITO NUEVAMENTE EL SUCESO RAI</b>",
                            callback: function () {
                                window.location = "/CargaReportesRai/Index";
                            }
                        })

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

function IniciaAeronaves() {

    LimpiarMatricula();
    $('#MATRICULA').val('');
    $("#NRO_VUELO").val('');
    $("#ID_AERODROMO_ORIGEN").data("kendoComboBox").value('');
    $("#ID_AERODROMO_DESTINO").data("kendoComboBox").value('');
    $("#RUTA").val('');
    $("#NRO_PASAJERO").val('');
    $("#DESC_ORIGEN").val('');
    $("#DESC_DESTINO").val('');

    $('#FLG_MATRICULA_DGAC').bootstrapToggle('on');
    $('#matTrue').hide();
    $('#matFalse').hide();
    $("#btnRefreshMatricula").toggleDisable();
    $("#MATRICULA").toggleEnable();
    $("#divErrorDatosBasico").hide();

    LimpiarPersonalAeronautico();

    $("#XID_TIPO_LICENCIA").data("kendoComboBox").value('');
    $("#NRO_LICENCIA").val('');
    $("#btnSearchPersonal").show();
    $("#btnRefreshPersonal").hide();
    $("#XID_TIPO_LICENCIA").data("kendoComboBox").enable(true);
    $("#NRO_LICENCIA").toggleEnable();
    $("#NOMBRE_COMPLETO").toggleEnable();
    $("#divErrorDatosTripulante").hide();



}


function KeepAlive() {
    http_request = new XMLHttpRequest();
    http_request.open('GET', keepAliveUrl);
    http_request.send(null);
};
setInterval(KeepAlive, 200000);

