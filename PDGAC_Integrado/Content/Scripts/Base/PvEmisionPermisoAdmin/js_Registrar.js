var tipoCodigo = $("#TIPO_CODIGO").val();
console.log('hola mundo,' + tipoCodigo);
$(function () {
    var Id_Permiso = $("#XID_PV_EMISION_PERMIS_VUELO").val().trim();

    $("#O_GENM_PV_SOLICITUD_PERMISO_XID_PV_PERMISO_AMBITO").css({ "width": "100%", "height": "auto" }).kendoComboBox();
    $("#O_GENM_PV_SOLICITUD_PERMISO_XID_PV_MOT_VUE_X_PER_AMB").css({ "width": "100%", "height": "auto" }).kendoComboBox();

    if ($("#XID_PV_EMISION_PERMIS_VUELO").val().trim() == null || $("#XID_PV_EMISION_PERMIS_VUELO").val().trim() == "") {
        $("#O_GENM_PV_SOLICITUD_PERMISO_XID_PV_TIPO_AMBITO").css({ "width": "100%", "height": "auto" }).kendoComboBox({
            placeholder: "[SELECCIONE]",
            dataTextField: "text",
            dataValueField: "value",
            filter: "contains",
            change: function () {
                var cmb = this;
                if (cmb.selectedIndex < 0) {
                    cmb.value('');
                }
                else {
                    var comboMotivoVuelo = $("#O_GENM_PV_SOLICITUD_PERMISO_XID_PV_MOT_VUE_X_PER_AMB").data("kendoComboBox");
                    if (comboMotivoVuelo) {
                        comboMotivoVuelo.value('');
                        comboMotivoVuelo.setDataSource([]);
                    }

                    if ($.trim($("#O_GENM_PV_SOLICITUD_PERMISO_XID_PV_TIPO_AMBITO").data("kendoComboBox").value()) != "" && $("#O_GENM_PV_SOLICITUD_PERMISO_XID_PV_TIPO_AMBITO").data("kendoComboBox").value() != null) {
                        var xidTipoAmbito = $.trim($("#O_GENM_PV_SOLICITUD_PERMISO_XID_PV_TIPO_AMBITO").data("kendoComboBox").value());
                        $.ajax({
                            datatype: 'json',
                            contentType: "application/json",
                            url: '/PvEmisionPermisoAdmin/ListaPermisoAmbito',
                            type: 'POST',
                            data: JSON.stringify({ XID_PV_TIPO_AMBITO: xidTipoAmbito }),
                            beforeSend: function () {
                                var comboBox = $("#O_GENM_PV_SOLICITUD_PERMISO_XID_PV_PERMISO_AMBITO").data("kendoComboBox");
                                if (comboBox) {
                                    comboBox.value('');
                                    comboBox.dataSource.data([]);
                                }
                            },
                            success: function (JsonResponse) {
                                data = JsonResponse.l_PermisoAmbito;
                                //console.log(JsonResponse.l_PermisoAmbito);
                                console.log(data);
                                if (data.length == 0) {
                                    $("#O_GENM_PV_SOLICITUD_PERMISO_XID_PV_PERMISO_AMBITO").css({ "width": "100%", "height": "auto" }).kendoComboBox({
                                        placeholder: "[LA LISTA DE AUTORIZACIONES EN ESTE AMBITO SE ENCUENTRA VACIO, POR FAVOR ELIJA OTRO AMBITO]"
                                    });
                                } else {
                                    $("#O_GENM_PV_SOLICITUD_PERMISO_XID_PV_PERMISO_AMBITO").css({ "width": "100%", "height": "auto" }).kendoComboBox({
                                        placeholder: "[SELECCIONE]",
                                        dataTextField: "DESCRIPCION_ESP",
                                        dataValueField: "XID_PV_PERMISO_AMBITO",
                                        dataSource: data,
                                        change: function () {
                                            var cmb = this;
                                            if (cmb.selectedIndex < 0) {
                                                cmb.value('');
                                            }
                                            else {
                                                if ($.trim($("#O_GENM_PV_SOLICITUD_PERMISO_XID_PV_PERMISO_AMBITO").data("kendoComboBox").value()) != "" && $("#O_GENM_PV_SOLICITUD_PERMISO_XID_PV_PERMISO_AMBITO").data("kendoComboBox").value() != null) {
                                                    var xidPermisoAmbito = $.trim($("#O_GENM_PV_SOLICITUD_PERMISO_XID_PV_PERMISO_AMBITO").data("kendoComboBox").value());
                                                    $.ajax({
                                                        datatype: 'json',
                                                        contentType: "application/json",
                                                        url: '/PvEmisionPermisoAdmin/ListaMotivoVueloXPermisoAmbito',
                                                        type: 'POST',
                                                        data: JSON.stringify({ XID_PV_PERMISO_AMBITO: xidPermisoAmbito }),
                                                        beforeSend: function () {
                                                            var comboBox = $("#O_GENM_PV_SOLICITUD_PERMISO_XID_PV_MOT_VUE_X_PER_AMB").data("kendoComboBox");
                                                            if (comboBox) {
                                                                comboBox.value('');
                                                                comboBox.dataSource.data([]);
                                                            }
                                                        },
                                                        success: function (JsonResponse) {
                                                            data = JsonResponse.l_MotVueXPerAmb;
                                                            //console.log(JsonResponse.l_MotVueXPerAmb);
                                                            console.log(data);
                                                            if (data.length == 0) {
                                                                $("#O_GENM_PV_SOLICITUD_PERMISO_XID_PV_MOT_VUE_X_PER_AMB").css({ "width": "100%", "height": "auto" }).kendoComboBox({
                                                                    placeholder: "[LA LISTA DE AUTORIZACIONES EN ESTE AMBITO SE ENCUENTRA VACIO, POR FAVOR ELIJA OTRO AMBITO]"
                                                                });
                                                            } else {
                                                                $("#O_GENM_PV_SOLICITUD_PERMISO_XID_PV_MOT_VUE_X_PER_AMB").css({ "width": "100%", "height": "auto" }).kendoComboBox({
                                                                    placeholder: "[SELECCIONE]",
                                                                    dataTextField: "DESC_ESP",
                                                                    dataValueField: "XID_PV_MOT_VUE_X_PER_AMB",
                                                                    dataSource: data
                                                                });
                                                            }
                                                        }
                                                    }).fail(function (jqxhr, textStatus, error) {
                                                        var err = textStatus + ', ' + error;
                                                        //console.log("Request Failed: " + err);
                                                    });
                                                    console.log(xidPermisoAmbito);
                                                }
                                            }
                                        },
                                    });
                                }
                            }
                        }).fail(function (jqxhr, textStatus, error) {
                            var err = textStatus + ', ' + error;
                            //console.log("Request Failed: " + err);
                        });
                        console.log(xidTipoAmbito);
                    }
                }
            },
        });

        $("#TIPO_CODIGO").css({ "width": "100%", "height": "auto" }).kendoComboBox({
            placeholder: "[SELECCIONE]",
            dataTextField: "text",
            dataValueField: "value",
            filter: "contains",
            change: function () {
                var cmb = this;
                tipoCodigo = cmb.value();
                modificarInformacionVuelo();
                habilitarTripulacion();
                console.log('codigo:' + tipoCodigo)
                if (cmb.selectedIndex < 0) {
                    cmb.value('');
                }
            },
        });

        $("#XID_ANO").css({ "width": "100%", "height": "auto" }).kendoComboBox({
            placeholder: "[SELECCIONE]",
            dataTextField: "text",
            dataValueField: "value",
            filter: "contains",
            change: function () {
                var cmb = this;
                if (cmb.selectedIndex < 0) {
                    cmb.value('');
                }
            },
        });

        $("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_DATOS_OPERADOR_XID_PAIS").css({ "width": "100%", "height": "auto" }).kendoComboBox({
            placeholder: "[SELECCIONE]",
            dataTextField: "text",
            dataValueField: "value",
            filter: "contains",
            change: function () {
                var cmb = this;
                if (cmb.selectedIndex < 0) {
                    cmb.value('');
                }
            },
        });

        $("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_DATOS_OPERADOR_XID_PV_USUARIO_PREVALID").css({ "width": "100%", "height": "auto" }).kendoComboBox({
            placeholder: "[SELECCIONE]",
            dataTextField: "text",
            dataValueField: "value",
            filter: "contains",
            change: function () {
                var cmb = this;
                if (cmb.selectedIndex < 0) {
                    cmb.value('');
                }
            },
        });

        $("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_AERONAVE_XID_FABRICANTE_PA").css({ "width": "100%", "height": "auto" }).kendoComboBox({
            placeholder: "[SELECCIONE]",
            dataTextField: "text",
            dataValueField: "value",
            filter: "contains",
            change: function () {
                var cmb = this;
                if (cmb.selectedIndex < 0) {
                    cmb.value('');
                }
            },
        });

        $("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_AERONAVE_XID_MODELO_TIPO_AERONAVE_PA").css({ "width": "100%", "height": "auto" }).kendoComboBox({
            placeholder: "[SELECCIONE]",
            dataTextField: "text",
            dataValueField: "value",
            filter: "contains",
            change: function () {
                var cmb = this;
                if (cmb.selectedIndex < 0) {
                    cmb.value('');
                }
            },
        });

        $("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_TRIPULANTE_XID_PAIS_EMISION").css({ "width": "100%", "height": "auto" }).kendoComboBox({
            placeholder: "[SELECCIONE]",
            dataTextField: "text",
            dataValueField: "value",
            filter: "contains",
            change: function () {
                var cmb = this;
                if (cmb.selectedIndex < 0) {
                    cmb.value('');
                }
            },
        });

        $("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_TRIPULANTE_XID_TIPO_LICENCIA").css({ "width": "100%", "height": "auto" }).kendoComboBox({
            placeholder: "[SELECCIONE]",
            dataTextField: "text",
            dataValueField: "value",
            filter: "contains",
            change: function () {
                var cmb = this;
                if (cmb.selectedIndex < 0) {
                    cmb.value('');
                }
            },
        });
    }
    else {
        $(`#TIPO_CODIGO, #XID_ANO, #O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_DATOS_OPERADOR_XID_PAIS, #O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_DATOS_OPERADOR_XID_PV_USUARIO_PREVALID, 
        #O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_AERONAVE_XID_FABRICANTE_PA, #O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_AERONAVE_XID_MODELO_TIPO_AERONAVE_PA,
        #O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_TRIPULANTE_XID_PAIS_EMISION, #O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_TRIPULANTE_XID_TIPO_LICENCIA`).prop("disabled", true);
    }

    $("input[name='FLG_ACTUALIZACION'][value='0']").prop('checked', true);
    bloquearDesbloquearNumeroPermiso();
    habilitarTripulacion();

    $("input[name='FLG_ACTUALIZACION']").on("change", function () {
        bloquearDesbloquearNumeroPermiso();
    });

    /*INFORMACION DE VUELO*/
    $("#gridInformacionVuelo").kendoGrid({
        columns: [
            { field: "ORIGEN" },
            { field: "DESTINO" },
            { field: "RUTA_PLANIFICADA" },
            { field: "FECHA_ENTRADA" },
            { field: "FECHA_SALIDA" },
            {
                template: `# if (tipoCodigo && tipoCodigo === 'PVO') { #
                                <button type="button" class="btn btn-danger" 
                                        onclick="deleteInformacionVueloOrigenDestino('#: ORIGEN #', '#: DESTINO #')">
                                    <i class="fa fa-trash"></i>
                                </button>
                            # } else { #
                                <button type="button" class="btn btn-danger" 
                                        onclick="deleteInformacionVueloRutaPlanificada('#: RUTA_PLANIFICADA #')">
                                    <i class="fa fa-trash"></i>
                                </button>
                            # } #`,
                width: "60px"
            }
        ],
    });

    modificarInformacionVuelo();

    $("#btnAddInformacionVueloRutaPlanificada").click(function (e) {
        agregarInformacionVuelo();
    });

    $("#btnAddInformacionVueloOrigenDestino").click(function (e) {
        agregarInformacionVuelo();
    });

    /*DATOS DE LA AERONAVE*/
    $("#btnSelMatricula").click(function (e) {
        var matricula = $("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_AERONAVE_MATRICULA").val();
        var namePattern = /^(?!-)[A-Za-z0-9-]+(?<!-)$/;

        if (!matricula || !namePattern.test(matricula)) {
            divErrMatricula("Ingrese una matrícula válida.", "text-danger");
            return;
        }

        habilitarEditarAeronave();
        $("#btnAddMatricula").prop("disabled", false);

        $.ajax({
            dataType: "json",
            url: "/PvEmisionPermisoAdmin/AjaxGetAeronave",
            data: {
                MATRICULA: matricula
            },
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                if (!data.Rpta) {
                    habilitarCamposAeronave();
                    $("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_AERONAVE_MATRICULA").val(matricula);
                    $("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_AERONAVE_MATRICULA").prop("disabled", true);
                    divErrMatricula("La matrícula no pertenece al parque aéreo de la DGAC.", "text-danger");
                    desbloqObject();
                    return;
                }

                deshabilitarCamposAeronave();
                $("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_AERONAVE_XID_PV_PREVALIDAR_AERONAVE").val(data.Aeronave.XID_PV_PREVALIDAR_AERONAVE);
                $("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_AERONAVE_XID_AERONAVE_PA").val(data.Aeronave.XID_AERONAVE_PA);
                $("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_AERONAVE_MATRICULA").val(data.Aeronave.MATRICULA);
                $("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_AERONAVE_XID_FABRICANTE_PA").data("kendoComboBox").value(data.Aeronave.XID_FABRICANTE_PA);
                $("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_AERONAVE_XID_MODELO_TIPO_AERONAVE_PA").data("kendoComboBox").value(data.Aeronave.XID_MODELO_TIPO_AERONAVE_PA);
                $("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_AERONAVE_PESO_BASICO_VACIO").val(data.Aeronave.PESO_BASICO_VACIO);
                $("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_AERONAVE_CALLSIGN").val(data.Aeronave.CALLSIGN);
                $("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_AERONAVE_NUMERO_VUELO").val(data.Aeronave.NUMERO_VUELO);
                $("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_AERONAVE_FECHA_VENCIMIENTO").val(data.Aeronave.FECHA_VENCIMIENTO);

                if (!data.Aeronave.XID_FABRICANTE_PA) $("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_AERONAVE_XID_FABRICANTE_PA").data("kendoComboBox").enable();
                if (!data.Aeronave.XID_MODELO_TIPO_AERONAVE_PA) $("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_AERONAVE_XID_MODELO_TIPO_AERONAVE_PA").data("kendoComboBox").enable();
                if (!data.Aeronave.PESO_BASICO_VACIO) $("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_AERONAVE_PESO_BASICO_VACIO").prop("disabled", false);
                if (!data.Aeronave.CALLSIGN) $("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_AERONAVE_CALLSIGN").prop("disabled", false);
                if (!data.Aeronave.NUMERO_VUELO) $("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_AERONAVE_NUMERO_VUELO").prop("disabled", false);
                if (!data.Aeronave.FECHA_VENCIMIENTO) $("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_AERONAVE_FECHA_VENCIMIENTO").data("kendoDatePicker").enable();

                divErrMatricula("La matrícula pertenece al parque aéreo de la DGAC.", "text-success");
                desbloqObject();
            }
        });
    });

    $("#btnEditMatricula").click(function (e) {
        $("#btnEditMatricula").hide();
        $("#btnSelMatricula").show();
        limpiarAeronave();
        deshabilitarCamposAeronave();
        divErrMatricula("");
        $("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_AERONAVE_MATRICULA").prop("disabled", false);
        $("#btnAddMatricula").prop("disabled", true);
    });

    $("#gridAeronave").kendoGrid({
        columns: [
            { field: "XID_PV_PREVALIDAR_AERONAVE" },
            { field: "XID_AERONAVE_PA" },
            { field: "XID_FABRICANTE_PA" },
            { field: "FABRICANTE" },
            { field: "XID_MODELO_TIPO_AERONAVE_PA" },
            { field: "TIPO_AERONAVE" },
            { field: "MATRICULA" },
            { field: "PESO_BASICO_VACIO" },
            { field: "CALLSIGN" },
            { field: "NUMERO_VUELO" },
            { field: "FECHA_VENCIMIENTO" },
            {
                template: '<button type="button" class="btn btn-danger" onclick="deleteMatricula(\'#: MATRICULA #\')"><i class="fa fa-trash"></i></button>',
                width: "60px"
            }
        ],
    });

    $("#gridAeronave").data("kendoGrid").hideColumn("XID_PV_PREVALIDAR_AERONAVE");
    $("#gridAeronave").data("kendoGrid").hideColumn("XID_AERONAVE_PA");
    $("#gridAeronave").data("kendoGrid").hideColumn("XID_FABRICANTE_PA");
    $("#gridAeronave").data("kendoGrid").hideColumn("XID_MODELO_TIPO_AERONAVE_PA");

    $("#btnAddMatricula").click(function (e) {
        var grid = $("#gridAeronave").data("kendoGrid");
        if (grid) {
            var dataSource = grid.dataSource;
            var data = dataSource.data();
            var xidPvPrevalidarAeronave = $("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_AERONAVE_XID_PV_PREVALIDAR_AERONAVE").val();
            var xidAeronavePa = $("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_AERONAVE_XID_AERONAVE_PA").val();
            var xidFabricantePa = $("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_AERONAVE_XID_FABRICANTE_PA").data("kendoComboBox").value();
            var fabricante = $("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_AERONAVE_XID_FABRICANTE_PA").data("kendoComboBox").text();
            var xidModeloTipoAeronavePa = $("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_AERONAVE_XID_MODELO_TIPO_AERONAVE_PA").data("kendoComboBox").value();
            var tipoAeronave = $("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_AERONAVE_XID_MODELO_TIPO_AERONAVE_PA").data("kendoComboBox").text();
            var matricula = $("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_AERONAVE_MATRICULA").val().toUpperCase().trim();
            var pesoBasicoVacio = $("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_AERONAVE_PESO_BASICO_VACIO").val();
            var callsign = $("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_AERONAVE_CALLSIGN").val().toUpperCase().trim();
            var numeroVuelo = $("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_AERONAVE_NUMERO_VUELO").val().toUpperCase().trim();
            var fechaVencimiento = $("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_AERONAVE_FECHA_VENCIMIENTO").val();
            var errores = [];
            var namePattern = /^(?!-)[A-Za-z0-9-]+(?<!-)$/;
            var fechaRegex = /^(0[1-9]|[12]\d|3[01])\/(0[1-9]|1[0-2])\/(19|20)\d\d$/;

            if (!matricula || matricula == '')
                errores.push("<li>Debe ingresar una matrícula.</li>");
            else {
                if (!namePattern.test(matricula))
                    errores.push("<li>Ingrese una matrícula válida.</li>");
            }
            if (!fabricante || fabricante == '')
                errores.push("<li>Debe seleccionar un fabricante.</li>");
            if (!tipoAeronave || tipoAeronave == '')
                errores.push("<li>Debe seleccionar un tipo de aeronave.</li>");
            if (!pesoBasicoVacio || pesoBasicoVacio == '')
                errores.push("<li>Debe ingresar el peso de la aeronave vacia en Kg.</li>");
            else {
                if (isNaN(pesoBasicoVacio))
                    errores.push("<li>Debe ingresar solo números en el campo peso.</li>");
            }
            if (callsign != '' && !namePattern.test(callsign))
                errores.push("<li>En el campo callsing solo se permiten letras y numeros.</li>");
            if (numeroVuelo != '' && !namePattern.test(numeroVuelo))
                errores.push("<li>En el campo número de vuelo solo se permiten letras y numeros.</li>");
            if (!fechaVencimiento || fechaVencimiento == '')
                errores.push("<li>Debe ingresar una fecha de vencimiento.</li>");
            else {
                if (!fechaRegex.test(fechaVencimiento))
                    errores.push("<li>La fecha de entrada ingresada no es válida. Debe estar en formato DD/MM/YYYY.</li>");
                else {
                    var partesFecha = fechaVencimiento.split("/");
                    var fechaConvertida = partesFecha[2] + "-" + partesFecha[1] + "-" + partesFecha[0]; // YYYY-MM-DD
                    var fechaObj = new Date(fechaConvertida);

                    if (isNaN(fechaObj.getTime())) {
                        errores.push("<li>La fecha de vencimiento no es válida.</li>");
                    }
                }
            }
            if (errores.length > 0) {
                var mensajeError = "<strong>Se detectaron los siguientes errores:<ul>" + errores.join("") + "</ul></strong>";
                return divErrMatricula(mensajeError, "text-danger");
            }

            for (var i = 0; i < data.length; i++) {
                if (data[i].MATRICULA == matricula) {
                    bootbox.alert('<h4 class="text-center">Ya existe la matrícula en la tabla</h4>');
                    return;
                }
            }


            dataSource.insert(data.length, {
                XID_PV_PREVALIDAR_AERONAVE: xidPvPrevalidarAeronave,
                XID_AERONAVE_PA: xidAeronavePa,
                XID_FABRICANTE_PA: xidFabricantePa,
                FABRICANTE: fabricante,
                XID_MODELO_TIPO_AERONAVE_PA: xidModeloTipoAeronavePa,
                TIPO_AERONAVE: tipoAeronave,
                MATRICULA: matricula,
                PESO_BASICO_VACIO: pesoBasicoVacio,
                CALLSIGN: callsign,
                NUMERO_VUELO: numeroVuelo,
                FECHA_VENCIMIENTO: fechaVencimiento
            });

            $("#btnEditMatricula").trigger("click");
        }
    });

    /*DATOS DE LA TRIPULACION*/
    $("#btnSelTripulanteLicencia").click(function (e) {
        var xidPaisEmision = $("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_TRIPULANTE_XID_PAIS_EMISION").data("kendoComboBox").value();
        var xidTipoLicencia = $("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_TRIPULANTE_XID_TIPO_LICENCIA").data("kendoComboBox").value();
        var numeroLicencia = $("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_TRIPULANTE_NUMERO_LICENCIA").val();
        var namePattern = /^[A-Za-z0-9-]+$/;

        var errores = [];

        if (!xidPaisEmision)
            errores.push("<li>Seleccione un país de emisión.</li>");
        if (!xidTipoLicencia)
            errores.push("<li>Seleccione un tipo de licencia.</li>");

        if (!numeroLicencia || !namePattern.test(numeroLicencia))
            errores.push("<li>Seleccione un número de licencia válido.</li>");

        if (errores.length > 0) {
            var mensajeError = "<strong>Se detectaron los siguientes errores:<ul>" + errores.join("") + "</ul></strong>";
            return divErrTripulante(mensajeError, "text-danger");
        }

        habilitarEditarTripulante();
        $("#btnAddTripulanteLicencia").prop("disabled", false);

        $.ajax({
            dataType: "json",
            url: "/PvEmisionPermisoAdmin/AjaxGetTripulanteLicencia",
            data: {
                XID_PAIS_EMISION: xidPaisEmision,
                XID_TIPO_LICENCIA: xidTipoLicencia,
                NUMERO_LICENCIA: numeroLicencia
            },
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                if (!data.Rpta) {
                    habilitarCamposTripulante();
                    $("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_TRIPULANTE_XID_PAIS_EMISION").data("kendoComboBox").value(xidPaisEmision);
                    $("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_TRIPULANTE_XID_TIPO_LICENCIA").data("kendoComboBox").value(xidTipoLicencia);
                    $("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_TRIPULANTE_NUMERO_LICENCIA").val(numeroLicencia);
                    $("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_TRIPULANTE_XID_PAIS_EMISION").data("kendoComboBox").enable(false);
                    $("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_TRIPULANTE_XID_TIPO_LICENCIA").data("kendoComboBox").enable(false);
                    $("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_TRIPULANTE_NUMERO_LICENCIA").prop("disabled", true);
                    divErrTripulante("El tripulante no está dentro del personal aeronáutico de la DGAC.", "text-danger");
                    desbloqObject();
                    return;
                }

                deshabilitarCamposTripulante();
                $("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_TRIPULANTE_XID_PV_PREVALIDAR_TRIPU").val(data.Tripulante.XID_PV_PREVALIDAR_TRIPU);
                $("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_TRIPULANTE_XID_LICENCIA").val(data.Tripulante.XID_LICENCIA);
                $("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_TRIPULANTE_XID_PERSONAL_AERONAUTICO").val(data.Tripulante.XID_PERSONAL_AERONAUTICO);
                $("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_TRIPULANTE_XID_PERSONA_NATURAL").val(data.Tripulante.XID_PERSONA_NATURAL);
                $("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_TRIPULANTE_XID_PAIS_EMISION").data("kendoComboBox").value(data.Tripulante.XID_PAIS_EMISION);
                $("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_TRIPULANTE_XID_TIPO_LICENCIA").data("kendoComboBox").value(data.Tripulante.XID_TIPO_LICENCIA);
                $("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_TRIPULANTE_NUMERO_LICENCIA").val(data.Tripulante.NUMERO_LICENCIA);
                $("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_TRIPULANTE_NOMBRE").val(data.Tripulante.NOMBRE);
                $("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_TRIPULANTE_APELLIDO_PATERNO").val(data.Tripulante.APELLIDO_PATERNO);
                $("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_TRIPULANTE_APELLIDO_MATERNO").val(data.Tripulante.APELLIDO_MATERNO);
                $("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_TRIPULANTE_FECHA_VENCIMIENTO").val(data.Tripulante.FECHA_VENCIMIENTO);

                if (!data.Tripulante.XID_PAIS_EMISION) $("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_TRIPULANTE_XID_PAIS_EMISION").data("kendoComboBox").enable();
                if (!data.Tripulante.FECHA_VENCIMIENTO) $("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_TRIPULANTE_FECHA_VENCIMIENTO").data("kendoDatePicker").enable();
                divErrTripulante("El tripulante pertenece al personal aeronáutico de la DGAC.", "text-success");
                desbloqObject();
            }
        });
    });

    $("#btnEditTripulanteLicencia").click(function (e) {
        $("#btnEditTripulanteLicencia").hide();
        $("#btnSelTripulanteLicencia").show();
        limpiarTripulante();
        bloquearDesbloquearCamposTripulante();
        divErrTripulante("");
        $("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_TRIPULANTE_NUMERO_LICENCIA").prop("disabled", false);
        $("#btnAddTripulanteLicencia").prop("disabled", true);
    });

    $("#gridTripulante").kendoGrid({
        columns: [
            { field: "XID_PV_PREVALIDAR_TRIPU" },
            { field: "XID_LICENCIA" },
            { field: "XID_PERSONAL_AERONAUTICO" },
            { field: "XID_PERSONA_NATURAL" },
            { field: "XID_PAIS_EMISION" },
            { field: "PAIS_EMISION" },
            { field: "XID_TIPO_LICENCIA" },
            { field: "TIPO_LICENCIA" },
            { field: "NUMERO_LICENCIA" },
            { field: "NOMBRE" },
            { field: "APELLIDO_PATERNO" },
            { field: "APELLIDO_MATERNO" },
            { field: "FECHA_VENCIMIENTO" },
            {
                template: '<button type="button" class="btn btn-danger" onclick="deleteTripulante(\'#: XID_PAIS_EMISION #\', \'#: XID_TIPO_LICENCIA #\', \'#: NUMERO_LICENCIA #\')"><i class="fa fa-trash"></i></button>',
                width: "60px"
            }
        ],
    });

    $("#gridTripulante").data("kendoGrid").hideColumn("XID_PV_PREVALIDAR_TRIPU");
    $("#gridTripulante").data("kendoGrid").hideColumn("XID_LICENCIA");
    $("#gridTripulante").data("kendoGrid").hideColumn("XID_PERSONAL_AERONAUTICO");
    $("#gridTripulante").data("kendoGrid").hideColumn("XID_PERSONA_NATURAL");
    $("#gridTripulante").data("kendoGrid").hideColumn("XID_PAIS_EMISION");
    $("#gridTripulante").data("kendoGrid").hideColumn("XID_TIPO_LICENCIA");

    $("#btnAddTripulanteLicencia").click(function (e) {
        var grid = $("#gridTripulante").data("kendoGrid");
        if (grid) {
            var dataSource = grid.dataSource;
            var data = dataSource.data();
            var xidPvPrevalidarTripu = $("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_TRIPULANTE_XID_PV_PREVALIDAR_TRIPU").val();
            var xidLicencia = $("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_TRIPULANTE_XID_LICENCIA").val();
            var xidPersonalAeronautico = $("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_TRIPULANTE_XID_PERSONAL_AERONAUTICO").val();
            var xidPersonaNatural = $("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_TRIPULANTE_XID_PERSONA_NATURAL").val();
            var xidPaisEmision = $("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_TRIPULANTE_XID_PAIS_EMISION").data("kendoComboBox").value();
            var paisEmision = $("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_TRIPULANTE_XID_PAIS_EMISION").data("kendoComboBox").text();
            var xidTipoLicencia = $("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_TRIPULANTE_XID_TIPO_LICENCIA").data("kendoComboBox").value();
            var tipoLicencia = $("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_TRIPULANTE_XID_TIPO_LICENCIA").data("kendoComboBox").text();
            var numeroLicencia = $("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_TRIPULANTE_NUMERO_LICENCIA").val().toUpperCase().trim();
            var nombre = $("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_TRIPULANTE_NOMBRE").val().toUpperCase().trim();
            var apellidoPaterno = $("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_TRIPULANTE_APELLIDO_PATERNO").val().toUpperCase().trim();
            var apellidoMaterno = $("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_TRIPULANTE_APELLIDO_MATERNO").val().toUpperCase().trim();
            var fechaVencimiento = $("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_TRIPULANTE_FECHA_VENCIMIENTO").val();
            var errores = [];
            var namePattern = /^([A-Za-záéíóúÁÉÍÓÚÑñ]{2,}\s?){1,7}$/;
            var fechaRegex = /^(0[1-9]|[12]\d|3[01])\/(0[1-9]|1[0-2])\/(19|20)\d\d$/;

            if (!nombre || nombre == '')
                errores.push("<li>Debe ingresar un nombre.</li>");
            else {
                if (!namePattern.test(nombre))
                    errores.push("<li>Ingrese un nombre válido.</li>");
            }
            if (!apellidoPaterno || apellidoPaterno == '')
                errores.push("<li>Debe ingresar un apellido paterno.</li>");
            else {
                if (!namePattern.test(apellidoPaterno))
                    errores.push("<li>Ingrese un apellido paterno válido.</li>");
            }
            if (apellidoMaterno != '' && !namePattern.test(apellidoMaterno))
                errores.push("<li>Ingrese un apellido materno válido.</li>");
            if (!fechaVencimiento || fechaVencimiento == '')
                errores.push("<li>Debe ingresar una fecha de vencimiento.</li>");
            else {
                if (!fechaRegex.test(fechaVencimiento))
                    errores.push("<li>La fecha de entrada ingresada no es válida. Debe estar en formato DD/MM/YYYY.</li>");
                else {
                    var partesFecha = fechaVencimiento.split("/");
                    var fechaConvertida = partesFecha[2] + "-" + partesFecha[1] + "-" + partesFecha[0]; // YYYY-MM-DD
                    var fechaObj = new Date(fechaConvertida);

                    if (isNaN(fechaObj.getTime())) {
                        errores.push("<li>La fecha de vencimiento no es válida.</li>");
                    }
                }
            }
            if (errores.length > 0) {
                var mensajeError = "<strong>Se detectaron los siguientes errores:<ul>" + errores.join("") + "</ul></strong>";
                return divErrTripulante(mensajeError, "text-danger");
            }

            for (var i = 0; i < data.length; i++) {
                if (data[i].XID_PAIS_EMISION == xidPaisEmision && data[i].XID_TIPO_LICENCIA == xidTipoLicencia && data[i].NUMERO_LICENCIA == numero_licencia) {
                    bootbox.alert('<h4 class="text-center">Ya existe el tripulante en la tabla</h4>');
                    return;
                }
            }

            dataSource.insert(data.length, {
                XID_PV_PREVALIDAR_TRIPU: xidPvPrevalidarTripu,
                XID_LICENCIA: xidLicencia,
                XID_PERSONAL_AERONAUTICO: xidPersonalAeronautico,
                XID_PERSONA_NATURAL: xidPersonaNatural,
                XID_PAIS_EMISION: xidPaisEmision,
                PAIS_EMISION: paisEmision,
                XID_TIPO_LICENCIA: xidTipoLicencia,
                TIPO_LICENCIA: tipoLicencia,
                NUMERO_LICENCIA: numeroLicencia,
                NOMBRE: nombre,
                APELLIDO_PATERNO: apellidoPaterno,
                APELLIDO_MATERNO: apellidoMaterno,
                FECHA_VENCIMIENTO: fechaVencimiento
            });

            $("#btnEditTripulanteLicencia").trigger("click");
        }
    });

    $(".kComboBox").css("width", "100%").kendoComboBox({
        filter: "contains"
    });

    $(".kDatePicker").css("width", "100%").kendoDatePicker();

    var fecha = new Date();
    var aaaa = fecha.getFullYear();
    var mm = fecha.getMonth() + 1;
    var dia = fecha.getDate();

    $("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_INFORMACION_VUELO_FECHA_ENTRADA").css("width", "100%").kendoDatePicker({
        min: new Date(aaaa - 2, parseInt(mm) - 1, parseInt(dia)),
        max: new Date(aaaa + 2, parseInt(mm) - 1, parseInt(dia)),
        change: function (e) {
            var dt = e.sender;
            var value = dt.value();

            if (value === null) {
                value = kendo.parseDate(dt.element.val(), dt.options.parseFormats)
            }
            if (value < dt.min()) {
                dt.value(dt.min())
            }
            else if (value > dt.max()) {
                dt.value(dt.max())
            }
        }
    });

    $("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_INFORMACION_VUELO_FECHA_SALIDA").css("width", "100%").kendoDatePicker({
        min: new Date(aaaa - 2, parseInt(mm) - 1, parseInt(dia)),
        max: new Date(aaaa + 2, parseInt(mm) - 1, parseInt(dia)),
        change: function (e) {
            var dt = e.sender;
            var value = dt.value();

            if (value === null) {
                value = kendo.parseDate(dt.element.val(), dt.options.parseFormats)
            }
            if (value < dt.min()) {
                dt.value(dt.min())
            }
            else if (value > dt.max()) {
                dt.value(dt.max())
            }
        }
    });

    $("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_AERONAVE_FECHA_VENCIMIENTO").css("width", "100%").kendoDatePicker({
        min: new Date(aaaa - 2, parseInt(mm) - 1, parseInt(dia)),
        max: new Date(aaaa + 10, parseInt(mm) - 1, parseInt(dia)),
        change: function (e) {
            var dt = e.sender;
            var value = dt.value();

            if (value === null) {
                value = kendo.parseDate(dt.element.val(), dt.options.parseFormats)
            }
            if (value < dt.min()) {
                dt.value(dt.min())
            }
            else if (value > dt.max()) {
                dt.value(dt.max())
            }
        }
    });

    $("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_TRIPULANTE_FECHA_VENCIMIENTO").css("width", "100%").kendoDatePicker({
        min: new Date(aaaa - 2, parseInt(mm) - 1, parseInt(dia)),
        max: new Date(aaaa + 10, parseInt(mm) - 1, parseInt(dia)),
        change: function (e) {
            var dt = e.sender;
            var value = dt.value();

            if (value === null) {
                value = kendo.parseDate(dt.element.val(), dt.options.parseFormats)
            }
            if (value < dt.min()) {
                dt.value(dt.min())
            }
            else if (value > dt.max()) {
                dt.value(dt.max())
            }
        }
    });

    bloquearDesbloquearCamposTripulante();

    /*OBTENER PERMISO DE VUELO*/
    $("#btnBuscarPermiso").click(function (e) {
        var errores = [];
        var numeracionRegex = /^\d{4}$/;
        var codigo = $("#TIPO_CODIGO").val();
        var numeracion = $("#NUMERACION").val();
        var anio = $("#XID_ANO").val();

        if (!codigo || codigo == '')
            errores.push("<li>Debe ingresar el código del permiso.</li>");
        if (!numeracion || numeracion == '')
            errores.push("<li>Debe ingresar la numeración del permiso.</li>");
        else {
            if (!numeracionRegex.test(numeracion))
                errores.push("<li>Solo se permiten dígitos y deben ser exactamente 4. Numeración válida: Del 0001 hasta 9999.</li>");
        }
        if (!anio || anio == '')
            errores.push("<li>Debe ingresar el año del permiso.</li>");
        if (errores.length > 0) {
            var mensajeError = "<strong>Se detectaron los siguientes errores:<ul>" + errores.join("") + "</ul></strong>";
            return divErrPermiso(mensajeError, "text-danger");
        }

        var correlativo = codigo + '-' + numeracion + '-' + $("#XID_ANO").data("kendoComboBox").text();

        $.ajax({
            dataType: "json",
            url: "/PvEmisionPermisoAdmin/AjaxGetPermisoVuelo",
            data: {
                CORRELATIVO: correlativo
            },
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                if (!data.Rpta) {
                    divErrPermiso(data.o_GENM_PV_SOLICITUD_PERMISO.OUT_MESSAGE, "text-danger");
                    desbloqObject();
                    return;
                }

                deshabilitarCamposAeronave();
                $("#O_GENM_PV_SOLICITUD_PERMISO_XID_PV_TIPO_AMBITO").data("kendoComboBox").value(data.o_GENM_PV_SOLICITUD_PERMISO.XID_PV_TIPO_AMBITO);

                $.ajax({
                    datatype: 'json',
                    contentType: "application/json",
                    url: '/PvEmisionPermisoAdmin/ListaPermisoAmbito',
                    type: 'POST',
                    data: JSON.stringify({ XID_PV_TIPO_AMBITO: data.o_GENM_PV_SOLICITUD_PERMISO.XID_PV_TIPO_AMBITO }),
                    beforeSend: function () {
                        var comboBox = $("#O_GENM_PV_SOLICITUD_PERMISO_XID_PV_PERMISO_AMBITO").data("kendoComboBox");
                        if (comboBox) {
                            comboBox.value('');
                            comboBox.dataSource.data([]);
                        }
                    },
                    success: function (JsonResponse) {
                        data = JsonResponse.l_PermisoAmbito;
                        //console.log(JsonResponse.l_PermisoAmbito);
                        console.log(data);
                        if (data.length == 0) {
                            $("#O_GENM_PV_SOLICITUD_PERMISO_XID_PV_PERMISO_AMBITO").css({ "width": "100%", "height": "auto" }).kendoComboBox({
                                placeholder: "[LA LISTA DE AUTORIZACIONES EN ESTE AMBITO SE ENCUENTRA VACIO, POR FAVOR ELIJA OTRO AMBITO]"
                            });
                        } else {
                            $("#O_GENM_PV_SOLICITUD_PERMISO_XID_PV_PERMISO_AMBITO").css({ "width": "100%", "height": "auto" }).kendoComboBox({
                                placeholder: "[SELECCIONE]",
                                dataTextField: "DESCRIPCION_ESP",
                                dataValueField: "XID_PV_PERMISO_AMBITO",
                                dataSource: data
                            });
                        }        
                    }
                }).fail(function (jqxhr, textStatus, error) {
                    var err = textStatus + ', ' + error;
                    //console.log("Request Failed: " + err);
                });

                $("#O_GENM_PV_SOLICITUD_PERMISO_XID_PV_PERMISO_AMBITO").data("kendoComboBox").value(data.o_GENM_PV_SOLICITUD_PERMISO.XID_PV_PERMISO_AMBITO)

                $.ajax({
                    datatype: 'json',
                    contentType: "application/json",
                    url: '/PvEmisionPermisoAdmin/ListaMotivoVueloXPermisoAmbito',
                    type: 'POST',
                    data: JSON.stringify({ XID_PV_PERMISO_AMBITO: data.o_GENM_PV_SOLICITUD_PERMISO.XID_PV_PERMISO_AMBITO }),
                    beforeSend: function () {
                        var comboBox = $("#O_GENM_PV_SOLICITUD_PERMISO_XID_PV_MOT_VUE_X_PER_AMB").data("kendoComboBox");
                        if (comboBox) {
                            comboBox.value('');
                            comboBox.dataSource.data([]);
                        }
                    },
                    success: function (JsonResponse) {
                        data = JsonResponse.l_MotVueXPerAmb;
                        //console.log(JsonResponse.l_MotVueXPerAmb);
                        console.log(data);
                        if (data.length == 0) {
                            $("#O_GENM_PV_SOLICITUD_PERMISO_XID_PV_MOT_VUE_X_PER_AMB").css({ "width": "100%", "height": "auto" }).kendoComboBox({
                                placeholder: "[LA LISTA DE AUTORIZACIONES EN ESTE AMBITO SE ENCUENTRA VACIO, POR FAVOR ELIJA OTRO AMBITO]"
                            });
                        } else {
                            $("#O_GENM_PV_SOLICITUD_PERMISO_XID_PV_MOT_VUE_X_PER_AMB").css({ "width": "100%", "height": "auto" }).kendoComboBox({
                                placeholder: "[SELECCIONE]",
                                dataTextField: "DESC_ESP",
                                dataValueField: "XID_PV_MOT_VUE_X_PER_AMB",
                                dataSource: data
                            });
                        }
                    }
                }).fail(function (jqxhr, textStatus, error) {
                    var err = textStatus + ', ' + error;
                    //console.log("Request Failed: " + err);
                });
              
                $("#O_GENM_PV_SOLICITUD_PERMISO_XID_PV_MOT_VUE_X_PER_AMB").data("kendoComboBox").value(data.o_GENM_PV_SOLICITUD_PERMISO.XID_PV_MOT_VUE_X_PER_AMB);
                $("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_DATOS_OPERADOR_XID_PV_USUARIO_PREVALID").data("kendoComboBox").value(data.o_GENM_PV_SOLICITUD_PERMISO.O_GEND_PV_DATOS_OPERADOR.XID_PV_USUARIO_PREVALID);
                $("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_DATOS_OPERADOR_NOMBRE_RAZON_SOCIAL").val(data.o_GENM_PV_SOLICITUD_PERMISO.O_GEND_PV_DATOS_OPERADOR.NOMBRE_RAZON_SOCIAL);
                $("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_DATOS_OPERADOR_XID_PAIS").data("kendoComboBox").value(data.o_GENM_PV_SOLICITUD_PERMISO.O_GEND_PV_DATOS_OPERADOR.XID_PAIS);
                $("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_DATOS_OPERADOR_DOMICILIO").val(data.o_GENM_PV_SOLICITUD_PERMISO.O_GEND_PV_DATOS_OPERADOR.DOMICILIO);
                $("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_DATOS_OPERADOR_TELEFONO").val(data.o_GENM_PV_SOLICITUD_PERMISO.O_GEND_PV_DATOS_OPERADOR.TELEFONO);
                $("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_DATOS_OPERADOR_EMAIL").val(data.o_GENM_PV_SOLICITUD_PERMISO.O_GEND_PV_DATOS_OPERADOR.EMAIL);
                $("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_DATOS_SOLICITANTE_NOMBRE_RAZON_SOCIAL").val(data.o_GENM_PV_SOLICITUD_PERMISO.O_GEND_PV_DATOS_SOLICITANTE.NOMBRE_RAZON_SOCIAL);
                $("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_DATOS_SOLICITANTE_FBO").val(data.o_GENM_PV_SOLICITUD_PERMISO.O_GEND_PV_DATOS_SOLICITANTE.FBO);
                $("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_DATOS_SOLICITANTE_CARGO").val(data.o_GENM_PV_SOLICITUD_PERMISO.O_GEND_PV_DATOS_SOLICITANTE.CARGO);
                $("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_DATOS_SOLICITANTE_TELEFONO").val(data.o_GENM_PV_SOLICITUD_PERMISO.O_GEND_PV_DATOS_SOLICITANTE.TELEFONO);
                $("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_DATOS_SOLICITANTE_EMAIL").val(data.o_GENM_PV_SOLICITUD_PERMISO.O_GEND_PV_DATOS_SOLICITANTE.EMAIL);
                $("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_DATOS_FACTURACION_NOMBRE_RAZON_SOCIAL").val(data.o_GENM_PV_SOLICITUD_PERMISO.O_GEND_PV_DATOS_FACTURACION.NOMBRE_RAZON_SOCIAL);
                $("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_DATOS_FACTURACION_DOMICILIO").val(data.o_GENM_PV_SOLICITUD_PERMISO.O_GEND_PV_DATOS_FACTURACION.DOMICILIO);
                $("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_DATOS_FACTURACION_TELEFONO").val(data.o_GENM_PV_SOLICITUD_PERMISO.O_GEND_PV_DATOS_FACTURACION.TELEFONO);
                $("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_DATOS_FACTURACION_EMAIL").val(data.o_GENM_PV_SOLICITUD_PERMISO.O_GEND_PV_DATOS_FACTURACION.EMAIL);

                var listaDatos = data.o_GENM_PV_SOLICITUD_PERMISO.L_GEND_PV_INFORMACION_VUELO;
                var registros = [];
                var grid = $("#gridInformacionVuelo").data("kendoGrid");

                if (grid) {
                    var dataSource = grid.dataSource;
                    dataSource.data([]);
                }

                if (codigo === "PVO") {
                    registros = listaDatos.map(function (item) {
                        return {
                            ORIGEN: item.ORIGEN,
                            DESTINO: item.DESTINO,
                            FECHA_ENTRADA: item.FECHA_ENTRADA,
                            FECHA_SALIDA: item.FECHA_SALIDA
                        };
                    });
                } else {
                    registros = listaDatos.map(function (item) {
                        return {
                            RUTA_PLANIFICADA: item.RUTA_PLANIFICADA,
                            FECHA_ENTRADA: item.FECHA_ENTRADA,
                            FECHA_SALIDA: item.FECHA_SALIDA
                        };
                    });
                }
                
                grid.dataSource.data(registros);
                grid.refresh();

                listaDatos = data.o_GENM_PV_SOLICITUD_PERMISO.L_GEND_PV_AERONAVE;
                registros = [];
                grid = $("#gridAeronave").data("kendoGrid");

                if (grid) {
                    var dataSource = grid.dataSource;
                    dataSource.data([]);
                }

                registros = listaDatos.map(function (item) {
                    return {
                        XID_PV_PREVALIDAR_AERONAVE: item.XID_PV_PREVALIDAR_AERONAVE,
                        XID_AERONAVE_PA: item.XID_AERONAVE_PA,
                        XID_FABRICANTE_PA: item.XID_FABRICANTE_PA,
                        FABRICANTE: item.FABRICANTE,
                        XID_MODELO_TIPO_AERONAVE_PA: item.XID_MODELO_TIPO_AERONAVE_PA,
                        TIPO_AERONAVE: item.TIPO_AERONAVE,
                        MATRICULA: item.MATRICULA,
                        PESO_BASICO_VACIO: item.PESO_BASICO_VACIO,
                        CALLSIGN: item.CALLSIGN,
                        NUMERO_VUELO: item.NUMERO_VUELO,
                        FECHA_VENCIMIENTO: item.FECHA_VENCIMIENTO
                    };
                });

                grid.dataSource.data(registros);
                grid.refresh();

                listaDatos = data.o_GENM_PV_SOLICITUD_PERMISO.L_GEND_PV_TRIPULANTE;
                registros = [];
                grid = $("#gridTripulante").data("kendoGrid");

                if (grid) {
                    var dataSource = grid.dataSource;
                    dataSource.data([]);
                }

                if (codigo !== "PVO") {
                    registros = listaDatos.map(function (item) {
                        return {
                            XID_PV_PREVALIDAR_TRIPU: item.XID_PV_PREVALIDAR_TRIPU,
                            XID_LICENCIA: item.XID_LICENCIA,
                            XID_PERSONAL_AERONAUTICO: item.XID_PERSONAL_AERONAUTICO,
                            XID_PERSONA_NATURAL: item.XID_PERSONA_NATURAL,
                            XID_PAIS_EMISION: item.XID_PAIS_EMISION,
                            PAIS_EMISION: item.PAIS_EMISION,
                            XID_TIPO_LICENCIA: item.XID_TIPO_LICENCIA,
                            TIPO_LICENCIA: item.TIPO_LICENCIA,
                            NUMERO_LICENCIA: item.NUMERO_LICENCIA,
                            NOMBRE: item.NOMBRE,
                            APELLIDO_PATERNO: item.APELLIDO_PATERNO,
                            APELLIDO_MATERNO: item.APELLIDO_MATERNO,
                            FECHA_VENCIMIENTO: item.FECHA_VENCIMIENTO
                        };
                    });
                } 

                grid.dataSource.data(registros);
                grid.refresh();

                divErrPermiso("Se ha cargado el permiso de vuelo.", "text-success");
                desbloqObject();
            }
        });
    });

    $("#btnLimpiarPermiso").click(function (e) {
        divErrPermiso("");
        var codigo = $("#TIPO_CODIGO").val();
        $("#NUMERACION").val('');
        $("#XID_ANO").data("kendoComboBox").value('');
        $("#O_GENM_PV_SOLICITUD_PERMISO_XID_PV_TIPO_AMBITO").data("kendoComboBox").value('');
        $("#O_GENM_PV_SOLICITUD_PERMISO_XID_PV_PERMISO_AMBITO").data("kendoComboBox").value('')
        $("#O_GENM_PV_SOLICITUD_PERMISO_XID_PV_MOT_VUE_X_PER_AMB").data("kendoComboBox").value('');
        $("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_DATOS_OPERADOR_XID_PV_USUARIO_PREVALID").data("kendoComboBox").value('');
        $("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_DATOS_OPERADOR_NOMBRE_RAZON_SOCIAL").val('');
        $("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_DATOS_OPERADOR_XID_PAIS").data("kendoComboBox").value('');
        $("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_DATOS_OPERADOR_DOMICILIO").val('');
        $("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_DATOS_OPERADOR_TELEFONO").val('');
        $("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_DATOS_OPERADOR_EMAIL").val('');
        $("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_DATOS_SOLICITANTE_NOMBRE_RAZON_SOCIAL").val('');
        $("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_DATOS_SOLICITANTE_FBO").val('');
        $("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_DATOS_SOLICITANTE_CARGO").val('');
        $("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_DATOS_SOLICITANTE_TELEFONO").val('');
        $("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_DATOS_SOLICITANTE_EMAIL").val('');
        $("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_DATOS_FACTURACION_NOMBRE_RAZON_SOCIAL").val('');
        $("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_DATOS_FACTURACION_DOMICILIO").val('');
        $("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_DATOS_FACTURACION_TELEFONO").val('');
        $("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_DATOS_FACTURACION_EMAIL").val('');
        var grid = $("#gridInformacionVuelo").data("kendoGrid");
        var dataSource = grid.dataSource;
        dataSource.data([]);
        grid = $("#gridAeronave").data("kendoGrid");
        dataSource = grid.dataSource;
        dataSource.data([]);

        if (codigo !== "PVO") {
            grid = $("#gridTripulante").data("kendoGrid");
            dataSource = grid.dataSource;
            dataSource.data([]);
        }
    });

    function saveGeneral() {
        var oPvEmisionPermisoVuelo = {
            XID_PV_EMISION_PERMIS_VUELO: $("#XID_PV_EMISION_PERMIS_VUELO").val(),
            FLG_ACTUALIZACION: ($("input[name='FLG_ACTUALIZACION']:checked").val() === "1") ? true : false,
            TIPO_CODIGO: $("#TIPO_CODIGO").val(),
            NUMERACION: $("#NUMERACION").val(),
            XID_ANO: $("#XID_ANO").val(),
            CORRELATIVO: ($("input[name='FLG_ACTUALIZACION']:checked").val() === "1") ? $("#TIPO_CODIGO").val() + '-' + $("#NUMERACION").val() + '-' + $("#XID_ANO").text() : null, //revisar cn linea 785
            O_GENM_PV_SOLICITUD_PERMISO: {
                XID_PV_TIPO_AMBITO: $("#O_GENM_PV_SOLICITUD_PERMISO_XID_PV_TIPO_AMBITO").val(),
                XID_PV_PERMISO_AMBITO: $("#O_GENM_PV_SOLICITUD_PERMISO_XID_PV_PERMISO_AMBITO").val(),
                XID_PV_MOT_VUE_X_PER_AMB: $("#O_GENM_PV_SOLICITUD_PERMISO_XID_PV_MOT_VUE_X_PER_AMB").val(),
                O_GEND_PV_DATOS_OPERADOR: {
                    XID_PV_USUARIO_PREVALID: $("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_DATOS_OPERADOR_XID_PV_USUARIO_PREVALID").val(),
                    NOMBRE_RAZON_SOCIAL: $("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_DATOS_OPERADOR_NOMBRE_RAZON_SOCIAL").val(),
                    XID_PAIS: $("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_DATOS_OPERADOR_XID_PAIS").val(),
                    DOMICILIO: $("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_DATOS_OPERADOR_DOMICILIO").val(),
                    TELEFONO: $("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_DATOS_OPERADOR_TELEFONO").val(),
                    EMAIL: $("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_DATOS_OPERADOR_EMAIL").val()
                },
                O_GEND_PV_DATOS_SOLICITANTE: {
                    NOMBRE_RAZON_SOCIAL: $("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_DATOS_SOLICITANTE_NOMBRE_RAZON_SOCIAL").val(),
                    FBO: $("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_DATOS_SOLICITANTE_FBO").val(),
                    CARGO: $("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_DATOS_SOLICITANTE_CARGO").val(),
                    TELEFONO: $("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_DATOS_SOLICITANTE_TELEFONO").val(),
                    EMAIL: $("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_DATOS_SOLICITANTE_EMAIL").val()
                },
                O_GEND_PV_DATOS_FACTURACION: {
                    NOMBRE_RAZON_SOCIAL: $("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_DATOS_FACTURACION_NOMBRE_RAZON_SOCIAL").val(),
                    DOMICILIO: $("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_DATOS_FACTURACION_DOMICILIO").val(),
                    TELEFONO: $("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_DATOS_FACTURACION_TELEFONO").val(),
                    EMAIL: $("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_DATOS_FACTURACION_EMAIL").val()
                },
                L_GEND_PV_INFORMACION_VUELO: $("#gridInformacionVuelo").data("kendoGrid").dataSource.data(),
                L_GEND_PV_AERONAVE: $("#gridAeronave").data("kendoGrid").dataSource.data(),
                L_GEND_PV_TRIPULANTE: $("#gridTripulante").data("kendoGrid").dataSource.data()
            }
        };

        $.ajax({
            type: "POST",
            dataType: "json",
            url: "/PvEmisionPermisoAdmin/SaveEmisionPermiso",
            contentType: "application/json",
            data: JSON.stringify(oPvEmisionPermisoVuelo),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                console.log(data);
                if (!data.Rpta) {
                    desbloqObject();
                    errorAddModelo("divErrorFicha", "ulErrorFicha", data.Errors);
                    return;
                }
                else {
                    $(".contenedor").modal("hide");
                    bootbox.confirm({
                        message: data.message,
                        buttons: {
                            confirm: {
                                label: '<i class="fa fa-print"></i>&nbsp; Imprimir',
                                className: 'btn-primary'
                            },
                            cancel: {
                                label: 'Cerrar',
                                className: 'btn-default'
                            }
                        },
                        callback: function (result) {
                            if (!result) {
                                location.reload();
                            }
                            else {
                                console.log(data.XID_PV_SOLICITUD_PERMISO, data.XID_PV_EMISION_PERMIS_VUELO, data.XCONT_PERMISO_PVI);
                                PrintContanciaPDF(data.XID_PV_SOLICITUD_PERMISO, data.XID_PV_EMISION_PERMIS_VUELO, data.XCONT_PERMISO_PVI);
                            }
                        }
                    });
                }
                desbloqObject();
                //desbloqObject();

                //bootbox.alert({
                //    message: '<h4 class="text-center">' + data.Message + '</h4>',
                //    callback: function () {
                //        bloquoteObject();
                //        $(location).prop("href", "/PvEmisionPermisoAdmin/Index");
                //    }
                //});
            }
        });
    }

    //Botones de pie de pagina
    $("#SaveRegistro").click(function () {
        if (validaDatosPrincipal()) {
            saveGeneral();
        }
    });

    $("#btnBack").click(function () {
        url = "/PvEmisionPermisoAdmin/Index";
        window.location = url;
    });
});

function PrintContanciaPDF(XID_PV_SOLICITUD_PERMISO, XID_PV_EMISION_PERMIS_VUELO, XCONT_PERMISO_PVI) {
    var url = '/PvPermisoVuelo/DownloadEmisionPV?XID_PV_SOLICITUD_PERMISO=' + XID_PV_SOLICITUD_PERMISO + '&XID_PV_EMISION_PERMIS_VUELO=' + XID_PV_EMISION_PERMIS_VUELO + '&XCONT_PERMISO_PVI=' + XCONT_PERMISO_PVI;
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

}

function bloquearDesbloquearNumeroPermiso() {
    var Desbloquear = $("input[name='FLG_ACTUALIZACION']:checked").val() === "1";
    var campoNumeracion = $("#campoNumeracion");
    var seccionBusquedaPermiso = $("#seccionBusquedaPermiso")

    if (Desbloquear) {
        campoNumeracion.show();
        seccionBusquedaPermiso.show();
        $("#O_GENM_PV_SOLICITUD_PERMISO_XID_PV_TIPO_AMBITO").data("kendoComboBox").enable(false);
        $("#O_GENM_PV_SOLICITUD_PERMISO_XID_PV_PERMISO_AMBITO").data("kendoComboBox").enable(false);
        $("#O_GENM_PV_SOLICITUD_PERMISO_XID_PV_MOT_VUE_X_PER_AMB").data("kendoComboBox").enable(false);
    }
    else {
        campoNumeracion.hide();
        seccionBusquedaPermiso.hide();
        $("#O_GENM_PV_SOLICITUD_PERMISO_XID_PV_TIPO_AMBITO").data("kendoComboBox").enable();
        $("#O_GENM_PV_SOLICITUD_PERMISO_XID_PV_PERMISO_AMBITO").data("kendoComboBox").enable();
        $("#O_GENM_PV_SOLICITUD_PERMISO_XID_PV_MOT_VUE_X_PER_AMB").data("kendoComboBox").enable();
    }
}

function agregarInformacionVuelo() {
    var tipoCodigo = $("#TIPO_CODIGO").val();
    var grid = $("#gridInformacionVuelo").data("kendoGrid");
    if (grid) {
        var dataSource = grid.dataSource;
        var data = dataSource.data();
        var origen = $("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_INFORMACION_VUELO_ORIGEN").val().toUpperCase().trim();
        var destino = $("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_INFORMACION_VUELO_DESTINO").val().toUpperCase().trim();
        var rutaPlanificada = $("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_INFORMACION_VUELO_RUTA_PLANIFICADA").val().toUpperCase().trim();
        var fechaEntrada = $("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_INFORMACION_VUELO_FECHA_ENTRADA").val();
        var fechaSalida = $("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_INFORMACION_VUELO_FECHA_SALIDA").val();

        var errores = [];
        var fechaRegex = /^(0[1-9]|[12]\d|3[01])\/(0[1-9]|1[0-2])\/(19|20)\d\d$/;
        var dateEntrada, dateSalida

        if (!fechaEntrada || fechaEntrada == '')
            errores.push("<li>Debe ingresar una fecha de entrada.</li>");
        else {
            if (!fechaRegex.test(fechaEntrada))
                errores.push("<li>La fecha de entrada ingresada no es válida. Debe estar en formato DD/MM/YYYY.</li>");
            else {
                var partesFecha = fechaEntrada.split("/");
                var fechaConvertida = partesFecha[2] + "-" + partesFecha[1] + "-" + partesFecha[0]; // YYYY-MM-DD
                var fechaObj = new Date(fechaConvertida);
                dateEntrada = fechaObj;

                if (isNaN(fechaObj.getTime())) {
                    errores.push("<li>La fecha de entrada ingresada no es válida.</li>");
                }
            }
        }
        if (!fechaSalida || fechaSalida == '')
            errores.push("<li>Debe ingresar una fecha de salida.</li>");
        else {
            if (!fechaRegex.test(fechaSalida))
                errores.push("<li>La fecha de salida ingresada no es válida. Debe estar en formato DD/MM/YYYY.</li>");
            else {
                var partesFecha = fechaSalida.split("/");
                var fechaConvertida = partesFecha[2] + "-" + partesFecha[1] + "-" + partesFecha[0]; // YYYY-MM-DD
                var fechaObj = new Date(fechaConvertida);
                dateSalida = fechaObj;

                if (isNaN(fechaObj.getTime())) {
                    errores.push("<li>La fecha de salida ingresada no es válida.</li>");
                }
            }
        }
        if ((!fechaEntrada || fechaEntrada != '') && (!fechaSalida || fechaSalida != '')) {
            if (dateEntrada > dateSalida)
                errores.push("<li>La fecha de entrada debe ser antes de la fecha de salida.</li>");
            if (dateSalida < dateEntrada)
                errores.push("<li>La fecha de salida debe ser despues de la fecha de entrada.</li>");
        }
        if (tipoCodigo && tipoCodigo === 'PVO') {
            if (!origen || origen == '')
                errores.push("<li>Debe ingresar al menos un origen.</li>");

            if (!destino || destino == '')
                errores.push("<li>Debe ingresar al menos un destino.</li>");
        }
        else {
            if (!rutaPlanificada || rutaPlanificada == '')
                errores.push("<li>Debe ingresar una ruta.</li>");
        }
        if (errores.length > 0) {
            var mensajeError = "<strong>Se detectaron los siguientes errores:<ul>" + errores.join("") + "</ul></strong>";
            return divErrInformacionVuelo(mensajeError, "text-danger");
        }
        if (tipoCodigo && tipoCodigo === 'PVO') {
            for (var i = 0; i < data.length; i++) {
                var dataOrigen = (data[i].ORIGEN || "").toUpperCase().trim();
                var dataDestino = (data[i].DESTINO || "").toUpperCase().trim();

                if (dataOrigen == origen && dataDestino == destino) {
                    bootbox.alert('<h4 class="text-center">Ya existe esta ruta en la tabla</h4>');
                    return;
                }
            }

            dataSource.insert(data.length, {
                ORIGEN: origen,
                DESTINO: destino,
                RUTA_PLANIFICADA: '',
                FECHA_ENTRADA: fechaEntrada,
                FECHA_SALIDA: fechaSalida
            });
        }
        else {
            for (var i = 0; i < data.length; i++) {
                var dataRutaPlanificada = (data[i].RUTA_PLANIFICADA || "").toUpperCase().trim();
                if (dataRutaPlanificada == rutaPlanificada) {
                    bootbox.alert('<h4 class="text-center">Ya existe esta ruta en la tabla</h4>');
                    return;
                }
            }

            dataSource.insert(data.length, {
                ORIGEN: '',
                DESTINO: '',
                RUTA_PLANIFICADA: rutaPlanificada.toUpperCase(),
                FECHA_ENTRADA: fechaEntrada,
                FECHA_SALIDA: fechaSalida
            });
        }

        divErrInformacionVuelo("");
        limpiarInfoVuelo();
    }
}

function modificarInformacionVuelo() {
    var valorSeleccionado = $("#TIPO_CODIGO").val();
    var seccionOrigenDestino = $("#seccionOrigenDestino");
    var seccionRutaPlanificada = $("#seccionRutaPlanificada");

    $("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_INFORMACION_VUELO_ORIGEN").val('');
    $("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_INFORMACION_VUELO_DESTINO").val('');
    $("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_INFORMACION_VUELO_RUTA_PLANIFICADA").val('');
    $("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_INFORMACION_VUELO_FECHA_ENTRADA").val('');
    $("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_INFORMACION_VUELO_FECHA_SALIDA").val('');


    var grid = $("#gridInformacionVuelo").data("kendoGrid");
    if (grid) {
        var dataSource = grid.dataSource;
        dataSource.data([]);
    }

    if (valorSeleccionado === "PVO") {
        seccionOrigenDestino.show();
        seccionRutaPlanificada.hide();

        $("#gridInformacionVuelo").data("kendoGrid").hideColumn("RUTA_PLANIFICADA");
        $("#gridInformacionVuelo").data("kendoGrid").showColumn("ORIGEN");
        $("#gridInformacionVuelo").data("kendoGrid").showColumn("DESTINO");

    } else {
        seccionOrigenDestino.hide();
        seccionRutaPlanificada.show();

        $("#gridInformacionVuelo").data("kendoGrid").showColumn("RUTA_PLANIFICADA");
        $("#gridInformacionVuelo").data("kendoGrid").hideColumn("ORIGEN");
        $("#gridInformacionVuelo").data("kendoGrid").hideColumn("DESTINO");
    }
}

function habilitarTripulacion() {
    var valorSeleccionado = $("#TIPO_CODIGO").val();
    var seccionTripulacion = $("#seccionTripulacion");

    if (valorSeleccionado === "PVO")
        seccionTripulacion.hide();
    else
        seccionTripulacion.show();
}

/*FUNCIONALIDADES DE INFORMACION VUELO*/
function limpiarInfoVuelo() {
    $("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_INFORMACION_VUELO_ORIGEN").val("");
    $("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_INFORMACION_VUELO_DESTINO").val("");
    $("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_INFORMACION_VUELO_RUTA_PLANIFICADA").val("");
    $("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_INFORMACION_VUELO_FECHA_ENTRADA").val("");
    $("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_INFORMACION_VUELO_FECHA_SALIDA").val("");
}

function deleteInformacionVueloRutaPlanificada(rutaPlanificada) {
    console.log('ruta pkanificada');
    var grid = $("#gridInformacionVuelo").data("kendoGrid");
    if (grid) {
        var dataSource = grid.dataSource;
        var data = dataSource.data();

        for (var i = 0; i < data.length; i++) {
            if (data[i].RUTA_PLANIFICADA == rutaPlanificada) dataSource.remove(data[i]);
        }
    }
}

function deleteInformacionVueloOrigenDestino(origen, destino) {
    console.log('origen destino');
    var grid = $("#gridInformacionVuelo").data("kendoGrid");
    if (grid) {
        var dataSource = grid.dataSource;
        var data = dataSource.data();

        for (var i = 0; i < data.length; i++) {
            if (data[i].ORIGEN == origen && data[i].DESTINO == destino) dataSource.remove(data[i]);
        }
    }
}

function divErrInformacionVuelo(err, color) {
    if (err == "") {
        $("#divErrInformacionVuelo").html(err);
        $("#divErrInformacionVuelo").hide();
        return;
    }

    $("#divErrInformacionVuelo").removeClass("text-danger text-success");
    $("#divErrInformacionVuelo").html(err);
    $("#divErrInformacionVuelo").show();
    $("#divErrInformacionVuelo").addClass(color);
}

/*FUNCIONALIDADES DE SECCION AERONAVE*/
function limpiarAeronave() {
    $("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_AERONAVE_MATRICULA").val("");
    $("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_AERONAVE_XID_FABRICANTE_PA").data("kendoComboBox").value("");
    $("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_AERONAVE_XID_MODELO_TIPO_AERONAVE_PA").data("kendoComboBox").value("");
    $("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_AERONAVE_PESO_BASICO_VACIO").val("");
    $("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_AERONAVE_CALLSIGN").val("");
    $("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_AERONAVE_NUMERO_VUELO").val("");
    $("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_AERONAVE_FECHA_VENCIMIENTO").data("kendoDatePicker").value("");
}

function habilitarCamposAeronave() {
    $("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_AERONAVE_MATRICULA").prop("disabled", false);
    $("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_AERONAVE_XID_FABRICANTE_PA").data("kendoComboBox").enable();
    $("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_AERONAVE_XID_MODELO_TIPO_AERONAVE_PA").data("kendoComboBox").enable();
    $("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_AERONAVE_PESO_BASICO_VACIO").prop("disabled", false);
    $("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_AERONAVE_CALLSIGN").prop("disabled", false);
    $("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_AERONAVE_NUMERO_VUELO").prop("disabled", false);
    $("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_AERONAVE_FECHA_VENCIMIENTO").data("kendoDatePicker").enable();
}

function deshabilitarCamposAeronave() {
    $("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_AERONAVE_MATRICULA").prop("disabled", true);
    $("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_AERONAVE_XID_FABRICANTE_PA").data("kendoComboBox").enable(false);
    $("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_AERONAVE_XID_MODELO_TIPO_AERONAVE_PA").data("kendoComboBox").enable(false);
    $("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_AERONAVE_PESO_BASICO_VACIO").prop("disabled", true);
    $("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_AERONAVE_CALLSIGN").prop("disabled", true);
    $("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_AERONAVE_NUMERO_VUELO").prop("disabled", true);
    $("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_AERONAVE_FECHA_VENCIMIENTO").data("kendoDatePicker").enable(false);
}

function habilitarEditarAeronave() {
    $("#btnEditMatricula").show();
    $("#btnSelMatricula").hide();
    limpiarAeronave();
}

function divErrMatricula(err, color) {
    if (err == "") {
        $("#divErrMatricula").html(err);
        $("#divErrMatricula").hide();
        return;
    }

    $("#divErrMatricula").removeClass("text-danger text-success");
    $("#divErrMatricula").html(err);
    $("#divErrMatricula").show();
    $("#divErrMatricula").addClass(color);
}

function deleteMatricula(matricula) {
    var grid = $("#gridAeronave").data("kendoGrid");
    if (grid) {
        var dataSource = grid.dataSource;
        var data = dataSource.data();

        for (var i = 0; i < data.length; i++) {
            if (data[i].MATRICULA == matricula) dataSource.remove(data[i]);
        }
    }
}

/*FUNCIONALIDADES DE SECCION TRIPULANTE*/
function bloquearDesbloquearCamposTripulante() {
    limpiarTripulante();
    $("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_TRIPULANTE_XID_PAIS_EMISION").data("kendoComboBox").enable();
    $("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_TRIPULANTE_XID_TIPO_LICENCIA").data("kendoComboBox").enable();
    $("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_TRIPULANTE_NUMERO_LICENCIA").prop("disabled", false);
    $("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_TRIPULANTE_NOMBRE").prop("disabled", true);
    $("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_TRIPULANTE_APELLIDO_PATERNO").prop("disabled", true);
    $("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_TRIPULANTE_APELLIDO_MATERNO").prop("disabled", true);
    $("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_TRIPULANTE_FECHA_VENCIMIENTO").data("kendoDatePicker").enable(false);
    $("#btnSelTripulanteLicencia").prop("disabled", false);
    $("#btnSelTripulanteNombre").prop("disabled", true);
}

function habilitarCamposTripulante() {
    $("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_TRIPULANTE_XID_PAIS_EMISION").data("kendoComboBox").enable(false);
    $("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_TRIPULANTE_XID_TIPO_LICENCIA").data("kendoComboBox").enable(false);
    $("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_TRIPULANTE_NUMERO_LICENCIA").prop("disabled", true);
    $("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_TRIPULANTE_NOMBRE").prop("disabled", false);
    $("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_TRIPULANTE_APELLIDO_PATERNO").prop("disabled", false);
    $("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_TRIPULANTE_APELLIDO_MATERNO").prop("disabled", false);
    $("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_TRIPULANTE_FECHA_VENCIMIENTO").data("kendoDatePicker").enable();
}

function deshabilitarCamposTripulante() {
    $("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_TRIPULANTE_XID_PAIS_EMISION").data("kendoComboBox").enable(false);
    $("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_TRIPULANTE_XID_TIPO_LICENCIA").data("kendoComboBox").enable(false);
    $("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_TRIPULANTE_NUMERO_LICENCIA").prop("disabled", true);
    $("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_TRIPULANTE_NOMBRE").prop("disabled", true);
    $("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_TRIPULANTE_APELLIDO_PATERNO").prop("disabled", true);
    $("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_TRIPULANTE_APELLIDO_MATERNO").prop("disabled", true);
    $("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_TRIPULANTE_FECHA_VENCIMIENTO").data("kendoDatePicker").enable(false);
}

function limpiarTripulante() {
    $("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_TRIPULANTE_XID_PAIS_EMISION").data("kendoComboBox").value("");
    $("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_TRIPULANTE_XID_TIPO_LICENCIA").data("kendoComboBox").value("");
    $("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_TRIPULANTE_NUMERO_LICENCIA").val("");
    $("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_TRIPULANTE_NOMBRE").val("");
    $("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_TRIPULANTE_APELLIDO_PATERNO").val("");
    $("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_TRIPULANTE_APELLIDO_MATERNO").val("");
    $("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_TRIPULANTE_FECHA_VENCIMIENTO").data("kendoDatePicker").value("");
}

function habilitarEditarTripulante() {
    $("#btnEditTripulanteLicencia").show();
    $("#btnSelTripulanteLicencia").hide();
    limpiarTripulante();
}

function divErrTripulante(err, color) {
    if (err == "") {
        $("#divErrTripulante").html(err);
        $("#divErrTripulante").hide();
        return;
    }

    $("#divErrTripulante").removeClass("text-danger text-success");
    $("#divErrTripulante").html(err);
    $("#divErrTripulante").show();
    $("#divErrTripulante").addClass(color);
}

function deleteTripulante(xidPaisEmision, xidTipoLicencia, numeroLicencia) {
    var grid = $("#gridTripulante").data("kendoGrid");
    if (grid) {
        var dataSource = grid.dataSource;
        var data = dataSource.data();

        for (var i = 0; i < data.length; i++) {
            if (data[i].XID_PAIS_EMISION == xidPaisEmision && data[i].XID_TIPO_LICENCIA == xidTipoLicencia && data[i].NUMERO_LICENCIA == numeroLicencia) dataSource.remove(data[i]);
        }
    }
}

//FUNCIONALIDES DE BUSQUEDA DE PERMISO
function divErrPermiso(err, color) {
    if (err == "") {
        $("#divErrPermiso").html(err);
        $("#divErrPermiso").hide();
        return;
    }

    $("#divErrPermiso").removeClass("text-danger text-success");
    $("#divErrPermiso").html(err);
    $("#divErrPermiso").show();
    $("#divErrPermiso").addClass(color);
}

function divErrFichaExamen(err) {
    var errors = "";
    console.log(err);
    $("#frmFicha").find(".form-group").removeClass("has-error");
    $("#frmFicha").find(".form-group").find(".help-block").remove();
    $("#frmFicha").find(".mobile").find(".help-block").remove();

    $("#divErrorFicha").hide();
    $("#ulErrorFicha").empty("");


    $.each(err, function (key, value) {
        $.each(value, function (key, value) {
            console.log('key: ' + key);
            console.log('value: ' + value);
            for (var i = 0; i < value.length; i++) {
                if (key == "*") {
                    $("#ulErrorFicha").append("<li>" + value + "</li>");
                } else {
                    $("#" + key).parents(".form-group").addClass("has-error");
                    if ($("#" + key).closest(".col-md-7").length > 0) {
                        $("#" + key).after('<span class="help-block">' + value[i].ErrorMessage + '</span>');
                    }
                    else {
                        $("#" + key).parents(".form-group").append('<span class="help-block">' + value[i].ErrorMessage + '</span>');
                        $(".mobile." + key).append('<span class="help-block text-danger">' + value[i].ErrorMessage + '</span>');
                    }
                }
            }
            $("#divErrorFicha").show();
        });
    });
}

function countChar(ctrl, max) {
    var len = ctrl.value.length;
    if (len >= max) {
        ctrl.value = ctrl.value.substring(0, max);
        $(ctrl).parent().find(".char-num").text(0)
    } else {
        $(ctrl).parent().find(".char-num").text(max - len);
    }
}

function validaDatosPrincipal() {
    $(".valError").removeClass("valError");
    divErrInformacionVuelo('');
    divErrMatricula('');
    divErrTripulante('');
    var objData = [];
    var flg = true;
    var tipoCodigo = $("#TIPO_CODIGO").val();
    var gridTripulantes = $("#gridTripulante").data("kendoGrid");
    var gridAeronave = $("#gridAeronave").data("kendoGrid");
    var gridInformacionVuelo = $("#gridInformacionVuelo").data("kendoGrid");

    //validar los 3 nuevos campos, que no sean vacios
    if ($("#O_GENM_PV_SOLICITUD_PERMISO_XID_PV_TIPO_AMBITO").val() == null || $("#O_GENM_PV_SOLICITUD_PERMISO_XID_PV_TIPO_AMBITO").val() == "") {
        $('[aria-owns="O_GENM_PV_SOLICITUD_PERMISO_XID_PV_TIPO_AMBITO_listbox"]').parents("span").addClass("valError");
        flg = false;
        objData.push({ "O_GENM_PV_SOLICITUD_PERMISO_XID_PV_TIPO_AMBITO": [{ ErrorMessage: "El campo tipo de ámbito es obligatorio." }] })
    }
    if ($("#O_GENM_PV_SOLICITUD_PERMISO_XID_PV_PERMISO_AMBITO").val() == null || $("#O_GENM_PV_SOLICITUD_PERMISO_XID_PV_PERMISO_AMBITO").val() == "") {
        $('[aria-owns="O_GENM_PV_SOLICITUD_PERMISO_XID_PV_PERMISO_AMBITO_listbox"]').parents("span").addClass("valError");
        flg = false;
        objData.push({ "O_GENM_PV_SOLICITUD_PERMISO_XID_PV_PERMISO_AMBITO": [{ ErrorMessage: "El campo tipo de permiso es obligatorio." }] })
    }
    if ($("#O_GENM_PV_SOLICITUD_PERMISO_XID_PV_MOT_VUE_X_PER_AMB").val() == null || $("#O_GENM_PV_SOLICITUD_PERMISO_XID_PV_MOT_VUE_X_PER_AMB").val() == "") {
        $('[aria-owns="O_GENM_PV_SOLICITUD_PERMISO_XID_PV_MOT_VUE_X_PER_AMB_listbox"]').parents("span").addClass("valError");
        flg = false;
        objData.push({ "O_GENM_PV_SOLICITUD_PERMISO_XID_PV_MOT_VUE_X_PER_AMB": [{ ErrorMessage: "El campo motivo de vuelo es obligatorio." }] })
    }
    if ($("#TIPO_CODIGO").val() == null || $("#TIPO_CODIGO").val() == "") {
        $('[aria-owns="TIPO_CODIGO_listbox"]').parents("span").addClass("valError");
        flg = false;
        objData.push({ "TIPO_CODIGO": [{ ErrorMessage: "El campo código del permiso es obligatorio." }] })
    }
    if ($("input[name='FLG_ACTUALIZACION']:checked").val() === "1") {
        if ($("#NUMERACION").val() == "") {
            flg = false;
            objData.push({ "NUMERACION": [{ ErrorMessage: "El campo númeración es obligatorio." }] })
        }
        else {
            if (!esNumero($("#NUMERACION").val())) {
                flg = false;
                objData.push({ "NUMERACION": [{ ErrorMessage: "Solo se permiten números." }] });
            }
        }
    }
    if ($("#XID_ANO").val() == null || $("#XID_ANO").val() == "") {
        $('[aria-owns="XID_ANO_listbox"]').parents("span").addClass("valError");
        flg = false;
        objData.push({ "XID_ANO": [{ ErrorMessage: "El año ingresado no es valido." }] })
    }
    if ($("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_DATOS_OPERADOR_XID_PV_USUARIO_PREVALID").val() == null || $("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_DATOS_OPERADOR_XID_PV_USUARIO_PREVALID").val() == "") {
        $('[aria-owns="O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_DATOS_OPERADOR_XID_PV_USUARIO_PREVALID_listbox"]').parents("span").addClass("valError");
        flg = false;
        objData.push({ "O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_DATOS_OPERADOR_XID_PV_USUARIO_PREVALID": [{ ErrorMessage: "El usuario SIIDGAC ingresado no es valido." }] })
    }

    if ($("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_DATOS_OPERADOR_USUARIO_SIIDGAC").val() == "") {
        flg = false;
        objData.push({ "O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_DATOS_OPERADOR_USUARIO_SIIDGAC": [{ ErrorMessage: "El campo usuario SII-DGAC es obligatorio." }] });
    }
    else {
        if (!esFormatoMatricula($("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_DATOS_OPERADOR_USUARIO_SIIDGAC").val())) {
            flg = false;
            objData.push({ "O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_DATOS_OPERADOR_USUARIO_SIIDGAC": [{ ErrorMessage: "El campo usuario SII-DGAC solo puede contener letras, números y guiones, pero el guión no puede estar al inicio ni al final." }] });
        }
    }
    if ($("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_DATOS_OPERADOR_NOMBRE_RAZON_SOCIAL").val() == "") {
        flg = false;
        objData.push({ "O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_DATOS_OPERADOR_NOMBRE_RAZON_SOCIAL": [{ ErrorMessage: "El campo nombre o razón social es obligatorio." }] })
    }
    if ($("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_DATOS_OPERADOR_XID_PAIS").val() == null || $("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_DATOS_OPERADOR_XID_PAIS").val() == "") {
        $('[aria-owns="O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_DATOS_OPERADOR_XID_PAIS_listbox"]').parents("span").addClass("valError");
        flg = false;
        objData.push({ "O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_DATOS_OPERADOR_XID_PAIS": [{ ErrorMessage: "El país ingresado no es valido." }] })
    }
    if ($("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_DATOS_OPERADOR_DOMICILIO").val() == "") {
        flg = false;
        objData.push({ "O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_DATOS_OPERADOR_DOMICILIO": [{ ErrorMessage: "El campo domicilio es obligatorio." }] })
    }
    if ($("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_DATOS_OPERADOR_TELEFONO").val() == "") {
        flg = false;
        objData.push({ "O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_DATOS_OPERADOR_TELEFONO": [{ ErrorMessage: "El campo teléfono es obligatorio." }] })
    }
    else {
        if (!esNumero($("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_DATOS_OPERADOR_TELEFONO").val())) {
            flg = false;
            objData.push({ "O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_DATOS_OPERADOR_TELEFONO": [{ ErrorMessage: "Se ha ingresado un teléfono no válido." }] });
        }
    }
    if ($("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_DATOS_OPERADOR_EMAIL").val() == "") {
        flg = false;
        objData.push({ "O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_DATOS_OPERADOR_EMAIL": [{ ErrorMessage: "El campo email es obligatorio." }] })
    }
    else {
        if (!esFormatoCorreo($("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_DATOS_OPERADOR_EMAIL").val())) {
            flg = false;
            objData.push({ "O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_DATOS_OPERADOR_EMAIL": [{ ErrorMessage: "Se ha ingresado un correo no válido." }] });
        }
    }
    if ($("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_DATOS_SOLICITANTE_NOMBRE_RAZON_SOCIAL").val() == "") {
        flg = false;
        objData.push({ "O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_DATOS_SOLICITANTE_NOMBRE_RAZON_SOCIAL": [{ ErrorMessage: "El campo nombre o razón social es obligatorio." }] })
    }
    if ($("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_DATOS_SOLICITANTE_CARGO").val() == "") {
        flg = false;
        objData.push({ "O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_DATOS_SOLICITANTE_CARGO": [{ ErrorMessage: "El campo Cargo es obligatorio." }] })
    }
    if ($("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_DATOS_SOLICITANTE_TELEFONO").val() == "") {
        flg = false;
        objData.push({ "O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_DATOS_SOLICITANTE_TELEFONO": [{ ErrorMessage: "El campo teléfono es obligatorio." }] })
    }
    else {
        if (!esNumero($("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_DATOS_SOLICITANTE_TELEFONO").val())) {
            flg = false;
            objData.push({ "O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_DATOS_SOLICITANTE_TELEFONO": [{ ErrorMessage: "Se ha ingresado un teléfono no válido." }] });
        }
    }
    if ($("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_DATOS_SOLICITANTE_EMAIL").val() == "") {
        flg = false;
        objData.push({ "O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_DATOS_SOLICITANTE_EMAIL": [{ ErrorMessage: "El campo email es obligatorio." }] })
    }
    else {
        if (!esFormatoCorreo($("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_DATOS_SOLICITANTE_EMAIL").val())) {
            flg = false;
            objData.push({ "O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_DATOS_SOLICITANTE_EMAIL": [{ ErrorMessage: "Se ha ingresado un correo no válido." }] });
        }
    }
    if ($("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_DATOS_FACTURACION_NOMBRE_RAZON_SOCIAL").val() == "") {
        flg = false;
        objData.push({ "O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_DATOS_FACTURACION_NOMBRE_RAZON_SOCIAL": [{ ErrorMessage: "El campo nombre o razón social es obligatorio." }] })
    }
    if ($("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_DATOS_FACTURACION_DOMICILIO").val() == "") {
        flg = false;
        objData.push({ "O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_DATOS_FACTURACION_DOMICILIO": [{ ErrorMessage: "El campo domicilio es obligatorio." }] })
    }
    if ($("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_DATOS_FACTURACION_TELEFONO").val() == "") {
        flg = false;
        objData.push({ "O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_DATOS_FACTURACION_TELEFONO": [{ ErrorMessage: "El campo teléfono es obligatorio." }] })
    }
    else {
        if (!esNumero($("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_DATOS_FACTURACION_TELEFONO").val())) {
            flg = false;
            objData.push({ "O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_DATOS_FACTURACION_TELEFONO": [{ ErrorMessage: "Se ha ingresado un teléfono no válido." }] });
        }
    }
    if ($("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_DATOS_FACTURACION_EMAIL").val() == "") {
        flg = false;
        objData.push({ "O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_DATOS_FACTURACION_EMAIL": [{ ErrorMessage: "El campo email es obligatorio." }] })
    }
    else {
        if (!esFormatoCorreo($("#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_DATOS_FACTURACION_EMAIL").val())) {
            flg = false;
            objData.push({ "O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_DATOS_FACTURACION_EMAIL": [{ ErrorMessage: "Se ha ingresado un correo no válido." }] });
        }
    }
    if (!gridInformacionVuelo || gridInformacionVuelo.dataSource.total() === 0) {
        flg = false;
        divErrInformacionVuelo("Debe agregar al menos una información de vuelo.", "text-danger");
    }
    if (!gridAeronave || gridAeronave.dataSource.total() === 0) {
        flg = false;
        divErrMatricula("Debe agregar al menos una aeronave.", "text-danger");
    }
    if (tipoCodigo != 'PVO') {
        if (!gridTripulantes || gridTripulantes.dataSource.total() === 0) {
            flg = false;
            divErrTripulante("Debe agregar al menos un tripulante.", "text-danger");
        }
    }
    if (flg) {
        $("#divErrorFicha").hide();
    } else {
        divErrFichaExamen(objData);
    }
    return flg;
};

function deshabilitarElementos() {
    $(`#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_DATOS_OPERADOR_XID_PV_USUARIO_PREVALID, #O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_DATOS_OPERADOR_NOMBRE_RAZON_SOCIAL, 
    #O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_DATOS_OPERADOR_XID_PAIS, #O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_DATOS_OPERADOR_DOMICILIO, 
    #O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_DATOS_OPERADOR_TELEFONO, #O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_DATOS_OPERADOR_EMAIL, 
    #O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_DATOS_SOLICITANTE_NOMBRE_RAZON_SOCIAL, #O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_DATOS_SOLICITANTE_FBO,
    #O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_DATOS_SOLICITANTE_CARGO, #EDAD, #O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_DATOS_SOLICITANTE_TELEFONO,
    #O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_DATOS_SOLICITANTE_EMAIL, #O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_DATOS_FACTURACION_NOMBRE_RAZON_SOCIAL, 
    #O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_DATOS_FACTURACION_DOMICILIO, #O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_DATOS_FACTURACION_TELEFONO, 
    #O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_DATOS_FACTURACION_EMAIL, #O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_INFORMACION_VUELO_FECHA_ENTRADA, 
    #O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_INFORMACION_VUELO_FECHA_SALIDA, #O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_INFORMACION_VUELO_RUTA_PLANIFICADA,
    #O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_AERONAVE_TIPO_AERONAVE, #O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_AERONAVE_MATRICULA, 
    #O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_AERONAVE_CALLSIGN, #O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_AERONAVE_NUMERO_VUELO, 
    #TIPO_CODIGO, #NUMERACION, #XID_ANO`).prop("disabled", true);
}

function limpiarError() {
    $("#frmFicha").find(".form-group").removeClass("has-error");
    $("#frmFicha").find(".form-group").find(".help-block").remove();
    $("#frmFicha").find(".mobile").find(".help-block").remove();

    $("#divErrorFicha").hide();
    $("#ulErrorFicha").empty("");
}

function deshabilitarElementos() {
    $(`#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_DATOS_OPERADOR_XID_PV_USUARIO_PREVALID, #O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_DATOS_OPERADOR_NOMBRE_RAZON_SOCIAL, 
    #O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_DATOS_OPERADOR_XID_PAIS, #O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_DATOS_OPERADOR_DOMICILIO, 
    #O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_DATOS_OPERADOR_TELEFONO, #O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_DATOS_OPERADOR_EMAIL, 
    #O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_DATOS_SOLICITANTE_NOMBRE_RAZON_SOCIAL, #O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_DATOS_SOLICITANTE_FBO,
    #O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_DATOS_SOLICITANTE_CARGO, #EDAD, #O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_DATOS_SOLICITANTE_TELEFONO,
    #O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_DATOS_SOLICITANTE_EMAIL, #O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_DATOS_FACTURACION_NOMBRE_RAZON_SOCIAL, 
    #O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_DATOS_FACTURACION_DOMICILIO, #O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_DATOS_FACTURACION_TELEFONO, 
    #O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_DATOS_FACTURACION_EMAIL, #O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_INFORMACION_VUELO_FECHA_ENTRADA, 
    #O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_INFORMACION_VUELO_FECHA_SALIDA, #O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_INFORMACION_VUELO_RUTA_PLANIFICADA,
    #O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_AERONAVE_TIPO_AERONAVE, #O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_AERONAVE_MATRICULA, 
    #O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_AERONAVE_CALLSIGN, #O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_AERONAVE_NUMERO_VUELO, 
    #TIPO_CODIGO, #NUMERACION, #XID_ANO`).prop("disabled", true);
}

function esNumero(cadena) {
    return /^\d+$/.test(cadena);
}

function esFormatoMatricula(cadena) {
    return /^(?!-)(?!.*--)[a-zA-Z0-9-]+(?<!-)$/.test(cadena);
}

function esFormatoCorreo(cadena) {
    return /^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$/.test(cadena);
}
