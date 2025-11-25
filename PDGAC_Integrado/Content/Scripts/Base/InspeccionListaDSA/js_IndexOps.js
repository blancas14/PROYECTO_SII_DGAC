$(document).ready(function () {

    $("#btnOffDiscrepancia").hide();
    $("#btnOnDiscrepancia").show();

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
            case 'discrepancia':
                /*if (validSuceso()) {
                    saveSuceso();
                }*/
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
                break;
            case 'oficio':
                $("#tab3").removeClass('disabled').addClass('active');
                $("#tab4").removeClass('active').addClass('disabled');
                $("#rpt3").addClass('active');
                $("#rpt4").removeClass('active');
                break;
        }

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
    //Guardar
    $("#btnGuardarLista").click(function () {
        SaveListaVerificacion();
    });



    loadPersonalAeronautico();
    loadRepresentante();

    //DISCREPANCIA
    loadDiscrepancia();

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

    /*discrepancias*/

    $("#FECHA_VENCIMIENTO").kendoDatePicker();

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


    
    $("#btnRegistrarInspeccion").bind("click", function () {
        saveEvaluacion();
    });

    $("#btnAddDiscrepancia").bind("click", function () {
        saveDiscrepancia();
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
                        console.log(obj);
                        
                        $("#XDISCREPANCIA").val(obj.XDISCREPANCIA);

                        $("#FECHA_VENCIMIENTO").data("kendoDatePicker").value(obj.FECHA_VENCIMIENTO);
                        $("#XDISCREP_CRI_COORDI_DS").data("kendoComboBox").value(obj.XDISCREP_CRI_COORDI_DS);
                        $("#XTIPO_SUSTENTO").data("kendoComboBox").value(obj.XTIPO_SUSTENTO);

                        $("#OBSERVACION_DISC").val(obj.OBSERVACION_DISC);
                        $("#DOCUMENTO_SUSTENTO").val(obj.DOCUMENTO_SUSTENTO);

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
            },{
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
                template: "<input type='checkbox' class='checkbox' />"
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
                title: "<div align=center>ACCIONES</div>",
                //template: "#if (XVALIDA_DISCREPANCIA == 0 && XVALIDA_ESTADO == 0) {# <a class='btn btn-primary btn-xs k-grid-EliminarDiscrepancia' data-toggle='tooltip' data-placement='bottom' title='Eliminar Personal'><span class='glyphicon glyphicon-trash'></span></a> #} # ",
                template: " <div align=center> " +
                            "#if (XVALIDA_DISCREPANCIA == 0 && XVALIDA_ESTADO == 0) {# <a class='btn btn-primary btn-xs k-grid-EliminarDiscrepancia' data-toggle='tooltip' data-placement='bottom' title='Eliminar Discrepancia'><span class='glyphicon glyphicon-trash'></span></a> #} # " +
                            "</div>",
                width: 50
            }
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
            "XVALIDA_VENCIMIENTO": dataItem.XVALIDA_VENCIMIENTO
        };
        console.log(checkedIds);
    } else {
        //-remove selection
        delete checkedIds[dataItem.id];
        row.removeClass("k-state-selected");
        console.log(checkedIds);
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

function SaveListaVerificacionXXXX() {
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
            ID_INSPECTOR_REGISTRA: $("#ID_INSPECTOR_REGISTRA").val(),
            XID_INSPECCION: $("#XID_INSPECCION").val()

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
        if (gridRepresentante != null ) {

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
        if (lModeloAeronave != null)
        {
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

//Function valida datos generales
function validGeneral() {    
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    var flag_lugar = $("#FLG_LUGAR").val();
    var tipo_lugar = $("#ID_TIPO_LUGAR").data("kendoComboBox").value();

    //console.log(flag_lugar);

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
    else
    {
        if (flag_lugar == "True")
        {            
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
            else if (tipo_lugar == 941)
            {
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
            else if (tipo_lugar == 901)
            {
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
            else if (tipo_lugar == 902)
            {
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
        else
        {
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

    if ($("#TEMPERATURA_DESPEGUE").val().trim() == "") {
        flg = false;
        objData.push({ "TEMPERATURA_DESPEGUE": [{ ErrorMessage: "Debe ingresar la descripción" }] })
    }
    if ($("#ID_UNIDAD_DESPEGUE").val().trim() == "") {
        flg = false;
        objData.push({ "ID_UNIDAD_DESPEGUE": [{ ErrorMessage: "Debe ingresar la ID_UNIDAD_DESPEGUE" }] })
    }
    
    if (flg) {
        $("#divErrorDatosInspeccion").hide();
    }
    else {
        $("#divErrorDatosInspeccion").html('<strong>No se puede grabar</strong><ul id="ulListaErrorDatosInspeccion"></ul>');
        errorAddJS("divErrorDatosInspeccion", "ulListaErrorDatosInspeccion", objData)
    }

    $("#tblContenido tr.recorrerfila").each(function (index, element) {
        var ident = $(this).attr("identificador");

        var Item = $(element).find("td").eq(1).html();
        console.log(Item);
        console.log(ident);
        
        if ($(element).find("#cmbListaResutado_" + ident).val() == "0" || $(element).find("#cmbListaResutado_" + ident).val() == "") {
            flg = false;
            //$("#cmbListaResutado_" + ident).parents("span").addClass("valError");
            //$('[aria-owns="cmbListaResutado_' + ident + '_listbox"]').parents("span").addClass("valError");
            //objData.push({ "cmbListaResutado_": [{ ErrorMessage: "En el Item " + Item + ": Debe seleccionar el Estado" }] })
            objData.push({ "cmbListaResutado_": [{ ErrorMessage: "Debe seleccionar una opción" }] })
            $("#cmbListaResutado_" + ident).focus();
        }
        
    });


    return flg;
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
        XID_INSPECCION: $("#XID_INSPECCION").val()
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

            if (!data.rpta) {
                //errorAddModelo("divErrorTabAeronave", "ulListaErrorTabAeronave", data.errores);
            } else {
                datoflag = true;
                $("#XID_INSPECCION_LISTA_DSA").val(data.Id_Inspeccion_Lista);
                $("#XID_INSPECCION").val(data.Id_Inspeccion);
                //datosTablas();

                $("#tab1").removeClass('active').addClass('disabled');
                $("#tab2").removeClass('disabled').addClass('active');
                $("#rpt1").removeClass('active');
                $("#rpt2").addClass('active');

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
            ORDEN: $("#ORDEN").val()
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
                
                $('#gridDiscrepancia').data('kendoGrid').dataSource.read();
                $("#gridDiscrepancia").data("kendoGrid").refresh();
                LimpiarDiscrepancia();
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
}