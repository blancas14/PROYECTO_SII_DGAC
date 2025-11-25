$(document).ready(function () {

    $(window).load(function () {


        $("#XCIUDAD").css("width", "100%").kendoComboBox({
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
                    if ($.trim($("#XCIUDAD").data("kendoComboBox").value()) != "" && $("#XCIUDAD").data("kendoComboBox").value() != null) {
                        
                        $.ajax({
                            datatype: 'json',
                            url: '/ParqueAereoReportes/GetAerodromoCiudad',
                            type: 'POST',
                            contentType: "application/json",
                            data: JSON.stringify({
                                XCIUDAD: $.trim($("#XCIUDAD").data("kendoComboBox").value())
                            }),
                            beforeSend: function () {
                                bloquoteObject();
                            },
                            success: function (data) {

                                if (!data.rpta) {
                                    errorAddModelo("divErrorReporte2", "ulListaErrorReporte2", data.errores);
                                } else {
                                    var l_TMAE_AERODROMO = data.l_TMAE_AERODROMO;
                                    console.log(l_TMAE_AERODROMO);

                                    var cant = l_TMAE_AERODROMO.length;
                                    var lObjeto = [];


                                    var multiselect = $("#XID_AERODROMO").data("kendoMultiSelect");
                                    multiselect.setDataSource(lObjeto);
                                    multiselect.value([]);

                                    if (cant > 0) {
                                        lObjeto.push({
                                            value: 0,
                                            text: "TODOS"
                                        });

                                        $.each(l_TMAE_AERODROMO, function (index, value) {
                                            var Objeto = {
                                                value: value.XAERODROMO,
                                                text: value.DESCRIPCION
                                            }
                                            lObjeto.push(Objeto);
                                        });
                                        var multiselect = $("#XID_AERODROMO").data("kendoMultiSelect");
                                        multiselect.setDataSource(lObjeto);
                                        multiselect.value([]);
                                    }

                                }

                                desbloqObject();
                            }
                        }).fail(function (jqxhr, textStatus, error) {
                            var err = textStatus + ', ' + error;
                            desbloqObject();
                        });
                    
                    }
                    else {
                        var lObjeto = [];
                        var multiselect = $("#XID_AERODROMO").data("kendoMultiSelect");
                        multiselect.setDataSource(lObjeto);
                        multiselect.value([]);
                    }
                    
                }
            }
        });
        
        $("#XRAP").css("width", "100%").kendoComboBox({
            placeholder: "[TODOS]",
            dataTextField: "text",
            dataValueField: "value",
            filter: "contains",
            change: function () {
                var cmb = this;
                if (cmb.selectedIndex < 0) {
                    cmb.value('');
                }
                else {
                    if ($.trim($("#XRAP").data("kendoComboBox").value()) != "" && $("#XRAP").data("kendoComboBox").value() != null) {

                        $.ajax({
                            datatype: 'json',
                            url: '/ParqueAereoReportes/GetAerodromoRAP',
                            type: 'POST',
                            contentType: "application/json",
                            data: JSON.stringify({
                                XRAP: $.trim($("#XRAP").data("kendoComboBox").value()),
                                In_Id_Anio: $.trim($("#XANO_RAP").data("kendoComboBox").value()),
                                In_Id_Mes: $.trim($("#XMES_RAP").data("kendoComboBox").value())
                            }),
                            beforeSend: function () {
                                bloquoteObject();
                            },
                            success: function (data) {

                                if (!data.rpta) {
                                    errorAddModelo("divErrorReporte8", "ulListaErrorReporte8", data.errores);
                                } else {
                                    var l_TMAE_AERODROMO = data.l_TMAE_AERODROMO;
                                    console.log(l_TMAE_AERODROMO);

                                    var cant = l_TMAE_AERODROMO.length;
                                    var lObjeto = [];


                                    var multiselect = $("#XID_AERODROMO_BASE").data("kendoMultiSelect");
                                    multiselect.setDataSource(lObjeto);
                                    multiselect.value([]);

                                    if (cant > 0) {
                                        lObjeto.push({
                                            value: 0,
                                            text: "TODOS"
                                        });

                                        $.each(l_TMAE_AERODROMO, function (index, value) {
                                            var Objeto = {
                                                value: value.XAERODROMO,
                                                text: value.DESCRIPCION
                                            }
                                            lObjeto.push(Objeto);
                                        });
                                        var multiselect = $("#XID_AERODROMO_BASE").data("kendoMultiSelect");
                                        multiselect.setDataSource(lObjeto);
                                        multiselect.value([]);
                                    }

                                }

                                desbloqObject();
                            }
                        }).fail(function (jqxhr, textStatus, error) {
                            var err = textStatus + ', ' + error;
                            desbloqObject();
                        });

                    }
                    else {
                        var lObjeto = [];
                        var multiselect = $("#XID_AERODROMO_BASE").data("kendoMultiSelect");
                        multiselect.setDataSource(lObjeto);
                        multiselect.value([]);
                    }

                }
            }
        });

        $("#XID_AERODROMO").kendoMultiSelect({
            dataTextField: "text",
            dataValueField: "value",
            filter: "contains",
            height: 300,
            change: function (e) {
                if ($("#XID_AERODROMO").data("kendoMultiSelect").value().indexOf(0) >= 0) {
                    this.value([0]);
                }
            },
        });

        $("#XID_AERODROMO_BASE").kendoMultiSelect({
            dataTextField: "text",
            dataValueField: "value",
            filter: "contains",
            height: 300,
            change: function (e) {
                if ($("#XID_AERODROMO_BASE").data("kendoMultiSelect").value().indexOf(0) >= 0) {
                    this.value([0]);
                }
            },
        });

        

        /*
        $("#XPROVINCIA").css("width", "100%").kendoComboBox({
            placeholder: "[SELECCIONE]",
            dataTextField: "text",
            dataValueField: "value",
            filter: "contains",
            change: function () {
                var cmb = this;
                if (cmb.selectedIndex < 0) {
                    cmb.value('');
                } else {
                    if ($.trim($("#XPROVINCIA").data("kendoComboBox").value()) != "" && $("#XPROVINCIA").data("kendoComboBox").value() != null) {

                        $.ajax({
                            datatype: 'json',
                            url: '/PersonaNatural/CargarDistrito',
                            type: 'POST',
                            contentType: "application/json",
                            data: JSON.stringify({
                                XPROVINCIA: $.trim($("#XPROVINCIA").data("kendoComboBox").value())
                            }),
                            beforeSend: function () {
                                bloquoteObject();
                            },
                            success: function (data) {

                                var l_GENM_DISTRITO = data.l_GENM_DISTRITO;

                                $("#XDISTRITO").data("kendoComboBox").value("");
                                $("#XDISTRITO").data("kendoComboBox").text("");
                                $("#XDISTRITO").data("kendoComboBox").setDataSource();

                                var lObjeto = [];
                                lObjeto.push({
                                    value: "",
                                    text: ""
                                });

                                $.each(l_GENM_DISTRITO, function (index, value) {
                                    var Objeto = {
                                        value: value.XDISTRITO,
                                        text: value.DESCRIPCION
                                    }
                                    lObjeto.push(Objeto);
                                });

                                var multiselect = $("#XDISTRITO").data("kendoComboBox");
                                multiselect.setDataSource(lObjeto);

                                desbloqObject();
                            }
                        }).fail(function (jqxhr, textStatus, error) {
                            var err = textStatus + ', ' + error;
                            desbloqObject();
                        });


                    }
                }
            }
        });

        $("#XDISTRITO").css("width", "100%").kendoComboBox({
            placeholder: "[SELECCIONE]",
            dataTextField: "text",
            dataValueField: "value",
            filter: "contains",
            change: function () {
                var cmb = this;
                if (cmb.selectedIndex < 0) {
                    cmb.value('');
                }
            }
        });
        */

        var tiporeporte = $("#TIPOREPORTE").val();

        $("#l_T_Genm_Persona_Juridica_Id").kendoMultiSelect({
            dataTextField: "text",
            dataValueField: "value",
            filter: "contains",
            change: function (e) {
                //console.log($("#l_T_Genm_Persona_Juridica_Id").data("kendoMultiSelect").value().indexOf("0"));
                //console.log($("#l_T_Genm_Persona_Juridica_Id").data("kendoMultiSelect").value());
                if ($("#l_T_Genm_Persona_Juridica_Id").data("kendoMultiSelect").value().indexOf("0") >= 0) {

                    this.value([0]);
                }
            }
        });

        $("#l_T_Mae_Tipo_Aeronave_Id").kendoMultiSelect({
            dataTextField: "text",
            dataValueField: "value",
            filter: "contains",
            change: function (e) {                
                if ($("#l_T_Mae_Tipo_Aeronave_Id").data("kendoMultiSelect").value().indexOf("0") >= 0) {

                    this.value([0]);
                }
            }
        });

        $("#l_T_Mae_Tipo_Servicio_Id").kendoMultiSelect({
            dataTextField: "text",
            dataValueField: "value",
            filter: "contains",
            change: function (e) {
                if ($("#l_T_Mae_Tipo_Servicio_Id").data("kendoMultiSelect").value().indexOf("0") >= 0) {

                    this.value([0]);
                }
            }
        });

        $("#l_T_Mae_Situacion_Aeronave_Id").kendoMultiSelect({
            dataTextField: "text",
            dataValueField: "value",
            filter: "contains",
            change: function (e) {
                if ($("#l_T_Mae_Situacion_Aeronave_Id").data("kendoMultiSelect").value().indexOf("0") >= 0) {

                    this.value([0]);
                }
            }
        });

        $("#l_T_Mae_Situacion_Aeronave_Id2").kendoMultiSelect({
            dataTextField: "text",
            dataValueField: "value",
            filter: "contains",
            change: function (e) {
                if ($("#l_T_Mae_Situacion_Aeronave_Id2").data("kendoMultiSelect").value().indexOf("0") >= 0) {

                    this.value([0]);
                }
            }
        });

        $("#TIPOREPORTE").css("width", "100%").kendoComboBox({
            placeholder: "[SELECCIONE]",
            dataTextField: "text",
            dataValueField: "value",
            filter: "contains",
            change: function () {
                var cmb = this;
                if (cmb.selectedIndex < 0) {
                    cmb.value('');
                } else {
                    

                    if ($("#TIPOREPORTE").data("kendoComboBox").value() == 6) {
                        $("#MATRICULA").toggleDisable();
                        $("#l_T_Genm_Persona_Juridica_Id").data("kendoMultiSelect").enable(false);
                        $("#l_T_Mae_Tipo_Aeronave_Id").data("kendoMultiSelect").enable(false);
                        $("#l_T_Mae_Tipo_Servicio_Id").data("kendoMultiSelect").enable(false);
                        $("#l_T_Mae_Situacion_Aeronave_Id").data("kendoMultiSelect").enable(false);
                    } else {
                        $("#MATRICULA").toggleEnable();
                        $("#l_T_Genm_Persona_Juridica_Id").data("kendoMultiSelect").enable();
                        $("#l_T_Mae_Tipo_Aeronave_Id").data("kendoMultiSelect").enable();
                        $("#l_T_Mae_Tipo_Servicio_Id").data("kendoMultiSelect").enable();
                        $("#l_T_Mae_Situacion_Aeronave_Id").data("kendoMultiSelect").enable();
                    }
                }
            }
        });
        
        $("#l_T_Mae_Ano_Id").css("width", "100%").kendoComboBox({
            placeholder: "[SELECCIONE]",
            dataTextField: "text",
            dataValueField: "value",
            filter: "contains",
            change: function () {
                var cmb = this;
                if (cmb.selectedIndex < 0) {
                    cmb.value('');
                }
            }
        });

        $("#l_T_Mae_Mes_Id").css("width", "100%").kendoComboBox({
            placeholder: "[SELECCIONE]",
            dataTextField: "text",
            dataValueField: "value",
            filter: "contains",
            change: function () {
                var cmb = this;
                if (cmb.selectedIndex < 0) {
                    cmb.value('');
                }
            }
        });

        $("#XANO2").css("width", "100%").kendoComboBox({
            placeholder: "[SELECCIONE]",
            dataTextField: "text",
            dataValueField: "value",
            filter: "contains",
            change: function () {
                var cmb = this;
                if (cmb.selectedIndex < 0) {
                    cmb.value('');
                }
                $("#divErrorReporte2").hide();
                $(".valError").removeClass("valError");
            }
        });

        $("#XMES2").css("width", "100%").kendoComboBox({
            placeholder: "[SELECCIONE]",
            dataTextField: "text",
            dataValueField: "value",
            filter: "contains",
            change: function () {
                var cmb = this;
                if (cmb.selectedIndex < 0) {
                    cmb.value('');
                }
            }
        });

        $("#XANO_RAP").css("width", "100%").kendoComboBox({
            placeholder: "[SELECCIONE]",
            dataTextField: "text",
            dataValueField: "value",
            filter: "contains",
            change: function () {
                var cmb = this;
                if (cmb.selectedIndex < 0) {
                    cmb.value('');
                }
                $("#divErrorReporte8").hide();
                $(".valError").removeClass("valError");
            }
        });

        $("#XMES_RAP").css("width", "100%").kendoComboBox({
            placeholder: "[SELECCIONE]",
            dataTextField: "text",
            dataValueField: "value",
            filter: "contains",
            change: function () {
                var cmb = this;
                if (cmb.selectedIndex < 0) {
                    cmb.value('');
                }
            }
        });
    

        $(".ComboBox").css("width", "100%").kendoComboBox({
            placeholder: "[SELECCIONE]",
            dataTextField: "text",
            dataValueField: "value",
            filter: "contains",
            change: function () {
                var cmb = this;
                if (cmb.selectedIndex < 0) {
                    cmb.value('');
                }
            }
        });

        $("#XANO3").css("width", "100%").kendoComboBox({
            placeholder: "[SELECCIONE]",
            dataTextField: "text",
            dataValueField: "value",
            filter: "contains",
            change: function () {
                var cmb = this;
                if (cmb.selectedIndex < 0) {
                    cmb.value('');
                }
            }
        });

        $("#XMES3").css("width", "100%").kendoComboBox({
            placeholder: "[SELECCIONE]",
            dataTextField: "text",
            dataValueField: "value",
            filter: "contains",
            change: function () {
                var cmb = this;
                if (cmb.selectedIndex < 0) {
                    cmb.value('');
                }
            }
        });


        $("#XANO4").css("width", "100%").kendoComboBox({
            placeholder: "[SELECCIONE]",
            dataTextField: "text",
            dataValueField: "value",
            filter: "contains",
            change: function () {
                var cmb = this;
                if (cmb.selectedIndex < 0) {
                    cmb.value('');
                }
            }
        });

        $("#XMES4").css("width", "100%").kendoComboBox({
            placeholder: "[SELECCIONE]",
            dataTextField: "text",
            dataValueField: "value",
            filter: "contains",
            change: function () {
                var cmb = this;
                if (cmb.selectedIndex < 0) {
                    cmb.value('');
                }
            }
        });


        $("#XANO5").css("width", "100%").kendoComboBox({
            placeholder: "[SELECCIONE]",
            dataTextField: "text",
            dataValueField: "value",
            filter: "contains",
            change: function () {
                var cmb = this;
                if (cmb.selectedIndex < 0) {
                    cmb.value('');
                }
            }
        });

        $("#XMES5").css("width", "100%").kendoComboBox({
            placeholder: "[SELECCIONE]",
            dataTextField: "text",
            dataValueField: "value",
            filter: "contains",
            change: function () {
                var cmb = this;
                if (cmb.selectedIndex < 0) {
                    cmb.value('');
                }
            }
        });

        $("#XANO6").css("width", "100%").kendoComboBox({
            placeholder: "[SELECCIONE]",
            dataTextField: "text",
            dataValueField: "value",
            filter: "contains",
            change: function () {
                var cmb = this;
                if (cmb.selectedIndex < 0) {
                    cmb.value('');
                }
            }
        });

        $("#XMES6").css("width", "100%").kendoComboBox({
            placeholder: "[SELECCIONE]",
            dataTextField: "text",
            dataValueField: "value",
            filter: "contains",
            change: function () {
                var cmb = this;
                if (cmb.selectedIndex < 0) {
                    cmb.value('');
                }
            }
        });

        $("#XANO7").css("width", "100%").kendoComboBox({
            placeholder: "[SELECCIONE]",
            dataTextField: "text",
            dataValueField: "value",
            filter: "contains",
            change: function () {
                var cmb = this;
                if (cmb.selectedIndex < 0) {
                    cmb.value('');
                }
            }
        });

        $("#XMES7").css("width", "100%").kendoComboBox({
            placeholder: "[SELECCIONE]",
            dataTextField: "text",
            dataValueField: "value",
            filter: "contains",
            change: function () {
                var cmb = this;
                if (cmb.selectedIndex < 0) {
                    cmb.value('');
                }
            }
        });


    });

    

    $("#btnGenerarReporteGeneralPA").click(function () {
        fn_MostrarReporteAdminPA();
    });

    $("#btnGenerarReporteUbigeo").click(function () {
        fn_MostrarReporteAdminPA2();
    });
    
    $("#btnGenerarReporte3").click(function () {
        fn_MostrarReporteAdminPA3();
    });

    $("#btnGenerarReporte4").click(function () {
        fn_MostrarReporteAdminPA4();
    });

    $("#btnGenerarReporte5").click(function () {
        fn_MostrarReporteAdminPA5();
    });

    $("#btnGenerarReporte6").click(function () {
        fn_MostrarReporteAdminPA6();
    });

    $("#btnGenerarReporte7").click(function () {
        fn_MostrarReporteAdminPA7();
    });

    $("#btnGenerarReporteRap").click(function () {
        fn_MostrarReporteAdminPA8();
    });


    //DISABLED 
   /* $("#XANO_RAP").kendoComboBox({ enable: false });
    $("#XMES_RAP").kendoComboBox({ enable: false });*/

});


function fn_MostrarReporteAdminPA7() {

    if (validaReporteGeneralPA7()) {


        $.ajax({
            datatype: 'json',
            url: '/ParqueAereoReportes/RptParqueAereoAdmin7',
            type: 'POST',
            contentType: "application/json",
            data: JSON.stringify({
                ano: $("#XANO7").data("kendoComboBox").value(),
                mes: $("#XMES7").data("kendoComboBox").value(),
                flg_nacionalidad: $("#cbmNacionalidad").val()

            }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                console.log(data);

                if (!data.rpta) {
                    errorAddModelo("divErrorReporte7", "ulListaErrorReporte7", data.errores);

                } else {
                    $("#ajaxDiv7").html("<iframe src='/Content/Reporte/rptInterface.aspx?NOMREPORT=" + data.beReporte + "' style='width: 100%; height: 100vh; border: thin;'></iframe>");
                }

                desbloqObject();
            }
        }).fail(function (jqxhr, textStatus, error) {
            var err = textStatus + ', ' + error;
            desbloqObject();
        });

    }
}

function fn_MostrarReporteAdminPA8() {

    //if (validaReporteGeneralPA7()) {


        $.ajax({
            datatype: 'json',
            url: '/ParqueAereoReportes/RptParqueAereoAdmin8',
            type: 'POST',
            contentType: "application/json",
            data: JSON.stringify({
                rap: $("#XRAP").data("kendoComboBox").value(),
                base_operacion: $.trim($("#XID_AERODROMO_BASE").data("kendoMultiSelect").value().join()),
                ano: $("#XANO_RAP").data("kendoComboBox").value(),
                mes: $("#XMES_RAP").data("kendoComboBox").value()

            }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                console.log(data);

                if (!data.rpta) {
                    errorAddModelo("divErrorReporte8", "ulListaErrorReporte8", data.errores);

                } else {
                    $("#ajaxDiv8").html("<iframe src='/Content/Reporte/rptInterface.aspx?NOMREPORT=" + data.beReporte + "' style='width: 100%; height: 100vh; border: thin;'></iframe>");
                }

                desbloqObject();
            }
        }).fail(function (jqxhr, textStatus, error) {
            var err = textStatus + ', ' + error;
            desbloqObject();
        });

    //}
}


function fn_MostrarReporteAdminPA6() {

    if (validaReporteGeneralPA6()) {


        $.ajax({
            datatype: 'json',
            url: '/ParqueAereoReportes/RptParqueAereoAdmin6',
            type: 'POST',
            contentType: "application/json",
            data: JSON.stringify({
                ano: $("#XANO6").data("kendoComboBox").value(),
                mes: $("#XMES6").data("kendoComboBox").value()

            }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                console.log(data);

                if (!data.rpta) {
                    errorAddModelo("divErrorReporte6", "ulListaErrorReporte6", data.errores);

                } else {
                    $("#ajaxDiv6").html("<iframe src='/Content/Reporte/rptInterface.aspx?NOMREPORT=" + data.beReporte + "' style='width: 100%; height: 100vh; border: thin;'></iframe>");
                }

                desbloqObject();
            }
        }).fail(function (jqxhr, textStatus, error) {
            var err = textStatus + ', ' + error;
            desbloqObject();
        });

    }
}


function fn_MostrarReporteAdminPA5() {

    if (validaReporteGeneralPA5()) {


        $.ajax({
            datatype: 'json',
            url: '/ParqueAereoReportes/RptParqueAereoAdmin5',
            type: 'POST',
            contentType: "application/json",
            data: JSON.stringify({
                ano: $("#XANO5").data("kendoComboBox").value(),
                mes: $("#XMES5").data("kendoComboBox").value()
               
            }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                console.log(data);

                if (!data.rpta) {
                    errorAddModelo("divErrorReporte5", "ulListaErrorReporte5", data.errores);

                } else {
                    $("#ajaxDiv5").html("<iframe src='/Content/Reporte/rptInterface.aspx?NOMREPORT=" + data.beReporte + "' style='width: 100%; height: 100vh; border: thin;'></iframe>");
                }

                desbloqObject();
            }
        }).fail(function (jqxhr, textStatus, error) {
            var err = textStatus + ', ' + error;
            desbloqObject();
        });

    }
}


function fn_MostrarReporteAdminPA4() {

    if (validaReporteGeneralPA4()) {


        $.ajax({
            datatype: 'json',
            url: '/ParqueAereoReportes/RptParqueAereoAdmin4',
            type: 'POST',
            contentType: "application/json",
            data: JSON.stringify({
                ano: $("#XANO4").data("kendoComboBox").value(),
                mes: $("#XMES4").data("kendoComboBox").value(),
                estado_aeronave: $.trim($("#l_T_Mae_Situacion_Aeronave_Id2").data("kendoMultiSelect").value().join())
            }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                console.log(data);

                if (!data.rpta) {
                    errorAddModelo("divErrorReporte4", "ulListaErrorReporte4", data.errores);

                } else {
                    $("#ajaxDiv4").html("<iframe src='/Content/Reporte/rptInterface.aspx?NOMREPORT=" + data.beReporte + "' style='width: 100%; height: 100vh; border: thin;'></iframe>");
                }

                desbloqObject();
            }
        }).fail(function (jqxhr, textStatus, error) {
            var err = textStatus + ', ' + error;
            desbloqObject();
        });

    }
}


function fn_MostrarReporteAdminPA3() {

    if (validaReporteGeneralPA3()) {


        $.ajax({
            datatype: 'json',
            url: '/ParqueAereoReportes/RptParqueAereoAdmin3',
            type: 'POST',
            contentType: "application/json",
            data: JSON.stringify({
                t_origen: $.trim($("#TIPO_ORIGEN").data("kendoComboBox").value()),
                ano: $("#XANO3").data("kendoComboBox").value(),
                mes: $("#XMES3").data("kendoComboBox").value()
            }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                console.log(data);

                if (!data.rpta) {
                    errorAddModelo("divErrorReporte3", "ulListaErrorReporte3", data.errores);

                } else {
                    $("#ajaxDiv3").html("<iframe src='/Content/Reporte/rptInterface.aspx?NOMREPORT=" + data.beReporte + "' style='width: 100%; height: 100vh; border: thin;'></iframe>");
                }

                desbloqObject();
            }
        }).fail(function (jqxhr, textStatus, error) {
            var err = textStatus + ', ' + error;
            desbloqObject();
        });

    }
}

function fn_MostrarReporteAdminPA2() {

    if (validaReporteGeneralPA2()) {

        $.ajax({
            datatype: 'json',
            url: '/ParqueAereoReportes/RptParqueAereoAdmin2',
            type: 'POST',
            contentType: "application/json",
            data: JSON.stringify({
                xciudad: $.trim($("#XCIUDAD").data("kendoComboBox").value()),
                XID_AERODROMO: $.trim($("#XID_AERODROMO").data("kendoMultiSelect").value().join()),
                //provincia: $.trim($("#XPROVINCIA").data("kendoComboBox").value()),
                //distrito: $.trim($("#XDISTRITO").data("kendoComboBox").value()),
                ano: $("#XANO2").data("kendoComboBox").value(),
                mes: $("#XMES2").data("kendoComboBox").value()
            }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                console.log(data);

                if (!data.rpta) {
                    errorAddModelo("divErrorReporte2", "ulListaErrorReporte2", data.errores);

                } else {
                    $("#ajaxDiv2").html("<iframe src='/Content/Reporte/rptInterface.aspx?NOMREPORT=" + data.beReporte + "' style='width: 100%; height: 100vh; border: thin;'></iframe>");
                }

                desbloqObject();
            }
        }).fail(function (jqxhr, textStatus, error) {
            var err = textStatus + ', ' + error;
            desbloqObject();
        });
    
    }
}

function fn_MostrarReporteAdminPA() {
    
    if (validaReporteGeneralPA()) {
       

        $.ajax({
            datatype: 'json',
            url: '/ParqueAereoReportes/RptParqueAereoAdmin',
            type: 'POST',
            contentType: "application/json",
            data: JSON.stringify({
                matricula : $("#MATRICULA").val(),
                persona_juridica : $("#l_T_Genm_Persona_Juridica_Id").data("kendoMultiSelect").value().join(),
                tipo_aeronave : $("#l_T_Mae_Tipo_Aeronave_Id").data("kendoMultiSelect").value().join(),
                tipo_servicio : $("#l_T_Mae_Tipo_Servicio_Id").data("kendoMultiSelect").value().join(),
                estado_aeronave : $("#l_T_Mae_Situacion_Aeronave_Id").data("kendoMultiSelect").value().join(),
                tipo_reporte: $("#TIPOREPORTE").data("kendoComboBox").value(),
                ano : $("#l_T_Mae_Ano_Id").data("kendoComboBox").value(),
                mes : $("#l_T_Mae_Mes_Id").data("kendoComboBox").value()                
            }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                console.log(data);

                if (!data.rpta) {
                    errorAddModelo("divErrorReporte1", "ulListaErrorReporte1", data.errores);

                } else {
                    $("#ajaxDiv").html("<iframe src='/Content/Reporte/rptInterface.aspx?NOMREPORT=" + data.beReporte + "' style='width: 100%; height: 100vh; border: thin;'></iframe>");
                    //$("#reporteAsociado").html('<object data="data:application/pdf;base64,' + data.beReporte + '" style=" width: 100%; min-height: 500px;" type="application/pdf"></object>');
                    //ViewReport("reporteAsociado", data.beReporte);
                    //$("#reporteAsociado").html(data.beReporte);
                }

                desbloqObject();
            }
        }).fail(function (jqxhr, textStatus, error) {
            var err = textStatus + ', ' + error;
            desbloqObject();
        });

        
        console.log('Exito!!!!');
    }
}

function validaReporteGeneralPA2() {

    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;
    
        if ($("#XCIUDAD").data("kendoComboBox").value() == null || $("#XCIUDAD").data("kendoComboBox").value() == "") {
            flg = false;
            $('[aria-owns="XCIUDAD_listbox"]').parents("span").addClass("valError");
            objData.push({ "XCIUDAD": [{ ErrorMessage: "Debe seleccionar un departamento" }] })
        }
    
        if ($("#XANO2").data("kendoComboBox").value() == "") {
            flg = false;
            $('[aria-owns="XANO2_listbox"]').parents("span").addClass("valError");
            objData.push({ "XANO2": [{ ErrorMessage: "Debe seleccionar el año" }] })
        }

        if (flg) {
            $("#divErrorReporte2").hide();
        }
        else {
            $("#divErrorReporte2").html('<strong>No se puede Mostrar el Reporte</strong><ul id="ulListaErrorReporte2"></ul>');
            errorAddJS("divErrorReporte2", "ulListaErrorReporte2", objData)
        }

        return flg;

}


function validaReporteGeneralPA3() {

    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($("#TIPO_ORIGEN").data("kendoComboBox").value() == null || $("#TIPO_ORIGEN").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="TIPO_ORIGEN_listbox"]').parents("span").addClass("valError");
        objData.push({ "TIPO_ORIGEN": [{ ErrorMessage: "Debe seleccionar un Origen" }] })
    }
    if ($("#XANO3").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="XANO3_listbox"]').parents("span").addClass("valError");
        objData.push({ "XANO3": [{ ErrorMessage: "Debe seleccionar el año" }] })
    }


    if (flg) {
        $("#divErrorReporte3").hide();
    }
    else {
        $("#divErrorReporte3").html('<strong>No se puede Mostrar el Reporte</strong><ul id="ulListaErrorReporte3"></ul>');
        errorAddJS("divErrorReporte3", "ulListaErrorReporte3", objData)
    }

    return flg;

}

function validaReporteGeneralPA7() {

    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;


    if ($("#XANO7").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="XANO7_listbox"]').parents("span").addClass("valError");
        objData.push({ "XANO7": [{ ErrorMessage: "Debe seleccionar el año" }] })
    }

    if ($("#XMES7").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="XMES7_listbox"]').parents("span").addClass("valError");
        objData.push({ "XMES7": [{ ErrorMessage: "Debe seleccionar el mes" }] })
    }


    if (flg) {
        $("#divErrorReporte7").hide();
    }
    else {
        $("#divErrorReporte7").html('<strong>No se puede Mostrar el Reporte</strong><ul id="ulListaErrorReporte7"></ul>');
        errorAddJS("divErrorReporte7", "ulListaErrorReporte7", objData)
    }

    return flg;

}


function validaReporteGeneralPA6() {

    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;


    if ($("#XANO6").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="XANO6_listbox"]').parents("span").addClass("valError");
        objData.push({ "XANO6": [{ ErrorMessage: "Debe seleccionar el año" }] })
    }

    if ($("#XMES6").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="XMES6_listbox"]').parents("span").addClass("valError");
        objData.push({ "XMES6": [{ ErrorMessage: "Debe seleccionar el mes" }] })
    }


    if (flg) {
        $("#divErrorReporte6").hide();
    }
    else {
        $("#divErrorReporte6").html('<strong>No se puede Mostrar el Reporte</strong><ul id="ulListaErrorReporte6"></ul>');
        errorAddJS("divErrorReporte6", "ulListaErrorReporte6", objData)
    }

    return flg;

}


function validaReporteGeneralPA5() {

    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;


    if ($("#XANO5").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="XANO5_listbox"]').parents("span").addClass("valError");
        objData.push({ "XANO5": [{ ErrorMessage: "Debe seleccionar el año" }] })
    }

    if ($("#XMES5").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="XMES5_listbox"]').parents("span").addClass("valError");
        objData.push({ "XMES5": [{ ErrorMessage: "Debe seleccionar el mes" }] })
    }


    if (flg) {
        $("#divErrorReporte5").hide();
    }
    else {
        $("#divErrorReporte5").html('<strong>No se puede Mostrar el Reporte</strong><ul id="ulListaErrorReporte5"></ul>');
        errorAddJS("divErrorReporte5", "ulListaErrorReporte5", objData)
    }

    return flg;

}


function validaReporteGeneralPA4() {

    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;


    if ($("#XANO4").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="XANO4_listbox"]').parents("span").addClass("valError");
        objData.push({ "XANO4": [{ ErrorMessage: "Debe seleccionar el año" }] })
    }

    if ($("#XMES4").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="XMES4_listbox"]').parents("span").addClass("valError");
        objData.push({ "XMES4": [{ ErrorMessage: "Debe seleccionar el mes" }] })
    }


    if (flg) {
        $("#divErrorReporte4").hide();
    }
    else {
        $("#divErrorReporte4").html('<strong>No se puede Mostrar el Reporte</strong><ul id="ulListaErrorReporte4"></ul>');
        errorAddJS("divErrorReporte4", "ulListaErrorReporte4", objData)
    }

    return flg;

}

function validaReporteGeneralPA() {

    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    var tipo_reporte = $("#TIPOREPORTE").val();
    
    if (tipo_reporte == 4)
    {        
        if ($("#TIPOREPORTE").data("kendoComboBox").value() == "") {
            flg = false;
            $('[aria-owns="TIPOREPORTE_listbox"]').parents("span").addClass("valError");
            objData.push({ "TIPOREPORTE": [{ ErrorMessage: "Debe seleccionar el tipo de reporte" }] })
        }
        if ($("#l_T_Mae_Ano_Id").data("kendoComboBox").value() == "") {
            flg = false;
            $('[aria-owns="l_T_Mae_Ano_Id_listbox"]').parents("span").addClass("valError");
            objData.push({ "l_T_Mae_Ano_Id": [{ ErrorMessage: "Debe seleccionar el año" }] })
        }
        if ($("#l_T_Mae_Mes_Id").data("kendoComboBox").value() == "") {
            flg = false;
            $('[aria-owns="l_T_Mae_Mes_Id_listbox"]').parents("span").addClass("valError");
            objData.push({ "l_T_Mae_Mes_Id": [{ ErrorMessage: "Debe seleccionar el mes" }] })
        }

        if (flg) {
            $("#divErrorReporte1").hide();
        }
        else {
            $("#divErrorReporte1").html('<strong>No se puede grabar</strong><ul id="ulListaErrorReporte1"></ul>');
            errorAddJS("divErrorReporte1", "ulListaErrorReporte1", objData)
        }

        return flg;

    }
    else
    {
        if ($("#l_T_Genm_Persona_Juridica_Id").data("kendoMultiSelect").value() == null || $("#l_T_Genm_Persona_Juridica_Id").data("kendoMultiSelect").value() == "") {
            flg = false;
            $('[aria-owns="l_T_Genm_Persona_Juridica_Id_taglist l_T_Genm_Persona_Juridica_Id_listbox"]').parent("div").addClass("valError");
            objData.push({ "l_T_Genm_Persona_Juridica_Id": [{ ErrorMessage: "Debe seleccionar una razón social como mínimo" }] })
        }
        if ($("#l_T_Mae_Tipo_Aeronave_Id").data("kendoMultiSelect").value() == null || $("#l_T_Mae_Tipo_Aeronave_Id").data("kendoMultiSelect").value() == "") {
            flg = false;
            $('[aria-owns="l_T_Mae_Tipo_Aeronave_Id_taglist l_T_Mae_Tipo_Aeronave_Id_listbox"]').parent("div").addClass("valError");
            objData.push({ "l_T_Mae_Tipo_Aeronave_Id": [{ ErrorMessage: "Debe seleccionar una tipo de aeronave como mínimo" }] })
        }
        if ($("#l_T_Mae_Tipo_Servicio_Id").data("kendoMultiSelect").value() == null || $("#l_T_Mae_Tipo_Servicio_Id").data("kendoMultiSelect").value() == "") {
            flg = false;
            $('[aria-owns="l_T_Mae_Tipo_Servicio_Id_taglist l_T_Mae_Tipo_Servicio_Id_listbox"]').parent("div").addClass("valError");
            objData.push({ "l_T_Mae_Tipo_Servicio_Id": [{ ErrorMessage: "Debe seleccionar un tipo de servicio como mínimo" }] })
        }
        if ($("#l_T_Mae_Situacion_Aeronave_Id").data("kendoMultiSelect").value() == null || $("#l_T_Mae_Situacion_Aeronave_Id").data("kendoMultiSelect").value() == "") {
            flg = false;
            $('[aria-owns="l_T_Mae_Situacion_Aeronave_Id_taglist l_T_Mae_Situacion_Aeronave_Id_listbox"]').parent("div").addClass("valError");
            objData.push({ "l_T_Mae_Situacion_Aeronave_Id": [{ ErrorMessage: "Debe seleccionar la situacion de la Aeronave" }] })
        }
        if ($("#TIPOREPORTE").data("kendoComboBox").value() == "") {
            flg = false;
            $('[aria-owns="TIPOREPORTE_listbox"]').parents("span").addClass("valError");
            objData.push({ "TIPOREPORTE": [{ ErrorMessage: "Debe seleccionar el tipo de reporte" }] })
        }
        if ($("#l_T_Mae_Ano_Id").data("kendoComboBox").value() == "") {
            flg = false;
            $('[aria-owns="l_T_Mae_Ano_Id_listbox"]').parents("span").addClass("valError");
            objData.push({ "l_T_Mae_Ano_Id": [{ ErrorMessage: "Debe seleccionar el año" }] })
        }
        if ($("#l_T_Mae_Mes_Id").data("kendoComboBox").value() == "") {
            flg = false;
            $('[aria-owns="l_T_Mae_Mes_Id_listbox"]').parents("span").addClass("valError");
            objData.push({ "l_T_Mae_Mes_Id": [{ ErrorMessage: "Debe seleccionar el mes" }] })
        }

        if (flg) {
            $("#divErrorReporte1").hide();
        }
        else {
            $("#divErrorReporte1").html('<strong>No se puede grabar</strong><ul id="ulListaErrorReporte1"></ul>');
            errorAddJS("divErrorReporte1", "ulListaErrorReporte1", objData)
        }

        return flg;

    }
        
    


    

}