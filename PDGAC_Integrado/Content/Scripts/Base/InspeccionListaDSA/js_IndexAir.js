$(document).ready(function () {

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
    //Guardar
    $("#btnGuardarLista").click(function () {
        SaveListaVerificacion();
    });



    loadPersonalAeronautico();
    loadRepresentante();

    $("#FECHA_INSPECCION").css("width", "100%").kendoDatePicker({
        min: new Date(aaaa, parseInt(mm) - 1, 1),
        max: new Date(aaaa, mm, 0),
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


    $("#ID_AERONAVE_PA").kendoComboBox({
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
            $("#btnAddRepresentante").toggleDisable();
        }
    });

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

    $("#btnRegistrarInspeccion").click(function () {
        saveEvaluacion();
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
    $("#XID_AERONAVE_PA").val('');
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
                if (!data.dato.FLAG_RESULT) {

                    errorAddMessage("divErrorDatosTripulante", "ulListaErrorDatosTripulante", data.dato.MESSAGE);
                    $("#btnAddPersonal").toggleDisable();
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
                    $("#btnAddPersonal").toggleEnable();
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
        $("#divErrorDatosTripulante").html('<strong>No se puede grabar</strong><ul id="ulListaErrorDatosTripulante"></ul>');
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
                    DESC_TIPO_FUNCION: { type: "string" }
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
    if (ValidaPersonal()) {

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
            $("#btnAddPersonal").toggleDisable();
        }
    }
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
                    $("#btnAddRepresentante").toggleDisable();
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
                    XID_CARGO: { type: "string" },
                    NOMBRES_RESP: { type: "string" },
                    APELLIDO_PATERNO_RESP: { type: "string" },
                    APELLIDO_MATERNO_RESP: { type: "string" },
                    DESC_TIPO_DOCUMENTO: { type: "string" },
                    NUMERO_DOCUMENTO: { type: "string" },
                    DESC_CARGO: { type: "string" }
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
            }, {
                field: "XID_CARGO",
                title: "XID_CARGO",
                hidden: true
            }, {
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
    $("#XID_CARGO").data("kendoComboBox").value("");

}

function AddRepresentante() {
    if (ValidaRepresentante()) {

        var gridRepresentante = $("#gridRepresentante").data("kendoGrid").dataSource.data();
        var flg = true;


        $.each(gridRepresentante, function (index, item) {
            if ($.trim(item.NUMERO_DOCUMENTO) == $.trim($("#NUMERO_DOCUMENTO").val())) {
                bootbox.alert("El representante ya esta agregado");
                flg = false;
                return false;
            }
        })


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
                            XID_CARGO: $.trim($("#XID_CARGO").data("kendoComboBox").value()),
                            DESC_CARGO: $.trim($("#XID_CARGO").data("kendoComboBox").text()),
                            NUMERO_DOCUMENTO: $.trim($("#NUMERO_DOCUMENTO").val()),
                            NUMERO_TELEFONO: $("#NUMERO_TELEFONO").val(),
                            CORREO: $("#CORREO").val()
                        });
            LimpiarRepresentante();
            $("#XID_TIPO_DOCUMENTO").data("kendoComboBox").value("");
            $("#NUMERO_DOCUMENTO").val("");
            $("#btnAddRepresentante").toggleDisable();
        }
    }
}

function ValidaRepresentante() {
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

    if ($("#XID_CARGO").data("kendoComboBox").value() == null || $("#XID_CARGO").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="XID_CARGO_listbox"]').parents("span").addClass("valError");
        objData.push({ "XID_CARGO": [{ ErrorMessage: "Debe seleccionar un cargo" }] })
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

function SaveListaVerificacion() {
    //if (ValidasaveDatosPersonal()) {
    //console.log($("#ID_AERODROMO_FIN").data("kendoComboBox").value());
    //console.log($("#ID_AERODROMO_FIN").val());

    //Datos Inspeccion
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
        ID_INSPECTOR_REGISTRA: $("#ID_INSPECTOR_REGISTRA").val()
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
        XFECHA_CERTIFICADO: $("#XFECHA_CERTIFICADO").val()
    }
    console.log(T_GENM_INSPECCION_AERONAVE);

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
                XFECHA_APTO_MEDICO: item.XFECHA_APTO_MEDICO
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
                XID_CARGO: item.XID_CARGO,
                DESC_CARGO: item.DESC_CARGO,
                NUMERO_DOCUMENTO: item.NUMERO_DOCUMENTO,
                NUMERO_TELEFONO: item.NUMERO_TELEFONO,
                CORREO: item.CORREO
            }
            l_Representante.push(objRepresentante);
        });

    }

    console.log(l_Representante);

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

    $("#tblContenido tr.recorrerfila").each(function (index, element) {

        var ident = $(this).attr("identificador");

        var dataContenido = {
            ID_RESULTADO_LISTA_DSA: $(element).find("#cmbListaResutado_" + ident + "  option:selected").val(),
            XID_INSPECCION_LISTA_DSA: $("#XID_INSPECCION_LISTA_DSA").val(),
            XID_CONTENIDO_LISTA_DSA: $(element).find("#XID_CONTENIDO_LISTA_DSA_" + ident).val(),
            XID_ITEM_INSP_LISTA_DSA: $(element).find("#XID_ITEM_INSP_LISTA_DSA_" + ident).val(),
            OBSERVACION: $(element).find("#OBSERVACION_" + ident).val()
        }

        l_Contenido.push(dataContenido);
    });

    console.log(l_Contenido);

    
    $.ajax({
        datatype: 'json',
        contentType: "application/json",
        url: '/InspeccionListaDSA/SaveListaVerificacion',
        type: 'POST',
        data: JSON.stringify({
            o_T_GENM_INSPECCION_LISTA_DSA: T_GENM_INSPECCION_LISTA_DSA,
            o_T_GENM_INSPECCION_AERONAVE: T_GENM_INSPECCION_AERONAVE,
            list_Personal_Aeronautico: l_Personal_Aeronautico,
            list_Representante: l_Representante,
            list_Contenido: l_Contenido,
            list_Modelo: l_ModeloAeronave
        }),
        beforeSend: function () {
            bloquoteObject();
        },
        success: function (data) {
            console.log(data);
            //$(location).attr("href", data.url);
            desbloqObject();
        }
    }).fail(function (jqxhr, textStatus, error) {
        var err = textStatus + ', ' + error;
        console.log("Request Failed: " + err);
        desbloqObject();
    });
    

    //}
}