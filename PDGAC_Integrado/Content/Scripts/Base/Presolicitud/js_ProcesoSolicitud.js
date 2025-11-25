$(document).ready(function () {
    $('[data-toggle="tooltip"]').tooltip();

    $("#FEC_INICIO_PROCESO").css("width", "100%").kendoDatePicker();
    $("#FEC_INICIO_PROCESO").kendoMaskedTextBox({ mask: "00/00/0000" });

    //EVENTO KEYPRESSED PARA LA BUSQUEDA DE PERSONAS JURIDICAS
    $('#RAZON_SOCIAL').typeahead({
        source: function (query, process) {

            $("#lblNombreDepende").html('');
            $("#lblRuc").html('');
            $("#lblDireccion").html('');

            $("#XID_PERSONA_JURIDICA").val('');

            DisabledContactos();

            return $.getJSON(
                '/PersonaJuridicaCert/ListaPersonaJuridica',
                { filtro: query },
                function (data) {
                    var dato = [];
                    $.each(data.l_Autocomplete, function (index, item) {
                        dato.push({
                            label: item.label,
                            value: item.value
                        });

                    });
                    return process(dato);

                });
        },
        displayText: function (item) { return item.label; },
        afterSelect: function (item) {
        $("#XPERSONAJURIDICA").val(item.value);

        $.ajax({
            dataType: "json",
            contentType: "application/json",
            url: "/PreSolicitud/GetSolicitante",
            type: 'POST',
            data: JSON.stringify({ XPERSONAJURIDICA: item.value }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {

                //console.log(data);
                
                $("#lblNombreDepende").html(data.o_GENM_PERSONA_JURIDICA.RAZON_SOCIAL_DEPEN);
                $("#lblRuc").html(data.o_GENM_PERSONA_JURIDICA.RUC);
                $("#lblDireccion").html(data.o_GENM_PERSONA_JURIDICA.DIRECCION_COMPLETA);
                $("#XID_PERSONA_JURIDICA").val(data.o_GENM_PERSONA_JURIDICA.XPERSONAJURIDICA);

                EnabledContactos();

                desbloqObject();
            }
        });

    }

    });


    $("#RAZON_SOCIAL").blur(function () {
        if ($(this).val().trim().length == 0) {
            DisabledContactos();
        }
    });

    /*BUSQUEDA DE CONTACTOS*/

    $('#txtcontacto').typeahead({
        source: function (query, process) {
            return $.getJSON(
                '/AeronavePADM/FilterContacto',
                { criterio: query, id_persona_juridica: $("#XID_PERSONA_JURIDICA").val() },
                function (data) {
                    var dato = [];

                    $.each(data.l_Autocomplete, function (index, item) {
                        dato.push({
                            label: item.label,
                            value: item.value,
                            CORREO: item.CORREO,
                            NUMERO: item.NUMERO,
                            XCARGO: item.XCARGO,
                            XCARGO_DETALLE: item.XCARGO_DETALLE
                        });
                    });
                    return process(dato);

                });
        },
        displayText: function (item) { console.log(item); return item.label; },
        afterSelect: function (item) {

            if (EvaluaConincidencias(item.value))
            {
                $("#GridContactos")
                                       .data("kendoGrid")
                                       .dataSource
                                       .insert({
                                           XPERSONAJURIDICA: $("#XID_PERSONA_JURIDICA").val().trim(),
                                           XID_CONTACTO: item.value,
                                           NOMBRE_CONTACTO: item.label,
                                           XCARGO: item.XCARGO,
                                           CARGO: item.XCARGO_DETALLE
                                       });

                var Count_Row = $("#GridContactos").data("kendoGrid").dataSource.data().length
                var msms = Count_Row + ' Contactos Responsables';

                $("#lblCantContactos").html(msms);

                $("#txtcontacto").val('');
                $("#txtcontacto").focus();
            }

        }
    });

    $("#btnRegistrarInicio").click(function () {
        bootbox.confirm("¿Estas seguro de Iniciar un nuevo Proceso de certificacion?", function (result) {
            if (result) {
                $("#contenedor").modal('hide');
            }
        });

    });

    $("#btnRemoveInfractor").click(function () {

        var dataDetalleInfractor = $("#GridContactos").data("kendoGrid");
        var itemDataInfractor = dataDetalleInfractor.dataItem(dataDetalleInfractor.select());
        if (itemDataInfractor != undefined) {
            $("#GridContactos")
                        .data("kendoGrid")
                        .dataSource
                        .remove(itemDataInfractor);

            var Count_Row = $("#GridContactos").data("kendoGrid").dataSource.data().length
            var msms = Count_Row + ' Contactos Responsables';

            $("#lblCantContactos").html(msms);

        }
        else {
            bootbox.alert("Debe Seleccionar un Infractor");
        }


    });

    //Ocultamos la Sección de Subclasificación al principio, asi como la sección Matricula de la aeronave
    $("#seccionSubclasificacion").hide();
    $("#seccionMatriculaAeronave").hide();

    /*DATOS RELACIONADOS AL PROCESO*/
    $("#XRAP").kendoMultiSelect({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value"
    }); 

    $("#XHABILITACION").kendoMultiSelect({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value"
    });

    $("#XGIRO").css({ "width": "100%", "height": "auto" }).kendoComboBox({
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
                if ($.trim($("#XGIRO").data("kendoComboBox").value()) != "" && $("#XGIRO").data("kendoComboBox").value() != null) {
                    $("#seccionMatriculaAeronave").hide();
                    $("#MATRICULA_AERONAVE").val(null)
                    var giro = $.trim($("#XGIRO").data("kendoComboBox").value());
                    $.ajax({
                        datatype: 'json',
                        contentType: "application/json",
                        url: '/Certificacion/Rap',
                        type: 'POST',
                        data: JSON.stringify({ giro: giro }),
                        beforeSend: function () {

                        },
                        success: function (JsonResponse) {
                            data = JsonResponse.l_Rap;
                            //console.log(JsonResponse.l_Rap);
                            $("#XRAP").html('');

                            var lRap = [];
                            $.each(data, function (index, value) {
                                var oRap = {
                                    value: value.XRAP,
                                    text: value.DESCRIPCION
                                }
                                lRap.push(oRap);
                            });

                            var multiselect = $("#XRAP").data("kendoMultiSelect");
                            multiselect.setDataSource(lRap);

                            var multi = $("#XRAP").data("kendoMultiSelect");
                            multi.value([]);
                        }
                    }).fail(function (jqxhr, textStatus, error) {
                        var err = textStatus + ', ' + error;
                        //console.log("Request Failed: " + err);
                    });


                    var giro = $("#XGIRO option:selected").val();
                    var data;
                    $.ajax({
                        datatype: 'json',
                        contentType: "application/json",
                        url: '/Certificacion/Habilitacion',
                        type: 'POST',
                        data: JSON.stringify({ giro: giro }),
                        beforeSend: function () {

                        },
                        success: function (JsonResponse) {
                            data = JsonResponse.l_Habilitacion;
                            //console.log(JsonResponse.l_Habilitacion);
                            $("#XHABILITACION").html('');

                            var lHabilitacion = [];
                            $.each(data, function (index, value) {
                                var oHabilitacion = {
                                    value: value.XHABILITACION,
                                    text: value.DESCRIPCION
                                }
                                lHabilitacion.push(oHabilitacion);
                            });

                            var multiselect = $("#XHABILITACION").data("kendoMultiSelect");
                            multiselect.setDataSource(lHabilitacion);

                            var multi = $("#XHABILITACION").data("kendoMultiSelect");
                            multi.value([]);
                        }
                    }).fail(function (jqxhr, textStatus, error) {
                        var err = textStatus + ', ' + error;
                        //console.log("Request Failed: " + err);
                    });

                    var giro = $("#XGIRO option:selected").val();
                    var data;
                    $.ajax({
                        datatype: 'json',
                        contentType: "application/json",
                        url: '/Certificacion/Subclasificacion',
                        type: 'POST',
                        data: JSON.stringify({ giro: giro }),
                        beforeSend: function () {
                            var comboBox = $("#XID_SUBCLASIFICA_CERT_GIRO").data("kendoComboBox");
                            if (comboBox) {
                                comboBox.value('');
                                comboBox.dataSource.data([]);
                            }
                        },
                        success: function (JsonResponse) {
                            data = JsonResponse.l_Subclasificacion;
                            //console.log(JsonResponse.l_Subclasificacion);
                            console.log(data);
                            if (data.length == 0) {
                                $("#seccionSubclasificacion").hide();
                            } else {
                                $("#seccionSubclasificacion").show();
                                $("#XID_SUBCLASIFICA_CERT_GIRO").kendoComboBox({
                                    placeholder: "[SELECCIONE]",
                                    dataTextField: "DESCRIPCION",
                                    dataValueField: "XID_SUBCLASIFICACION_CERT",
                                    dataSource: data
                                });
                                var subgiro = $("#XID_SUBCLASIFICA_CERT_GIRO option:selected").text();
                                if (subgiro == "CERTIFICADO DE AERONAVEGABILIDAD" || subgiro == "CERTIFICADO DE AERONAVEGABILIDAD PARA EXPORTACIÓN" || subgiro == "CONSTANCIA DE CONFORMIDAD") {
                                    $("#seccionMatriculaAeronave").show();
                                } else {
                                    $("#seccionMatriculaAeronave").hide();
                                }

                                
                            }
                        }
                    }).fail(function (jqxhr, textStatus, error) {
                        var err = textStatus + ', ' + error;
                        //console.log("Request Failed: " + err);
                    });
                }
            }
        },
    });

    $("#XID_SUBCLASIFICA_CERT_GIRO").change(function () {

        subgiro = $("#XID_SUBCLASIFICA_CERT_GIRO option:selected").text();
        console.log(subgiro);
        if (subgiro == "CERTIFICADO DE AERONAVEGABILIDAD" || subgiro == "CERTIFICADO DE AERONAVEGABILIDAD PARA EXPORTACIÓN" || subgiro == "CONSTANCIA DE CONFORMIDAD") {
            $("#seccionMatriculaAeronave").show();
        } else {
            $("#seccionMatriculaAeronave").hide();
            $("#MATRICULA_AERONAVE").val(null)
        }
    });

    //$("#XGIRO").change(function () {
    //    var giro = $("#XGIRO option:selected").val();
    //    var data;
    //    $.ajax({
    //        datatype: 'json',
    //        contentType: "application/json",
    //        url: '/Certificacion/Rap',
    //        type: 'POST',
    //        data: JSON.stringify({ giro: giro }),
    //        beforeSend: function () {

    //        },
    //        success: function (JsonResponse) {
    //            data = JsonResponse.l_Rap;
    //            //console.log(JsonResponse.l_Rap);
    //            $("#XRAP").html('');


    //            /*$("#XRAP").find('option').remove();*/
    //            var lRap = [];
    //            $.each(data, function (index, value) {
    //                var oRap = {
    //                    value: value.XRAP,
    //                    text: value.DESCRIPCION
    //                }
    //                lRap.push(oRap);
    //            });

    //            var multiselect = $("#XRAP").data("kendoMultiSelect");
    //            multiselect.setDataSource(lRap);

    //            var multi = $("#XRAP").data("kendoMultiSelect");
    //            multi.value([]);
    //        }
    //    }).fail(function (jqxhr, textStatus, error) {
    //        var err = textStatus + ', ' + error;
    //        //console.log("Request Failed: " + err);
    //    });


    //    var giro = $("#XGIRO option:selected").val();
    //    var data;
    //    $.ajax({
    //        datatype: 'json',
    //        contentType: "application/json",
    //        url: '/Certificacion/Habilitacion',
    //        type: 'POST',
    //        data: JSON.stringify({ giro: giro }),
    //        beforeSend: function () {

    //        },
    //        success: function (JsonResponse) {
    //            data = JsonResponse.l_Habilitacion;
    //            //console.log(JsonResponse.l_Habilitacion);
    //            $("#XHABILITACION").html('');

    //            var lHabilitacion = [];
    //            $.each(data, function (index, value) {
    //                var oHabilitacion = {
    //                    value: value.XHABILITACION,
    //                    text: value.DESCRIPCION
    //                }
    //                lHabilitacion.push(oHabilitacion);
    //            });

    //            var multiselect = $("#XHABILITACION").data("kendoMultiSelect");
    //            multiselect.setDataSource(lHabilitacion);

    //            var multi = $("#XHABILITACION").data("kendoMultiSelect");
    //            multi.value([]);
    //        }
    //    }).fail(function (jqxhr, textStatus, error) {
    //        var err = textStatus + ', ' + error;
    //        //console.log("Request Failed: " + err);
    //    });
    //});



    /*SAVE INICIO PROCESO*/

    $("#btnRegistrarInicioProceso").click(function () {
        bootbox.confirm("¿Esta seguro de grabar el proceso de certificación?", function (res) {
            if (validaCertificacion()) {
               
                if (res) {

                    /*INICIO*/

                    var lRap = $("#XRAP").data('kendoMultiSelect');
                    var lHabilitacion = $("#XHABILITACION").data('kendoMultiSelect');

                    var subclasificacion;
                    var comboBox = $("#XID_SUBCLASIFICA_CERT_GIRO").data("kendoComboBox");
                    if (comboBox) {
                        subclasificacion = comboBox.value();
                    } else {
                        subclasificacion = null;
                    }
                    

                    var o_GEND_PROCESO_CERTIFICACION = {
                        XID_PROCESO_CERTIFICACION: $("#XID_PROCESO_CERTIFICACION").val(),
                        XID_PERSONA_JURIDICA: $("#XID_PERSONA_JURIDICA").val(),
                        XID_GIRO: $("#XGIRO").data("kendoComboBox").value(),
                        XID_SUBCLASIFICA_CERT_GIRO: subclasificacion,
                        MATRICULA_AERONAVE: $("#MATRICULA_AERONAVE").val().toUpperCase(),
                        FEC_INICIO_PROCESO: $("#FEC_INICIO_PROCESO").val(),
                        OBSERVACION_PROCESO: $("#OBSERVACION_PROCESO").val(),
                        XID_TUPA: $("#XID_TUPA").data("kendoComboBox").value()
                    }

                    //Save RAP
                    var objDataRapAjax = [];
                    $.each(lRap.value(), function (index, value) {
                        var oDataUtil = {
                            XRAP: value
                        }
                        objDataRapAjax.push(oDataUtil);
                    });

                    //Save Habilitacion
                    var objDataHabilitacionAjax = [];
                    $.each(lHabilitacion.value(), function (index, value) {
                        var oDataUtilHab = {
                            XHABILITACION: value
                        }
                        objDataHabilitacionAjax.push(oDataUtilHab);
                    });

                    //Save Contactos
                    var l_Contactos = [];
                    var gridContactos = $("#GridContactos").data("kendoGrid").dataSource.data();
                    $.each(gridContactos, function (index, item) {
                        var T_GENM_CONTACTO_CERTIFICACION = {
                            XPERSONA_JURIDICA: item.XPERSONAJURIDICA,
                            XID_CONTACTO: item.XID_CONTACTO,
                            XCARGO: item.XCARGO
                        }

                        l_Contactos.push(T_GENM_CONTACTO_CERTIFICACION);
                    })

                    console.log(o_GEND_PROCESO_CERTIFICACION);
                    console.log(objDataRapAjax);
                    console.log(objDataHabilitacionAjax);
                    console.log(l_Contactos);

                    $.ajax({
                        datatype: 'json',
                        contentType: "application/json",
                        url: '/PreSolicitud/SaveInicioProceso',
                        type: 'POST',
                        data: JSON.stringify({ oProcesoCertificacion: o_GEND_PROCESO_CERTIFICACION, objDataRap: objDataRapAjax, objDatahabilitacion: objDataHabilitacionAjax, l_Contactos: l_Contactos }),
                        beforeSend: function () {
                            bloquoteObject();
                        },
                        success: function (data) {
                            console.log(data);
                            if (!data.rpta) {
                                errorAddModelo("divErrorInicioProceso", "ulListaErrorInicioProceso", data.errores);
                                desbloqObject();
                            } else {
                                $("#contenedor").modal('hide');
                                
                                CargaBandejaInicioCerti();
                            }
                            desbloqObject();
                        }
                    }).fail(function (jqxhr, textStatus, error) {
                        var err = textStatus + ', ' + error;
                        console.log("Request Failed: " + err);
                        desbloqObject();
                    });


                    /*FIN*/
                }
                
            }
        });
    });
    
    
    /*UPDATE INICIO PROCESO*/
    
    $("#btnUpdateInicioProceso").click(function () {
        bootbox.confirm("¿Esta seguro de actualizar el proceso de certificación ?", function (res) {
            if (validaCertificacion()) {

                if (res) {

                    /*INICIO*/

                    var lRap = $("#XRAP").data('kendoMultiSelect');
                    var lHabilitacion = $("#XHABILITACION").data('kendoMultiSelect');

                    var o_GEND_PROCESO_CERTIFICACION = {
                        XID_PROCESO_CERTIFICACION: $("#XID_PROCESO_CERTIFICACION").val(),
                        XID_PERSONA_JURIDICA: $("#XID_PERSONA_JURIDICA").val(),
                        XID_GIRO: $("#XGIRO").data("kendoComboBox").value(),
                        XID_SUBCLASIFICA_CERT_GIRO: $("#XSUBCLASIFICA_CERT_GIRO_ID").val(),
                        MATRICULA_AERONAVE: $("#MATRICULA_DE_AERONAVE").val().toUpperCase(),
                        FEC_INICIO_PROCESO: $("#FEC_INICIO_PROCESO").val(),
                        OBSERVACION_PROCESO: $("#OBSERVACION_PROCESO").val(),
                        XID_TUPA: $("#XID_TUPA").data("kendoComboBox").value()
                    }

                    //Save RAP
                    var objDataRapAjax = [];
                    $.each(lRap.value(), function (index, value) {
                        var oDataUtil = {
                            XRAP: value
                        }
                        objDataRapAjax.push(oDataUtil);
                    });

                    //Save Habilitacion
                    var objDataHabilitacionAjax = [];
                    $.each(lHabilitacion.value(), function (index, value) {
                        var oDataUtilHab = {
                            XHABILITACION: value
                        }
                        objDataHabilitacionAjax.push(oDataUtilHab);
                    });

                    //Save Contactos
                    var l_Contactos = [];
                    var gridContactos = $("#GridContactos").data("kendoGrid").dataSource.data();
                    $.each(gridContactos, function (index, item) {
                        var T_GENM_CONTACTO_CERTIFICACION = {
                            XPERSONA_JURIDICA: item.XPERSONAJURIDICA,
                            XID_CONTACTO: item.XID_CONTACTO,
                            XCARGO: item.XCARGO
                        }

                        l_Contactos.push(T_GENM_CONTACTO_CERTIFICACION);
                    })

                    console.log(o_GEND_PROCESO_CERTIFICACION);
                    console.log(objDataRapAjax);
                    console.log(objDataHabilitacionAjax);
                    console.log(l_Contactos);

                    $.ajax({
                        datatype: 'json',
                        contentType: "application/json",
                        url: '/PreSolicitud/UpdateInicioProceso',
                        type: 'POST',
                        data: JSON.stringify({ oProcesoCertificacion: o_GEND_PROCESO_CERTIFICACION, objDataRap: objDataRapAjax, objDatahabilitacion: objDataHabilitacionAjax, l_Contactos: l_Contactos }),
                        beforeSend: function () {
                            bloquoteObject();
                        },
                        success: function (data) {
                            console.log(data);
                            if (!data.rpta) {
                                errorAddModelo("divErrorInicioProceso", "ulListaErrorInicioProceso", data.errores);
                                desbloqObject();
                            } else {
                                $("#contenedor").modal('hide');

                                CargaBandejaInicioCerti();
                            }
                            desbloqObject();
                        }
                    }).fail(function (jqxhr, textStatus, error) {
                        var err = textStatus + ', ' + error;
                        console.log("Request Failed: " + err);
                        desbloqObject();
                    });


                    /*FIN*/
                }

            }
        });
    });




    var ProcesoCertificacion = $("#XID_PROCESO_CERTIFICACION").val().trim();
    if (ProcesoCertificacion != "") {
        console.log("editar");
        $("#div_Contactos").show();
        cargarGridInfractoresLoad(ProcesoCertificacion);
        $("#XRAP").data("kendoMultiSelect").value($("#XRAP_ID").val().split(","));
        $("#XHABILITACION").data("kendoMultiSelect").value($("#XHABILITACION_ID").val().split(","));
        $("#XGIRO").data("kendoComboBox").readonly(true);

        var Count_Row = $("#GridContactos").data("kendoGrid").dataSource.data().length
        var msms = Count_Row + ' Contactos Responsables';
        $("#lblCantContactos").html(msms);
    }



    var maxLength = 250;
    $('#OBSERVACION_PROCESO').keyup(function () {
        var length = $(this).val().length;
        var length = maxLength - length;
        $('#chars').text(length + ' caracteres restantes');
    });

    

});


function validaCertificacion() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    var lRap = $("#XRAP").data('kendoMultiSelect');
    var FechaInicial = isDate($("#FEC_INICIO_PROCESO").val());
    var seccionSubclasificacion = $("#seccionSubclasificacion").is(":visible");
    var seccionMatricula = $("#seccionMatriculaAeronave").is(":visible");

    if ($("#XID_PERSONA_JURIDICA").val().trim().length == 0 || $("#XID_PERSONA_JURIDICA").val() == null)
    {
        flg = false;
        $('#RAZON_SOCIAL').parents("span").addClass("valError");
        objData.push({ "RAZON_SOCIAL": [{ ErrorMessage: "Debe Seleccionar un Solicitante" }] })
    }    
    else {
        var gridContactos = $("#GridContactos").data("kendoGrid").dataSource.data();
        if (gridContactos.length == 0)
        {
            flg = false;
            objData.push({ "GridContactos": [{ ErrorMessage: "Debe adicionar por lo menos un contacto" }] })
        }
    }
    if ($("#XID_TUPA").data("kendoComboBox").value() == null || $("#XID_TUPA").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="XID_TUPA_listbox"]').parents("span").addClass("valError");
        objData.push({ "XID_TUPA": [{ ErrorMessage: "Debe seleccionar un TUPA" }] })
    }
    if ($("#XGIRO").data("kendoComboBox").value() == null || $("#XGIRO").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="XGIRO_listbox"]').parents("span").addClass("valError");
        objData.push({ "XGIRO": [{ ErrorMessage: "Debe seleccionar el Giro" }] })
    }
    if (lRap.value().length == 0) {
        flg = false;
        $('[aria-owns="XRAP_taglist XRAP_listbox"]').parents(".k-multiselect-wrap").addClass("valError");
        objData.push({ "XRAP": [{ ErrorMessage: "Debe Seleccionar la RAP" }] })
    }
    if (FechaInicial == false) {
        flg = false;
        $('[aria-owns="FEC_INICIO_PROCESO_dateview"]').parents("span").addClass("valError");
        objData.push({ "FEC_INICIO_PROCESO": [{ ErrorMessage: "Debe ingresar una Fecha Inicial Valida" }] })
    }
    if (seccionSubclasificacion) {
        if ($("#XID_SUBCLASIFICA_CERT_GIRO").data("kendoComboBox").value() == null || $("#XID_SUBCLASIFICA_CERT_GIRO").data("kendoComboBox").value() == "") {
            flg = false;
            $('[aria-owns="XID_SUBCLASIFICA_CERT_GIRO_listbox"]').parents("span").addClass("valError");
            objData.push({ "XID_SUBCLASIFICA_CERT_GIRO": [{ ErrorMessage: "Debe ingresar una subclasificación" }] })
        }
    }  
    if (seccionMatricula) {
        if ($("#MATRICULA_AERONAVE").val() == null || $("#MATRICULA_AERONAVE").val() == "") {
            flg = false;
            $('[aria-owns="MATRICULA_AERONAVE_dateview"]').parents("span").addClass("valError");
            objData.push({ "MATRICULA_AERONAVE": [{ ErrorMessage: "Debe ingresar una matrícula de aeronave" }] })
        }
    }  
    if (flg) {
        $("#divErrorInicioProceso").hide();
    }
    else {
        $("#divErrorInicioProceso").html('<strong>No se puede grabar</strong><ul id="ulListaErrorInicioProceso"></ul>');
        errorAddJS("divErrorInicioProceso", "ulListaErrorInicioProceso", objData)
    }
    return flg;
}

function cargarGridInfractoresLoad(ProcesoCertificacion) {
    $("#GridContactos").html('');

    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                type: "POST",
                url: "/PreSolicitud/ListarContactosProceso",
                contentType: "application/json",
                dataType: 'json'
            },
            parameterMap: function (options, operation) {
                return JSON.stringify({ objProcesoCertificacion: ProcesoCertificacion, page: options.page, pageSize: options.pageSize });
            }
        },
        schema: {
            data: "l_GEND_CONTATO_PROCESO",
            total: "pageSize",
            type: 'json',
            model: {
                fields: {
                    XPERSONAJURIDICA: { type: "string" },
                    XID_CONTACTO: { type: "string" },
                    NOMBRE_CONTACTO: { type: "string" },
                    XCARGO: { type: "string" },
                    CARGO: { type: "string" }
                }
            }
        },
        pageSize: 10,
        serverPaging: true,
        serverFiltering: true,
        serverSorting: true
    });

    $("#GridContactos").kendoGrid({
        dataSource: dataSource,
        scrollable: true,
        pageable: false,
        selectable: "simple",
        columns: [
            {
                field: "XPERSONAJURIDICA",
                title: "XPERSONAJURIDICA",
                hidden: true
            }, {
                field: "XID_CONTACTO",
                title: "XID_CONTACTO",
                hidden: true
            }, {
                field: "NOMBRE_CONTACTO",
                title: "<div style='text-align:center;'><strong>NOMBRE CONTACTO</strong></div>",
                width: 220
            }, {
                field: "XCARGO",
                title: "XCARGO",
                hidden: true
            }, {
                field: "CARGO",
                title: "<div style='text-align:center;'><strong>CARGO</strong></div>",
                width: 230
            }
        ],
        dataBound: function (e) {
            var Count_Row = $("#GridContactos").data("kendoGrid").dataSource.data().length;
            $("#lblCantContactos").html(Count_Row + " Contactos Responsables");
        }
    }).data("kendoGrid");
}

function cargarGridInfractores() {
    $("#GridContactos").html('');

    var dataSource = null;

    $("#GridContactos").kendoGrid({

        dataSource: dataSource,
        scrollable: true,
        pageable: false,
        selectable: "simple",
        columns: [
            {
                field: "XPERSONAJURIDICA",
                title: "XPERSONAJURIDICA",
                hidden: true
            }, {
                field: "XID_CONTACTO",
                title: "XID_CONTACTO",
                hidden: true
            }, {
                field: "NOMBRE_CONTACTO",
                title: "<div style='text-align:center;'><strong>NOMBRE CONTACTO</strong></div>",
                width: 220
            }, {
                field: "XCARGO",
                title: "XCARGO",
                hidden: true
            }, {
                field: "CARGO",
                title: "<div style='text-align:center;'><strong>CARGO</strong></div>",
                width: 230
            }
        ]
    }).data("kendoGrid");

}

function DisabledContactos() {
    cargarGridInfractores();
    $("#txtcontacto").val('');
    $("#div_Contactos").hide();

    var lRap = [];
    var multiselect = $("#XRAP").data("kendoMultiSelect");
    multiselect.setDataSource(lRap);

    var lHabilitacion = [];
    var multiselect = $("#XHABILITACION").data("kendoMultiSelect");
    multiselect.setDataSource(lHabilitacion);

}


function EnabledContactos() {
    $("#div_Contactos").show();
    cargarGridInfractores();
    $("#txtcontacto").val('');
    $("#txtcontacto").focus();

    var Count_Row = $("#GridContactos").data("kendoGrid").dataSource.data().length
    var msms = Count_Row + ' Contactos Responsables';

    $("#lblCantContactos").html(msms);

}


function EvaluaConincidencias(xcontacto) {

    var objData = [];
    var flg = true;

    var gridContactos = $("#GridContactos").data("kendoGrid").dataSource.data();
    var dato = '';
    var cont = 0;
    $.each(gridContactos, function (index, item) {
        dato = item.XID_CONTACTO;
        if (xcontacto == dato) cont++;
    });

    if (cont > 0) {
        bootbox.alert("El contacto ya se encuentra registro en el proceso");
        $("#txtcontacto").val('');
        $("#txtcontacto").focus();
        flg = false;
    };

    return flg;
}

$("#XID_TUPA").css("width", "100%").kendoComboBox({
    filter: "contains"
});

