$(document).ready(function () {

    $("#FECHA_CERTIFICADO").prop("readonly", true);

    $("#FECHA_INICIO").css({ "width": "100%", "height": "auto" }).kendoDatePicker();
    $("#FECHA_INICIO").kendoMaskedTextBox({
        mask: "00/00/0000"
    });

    $("#FECHA_CADUCIDAD").css({ "width": "100%", "height": "auto" }).kendoDatePicker();
    $("#FECHA_CADUCIDAD").kendoMaskedTextBox({
        mask: "00/00/0000"
    });

    $("#FECHA_RESOLUCION").css({ "width": "100%", "height": "auto" }).kendoDatePicker();
    $("#FECHA_RESOLUCION").kendoMaskedTextBox({
        mask: "00/00/0000"
    });

    $("#FECHA_PUBLICACION_PERUANO").css({ "width": "100%", "height": "auto" }).kendoDatePicker();
    $("#FECHA_PUBLICACION_PERUANO").kendoMaskedTextBox({
        mask: "00/00/0000"
    });

    $("#txtFecInicioAmp").css({ "width": "100%", "height": "auto" }).kendoDatePicker();
    $("#txtFecInicioAmp").kendoMaskedTextBox({
        mask: "00/00/0000"
    });

    $("#txtFecFinAmp").css({ "width": "100%", "height": "auto" }).kendoDatePicker();
    $("#txtFecFinAmp").kendoMaskedTextBox({
        mask: "00/00/0000"
    });

    $("#txtFecResoluc").css({ "width": "100%", "height": "auto" }).kendoDatePicker();
    $("#txtFecResoluc").kendoMaskedTextBox({
        mask: "00/00/0000"
    });

    $("#txtFecha_Pub_Peruano").css({ "width": "100%", "height": "auto" }).kendoDatePicker();
    $("#txtFecha_Pub_Peruano").kendoMaskedTextBox({
        mask: "00/00/0000"
    });

    $("#XTIPO_AUTORIZACION_ORIGEN").css({ "width": "100%", "height": "auto" }).kendoComboBox({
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
                if ($.trim($("#XTIPO_AUTORIZACION_ORIGEN").data("kendoComboBox").value()) != "" && $("#XTIPO_AUTORIZACION_ORIGEN").data("kendoComboBox").value() != null) {
                    $.ajax({
                        datatype: 'json',
                        url: '/Autorizacion/TipoAutorizacion',
                        type: 'POST',
                        contentType: "application/json",
                        data: JSON.stringify({
                            Tipo_Autorizacion: $.trim($("#XTIPO_AUTORIZACION_ORIGEN").data("kendoComboBox").value())
                        }),
                        beforeSend: function () {
                            bloquoteObject();
                        },
                        success: function (data) {

                                var l_Tipo_Autorizacion = data.l_Tipo_Autorizacion;
                                tipo = data.tipo;



                                var lTipoAutorizacion = [];
                                $.each(l_Tipo_Autorizacion, function (index, value) {
                                    var oAutorizacion = {
                                        value: value.XTIPO_AUTORIZACION,
                                        text: value.DESCRIPCION
                                    }
                                    lTipoAutorizacion.push(oAutorizacion);
                                });
                                $("#XTIPO_AUTORIZACION").data("kendoComboBox").value('');
                                //$("#XDISTRITO").data("kendoComboBox").value('');


                                var multiselect = $("#XTIPO_AUTORIZACION").data("kendoComboBox");
                                console.log(lTipoAutorizacion);
                                multiselect.setDataSource(lTipoAutorizacion);



                                ///-----------------

                                //data = JsonResponse.l_Tipo_Autorizacion;
                                //tipo = JsonResponse.tipo;

                                //$("#XTIPO_AUTORIZACION").find('option').remove();
                                //$('#XTIPO_AUTORIZACION').append($('<option>', {
                                //    value: '',
                                //    text: '[SELECCIONE]'
                                //}));
                                //$.each(data, function (index, value) {
                                //    $('#XTIPO_AUTORIZACION').append($('<option>', {
                                //        value: value.XTIPO_AUTORIZACION,
                                //        text: value.DESCRIPCION
                                //    }));
                                //});
                                $("#TIPO").val(tipo);
                                if (tipo == "1") {
                                    DatosOperacion();
                                } else if (tipo == "2") {
                                    DatosAutorizacion();
                                } else if (tipo = "3") {
                                    DatosVuelo();
                                }


                                ///-----------------
                                                                

                            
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

    $("#XTIPO_AUTORIZACION").css({ "width": "100%", "height": "auto" }).kendoComboBox({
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
                if ($.trim($("#XTIPO_AUTORIZACION").data("kendoComboBox").value()) != "" && $("#XTIPO_AUTORIZACION").data("kendoComboBox").value() != null) {
                    $.ajax({
                        datatype: 'json',
                        contentType: "application/json",
                        url: '/Autorizacion/TipoActividad',
                        type: 'POST',
                        data: JSON.stringify({ 
                            Id_TipoAutorizacion: $.trim($("#XTIPO_AUTORIZACION").data("kendoComboBox").value())
                            }),
                        beforeSend: function () {

                        },
                        success: function (JsonResponse) {
                            data = JsonResponse.l_TipoActividad;
                            console.log(JsonResponse.l_TipoActividad);
                            $("#XTIPO_ACTIVIDAD").html('');


                            /*$("#XRAP").find('option').remove();*/
                            var lTipoActividad = [];
                            $.each(data, function (index, value) {
                                var oTipoActividad = {
                                    value: value.XID_TIPO_ACTIVIDAD_AUTORIZAC,
                                    text: value.DESCRIPCION
                                }
                                lTipoActividad.push(oTipoActividad);
                            });

                            var multiselect = $("#XTIPO_ACTIVIDAD").data("kendoMultiSelect");
                            multiselect.setDataSource(lTipoActividad);

                            var multi = $("#XTIPO_ACTIVIDAD").data("kendoMultiSelect");
                            multi.value([]);
                        }
                    }).fail(function (jqxhr, textStatus, error) {
                        var err = textStatus + ', ' + error;
                        console.log("Request Failed: " + err);
                    });

                }
            }
        },
    });

    $("#XESTADO_AUTO_CERT").css({ "width": "100%", "height": "auto" }).kendoComboBox({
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





    $("#XTIPO_ACTIVIDAD").css({ "width": "100%", "height": "auto" }).kendoMultiSelect({
        dataTextField: "text",
        dataValueField: "value"
    });

    var Autorizacion = $("#XAUTORIZACION").val().trim();


    if (Autorizacion == "") {
        $("#FECHA_INICIO").val('');
        $("#FECHA_CADUCIDAD").val('');
        $("#FECHA_RESOLUCION").val('');
        $("#FECHA_PUBLICACION_PERUANO").val('');

        DatosAutorizacion();
        $("#divFlgAmpliacion").hide();
        $("#divgridAmpliacion").hide();
    } else {

        //alert($("#XTIPO_USUARIO").val());
        DatosMultiselect();

        if ($("#XTIPO_USUARIO").val() == "EXTERNO") {

            $("#XTIPO_AUTORIZACION_ORIGEN").data("kendoComboBox").enable(false);

            $("#XTIPO_AUTORIZACION").data("kendoComboBox").enable(false);
            $("#XESTADO_AUTO_CERT").data("kendoComboBox").enable(false);
            $("#FECHA_INICIO").data("kendoDatePicker").enable(false);
            $("#FECHA_CADUCIDAD").data("kendoDatePicker").enable(false);
            $("#FECHA_RESOLUCION").data("kendoDatePicker").enable(false);
            $("#NUMERO_PVI").removeAttr("readonly").attr("readonly", "readonly");
            $("#RESOLUCION_DIRECTORIAL").removeAttr("readonly").attr("readonly", "readonly");
            $("#FECHA_PUBLICACION_PERUANO").data("kendoDatePicker").enable(false);
            $("#DIRECCION_AUTORIZACION").removeAttr("readonly").attr("readonly", "readonly");
            $("#NOMBRE_BASE_PRINCIPAL").removeAttr("readonly").attr("readonly", "readonly");
            $("#FLG_AMPLIACION").removeAttr("disabled").attr("disabled", "disabled");
            $("#XTIPO_ACTIVIDAD").data("kendoMultiSelect").enable(false);
            //$("#XTIPO_ACTIVIDAD").removeAttr("disabled").attr("disabled", "disabled");
        }

        





        var tipo = $("#TIPO").val();
        


        if (tipo == "1") {
            DatosOperacion();
            $("#divFlgAmpliacion").hide();
            $("#divgridAmpliacion").hide();
        } else if (tipo == "2") {
            DatosAutorizacion();
            $("#divFlgAmpliacion").hide();
            $("#divgridAmpliacion").hide();
        } else if (tipo = "3") {
            DatosVuelo();

            $("#divFlgAmpliacion").show();
            if ($("#FLG_AMPLIACION").is(':checked')) {
                CargarListaAmpliacion();
                $("#divgridAmpliacion").show();
            } else {
                $("#divgridAmpliacion").hide();
            }

        }
    }

    $("#CancelarAutorizacion").click(function (e) {
        $("#contenedorModalAutorizacion").modal('hide');
    });

    $("#btnAceptarAmpliacion").click(function (e) {
        $("#modalAmpliacion").modal('show');
        $("#txtFecInicioAmp").val('');
        $("#txtFecFinAmp").val('');
        $("#txtFecResoluc").val('');
        $("#txtFecha_Pub_Peruano").val('');
    });

    $("#btnRegistroModalAmpliacion").click(function (e) {
        GuardarAmpliacion();
    });

    $("#FLG_AMPLIACION").change(function() {
        if (this.checked) {
            gridListaAmpliacion('');
            $("#divgridAmpliacion").show();
            $("#btnAceptarAmpliacion").show();
        } else {
            $("#divgridAmpliacion").hide();
            $("#btnAceptarAmpliacion").hide();
        }
    });

       
   
    $("#btnAceptar").click(function () {

    if (validaAutorizacion()) {

        bootbox.confirm("¿Desea grabar a la nueva Autorización?", function (res) {
            if (res) {
               
                var lTipoActividad = $("#XTIPO_ACTIVIDAD").data('kendoMultiSelect');
                var KDPFECHA_INICIO = $("#FECHA_INICIO").data("kendoDatePicker");
                var KDPFECHA_CADUCIDAD = $("#FECHA_CADUCIDAD").data("kendoDatePicker");
                var KDPFECHA_RESOLUCION = $("#FECHA_RESOLUCION").data("kendoDatePicker");
                var KDPFECHA_PUBLICACION = $("#FECHA_PUBLICACION_PERUANO").data("kendoDatePicker");
                var FECHA_INICIO = new Date(1999, 1, 1);
                var FECHA_CADUCIDAD = new Date(1999, 1, 1);
                var FECHA_RESOLUCION = new Date(1999, 1, 1);
                var FECHA_PUBLICACION = new Date(1999, 1, 1);

                FECHA_INICIO = KDPFECHA_INICIO.value();
                FECHA_CADUCIDAD = KDPFECHA_CADUCIDAD.value();
                FECHA_RESOLUCION = KDPFECHA_RESOLUCION.value();
                FECHA_PUBLICACION = KDPFECHA_PUBLICACION.value();

                    


                if ($("#XNACIONALIDAD").val() == "1") {
                    var direc_auto = $("#DIRECCION_AUTORIZACION").val();
                    var nom_bas = $("#NOMBRE_BASE_PRINCIPAL").val();
                } else {
                    var direc_auto = " ";
                    var nom_bas = " ";
                }


                var oAutorizacion = {
                    XAUTORIZACION: $("#XAUTORIZACION").val(),
                    XPERSONA_JURIDICA: $("#XID_PERSONA_JURIDICA").val(),
                    XNACIONALIDAD: $("#XNACIONALIDAD").val(),
                    XTIPO_AUTORIZACION_ORIGEN: $("#XTIPO_AUTORIZACION_ORIGEN").data("kendoComboBox").value(),
                    XTIPO_AUTORIZACION: $("#XTIPO_AUTORIZACION").data("kendoComboBox").value(),
                    XESTADO_AUTO_CERT: $("#XESTADO_AUTO_CERT").data("kendoComboBox").value(),
                    FECHA_INICIO: FECHA_INICIO,
                    FECHA_CADUCIDAD: FECHA_CADUCIDAD,
                    FECHA_RESOLUCION: FECHA_RESOLUCION,
                    FECHA_PUBLICACION_PERUANO : FECHA_PUBLICACION,
                    NUMERO_PVI: $("#NUMERO_PVI").val(),
                    RESOLUCION_DIRECTORIAL: $("#RESOLUCION_DIRECTORIAL").val(),
                    DIRECCION_AUTORIZACION: direc_auto,
                    NOMBRE_BASE_PRINCIPAL: nom_bas,
                    FLG_AMPLIACION: $('#FLG_AMPLIACION').is(':checked') == true ? true : false,
                    FLG_RENOVACION: $('#FLG_RENOVACION').is(':checked') == true ? true : false,
                    FLG_MODIFICACION: $('#FLG_MODIFICACION').is(':checked') == true ? true : false,
                    TXA_MODIFICACION: $("#TXA_MODIFICACION").val(),

                };

                var objDataTipoActAjax = [];
                $.each(lTipoActividad.value(), function (index, value) {
                    var oDataUtil = {
                        XID_TIPO_ACTIVIDAD_AUTORIZAC: value
                    }
                    objDataTipoActAjax.push(oDataUtil);
                });

                $.ajax({
                    datatype: 'json',
                    contentType: "application/json",
                    url: '/Autorizacion/SaveAutorizacion',
                    type: 'POST',
                    data: JSON.stringify({ oAutorizacion: oAutorizacion, objTipoactividad: objDataTipoActAjax }),
                    beforeSend: function () {
                        bloquoteObject();
                    },
                    success: function (data) {
                        console.log(data);
                        if (!data.rpta) {
                            errorAddModelo("divErrorAutorizacion", "ulListaErrorAutorizacion", data.errores);
                            desbloqObject();
                        } else {
                            window.location = data.url;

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

    });


    $("#FECHA_INICIO").blur(function () {


        if ($("#FLG_MODIFICACION").is(":checked") == false) {
            if (ValidaFechaInicial()) {
                var _fecha_inicio = $("#FECHA_INICIO").val();
                $.ajax({
                    datatype: 'json',
                    contentType: "application/json",
                    url: '/Autorizacion/NewFechaFin',
                    type: 'POST',
                    data: JSON.stringify({ _fecha_inicio: _fecha_inicio }),
                    beforeSend: function () {
                        bloquoteObject();
                    },
                    success: function (data) {

                        console.log(data);
                        if (!data.rpta) {
                            errorAddModelo("divErrorAutorizacion", "ulListaErrorAutorizacion", data.errores);
                            $("#FECHA_CADUCIDAD").val('');
                        } else {
                            $("#FECHA_CADUCIDAD").val(data.new_fecha);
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

    });



    
    var maxLength = 200;
    $('#TXA_MODIFICACION').keyup(function () {
        var length = $(this).val().length;
        var length = maxLength - length;
        $('#chars').text(length + ' caracteres restantes');
    });

    if ($("#FLG_MODIFICACION").is(":checked")) {
        $('#div_OBS_MODIFICACION').show();
    }

    $("#FLG_MODIFICACION").click(function () {
        if ($("#FLG_MODIFICACION").is(":checked")) {
            $('#div_OBS_MODIFICACION').show();
            $("#TXA_MODIFICACION").focus();
        }
        else {
            $('#div_OBS_MODIFICACION').hide();
        }
    });


    ValidaFechas();


});

function ValidaFechas() {
    if ($("#FECHA_INICIO").val() == "01/01/0001" || $("#FECHA_INICIO").val() == "01/01/1900") {
        $("#FECHA_INICIO").val("");
    }
    if ($("#FECHA_CADUCIDAD").val() == "01/01/0001" || $("#FECHA_CADUCIDAD").val() == "01/01/1900") {
        $("#FECHA_CADUCIDAD").val("");
    }
    if ($("#FECHA_RESOLUCION").val() == "01/01/0001" || $("#FECHA_RESOLUCION").val() == "01/01/1900") {
        $("#FECHA_RESOLUCION").val("");
    }
    if ($("#FECHA_PUBLICACION_PERUANO").val() == "01/01/0001" || $("#FECHA_PUBLICACION_PERUANO").val() == "01/01/1900") {
        $("#FECHA_PUBLICACION_PERUANO").val("");
    }

}

function ValidaFechaInicial() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    var FechaInicial = isDate($("#FECHA_INICIO").val());

    if (FechaInicial == false) {
        flg = false;
        $('[aria-owns="FECHA_INICIO_dateview"]').parents("span").addClass("valError");
        objData.push({ "FECHA_INICIO": [{ ErrorMessage: "Debe ingresar una Fecha de Inicio Valida" }] })
    }

    if (flg) {
        $("#divErrorAutorizacion").hide();
    }
    else {
        $("#divErrorAutorizacion").html('<strong>No se puede grabar</strong><ul id="ulListaErrorAutorizacion"></ul>');
        errorAddJS("divErrorAutorizacion", "ulListaErrorAutorizacion", objData)
    }
    return flg;

}

function DatosOperacion() {
    $("#divNumeroPVI").hide();
    $("#divNumeroPVI").val('');
    $("#divFechaResolucion").show();
    $("#divPublicacionPeruano").show()
    $("#divresolucionDirectorial").show();
    $("#lblFechaResolucion").text("Fecha Resolución");
}

function DatosVuelo() {
    $("#divPublicacionPeruano").hide();
    $("#divPublicacionPeruano").val('');
    $("#divresolucionDirectorial").hide();
    $("#divresolucionDirectorial").val('');
    $("#divNumeroPVI").show();
    $("#divFechaResolucion").show();
    $("#lblFechaResolucion").text("Fecha Expedición");
}

function DatosAutorizacion() {
    $("#divNumeroPVI").hide();
    $("#divNumeroPVI").val('');
    $("#divFechaResolucion").hide();
    $("#divFechaResolucion").val('');
    $("#divPublicacionPeruano").hide();
    $("#divPublicacionPeruano").val('');
    $("#divresolucionDirectorial").show();
}


function GuardarAmpliacion() {
    var KDPFECHA_INICIO = $("#txtFecInicioAmp").data("kendoDatePicker");
    var KDPFECHA_CADUCIDAD = $("#txtFecFinAmp").data("kendoDatePicker");
    var KDPFECHA_PERUANO = $("#txtFecha_Pub_Peruano").data("kendoDatePicker");
    var KDPFECHA_RESOLUCION = $("#txtFecResoluc").data("kendoDatePicker");
    var FECHA_INICIO = new Date(1999, 1, 1);
    var FECHA_CADUCIDAD = new Date(1999, 1, 1);
    var FECHA_PERUANO = new Date(1999, 1, 1);
    var FECHA_RESOLUCION = new Date(1999, 1, 1);


    FECHA_INICIO = KDPFECHA_INICIO.value();
    FECHA_CADUCIDAD = KDPFECHA_CADUCIDAD.value();
    FECHA_PERUANO = KDPFECHA_PERUANO.value();
    FECHA_RESOLUCION = KDPFECHA_RESOLUCION.value();
    
    var oAmpliacion = {
        XAUTORIZACION: $("#XAUTORIZACION").val(),
        FECHA_INICIO: FECHA_INICIO,
        FECHA_FIN: FECHA_CADUCIDAD,
        RESOLUCION_DIRECTORIAL: $("#txtResolucion_Direc").val(),
        FECHA_RESOLUCION: FECHA_RESOLUCION,
        FECHA_PUBLICACION_PERUANO :FECHA_PERUANO

    };
    $.ajax({
        datatype: 'json',
        contentType: "application/json",
        url: '/Autorizacion/SaveAmpliacion',
        type: 'POST',
        data: JSON.stringify({ oAmpliacion: oAmpliacion }),
        beforeSend: function () {
            bloquoteObject();
        },
        success: function (data) {
            console.log(data);
            if (!data.rpta) {
                errorAddModelo("divErrorAmpliacion", "ulListaErrorAmpliacion", data.errores);
                desbloqObject();
            } else {
                CargarListaAmpliacion();
                $("#modalAmpliacion").modal('hide');
            }
            desbloqObject();
        }
    }).fail(function (jqxhr, textStatus, error) {
        var err = textStatus + ', ' + error;
        console.log("Request Failed: " + err);
        desbloqObject();
    });
}


function validaAutorizacion() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    var FechaInicio = isDate($("#FECHA_INICIO").val());
    var FechaCaducidad = isDate($("#FECHA_CADUCIDAD").val());
    var FechaResolucion = isDate($("#FECHA_RESOLUCION").val());
    var Fecha_Publicacion = isDate($("#FECHA_PUBLICACION_PERUANO").val());

    if ($("#XTIPO_AUTORIZACION_ORIGEN").data("kendoComboBox").value() == null || $("#XTIPO_AUTORIZACION_ORIGEN").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="XTIPO_AUTORIZACION_ORIGEN_listbox"]').parents("span").addClass("valError");
        objData.push({ "XTIPO_AUTORIZACION_ORIGEN": [{ ErrorMessage: "Debe seleccionar la Autorización" }] })
    }
    if ($("#XTIPO_AUTORIZACION").data("kendoComboBox").value() == null || $("#XTIPO_AUTORIZACION").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="XTIPO_AUTORIZACION_listbox"]').parents("span").addClass("valError");
        objData.push({ "XTIPO_AUTORIZACION": [{ ErrorMessage: "Debe seleccionar el Tipo Autorización" }] })
    }
    if ($("#XESTADO_AUTO_CERT").data("kendoComboBox").value() == null || $("#XESTADO_AUTO_CERT").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="XESTADO_AUTO_CERT_listbox"]').parents("span").addClass("valError");
        objData.push({ "XESTADO_AUTO_CERT": [{ ErrorMessage: "Debe seleccionar el Estado" }] })
    }

    //EXCLUDE ALL
    if ($('#FLG_MODIFICACION').is(':checked') == false) {

        if ($("#XESTADO_AUTO_CERT option:selected").text().trim() == "EN PROCESO") {
        } else {
            if (FechaInicio == false) {
                flg = false;
                $("#FECHA_INICIO").parents("span").addClass("valError");
                objData.push({ "FECHA_INICIO": [{ ErrorMessage: "Debe ingresar una Fecha Inicio Valida" }] })
            }
            /*
            if (FechaCaducidad == false) {
                flg = false;
                $("#FECHA_CADUCIDAD").parents("span").addClass("valError");
                objData.push({ "FECHA_CADUCIDAD": [{ ErrorMessage: "Debe ingresar una Fecha Caducidad Validaaa" }] })
            }
            if (validate_fechaMayorQue($("#FECHA_INICIO").val(), $("#FECHA_CADUCIDAD").val()) == 0) {
                flg = false;
                $("#FECHA_INICIO").parents("span").addClass("valError");
                objData.push({ "FECHA_INICIO": [{ ErrorMessage: "La Fecha de Inicio debe ser menor que la Fecha de Caducidad" }] })
            }
            */
        }

        //Permiso de Operación
        if ($("#TIPO").val() == 1) {
            if ($("#RESOLUCION_DIRECTORIAL").val().trim() == "") {
                flg = false;
                objData.push({ "RESOLUCION_DIRECTORIAL": [{ ErrorMessage: "Debe Ingresar la Resolución Directorial" }] })
            }
            if (FechaResolucion == false) {
                flg = false;
                $("#FECHA_RESOLUCION").parents("span").addClass("valError");
                objData.push({ "FECHA_RESOLUCION": [{ ErrorMessage: "Debe ingresar una Fecha Resolución Valida" }] })
            }
            /*
            if (Fecha_Publicacion == false) {
                flg = false;
                $("#FECHA_PUBLICACION_PERUANO").parents("span").addClass("valError");
                objData.push({ "FECHA_PUBLICACION_PERUANO": [{ ErrorMessage: "Debe ingresar una Fecha de Publicacion Valida" }] })
            }
            */

            console.log($('#FLG_RENOVACION').is(':checked'));

            if ($('#FLG_RENOVACION').is(':checked') == false) {
                /*
                if (validate_fechaMayorQue($("#FECHA_RESOLUCION").val(), $("#FECHA_INICIO").val()) == 0) {
                    flg = false;
                    $("#FECHA_RESOLUCION").parents("span").addClass("valError");
                    $("#FECHA_INICIO").parents("span").addClass("valError");
                    objData.push({ "FECHA_RESOLUCION": [{ ErrorMessage: "La Fecha de Resolución debe ser menor que la Fecha de Inicio" }] })
                }

                if (validate_fechaMayorQue($("#FECHA_PUBLICACION_PERUANO").val(), $("#FECHA_INICIO").val()) == 0) {
                    flg = false;
                    $("#FECHA_PUBLICACION_PERUANO").parents("span").addClass("valError");
                    $("#FECHA_INICIO").parents("span").addClass("valError");
                    objData.push({ "FECHA_PUBLICACION_PERUANO": [{ ErrorMessage: "La Fecha de publicación debe ser menor que la Fecha de Inicio" }] })
                }

                if (validate_fechaMayorQue($("#FECHA_RESOLUCION").val(), $("#FECHA_PUBLICACION_PERUANO").val()) == 0) {
                    flg = false;
                    $("#FECHA_RESOLUCION").parents("span").addClass("valError");
                    $("#FECHA_PUBLICACION_PERUANO").parents("span").addClass("valError");
                    objData.push({ "FECHA_PUBLICACION_PERUANO": [{ ErrorMessage: "La Fecha de Resolución debe ser menor que la Fecha de Publicación" }] })
                }
                */
            }





            //autorizaciones
        } else if ($("#TIPO").val() == 2) {
            if ($("#RESOLUCION_DIRECTORIAL").val().trim() == "") {
                flg = false;
                objData.push({ "RESOLUCION_DIRECTORIAL": [{ ErrorMessage: "Debe Ingresar la Resolución Directorial" }] })
            }
            //permiso vuelo
        } else if ($("#TIPO").val() == 3) {
            if ($("#NUMERO_PVI").val().trim() == "") {
                flg = false;
                objData.push({ "NUMERO_PVI": [{ ErrorMessage: "Debe Ingresar el número de permiso de vuelo" }] })
            }
            if (FechaResolucion == false) {
                flg = false;
                $("#FECHA_RESOLUCION").parents("span").addClass("valError");
                objData.push({ "FECHA_RESOLUCION": [{ ErrorMessage: "Debe ingresar una Fecha Expedición Valida" }] })
            }
        }
    }

    /*
    else {
        
        if ($("#XESTADO_AUTO_CERT option:selected").text().trim() != "REVOCADO") {
            if (FechaInicio == false) {
                flg = false;
                $("#FECHA_INICIO").parents("span").addClass("valError");
                objData.push({ "FECHA_INICIO": [{ ErrorMessage: "Debe ingresar una Fecha Inicio Valida" }] })
            }
            if (FechaCaducidad == false) {
                flg = false;
                $("#FECHA_CADUCIDAD").parents("span").addClass("valError");
                objData.push({ "FECHA_CADUCIDAD": [{ ErrorMessage: "Debe ingresar una Fecha Caducidad Valida" }] })
            }
        }
        
        
    }
    */

    

    /*
    if ($("#RESOLUCION_DIRECTORIAL").val().trim() == "") {
        flg = false;
        objData.push({ "RESOLUCION_DIRECTORIAL": [{ ErrorMessage: "Debe Ingresar la Resolución Directorial" }] })
    }*/

    /*
    if ($("#NOMBRE_BASE_PRINCIPAL").val().trim() == "") {
        flg = false;
        objData.push({ "NOMBRE_BASE_PRINCIPAL": [{ ErrorMessage: "Debe Ingresar la Nombre Base" }] })
    }
    if ($("#DIRECCION_AUTORIZACION").val().trim() == "") {
        flg = false;
        objData.push({ "DIRECCION_AUTORIZACION": [{ ErrorMessage: "Debe Ingresar la Direccion" }] })
    }*/

    if (flg) {
        $("#divErrorAutorizacion").hide();
    }
    else {
        $("#divErrorAutorizacion").html('<strong>No se puede grabar</strong><ul id="ulListaErrorAutorizacion"></ul>');
        errorAddJS("divErrorAutorizacion", "ulListaErrorAutorizacion", objData)
    }
    console.log('validacion');
    console.log(flg);
    return flg;
}

function CargarListaAmpliacion() {
    $.ajax({
        datatype: 'json',
        contentType: "application/json",
        url: '/Autorizacion/ListadoAmpliacion',
        type: 'POST',
        data: JSON.stringify({ autorizacion: $("#XAUTORIZACION").val() }),
        beforeSend: function () {
            bloquoteObject();
        },
        success: function (data) {
            console.log(data);

            gridListaAmpliacion(data.l_Autorizacion_Ampliacion);

            desbloqObject();
        }
    }).fail(function (jqxhr, textStatus, error) {
        var err = textStatus + ', ' + error;
        console.log("Request Failed: " + err);
        desbloqObject();
    });
}

function gridListaAmpliacion(data) {

    $("#gridAmpliacion").kendoGrid({
        sortable: true,
        resizable: true,
        dataSource: {
            data: data,
            pageSize: 3
        },
        selectable: "multiple",
        sortable: true,
        pageable: true,
        columns: [
            {
                field: "XAUTORIZACION_AMPLIACION",
                width: 90,
                title: "XAUTORIZACION_AMPLIACION",
                hidden: true
            }, {
                field: "XAUTORIZACION",
                width: 90,
                title: "XAUTORIZACION",
                hidden: true
            }, {
                field: "RESOLUCION_DIRECTORIAL",
                width: 150,
                title: "RESOLUCION DIRECTORIAL"
            }, {
                field: "XFECHA_RESOLUCION",
                width: 150,
                title: "FECHA RESOLUCION"
            }, {
                field: "XFECHA_INICIO",
                width: 150,
                title: "FECHA INICIO"
            }, {
                field: "XFECHA_FIN",
                title: "FECHA FIN",
                width: 150
            }, {
                field: "XFECHA_PUBLICACION_PERUANO",
                title: "FECHA PUBLIC. PERUANO",
                width: 150
            }]
    });

}


function DatosMultiselect() {

    $.ajax({
        datatype: 'json',
        url: '/Autorizacion/DatosMultiselec',
        type: 'POST',
        contentType: "application/json",
        data: JSON.stringify({ Id_Autorizacion: $("#XAUTORIZACION").val() }),
        beforeSend: function () {
            bloquoteObject();
        },
        success: function (data) {
            if (!data.rpta) {
                errorAddModelo("divErrorAutorizacion", "ulListaErrorAutorizacion", data.errores);
            } else {
                $("#XTIPO_ACTIVIDAD").data("kendoMultiSelect").value(data.varDatoActividad.split(","));
            }
            desbloqObject();
        }
    }).fail(function (jqxhr, textStatus, error) {
        var err = textStatus + ', ' + error;
        desbloqObject();
    });
}

