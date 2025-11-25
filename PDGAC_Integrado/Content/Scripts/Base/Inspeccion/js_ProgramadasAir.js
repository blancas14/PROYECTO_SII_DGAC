$(document).ready(function () {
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
    cargo = $("#X_CARGO").val();

    var tipoinspeccion = $("#CT_GENM_ACTIVIDAD_DS_XID_TIPO_INSPECCION").val().trim();
    var coordinaciontecnica = $("#XCOORDINACIONTECNICA").val().trim();

    if (inspecion == "") {
        $("#FECHA_INSPECCION").val('');
        $("#btnGenerarOficio").hide();

        $("#btnEliminarInspeccion").hide();

    } else {
        if (cargo == 1) {
            $("#btnEliminarInspeccion").show();
        }
        ComboboxTipoLugar();
        //$("#btnGenerarOficio").show();
        if ($('input[name=FLG_SATISFACTORIA]:checked').val() == "true") {
            $("#SeccionDiscrepancias").hide();
            $("#divobservacion").show()
        } else {
            $("#divobservacion").hide()
            $("#SeccionDiscrepancias").show();
            ConsultaDiscrepancia();
        }

        if (coordinaciontecnica == 49 || coordinaciontecnica == 51) {
            if (tipoinspeccion == 61 || tipoinspeccion == 96 || tipoinspeccion == 95 || tipoinspeccion == 94 || tipoinspeccion == 441 || tipoinspeccion == 522) {
                $("#btnGenerarOficio").hide();
                $("#btnReiterativo").hide();
            } else {
                $("#btnGenerarOficio").show();
            }
        } else {
            $("#btnGenerarOficio").show();
        }

    }



    if ($("#XVALIDADISCREP").val() == 0) {
        $("#btnLevantar").hide();
        $("#btnExtension").hide();
        $("#btnVerDocumentos").hide();
    }
    else {
        $("#btnLevantar").show();
        $("#btnExtension").show();
        $("#btnVerDocumentos").show();
    }
    /*
    if ($("#XVALIDADOCDISCREP").val() == 0) {
        $("#btnVerDocumentos").hide();
    }
    else {
        $("#btnVerDocumentos").show();
    }
    */


    $("#CT_MAE_TIPO_LUEGAR_DS_XTIPO_LUGAR_DS").find("option[value='opcion_1']").remove();



    gridDiscrepancias('');

    //$("#modalDiscrepancia").modal('hide');

    var tipo_inspeccion = $("#CT_GENM_ACTIVIDAD_DS_ID_TIPO_INSPECCION").val();
    //Ubigeo Nacional
    if (tipo_inspeccion == 61 || tipoinspeccion == 96 || tipoinspeccion == 95 || tipoinspeccion == 441 || tipoinspeccion == 522) {
        $("#DivDepartamento").show();
        $("#DivProvincia").show();
        $("#DivDistrito").show();
        $("#btnEliminarInspeccion").hide();
    }
    else if (tipo_inspeccion == 97 || tipo_inspeccion == 102 ||
    tipo_inspeccion == 107 || tipo_inspeccion == 114 || tipo_inspeccion == 116 || tipo_inspeccion == 99) {
        $("#DivDepartamento").show();
        $("#DivProvincia").show();
        $("#DivDistrito").show();

    }
    else if (tipo_inspeccion == 94) {
        $("#DivPais").show();
        $("#DivCiudad").show();
        $("#btnEliminarInspeccion").hide();
        $("#btnEliminarInspeccion").hide();
    }
        //Ubigeo Internacional
    else if (tipo_inspeccion == 101) {
        $("#DivPais").show();
        $("#DivCiudad").show();
    }
        //Matricula, Helipuerto o Aerodromo
    else if (tipo_inspeccion == 83 || tipo_inspeccion == 98) {
        $("#DivMatricula").show();
        $("#DivTipoLugar").show();
        //var op = $("#XCB_ID_UBIGEO").val();
        //$("#CT_MAE_TIPO_LUEGAR_DS_XTIPO_LUGAR_DS").find("option[value='" + op + "']").remove();
    } else if (tipo_inspeccion == 108 || tipo_inspeccion == 113) {
        $("#DivMatricula").show();
        $("#DivTipoLugar").show();
        var op = $("#XCB_ID_HELIPUERTO").val();
        $("#CT_MAE_TIPO_LUEGAR_DS_XTIPO_LUGAR_DS").find("option[value='" + op + "']").remove();
    } else if (tipo_inspeccion == 112) {
        $("#DivMatricula").hide();
        $("#DivTipoLugar").show();
        var op = $("#XCB_ID_AERODROMO").val();
        $("#CT_MAE_TIPO_LUEGAR_DS_XTIPO_LUGAR_DS").find("option[value='" + op + "']").remove();
    } else if (tipo_inspeccion == 115) {
        $("#DivMatricula").show();
        $("#DivTipoLugar").show();

    } else if (tipo_inspeccion == 142) {
        $("#DivMatricula").show();
        $("#DivTipoLugar").show();
        //var op = $("#XCB_ID_UBIGEO").val();
        //$("#CT_MAE_TIPO_LUEGAR_DS_XTIPO_LUGAR_DS").find("option[value='" + op + "']").remove();
    }



    //$("#CT_GENM_ACTIVIDAD_DS_FECHA_INICIO").kendoDatePicker();
    //$("#CT_GENM_ACTIVIDAD_DS_FECHA_FIN").kendoDatePicker();
    //$("#FECHA_INSPECCION").kendoDatePicker();

    var aaaa = $("#CT_GENM_ACTIVIDAD_DS_DESC_ANO").val();
    var mm = $("#CT_GENM_ACTIVIDAD_DS_ID_MES").val();

    $("#CT_GENM_ACTIVIDAD_DS_FECHA_INICIO").css("width", "100%").kendoDatePicker({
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


            $("#CT_GENM_ACTIVIDAD_DS_FECHA_FIN").data("kendoDatePicker").value(value);
            $("#FECHA_INSPECCION").data("kendoDatePicker").value(value);
        }
    });

    $("#CT_GENM_ACTIVIDAD_DS_FECHA_FIN").css("width", "100%").kendoDatePicker({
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

            $("#FECHA_INSPECCION").data("kendoDatePicker").value(value);
        }
    });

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

    $("#modalDiscrepancia").modal('hide');

    $("#btnAddDiscrepancia").click(function () {
        //saveInspeccion(false)
        //Abrir modal de la discrepancia sin registrar la inspeccion
        if (validaInspeccion()) {
            modalAjaxRequestGet2("/Discrepancia/Discrepancia", "", "", 'cord_tec=' + "aeronavegavilidad");
        }
    });

    $("#btnModifyDiscrepancia").click(function () {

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

            var url = $(this).attr('data-url');

            modalAjaxRequestGet2(url, "", "", 'Discrepancia=' + itemDataDiscrepancia.XDISCREPANCIA);
        }
    });

    $("#btnGenerarOficio").click(function () {

        var url = $(this).attr('data-url');
        var seccionModal = ".seccionModal2";
        var seccionContenedor = ".contenedor2";

        console.log(url + '?XINPECCION=' + $("#XINSPECCION").val());

        $.ajax({
            url: url + '?XINPECCION=' + $("#XINSPECCION").val(),
            beforeSend: function () {
                bloquoteModal();
            },
            success: function (data) {
                desbloqModal();
                $(seccionModal).html(data);
                $(seccionContenedor).modal('show');
            },
            error: function (xhr, ajaxOptions, thrownError) {
                console.log(xhr.status);
                console.log(xhr.responseText);
                console.log(thrownError);
            }
        });
    });

    $("#btnReiterativo").click(function () {

        var url = $(this).attr('data-url');
        var seccionModal = ".seccionModal2";
        var seccionContenedor = ".contenedor2";

        console.log(url + '?XINPECCION=' + $("#XINSPECCION").val());

        $.ajax({
            url: url + '?XINPECCION=' + $("#XINSPECCION").val(),
            beforeSend: function () {
                bloquoteModal();
            },
            success: function (data) {
                desbloqModal();
                $(seccionModal).html(data);
                $(seccionContenedor).modal('show');
            },
            error: function (xhr, ajaxOptions, thrownError) {
                console.log(xhr.status);
                console.log(xhr.responseText);
                console.log(thrownError);
            }
        });
    });

    $("#btnVerOficios").click(function () {
        var url = $(this).attr('data-url');
        modalAjaxRequestGet2(url, "", "", "");
    });


    $("#btnLevantar").click(function () {

        var txtLenvantamiento = $("#XLEVATAMIENTO").val();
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
        //console.log(flag);


        if (!selectedRows.length > 0) {
            bootbox.alert("Seleccione al menos una discrepancia!!!");
        }
        else {

            if (flag == 0) {
                var ListDiscrepancia = [];

                $.each(checkedIds, function (index, item) {

                    var itemDataDiscrepancia = {
                        XDISCREPANCIA: item.XDISCREPANCIA

                    }
                    ListDiscrepancia.push(itemDataDiscrepancia);
                });
                //console.log(ListDiscrepancia);

                var url = $(this).attr('data-url');

                var seccionModal = ".seccionModal2";
                var seccionContenedor = ".contenedor2";
                var divModal = "";
                var divContenedor = "";

                seccionModal = ($.trim(divModal).length > 0) ? "#" + divModal : seccionModal;
                seccionContenedor = ($.trim(divContenedor).length > 0) ? "#" + divContenedor : seccionContenedor;

                $.ajax({
                    datatype: 'json',
                    contentType: "application/json",
                    url: url,
                    type: 'POST',
                    data: JSON.stringify({ objDiscrepancia: ListDiscrepancia, Opcion: txtLenvantamiento }),
                    beforeSend: function () {
                        bloquoteModal();
                    },
                    success: function (data) {
                        desbloqModal();
                        $(seccionModal).html(data);
                        $(seccionContenedor).modal('show');
                    },
                    error: function (xhr, ajaxOptions, thrownError) {
                        console.log(xhr.status);
                        console.log(xhr.responseText);
                        console.log(thrownError);
                    }
                });

            }
            else {
                bootbox.alert("Seleccione solo lo discrepancias que no esten levantadas!!!");
            }

        }

    });

    $("#btnExtension").click(function () {
        var txtExtension = $("#XEXTENSION").val();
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
            // console.log(LEVANTADO);
            // console.log(item.XVALIDA_LEVANTAMIENTO);
        });
        //console.log(flag);



        $.each(checkedIds, function (index, item) {

            if (VENCIMIENTO == item.XVALIDA_VENCIMIENTO) {
                flagFecha = 1;
            }
            //console.log(VENCIMIENTO);
            //console.log(item.XVALIDA_VENCIMIENTO);
        });
        //console.log(flagFecha);


        if (!selectedRows.length > 0) {
            bootbox.alert("Seleccione al menos una discrepancia!!!");
        }
        else {
            if (flag == 0) {
                //console.log('A');
                if (flagFecha == 0) {
                    //console.log('A1');
                    var ListDiscrepancia = [];
                    $.each(checkedIds, function (index, item) {
                        var itemDataDiscrepancia = {
                            XDISCREPANCIA: item.XDISCREPANCIA
                        }
                        ListDiscrepancia.push(itemDataDiscrepancia);
                    });
                    //console.log(ListDiscrepancia);

                    var url = $(this).attr('data-url');

                    var seccionModal = ".seccionModal2";
                    var seccionContenedor = ".contenedor2";
                    var divModal = "";
                    var divContenedor = "";

                    seccionModal = ($.trim(divModal).length > 0) ? "#" + divModal : seccionModal;
                    seccionContenedor = ($.trim(divContenedor).length > 0) ? "#" + divContenedor : seccionContenedor;

                    $.ajax({
                        datatype: 'json',
                        contentType: "application/json",
                        url: url,
                        type: 'POST',
                        data: JSON.stringify({ objDiscrepancia: ListDiscrepancia, Opcion: txtExtension }),
                        beforeSend: function () {
                            bloquoteModal();
                        },
                        success: function (data) {
                            desbloqModal();
                            $(seccionModal).html(data);
                            $(seccionContenedor).modal('show');
                        },
                        error: function (xhr, ajaxOptions, thrownError) {
                            console.log(xhr.status);
                            console.log(xhr.responseText);
                            console.log(thrownError);
                        }
                    });
                }
                else {
                    //console.log('A2');
                    bootbox.alert("Seleccione solo las discrepancias que están vencidas!!!");
                }
            }
            else {
                //console.log('B');
                bootbox.alert("Seleccione solo las discrepancias que no esten levantadas!!!");
            }
        }
    });

    $("#btnVerDocumentos").click(function () {

        var url = $(this).attr('data-url');
        modalAjaxRequestGet2(url, "", "", "");

    });

    $("#btnValidaInspeccion").bind("click", function () {
        ValidarInspSatisfactoria();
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
        //placeholder: "[SELECCIONE]",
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
        },
    });


    $("#XMATRICULA").kendoComboBox({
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

    $("#CT_GENM_ACTIVIDAD_DS_XINSPECTOR_IPM_IPO").kendoComboBox({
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

    $("#CT_GENM_PAIS_XPAIS").kendoComboBox({
        //placeholder: "[SELECCIONE]",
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
        //placeholder: "[SELECCIONE]",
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
        //placeholder: "[SELECCIONE]",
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
        //placeholder: "[SELECCIONE]",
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
        //placeholder: "[SELECCIONE]",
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

    $("#XID_INSPECTOR_OTRO").kendoMultiSelect({
        dataTextField: "XNOMBRECOMPLETO",
        dataValueField: "ID_INSPECTOR",
        filter: "contains"
    });

    $("#ID_INSPECTOR_OTRO").css({ "width": "100%" }).kendoComboBox({
        dataTextField: "XNOMBRECOMPLETO",
        dataValueField: "ID_INSPECTOR",
        filter: "contains",
    });


    $("#CT_GENM_ACTIVIDAD_DS_ID_PERSONA_JURIDICA").kendoComboBox({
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
                            XID_HELIPUERTO: $("#XID_HELIPUERTO_JUR").val(),
                            XID_HABILITACION: $("#CT_GENM_ACTIVIDAD_DS_XID_HABILITACIONES").val()
                        }),
                        beforeSend: function () {
                            bloquoteObject();
                        },
                        success: function (data) {
                            //console.log(data.T_GENM_GIRO);
                            if (!data.rpta) {
                                errorAddModelo("divErrorInspeccion", "ulListaErrorInspeccion", data.errores);
                            } else {

                                var lGiro = [];
                                var multiselectGiro = $("#CT_GENM_ACTIVIDAD_DS_XID_GIRO").data("kendoComboBox");
                                multiselectGiro.setDataSource(lGiro);
                                multiselectGiro.value([]);

                                
                                var lTipoInspeccion = [];
                                var multiselectTipoInsp = $("#CT_GENM_ACTIVIDAD_DS_XID_TIPO_INSPECCION").data("kendoComboBox");
                                multiselectTipoInsp.setDataSource(lTipoInspeccion);
                                multiselectTipoInsp.value([]);

                                var T_GENM_GIRO = data.T_GENM_GIRO;
                                //console.log(T_GENM_GIRO);
                                var lGiro = [];
                                var oGiro = {
                                    value: "",
                                    text: ""
                                }
                                lGiro.push(oGiro);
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

                            }
                            desbloqObject();
                        }
                    }).fail(function (jqxhr, textStatus, error) {
                        var err = textStatus + ', ' + error;
                        desbloqObject();
                    });

                    


                } else {
                    $("#CT_GENM_ACTIVIDAD_DS_XID_GIRO").data("kendoComboBox").value('');
                    $("#XMATRICULA").data("kendoComboBox").value('');

                }

                
            }
        },
    });

    

    $("#CT_GENM_ACTIVIDAD_DS_XID_GIRO").kendoComboBox({
        //placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            // selectedIndex of -1 indicates custom value
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            } else {

                if (
                        ($.trim($("#CT_GENM_ACTIVIDAD_DS_XID_GIRO").data("kendoComboBox").value()) != "" && $("#CT_GENM_ACTIVIDAD_DS_XID_GIRO").data("kendoComboBox").value() != null) &&
                        ($.trim($("#CT_GENM_ACTIVIDAD_DS_ID_TIPO_ACTIVIDAD_DS").data("kendoComboBox").value()) != "" && $("#CT_GENM_ACTIVIDAD_DS_ID_TIPO_ACTIVIDAD_DS").data("kendoComboBox").value() != null)
                    )
                {

                    $.ajax({
                        datatype: 'json',
                        url: '/Inspeccion/ComboInspPlanVigiProgramAirOpeInsp',
                        type: 'POST',
                        contentType: "application/json",
                        data: JSON.stringify({
                            XID_PERSONA_JURIDICA: $.trim($("#CT_GENM_ACTIVIDAD_DS_ID_PERSONA_JURIDICA").data("kendoComboBox").value()),
                            XID_GIRO: $.trim($("#CT_GENM_ACTIVIDAD_DS_XID_GIRO").data("kendoComboBox").value()),
                            XID_PLAN_VIGILANCIA_DS: $("#CT_GENM_ACTIVIDAD_DS_XID_PLAN_VIGILANCIA_DS").val(),
                            XID_ANO: $("#CT_GENM_ACTIVIDAD_DS_XID_ANO").val(),
                            ID_MES: $("#CT_GENM_ACTIVIDAD_DS_ID_MES").val(),
                            ID_TIPO_ACTIVIDAD: $("#CT_GENM_ACTIVIDAD_DS_ID_TIPO_ACTIVIDAD_DS").data("kendoComboBox").value()

                        }),
                        beforeSend: function () {
                            bloquoteObject();
                        },
                        success: function (data) {
                            console.log(data.l_MAE_TIPO_INSPECCION);
                            console.log(data.l_GENM_INSPECTOR);
                            if (!data.rpta) {
                                errorAddModelo("divErrorInspeccion", "ulListaErrorInspeccion", data.errores);
                            } else {
                                var l_MAE_TIPO_INSPECCION = data.l_MAE_TIPO_INSPECCION;
                                var l_GENM_INSPECTOR = data.l_GENM_INSPECTOR;

                                var cant = l_MAE_TIPO_INSPECCION.length;

                                var lTipoInspeccion = [];
                                var multiselectTipoInsp = $("#CT_GENM_ACTIVIDAD_DS_XID_TIPO_INSPECCION").data("kendoComboBox");
                                multiselectTipoInsp.setDataSource(lTipoInspeccion);
                                multiselectTipoInsp.value([]);

                                if (cant > 0) {
                                    lTipoInspeccion.push({
                                        value: "",
                                        text: ""
                                    });
                                    $.each(l_MAE_TIPO_INSPECCION, function (index, value) {
                                        var Objeto = {
                                            value: value.ID_TIPO_INSPECCION,
                                            text: value.DESCRIPCION
                                        }
                                        lTipoInspeccion.push(Objeto);
                                    });

                                    multiselect = $("#CT_GENM_ACTIVIDAD_DS_XID_TIPO_INSPECCION").data("kendoComboBox");
                                    multiselect.setDataSource(lTipoInspeccion);
                                    multiselect.value([]);

                                }

                                

                                var cant_inspector = l_GENM_INSPECTOR.length;

                                var lInspector = [];
                                var multiselectInspector = $("#CT_GENM_ACTIVIDAD_DS_XINSPECTOR_IPM_IPO").data("kendoComboBox");
                                multiselectInspector.setDataSource(lInspector);
                                multiselectInspector.value([]);

                                if (cant_inspector > 0) {
                                    console.log('111');
                                    $.each(l_GENM_INSPECTOR, function (index, value) {
                                        var ObjetoInspector = {
                                            value: value.XIDINSPECTOR,
                                            text: value.XNOMBRECOMPLETO
                                        }
                                        lInspector.push(ObjetoInspector);
                                    });

                                    multiselect = $("#CT_GENM_ACTIVIDAD_DS_XINSPECTOR_IPM_IPO").data("kendoComboBox");
                                    multiselect.setDataSource(lInspector);
                                    multiselect.value([]);

                                }
                                


                            }
                            desbloqObject();
                        }
                    }).fail(function (jqxhr, textStatus, error) {
                        var err = textStatus + ', ' + error;
                        desbloqObject();
                    });


                } else {
                    
                    var lTipoInspeccion = [];
                    var multiselectTipoInsp = $("#CT_GENM_ACTIVIDAD_DS_XID_TIPO_INSPECCION").data("kendoComboBox");
                    multiselectTipoInsp.setDataSource(lTipoInspeccion);
                    multiselectTipoInsp.value([]);
                    
                }


            }
        },
    });

    

    $("#CT_GENM_ACTIVIDAD_DS_ID_TIPO_ACTIVIDAD_DS").kendoComboBox({
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            // selectedIndex of -1 indicates custom value
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            } else {
                
                if (
                    ($.trim($("#CT_GENM_ACTIVIDAD_DS_ID_PERSONA_JURIDICA").data("kendoComboBox").value()) != "" && $("#CT_GENM_ACTIVIDAD_DS_ID_PERSONA_JURIDICA").data("kendoComboBox").value() != null) &&
                    ($.trim($("#CT_GENM_ACTIVIDAD_DS_XID_GIRO").data("kendoComboBox").value()) != "" && $("#CT_GENM_ACTIVIDAD_DS_XID_GIRO").data("kendoComboBox").value() != null) &&
                    ($.trim($("#CT_GENM_ACTIVIDAD_DS_ID_TIPO_ACTIVIDAD_DS").data("kendoComboBox").value()) != "" && $("#CT_GENM_ACTIVIDAD_DS_ID_TIPO_ACTIVIDAD_DS").data("kendoComboBox").value() != null)                    
                ) {
                    $.ajax({
                        datatype: 'json',
                        url: '/Inspeccion/ComboInspPlanVigiProgramAirOpeInsp',
                        type: 'POST',
                        contentType: "application/json",
                        data: JSON.stringify({
                            XID_PERSONA_JURIDICA: $.trim($("#CT_GENM_ACTIVIDAD_DS_ID_PERSONA_JURIDICA").data("kendoComboBox").value()),
                            XID_GIRO: $.trim($("#CT_GENM_ACTIVIDAD_DS_XID_GIRO").data("kendoComboBox").value()),
                            XID_PLAN_VIGILANCIA_DS: $("#CT_GENM_ACTIVIDAD_DS_XID_PLAN_VIGILANCIA_DS").val(),
                            XID_ANO: $("#CT_GENM_ACTIVIDAD_DS_XID_ANO").val(),
                            ID_MES: $("#CT_GENM_ACTIVIDAD_DS_ID_MES").val(),                            
                            ID_TIPO_ACTIVIDAD: $("#CT_GENM_ACTIVIDAD_DS_ID_TIPO_ACTIVIDAD_DS").data("kendoComboBox").value()

                        }),
                        beforeSend: function () {
                            bloquoteObject();
                        },
                        success: function (data) {
                            console.log(data.l_MAE_TIPO_INSPECCION);
                            if (!data.rpta) {
                                errorAddModelo("divErrorInspeccion", "ulListaErrorInspeccion", data.errores);
                            } else {
                                var l_MAE_TIPO_INSPECCION = data.l_MAE_TIPO_INSPECCION;
                                var l_GENM_INSPECTOR = data.l_GENM_INSPECTOR;

                                var cant = l_MAE_TIPO_INSPECCION.length;

                                var lTipoInspeccion = [];
                                var multiselectTipoInsp = $("#CT_GENM_ACTIVIDAD_DS_XID_TIPO_INSPECCION").data("kendoComboBox");
                                multiselectTipoInsp.setDataSource(lTipoInspeccion);
                                multiselectTipoInsp.value([]);

                                if (cant > 0) {
                                    lTipoInspeccion.push({
                                        value: "",
                                        text: ""
                                    });
                                    $.each(l_MAE_TIPO_INSPECCION, function (index, value) {
                                        var Objeto = {
                                            value: value.ID_TIPO_INSPECCION,
                                            text: value.DESCRIPCION
                                        }
                                        lTipoInspeccion.push(Objeto);
                                    });

                                    multiselect = $("#CT_GENM_ACTIVIDAD_DS_XID_TIPO_INSPECCION").data("kendoComboBox");
                                    multiselect.setDataSource(lTipoInspeccion);
                                    multiselect.value([]);

                                }

                                var cant_inspector = l_GENM_INSPECTOR.length;

                                var lInspector = [];
                                var multiselectInspector = $("#CT_GENM_ACTIVIDAD_DS_XINSPECTOR_IPM_IPO").data("kendoComboBox");
                                multiselectInspector.setDataSource(lInspector);
                                multiselectInspector.value([]);

                                if (cant_inspector > 0) {
                                    console.log('111');
                                    $.each(l_GENM_INSPECTOR, function (index, value) {
                                        var ObjetoInspector = {
                                            value: value.XIDINSPECTOR,
                                            text: value.XNOMBRECOMPLETO
                                        }
                                        lInspector.push(ObjetoInspector);
                                    });

                                    multiselect = $("#CT_GENM_ACTIVIDAD_DS_XINSPECTOR_IPM_IPO").data("kendoComboBox");
                                    multiselect.setDataSource(lInspector);
                                    multiselect.value([]);

                                }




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

                }
                else {
                    var lTipoInspeccion = [];
                    var multiselectTipoInsp = $("#CT_GENM_ACTIVIDAD_DS_XID_TIPO_INSPECCION").data("kendoComboBox");
                    multiselectTipoInsp.setDataSource(lTipoInspeccion);
                    multiselectTipoInsp.value([]);
                }
            }
        }
    });

    var tipoactividad_ds = $("#CT_GENM_ACTIVIDAD_DS_ID_TIPO_ACTIVIDAD_DS").data("kendoComboBox");
    tipoactividad_ds.trigger("change");

    $("#CT_GENM_ACTIVIDAD_DS_XID_TIPO_INSPECCION").kendoComboBox({
        //placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            // selectedIndex of -1 indicates custom value
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            } else {
                if ($.trim($("#CT_GENM_ACTIVIDAD_DS_XID_TIPO_INSPECCION").data("kendoComboBox").value()) != "" && $("#CT_GENM_ACTIVIDAD_DS_XID_TIPO_INSPECCION").data("kendoComboBox").value() != null)
                {
                    changeTipoInspeccion($.trim($("#CT_GENM_ACTIVIDAD_DS_XID_TIPO_INSPECCION").data("kendoComboBox").value()));
                    //function valida inspección base
                    if ($("#CT_GENM_ACTIVIDAD_DS_XID_TIPO_INSPECCION").val() == 61 || $("#CT_GENM_ACTIVIDAD_DS_XID_TIPO_INSPECCION").val() == 96 || $("#CT_GENM_ACTIVIDAD_DS_XID_TIPO_INSPECCION").val() == 95 || $("#CT_GENM_ACTIVIDAD_DS_XID_TIPO_INSPECCION").val() == 94 || $("#CT_GENM_ACTIVIDAD_DS_XID_TIPO_INSPECCION").val() == 441 || $("#CT_GENM_ACTIVIDAD_DS_XID_TIPO_INSPECCION").val() == 522) {
                        var url = "/PlanVigilanciaDetalleMes/ComboInspeccionBase?ID_TIPO_INSPECCION=" + String((this.value() == "" || this.value() == null) ? "0" : this.value());
                        $.getJSON(url, function (data) {
                            $("#FLG_RESULT_INSPECCION_BASE").val(data.flg_result);
                            if (data.flg_result) {
                                var options = [{
                                    ID_INSPECTOR: 0,
                                    XNOMBRECOMPLETO: ""
                                }];
                                $.each(data.T_GENM_INSPECTORES, function (i, item) {
                                    options.push({
                                        ID_INSPECTOR: item.ID_INSPECTOR,
                                        XNOMBRECOMPLETO: item.XNOMBRECOMPLETO
                                    });
                                });
                                var selectOtro = $("#ID_INSPECTOR_OTRO").data("kendoComboBox");
                                selectOtro.setDataSource(options);
                                selectOtro.value([]);

                                $("#LABEL_INSPECTOR_OTRO").html("Otros Inspectores");
                                $("#DIV_INSPECTOR_OTRO").show();
                                $("#divInspectorOtros").show();
                            }
                            else {
                                $("#DIV_INSPECTOR_OTRO").hide();
                                $("#divInspectorOtros").hide();
                            }

                        });
                    } else {

                        var inspectores = [{
                            ID_INSPECTOR: 0,
                            XNOMBRECOMPLETO: ""
                        }];
                        multiselect = $("#ID_INSPECTOR_OTRO").data("kendoComboBox");
                        multiselect.setDataSource(inspectores);
                        multiselect.value([]);

                        inspectores = [];
                        multiselect = $("#XID_INSPECTOR_OTRO").data("kendoMultiSelect");
                        multiselect.setDataSource(inspectores);
                        multiselect.value([]);

                        $("#FLG_RESULT_INSPECCION_BASE").val("FALSE");
                        $("#DIV_INSPECTOR_OTRO").hide();
                        $("#divInspectorOtros").hide();
                    }





                }
            }
        },
    });

    $("#ID_INSPECTOR_OTRO").css({ "width": "100%" }).kendoComboBox({
        dataTextField: "XNOMBRECOMPLETO",
        dataValueField: "ID_INSPECTOR",
        filter: "contains",
        change: function (e) {
            var cmb = this;
            // selectedIndex of -1 indicates custom value
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            } else {
                if ($.trim($("#ID_INSPECTOR_OTRO").data("kendoComboBox").value()) != "" && $("#ID_INSPECTOR_OTRO").data("kendoComboBox").value() != null) {

                    var url = "/PlanVigilanciaDetalleMes/ComboInspeccionBase?ID_TIPO_INSPECCION=" + $("#CT_GENM_ACTIVIDAD_DS_XID_TIPO_INSPECCION").val() + /*"&INSPECTOR=" + $("#ID_INSPECTORES").val() +*/ "&INSPECTORPRINCIPAL=" + String((this.value() == "" || this.value() == null) ? "0" : this.value());
                    $.getJSON(url, function (data) {
                        $("#FLG_RESULT_INSPECCION_BASE").val(data.flg_result);
                        if (data.flg_result) {
                            //console.log(data.T_GENM_INSPECTORES);

                            var inspectores = [];
                            $.each(data.T_GENM_INSPECTORES, function (i, item) {
                                inspectores.push({
                                    ID_INSPECTOR: item.ID_INSPECTOR,
                                    XNOMBRECOMPLETO: item.XNOMBRECOMPLETO
                                });
                            });


                            var multiselect = $("#XID_INSPECTOR_OTRO").data("kendoMultiSelect");
                            multiselect.setDataSource(inspectores);
                            multiselect.value([]);

                            $("#LABEL_INSPECTOR_OTRO").html(data.labelCombo);
                        }


                    });
                }
            }
        }
    });

    $("#CT_GENM_CIUDAD_XCIUDAD").kendoComboBox({
        //placeholder: "[SELECCIONE]",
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
        //placeholder: "[SELECCIONE]",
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
        //placeholder: "[SELECCIONE]",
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
        //placeholder: "[SELECCIONE]",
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
        //placeholder: "[SELECCIONE]",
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

    ConsultaDiscrepancia();

    $("#btnRegistrarInspeccion").click(function () {
        saveInspeccion(true);
    });

    $("#gridDiscrepancia").on("click", ".k-grid-cancel", function (e) {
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
                    XINSPECCION: $("#XINSPECCION").val().trim()

                }

                //console.log(T_GENM_DISCREPANCIA);

                $.ajax({
                    datatype: 'json',
                    contentType: "application/json",
                    url: '/Discrepancia/SaveEstadoDiscrepancia',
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
        });
    }
    else {
        saveInspeccionTrans(flgCloseModal);
    }
}
function saveInspeccionTrans(flgCloseModal) {
    if (validaInspeccion()) {

        var KDPFECHA_INICIO = $("#CT_GENM_ACTIVIDAD_DS_FECHA_INICIO").data("kendoDatePicker");
        var KDPFECHA_FIN = $("#CT_GENM_ACTIVIDAD_DS_FECHA_FIN").data("kendoDatePicker");
        var KDPFECHA_INSPECCION = $("#FECHA_INSPECCION").data("kendoDatePicker");

        var FECHA_INICIO = new Date(1999, 1, 1);
        var FECHA_FIN = new Date(1999, 1, 1);
        var FECHA_INSPECCION = new Date(1999, 1, 1);

        FECHA_INICIO = KDPFECHA_INICIO.value();
        FECHA_FIN = KDPFECHA_FIN.value();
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
            FECHA_INICIO: FECHA_INICIO,
            FECHA_FIN: FECHA_FIN,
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
            FECHA_INICIO: FECHA_INICIO,
            FECHA_FIN: FECHA_FIN,
            XID_TIPO_INSPECCION: $("#CT_GENM_ACTIVIDAD_DS_XID_TIPO_INSPECCION").val(),
            ID_INSPECTOR_OTRO: $("#ID_INSPECTOR_OTRO").val(),
            XID_INSPECTOR_OTRO: $("#XID_INSPECTOR_OTRO").data("kendoMultiSelect").value(),
            XID_AERODROMO: $("#CT_GENM_ACTIVIDAD_DS_ID_PERSONA_JURIDICA").val().split('^')[1],
            XID_HELIPUERTO: $("#CT_GENM_ACTIVIDAD_DS_ID_PERSONA_JURIDICA").val().split('^')[2],
            ID_TIPO_ACTIVIDAD_DS: $("#CT_GENM_ACTIVIDAD_DS_ID_TIPO_ACTIVIDAD_DS").val(),
            XINSPECTOR_IPM_IPO: $("#CT_GENM_ACTIVIDAD_DS_XINSPECTOR_IPM_IPO").val()            
        };
        console.log(oInspeccion);
        console.log(oActividad);
        $.ajax({
            datatype: 'json',
            contentType: "application/json",
            url: '/Inspeccion/SaveInspeccionTotalAirOpe',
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
                        modalAjaxRequestGet2("/Discrepancia/Discrepancia", "", "", 'cord_tec=' + "aeronavegavilidad");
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


    if ($("#CT_GENM_ACTIVIDAD_DS_XID_GIRO").val().trim() == "") {
        flg = false;
        $('[aria-owns="CT_GENM_ACTIVIDAD_DS_XID_GIRO_listbox"]').parents("span").addClass("valError");
        objData.push({ "CT_GENM_ACTIVIDAD_DS_XID_GIRO": [{ ErrorMessage: "Debe seleccionar un Giro" }] })
    }
    if ($("#FLG_RESULT_INSPECCION_BASE").val() == 'true') {
        if ($("#ID_INSPECTOR_OTRO").data("kendoComboBox").value() == null || $("#ID_INSPECTOR_OTRO").data("kendoComboBox").value() == "0") {
            flg = false;
            $('[aria-owns="ID_INSPECTOR_OTRO_listbox"]').parents("span").addClass("valError");
            objData.push({ "ID_INSPECTOR_OTRO": [{ ErrorMessage: "Debe seleccionar un inspector responsable" }] })
        }/*
        if ($("#XID_INSPECTOR_OTRO").data("kendoMultiSelect").value() == null || $("#XID_INSPECTOR_OTRO").data("kendoMultiSelect").value() == "") {
            flg = false;
            $('[aria-owns="XID_INSPECTOR_OTRO_taglist XID_INSPECTOR_OTRO_listbox"]').parent("div").addClass("valError");
            objData.push({ "XID_INSPECTOR_OTRO": [{ ErrorMessage: "Debe seleccionar la opción otros inspectores" }] })
        }*/
    }

    if ($("#CT_GENM_ACTIVIDAD_DS_ID_PERSONA_JURIDICA").val().trim() == "") {
        flg = false;
        $('[aria-owns="CT_GENM_ACTIVIDAD_DS_ID_PERSONA_JURIDICA_listbox"]').parents("span").addClass("valError");
        objData.push({ "CT_GENM_ACTIVIDAD_DS_ID_PERSONA_JURIDICA": [{ ErrorMessage: "Debe seleccionar una Empresa" }] })
    }

    if ($("#CT_GENM_ACTIVIDAD_DS_ID_TIPO_ACTIVIDAD_DS").val().trim() == "") {
        flg = false;
        $('[aria-owns="CT_GENM_ACTIVIDAD_DS_ID_TIPO_ACTIVIDAD_DS_listbox"]').parents("span").addClass("valError");
        objData.push({ "CT_GENM_ACTIVIDAD_DS_ID_TIPO_ACTIVIDAD_DS": [{ ErrorMessage: "Debe seleccionar un Tipo de Actividad" }] })
    }

    if ($("#CT_GENM_ACTIVIDAD_DS_XID_TIPO_INSPECCION").val().trim() == "") {
        flg = false;
        $('[aria-owns="CT_GENM_ACTIVIDAD_DS_XID_TIPO_INSPECCION_listbox"]').parents("span").addClass("valError");
        objData.push({ "CT_GENM_ACTIVIDAD_DS_XID_TIPO_INSPECCION": [{ ErrorMessage: "Debe seleccionar un Tipo Inspección" }] })
    }

    if ($("#CT_GENM_ACTIVIDAD_DS_FECHA_INICIO").val().trim() == "") {
        flg = false;
        $("#CT_GENM_ACTIVIDAD_DS_FECHA_INICIO").parents("span").addClass("valError");
        objData.push({ "CT_GENM_ACTIVIDAD_DS_FECHA_INICIO": [{ ErrorMessage: "Debe ingresar la Fecha Inicio" }] })
    }

    if ($("#CT_GENM_ACTIVIDAD_DS_FECHA_FIN").val().trim() == "") {
        flg = false;
        $("#CT_GENM_ACTIVIDAD_DS_FECHA_FIN").parents("span").addClass("valError");
        objData.push({ "CT_GENM_ACTIVIDAD_DS_FECHA_FIN": [{ ErrorMessage: "Debe ingresar la Fecha Fin" }] })
    }

    if ($("#CT_GENM_ACTIVIDAD_DS_XINSPECTOR_IPM_IPO").val().trim() == "") {
        flg = false;
        $('[aria-owns="CT_GENM_ACTIVIDAD_DS_XINSPECTOR_IPM_IPO_listbox"]').parents("span").addClass("valError");
        objData.push({ "CT_GENM_ACTIVIDAD_DS_XINSPECTOR_IPM_IPO": [{ ErrorMessage: "Debe seleccionar un IPM / IPM ADJ" }] })
    }

    if ($("#XINSPECTOR_REGISTRA").val().trim() == "") {
        flg = false;
        $('[aria-owns="XINSPECTOR_REGISTRA_listbox"]').parents("span").addClass("valError");
        objData.push({ "XINSPECTOR_REGISTRA": [{ ErrorMessage: "Debe seleccionar al Inspector que registra la inspección" }] })
    }

    if (FechaInspeccion == false) {
        flg = false;
        $("#FECHA_INSPECCION").parents("span").addClass("valError");
        objData.push({ "FECHA_INSPECCION": [{ ErrorMessage: "Debe ingresar una Fecha Inspección Valida" }] })
    }

    //Ubigeo Nacional
    if (tipo_inspeccion == 61 || tipo_inspeccion == 441 || tipo_inspeccion == 95 || tipo_inspeccion == 96 || tipo_inspeccion == 97 || tipo_inspeccion == 102 ||
        tipo_inspeccion == 107 || tipo_inspeccion == 114 || tipo_inspeccion == 116 || tipo_inspeccion == 99 || tipo_inspeccion == 522) {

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
            objData.push({ "CT_GENM_DISTRITO_XDISTRITO": [{ ErrorMessage: "Debe seleccionar un Distrito" }] })
        }

        //$("#DivDepartamento").show();
        //$("#DivProvincia").show();
        //$("#DivDistrito").show();

    }
        //Ubigeo Internacional
    else if (tipo_inspeccion == 94 || tipo_inspeccion == 101 || tipo_inspeccion == 143) {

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
        //$("#DivPais").show();
        //$("#DivCiudad").show();
    }
        //Matricula(opcional), Helipuerto o Aerodromo
    else if (tipo_inspeccion == 83) {

        if ($("#XMATRICULA").val().trim() == "") {
            flg = false;
            $('[aria-owns="XMATRICULA_listbox"]').parents("span").addClass("valError");
            objData.push({ "XMATRICULA": [{ ErrorMessage: "Debe seleccionar una Matricula" }] })
        }

        if ($("#CT_MAE_TIPO_LUEGAR_DS_XTIPO_LUGAR_DS").val().trim() == "") {
            flg = false;
            $('[aria-owns="CT_MAE_TIPO_LUEGAR_DS_XTIPO_LUGAR_DS_listbox"]').parents("span").addClass("valError");
            objData.push({ "CT_MAE_TIPO_LUEGAR_DS_XTIPO_LUGAR_DS": [{ ErrorMessage: "Debe seleccionar un Tipo Lugar" }] })
        }

        if ($("#CT_MAE_TIPO_LUEGAR_DS_XTIPO_LUGAR_DS").val() == $("#XCB_ID_UBIGEO").val()) {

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
                objData.push({ "CT_GENM_DISTRITO_XDISTRITO": [{ ErrorMessage: "Debe seleccionar un Distrito" }] })
            }

        } else if ($("#CT_MAE_TIPO_LUEGAR_DS_XTIPO_LUGAR_DS").val() == $("#XCB_ID_HELIPUERTO").val()) {

            if ($("#CT_GENM_HELIPUERTO_XHELIPUERTO").val().trim() == "") {
                flg = false;
                $('[aria-owns="CT_GENM_HELIPUERTO_XHELIPUERTO_listbox"]').parents("span").addClass("valError");
                objData.push({ "CT_GENM_HELIPUERTO_XHELIPUERTO": [{ ErrorMessage: "Debe seleccionar un Helipuerto de Ida" }] })
            }


        } else if ($("#CT_MAE_TIPO_LUEGAR_DS_XTIPO_LUGAR_DS").val() == $("#XCB_ID_AERODROMO").val()) {

            if ($("#CT_MAE_AERODROMO_XAERODROMO").val().trim() == "") {
                flg = false;
                $('[aria-owns="CT_MAE_AERODROMO_XAERODROMO_listbox"]').parents("span").addClass("valError");
                objData.push({ "CT_MAE_AERODROMO_XAERODROMO": [{ ErrorMessage: "Debe seleccionar un Aerodromo de Ida" }] })
            }

        }



        //$("#DivMatricula").show();
        //$("#DivTipoLugar").show();

    }   //Matricula(opcional), Helipuerto o Aerodromo
    else if (tipo_inspeccion == 98) {

        if ($("#XMATRICULA").val().trim() == "") {
            flg = false;
            $('[aria-owns="XMATRICULA_listbox"]').parents("span").addClass("valError");
            objData.push({ "XMATRICULA": [{ ErrorMessage: "Debe seleccionar una Matricula" }] })
        }

        if ($("#CT_MAE_TIPO_LUEGAR_DS_XTIPO_LUGAR_DS").val().trim() == "") {
            flg = false;
            $('[aria-owns="CT_MAE_TIPO_LUEGAR_DS_XTIPO_LUGAR_DS_listbox"]').parents("span").addClass("valError");
            objData.push({ "CT_MAE_TIPO_LUEGAR_DS_XTIPO_LUGAR_DS": [{ ErrorMessage: "Debe seleccionar un Tipo Lugar" }] })
        }

        if ($("#CT_MAE_TIPO_LUEGAR_DS_XTIPO_LUGAR_DS").val() == $("#XCB_ID_HELIPUERTO").val()) {

            if ($("#CT_GENM_HELIPUERTO_XHELIPUERTO").val().trim() == "") {
                flg = false;
                $('[aria-owns="CT_GENM_HELIPUERTO_XHELIPUERTO_listbox"]').parents("span").addClass("valError");
                objData.push({ "CT_GENM_HELIPUERTO_XHELIPUERTO": [{ ErrorMessage: "Debe seleccionar un Helipuerto de Ida" }] })
            }

            if ($("#XHELIPUERTO_FIN").val().trim() == "") {
                flg = false;
                $('[aria-owns="XHELIPUERTO_FIN_listbox"]').parents("span").addClass("valError");
                objData.push({ "XHELIPUERTO_FIN": [{ ErrorMessage: "Debe seleccionar un Helipuerto de Destino" }] })
            }
            /*
            if ($("#CT_GENM_HELIPUERTO_XHELIPUERTO").val().trim() == $("#XHELIPUERTO_FIN").val().trim()) {
                flg = false;
                $('[aria-owns="CT_GENM_HELIPUERTO_XHELIPUERTO_listbox"]').parents("span").addClass("valError");
                $('[aria-owns="XHELIPUERTO_FIN_listbox"]').parents("span").addClass("valError");
                objData.push({ "CT_GENM_HELIPUERTO_XHELIPUERTO": [{ ErrorMessage: "Debe seleccionar Helipuertos distintos tanto de ida como destino" }] })
            }
            */
        } else if ($("#CT_MAE_TIPO_LUEGAR_DS_XTIPO_LUGAR_DS").val() == $("#XCB_ID_AERODROMO").val()) {

            if ($("#CT_MAE_AERODROMO_XAERODROMO").val().trim() == "") {
                flg = false;
                $('[aria-owns="CT_MAE_AERODROMO_XAERODROMO_listbox"]').parents("span").addClass("valError");
                objData.push({ "CT_MAE_AERODROMO_XAERODROMO": [{ ErrorMessage: "Debe seleccionar un Aerodromo de Ida" }] })
            }

            if ($("#XAERODROMO_FIN").val().trim() == "") {
                flg = false;
                $('[aria-owns="XAERODROMO_FIN_listbox"]').parents("span").addClass("valError");
                objData.push({ "XAERODROMO_FIN": [{ ErrorMessage: "Debe seleccionar un Aerodromo de Destino" }] })
            }
            /*
            if ($("#CT_MAE_AERODROMO_XAERODROMO").val().trim() == $("#XAERODROMO_FIN").val().trim()) {
                flg = false;
                $('[aria-owns="CT_MAE_AERODROMO_XAERODROMO_listbox"]').parents("span").addClass("valError");
                $('[aria-owns="XAERODROMO_FIN_listbox"]').parents("span").addClass("valError");
                objData.push({ "CT_MAE_AERODROMO_XAERODROMO": [{ ErrorMessage: "Debe seleccionar Aerodromos distintos tanto de ida como destino" }] })
            }
            */
        }



        //$("#DivMatricula").show();
        //$("#DivTipoLugar").show();

    } //Matricula y ubigeo o aerodromo
    else if (tipo_inspeccion == 113) {

        //if ($("#XMATRICULA").val().trim() == "") {
        //    flg = false;
        //    objData.push({ "XMATRICULA": [{ ErrorMessage: "Debe seleccionar una Matricula" }] })
        //}

        if ($("#CT_MAE_TIPO_LUEGAR_DS_XTIPO_LUGAR_DS").val().trim() == "") {
            flg = false;
            $('[aria-owns="CT_MAE_TIPO_LUEGAR_DS_XTIPO_LUGAR_DS_listbox"]').parents("span").addClass("valError");
            objData.push({ "CT_MAE_TIPO_LUEGAR_DS_XTIPO_LUGAR_DS": [{ ErrorMessage: "Debe seleccionar un Tipo Lugar" }] })
        }


        if ($("#CT_MAE_TIPO_LUEGAR_DS_XTIPO_LUGAR_DS").val() == $("#XCB_ID_UBIGEO").val()) {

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
                objData.push({ "CT_GENM_DISTRITO_XDISTRITO": [{ ErrorMessage: "Debe seleccionar un Distrito" }] })
            }

        } else if ($("#CT_MAE_TIPO_LUEGAR_DS_XTIPO_LUGAR_DS").val() == $("#XCB_ID_AERODROMO").val()) {

            if ($("#CT_MAE_AERODROMO_XAERODROMO").val().trim() == "") {
                flg = false;
                $('[aria-owns="CT_MAE_AERODROMO_XAERODROMO_listbox"]').parents("span").addClass("valError");
                objData.push({ "CT_MAE_AERODROMO_XAERODROMO": [{ ErrorMessage: "Debe seleccionar un Aerodromo de Ida" }] })
            }

        }


        //$("#DivMatricula").show();
        //$("#DivTipoLugar").show();
    }
    else if (tipo_inspeccion == 108 || tipo_inspeccion == 144) {


        if ($("#CT_MAE_TIPO_LUEGAR_DS_XTIPO_LUGAR_DS").val().trim() == "") {
            flg = false;
            $('[aria-owns="CT_MAE_TIPO_LUEGAR_DS_XTIPO_LUGAR_DS_listbox"]').parents("span").addClass("valError");
            objData.push({ "CT_MAE_TIPO_LUEGAR_DS_XTIPO_LUGAR_DS": [{ ErrorMessage: "Debe seleccionar un Tipo Lugar" }] })
        }


        if ($("#CT_MAE_TIPO_LUEGAR_DS_XTIPO_LUGAR_DS").val() == $("#XCB_ID_UBIGEO").val()) {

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
                objData.push({ "CT_GENM_DISTRITO_XDISTRITO": [{ ErrorMessage: "Debe seleccionar un Distrito" }] })
            }

        } else if ($("#CT_MAE_TIPO_LUEGAR_DS_XTIPO_LUGAR_DS").val() == $("#XCB_ID_AERODROMO").val()) {

            if ($("#CT_MAE_AERODROMO_XAERODROMO").val().trim() == "") {
                flg = false;
                $('[aria-owns="CT_MAE_AERODROMO_XAERODROMO_listbox"]').parents("span").addClass("valError");
                objData.push({ "CT_MAE_AERODROMO_XAERODROMO": [{ ErrorMessage: "Debe seleccionar un Aerodromo de Ida" }] })
            }

            if ($("#XAERODROMO_FIN").val().trim() == "") {
                flg = false;
                $('[aria-owns="XAERODROMO_FIN_listbox"]').parents("span").addClass("valError");
                objData.push({ "XAERODROMO_FIN": [{ ErrorMessage: "Debe seleccionar un Aerodromo de Destino" }] })
            }
            /*
            if ($("#CT_MAE_AERODROMO_XAERODROMO").val().trim() == $("#XAERODROMO_FIN").val().trim()) {
                flg = false;
                $('[aria-owns="CT_MAE_AERODROMO_XAERODROMO_listbox"]').parents("span").addClass("valError");
                $('[aria-owns="XAERODROMO_FIN_listbox"]').parents("span").addClass("valError");
                objData.push({ "CT_MAE_AERODROMO_XAERODROMO": [{ ErrorMessage: "Debe seleccionar Aerodromos distintos tanto de ida como destino" }] })
            }
            */
        } else if ($("#CT_MAE_TIPO_LUEGAR_DS_XTIPO_LUGAR_DS").val() == $("#XCB_ID_HELIPUERTO").val()) {

            if ($("#CT_GENM_HELIPUERTO_XHELIPUERTO").val().trim() == "") {
                flg = false;
                $('[aria-owns="CT_GENM_HELIPUERTO_XHELIPUERTO_listbox"]').parents("span").addClass("valError");
                objData.push({ "CT_GENM_HELIPUERTO_XHELIPUERTO": [{ ErrorMessage: "Debe seleccionar un Helipuerto de Ida" }] })
            }

            if ($("#XHELIPUERTO_FIN").val().trim() == "") {
                flg = false;
                $('[aria-owns="XHELIPUERTO_FIN_listbox"]').parents("span").addClass("valError");
                objData.push({ "XHELIPUERTO_FIN": [{ ErrorMessage: "Debe seleccionar un Helipuerto de Destino" }] })
            }
            /*
            if ($("#CT_GENM_HELIPUERTO_XHELIPUERTO").val().trim() == $("#XHELIPUERTO_FIN").val().trim()) {
                flg = false;
                $('[aria-owns="CT_GENM_HELIPUERTO_XHELIPUERTO_listbox"]').parents("span").addClass("valError");
                $('[aria-owns="XHELIPUERTO_FIN_listbox"]').parents("span").addClass("valError");
                objData.push({ "CT_GENM_HELIPUERTO_XHELIPUERTO": [{ ErrorMessage: "Debe seleccionar Helipuertos distintos tanto de ida como destino" }] })
            }
            */
        }


        //$("#DivMatricula").show();
        //$("#DivTipoLugar").show();
    }
    else if (tipo_inspeccion == 142) {

        if ($("#XMATRICULA").val().trim() == "") {
            flg = false;
            $('[aria-owns="XMATRICULA_listbox"]').parents("span").addClass("valError");
            objData.push({ "XMATRICULA": [{ ErrorMessage: "Debe seleccionar una Matricula" }] })
        }

        if ($("#CT_MAE_TIPO_LUEGAR_DS_XTIPO_LUGAR_DS").val().trim() == "") {
            flg = false;
            $('[aria-owns="CT_MAE_TIPO_LUEGAR_DS_XTIPO_LUGAR_DS_listbox"]').parents("span").addClass("valError");
            objData.push({ "CT_MAE_TIPO_LUEGAR_DS_XTIPO_LUGAR_DS": [{ ErrorMessage: "Debe seleccionar un Tipo Lugar" }] })
        }


        if ($("#CT_MAE_TIPO_LUEGAR_DS_XTIPO_LUGAR_DS").val() == $("#XCB_ID_UBIGEO").val()) {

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
                objData.push({ "CT_GENM_DISTRITO_XDISTRITO": [{ ErrorMessage: "Debe seleccionar un Distrito" }] })
            }

        } else if ($("#CT_MAE_TIPO_LUEGAR_DS_XTIPO_LUGAR_DS").val() == $("#XCB_ID_AERODROMO").val()) {

            if ($("#CT_MAE_AERODROMO_XAERODROMO").val().trim() == "") {
                flg = false;
                $('[aria-owns="CT_MAE_AERODROMO_XAERODROMO_listbox"]').parents("span").addClass("valError");
                objData.push({ "CT_MAE_AERODROMO_XAERODROMO": [{ ErrorMessage: "Debe seleccionar un Aerodromo de Ida" }] })
            }

            if ($("#XAERODROMO_FIN").val().trim() == "") {
                flg = false;
                $('[aria-owns="XAERODROMO_FIN_listbox"]').parents("span").addClass("valError");
                objData.push({ "XAERODROMO_FIN": [{ ErrorMessage: "Debe seleccionar un Aerodromo de Destino" }] })
            }
            /*
            if ($("#CT_MAE_AERODROMO_XAERODROMO").val().trim() == $("#XAERODROMO_FIN").val().trim()) {
                flg = false;
                $('[aria-owns="CT_MAE_AERODROMO_XAERODROMO_listbox"]').parents("span").addClass("valError");
                $('[aria-owns="XAERODROMO_FIN_listbox"]').parents("span").addClass("valError");
                objData.push({ "CT_MAE_AERODROMO_XAERODROMO": [{ ErrorMessage: "Debe seleccionar Aerodromos distintos tanto de ida como destino" }] })
            }
            */
        } else if ($("#CT_MAE_TIPO_LUEGAR_DS_XTIPO_LUGAR_DS").val() == $("#XCB_ID_HELIPUERTO").val()) {

            if ($("#CT_GENM_HELIPUERTO_XHELIPUERTO").val().trim() == "") {
                flg = false;
                $('[aria-owns="CT_GENM_HELIPUERTO_XHELIPUERTO_listbox"]').parents("span").addClass("valError");
                objData.push({ "CT_GENM_HELIPUERTO_XHELIPUERTO": [{ ErrorMessage: "Debe seleccionar un Helipuerto de Ida" }] })
            }

            if ($("#XHELIPUERTO_FIN").val().trim() == "") {
                flg = false;
                $('[aria-owns="XHELIPUERTO_FIN_listbox"]').parents("span").addClass("valError");
                objData.push({ "XHELIPUERTO_FIN": [{ ErrorMessage: "Debe seleccionar un Helipuerto de Destino" }] })
            }
            /*
            if ($("#CT_GENM_HELIPUERTO_XHELIPUERTO").val().trim() == $("#XHELIPUERTO_FIN").val().trim()) {
                flg = false;
                $('[aria-owns="CT_GENM_HELIPUERTO_XHELIPUERTO_listbox"]').parents("span").addClass("valError");
                $('[aria-owns="XHELIPUERTO_FIN_listbox"]').parents("span").addClass("valError");
                objData.push({ "CT_GENM_HELIPUERTO_XHELIPUERTO": [{ ErrorMessage: "Debe seleccionar Helipuertos distintos tanto de ida como destino" }] })
            }
            */
        }


        //$("#DivMatricula").show();
        //$("#DivTipoLugar").show();
    }
    else if (tipo_inspeccion == 112) {

        if ($("#CT_MAE_TIPO_LUEGAR_DS_XTIPO_LUGAR_DS").val().trim() == "") {
            flg = false;
            $('[aria-owns="CT_MAE_TIPO_LUEGAR_DS_XTIPO_LUGAR_DS_listbox"]').parents("span").addClass("valError");
            objData.push({ "CT_MAE_TIPO_LUEGAR_DS_XTIPO_LUGAR_DS": [{ ErrorMessage: "Debe seleccionar un Tipo Lugar" }] })
        }


        if ($("#CT_MAE_TIPO_LUEGAR_DS_XTIPO_LUGAR_DS").val() == $("#XCB_ID_UBIGEO").val()) {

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
                objData.push({ "CT_GENM_DISTRITO_XDISTRITO": [{ ErrorMessage: "Debe seleccionar un Distrito" }] })
            }

        } else if ($("#CT_MAE_TIPO_LUEGAR_DS_XTIPO_LUGAR_DS").val() == $("#XCB_ID_HELIPUERTO").val()) {

            if ($("#CT_GENM_HELIPUERTO_XHELIPUERTO").val().trim() == "") {
                flg = false;
                $('[aria-owns="CT_GENM_HELIPUERTO_XHELIPUERTO_listbox"]').parents("span").addClass("valError");
                objData.push({ "CT_GENM_HELIPUERTO_XHELIPUERTO": [{ ErrorMessage: "Debe seleccionar un Helipuerto de Ida" }] })
            }

        }

        //$("#DivMatricula").hide();
        //$("#DivTipoLugar").show();


    } //UbigeoNacional o aerodromo o helipuerto y matricula opcional
    else if (tipo_inspeccion == 115) {

        if ($("#CT_MAE_TIPO_LUEGAR_DS_XTIPO_LUGAR_DS").val().trim() == "") {
            flg = false;
            $('[aria-owns="CT_MAE_TIPO_LUEGAR_DS_XTIPO_LUGAR_DS_listbox"]').parents("span").addClass("valError");
            objData.push({ "CT_MAE_TIPO_LUEGAR_DS_XTIPO_LUGAR_DS": [{ ErrorMessage: "Debe seleccionar un Tipo Lugar" }] })
        }

        if ($("#CT_MAE_TIPO_LUEGAR_DS_XTIPO_LUGAR_DS").val() == $("#XCB_ID_HELIPUERTO").val()) {

            if ($("#CT_GENM_HELIPUERTO_XHELIPUERTO").val().trim() == "") {
                flg = false;
                $('[aria-owns="CT_GENM_HELIPUERTO_XHELIPUERTO_listbox"]').parents("span").addClass("valError");
                objData.push({ "CT_GENM_HELIPUERTO_XHELIPUERTO": [{ ErrorMessage: "Debe seleccionar un Helipuerto de Ida" }] })
            }


        } else if ($("#CT_MAE_TIPO_LUEGAR_DS_XTIPO_LUGAR_DS").val() == $("#XCB_ID_AERODROMO").val()) {

            if ($("#CT_MAE_AERODROMO_XAERODROMO").val().trim() == "") {
                flg = false;
                $('[aria-owns="CT_MAE_AERODROMO_XAERODROMO_listbox"]').parents("span").addClass("valError");
                objData.push({ "CT_MAE_AERODROMO_XAERODROMO": [{ ErrorMessage: "Debe seleccionar un Aerodromo de Ida" }] })
            }

        } else if ($("#CT_MAE_TIPO_LUEGAR_DS_XTIPO_LUGAR_DS").val() == $("#XCB_ID_UBIGEO").val()) {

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

        }


        //$("#DivMatricula").show();
        //$("#DivTipoLugar").show();

    }

    /*
    if ($("#OBSERVACION").val().trim() == "") {
        flg = false;
        objData.push({ "OBSERVACION": [{ ErrorMessage: "Debe ingresar una observación" }] })
    }
    */


    if (flg) {
        $("#divErrorInspeccion").hide();
    }
    else {
        $("#divErrorInspeccion").html('<strong>No se puede grabar</strong><ul id="ulListaErrorInspeccion"></ul>');
        errorAddJS("divErrorInspeccion", "ulListaErrorInspeccion", objData)
    }

    return flg;
}


function valRegInspeccion() {
    var objData = [];
    var flg = true;
    $(".valError").removeClass("valError");

    if ($("#FECHA_INSPECCION").val().trim() != "" && $("#FECHA_INSPECCION").data("kendoDatePicker").value() == null) {
        flg = false;
        $("#FECHA_INSPECCION").parents("span").addClass("valError");
        objData.push({ "FECHA_INSPECCION": [{ ErrorMessage: "Debe ingresar una fecha de inspecci&oacute;n" }] })
    }
    if ($("#XDEPARTAMENTO").data("kendoComboBox").value() == null || $("#XDEPARTAMENTO").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="XDEPARTAMENTO_listbox"]').parents("span").addClass("valError");
        objData.push({ "XDEPARTAMENTO": [{ ErrorMessage: "Debe seleccionar el Departamento" }] })
    }

    errorAddJS("divErrorHelice", "ulListaErrorHelice", objData)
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

        $("#CT_GENM_HELIPUERTO_XHELIPUERTO").data("kendoComboBox").value('');
        $("#XHELIPUERTO_FIN").data("kendoComboBox").value('');
        $("#CT_MAE_AERODROMO_XAERODROMO").data("kendoComboBox").value('');
        $("#XAERODROMO_FIN").data("kendoComboBox").value('');
        $("#XDEPARTAMENTO").data("kendoComboBox").value('');
        $("#CT_GENM_PROVINCIA_XPROVINCIA").data("kendoComboBox").value('');
        $("#CT_GENM_DISTRITO_XDISTRITO").data("kendoComboBox").value('');

    } else if ($("#CT_MAE_TIPO_LUEGAR_DS_XTIPO_LUGAR_DS").val() == $("#XCB_ID_AERODROMO").val()) {
        $("#DivAerodromoInicio").show();
        $("#DivHelipuertoInicio").hide();
        $("#DivAerodromoFin").show();
        $("#DivHelipuertoFin").hide();
        $("#DivDepartamento").hide();
        $("#DivProvincia").hide();
        $("#DivDistrito").hide();

        $("#CT_GENM_HELIPUERTO_XHELIPUERTO").data("kendoComboBox").value('');
        $("#XHELIPUERTO_FIN").data("kendoComboBox").value('');
        $("#CT_MAE_AERODROMO_XAERODROMO").data("kendoComboBox").value('');
        $("#XAERODROMO_FIN").data("kendoComboBox").value('');
        $("#XDEPARTAMENTO").data("kendoComboBox").value('');
        $("#CT_GENM_PROVINCIA_XPROVINCIA").data("kendoComboBox").value('');
        $("#CT_GENM_DISTRITO_XDISTRITO").data("kendoComboBox").value('');

    } else if ($("#CT_MAE_TIPO_LUEGAR_DS_XTIPO_LUGAR_DS").val() == $("#XCB_ID_UBIGEO").val()) {
        $("#DivAerodromoInicio").hide();
        $("#DivHelipuertoInicio").hide();
        $("#DivAerodromoFin").hide();
        $("#DivHelipuertoFin").hide();
        $("#DivDepartamento").show();
        $("#DivProvincia").show();
        $("#DivDistrito").show();


        $("#CT_GENM_HELIPUERTO_XHELIPUERTO").data("kendoComboBox").value('');
        $("#XHELIPUERTO_FIN").data("kendoComboBox").value('');
        $("#CT_MAE_AERODROMO_XAERODROMO").data("kendoComboBox").value('');
        $("#XAERODROMO_FIN").data("kendoComboBox").value('');
        $("#XDEPARTAMENTO").data("kendoComboBox").value('');
        $("#CT_GENM_PROVINCIA_XPROVINCIA").data("kendoComboBox").value('');
        $("#CT_GENM_DISTRITO_XDISTRITO").data("kendoComboBox").value('');

    }
    var tipo_inspeccion_l = $("#CT_GENM_ACTIVIDAD_DS_XID_TIPO_INSPECCION").val();

    if (tipo_inspeccion_l == 83 || tipo_inspeccion_l == 112 || tipo_inspeccion_l == 113 || tipo_inspeccion_l == 114 || tipo_inspeccion_l == 115) {
        $("#DivAerodromoFin").hide();
        $("#DivHelipuertoFin").hide();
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
    //Ubigeo Nacional
    if (tipo_inspeccion == 61 || tipo_inspeccion == 441 || tipo_inspeccion == 95 || tipo_inspeccion == 96 || tipo_inspeccion == 97 || tipo_inspeccion == 102 ||
        tipo_inspeccion == 107 || tipo_inspeccion == 114 || tipo_inspeccion == 116 || tipo_inspeccion == 99 || tipo_inspeccion == 522) {
        $("#DivDepartamento").show();
        $("#DivProvincia").show();
        $("#DivDistrito").show();
        $("#lblMatricula").removeClass("asterisco");
        $("#lblDepartamento").addClass("asterisco");
        $("#lblProvincia").addClass("asterisco");
        $("#lblDistrito").addClass("asterisco");
        LimpiarTipoinspeccion(valor);

    }
    else if (tipo_inspeccion == 94) {
        $("#DivPais").show();
        $("#DivCiudad").show();
        $("#lblMatricula").removeClass("asterisco");
        $("#lblPais").addClass("asterisco");
        $("#lblCiudad").addClass("asterisco");
        LimpiarTipoinspeccion(valor);
    }
        //Ubigeo Internacional
    else if (tipo_inspeccion == 101) {
        $("#DivPais").show();
        $("#DivCiudad").show();
        $("#lblMatricula").removeClass("asterisco");
        $("#lblPais").addClass("asterisco");
        $("#lblCiudad").addClass("asterisco");
        LimpiarTipoinspeccion(valor);
    }
        //Matricula, Helipuerto o Aerodromo
    else if (tipo_inspeccion == 83 || tipo_inspeccion == 98) {
        EliminarComboTipoLuegar();
        $("#DivMatricula").show();
        $("#DivTipoLugar").show();
        //var itemToRemove = multiselect.dataSource.at(2);
        //multiselect.dataSource.remove(itemToRemove);
        $("#lblMatricula").removeClass("asterisco");
        $("#lblMatricula").addClass("asterisco");
        $("#lblTipoLugar").addClass("asterisco");
        $("#lblAerodromoInicio").addClass("asterisco");
        $("#lblAerodromoFin").addClass("asterisco");
        $("#lblHelipuertoInicio").addClass("asterisco");
        $("#lblHelipuertoFin").addClass("asterisco");
        $("#lblDepartamento").addClass("asterisco");
        $("#lblProvincia").addClass("asterisco");
        $("#lblDistrito").addClass("asterisco");
        LimpiarTipoinspeccion(valor);
        //var op = $("#XCB_ID_UBIGEO").val();
        //$("#CT_MAE_TIPO_LUEGAR_DS_XTIPO_LUGAR_DS").find("option[value='" + op + "']").remove();
    } else if (tipo_inspeccion == 108 || tipo_inspeccion == 113) {
        EliminarComboTipoLuegar();
        $("#DivMatricula").show();
        $("#DivTipoLugar").show();
        var itemToRemove = multiselect.dataSource.at(0);
        multiselect.dataSource.remove(itemToRemove);
        $("#lblMatricula").removeClass("asterisco");
        $("#lblTipoLugar").addClass("asterisco");
        $("#lblAerodromoInicio").addClass("asterisco");
        $("#lblAerodromoFin").addClass("asterisco");
        $("#lblDepartamento").addClass("asterisco");
        $("#lblProvincia").addClass("asterisco");
        $("#lblDistrito").addClass("asterisco");
        LimpiarTipoinspeccion(valor);
        //var op = $("#XCB_ID_HELIPUERTO").val();
        //$("#CT_MAE_TIPO_LUEGAR_DS_XTIPO_LUGAR_DS").find("option[value='" + op + "']").remove();
    } else if (tipo_inspeccion == 112) {
        EliminarComboTipoLuegar();
        $("#DivMatricula").hide();
        $("#DivTipoLugar").show();
        var itemToRemove = multiselect.dataSource.at(1);
        multiselect.dataSource.remove(itemToRemove);
        $("#lblMatricula").removeClass("asterisco");
        $("#lblTipoLugar").addClass("asterisco");
        $("#lblHelipuertoInicio").addClass("asterisco");
        $("#lblHelipuertoFin").addClass("asterisco");
        $("#lblDepartamento").addClass("asterisco");
        $("#lblProvincia").addClass("asterisco");
        $("#lblDistrito").addClass("asterisco");
        LimpiarTipoinspeccion(valor);
        //var op = $("#XCB_ID_AERODROMO").val();
        //$("#CT_MAE_TIPO_LUEGAR_DS_XTIPO_LUGAR_DS").find("option[value='" + op + "']").remove();
    } else if (tipo_inspeccion == 115) {
        $("#DivMatricula").show();
        $("#DivTipoLugar").show();
        $("#lblMatricula").removeClass("asterisco");
        $("#lblTipoLugar").addClass("asterisco");
        $("#lblAerodromoInicio").addClass("asterisco");
        $("#lblAerodromoFin").addClass("asterisco");
        $("#lblHelipuertoInicio").addClass("asterisco");
        $("#lblHelipuertoFin").addClass("asterisco");
        $("#lblDepartamento").addClass("asterisco");
        $("#lblProvincia").addClass("asterisco");
        $("#lblDistrito").addClass("asterisco");
        LimpiarTipoinspeccion(valor);
    } else if (tipo_inspeccion == 143) {
        $("#DivPais").show();
        $("#DivCiudad").show();
        $("#lblMatricula").removeClass("asterisco");
        $("#lblPais").addClass("asterisco");
        $("#lblCiudad").addClass("asterisco");
        LimpiarTipoinspeccion(valor);
    } else if (tipo_inspeccion == 144) {
        $("#DivMatricula").show();
        $("#DivTipoLugar").show();
        $("#lblMatricula").removeClass("asterisco");
        $("#lblTipoLugar").addClass("asterisco");
        $("#lblAerodromoInicio").addClass("asterisco");
        $("#lblAerodromoFin").addClass("asterisco");
        $("#lblHelipuertoInicio").addClass("asterisco");
        $("#lblHelipuertoFin").addClass("asterisco");
        $("#lblDepartamento").addClass("asterisco");
        $("#lblProvincia").addClass("asterisco");
        $("#lblDistrito").addClass("asterisco");
        LimpiarTipoinspeccion(valor);
    } else if (tipo_inspeccion == 142) {
        $("#DivMatricula").show();
        $("#DivTipoLugar").show();
        $("#lblMatricula").removeClass("asterisco");
        $("#lblMatricula").addClass("asterisco");
        $("#lblTipoLugar").addClass("asterisco");
        $("#lblAerodromoInicio").addClass("asterisco");
        $("#lblAerodromoFin").addClass("asterisco");
        $("#lblHelipuertoInicio").addClass("asterisco");
        $("#lblHelipuertoFin").addClass("asterisco");
        $("#lblDepartamento").addClass("asterisco");
        $("#lblProvincia").addClass("asterisco");
        $("#lblDistrito").addClass("asterisco");
        LimpiarTipoinspeccion(valor);
    }
}

function EliminarComboTipoLuegar() {



    var multiselect = $("#CT_MAE_TIPO_LUEGAR_DS_XTIPO_LUGAR_DS").data("kendoComboBox");
    multiselect.setDataSource([]);

    var list = [
    { value: $("#XCB_ID_HELIPUERTO").val(), text: 'HELIPUERTO' },
    { value: $("#XCB_ID_AERODROMO").val(), text: 'AERODROMO' },
    { value: $("#XCB_ID_UBIGEO").val(), text: 'UBIGEO NACIONAL' }
    ];


    $("#CT_GENM_DISTRITO_XDISTRITO").data("kendoComboBox").value('');

    console.log(list);
    multiselect.setDataSource(list);



    //$("#CT_MAE_TIPO_LUEGAR_DS_XTIPO_LUGAR_DS").find("option[value='" + $("#XCB_ID_UBIGEO").val() + "']").remove();
    //$("#CT_MAE_TIPO_LUEGAR_DS_XTIPO_LUGAR_DS").find("option[value='" + $("#XCB_ID_HELIPUERTO").val() + "']").remove();
    //$("#CT_MAE_TIPO_LUEGAR_DS_XTIPO_LUGAR_DS").find("option[value='" + $("#XCB_ID_AERODROMO").val() + "']").remove();

    //var option = '<option value="' + $("#XCB_ID_HELIPUERTO").val() + '" selected="selected">HELIPUERTO</option>';
    //    $('#CT_MAE_TIPO_LUEGAR_DS_XTIPO_LUGAR_DS').append(option);
    //    option = '<option value="' + $("#XCB_ID_AERODROMO").val() + '" selected="selected">AERODROMO</option>';
    //    $('#CT_MAE_TIPO_LUEGAR_DS_XTIPO_LUGAR_DS').append(option);
    //    option = '<option value="' + $("#XCB_ID_UBIGEO").val() + '" selected="selected">UBIGEO NACIONAL</option>';
    //    $('#CT_MAE_TIPO_LUEGAR_DS_XTIPO_LUGAR_DS').append(option);
}

function gridDiscrepancias(data) {

    var grid = $("#gridDiscrepancia").kendoGrid({
        resizable: true,
        scrollable: true,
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
        columns: [
            {
                title: "<input type='checkbox' class='selectAll' />",
                width: 10,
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
                width: 20,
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
                width: 30,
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
                template: "#if (XVALIDA_DISCREPANCIA == 0 && XVALIDA_ESTADO == 0) {# <a class='k-button k-button-icontext k-grid-cancel' ><span class='k-icon k-cancel'></span>Eliminar</a> #} # ",
                width: 50
            }
        ]

    }).data("kendoGrid");

    //bind click event to the checkbox
    //grid.table.on("click", ".checkbox", selectRow);

    grid.table.on("change", ".checkbox", selectRow);

    $(".selectAll").click(function () {
        //ConsultaDiscrepancia()
        $('#gridDiscrepancia').data('kendoGrid').dataSource.read();
        $("#gridDiscrepancia").data("kendoGrid").refresh();
        var checkbox = $(this);
        checkAllCheck(checkbox);

    });

}
var checkedIds = {};

//on click of the checkbox:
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

    } else {
        //-remove selection
        delete checkedIds[dataItem.id];
        row.removeClass("k-state-selected");
    }
}

function ConsultaDiscrepancia() {
    if ($("#XINSPECCION").val().trim().length > 0) {
        $.ajax({
            datatype: 'json',
            contentType: "application/json",
            url: '/Inspeccion/ListarDiscrepancias',
            type: 'POST',
            data: JSON.stringify({ inspeccion: $("#XINSPECCION").val().trim() }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                console.log(data);

                gridDiscrepancias(data.l_Discrepancias);
                LimpiarChecks();
                desbloqObject();

                var contalevant = 0;
                var gridDiscrep = $("#gridDiscrepancia").data("kendoGrid").dataSource.data();
                var total = $("#gridDiscrepancia").data("kendoGrid").dataSource.total();

                $.each(gridDiscrep, function (index, item) {
                    contalevant = contalevant + item.XVALIDA_LEVANTAMIENTO;
                });

                if (total == contalevant) {
                    $("#btnReiterativo").hide();
                }

            }
        }).fail(function (jqxhr, textStatus, error) {
            var err = textStatus + ', ' + error;
            console.log("Request Failed: " + err);
            desbloqObject();
        });
    }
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

function checkAllCheck(ele) {
    //console.log(ele);
    var grid = $('#gridDiscrepancia').data('kendoGrid');
    grid.table.find("tr")
                .find("td:first input")
                .attr("checked", ele.is(":checked"))
                .trigger("change")
    ;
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

$("#btnEliminarInspeccion").bind("click", function () {

    bootbox.confirm("¿Desea eliminar el registro de inpección ?", function (res) {
        if (res) {

            $.ajax({
                datatype: 'json',
                contentType: "application/json",
                url: '/Inspeccion/EliminarInspeccion',
                type: 'POST',
                data: JSON.stringify({ INSPECCION: $("#XINSPECCION").val() }),
                beforeSend: function () {
                    bloquoteObject();
                },
                success: function (data) {

                    //console.log(data);
                    if (!data.rpta) {
                        errorAddModelo("divErrorInspeccion", "ulListaErrorInspeccion", data.errores);
                    } else {
                        console.log('1');
                        $("[data-dismiss=modal]").trigger({ type: "click" });
                        $(".buscarInspeccion").click();
                        // ConsultaDiscrepancia();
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

function ValidarInspSatisfactoria() {
    bootbox.confirm("¿Desea Validar la Inspección?", function (res) {
        if (res) {
            $.ajax({
                datatype: 'json',
                contentType: "application/json",
                url: '/Inspeccion/ActualizarFlgValidar',
                type: 'POST',
                async: false,
                data: JSON.stringify({ Inspeccion: $("#XINSPECCION").val(), Inspeccion_Avsec: $("#IN_INSP_AVSEC").val() }),
                beforeSend: function () {
                    bloquoteObject();
                },
                success: function (data) {
                    console.log(data);
                    if (!data.rpta) {
                        errorAddModelo("divErrorOficio", "ulListaOficio", data.errores);
                        desbloqObject();
                    } else {
                        /*
                        var oficio_inspec = $("#XID_OFICIO_INSP").val().trim();
                        if (oficio_inspec == "") {
                            bootbox.alert("Valido correctamente la Inspección!");
                            $("#XFLG_VALIDAR").val("1");
                            ValidarInspeccionControles();
                            ConsultaDiscrepancia();
                            $("#btnEliminarInspeccion").hide();
                            $("#btnValidaInspeccion").hide();
                            $("#btnExtension").show();
                            $(".buscarInspeccion").click();
                        }
                        else {
                            VistaPreviaWordOficioValidar($("#XID_OFICIO_INSP").val(), $("#CT_GENM_ACTIVIDAD_DS_XID_TIPO_INSPECCION").val(), $("#XTIPOACTIVIDADDS").val());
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

            var oficio_inspec = $("#XID_OFICIO_INSP").val().trim();

            if (oficio_inspec == "") {
                bootbox.alert("Valido correctamente la Inspección!");
                $("#XFLG_VALIDAR").val("1");
                ValidarInspeccionControles();
                ConsultaDiscrepancia();
                $("#btnEliminarInspeccion").hide();
                $("#btnValidaInspeccion").hide();
                $("#btnExtension").show();
                $(".buscarInspeccion").click();
            }
            else {

                $.ajax({
                    datatype: 'json',
                    url: '/OficioWord/VerDocumentoOficioReiterativo',
                    type: 'POST',
                    contentType: "application/json",
                    data: JSON.stringify({
                        XID_OFICIO_INSPECCION: $("#XID_OFICIO_INSP").val(),
                        TIPO_REPORTE: "1,2",
                        XID_TIPO_INSPECCION: $("#CT_GENM_ACTIVIDAD_DS_XID_TIPO_INSPECCION").val(),
                        XID_TIPO_ACTIVIDAD_DS: $("#XTIPOACTIVIDADDS").val()
                    }),
                    beforeSend: function () {
                        bloquoteObject();
                    },
                    success: function (data) {

                        if (!data.rpta) {
                            bootbox.alert(data.error_mensaje);
                            //console.log('aaa');
                        } else {
                            bootbox.alert("Valido correctamente el Oficio!");
                            $("#XFLG_VALIDAR").val("1");
                            //$("#contenedor2").modal('hide');
                            $("#btnReiterativo").show();
                            $("#btnRegistroOficio").removeAttr("disabled").attr("disabled", "disabled");


                            $("#btnExtension").show();

                            ValidarInspeccionControles();
                            ConsultaDiscrepancia();
                            $("#btnEliminarInspeccion").hide();
                            $(".buscarInspeccion").click();

                        }
                        desbloqObject();
                    }
                }).fail(function (jqxhr, textStatus, error) {
                    var err = textStatus + ', ' + error;
                    desbloqObject();
                });


            }

        }
    });
}

function VistaPreviaWordOficioValidar(XID_OFICIO_INSPECCION, XID_TIPO_INSPECCION, XID_TIPO_ACTIVIDAD_DS) {

    console.log(XID_OFICIO_INSPECCION);
    console.log(XID_TIPO_INSPECCION);

    $.ajax({
        datatype: 'json',
        url: '/OficioWord/VerDocumentoOficioReiterativo',
        type: 'POST',
        contentType: "application/json",
        data: JSON.stringify({
            XID_OFICIO_INSPECCION: XID_OFICIO_INSPECCION,
            TIPO_REPORTE: "1,2",
            XID_TIPO_INSPECCION: XID_TIPO_INSPECCION,
            XID_TIPO_ACTIVIDAD_DS: XID_TIPO_ACTIVIDAD_DS
        }),
        beforeSend: function () {
            bloquoteObject();
        },
        success: function (data) {

            if (!data.rpta) {
                bootbox.alert(data.error_mensaje);
                //console.log('aaa');
            } else {
                bootbox.alert("Valido correctamente el Oficio!");
                $("#XFLG_VALIDAR").val("1");
                //$("#contenedor2").modal('hide');
                $("#btnReiterativo").show();
                $("#btnRegistroOficio").removeAttr("disabled").attr("disabled", "disabled");


                $("#btnExtension").show();

                ValidarInspeccionControles();
                ConsultaDiscrepancia();
                $("#btnEliminarInspeccion").hide();
                $(".buscarInspeccion").click();

            }
            desbloqObject();
        }
    }).fail(function (jqxhr, textStatus, error) {
        var err = textStatus + ', ' + error;
        desbloqObject();
    });

}