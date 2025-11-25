$(document).ready(function () {
    if ($("#XID_OFICIO_INSPECCION").val().trim() == "") {
        $("#btnVistaPreviaOfico").hide();
    }
    else {
        $("#btnVistaPreviaOfico").show();
    }

    if ($("#XTIPO_OFICIO").val().trim() == "REITERATIVO") {
        $("#ID_OFICIO_REFERENCIA").kendoMultiSelect({
            dataTextField: "text",
            dataValueField: "value",
            filter: "contains"
        });

        $("#ID_OFICIO_REFERENCIA").data("kendoMultiSelect").value("");
    }

    $("#XID_FIRMA_OFICIO").css({ "width": "100%", "height": "auto" }).kendoComboBox({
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

    $("#XID_CARGO_FIRMA").css({ "width": "100%", "height": "auto" }).kendoComboBox({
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


    $("#XID_ACRONIMO_OFICIO").kendoComboBox({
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

            }
        },
    });

    $("#XCONTACTO").kendoMultiSelect({
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains"
    });

    $("#XID_CONTACTO").kendoComboBox({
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
                console.log($("#XID_CONTACTO").data("kendoComboBox").value());
                if ($.trim($("#XID_CONTACTO").data("kendoComboBox").value()) != "" && $("#XID_CONTACTO").data("kendoComboBox").value() != null) {
                    $.ajax({
                        datatype: 'json',
                        url: '/Reiterativo/datoContacto',
                        type: 'POST',
                        contentType: "application/json",
                        data: JSON.stringify({
                            XPERSONAJURIDICA: $("#CT_GENM_ACTIVIDAD_DS_XID_PERSONA_JURIDICA").val(),
                            XCONTACTO: $.trim($("#XID_CONTACTO").data("kendoComboBox").value())

                        }),
                        beforeSend: function () {
                            bloquoteObject();
                        },
                        success: function (data) {

                            //console.log(data.l_Genm_Contacto);
                            var l_Genm_Contacto = data.l_Genm_Contacto;

                            var lContacto = [];
                            $.each(l_Genm_Contacto, function (index, value) {
                                var oContacto = {
                                    value: value.XCONTACTO,
                                    text: value.NOMBRE_COMPLETO
                                }
                                lContacto.push(oContacto);
                            });
                            var multiselect = $("#XCONTACTO").data("kendoMultiSelect");
                            multiselect.setDataSource(lContacto);
                            multiselect.value([]);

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



    $("#XID_TRABAJADOR").kendoMultiSelect({
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains"
    });
    //$("#XID_TRABAJADOR").data("kendoMultiSelect").value("");

    $("#FECHA_OFICIO").kendoDatePicker();
    oficio = $("#XID_OFICIO_INSPECCION").val().trim();

    if (oficio == "") {
        $("#FECHA_OFICIO").val('');
        $("#btnValidarOficio").hide();
    } else {
        $("#btnValidarOficio").show();
        if ($("#XFLG_VALIDAR").val() == "1") {
            $("#btnRegistroOficio").hide();
            $("#btnValidarOficio").hide();
        }

    }

    $("#NUMERO_OFICIO").toggleEnable();
    $("#NUMERO_OFICIO").autoNumeric('init', { vMin: 0, vMax: 9999999999999999999999999, aSep: '' });


    $("#btnRegistroOficio").bind("click", function () {
        GuardarOficio();
    });

    $("#btnValidarOficio").bind("click", function () {
        ValidarInspeccion();
    });

    $("#btnVistaPreviaOfico").bind("click", function () {
        //VistaPrevia();
        VistaPreviaWordBase();

    });

    $("#btnRegContacto").bind("click", function () {
        RegistrarContacto();
    });

});

function RegistrarContacto() {
    console.log($("#FLG_ASOCIADO").val());
    var flg_asociado = $("#FLG_ASOCIADO").val();
    var url = "/Contacto/Contacto";
    if (flg_asociado == "0") {
        var seccionModal = ".seccionModal4";
        var seccionContenedor = ".contenedor4";
    } else {
        var seccionModal = ".seccionModal3";
        var seccionContenedor = ".contenedor3";
    }


    var divModal = "";
    var divContenedor = "";

    seccionModal = ($.trim(divModal).length > 0) ? "#" + divModal : seccionModal;
    seccionContenedor = ($.trim(divContenedor).length > 0) ? "#" + divContenedor : seccionContenedor;

    $.ajax({
        url: url + '?Contacto=' + " " + '&Id_Persona_juridica=' + $("#CT_GENM_ACTIVIDAD_DS_XID_PERSONA_JURIDICA").val() + '&FLG_RESULT=' + "true",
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

function VistaPrevia() {
    if ($("#XID_OFICIO_INSPECCION").val().trim().length > 0) {
        modalAjaxReporte("/OficioInspeccion/VerOficioReporte", { XID_OFICIO_INSPECCION: $("#XID_OFICIO_INSPECCION").val(), XID_TIPO_INSPECCION: $("#XID_TIPO_INSPECCION").val() });
    }
    else {
        bootbox.alert("No hay oficio guardado");
    }
}

function VistaPreviaWordBase() {
    
    if ($("#XID_OFICIO_INSPECCION").val().trim().length > 0) {

        if ($("#TIPO_REPORTE").val() == "") {

            bootbox.alert("Debe seleccionar un tipo de reporte");

        } else {

            var strRuta = "/OficioWord/ExportToWord?"
            strRuta += "XID_OFICIO_INSPECCION=" + $("#XID_OFICIO_INSPECCION").val();
            strRuta += "&XID_TIPO_INSPECCION=" + $("#XID_TIPO_INSPECCION").val();
            strRuta += "&TIPO_REPORTE=" + $("#TIPO_REPORTE").val();
            strRuta += "&XID_TIPO_ACTIVIDAD_DS=" + 0;
            console.log(strRuta);
            window.open(strRuta);

        }
    }
    else {
        bootbox.alert("No hay oficio guardado");
    }
}

function VistaPreviaWordBase___() {
    if ($("#XID_OFICIO_INSPECCION").val().trim().length > 0) {

        if ($("#TIPO_REPORTE").val() == "") {

            bootbox.alert("Debe seleccionar un tipo de reporte");

        } else {

            modalAjaxReporte("/OficioWord/VerOficioReportePV", { XID_OFICIO_INSPECCION: $("#XID_OFICIO_INSPECCION").val(), XID_TIPO_INSPECCION: $("#XID_TIPO_INSPECCION").val(), TIPO_REPORTE: $("#TIPO_REPORTE").val() });

            /*

            $.ajax({
                datatype: 'json',
                url: '/OficioWord/VerDocumentoOficioBase',
                type: 'POST',
                contentType: "application/json",
                data: JSON.stringify({
                    XID_OFICIO_INSPECCION: $("#XID_OFICIO_INSPECCION").val(),
                    TIPO_REPORTE: $("#TIPO_REPORTE").val(),
                    XID_TIPO_INSPECCION: $("#XID_TIPO_INSPECCION").val()
                }),
                beforeSend: function () {
                    bloquoteObject();
                },
                success: function (data) {

                    if (!data.rpta) {
                        bootbox.alert(data.error_mensaje);
                    } else {

                        modalAjaxReporte("/OficioWord/VerOficioReporte", { RUTA_REPORTE: data.beReporte });

                    }
                    desbloqObject();
                }
            }).fail(function (jqxhr, textStatus, error) {
                var err = textStatus + ', ' + error;
                desbloqObject();
            });
            */
        }
    }
    else {
        bootbox.alert("No hay oficio guardado");
    }
}


function GuardarOficio() {
    $("#FLG_GENOFICIO").val('0');

    if ($("#XTIPO_OFICIO").val() == "OFICIO") {
        if (validaOficio()) {
            bootbox.confirm("¿Desea grabar el oficio?", function (res) {
                if (res) {
                    var KDPFECHA_OFICIO = $("#FECHA_OFICIO").data("kendoDatePicker");
                    var FECHA_OFICIO = new Date(1999, 1, 1);
                    FECHA_OFICIO = KDPFECHA_OFICIO.value();

                    //var KDPFECHA_INSPECCION = $("#FECHA_INSPECCION").data("kendoDatePicker");
                    //var FECHA_INSPECCION = new Date(1999, 1, 1);
                    //FECHA_INSPECCION = KDPFECHA_INSPECCION.value();

                    var oOficio = {
                        XID_OFICIO_INSPECCION: $("#XID_OFICIO_INSPECCION").val(),
                        XID_ACRONIMO_OFICIO: $("#XID_ACRONIMO_OFICIO").val(),
                        XID_PERSONA_JURIDICA: $("#CT_GENM_ACTIVIDAD_DS_XID_PERSONA_JURIDICA").val(),
                        XID_CONTACTO: $("#XID_CONTACTO").val(),
                        XID_INSPECTOR: $("#XID_INSPECTOR_OFICIO").val(),
                        XID_DIRECCION_COORDINACION: $("#XID_DIRECCION_COORDINACION").val(),
                        XID_COORDINACION_TECNICA: $("#XID_COORDINACION_TECNICA").val(),
                        NUMERO_OFICIO: $("#NUMERO_OFICIO").val(),
                        //FECHA_INSPECCION: FECHA_INSPECCION,
                        FECHA_OFICIO: FECHA_OFICIO,
                        CONSIDERACION_1: $("#CONSIDERACION_1").val(),
                        CONSIDERACION_2: $("#CONSIDERACION_2").val(),
                        CONCLUSION_1: $("#CONCLUSION_1").val(),
                        CONCLUSION_2: $("#CONCLUSION_2").val(),
                        CONCLUSION_3: $("#CONCLUSION_3").val(),
                        DESCRIPCION_CARGO: $("#DESCRIPCION_CARGO").val(),
                        SIGLAS_OFICIO: $("#SIGLAS_OFICIO").val(),
                        COMENTARIOS: $("#COMENTARIOS").val(),
                        REFERENCIA_1: $("#REFERENCIA_1").val(),
                        REFERENCIA_2: $("#REFERENCIA_2").val(),
                        REFERENCIA_3: $("#REFERENCIA_3").val(),
                        REFERENCIA_4: $("#REFERENCIA_4").val(),
                        REFERENCIA_5: $("#REFERENCIA_5").val(),
                        REFERENCIA_6: $("#REFERENCIA_6").val(),
                        COPIA_1: $("#COPIA_1").val(),
                        COPIA_2: $("#COPIA_2").val(),
                        COPIA_3: $("#COPIA_3").val(),
                        COPIA_4: $("#COPIA_4").val(),
                        COPIA_5: $("#COPIA_5").val(),
                        FLG_FECHA_DOC: $('input[name=FLG_FECHA_DOC]:checked').val(),
                        XID_INSPECCION: $("#XINSPECCION").val(),
                        XID_DIRECTOR: $("#XID_DIRECTOR").val(),
                        XID_INSPECCION_BASE: $("#CT_GENM_INSPECCION_BASE_XID_INSPECCION_BASE").val(),
                        XID_FIRMA_OFICIO: $("#XID_FIRMA_OFICIO option:selected").val(),
                        DIRECCION_OFICIO: $("#DIRECCION_OFICIO").val(),
                        XID_CARGO_FIRMA: $("#XID_CARGO_FIRMA option:selected").val()
                    };

                    var lReferencia = $("#XCONTACTO").data('kendoMultiSelect');
                    var objDataReferenciajax = [];
                    $.each(lReferencia.value(), function (index, value) {
                        var oReferencia = {
                            XCONTACTO: value
                        }
                        objDataReferenciajax.push(oReferencia);
                    });

                    var lTrabajador = $("#XID_TRABAJADOR").data('kendoMultiSelect');
                    var objDataTrabajadorajax = [];
                    $.each(lTrabajador.value(), function (index, value) {
                        var oTrabajador = {
                            XID_TRABAJADOR: value
                        }
                        objDataTrabajadorajax.push(oTrabajador);
                    });

                    $.ajax({
                        datatype: 'json',
                        contentType: "application/json",
                        url: '/OficioInspeccion/SaveOficioBase',
                        type: 'POST',
                        async: false,
                        data: JSON.stringify({ oOficio: oOficio, objDataReferencia: objDataReferenciajax, objDataTrabajador: objDataTrabajadorajax }),
                        beforeSend: function () {
                            bloquoteObject();
                        },
                        success: function (data) {
                            console.log(data);
                            if (!data.rpta) {
                                errorAddModelo("divErrorOficio", "ulListaOficio", data.errores);
                                desbloqObject();
                            } else {

                                $("#XOFICIO_INSPEC").val(data.Oficio_Inspeccion);
                                $("#FLG_GENOFICIO").val('1');

                                //VistaPreviawordBasePV(data.Oficio_Inspeccion, $("#XID_TIPO_INSPECCION").val());
                                /*
                                bootbox.alert("Se registro el Oficio!!");
                                $("#contenedor2").modal('hide');
                                $("#btnVerOficios").show();
                                $("#btnReiterativo").show();
                                $("#btnLevantar").show();
                                $("#btnExtension").show();
                                $("#btnVerDocumentos").show();
                                $("[data-dismiss=modal]").trigger({ type: "click" });
                                cargarGridInspeccionBase();
                                */
                            }
                            desbloqObject();
                        }
                    }).fail(function (jqxhr, textStatus, error) {
                        var err = textStatus + ', ' + error;
                        console.log("Request Failed: " + err);
                        desbloqObject();
                    });

                    if ($("#FLG_GENOFICIO").val() == '1')
                    {
                        $.ajax({
                            datatype: 'json',
                            url: '/OficioWord/VerDocumentoOficioReiterativoBase',
                            type: 'POST',
                            contentType: "application/json",
                            data: JSON.stringify({
                                XID_OFICIO_INSPECCION: $("#XOFICIO_INSPEC").val(),
                                TIPO_REPORTE: "1,2",
                                XID_TIPO_INSPECCION: $("#XID_TIPO_INSPECCION").val(),
                                XID_TIPO_ACTIVIDAD_DS: "0"
                            }),
                            beforeSend: function () {
                                bloquoteObject();
                            },
                            success: function (data) {

                                if (!data.rpta) {
                                    bootbox.alert(data.error_mensaje);

                                } else {
                                    bootbox.alert("Se registro el Oficio!!");
                                    $("#contenedor2").modal('hide');
                                    $("#btnVerOficios").show();
                                    $("#btnReiterativo").show();
                                    $("#btnLevantar").show();
                                    $("#btnExtension").show();
                                    $("#btnVerDocumentos").show();
                                    $("[data-dismiss=modal]").trigger({ type: "click" });
                                    cargarGridInspeccionBase();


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

    } else if ($("#XTIPO_OFICIO").val() == "REITERATIVO") {
        $("#FLG_GENOFICIO_REITERATIVO").val('0');
        if (validaOficio()) {
            bootbox.confirm("¿Desea grabar el oficio?", function (res) {
                if (res) {
                    var KDPFECHA_OFICIO = $("#FECHA_OFICIO").data("kendoDatePicker");
                    var FECHA_OFICIO = new Date(1999, 1, 1);
                    FECHA_OFICIO = KDPFECHA_OFICIO.value();

                    //var KDPFECHA_INSPECCION = $("#FECHA_INSPECCION").data("kendoDatePicker");
                    //var FECHA_INSPECCION = new Date(1999, 1, 1);
                    //FECHA_INSPECCION = KDPFECHA_INSPECCION.value();

                    var oOficio = {
                        XID_OFICIO_INSPECCION: $("#XID_OFICIO_INSPECCION").val(),
                        XID_ACRONIMO_OFICIO: $("#XID_ACRONIMO_OFICIO").val(),
                        XID_PERSONA_JURIDICA: $("#CT_GENM_ACTIVIDAD_DS_XID_PERSONA_JURIDICA").val(),
                        XID_CONTACTO: $("#XID_CONTACTO").val(),
                        XID_INSPECTOR: $("#XID_INSPECTOR_OFICIO").val(),
                        XID_DIRECCION_COORDINACION: $("#XID_DIRECCION_COORDINACION").val(),
                        XID_COORDINACION_TECNICA: $("#XID_COORDINACION_TECNICA").val(),
                        NUMERO_OFICIO: $("#NUMERO_OFICIO").val(),
                        //FECHA_INSPECCION: FECHA_INSPECCION,
                        FECHA_OFICIO: FECHA_OFICIO,
                        //XID_OFICIO_REFERENCIA: $("#XID_OFICIO_REFERENCIA").val(),
                        CONSIDERACION_1: $("#CONSIDERACION_1").val(),
                        CONSIDERACION_2: $("#CONSIDERACION_2").val(),
                        CONCLUSION_1: $("#CONCLUSION_1").val(),
                        CONCLUSION_2: $("#CONCLUSION_2").val(),
                        CONCLUSION_3: $("#CONCLUSION_3").val(),
                        DESCRIPCION_CARGO: $("#DESCRIPCION_CARGO").val(),
                        SIGLAS_OFICIO: $("#SIGLAS_OFICIO").val(),
                        COMENTARIOS: $("#COMENTARIOS").val(),
                        REFERENCIA_1: $("#REFERENCIA_1").val(),
                        REFERENCIA_2: $("#REFERENCIA_2").val(),
                        REFERENCIA_3: $("#REFERENCIA_3").val(),
                        REFERENCIA_4: $("#REFERENCIA_4").val(),
                        REFERENCIA_5: $("#REFERENCIA_5").val(),
                        REFERENCIA_6: $("#REFERENCIA_6").val(),
                        COPIA_1: $("#COPIA_1").val(),
                        COPIA_2: $("#COPIA_2").val(),
                        COPIA_3: $("#COPIA_3").val(),
                        COPIA_4: $("#COPIA_4").val(),
                        COPIA_5: $("#COPIA_5").val(),
                        FLG_SATISFACTORIA: $('input[name=FLG_FECHA_DOC]:checked').val(),
                        XID_INSPECCION: $("#XINSPECCION").val(),
                        XID_DIRECTOR: $("#XID_DIRECTOR").val(),
                        XID_INSPECCION_BASE: $("#CT_GENM_INSPECCION_BASE_XID_INSPECCION_BASE").val(),
                        XID_FIRMA_OFICIO: $("#XID_FIRMA_OFICIO option:selected").val(),
                        DIRECCION_OFICIO: $("#DIRECCION_OFICIO").val(),
                        XID_CARGO_FIRMA: $("#XID_CARGO_FIRMA option:selected").val()
                    };

                    var lOficios = $("#ID_OFICIO_REFERENCIA").data('kendoMultiSelect');
                    var objDataReiterativoajax = [];
                    $.each(lOficios.value(), function (index, value) {
                        var oDataOficio = {
                            ID_OFICIO_REFERENCIA: value
                        }
                        objDataReiterativoajax.push(oDataOficio);
                    });

                    var lReferencia = $("#XCONTACTO").data('kendoMultiSelect');
                    var objDataReferenciajax = [];
                    $.each(lReferencia.value(), function (index, value) {
                        var oReferencia = {
                            XCONTACTO: value
                        }
                        objDataReferenciajax.push(oReferencia);
                    });

                    var lTrabajador = $("#XID_TRABAJADOR").data('kendoMultiSelect');
                    var objDataTrabajadorajax = [];
                    $.each(lTrabajador.value(), function (index, value) {
                        var oTrabajador = {
                            XID_TRABAJADOR: value
                        }
                        objDataTrabajadorajax.push(oTrabajador);
                    });


                    $.ajax({
                        datatype: 'json',
                        contentType: "application/json",
                        url: '/Reiterativo/SaveOficioBase',
                        type: 'POST',
                        data: JSON.stringify({ oOficio: oOficio, objDataReiterativo: objDataReiterativoajax, objDataReferencia: objDataReferenciajax, objDataTrabajador: objDataTrabajadorajax }),
                        beforeSend: function () {
                            bloquoteObject();
                        },
                        success: function (data) {
                            console.log(data);
                            if (!data.rpta) {
                                errorAddModelo("divErrorOficio", "ulListaOficio", data.errores);
                                desbloqObject();
                            } else {
                                $("#XOFICIO_INSPEC_REITE").val(data.Oficio_Inspeccion);
                                $("#FLG_GENOFICIO_REITERATIVO").val('1');

                                //VistaPreviawordReiterativoBase(data.Oficio_Inspeccion, $("#XID_TIPO_INSPECCION").val());

                                /*
                                //bootbox.alert("Se registro el Oficio!!");
                                $("#contenedor2").modal('hide');
                                $("#btnReiterativo").show();
                                $("#btnLevantar").show();
                                $("#btnExtension").show();
                                $("[data-dismiss=modal]").trigger({ type: "click" });
                                cargarGridInspeccionBase();
                                */
                            }
                            desbloqObject();
                        }
                    }).fail(function (jqxhr, textStatus, error) {
                        var err = textStatus + ', ' + error;
                        console.log("Request Failed: " + err);
                        desbloqObject();
                    });


                    if ($("#FLG_GENOFICIO_REITERATIVO").val() == '1')
                    {
                        $.ajax({
                            datatype: 'json',
                            url: '/OficioWord/VerDocumentoOficioReiterativoBase',
                            type: 'POST',
                            contentType: "application/json",
                            data: JSON.stringify({
                                XID_OFICIO_INSPECCION: $("#XOFICIO_INSPEC_REITE").val(),
                                TIPO_REPORTE: "1,2",
                                XID_TIPO_INSPECCION: $("#XID_TIPO_INSPECCION").val(),
                                XID_TIPO_ACTIVIDAD_DS: "0"
                            }),
                            beforeSend: function () {
                                bloquoteObject();
                            },
                            success: function (data) {

                                if (!data.rpta) {
                                    bootbox.alert(data.error_mensaje);

                                } else {
                                    bootbox.alert("Se registro el Oficio!");
                                    $("#contenedor2").modal('hide');
                                    $("#btnReiterativo").show();
                                    $("#btnLevantar").show();
                                    $("#btnExtension").show();
                                    $("[data-dismiss=modal]").trigger({ type: "click" });
                                    cargarGridInspeccionBase();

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
    }

}


function VistaPreviawordBasePV(XID_OFICIO_INSPECCION, XID_TIPO_INSPECCION) {

    console.log(XID_OFICIO_INSPECCION);
    console.log(XID_TIPO_INSPECCION);

    $.ajax({
        datatype: 'json',
        url: '/OficioWord/VerDocumentoOficioReiterativoBase',
        type: 'POST',
        contentType: "application/json",
        data: JSON.stringify({
            XID_OFICIO_INSPECCION: XID_OFICIO_INSPECCION,
            TIPO_REPORTE: "1,2",
            XID_TIPO_INSPECCION: XID_TIPO_INSPECCION,
            XID_TIPO_ACTIVIDAD_DS: "0"
        }),
        beforeSend: function () {
            bloquoteObject();
        },
        success: function (data) {

            if (!data.rpta) {
                bootbox.alert(data.error_mensaje);

            } else {
                bootbox.alert("Se registro el Oficio!!");
                $("#contenedor2").modal('hide');
                $("#btnVerOficios").show();
                $("#btnReiterativo").show();
                $("#btnLevantar").show();
                $("#btnExtension").show();
                $("#btnVerDocumentos").show();
                $("[data-dismiss=modal]").trigger({ type: "click" });
                cargarGridInspeccionBase();
                

            }
            desbloqObject();
        }
    }).fail(function (jqxhr, textStatus, error) {
        var err = textStatus + ', ' + error;
        desbloqObject();
    });


}

function VistaPreviawordReiterativoBase(XID_OFICIO_INSPECCION, XID_TIPO_INSPECCION) {

    console.log(XID_OFICIO_INSPECCION);
    console.log(XID_TIPO_INSPECCION);

    $.ajax({
        datatype: 'json',
        url: '/OficioWord/VerDocumentoOficioReiterativoBase',
        type: 'POST',
        contentType: "application/json",
        data: JSON.stringify({
            XID_OFICIO_INSPECCION: XID_OFICIO_INSPECCION,
            TIPO_REPORTE: "1,2",
            XID_TIPO_INSPECCION: XID_TIPO_INSPECCION,
            XID_TIPO_ACTIVIDAD_DS: "0"
        }),
        beforeSend: function () {
            bloquoteObject();
        },
        success: function (data) {

            if (!data.rpta) {
                bootbox.alert(data.error_mensaje);
                
            } else {
                bootbox.alert("Se registro el Oficio!");
                $("#contenedor2").modal('hide');
                $("#btnReiterativo").show();
                $("#btnLevantar").show();
                $("#btnExtension").show();
                $("[data-dismiss=modal]").trigger({ type: "click" });
                cargarGridInspeccionBase();
                
            }
            desbloqObject();
        }
    }).fail(function (jqxhr, textStatus, error) {
        var err = textStatus + ', ' + error;
        desbloqObject();
    });


}

function ValidarInspeccion() {
    bootbox.confirm("¿Desea Validar el oficio?", function (res) {
        if (res) {
            $.ajax({
                datatype: 'json',
                contentType: "application/json",
                url: '/OficioInspeccion/ActualizarFlgValidar',
                type: 'POST',
                async: false,
                data: JSON.stringify({ Inspeccion_Base: $("#CT_GENM_INSPECCION_BASE_XID_INSPECCION_BASE").val() }),
                beforeSend: function () {
                    bloquoteObject();
                },
                success: function (data) {
                    console.log(data);
                    if (!data.rpta) {
                        errorAddModelo("divErrorOficio", "ulListaOficio", data.errores);
                        desbloqObject();
                    } else {
                        
                        //VistaPreviaWordOficioValidar($("#XID_OFICIO_INSPECCION").val(), $("#XID_TIPO_INSPECCION").val());

                        /*
                        bootbox.alert("Valido correctamente el Oficio!");
                        $("#XFLG_VALIDAR").val("1");
                        $("#contenedor2").modal('hide');
                        $("#btnRegistroOficio").removeAttr("disabled").attr("disabled", "disabled");
                        $("[data-dismiss=modal]").trigger({ type: "click" });
                        cargarGridInspeccionBase();
                        //ValidarInspeccionControles();
                        */
                    }
                    desbloqObject();
                }
            }).fail(function (jqxhr, textStatus, error) {
                var err = textStatus + ', ' + error;
                console.log("Request Failed: " + err);
                desbloqObject();
            });


            $.ajax({
                datatype: 'json',
                url: '/OficioWord/VerDocumentoOficioReiterativoBase',
                type: 'POST',
                contentType: "application/json",
                data: JSON.stringify({
                    XID_OFICIO_INSPECCION: $("#XID_OFICIO_INSPECCION").val(),
                    TIPO_REPORTE: "1,2",
                    XID_TIPO_INSPECCION: $("#XID_TIPO_INSPECCION").val(),
                    XID_TIPO_ACTIVIDAD_DS: "0"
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
                        $("#contenedor2").modal('hide');
                        $("#btnRegistroOficio").removeAttr("disabled").attr("disabled", "disabled");
                        $("[data-dismiss=modal]").trigger({ type: "click" });
                        cargarGridInspeccionBase();

                    }
                    desbloqObject();
                }
            }).fail(function (jqxhr, textStatus, error) {
                var err = textStatus + ', ' + error;
                desbloqObject();
            });

        }
    });
}

function VistaPreviaWordOficioValidar(XID_OFICIO_INSPECCION, XID_TIPO_INSPECCION) {

    console.log(XID_OFICIO_INSPECCION);
    console.log(XID_TIPO_INSPECCION);

    $.ajax({
        datatype: 'json',
        url: '/OficioWord/VerDocumentoOficioReiterativoBase',
        type: 'POST',
        contentType: "application/json",
        data: JSON.stringify({
            XID_OFICIO_INSPECCION: XID_OFICIO_INSPECCION,
            TIPO_REPORTE: "1,2",
            XID_TIPO_INSPECCION: XID_TIPO_INSPECCION,
            XID_TIPO_ACTIVIDAD_DS: "0"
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
                $("#contenedor2").modal('hide');
                $("#btnRegistroOficio").removeAttr("disabled").attr("disabled", "disabled");
                $("[data-dismiss=modal]").trigger({ type: "click" });
                cargarGridInspeccionBase();

            }
            desbloqObject();
        }
    }).fail(function (jqxhr, textStatus, error) {
        var err = textStatus + ', ' + error;
        desbloqObject();
    });

}

function ValidarInspeccionControles() {
    try {
        $("#btnAddDiscrepancia").hide();
        $("#btnModifyDiscrepancia").html('Ver Discrepancia');
        $("#FECHA_INSPECCION").data("kendoDatePicker").enable(false);
        $("#XDEPARTAMENTO").data("kendoComboBox").enable(false);
        $("#CT_GENM_PROVINCIA_XPROVINCIA").data("kendoComboBox").enable(false);
        $("#CT_GENM_DISTRITO_XDISTRITO").data("kendoComboBox").enable(false);
        $("#OBSERVACION").removeAttr("readonly").attr("readonly", "readonly");
        $("#CT_GENM_PAIS_XPAIS").data("kendoComboBox").enable(false);
        $("#CT_GENM_CIUDAD_XCIUDAD").data("kendoComboBox").enable(false);
        $("#XMATRICULA").data("kendoComboBox").enable(false);
        $("#CT_MAE_TIPO_LUEGAR_DS_XTIPO_LUGAR_DS").data("kendoComboBox").enable(false);
        $("#CT_MAE_AERODROMO_XAERODROMO").data("kendoComboBox").enable(false);
        $("#XAERODROMO_FIN").data("kendoComboBox").enable(false);
        $("#CT_GENM_HELIPUERTO_XHELIPUERTO").data("kendoComboBox").enable(false);
        $("#XHELIPUERTO_FIN").data("kendoComboBox").enable(false);
        $('input:radio[name=FLG_SATISFACTORIA]').removeAttr("disabled").attr("disabled", "disabled");
    }
    catch (e) {

    }
}



function validaOficio() {
    var objData = [];
    var flg = true;
    $(".valError").removeClass("valError");
    var FechaOficio = isDate($("#FECHA_OFICIO").val());

    if ($("#XID_ACRONIMO_OFICIO").val().trim() == "") {
        flg = false;
        $('[aria-owns="XID_ACRONIMO_OFICIO_listbox"]').parents("span").addClass("valError");
        objData.push({ "XID_ACRONIMO_OFICIO": [{ ErrorMessage: "Debe seleccionar un Título correcto" }] })
    }

    if ($("#XID_CONTACTO").val().trim() == "") {
        flg = false;
        $('[aria-owns="XID_CONTACTO_listbox"]').parents("span").addClass("valError");
        objData.push({ "XID_CONTACTO": [{ ErrorMessage: "Debe seleccionar una contacto a quien va dirigido " }] })
    }

    if ($("#CONSIDERACION_1").val().trim() == "") {
        flg = false;
        objData.push({ "CONSIDERACION_1": [{ ErrorMessage: "Debe ingresar la primera consideración" }] })
    }

    if ($("#CONSIDERACION_2").val().trim() == "") {
        flg = false;
        objData.push({ "CONSIDERACION_2": [{ ErrorMessage: "Debe ingresar un la segunda consideración" }] })
    }
    if (FechaOficio == false) {
        flg = false;
        $("#FECHA_OFICIO").parents("span").addClass("valError");
        objData.push({ "FECHA_OFICIO": [{ ErrorMessage: "Debe ingresar una Fecha Oficio Valida" }] })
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
    if ($("#DIRECCION_OFICIO").val().trim() == "") {
        flg = false;
        objData.push({ "DIRECCION_OFICIO": [{ ErrorMessage: "Debe ingresar una dirección" }] })
    }
    if ($("#NUMERO_OFICIO").val().trim() == "") {
        flg = false;
        objData.push({ "NUMERO_OFICIO": [{ ErrorMessage: "Debe ingresar el número de oficio" }] })
    }

    if (flg) {
        $("#divErrorOficio").hide();
    }
    else {
        $("#divErrorOficio").html('<strong>No se puede grabar</strong><ul id="ulListaOficio"></ul>');
        errorAddJS("divErrorOficio", "ulListaOficio", objData)
    }

    return flg;
}