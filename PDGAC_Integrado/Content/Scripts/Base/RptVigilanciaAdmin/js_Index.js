$(document).ready(function () {

    $(window).load(function () {
        //console.log('1www');
        $("#formRpt1").on("click", ".objectDataProgramado", function () {
            //console.log('111');

            $(".inputNumber").hide();
            $(".divDetail").show();
            $($(this).find("div")).each(function (index) {
                if ($(this).hasClass('inputNumber')) {
                    $(this).show();
                }
                else if ($(this).hasClass('divDetail')) {
                    $(this).hide();
                }
            });

        });


        $("#formRpt1").on("click", ".InspeccionesCumplimiento", function () {

            var Index = $(this).attr('data-razonsocial') + '^'
                        + $(this).attr('data-planvigilancia') + '^'
                        + $(this).attr('data-giro') + '^'
                        + $(this).attr('data-habilitacion') + '^'
                        + $(this).attr('data-tipoinspeccion') + '^'
                        + $(this).attr('data-flagplanificado') + '^'
                        + $(this).attr('data-flagcumplido') + '^'
                        + $(this).attr('data-tipoactividadds') + '^'
                        + $(this).attr('data-flagcondicion') + '^'
                        + $(this).attr('data-inspector')

            ;
            //console.log(Index);

            $.ajax({
                url: '/RptVigilanciaAdmin/DetalleInspeccionAirOpe?Index=' + Index,
                type: "GET",
                beforeSend: function () {
                    bloquoteObject();
                    bloquoteModal();
                },
                success: function (data) {
                    desbloqObject();
                    desbloqModal();
                    $("#seccionListaInspecciones").html(data);
                    $("#modalListaInspeccionesContenedor").modal('show');
                }
            });

        });

        
        $("#formRpt7").on("click", ".objectDataProgramado", function () {
            //console.log('111');

            $(".inputNumber").hide();
            $(".divDetail").show();
            $($(this).find("div")).each(function (index) {
                if ($(this).hasClass('inputNumber')) {
                    $(this).show();
                }
                else if ($(this).hasClass('divDetail')) {
                    $(this).hide();
                }
            });

        });

        $("#formRpt7").on("click", ".InspeccionesCumplimiento", function () {

            var Index = $(this).attr('data-razonsocial') + '^'
                        + $(this).attr('data-planvigilancia') + '^'
                        + $(this).attr('data-giro') + '^'
                        + $(this).attr('data-habilitacion') + '^'
                        + $(this).attr('data-tipoinspeccion') + '^'
                        + $(this).attr('data-meses') + '^'
                        + $(this).attr('data-tipoactividadds') + '^'                       
                        + $(this).attr('data-inspector') + '^'
                        + $(this).attr('data-flagplanificado') + '^'
                        + $(this).attr('data-flagcumplido')

            ;
            //console.log(Index);

            $.ajax({
                url: '/RptVigilanciaAdmin/InspeccionNoCumplAirOpe?Index=' + Index,
                type: "GET",
                beforeSend: function () {
                    bloquoteObject();
                    bloquoteModal();
                },
                success: function (data) {
                    desbloqObject();
                    desbloqModal();
                    $("#seccionListaInspecciones").html(data);
                    $("#modalListaInspeccionesContenedor").modal('show');
                }
            });

        });
        


    });



    $("#l_T_Genm_Coordinacion_Tecnica_rpt1").css("width", "100%").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {

            $("#div_Report1").html('');

            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
            else {
                if ($.trim($("#l_T_Genm_Coordinacion_Tecnica_rpt1").data("kendoComboBox").value()) != "" && $("#l_T_Genm_Coordinacion_Tecnica_rpt1").data("kendoComboBox").value() != null) {
                    $.ajax({
                        datatype: 'json',
                        url: '/PlanVigilanciaRptAdmin/GetPlanVigilancia',
                        type: 'POST',
                        contentType: "application/json",
                        data: JSON.stringify({
                            Id_Coordinacion_Tecnica: $.trim($("#l_T_Genm_Coordinacion_Tecnica_rpt1").data("kendoComboBox").value())
                        }),
                        beforeSend: function () {
                            bloquoteObject();
                        },
                        success: function (data) {

                            if (!data.rpta) {
                                errorAddModelo("divErrorReporte1", "ulListaErrorReporte1", data.errores);
                            } else {
                                var l_T_GENM_PLAN_VIGILANCIA_dS = data.l_T_GENM_PLAN_VIGILANCIA_dS;
                                $("#l_T_Genm_Plan_Vigilancia_Id_rpt1").data("kendoComboBox").value("");
                                $("#l_T_Genm_Plan_Vigilancia_Id_rpt1").data("kendoComboBox").text("");
                                $("#l_T_Genm_Plan_Vigilancia_Id_rpt1").data("kendoComboBox").setDataSource();


                                


                                var lObjeto = [];
                                lObjeto.push({
                                    value: "",
                                    text: "[SELECCIONE]"
                                });
                                $.each(l_T_GENM_PLAN_VIGILANCIA_dS, function (index, value) {
                                    var Objeto = {
                                        value: value.XID_PLAN_VIGILANCIA_DS,
                                        text: value.DESCRIPCION_ANO
                                    }
                                    lObjeto.push(Objeto);
                                });
                                var multiselect = $("#l_T_Genm_Plan_Vigilancia_Id_rpt1").data("kendoComboBox");
                                multiselect.setDataSource(lObjeto);
                            }
                            desbloqObject();
                        }
                    }).fail(function (jqxhr, textStatus, error) {
                        var err = textStatus + ', ' + error;
                        desbloqObject();
                    });
                }

                else
                {
                    var lObjetoPlan = [];
                    lObjetoPlan.push({
                        value: "",
                        text: "[SELECCIONE]"
                    });
                    $("#l_T_Genm_Plan_Vigilancia_Id_rpt1").data("kendoComboBox").value("");
                    $("#l_T_Genm_Plan_Vigilancia_Id_rpt1").data("kendoComboBox").text("");
                    $("#l_T_Genm_Plan_Vigilancia_Id_rpt1").data("kendoComboBox").setDataSource(lObjetoPlan);
                }
                //Tipo Actividad
                var lObjetoActividad = [];
                var multiselectAct = $("#l_T_Mae_Tipo_Actividad_ds_rpt1").data("kendoMultiSelect");
                multiselectAct.setDataSource(lObjetoActividad);
                multiselectAct.value([]);

                //Giro
                var lObjetoGiro = [];
                lObjetoGiro.push({
                    value: "",
                    text: "[SELECCIONE]"
                });
                $("#l_T_Genm_Giro_rpt1").data("kendoComboBox").value("");
                $("#l_T_Genm_Giro_rpt1").data("kendoComboBox").text("");
                $("#l_T_Genm_Giro_rpt1").data("kendoComboBox").setDataSource(lObjetoGiro);

                //Mes
                var lObjetoMes = [];
                var multiselectMes = $("#l_T_Genm_Mes_rpt1").data("kendoMultiSelect");
                multiselectMes.setDataSource(lObjetoMes);
                multiselectMes.value([]);

                //Inspector
                var lObjetoinspectro = [];
                var multiselectInspector = $("#l_T_Genm_Inspector_rpt1").data("kendoMultiSelect");
                multiselectInspector.setDataSource(lObjetoinspectro);
                multiselectInspector.value([]);

                //Habilitacion
                var lObjetoHabilitacion = [];
                var multiselecthabilitacion = $("#l_T_Genm_Habilitacion_rpt1").data("kendoMultiSelect");
                multiselecthabilitacion.setDataSource(lObjetoHabilitacion);
                multiselecthabilitacion.value([]);
            }
        }
    });

    $("#l_T_Genm_Plan_Vigilancia_Id_rpt1").css("width", "100%").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {

            $("#div_Report1").html('');

            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            } else {
                if ($.trim($("#l_T_Genm_Plan_Vigilancia_Id_rpt1").data("kendoComboBox").value()) != "" && $("#l_T_Genm_Plan_Vigilancia_Id_rpt1").data("kendoComboBox").value() != null) {

                    $.ajax({
                        datatype: 'json',
                        url: '/RptVigilanciaAdmin/GetTipoActividad',
                        type: 'POST',
                        contentType: "application/json",
                        data: JSON.stringify({
                            Id_Coordinacion_Tecnica: $.trim($("#l_T_Genm_Coordinacion_Tecnica_rpt1").data("kendoComboBox").value())
                            , Id_Plan_Vigi_Anual_ds: $.trim($("#l_T_Genm_Plan_Vigilancia_Id_rpt1").data("kendoComboBox").value())
                        }),
                        beforeSend: function () {
                            bloquoteObject();
                        },
                        success: function (data) {

                            if (!data.rpta) {
                                errorAddModelo("divErrorReporte1", "ulListaErrorReporte1", data.errores);
                            } else {

                                var l_TMAE_TIPO_ACTIVIDAD_DS = data.l_TMAE_TIPO_ACTIVIDAD_DS;

                                //console.log(l_TMAE_TIPO_ACTIVIDAD_DS);

                                var cant = l_TMAE_TIPO_ACTIVIDAD_DS.length;
                                var lObjeto = [];
                                var multiselect = $("#l_T_Mae_Tipo_Actividad_ds_rpt1").data("kendoMultiSelect");
                                multiselect.setDataSource(lObjeto);
                                multiselect.value([]);

                                if (cant > 0) {
                                    lObjeto.push({
                                        value: 0,
                                        text: "TODOS"
                                    });

                                    $.each(l_TMAE_TIPO_ACTIVIDAD_DS, function (index, value) {
                                        var Objeto = {
                                            value: value.ID_TIPO_ACTIVIDAD_DS,
                                            text: value.DESCRIPCION
                                        }
                                        lObjeto.push(Objeto);
                                    });
                                    var multiselect = $("#l_T_Mae_Tipo_Actividad_ds_rpt1").data("kendoMultiSelect");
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
                    //Tipo Actividad
                    var lObjetoActividad = [];
                    var multiselectAct = $("#l_T_Mae_Tipo_Actividad_ds_rpt1").data("kendoMultiSelect");
                    multiselectAct.setDataSource(lObjetoActividad);
                    multiselectAct.value([]);
                }


                //Mes
                var lObjetoMes = [];
                var multiselectMes = $("#l_T_Genm_Mes_rpt1").data("kendoMultiSelect");
                multiselectMes.setDataSource(lObjetoMes);
                multiselectMes.value([]);

                //Giro
                var lObjetoGiro = [];
                lObjetoGiro.push({
                    value: "",
                    text: "[SELECCIONE]"
                });
                $("#l_T_Genm_Giro_rpt1").data("kendoComboBox").value("");
                $("#l_T_Genm_Giro_rpt1").data("kendoComboBox").text("");
                $("#l_T_Genm_Giro_rpt1").data("kendoComboBox").setDataSource(lObjetoGiro);

                //Inspector
                var lObjetoinspectro = [];
                var multiselectInspector = $("#l_T_Genm_Inspector_rpt1").data("kendoMultiSelect");
                multiselectInspector.setDataSource(lObjetoinspectro);
                multiselectInspector.value([]);

                //Habilitacion
                var lObjetoHabilitacion = [];
                var multiselecthabilitacion = $("#l_T_Genm_Habilitacion_rpt1").data("kendoMultiSelect");
                multiselecthabilitacion.setDataSource(lObjetoHabilitacion);
                multiselecthabilitacion.value([]);


            }
        }
    });


    $("#l_T_Mae_Tipo_Actividad_ds_rpt1").kendoMultiSelect({
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function (e) {

            $("#div_Report1").html('');

            //Mes
            var lObjetoMes = [];
            var multiselectMes = $("#l_T_Genm_Mes_rpt1").data("kendoMultiSelect");
            multiselectMes.setDataSource(lObjetoMes);
            multiselectMes.value([]);

            //Giro
            var lObjetoGiro = [];
            lObjetoGiro.push({
                value: "",
                text: "[SELECCIONE]"
            });
            $("#l_T_Genm_Giro_rpt1").data("kendoComboBox").value("");
            $("#l_T_Genm_Giro_rpt1").data("kendoComboBox").text("");
            $("#l_T_Genm_Giro_rpt1").data("kendoComboBox").setDataSource(lObjetoGiro);

            //Inspector
            var lObjetoinspectro = [];
            var multiselectInspector = $("#l_T_Genm_Inspector_rpt1").data("kendoMultiSelect");
            multiselectInspector.setDataSource(lObjetoinspectro);
            multiselectInspector.value([]);

            //Habilitacion
            var lObjetoHabilitacion = [];
            var multiselecthabilitacion = $("#l_T_Genm_Habilitacion_rpt1").data("kendoMultiSelect");
            multiselecthabilitacion.setDataSource(lObjetoHabilitacion);
            multiselecthabilitacion.value([]);

            if ($("#l_T_Mae_Tipo_Actividad_ds_rpt1").data("kendoMultiSelect").value().indexOf(0) >= 0) {
                this.value([0]);
            }

            if ($("#l_T_Mae_Tipo_Actividad_ds_rpt1").data("kendoMultiSelect").value().length>0) {
                //console.log('manuel');

                $.ajax({
                    datatype: 'json',
                    url: '/RptVigilanciaAdmin/GetMesActividad',
                    type: 'POST',
                    contentType: "application/json",
                    data: JSON.stringify({
                        Id_Coordinacion_Tecnica: $.trim($("#l_T_Genm_Coordinacion_Tecnica_rpt1").data("kendoComboBox").value())
                        , Id_Plan_Vigi_Anual_ds: $.trim($("#l_T_Genm_Plan_Vigilancia_Id_rpt1").data("kendoComboBox").value())
                        , Id_Tipo_Actividad_Anual_ds: $.trim($("#l_T_Mae_Tipo_Actividad_ds_rpt1").data("kendoMultiSelect").value().join())
                    }),
                    beforeSend: function () {
                        bloquoteObject();
                    },
                    success: function (data) {

                        if (!data.rpta) {
                            errorAddModelo("divErrorReporte1", "ulListaErrorReporte1", data.errores);
                        } else {
                            var l_TMAE_MES = data.l_TMAE_MES;

                            //console.log(l_TMAE_MES);

                            var cant = l_TMAE_MES.length;
                            var lObjeto = [];
                            var multiselect = $("#l_T_Genm_Mes_rpt1").data("kendoMultiSelect");
                            multiselect.setDataSource(lObjeto);
                            multiselect.value([]);

                            if (cant > 0) {
                                lObjeto.push({
                                    value: 0,
                                    text: "TODOS"
                                });

                                $.each(l_TMAE_MES, function (index, value) {
                                    var Objeto = {
                                        value: value.ID_MES,
                                        text: value.DESCRIPCION
                                    }
                                    lObjeto.push(Objeto);
                                });
                                var multiselect = $("#l_T_Genm_Mes_rpt1").data("kendoMultiSelect");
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
                //Mes
                var lObjetoMes = [];
                var multiselectMes = $("#l_T_Genm_Mes_rpt1").data("kendoMultiSelect");
                multiselectMes.setDataSource(lObjetoMes);
                multiselectMes.value([]);

                //Giro
                var lObjetoGiro = [];
                lObjetoGiro.push({
                    value: "",
                    text: "[SELECCIONE]"
                });
                $("#l_T_Genm_Giro_rpt1").data("kendoComboBox").value("");
                $("#l_T_Genm_Giro_rpt1").data("kendoComboBox").text("");
                $("#l_T_Genm_Giro_rpt1").data("kendoComboBox").setDataSource(lObjetoGiro);

                //Inspector
                var lObjetoinspectro = [];
                var multiselectInspector = $("#l_T_Genm_Inspector_rpt1").data("kendoMultiSelect");
                multiselectInspector.setDataSource(lObjetoinspectro);
                multiselectInspector.value([]);

                //Habilitacion
                var lObjetoHabilitacion = [];
                var multiselecthabilitacion = $("#l_T_Genm_Habilitacion_rpt1").data("kendoMultiSelect");
                multiselecthabilitacion.setDataSource(lObjetoHabilitacion);
                multiselecthabilitacion.value([]);
            }

        }
    });


    $("#l_T_Genm_Mes_rpt1").kendoMultiSelect({
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function (e) {

            $("#div_Report1").html('');

            //console.log($("#l_T_Genm_Mes_rpt1").data("kendoMultiSelect").value().indexOf(0));
            if ($("#l_T_Genm_Mes_rpt1").data("kendoMultiSelect").value().indexOf(0) >= 0) {
                this.value([0]);
            }

            if ($("#l_T_Genm_Mes_rpt1").data("kendoMultiSelect").value().length > 0)
            {
                $.ajax({
                    datatype: 'json',
                    url: '/RptVigilanciaAdmin/GetInspector',
                    type: 'POST',
                    contentType: "application/json",
                    data: JSON.stringify({
                        Id_Coordinacion_Tecnica: $.trim($("#l_T_Genm_Coordinacion_Tecnica_rpt1").data("kendoComboBox").value())
                        , Id_Plan_Vigi_Anual_ds: $.trim($("#l_T_Genm_Plan_Vigilancia_Id_rpt1").data("kendoComboBox").value())
                        , Id_Tipo_Actividad_Anual_ds: $.trim($("#l_T_Mae_Tipo_Actividad_ds_rpt1").data("kendoMultiSelect").value().join())
                        , Id_Mes: $.trim($("#l_T_Genm_Mes_rpt1").data("kendoMultiSelect").value().join())
                    }),
                    beforeSend: function () {
                        bloquoteObject();
                    },
                    success: function (data) {

                        if (!data.rpta) {
                            errorAddModelo("divErrorReporte1", "ulListaErrorReporte1", data.errores);
                        } else {
                            var l_TGENM_INSPECTOR = data.l_TGENM_INSPECTOR;

                            //console.log(l_TGENM_INSPECTOR);

                            var cant = l_TGENM_INSPECTOR.length;
                            var lObjeto = [];
                            var multiselect = $("#l_T_Genm_Inspector_rpt1").data("kendoMultiSelect");
                            multiselect.setDataSource(lObjeto);
                            multiselect.value([]);

                            if (cant > 0) {
                                lObjeto.push({
                                    value: 0,
                                    text: "TODOS"
                                });

                                $.each(l_TGENM_INSPECTOR, function (index, value) {
                                    var Objeto = {
                                        value: value.ID_INSPECTOR,
                                        text: value.XNOMBRECOMPLETO_INSPECTOR
                                    }
                                    lObjeto.push(Objeto);
                                });
                                var multiselect = $("#l_T_Genm_Inspector_rpt1").data("kendoMultiSelect");
                                multiselect.setDataSource(lObjeto);
                                multiselect.value([]);
                            }


                            //Giro
                            $("#l_T_Genm_Giro_rpt1").data("kendoComboBox").value("");
                            $("#l_T_Genm_Giro_rpt1").data("kendoComboBox").text("");
                            var lObjetoGiro = [];
                            lObjetoGiro.push({
                                value: "",
                                text: "[SELECCIONE]"
                            });
                            $("#l_T_Genm_Giro_rpt1").data("kendoComboBox").setDataSource(lObjetoGiro);

                            //Habilitacion
                            var lObjetoHabilitacion = [];
                            var multiselecthabilitacion = $("#l_T_Genm_Habilitacion_rpt1").data("kendoMultiSelect");
                            multiselecthabilitacion.setDataSource(lObjetoHabilitacion);
                            multiselecthabilitacion.value([]);

                        }
                        desbloqObject();
                    }
                }).fail(function (jqxhr, textStatus, error) {
                    var err = textStatus + ', ' + error;
                    desbloqObject();
                });
            }
            else {
                var lObjInspector = [];
                var multiselectInspector = $("#l_T_Genm_Inspector_rpt1").data("kendoMultiSelect");
                multiselectInspector.setDataSource(lObjInspector);
                multiselectInspector.value([]);


                //Giro
                var lObjetoGiro = [];
                lObjetoGiro.push({
                    value: "",
                    text: "[SELECCIONE]"
                });
                $("#l_T_Genm_Giro_rpt1").data("kendoComboBox").value("");
                $("#l_T_Genm_Giro_rpt1").data("kendoComboBox").text("");
                $("#l_T_Genm_Giro_rpt1").data("kendoComboBox").setDataSource(lObjetoGiro);

                var lObjHabilitacion = [];
                var multiselectHabilitacion = $("#l_T_Genm_Habilitacion_rpt1").data("kendoMultiSelect");
                multiselectHabilitacion.setDataSource(lObjHabilitacion);
                multiselectHabilitacion.value([]);

            }


        }
    });

    $("#l_T_Genm_Inspector_rpt1").kendoMultiSelect({
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function (e) {

            $("#div_Report1").html('');

            //console.log($("#l_T_Genm_Inspector_rpt1").data("kendoMultiSelect").value().indexOf(0));
            if ($("#l_T_Genm_Inspector_rpt1").data("kendoMultiSelect").value().indexOf(0) >= 0) {
                this.value([0]);
            }

            if ($("#l_T_Genm_Inspector_rpt1").data("kendoMultiSelect").value().length > 0) {
                $.ajax({
                    datatype: 'json',
                    url: '/RptVigilanciaAdmin/GetGiroPlanVigi',
                    type: 'POST',
                    contentType: "application/json",
                    data: JSON.stringify({
                        Id_Coordinacion_Tecnica: $.trim($("#l_T_Genm_Coordinacion_Tecnica_rpt1").data("kendoComboBox").value())
                        , Id_Plan_Vigi_Anual_ds: $.trim($("#l_T_Genm_Plan_Vigilancia_Id_rpt1").data("kendoComboBox").value())
                        , Id_Tipo_Actividad_Anual_ds: $.trim($("#l_T_Mae_Tipo_Actividad_ds_rpt1").data("kendoMultiSelect").value().join())
                        , Id_Mes: $.trim($("#l_T_Genm_Mes_rpt1").data("kendoMultiSelect").value().join())
                        , Id_Inspector: $.trim($("#l_T_Genm_Inspector_rpt1").data("kendoMultiSelect").value().join())
                    }),
                    beforeSend: function () {
                        bloquoteObject();
                    },
                    success: function (data) {

                        if (!data.rpta) {
                            errorAddModelo("divErrorReporte1", "ulListaErrorReporte1", data.errores);
                        } else {
                            var l_TGENM_GIRO = data.l_TGENM_GIRO;

                            $("#l_T_Genm_Giro_rpt1").data("kendoComboBox").value("");
                            $("#l_T_Genm_Giro_rpt1").data("kendoComboBox").text("");
                            $("#l_T_Genm_Giro_rpt1").data("kendoComboBox").setDataSource();

                            var lObjeto = [];
                            lObjeto.push({
                                value: "",
                                text: "[SELECCIONE]"
                            });
                            $.each(l_TGENM_GIRO, function (index, value) {
                                var Objeto = {
                                    value: value.XGIRO,
                                    text: value.DESCRIPCION
                                }
                                lObjeto.push(Objeto);
                            });
                            var multiselect = $("#l_T_Genm_Giro_rpt1").data("kendoComboBox");
                            multiselect.setDataSource(lObjeto);

                            //Habilitacion
                            var lObjetoHabilitacion = [];
                            var multiselecthabilitacion = $("#l_T_Genm_Habilitacion_rpt1").data("kendoMultiSelect");
                            multiselecthabilitacion.setDataSource(lObjetoHabilitacion);
                            multiselecthabilitacion.value([]);

                        }
                        desbloqObject();
                    }
                }).fail(function (jqxhr, textStatus, error) {
                    var err = textStatus + ', ' + error;
                    desbloqObject();
                });
            }

            else {

                //Giro
                var lObjetoGiro = [];
                lObjetoGiro.push({
                    value: "",
                    text: "[SELECCIONE]"
                });
                $("#l_T_Genm_Giro_rpt1").data("kendoComboBox").value("");
                $("#l_T_Genm_Giro_rpt1").data("kendoComboBox").text("");
                $("#l_T_Genm_Giro_rpt1").data("kendoComboBox").setDataSource(lObjetoGiro);

                var lObjHabilitacion = [];
                var multiselectHabilitacion = $("#l_T_Genm_Habilitacion_rpt1").data("kendoMultiSelect");
                multiselectHabilitacion.setDataSource(lObjHabilitacion);
                multiselectHabilitacion.value([]);
            }
        }
    });

    $("#l_T_Genm_Giro_rpt1").css("width", "100%").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {

            $("#div_Report1").html('');

            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            } else {
                if ($.trim($("#l_T_Genm_Giro_rpt1").data("kendoComboBox").value()) != "" && $("#l_T_Genm_Giro_rpt1").data("kendoComboBox").value() != null) {

                    $.ajax({
                        datatype: 'json',
                        url: '/RptVigilanciaAdmin/GetHabilitacion',
                        type: 'POST',
                        contentType: "application/json",
                        data: JSON.stringify({
                            Id_Coordinacion_Tecnica: $.trim($("#l_T_Genm_Coordinacion_Tecnica_rpt1").data("kendoComboBox").value())
                            , Id_Plan_Vigi_Anual_ds: $.trim($("#l_T_Genm_Plan_Vigilancia_Id_rpt1").data("kendoComboBox").value())
                            , Id_Tipo_Actividad_Anual_ds: $.trim($("#l_T_Mae_Tipo_Actividad_ds_rpt1").data("kendoMultiSelect").value().join())
                            , Id_Mes: $.trim($("#l_T_Genm_Mes_rpt1").data("kendoMultiSelect").value().join())
                            , Id_Inspector: $.trim($("#l_T_Genm_Inspector_rpt1").data("kendoMultiSelect").value().join())
                            , Id_Giro: $.trim($("#l_T_Genm_Giro_rpt1").data("kendoComboBox").value())
                        }),
                        beforeSend: function () {
                            bloquoteObject();
                        },
                        success: function (data) {

                            if (!data.rpta) {
                                errorAddModelo("divErrorReporte1", "ulListaErrorReporte1", data.errores);
                            } else {
                                var l_TGENM_HABILITACION = data.l_TGENM_HABILITACION;

                                //console.log(l_TGENM_HABILITACION);

                                var cant = l_TGENM_HABILITACION.length;
                                var lObjeto = [];
                                var multiselect = $("#l_T_Genm_Habilitacion_rpt1").data("kendoMultiSelect");
                                multiselect.setDataSource(lObjeto);
                                multiselect.value([]);

                                if (cant > 0) {
                                    lObjeto.push({
                                        value: 0,
                                        text: "TODOS"
                                    });

                                    $.each(l_TGENM_HABILITACION, function (index, value) {
                                        var Objeto = {
                                            value: value.ID_HABILITACION,
                                            text: value.DESCRIPCION
                                        }
                                        lObjeto.push(Objeto);
                                    });
                                    var multiselect = $("#l_T_Genm_Habilitacion_rpt1").data("kendoMultiSelect");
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
                    var lObjHabilitacion = [];
                    var multiselectHabilitacion = $("#l_T_Genm_Habilitacion_rpt1").data("kendoMultiSelect");
                    multiselectHabilitacion.setDataSource(lObjHabilitacion);
                    multiselectHabilitacion.value([]);
                }

            }
        }
    });

    $("#l_T_Genm_Habilitacion_rpt1").kendoMultiSelect({
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function (e) {

            $("#div_Report1").html('');

            //console.log($("#l_T_Genm_Habilitacion_rpt1").data("kendoMultiSelect").value().indexOf(0));
            if ($("#l_T_Genm_Habilitacion_rpt1").data("kendoMultiSelect").value().indexOf(0) >= 0) {
                this.value([0]);
            }
        }
    });



    $("#l_T_Genm_Coordinacion_Tecnica_5").css("width", "100%").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            } else {
                if ($.trim($("#l_T_Genm_Coordinacion_Tecnica_5").data("kendoComboBox").value()) != "" && $("#l_T_Genm_Coordinacion_Tecnica_5").data("kendoComboBox").value() != null)
                {

                    $.ajax({
                        datatype: 'json',
                        url: '/PlanVigilanciaRptAdmin/GetPlanVigilancia',
                        type: 'POST',
                        contentType: "application/json",
                        data: JSON.stringify({
                            Id_Coordinacion_Tecnica: $.trim($("#l_T_Genm_Coordinacion_Tecnica_5").data("kendoComboBox").value())
                        }),
                        beforeSend: function () {
                            bloquoteObject();
                        },
                        success: function (data) {

                            if (!data.rpta) {
                                errorAddModelo("divErrorReporte1", "ulListaErrorReporte1", data.errores);
                            } else {
                                var l_T_GENM_PLAN_VIGILANCIA_dS = data.l_T_GENM_PLAN_VIGILANCIA_dS;

                                var lObjetoPV = [];
                                var multiselectPV = $("#l_T_Genm_Plan_Vigilancia_Id_rpt5").data("kendoComboBox");
                                multiselectPV.setDataSource(lObjetoPV);
                                multiselectPV.value([]);

                                var lObjetoMes = [];
                                var multiselectMes = $("#l_T_Genm_Mes_Id_rpt5").data("kendoMultiSelect");
                                multiselectMes.setDataSource(lObjetoMes);
                                multiselectMes.value([]);

                                var lObjetoGir = [];
                                var multiselectGir = $("#l_T_Genm_Giro_Id_rpt5").data("kendoMultiSelect");
                                multiselectGir.setDataSource(lObjetoGir);
                                multiselectGir.value([]);

                                var lObjetoHab = [];
                                var multiselectHab = $("#l_T_Genm_Habilitacion_Id_rpt5").data("kendoMultiSelect");
                                multiselectHab.setDataSource(lObjetoHab);
                                multiselectHab.value([]);

                                var lObjetoEstado = [];
                                var multiselectEstado = $("#l_T_Estado_Id_rpt5").data("kendoComboBox");
                                multiselectEstado.setDataSource(lObjetoEstado);
                                multiselectEstado.value([]);

                                var lObjetoInsp = [];
                                var multiselectInsp = $("#Id_Inspector_rpt5").data("kendoMultiSelect");
                                multiselectInsp.setDataSource(lObjetoInsp);
                                multiselectInsp.value([]);


                                var lObjeto = [];
                                lObjeto.push({
                                    value: "",
                                    text: "[SELECCIONE]"
                                });
                                $.each(l_T_GENM_PLAN_VIGILANCIA_dS, function (index, value) {
                                    var Objeto = {
                                        value: value.XID_PLAN_VIGILANCIA_DS,
                                        text: value.DESCRIPCION_ANO
                                    }
                                    lObjeto.push(Objeto);
                                });
                                var multiselect = $("#l_T_Genm_Plan_Vigilancia_Id_rpt5").data("kendoComboBox");
                                multiselect.setDataSource(lObjeto);
                            }
                            desbloqObject();
                        }
                    }).fail(function (jqxhr, textStatus, error) {
                        var err = textStatus + ', ' + error;
                        desbloqObject();
                    });

                } else {
                    var lObjetoPV = [];
                    var multiselectPV = $("#l_T_Genm_Plan_Vigilancia_Id_rpt5").data("kendoComboBox");
                    multiselectPV.setDataSource(lObjetoPV);
                    multiselectPV.value([]);

                    var lObjetoMes = [];
                    var multiselectMes = $("#l_T_Genm_Mes_Id_rpt5").data("kendoMultiSelect");
                    multiselectMes.setDataSource(lObjetoMes);
                    multiselectMes.value([]);

                    var lObjetoGir = [];
                    var multiselectGir = $("#l_T_Genm_Giro_Id_rpt5").data("kendoMultiSelect");
                    multiselectGir.setDataSource(lObjetoGir);
                    multiselectGir.value([]);

                    var lObjetoHab = [];
                    var multiselectHab = $("#l_T_Genm_Habilitacion_Id_rpt5").data("kendoMultiSelect");
                    multiselectHab.setDataSource(lObjetoHab);
                    multiselectHab.value([]);

                    var lObjetoEstado = [];
                    var multiselectEstado = $("#l_T_Estado_Id_rpt5").data("kendoComboBox");
                    multiselectEstado.setDataSource(lObjetoEstado);
                    multiselectEstado.value([]);

                    var lObjetoInsp = [];
                    var multiselectInsp = $("#Id_Inspector_rpt5").data("kendoMultiSelect");
                    multiselectInsp.setDataSource(lObjetoInsp);
                    multiselectInsp.value([]);

                }


            }
        }
    });

    $("#l_T_Genm_Plan_Vigilancia_Id_rpt5").css("width", "100%").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            } else {

                if ($.trim($("#l_T_Genm_Plan_Vigilancia_Id_rpt5").data("kendoComboBox").value()) != "" && $("#l_T_Genm_Plan_Vigilancia_Id_rpt5").data("kendoComboBox").value() != null)
                {

                    $.ajax({
                        datatype: 'json',
                        url: '/PlanVigilanciaRptAdmin/GetMesPV',
                        type: 'POST',
                        contentType: "application/json",
                        data: JSON.stringify({
                            Id_Coordinacion_Tecnica: $.trim($("#l_T_Genm_Coordinacion_Tecnica_5").data("kendoComboBox").value()),
                            Id_Plan_Vigilancia: $.trim($("#l_T_Genm_Plan_Vigilancia_Id_rpt5").data("kendoComboBox").value())
                        }),
                        beforeSend: function () {
                            bloquoteObject();
                        },
                        success: function (data) {

                            if (!data.rpta) {
                                errorAddModelo("divErrorReporte5", "ulListaErrorReporte5", data.errores);
                            } else {
                                var l_T_Mae_Mes = data.data;
                                var cant = l_T_Mae_Mes.length;
                                //console.log(l_T_Mae_Mes.length);


                                var lObjetoMes = [];
                                var multiselectMes = $("#l_T_Genm_Mes_Id_rpt5").data("kendoMultiSelect");
                                multiselectMes.setDataSource(lObjetoMes);
                                multiselectMes.value([]);

                                var lObjetoGir = [];
                                var multiselectGir = $("#l_T_Genm_Giro_Id_rpt5").data("kendoMultiSelect");
                                multiselectGir.setDataSource(lObjetoGir);
                                multiselectGir.value([]);

                                var lObjetoHab = [];
                                var multiselectHab = $("#l_T_Genm_Habilitacion_Id_rpt5").data("kendoMultiSelect");
                                multiselectHab.setDataSource(lObjetoHab);
                                multiselectHab.value([]);

                                var lObjetoEstado = [];
                                var multiselectEstado = $("#l_T_Estado_Id_rpt5").data("kendoComboBox");
                                multiselectEstado.setDataSource(lObjetoEstado);
                                multiselectEstado.value([]);

                                var lObjetoInsp = [];
                                var multiselectInsp = $("#Id_Inspector_rpt5").data("kendoMultiSelect");
                                multiselectInsp.setDataSource(lObjetoInsp);
                                multiselectInsp.value([]);

                                if (cant > 0) {

                                    lObjetoMes.push({
                                        value: 0,
                                        text: "TODOS"
                                    });
                                    $.each(l_T_Mae_Mes, function (index, value) {
                                        var Objeto = {
                                            value: value.ID_MES,
                                            text: value.DESCRIPCION
                                        }
                                        lObjetoMes.push(Objeto);
                                    });

                                    multiselect = $("#l_T_Genm_Mes_Id_rpt5").data("kendoMultiSelect");
                                    multiselect.setDataSource(lObjetoMes);
                                    multiselect.value([]);
                                    //console.log(lObjetoMes);
                                }
                            }
                            desbloqObject();
                        }
                    }).fail(function (jqxhr, textStatus, error) {
                        var err = textStatus + ', ' + error;
                        desbloqObject();
                    });


                } else {
                    var lObjetoMes = [];
                    var multiselectMes = $("#l_T_Genm_Mes_Id_rpt5").data("kendoMultiSelect");
                    multiselectMes.setDataSource(lObjetoMes);
                    multiselectMes.value([]);

                    var lObjetoGir = [];
                    var multiselectGir = $("#l_T_Genm_Giro_Id_rpt5").data("kendoMultiSelect");
                    multiselectGir.setDataSource(lObjetoGir);
                    multiselectGir.value([]);

                    var lObjetoHab = [];
                    var multiselectHab = $("#l_T_Genm_Habilitacion_Id_rpt5").data("kendoMultiSelect");
                    multiselectHab.setDataSource(lObjetoHab);
                    multiselectHab.value([]);

                    var lObjetoEstado = [];
                    var multiselectEstado = $("#l_T_Estado_Id_rpt5").data("kendoComboBox");
                    multiselectEstado.setDataSource(lObjetoEstado);
                    multiselectEstado.value([]);

                    var lObjetoInsp = [];
                    var multiselectInsp = $("#Id_Inspector_rpt5").data("kendoMultiSelect");
                    multiselectInsp.setDataSource(lObjetoInsp);
                    multiselectInsp.value([]);
                }

            }
        }
    });

    $("#l_T_Genm_Mes_Id_rpt5").kendoMultiSelect({
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function (e) {
            if ($("#l_T_Genm_Mes_Id_rpt5").data("kendoMultiSelect").value().indexOf(0) >= 0) {
                this.value([0]);

            }

            if ($.trim($("#l_T_Genm_Mes_Id_rpt5").data("kendoMultiSelect").value()) != "" && $("#l_T_Genm_Mes_Id_rpt5").data("kendoMultiSelect").value() != null)
            {

                $.ajax({
                    datatype: 'json',
                    url: '/PlanVigilanciaRptAdmin/GetGiroPVPlanifi',
                    type: 'POST',
                    contentType: "application/json",
                    data: JSON.stringify({
                        Id_Coordinacion_Tecnica: $.trim($("#l_T_Genm_Coordinacion_Tecnica_5").data("kendoComboBox").value()),
                        Id_Plan_Vigilancia: $.trim($("#l_T_Genm_Plan_Vigilancia_Id_rpt5").data("kendoComboBox").value()),
                        Id_Mes: $("#l_T_Genm_Mes_Id_rpt5").data("kendoMultiSelect").value().join()
                    }),
                    beforeSend: function () {
                        bloquoteObject();
                    },
                    success: function (data) {

                        if (!data.rpta) {
                            errorAddModelo("divErrorReporte5", "ulListaErrorReporte5", data.errores);
                        } else {
                            var l_T_GENM_GIRO = data.l_T_GENM_GIRO;
                            var cant = l_T_GENM_GIRO.length;
                            //console.log(l_T_GENM_GIRO.length);

                            var lObjetoGir = [];
                            var multiselectGir = $("#l_T_Genm_Giro_Id_rpt5").data("kendoMultiSelect");
                            multiselectGir.setDataSource(lObjetoGir);
                            multiselectGir.value([]);

                            var lObjetoHab = [];
                            var multiselectHab = $("#l_T_Genm_Habilitacion_Id_rpt5").data("kendoMultiSelect");
                            multiselectHab.setDataSource(lObjetoHab);
                            multiselectHab.value([]);

                            var lObjetoEstado = [];
                            var multiselectEstado = $("#l_T_Estado_Id_rpt5").data("kendoComboBox");
                            multiselectEstado.setDataSource(lObjetoEstado);
                            multiselectEstado.value([]);

                            var lObjetoInsp = [];
                            var multiselectInsp = $("#Id_Inspector_rpt5").data("kendoMultiSelect");
                            multiselectInsp.setDataSource(lObjetoInsp);
                            multiselectInsp.value([]);

                            if (cant > 0) {

                                lObjetoGir.push({
                                    value: 0,
                                    text: "TODOS"
                                });
                                $.each(l_T_GENM_GIRO, function (index, value) {
                                    var Objeto = {
                                        value: value.ID_GIRO,
                                        text: value.DESCRIPCION
                                    }
                                    lObjetoGir.push(Objeto);
                                });

                                multiselect = $("#l_T_Genm_Giro_Id_rpt5").data("kendoMultiSelect");
                                multiselect.setDataSource(lObjetoGir);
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

                var lObjetoGir = [];
                var multiselectGir = $("#l_T_Genm_Giro_Id_rpt5").data("kendoMultiSelect");
                multiselectGir.setDataSource(lObjetoGir);
                multiselectGir.value([]);

                var lObjetoHab = [];
                var multiselectHab = $("#l_T_Genm_Habilitacion_Id_rpt5").data("kendoMultiSelect");
                multiselectHab.setDataSource(lObjetoHab);
                multiselectHab.value([]);

                var lObjetoEstado = [];
                var multiselectEstado = $("#l_T_Estado_Id_rpt5").data("kendoComboBox");
                multiselectEstado.setDataSource(lObjetoEstado);
                multiselectEstado.value([]);

                var lObjetoInsp = [];
                var multiselectInsp = $("#Id_Inspector_rpt5").data("kendoMultiSelect");
                multiselectInsp.setDataSource(lObjetoInsp);
                multiselectInsp.value([]);

            }

        }
    });

    $("#l_T_Genm_Giro_Id_rpt5").kendoMultiSelect({        
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            //console.log('1');
            if ($("#l_T_Genm_Giro_Id_rpt5").data("kendoMultiSelect").value().indexOf(0) >= 0) {
                this.value([0]);

            }

            if ($.trim($("#l_T_Genm_Giro_Id_rpt5").data("kendoMultiSelect").value()) != "" && $("#l_T_Genm_Giro_Id_rpt5").data("kendoMultiSelect").value() != null)
            {

                $.ajax({
                    datatype: 'json',
                    url: '/PlanVigilanciaRptAdmin/GetHabiliPVPlanifi',
                    type: 'POST',
                    contentType: "application/json",
                    data: JSON.stringify({
                        Id_Giro: $("#l_T_Genm_Giro_Id_rpt5").data("kendoMultiSelect").value().join(),
                        Id_Plan_Vigilancia: $.trim($("#l_T_Genm_Plan_Vigilancia_Id_rpt5").data("kendoComboBox").value()),
                        Id_Mes: $("#l_T_Genm_Mes_Id_rpt5").data("kendoMultiSelect").value().join()
                    }),
                    beforeSend: function () {
                        bloquoteObject();
                    },
                    success: function (data) {

                        if (!data.rpta) {
                            errorAddModelo("divErrorReporte5", "ulListaErrorReporte5", data.errores);
                        } else {
                            var l_T_GENM_HABILITACION = data.l_T_GENM_HABILITACION;
                            var cant = l_T_GENM_HABILITACION.length;

                            var lObjetoHab = [];
                            var multiselectHab = $("#l_T_Genm_Habilitacion_Id_rpt5").data("kendoMultiSelect");
                            multiselectHab.setDataSource(lObjetoHab);
                            multiselectHab.value([]);

                            var lObjetoEstado = [];
                            var multiselectEstado = $("#l_T_Estado_Id_rpt5").data("kendoComboBox");
                            multiselectEstado.setDataSource(lObjetoEstado);
                            multiselectEstado.value([]);

                            var lObjetoInsp = [];
                            var multiselectInsp = $("#Id_Inspector_rpt5").data("kendoMultiSelect");
                            multiselectInsp.setDataSource(lObjetoInsp);
                            multiselectInsp.value([]);

                            if (cant > 0) {
                                lObjetoHab.push({
                                    value: 0,
                                    text: "TODOS"
                                });

                                $.each(l_T_GENM_HABILITACION, function (index, value) {
                                    var Objeto = {
                                        value: value.ID_HABILITACION,
                                        text: value.DESCRIPCION
                                    }
                                    lObjetoHab.push(Objeto);
                                });
                                var multiselect = $("#l_T_Genm_Habilitacion_Id_rpt5").data("kendoMultiSelect");
                                multiselect.setDataSource(lObjetoHab);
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
                var lObjetoHab = [];
                var multiselectHab = $("#l_T_Genm_Habilitacion_Id_rpt5").data("kendoMultiSelect");
                multiselectHab.setDataSource(lObjetoHab);
                multiselectHab.value([]);

                var lObjetoEstado = [];
                var multiselectEstado = $("#l_T_Estado_Id_rpt5").data("kendoComboBox");
                multiselectEstado.setDataSource(lObjetoEstado);
                multiselectEstado.value([]);

                var lObjetoInsp = [];
                var multiselectInsp = $("#Id_Inspector_rpt5").data("kendoMultiSelect");
                multiselectInsp.setDataSource(lObjetoInsp);
                multiselectInsp.value([]);
            }

            
        }
    });

    $("#l_T_Genm_Habilitacion_Id_rpt5").kendoMultiSelect({
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function (e) {

            //console.log($("#l_T_Genm_Habilitacion_Id_rpt5").data("kendoMultiSelect").value().indexOf(0));
            if ($("#l_T_Genm_Habilitacion_Id_rpt5").data("kendoMultiSelect").value().indexOf(0) >= 0) {
                this.value([0]);
            }

            if ($.trim($("#l_T_Genm_Habilitacion_Id_rpt5").data("kendoMultiSelect").value()) != "" && $("#l_T_Genm_Habilitacion_Id_rpt5").data("kendoMultiSelect").value() != null)
            {

                $.ajax({
                    datatype: 'json',
                    url: '/PlanVigilanciaRptAdmin/GetEstadoPVPlanifi',
                    type: 'POST',
                    contentType: "application/json",
                    data: JSON.stringify({
                        Id_Plan_Vigilancia: $.trim($("#l_T_Genm_Plan_Vigilancia_Id_rpt5").data("kendoComboBox").value()),
                        Id_Mes: $("#l_T_Genm_Mes_Id_rpt5").data("kendoMultiSelect").value().join(),
                        Id_Giro: $("#l_T_Genm_Giro_Id_rpt5").data("kendoMultiSelect").value().join(),
                        Id_Habilitacion: $("#l_T_Genm_Habilitacion_Id_rpt5").data("kendoMultiSelect").value().join()
                    }),
                    beforeSend: function () {
                        bloquoteObject();
                    },
                    success: function (data) {

                        if (!data.rpta) {
                            errorAddModelo("divErrorReporte5", "ulListaErrorReporte5", data.errores);
                        } else {
                            var l_T_MAE_ESTADP_PV = data.data;


                            var lObjetoEstado = [];
                            var multiselectEstado = $("#l_T_Estado_Id_rpt5").data("kendoComboBox");
                            multiselectEstado.setDataSource(lObjetoEstado);
                            multiselectEstado.value([]);

                            var lObjetoInsp = [];
                            var multiselectInsp = $("#Id_Inspector_rpt5").data("kendoMultiSelect");
                            multiselectInsp.setDataSource(lObjetoInsp);
                            multiselectInsp.value([]);

                            lObjetoEstado.push({
                                value: "",
                                text: "[SELECCIONE]"
                            });
                            $.each(l_T_MAE_ESTADP_PV, function (index, value) {
                                var Objeto = {
                                    value: value.XESTADO_PLAN_VIGI_ANUALDS,
                                    text: value.DESCRIPCION
                                }
                                lObjetoEstado.push(Objeto);
                            });
                            var multiselect = $("#l_T_Estado_Id_rpt5").data("kendoComboBox");
                            multiselect.setDataSource(lObjetoEstado);

                        }
                        desbloqObject();
                    }
                }).fail(function (jqxhr, textStatus, error) {
                    var err = textStatus + ', ' + error;
                    desbloqObject();
                });


            } else {

                var lObjetoEstado = [];
                var multiselectEstado = $("#l_T_Estado_Id_rpt5").data("kendoComboBox");
                multiselectEstado.setDataSource(lObjetoEstado);
                multiselectEstado.value([]);

                var lObjetoInsp = [];
                var multiselectInsp = $("#Id_Inspector_rpt5").data("kendoMultiSelect");
                multiselectInsp.setDataSource(lObjetoInsp);
                multiselectInsp.value([]);

            }


        }
    });

    $("#l_T_Estado_Id_rpt5").css("width", "100%").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            } else {
                if ($.trim($("#l_T_Estado_Id_rpt5").data("kendoComboBox").value()) != "" && $("#l_T_Estado_Id_rpt5").data("kendoComboBox").value() != null)
                {
                    $.ajax({
                        datatype: 'json',
                        url: '/PlanVigilanciaRptAdmin/GetInspectorAirOpePVPlanif',
                        type: 'POST',
                        contentType: "application/json",
                        data: JSON.stringify({
                            Id_Plan_Vigilancia: $.trim($("#l_T_Genm_Plan_Vigilancia_Id_rpt5").data("kendoComboBox").value()),
                            Id_Mes: $("#l_T_Genm_Mes_Id_rpt5").data("kendoMultiSelect").value().join(),
                            Id_Giro: $("#l_T_Genm_Giro_Id_rpt5").data("kendoMultiSelect").value().join(),
                            Id_Habilitacion: $("#l_T_Genm_Habilitacion_Id_rpt5").data("kendoMultiSelect").value().join(),
                            Id_Estado_Plan_Vigilancia_DS: $.trim($("#l_T_Estado_Id_rpt5").data("kendoComboBox").value())
                        }),
                        beforeSend: function () {
                            bloquoteObject();
                        },
                        success: function (data) {

                            if (!data.rpta) {
                                errorAddModelo("divErrorReporte5", "ulListaErrorReporte5", data.errores);
                            } else {
                                var l_T_Genm_Inspector = data.data;
                                var cant = l_T_Genm_Inspector.length;

                                
                                var lObjetoInsp = [];
                                var multiselectInsp = $("#Id_Inspector_rpt5").data("kendoMultiSelect");
                                multiselectInsp.setDataSource(lObjetoInsp);
                                multiselectInsp.value([]);

                                if (cant > 0) {
                                    lObjetoInsp.push({
                                        value: 0,
                                        text: "TODOS"
                                    });

                                    $.each(l_T_Genm_Inspector, function (index, value) {
                                        var Objeto = {
                                            value: value.ID_INSPECTOR,
                                            text: value.XNOMBRECOMPLETO
                                        }
                                        lObjetoInsp.push(Objeto);
                                    });
                                    var multiselect = $("#Id_Inspector_rpt5").data("kendoMultiSelect");
                                    multiselect.setDataSource(lObjetoInsp);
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
                else
                {
                    var lObjetoInsp = [];
                    var multiselectInsp = $("#Id_Inspector_rpt5").data("kendoMultiSelect");
                    multiselectInsp.setDataSource(lObjetoInsp);
                    multiselectInsp.value([]);
                }

            }
        }
    });

    

    $("#Id_Inspector_rpt5").kendoMultiSelect({
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function (e) {
            if ($("#Id_Inspector_rpt5").data("kendoMultiSelect").value().indexOf(0) >= 0) {
                this.value([0]);
            }


        }
    });


    

    


    /*   INICIO  */

    $("#l_T_Genm_Coordinacion_Tecnica_2").css("width", "100%").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {

            $("#div_Report2").html('');

            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            } else {
                if ($.trim($("#l_T_Genm_Coordinacion_Tecnica_2").data("kendoComboBox").value()) != "" && $("#l_T_Genm_Coordinacion_Tecnica_2").data("kendoComboBox").value() != null) {

                    $.ajax({
                        datatype: 'json',
                        url: '/PlanVigilanciaRptAdmin/GetPlanVigilancia',
                        type: 'POST',
                        contentType: "application/json",
                        data: JSON.stringify({
                            Id_Coordinacion_Tecnica: $.trim($("#l_T_Genm_Coordinacion_Tecnica_2").data("kendoComboBox").value())
                        }),
                        beforeSend: function () {
                            bloquoteObject();
                        },
                        success: function (data) {

                            if (!data.rpta) {
                                errorAddModelo("divErrorReporte2", "ulListaErrorReporte2", data.errores);
                            } else {
                                var l_T_GENM_PLAN_VIGILANCIA_dS = data.l_T_GENM_PLAN_VIGILANCIA_dS;

                                var lObjetoPV = [];
                                var multiselectPV = $("#l_T_Genm_Plan_Vigilancia_Id_rpt2").data("kendoComboBox");
                                multiselectPV.setDataSource(lObjetoPV);
                                multiselectPV.value([]);

                                var lObjetoMes = [];
                                var multiselectMes = $("#l_T_Genm_Mes_Id_rpt2").data("kendoMultiSelect");
                                multiselectMes.setDataSource(lObjetoMes);
                                multiselectMes.value([]);

                                var lObjetoInsp = [];
                                var multiselectInsp = $("#Id_Inspector_rpt2").data("kendoMultiSelect");
                                multiselectInsp.setDataSource(lObjetoInsp);
                                multiselectInsp.value([]);

                                var lObjetoGir = [];
                                var multiselectGir = $("#l_T_Genm_Giro_Id_rpt2").data("kendoMultiSelect");
                                multiselectGir.setDataSource(lObjetoGir);
                                multiselectGir.value([]);

                                var lObjetoHab = [];
                                var multiselectHab = $("#l_T_Genm_Habilitacion_Id_rpt2").data("kendoMultiSelect");
                                multiselectHab.setDataSource(lObjetoHab);
                                multiselectHab.value([]);

                                var lObjetoTipoInspeccion = [];
                                var multiselectTipoInspeccion = $("#l_T_Genm_Tipo_Inspeccion_rpt2").data("kendoMultiSelect");
                                multiselectTipoInspeccion.setDataSource(lObjetoTipoInspeccion);
                                multiselectTipoInspeccion.value([]);

                                var lObjetoEstado = [];
                                var multiselectEstado = $("#l_T_Estado_Id_rpt2").data("kendoComboBox");
                                multiselectEstado.setDataSource(lObjetoEstado);
                                multiselectEstado.value([]);


                                var lObjeto = [];
                                lObjeto.push({
                                    value: "",
                                    text: "[SELECCIONE]"
                                });
                                $.each(l_T_GENM_PLAN_VIGILANCIA_dS, function (index, value) {
                                    var Objeto = {
                                        value: value.XID_PLAN_VIGILANCIA_DS,
                                        text: value.DESCRIPCION_ANO
                                    }
                                    lObjeto.push(Objeto);
                                });
                                var multiselect = $("#l_T_Genm_Plan_Vigilancia_Id_rpt2").data("kendoComboBox");
                                multiselect.setDataSource(lObjeto);
                            }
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

    $("#l_T_Estado_Id_rpt2").css("width", "100%").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {

            $("#div_Report2").html('');

            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            } else {

            }
        }
    });

    $("#l_T_Genm_Giro_Id_rpt2").kendoMultiSelect({
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {

            $("#div_Report2").html('');

            //console.log($("#l_T_Genm_Giro_Id_rpt2").data("kendoMultiSelect").value().indexOf(0));

            if ($("#l_T_Genm_Giro_Id_rpt2").data("kendoMultiSelect").value().indexOf(0) >= 0) {
                this.value([0]);
            }

                if (($.trim($("#l_T_Genm_Plan_Vigilancia_Id_rpt2").data("kendoComboBox").value()) != "" && $("#l_T_Genm_Plan_Vigilancia_Id_rpt2").data("kendoComboBox").value() != null) ||
                    ($.trim($("#l_T_Genm_Coordinacion_Tecnica_2").data("kendoComboBox").value()) != "" && $("#l_T_Genm_Coordinacion_Tecnica_2").data("kendoComboBox").value() != null) ||
                    ($.trim($("#l_T_Genm_Mes_Id_rpt2").data("kendoMultiSelect").value()) != "" && $("#l_T_Genm_Mes_Id_rpt2").data("kendoMultiSelect").value() != null) ||
                    ($.trim($("#Id_Inspector_rpt2").data("kendoMultiSelect").value()) != "" && $("#Id_Inspector_rpt2").data("kendoMultiSelect").value() != null) ||
                    ($.trim($("#l_T_Genm_Giro_Id_rpt2").data("kendoMultiSelect").value()) != "" && $("#l_T_Genm_Giro_Id_rpt2").data("kendoMultiSelect").value() != null)
                    ) {

                    $.ajax({
                        datatype: 'json',
                        url: '/PlanVigilanciaRptAdmin/GetHabiliPV2',
                        type: 'POST',
                        contentType: "application/json",
                        data: JSON.stringify({
                            Id_Giro: $.trim($("#l_T_Genm_Giro_Id_rpt2").data("kendoMultiSelect").value().join()),
                            Id_Plan_Vigilancia: $.trim($("#l_T_Genm_Plan_Vigilancia_Id_rpt2").data("kendoComboBox").value()),
                            Id_Mes: $("#l_T_Genm_Mes_Id_rpt2").data("kendoMultiSelect").value().join(),
                            Id_Inspector: $("#Id_Inspector_rpt2").data("kendoMultiSelect").value().join()
                        }),
                        beforeSend: function () {
                            bloquoteObject();
                        },
                        success: function (data) {

                            if (!data.rpta) {
                                errorAddModelo("divErrorReporte2", "ulListaErrorReporte2", data.errores);
                            } else {
                                var l_T_GENM_HABILITACION = data.l_T_GENM_HABILITACION;
                                var cant = l_T_GENM_HABILITACION.length;

                                var lObjetoHab = [];
                                var multiselectHab = $("#l_T_Genm_Habilitacion_Id_rpt2").data("kendoMultiSelect");
                                multiselectHab.setDataSource(lObjetoHab);
                                multiselectHab.value([]);

                                var lObjetoEstado = [];
                                var multiselectEstado = $("#l_T_Estado_Id_rpt2").data("kendoComboBox");
                                multiselectEstado.setDataSource(lObjetoEstado);
                                multiselectEstado.value([]);

                                var lObjetoTipoInspeccion = [];
                                var multiselectTipoInspeccion = $("#l_T_Genm_Tipo_Inspeccion_rpt2").data("kendoMultiSelect");
                                multiselectTipoInspeccion.setDataSource(lObjetoTipoInspeccion);
                                multiselectTipoInspeccion.value([]);

                                if (cant > 0) {
                                    lObjetoHab.push({
                                        value: 0,
                                        text: "TODOS"
                                    });

                                    $.each(l_T_GENM_HABILITACION, function (index, value) {
                                        var Objeto = {
                                            value: value.ID_HABILITACION,
                                            text: value.DESCRIPCION
                                        }
                                        lObjetoHab.push(Objeto);
                                    });
                                    var multiselect = $("#l_T_Genm_Habilitacion_Id_rpt2").data("kendoMultiSelect");
                                    multiselect.setDataSource(lObjetoHab);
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

            
        }
    });

    $("#l_T_Genm_Habilitacion_Id_rpt2").kendoMultiSelect({
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function (e) {

            $("#div_Report2").html('');

            //console.log($("#l_T_Genm_Habilitacion_Id_rpt2").data("kendoMultiSelect").value().indexOf(0));
            if ($("#l_T_Genm_Habilitacion_Id_rpt2").data("kendoMultiSelect").value().indexOf(0) >= 0) {
                this.value([0]);
            }

            if (
                ($.trim($("#l_T_Genm_Plan_Vigilancia_Id_rpt2").data("kendoComboBox").value()) != "" && $("#l_T_Genm_Plan_Vigilancia_Id_rpt2").data("kendoComboBox").value() != null) ||
                    ($.trim($("#l_T_Genm_Coordinacion_Tecnica_2").data("kendoComboBox").value()) != "" && $("#l_T_Genm_Coordinacion_Tecnica_2").data("kendoComboBox").value() != null) ||
                    ($.trim($("#l_T_Genm_Mes_Id_rpt2").data("kendoMultiSelect").value()) != "" && $("#l_T_Genm_Mes_Id_rpt2").data("kendoMultiSelect").value() != null) ||
                    ($.trim($("#Id_Inspector_rpt2").data("kendoMultiSelect").value()) != "" && $("#Id_Inspector_rpt2").data("kendoMultiSelect").value() != null) ||
                    ($.trim($("#l_T_Genm_Giro_Id_rpt2").data("kendoMultiSelect").value()) != "" && $("#l_T_Genm_Giro_Id_rpt2").data("kendoMultiSelect").value() != null) ||
                    ($.trim($("#l_T_Genm_Habilitacion_Id_rpt2").data("kendoMultiSelect").value()) != "" && $("#l_T_Genm_Habilitacion_Id_rpt2").data("kendoMultiSelect").value() != null)
                ) {

                $.ajax({
                    datatype: 'json',
                    //url: '/PlanVigilanciaRptAdmin/GetEstadoPV',
                    url: '/PlanVigilanciaRptAdmin/GetTipoInspectionPV',
                    type: 'POST',
                    contentType: "application/json",
                    data: JSON.stringify({
                        Id_Plan_Vigilancia: $.trim($("#l_T_Genm_Plan_Vigilancia_Id_rpt2").data("kendoComboBox").value()),
                        Id_Mes: $("#l_T_Genm_Mes_Id_rpt2").data("kendoMultiSelect").value().join(),
                        Id_Inspector: $("#Id_Inspector_rpt2").data("kendoMultiSelect").value().join(),
                        Id_Giro: $.trim($("#l_T_Genm_Giro_Id_rpt2").data("kendoMultiSelect").value().join()),
                        Id_Habilitacion: $("#l_T_Genm_Habilitacion_Id_rpt2").data("kendoMultiSelect").value().join()
                    }),
                    beforeSend: function () {
                        bloquoteObject();
                    },
                    success: function (data) {

                        if (!data.rpta) {
                            errorAddModelo("divErrorReporte2", "ulListaErrorReporte2", data.errores);
                        } else {

                            
                            var l_T_MAE_TIPO_INSPECCION_PV = data.l_T_MAE_TIPO_INSPECCION_PV;
                            var cant = l_T_MAE_TIPO_INSPECCION_PV.length;

                            var lObjetoTipoinspeccion = [];
                            var multiselectTipoInspeccion = $("#l_T_Genm_Tipo_Inspeccion_rpt2").data("kendoMultiSelect");
                            multiselectTipoInspeccion.setDataSource(lObjetoTipoinspeccion);
                            multiselectTipoInspeccion.value([]);

                            var lObjetoEstado = [];
                            var multiselectEstado = $("#l_T_Estado_Id_rpt2").data("kendoComboBox");
                            multiselectEstado.setDataSource(lObjetoEstado);
                            multiselectEstado.value([]);

                            if (cant > 0) {
                                lObjetoTipoinspeccion.push({
                                    value: 0,
                                    text: "TODOS"
                                });

                                $.each(l_T_MAE_TIPO_INSPECCION_PV, function (index, value) {
                                    var Objeto = {
                                        value: value.ID_TIPO_INSPECCION,
                                        text: value.DESCRIPCION
                                    }
                                    lObjetoTipoinspeccion.push(Objeto);
                                });
                                var multiselect = $("#l_T_Genm_Tipo_Inspeccion_rpt2").data("kendoMultiSelect");
                                multiselect.setDataSource(lObjetoTipoinspeccion);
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


        }
    });


    $("#l_T_Genm_Tipo_Inspeccion_rpt2").kendoMultiSelect({
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function (e) {

            $("#div_Report2").html('');

            //console.log($("#l_T_Genm_Tipo_Inspeccion_rpt2").data("kendoMultiSelect").value().indexOf(0));
            if ($("#l_T_Genm_Tipo_Inspeccion_rpt2").data("kendoMultiSelect").value().indexOf(0) >= 0) {
                this.value([0]);
            }

            if (
                ($.trim($("#l_T_Genm_Plan_Vigilancia_Id_rpt2").data("kendoComboBox").value()) != "" && $("#l_T_Genm_Plan_Vigilancia_Id_rpt2").data("kendoComboBox").value() != null) ||
                    ($.trim($("#l_T_Genm_Coordinacion_Tecnica_2").data("kendoComboBox").value()) != "" && $("#l_T_Genm_Coordinacion_Tecnica_2").data("kendoComboBox").value() != null) ||
                    ($.trim($("#l_T_Genm_Mes_Id_rpt2").data("kendoMultiSelect").value()) != "" && $("#l_T_Genm_Mes_Id_rpt2").data("kendoMultiSelect").value() != null) ||
                    ($.trim($("#Id_Inspector_rpt2").data("kendoMultiSelect").value()) != "" && $("#Id_Inspector_rpt2").data("kendoMultiSelect").value() != null) ||
                    ($.trim($("#l_T_Genm_Giro_Id_rpt2").data("kendoMultiSelect").value()) != "" && $("#l_T_Genm_Giro_Id_rpt2").data("kendoMultiSelect").value() != null) ||
                    ($.trim($("#l_T_Genm_Habilitacion_Id_rpt2").data("kendoMultiSelect").value()) != "" && $("#l_T_Genm_Habilitacion_Id_rpt2").data("kendoMultiSelect").value() != null) ||
                    ($.trim($("#l_T_Genm_Tipo_Inspeccion_rpt2").data("kendoMultiSelect").value()) != "" && $("#l_T_Genm_Tipo_Inspeccion_rpt2").data("kendoMultiSelect").value() != null)
                ) {

                $.ajax({
                    datatype: 'json',
                    url: '/PlanVigilanciaRptAdmin/GetEstadoPV2',
                    type: 'POST',
                    contentType: "application/json",
                    data: JSON.stringify({
                        Id_Plan_Vigilancia: $.trim($("#l_T_Genm_Plan_Vigilancia_Id_rpt2").data("kendoComboBox").value()),
                        Id_Mes: $("#l_T_Genm_Mes_Id_rpt2").data("kendoMultiSelect").value().join(),
                        Id_Inspector: $("#Id_Inspector_rpt2").data("kendoMultiSelect").value().join(),
                        Id_Giro: $.trim($("#l_T_Genm_Giro_Id_rpt2").data("kendoMultiSelect").value().join()),
                        Id_Habilitacion: $("#l_T_Genm_Habilitacion_Id_rpt2").data("kendoMultiSelect").value().join(),
                        Id_Tipo_Inspeccion: $("#l_T_Genm_Tipo_Inspeccion_rpt2").data("kendoMultiSelect").value().join()
                    }),
                    beforeSend: function () {
                        bloquoteObject();
                    },
                    success: function (data) {

                        if (!data.rpta) {
                            errorAddModelo("divErrorReporte2", "ulListaErrorReporte2", data.errores);
                        } else {
                            var l_T_MAE_ESTADP_PV = data.data;


                            var lObjetoEstado = [];
                            var multiselectEstado = $("#l_T_Estado_Id_rpt2").data("kendoComboBox");
                            multiselectEstado.setDataSource(lObjetoEstado);
                            multiselectEstado.value([]);

                            lObjetoEstado.push({
                                value: "",
                                text: "[SELECCIONE]"
                            });
                            $.each(l_T_MAE_ESTADP_PV, function (index, value) {
                                var Objeto = {
                                    value: value.XESTADO_PLAN_VIGI_ANUALDS,
                                    text: value.DESCRIPCION
                                }
                                lObjetoEstado.push(Objeto);
                            });
                            var multiselect = $("#l_T_Estado_Id_rpt2").data("kendoComboBox");
                            multiselect.setDataSource(lObjetoEstado);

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



    $("#Id_Inspector_rpt2").kendoMultiSelect({
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function (e) {

            $("#div_Report2").html('');

            if ($("#Id_Inspector_rpt2").data("kendoMultiSelect").value().indexOf(0) >= 0) {
                this.value([0]);
            }

            if (($.trim($("#l_T_Genm_Plan_Vigilancia_Id_rpt2").data("kendoComboBox").value()) != "" && $("#l_T_Genm_Plan_Vigilancia_Id_rpt2").data("kendoComboBox").value() != null) ||
                    ($.trim($("#l_T_Genm_Coordinacion_Tecnica_2").data("kendoComboBox").value()) != "" && $("#l_T_Genm_Coordinacion_Tecnica_2").data("kendoComboBox").value() != null) ||
                    ($.trim($("#l_T_Genm_Mes_Id_rpt2").data("kendoMultiSelect").value()) != "" && $("#l_T_Genm_Mes_Id_rpt2").data("kendoMultiSelect").value() != null) ||
                    ($.trim($("#Id_Inspector_rpt2").data("kendoMultiSelect").value()) != "" && $("#Id_Inspector_rpt2").data("kendoMultiSelect").value() != null)
                    ) {

                $.ajax({
                    datatype: 'json',
                    url: '/PlanVigilanciaRptAdmin/GetGiroPV',
                    type: 'POST',
                    contentType: "application/json",
                    data: JSON.stringify({
                        Id_Coordinacion_Tecnica: $.trim($("#l_T_Genm_Coordinacion_Tecnica_2").data("kendoComboBox").value()),
                        Id_Plan_Vigilancia: $.trim($("#l_T_Genm_Plan_Vigilancia_Id_rpt2").data("kendoComboBox").value()),
                        Id_Mes: $("#l_T_Genm_Mes_Id_rpt2").data("kendoMultiSelect").value().join(),
                        Id_Inspector: $("#Id_Inspector_rpt2").data("kendoMultiSelect").value().join()
                    }),
                    beforeSend: function () {
                        bloquoteObject();
                    },
                    success: function (data) {

                        if (!data.rpta) {
                            errorAddModelo("divErrorReporte2", "ulListaErrorReporte2", data.errores);
                        } else {
                            var l_T_GENM_GIRO = data.l_T_GENM_GIRO;
                            var lObjetoGiro = [];

                            var lObjetoGir = [];
                            var multiselectGir = $("#l_T_Genm_Giro_Id_rpt2").data("kendoMultiSelect");
                            multiselectGir.setDataSource(lObjetoGir);
                            multiselectGir.value([]);

                            var lObjetoHab = [];
                            var multiselectHab = $("#l_T_Genm_Habilitacion_Id_rpt2").data("kendoMultiSelect");
                            multiselectHab.setDataSource(lObjetoHab);
                            multiselectHab.value([]);

                            var lObjetoTipoInspeccion = [];
                            var multiselectTipoInspeccion = $("#l_T_Genm_Tipo_Inspeccion_rpt2").data("kendoMultiSelect");
                            multiselectTipoInspeccion.setDataSource(lObjetoTipoInspeccion);
                            multiselectTipoInspeccion.value([]);

                            var lObjetoEstado = [];
                            var multiselectEstado = $("#l_T_Estado_Id_rpt2").data("kendoComboBox");
                            multiselectEstado.setDataSource(lObjetoEstado);
                            multiselectEstado.value([]);

                            var cant = l_T_GENM_GIRO.length;

                            if (cant > 0) {

                                lObjetoGiro.push({
                                    value: 0,
                                    text: "TODOS"
                                });
                                $.each(l_T_GENM_GIRO, function (index, value) {
                                    var Objeto = {
                                        value: value.ID_GIRO,
                                        text: value.DESCRIPCION
                                    }
                                    lObjetoGiro.push(Objeto);
                                });

                                multiselect = $("#l_T_Genm_Giro_Id_rpt2").data("kendoMultiSelect");
                                multiselect.setDataSource(lObjetoGiro);
                                multiselect.value([]);
                                //console.log(lObjetoGiro);
                            }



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


    $("#l_T_Genm_Plan_Vigilancia_Id_rpt2").css("width", "100%").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {

            $("#div_Report2").html('');

            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            } else {

                if (($.trim($("#l_T_Genm_Plan_Vigilancia_Id_rpt2").data("kendoComboBox").value()) != "" && $("#l_T_Genm_Plan_Vigilancia_Id_rpt2").data("kendoComboBox").value() != null) ||
                    ($.trim($("#l_T_Genm_Coordinacion_Tecnica_2").data("kendoComboBox").value()) != "" && $("#l_T_Genm_Coordinacion_Tecnica_2").data("kendoComboBox").value() != null)
                    ) {

                    $.ajax({
                        datatype: 'json',
                        url: '/PlanVigilanciaRptAdmin/GetMesPV',
                        type: 'POST',
                        contentType: "application/json",
                        data: JSON.stringify({
                            Id_Coordinacion_Tecnica: $.trim($("#l_T_Genm_Coordinacion_Tecnica_2").data("kendoComboBox").value()),
                            Id_Plan_Vigilancia: $.trim($("#l_T_Genm_Plan_Vigilancia_Id_rpt2").data("kendoComboBox").value())
                        }),
                        beforeSend: function () {
                            bloquoteObject();
                        },
                        success: function (data) {

                            if (!data.rpta) {
                                errorAddModelo("divErrorReporte2", "ulListaErrorReporte2", data.errores);
                            } else {
                                var l_T_Mae_Mes = data.data;
                                var cant = l_T_Mae_Mes.length;
                                //console.log(l_T_Mae_Mes.length);


                                var lObjetoMes = [];
                                var multiselectMes = $("#l_T_Genm_Mes_Id_rpt2").data("kendoMultiSelect");
                                multiselectMes.setDataSource(lObjetoMes);
                                multiselectMes.value([]);

                                var lObjetoInsp = [];
                                var multiselectInsp = $("#Id_Inspector_rpt2").data("kendoMultiSelect");
                                multiselectInsp.setDataSource(lObjetoInsp);
                                multiselectInsp.value([]);

                                var lObjetoGir = [];
                                var multiselectGir = $("#l_T_Genm_Giro_Id_rpt2").data("kendoMultiSelect");
                                multiselectGir.setDataSource(lObjetoGir);
                                multiselectGir.value([]);

                                var lObjetoHab = [];
                                var multiselectHab = $("#l_T_Genm_Habilitacion_Id_rpt2").data("kendoMultiSelect");
                                multiselectHab.setDataSource(lObjetoHab);
                                multiselectHab.value([]);

                                var lObjetoTipoInspeccion = [];
                                var multiselectTipoInspeccion = $("#l_T_Genm_Tipo_Inspeccion_rpt2").data("kendoMultiSelect");
                                multiselectTipoInspeccion.setDataSource(lObjetoTipoInspeccion);
                                multiselectTipoInspeccion.value([]);

                                var lObjetoEstado = [];
                                var multiselectEstado = $("#l_T_Estado_Id_rpt2").data("kendoComboBox");
                                multiselectEstado.setDataSource(lObjetoEstado);
                                multiselectEstado.value([]);

                                if (cant > 0) {

                                    lObjetoMes.push({
                                        value: 0,
                                        text: "TODOS"
                                    });
                                    $.each(l_T_Mae_Mes, function (index, value) {
                                        var Objeto = {
                                            value: value.ID_MES,
                                            text: value.DESCRIPCION
                                        }
                                        lObjetoMes.push(Objeto);
                                    });

                                    multiselect = $("#l_T_Genm_Mes_Id_rpt2").data("kendoMultiSelect");
                                    multiselect.setDataSource(lObjetoMes);
                                    multiselect.value([]);
                                    //console.log(lObjetoMes);
                                }
                            }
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

    $("#l_T_Genm_Mes_Id_rpt2").kendoMultiSelect({
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function (e) {

            $("#div_Report2").html('');

            if ($("#l_T_Genm_Mes_Id_rpt2").data("kendoMultiSelect").value().indexOf(0) >= 0) {
                this.value([0]);


            }

            if (($.trim($("#l_T_Genm_Plan_Vigilancia_Id_rpt2").data("kendoComboBox").value()) != "" && $("#l_T_Genm_Plan_Vigilancia_Id_rpt2").data("kendoComboBox").value() != null) ||
                    ($.trim($("#l_T_Genm_Coordinacion_Tecnica_2").data("kendoComboBox").value()) != "" && $("#l_T_Genm_Coordinacion_Tecnica_2").data("kendoComboBox").value() != null) ||
                    ($.trim($("#l_T_Genm_Mes_Id_rpt2").data("kendoMultiSelect").value()) != "" && $("#l_T_Genm_Mes_Id_rpt2").data("kendoMultiSelect").value() != null)
                    ) {

                $.ajax({
                    datatype: 'json',
                    url: '/PlanVigilanciaRptAdmin/GetInspectoresPA',
                    type: 'POST',
                    contentType: "application/json",
                    data: JSON.stringify({
                        Id_Coordinacion_Tecnica: $.trim($("#l_T_Genm_Coordinacion_Tecnica_2").data("kendoComboBox").value()),
                        Id_Plan_Vigilancia: $.trim($("#l_T_Genm_Plan_Vigilancia_Id_rpt2").data("kendoComboBox").value()),
                        Id_Mes: $("#l_T_Genm_Mes_Id_rpt2").data("kendoMultiSelect").value().join()
                    }),
                    beforeSend: function () {
                        bloquoteObject();
                    },
                    success: function (data) {

                        if (!data.rpta) {
                            errorAddModelo("divErrorReporte2", "ulListaErrorReporte2", data.errores);
                        } else {
                            var l_T_Genm_Inspector = data.data;
                            var cant = l_T_Genm_Inspector.length;
                            //console.log(l_T_Genm_Inspector.length);

                            var lObjetoInsp = [];
                            var multiselectInsp = $("#Id_Inspector_rpt2").data("kendoMultiSelect");
                            multiselectInsp.setDataSource(lObjetoInsp);
                            multiselectInsp.value([]);

                            var lObjetoGir = [];
                            var multiselectGir = $("#l_T_Genm_Giro_Id_rpt2").data("kendoMultiSelect");
                            multiselectGir.setDataSource(lObjetoGir);
                            multiselectGir.value([]);

                            var lObjetoHab = [];
                            var multiselectHab = $("#l_T_Genm_Habilitacion_Id_rpt2").data("kendoMultiSelect");
                            multiselectHab.setDataSource(lObjetoHab);
                            multiselectHab.value([]);

                            var lObjetoTipoInspeccion = [];
                            var multiselectTipoInspeccion = $("#l_T_Genm_Tipo_Inspeccion_rpt2").data("kendoMultiSelect");
                            multiselectTipoInspeccion.setDataSource(lObjetoTipoInspeccion);
                            multiselectTipoInspeccion.value([]);

                            var lObjetoEstado = [];
                            var multiselectEstado = $("#l_T_Estado_Id_rpt2").data("kendoComboBox");
                            multiselectEstado.setDataSource(lObjetoEstado);
                            multiselectEstado.value([]);

                            if (cant > 0) {

                                lObjetoInsp.push({
                                    value: 0,
                                    text: "TODOS"
                                });
                                $.each(l_T_Genm_Inspector, function (index, value) {
                                    var Objeto = {
                                        value: value.ID_USUARIO,
                                        text: value.FULLNAME_PERSONA_NATURAL
                                    }
                                    lObjetoInsp.push(Objeto);
                                });

                                multiselect = $("#Id_Inspector_rpt2").data("kendoMultiSelect");
                                multiselect.setDataSource(lObjetoInsp);
                                multiselect.value([]);
                                //console.log(lObjetoInsp);
                            }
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


    /*   FIN   */




    /* RPT 3 */

    $("#l_T_Genm_Coordinacion_Tecnica_rpt3").css("width", "100%").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            } else {
                if ($.trim($("#l_T_Genm_Coordinacion_Tecnica_rpt3").data("kendoComboBox").value()) != "" && $("#l_T_Genm_Coordinacion_Tecnica_rpt3").data("kendoComboBox").value() != null) {

                    $.ajax({
                        datatype: 'json',
                        url: '/PlanVigilanciaRptAdmin/GetPlanVigilanciaRepro',
                        type: 'POST',
                        contentType: "application/json",
                        data: JSON.stringify({
                            Id_Coordinacion_Tecnica: $.trim($("#l_T_Genm_Coordinacion_Tecnica_rpt3").data("kendoComboBox").value())
                        }),
                        beforeSend: function () {
                            bloquoteObject();
                        },
                        success: function (data) {

                            if (!data.rpta) {
                                errorAddModelo("divErrorReporte3", "ulListaErrorReporte3", data.errores);
                            } else {
                                var l_T_GENM_PLAN_VIGILANCIA_dS = data.l_T_GENM_PLAN_VIGILANCIA_dS;

                                var lObjeto = [];
                                var multiselectPV = $("#l_T_Genm_Plan_Vigilancia_Id_rpt3").data("kendoComboBox");
                                multiselectPV.setDataSource(lObjeto);
                                multiselectPV.value([]);


                                lObjeto.push({
                                    value: "",
                                    text: "[SELECCIONE]"
                                });
                                $.each(l_T_GENM_PLAN_VIGILANCIA_dS, function (index, value) {
                                    var Objeto = {
                                        value: value.XID_PLAN_VIGILANCIA_DS,
                                        text: value.DESCRIPCION_ANO
                                    }
                                    lObjeto.push(Objeto);
                                });
                                var multiselect = $("#l_T_Genm_Plan_Vigilancia_Id_rpt3").data("kendoComboBox");
                                multiselect.setDataSource(lObjeto);
                                multiselect.value([]);
                            }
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

    $("#l_T_Genm_Plan_Vigilancia_Id_rpt3").css("width", "100%").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            } else {

            }
        }
    });

    /* 7 */
    $("#l_T_Genm_Coordinacion_Tecnica_7").css("width", "100%").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            } else {
                if ($.trim($("#l_T_Genm_Coordinacion_Tecnica_7").data("kendoComboBox").value()) != "" && $("#l_T_Genm_Coordinacion_Tecnica_7").data("kendoComboBox").value() != null) {

                    $.ajax({
                        datatype: 'json',
                        url: '/PlanVigilanciaRptAdmin/GetPlanVigilancia',
                        type: 'POST',
                        contentType: "application/json",
                        data: JSON.stringify({
                            Id_Coordinacion_Tecnica: $.trim($("#l_T_Genm_Coordinacion_Tecnica_7").data("kendoComboBox").value())
                        }),
                        beforeSend: function () {
                            bloquoteObject();
                        },
                        success: function (data) {

                            if (!data.rpta) {
                                errorAddModelo("divErrorReporte7", "ulListaErrorReporte7", data.errores);
                            } else {
                                var l_T_GENM_PLAN_VIGILANCIA_dS = data.l_T_GENM_PLAN_VIGILANCIA_dS;

                                var lObjetoPV = [];
                                var multiselectPV = $("#l_T_Genm_Plan_Vigilancia_Id_rpt7").data("kendoComboBox");
                                multiselectPV.setDataSource(lObjetoPV);
                                multiselectPV.value([]);

                                var lObjetoTipoActividad = [];
                                var multiselectActividad = $("#l_T_Mae_Tipo_Actividad_ds_rpt7").data("kendoComboBox");
                                multiselectActividad.setDataSource(lObjetoTipoActividad);
                                multiselectActividad.value([]);

                                var lObjetoMes = [];
                                var multiselectMes = $("#l_T_Genm_Mes_Id_rpt7").data("kendoMultiSelect");
                                multiselectMes.setDataSource(lObjetoMes);
                                multiselectMes.value([]);
                                
                                var lObjetoGir = [];
                                var multiselectGir = $("#l_T_Genm_Giro_Id_rpt7").data("kendoMultiSelect");
                                multiselectGir.setDataSource(lObjetoGir);
                                multiselectGir.value([]);

                                var lObjetoHab = [];
                                var multiselectHab = $("#l_T_Genm_Habilitacion_Id_rpt7").data("kendoMultiSelect");
                                multiselectHab.setDataSource(lObjetoHab);
                                multiselectHab.value([]);

                                var lObjetoPJ = [];
                                var multiselectPJ = $("#l_T_Genm_Persona_Juridica_Id_rpt7").data("kendoMultiSelect");
                                multiselectPJ.setDataSource(lObjetoPJ);
                                multiselectPJ.value([]);

                                var lObjetoInsp = [];
                                var multiselectInsp = $("#Id_Inspector_rpt7").data("kendoMultiSelect");
                                multiselectInsp.setDataSource(lObjetoInsp);
                                multiselectInsp.value([]);

                                var lObjeto = [];
                                lObjeto.push({
                                    value: "",
                                    text: "[SELECCIONE]"
                                });
                                $.each(l_T_GENM_PLAN_VIGILANCIA_dS, function (index, value) {
                                    var Objeto = {
                                        value: value.XID_PLAN_VIGILANCIA_DS,
                                        text: value.DESCRIPCION_ANO
                                    }
                                    lObjeto.push(Objeto);
                                });
                                var multiselect = $("#l_T_Genm_Plan_Vigilancia_Id_rpt7").data("kendoComboBox");
                                multiselect.setDataSource(lObjeto);
                            }
                            desbloqObject();
                        }
                    }).fail(function (jqxhr, textStatus, error) {
                        var err = textStatus + ', ' + error;
                        desbloqObject();
                    });

                }
                else {

                    var lObjetoPV = [];
                    var multiselectPV = $("#l_T_Genm_Plan_Vigilancia_Id_rpt7").data("kendoComboBox");
                    multiselectPV.setDataSource(lObjetoPV);
                    multiselectPV.value([]);

                    var lObjetoTipoActividad = [];
                    var multiselectActividad = $("#l_T_Mae_Tipo_Actividad_ds_rpt7").data("kendoComboBox");
                    multiselectActividad.setDataSource(lObjetoTipoActividad);
                    multiselectActividad.value([]);

                    var lObjetoMes = [];
                    var multiselectMes = $("#l_T_Genm_Mes_Id_rpt7").data("kendoMultiSelect");
                    multiselectMes.setDataSource(lObjetoMes);
                    multiselectMes.value([]);

                    var lObjetoGir = [];
                    var multiselectGir = $("#l_T_Genm_Giro_Id_rpt7").data("kendoMultiSelect");
                    multiselectGir.setDataSource(lObjetoGir);
                    multiselectGir.value([]);

                    var lObjetoHab = [];
                    var multiselectHab = $("#l_T_Genm_Habilitacion_Id_rpt7").data("kendoMultiSelect");
                    multiselectHab.setDataSource(lObjetoHab);
                    multiselectHab.value([]);

                    var lObjetoPJ = [];
                    var multiselectPJ = $("#l_T_Genm_Persona_Juridica_Id_rpt7").data("kendoMultiSelect");
                    multiselectPJ.setDataSource(lObjetoPJ);
                    multiselectPJ.value([]);

                    var lObjetoInsp = [];
                    var multiselectInsp = $("#Id_Inspector_rpt7").data("kendoMultiSelect");
                    multiselectInsp.setDataSource(lObjetoInsp);
                    multiselectInsp.value([]);

                }


            }
        }
    });

    $("#l_T_Genm_Plan_Vigilancia_Id_rpt7").css("width", "100%").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            } else {

                if ($.trim($("#l_T_Genm_Plan_Vigilancia_Id_rpt7").data("kendoComboBox").value()) != "" && $("#l_T_Genm_Plan_Vigilancia_Id_rpt7").data("kendoComboBox").value() != null) {

                    $.ajax({
                        datatype: 'json',
                        url: '/PlanVigilanciaRptAdmin/GetTipoActividadPV',
                        type: 'POST',
                        contentType: "application/json",
                        data: JSON.stringify({                            
                            Id_Plan_Vigilancia: $.trim($("#l_T_Genm_Plan_Vigilancia_Id_rpt7").data("kendoComboBox").value())
                        }),
                        beforeSend: function () {
                            bloquoteObject();
                        },
                        success: function (data) {

                            if (!data.rpta) {
                                errorAddModelo("divErrorReporte7", "ulListaErrorReporte7", data.errores);
                            } else {
                                var l_T_MAE_TIPO_ACTIVIDAD = data.data;
                                var cant = l_T_MAE_TIPO_ACTIVIDAD.length;
                                //console.log(l_T_MAE_TIPO_ACTIVIDAD.length);
                                
                                var lObjetoTipoActividad = [];
                                var multiselectActividad = $("#l_T_Mae_Tipo_Actividad_ds_rpt7").data("kendoComboBox");
                                multiselectActividad.setDataSource(lObjetoTipoActividad);
                                multiselectActividad.value([]);

                                var lObjetoMes = [];
                                var multiselectMes = $("#l_T_Genm_Mes_Id_rpt7").data("kendoMultiSelect");
                                multiselectMes.setDataSource(lObjetoMes);
                                multiselectMes.value([]);

                                var lObjetoGir = [];
                                var multiselectGir = $("#l_T_Genm_Giro_Id_rpt7").data("kendoMultiSelect");
                                multiselectGir.setDataSource(lObjetoGir);
                                multiselectGir.value([]);

                                var lObjetoHab = [];
                                var multiselectHab = $("#l_T_Genm_Habilitacion_Id_rpt7").data("kendoMultiSelect");
                                multiselectHab.setDataSource(lObjetoHab);
                                multiselectHab.value([]);

                                var lObjetoPJ = [];
                                var multiselectPJ = $("#l_T_Genm_Persona_Juridica_Id_rpt7").data("kendoMultiSelect");
                                multiselectPJ.setDataSource(lObjetoPJ);
                                multiselectPJ.value([]);

                                var lObjetoInsp = [];
                                var multiselectInsp = $("#Id_Inspector_rpt7").data("kendoMultiSelect");
                                multiselectInsp.setDataSource(lObjetoInsp);
                                multiselectInsp.value([]);

                                if (cant > 0) {
                                    var lObjeto = [];
                                    lObjeto.push({
                                        value: "",
                                        text: ""
                                    });
                                    $.each(l_T_MAE_TIPO_ACTIVIDAD, function (index, value) {
                                        var Objeto = {
                                            value: value.ID_TIPO_ACTIVIDAD_DS,
                                            text: value.DESCRIPCION
                                        }
                                        lObjeto.push(Objeto);
                                    });

                                    multiselect = $("#l_T_Mae_Tipo_Actividad_ds_rpt7").data("kendoComboBox");
                                    multiselect.setDataSource(lObjeto);
                                    multiselect.value([]);
                                    //console.log(lObjeto);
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


                    var lObjetoTipoActividad = [];
                    var multiselectActividad = $("#l_T_Mae_Tipo_Actividad_ds_rpt7").data("kendoComboBox");
                    multiselectActividad.setDataSource(lObjetoTipoActividad);
                    multiselectActividad.value([]);

                    var lObjetoMes = [];
                    var multiselectMes = $("#l_T_Genm_Mes_Id_rpt7").data("kendoMultiSelect");
                    multiselectMes.setDataSource(lObjetoMes);
                    multiselectMes.value([]);

                    var lObjetoGir = [];
                    var multiselectGir = $("#l_T_Genm_Giro_Id_rpt7").data("kendoMultiSelect");
                    multiselectGir.setDataSource(lObjetoGir);
                    multiselectGir.value([]);

                    var lObjetoHab = [];
                    var multiselectHab = $("#l_T_Genm_Habilitacion_Id_rpt7").data("kendoMultiSelect");
                    multiselectHab.setDataSource(lObjetoHab);
                    multiselectHab.value([]);

                    var lObjetoPJ = [];
                    var multiselectPJ = $("#l_T_Genm_Persona_Juridica_Id_rpt7").data("kendoMultiSelect");
                    multiselectPJ.setDataSource(lObjetoPJ);
                    multiselectPJ.value([]);

                    var lObjetoInsp = [];
                    var multiselectInsp = $("#Id_Inspector_rpt7").data("kendoMultiSelect");
                    multiselectInsp.setDataSource(lObjetoInsp);
                    multiselectInsp.value([]);


                }

            }
        }
    });

    $("#l_T_Mae_Tipo_Actividad_ds_rpt7").css("width", "100%").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function (e) {

            if ($.trim($("#l_T_Mae_Tipo_Actividad_ds_rpt7").data("kendoComboBox").value()) != "" && $("#l_T_Mae_Tipo_Actividad_ds_rpt7").data("kendoComboBox").value() != null) {

                $.ajax({
                    datatype: 'json',
                    url: '/PlanVigilanciaRptAdmin/GetMesesPV',
                    type: 'POST',
                    contentType: "application/json",
                    data: JSON.stringify({
                        Id_Plan_Vigilancia: $.trim($("#l_T_Genm_Plan_Vigilancia_Id_rpt7").data("kendoComboBox").value()),
                        Id_Tipo_Actividad: $("#l_T_Mae_Tipo_Actividad_ds_rpt7").data("kendoComboBox").value()
                    }),
                    beforeSend: function () {
                        bloquoteObject();
                    },
                    success: function (data) {

                        if (!data.rpta) {
                            errorAddModelo("divErrorReporte7", "ulListaErrorReporte7", data.errores);
                        } else {

                            var l_T_Mae_Mes = data.data;
                            var cant = l_T_Mae_Mes.length;
                            //console.log(l_T_Mae_Mes.length);
                            
                            var lObjetoMes = [];
                            var multiselectMes = $("#l_T_Genm_Mes_Id_rpt7").data("kendoMultiSelect");
                            multiselectMes.setDataSource(lObjetoMes);
                            multiselectMes.value([]);

                            var lObjetoGir = [];
                            var multiselectGir = $("#l_T_Genm_Giro_Id_rpt7").data("kendoMultiSelect");
                            multiselectGir.setDataSource(lObjetoGir);
                            multiselectGir.value([]);

                            var lObjetoHab = [];
                            var multiselectHab = $("#l_T_Genm_Habilitacion_Id_rpt7").data("kendoMultiSelect");
                            multiselectHab.setDataSource(lObjetoHab);
                            multiselectHab.value([]);

                            var lObjetoPJ = [];
                            var multiselectPJ = $("#l_T_Genm_Persona_Juridica_Id_rpt7").data("kendoMultiSelect");
                            multiselectPJ.setDataSource(lObjetoPJ);
                            multiselectPJ.value([]);

                            var lObjetoInsp = [];
                            var multiselectInsp = $("#Id_Inspector_rpt7").data("kendoMultiSelect");
                            multiselectInsp.setDataSource(lObjetoInsp);
                            multiselectInsp.value([]);

                            
                            if (cant > 0) {

                                lObjetoMes.push({
                                    value: 0,
                                    text: "TODOS"
                                });
                                $.each(l_T_Mae_Mes, function (index, value) {
                                    var Objeto = {
                                        value: value.ID_MES,
                                        text: value.DESCRIPCION
                                    }
                                    lObjetoMes.push(Objeto);
                                });

                                multiselect = $("#l_T_Genm_Mes_Id_rpt7").data("kendoMultiSelect");
                                multiselect.setDataSource(lObjetoMes);
                                multiselect.value([]);
                                //console.log(lObjetoMes);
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

                var lObjetoMes = [];
                var multiselectMes = $("#l_T_Genm_Mes_Id_rpt7").data("kendoMultiSelect");
                multiselectMes.setDataSource(lObjetoMes);
                multiselectMes.value([]);

                var lObjetoGir = [];
                var multiselectGir = $("#l_T_Genm_Giro_Id_rpt7").data("kendoMultiSelect");
                multiselectGir.setDataSource(lObjetoGir);
                multiselectGir.value([]);

                var lObjetoHab = [];
                var multiselectHab = $("#l_T_Genm_Habilitacion_Id_rpt7").data("kendoMultiSelect");
                multiselectHab.setDataSource(lObjetoHab);
                multiselectHab.value([]);

                var lObjetoPJ = [];
                var multiselectPJ = $("#l_T_Genm_Persona_Juridica_Id_rpt7").data("kendoMultiSelect");
                multiselectPJ.setDataSource(lObjetoPJ);
                multiselectPJ.value([]);

                var lObjetoInsp = [];
                var multiselectInsp = $("#Id_Inspector_rpt7").data("kendoMultiSelect");
                multiselectInsp.setDataSource(lObjetoInsp);
                multiselectInsp.value([]);
            }

        }
    });

    $("#l_T_Genm_Mes_Id_rpt7").kendoMultiSelect({
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function (e) {
            if ($("#l_T_Genm_Mes_Id_rpt7").data("kendoMultiSelect").value().indexOf(0) >= 0) {
                this.value([0]);


            }

            if ($.trim($("#l_T_Genm_Mes_Id_rpt7").data("kendoMultiSelect").value()) != "" && $("#l_T_Genm_Mes_Id_rpt7").data("kendoMultiSelect").value() != null) {

                $.ajax({
                    datatype: 'json',
                    url: '/PlanVigilanciaRptAdmin/GetGiroPVigi',
                    type: 'POST',
                    contentType: "application/json",
                    data: JSON.stringify({
                        Id_Coordinacion_Tecnica: $.trim($("#l_T_Genm_Coordinacion_Tecnica_7").data("kendoComboBox").value()),
                        Id_Plan_Vigilancia: $.trim($("#l_T_Genm_Plan_Vigilancia_Id_rpt7").data("kendoComboBox").value()),
                        Id_Tipo_Actividad: $("#l_T_Mae_Tipo_Actividad_ds_rpt7").data("kendoComboBox").value(),
                        Id_Mes: $("#l_T_Genm_Mes_Id_rpt7").data("kendoMultiSelect").value().join()
                    }),
                    beforeSend: function () {
                        bloquoteObject();
                    },
                    success: function (data) {

                        if (!data.rpta) {
                            errorAddModelo("divErrorReporte7", "ulListaErrorReporte7", data.errores);
                        } else {
                            var l_T_GENM_GIRO = data.l_T_GENM_GIRO;


                            var lObjetoGir = [];
                            var multiselectGir = $("#l_T_Genm_Giro_Id_rpt7").data("kendoMultiSelect");
                            multiselectGir.setDataSource(lObjetoGir);
                            multiselectGir.value([]);

                            var lObjetoHab = [];
                            var multiselectHab = $("#l_T_Genm_Habilitacion_Id_rpt7").data("kendoMultiSelect");
                            multiselectHab.setDataSource(lObjetoHab);
                            multiselectHab.value([]);

                            var lObjetoPJ = [];
                            var multiselectPJ = $("#l_T_Genm_Persona_Juridica_Id_rpt7").data("kendoMultiSelect");
                            multiselectPJ.setDataSource(lObjetoPJ);
                            multiselectPJ.value([]);

                            var lObjetoInsp = [];
                            var multiselectInsp = $("#Id_Inspector_rpt7").data("kendoMultiSelect");
                            multiselectInsp.setDataSource(lObjetoInsp);
                            multiselectInsp.value([]);


                            lObjetoGir.push({
                                value: 0,
                                text: "TODOS"
                            });

                            $.each(l_T_GENM_GIRO, function (index, value) {
                                var Objeto = {
                                    value: value.ID_GIRO,
                                    text: value.DESCRIPCION
                                }
                                lObjetoGir.push(Objeto);
                            });
                            var multiselect = $("#l_T_Genm_Giro_Id_rpt7").data("kendoMultiSelect");
                            multiselect.setDataSource(lObjetoGir);
                            multiselect.value([]);
                            

                        }
                        desbloqObject();
                    }
                }).fail(function (jqxhr, textStatus, error) {
                    var err = textStatus + ', ' + error;
                    desbloqObject();
                });


            }
            else {

                var lObjetoGir = [];
                var multiselectGir = $("#l_T_Genm_Giro_Id_rpt7").data("kendoMultiSelect");
                multiselectGir.setDataSource(lObjetoGir);
                multiselectGir.value([]);

                var lObjetoHab = [];
                var multiselectHab = $("#l_T_Genm_Habilitacion_Id_rpt7").data("kendoMultiSelect");
                multiselectHab.setDataSource(lObjetoHab);
                multiselectHab.value([]);

                var lObjetoPJ = [];
                var multiselectPJ = $("#l_T_Genm_Persona_Juridica_Id_rpt7").data("kendoMultiSelect");
                multiselectPJ.setDataSource(lObjetoPJ);
                multiselectPJ.value([]);

                var lObjetoInsp = [];
                var multiselectInsp = $("#Id_Inspector_rpt7").data("kendoMultiSelect");
                multiselectInsp.setDataSource(lObjetoInsp);
                multiselectInsp.value([]);

            }

        }
    });

    $("#l_T_Genm_Giro_Id_rpt7").kendoMultiSelect({
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {            

            if ($("#l_T_Genm_Giro_Id_rpt7").data("kendoMultiSelect").value().indexOf(0) >= 0) {
                this.value([0]);


            }

            if ($.trim($("#l_T_Genm_Giro_Id_rpt7").data("kendoMultiSelect").value()) != "" && $("#l_T_Genm_Giro_Id_rpt7").data("kendoMultiSelect").value() != null)
            {

                $.ajax({
                    datatype: 'json',
                    url: '/PlanVigilanciaRptAdmin/GetHabilAirOpePV',
                    type: 'POST',
                    contentType: "application/json",
                    data: JSON.stringify({                        
                        Id_Plan_Vigilancia: $.trim($("#l_T_Genm_Plan_Vigilancia_Id_rpt7").data("kendoComboBox").value()),
                        Id_Tipo_Actividad: $("#l_T_Mae_Tipo_Actividad_ds_rpt7").data("kendoComboBox").value(),
                        Id_Mes: $("#l_T_Genm_Mes_Id_rpt7").data("kendoMultiSelect").value().join(),
                        Id_Giro: $("#l_T_Genm_Giro_Id_rpt7").data("kendoMultiSelect").value().join()
                        
                    }),
                    beforeSend: function () {
                        bloquoteObject();
                    },
                    success: function (data) {

                        if (!data.rpta) {
                            errorAddModelo("divErrorReporte7", "ulListaErrorReporte7", data.errores);
                        } else {
                            var l_T_GENM_HABILITACION = data.l_T_GENM_HABILITACION;
                            var cant = l_T_GENM_HABILITACION.length;

                            var lObjetoHab = [];
                            var multiselectHab = $("#l_T_Genm_Habilitacion_Id_rpt7").data("kendoMultiSelect");
                            multiselectHab.setDataSource(lObjetoHab);
                            multiselectHab.value([]);

                            var lObjetoPJ = [];
                            var multiselectPJ = $("#l_T_Genm_Persona_Juridica_Id_rpt7").data("kendoMultiSelect");
                            multiselectPJ.setDataSource(lObjetoPJ);
                            multiselectPJ.value([]);

                            var lObjetoInsp = [];
                            var multiselectInsp = $("#Id_Inspector_rpt7").data("kendoMultiSelect");
                            multiselectInsp.setDataSource(lObjetoInsp);
                            multiselectInsp.value([]);

                            
                            lObjetoHab.push({
                                value: 0,
                                text: "TODOS"
                            });

                            $.each(l_T_GENM_HABILITACION, function (index, value) {
                                var Objeto = {
                                    value: value.ID_HABILITACION,
                                    text: value.DESCRIPCION
                                }
                                lObjetoHab.push(Objeto);
                            });
                            var multiselect = $("#l_T_Genm_Habilitacion_Id_rpt7").data("kendoMultiSelect");
                            multiselect.setDataSource(lObjetoHab);
                            multiselect.value([]);
                            


                        }
                        desbloqObject();
                    }
                }).fail(function (jqxhr, textStatus, error) {
                    var err = textStatus + ', ' + error;
                    desbloqObject();
                });


            }
            else {

                var lObjetoHab = [];
                var multiselectHab = $("#l_T_Genm_Habilitacion_Id_rpt7").data("kendoMultiSelect");
                multiselectHab.setDataSource(lObjetoHab);
                multiselectHab.value([]);

                var lObjetoPJ = [];
                var multiselectPJ = $("#l_T_Genm_Persona_Juridica_Id_rpt7").data("kendoMultiSelect");
                multiselectPJ.setDataSource(lObjetoPJ);
                multiselectPJ.value([]);

                var lObjetoInsp = [];
                var multiselectInsp = $("#Id_Inspector_rpt7").data("kendoMultiSelect");
                multiselectInsp.setDataSource(lObjetoInsp);
                multiselectInsp.value([]);

            }

            
        }
    });

    $("#l_T_Genm_Habilitacion_Id_rpt7").kendoMultiSelect({
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function (e) {

            //console.log($("#l_T_Genm_Habilitacion_Id_rpt7").data("kendoMultiSelect").value().indexOf(0));
            if ($("#l_T_Genm_Habilitacion_Id_rpt7").data("kendoMultiSelect").value().indexOf(0) >= 0) {
                this.value([0]);
            }

            if ($.trim($("#l_T_Genm_Habilitacion_Id_rpt7").data("kendoMultiSelect").value()) != "" && $("#l_T_Genm_Habilitacion_Id_rpt7").data("kendoMultiSelect").value() != null) {

                $.ajax({
                    datatype: 'json',
                    url: '/PlanVigilanciaRptAdmin/GetJuridAirOpePV',
                    type: 'POST',
                    contentType: "application/json",
                    data: JSON.stringify({
                        Id_Plan_Vigilancia: $.trim($("#l_T_Genm_Plan_Vigilancia_Id_rpt7").data("kendoComboBox").value()),
                        Id_Tipo_Actividad: $("#l_T_Mae_Tipo_Actividad_ds_rpt7").data("kendoComboBox").value(),
                        Id_Mes: $("#l_T_Genm_Mes_Id_rpt7").data("kendoMultiSelect").value().join(),
                        Id_Giro: $("#l_T_Genm_Giro_Id_rpt7").data("kendoMultiSelect").value().join(),
                        Id_Habilitacion: $("#l_T_Genm_Habilitacion_Id_rpt7").data("kendoMultiSelect").value().join()
                    }),
                    beforeSend: function () {
                        bloquoteObject();
                    },
                    success: function (data) {

                        if (!data.rpta) {
                            errorAddModelo("divErrorReporte7", "ulListaErrorReporte7", data.errores);
                        } else {
                            var l_T_GENM_PERSONA_JURIDICA = data.l_T_GENM_PERSONA_JURIDICA;
                            
                            var lObjetoPJ = [];
                            var multiselectPJ = $("#l_T_Genm_Persona_Juridica_Id_rpt7").data("kendoMultiSelect");
                            multiselectPJ.setDataSource(lObjetoPJ);
                            multiselectPJ.value([]);

                            var lObjetoInsp = [];
                            var multiselectInsp = $("#Id_Inspector_rpt7").data("kendoMultiSelect");
                            multiselectInsp.setDataSource(lObjetoInsp);
                            multiselectInsp.value([]);

                            
                            lObjetoPJ.push({
                                value: 0,
                                text: "TODOS"
                            });

                            $.each(l_T_GENM_PERSONA_JURIDICA, function (index, value) {
                                var Objeto = {
                                    value: value.ID_PERSONA_JURIDICA,
                                    text: value.RAZON_SOCIAL
                                }
                                lObjetoPJ.push(Objeto);
                            });
                            var multiselect = $("#l_T_Genm_Persona_Juridica_Id_rpt7").data("kendoMultiSelect");
                            multiselect.setDataSource(lObjetoPJ);
                            multiselect.value([]);
                            

                        }
                        desbloqObject();
                    }
                }).fail(function (jqxhr, textStatus, error) {
                    var err = textStatus + ', ' + error;
                    desbloqObject();
                });


            }
            else {

                var lObjetoPJ = [];
                var multiselectPJ = $("#l_T_Genm_Persona_Juridica_Id_rpt7").data("kendoMultiSelect");
                multiselectPJ.setDataSource(lObjetoPJ);
                multiselectPJ.value([]);

                var lObjetoInsp = [];
                var multiselectInsp = $("#Id_Inspector_rpt7").data("kendoMultiSelect");
                multiselectInsp.setDataSource(lObjetoInsp);
                multiselectInsp.value([]);

            }


        }
    });

    $("#l_T_Genm_Persona_Juridica_Id_rpt7").kendoMultiSelect({
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function (e) {
            if ($("#l_T_Genm_Persona_Juridica_Id_rpt7").data("kendoMultiSelect").value().indexOf(0) >= 0) {
                this.value([0]);


            }

            if ($.trim($("#l_T_Genm_Persona_Juridica_Id_rpt7").data("kendoMultiSelect").value()) != "" && $("#l_T_Genm_Persona_Juridica_Id_rpt7").data("kendoMultiSelect").value() != null)
            {

                $.ajax({
                    datatype: 'json',
                    url: '/PlanVigilanciaRptAdmin/GetInspectorAirOpePV',
                    type: 'POST',
                    contentType: "application/json",
                    data: JSON.stringify({
                        Id_Plan_Vigilancia: $.trim($("#l_T_Genm_Plan_Vigilancia_Id_rpt7").data("kendoComboBox").value()),
                        Id_Tipo_Actividad: $("#l_T_Mae_Tipo_Actividad_ds_rpt7").data("kendoComboBox").value(),
                        Id_Mes: $("#l_T_Genm_Mes_Id_rpt7").data("kendoMultiSelect").value().join(),
                        Id_Giro: $("#l_T_Genm_Giro_Id_rpt7").data("kendoMultiSelect").value().join(),
                        Id_Habilitacion: $("#l_T_Genm_Habilitacion_Id_rpt7").data("kendoMultiSelect").value().join(),
                        Id_Persona_Juridica: $("#l_T_Genm_Persona_Juridica_Id_rpt7").data("kendoMultiSelect").value().join()
                    }),
                    beforeSend: function () {
                        bloquoteObject();
                    },
                    success: function (data) {

                        if (!data.rpta) {
                            errorAddModelo("divErrorReporte7", "ulListaErrorReporte7", data.errores);
                        } else {

                            var l_T_Genm_Inspector = data.data;
                            var cant = l_T_Genm_Inspector.length;
                            //console.log(l_T_Genm_Inspector.length);

                            var lObjetoInsp = [];
                            var multiselectInsp = $("#Id_Inspector_rpt7").data("kendoMultiSelect");
                            multiselectInsp.setDataSource(lObjetoInsp);
                            multiselectInsp.value([]);

                            if (cant > 0) {

                                lObjetoInsp.push({
                                    value: 0,
                                    text: "TODOS"
                                });
                                $.each(l_T_Genm_Inspector, function (index, value) {
                                    var Objeto = {
                                        value: value.ID_INSPECTOR,
                                        text: value.XNOMBRECOMPLETO
                                    }
                                    lObjetoInsp.push(Objeto);
                                });

                                multiselect = $("#Id_Inspector_rpt7").data("kendoMultiSelect");
                                multiselect.setDataSource(lObjetoInsp);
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


                var lObjetoInsp = [];
                var multiselectInsp = $("#Id_Inspector_rpt7").data("kendoMultiSelect");
                multiselectInsp.setDataSource(lObjetoInsp);
                multiselectInsp.value([]);

            }

        }
    });

    $("#Id_Inspector_rpt7").kendoMultiSelect({
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function (e) {
            if ($("#Id_Inspector_rpt7").data("kendoMultiSelect").value().indexOf(0) >= 0) {
                this.value([0]);
            }

        }
    });


    /**/

    /* 8 */

    $("#l_T_Genm_Coordinacion_Tecnica_8").css("width", "100%").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            } else {
                if ($.trim($("#l_T_Genm_Coordinacion_Tecnica_8").data("kendoComboBox").value()) != "" && $("#l_T_Genm_Coordinacion_Tecnica_8").data("kendoComboBox").value() != null) {

                    $.ajax({
                        datatype: 'json',
                        url: '/PlanVigilanciaRptAdmin/GetPlanVigilancia',
                        type: 'POST',
                        contentType: "application/json",
                        data: JSON.stringify({
                            Id_Coordinacion_Tecnica: $.trim($("#l_T_Genm_Coordinacion_Tecnica_8").data("kendoComboBox").value())
                        }),
                        beforeSend: function () {
                            bloquoteObject();
                        },
                        success: function (data) {

                            if (!data.rpta) {
                                errorAddModelo("divErrorReporte8", "ulListaErrorReporte8", data.errores);
                            } else {
                                var l_T_GENM_PLAN_VIGILANCIA_dS = data.l_T_GENM_PLAN_VIGILANCIA_dS;

                                var lObjetoPV = [];
                                var multiselectPV = $("#l_T_Genm_Plan_Vigilancia_Id_rpt8").data("kendoComboBox");
                                multiselectPV.setDataSource(lObjetoPV);
                                multiselectPV.value([]);

                                var lObjetoTipoActividad = [];
                                var multiselectActividad = $("#l_T_Mae_Tipo_Actividad_ds_rpt8").data("kendoComboBox");
                                multiselectActividad.setDataSource(lObjetoTipoActividad);
                                multiselectActividad.value([]);

                                var lObjetoMes = [];
                                var multiselectMes = $("#l_T_Genm_Mes_Id_rpt8").data("kendoMultiSelect");
                                multiselectMes.setDataSource(lObjetoMes);
                                multiselectMes.value([]);

                                var lObjetoInsp = [];
                                var multiselectInsp = $("#Id_Inspector_rpt8").data("kendoMultiSelect");
                                multiselectInsp.setDataSource(lObjetoInsp);
                                multiselectInsp.value([]);

                                var lObjetoGir = [];
                                var multiselectGir = $("#l_T_Genm_Giro_Id_rpt8").data("kendoComboBox");
                                multiselectGir.setDataSource(lObjetoGir);
                                multiselectGir.value([]);

                                var lObjetoHab = [];
                                var multiselectHab = $("#l_T_Genm_Habilitacion_Id_rpt8").data("kendoMultiSelect");
                                multiselectHab.setDataSource(lObjetoHab);
                                multiselectHab.value([]);

                                var lObjeto = [];
                                lObjeto.push({
                                    value: "",
                                    text: "[SELECCIONE]"
                                });
                                $.each(l_T_GENM_PLAN_VIGILANCIA_dS, function (index, value) {
                                    var Objeto = {
                                        value: value.XID_PLAN_VIGILANCIA_DS,
                                        text: value.DESCRIPCION_ANO
                                    }
                                    lObjeto.push(Objeto);
                                });
                                var multiselect = $("#l_T_Genm_Plan_Vigilancia_Id_rpt8").data("kendoComboBox");
                                multiselect.setDataSource(lObjeto);
                            }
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

    $("#l_T_Genm_Plan_Vigilancia_Id_rpt8").css("width", "100%").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            } else {

                if ($.trim($("#l_T_Genm_Plan_Vigilancia_Id_rpt8").data("kendoComboBox").value()) != "" && $("#l_T_Genm_Plan_Vigilancia_Id_rpt8").data("kendoComboBox").value() != null) {

                    $.ajax({
                        datatype: 'json',
                        url: '/PlanVigilanciaRptAdmin/GetTipoActividadPV',
                        type: 'POST',
                        contentType: "application/json",
                        data: JSON.stringify({                            
                            Id_Plan_Vigilancia: $.trim($("#l_T_Genm_Plan_Vigilancia_Id_rpt8").data("kendoComboBox").value())
                        }),
                        beforeSend: function () {
                            bloquoteObject();
                        },
                        success: function (data) {

                            if (!data.rpta) {
                                errorAddModelo("divErrorReporte8", "ulListaErrorReporte8", data.errores);
                            } else {
                                var l_T_MAE_TIPO_ACTIVIDAD = data.data;
                                var cant = l_T_MAE_TIPO_ACTIVIDAD.length;
                                //console.log(l_T_MAE_TIPO_ACTIVIDAD.length);


                                var lObjetoTipoActividad = [];
                                var multiselectActividad = $("#l_T_Mae_Tipo_Actividad_ds_rpt8").data("kendoComboBox");
                                multiselectActividad.setDataSource(lObjetoTipoActividad);
                                multiselectActividad.value([]);

                                var lObjetoMes = [];
                                var multiselectMes = $("#l_T_Genm_Mes_Id_rpt8").data("kendoMultiSelect");
                                multiselectMes.setDataSource(lObjetoMes);
                                multiselectMes.value([]);

                                var lObjetoInsp = [];
                                var multiselectInsp = $("#Id_Inspector_rpt8").data("kendoMultiSelect");
                                multiselectInsp.setDataSource(lObjetoInsp);
                                multiselectInsp.value([]);

                                var lObjetoGir = [];
                                var multiselectGir = $("#l_T_Genm_Giro_Id_rpt8").data("kendoComboBox");
                                multiselectGir.setDataSource(lObjetoGir);
                                multiselectGir.value([]);

                                var lObjetoHab = [];
                                var multiselectHab = $("#l_T_Genm_Habilitacion_Id_rpt8").data("kendoMultiSelect");
                                multiselectHab.setDataSource(lObjetoHab);
                                multiselectHab.value([]);



                                if (cant > 0) {
                                    var lObjeto = [];
                                    lObjeto.push({
                                        value: "",
                                        text: "[SELECCIONE]"
                                    });
                                    $.each(l_T_MAE_TIPO_ACTIVIDAD, function (index, value) {
                                        var Objeto = {
                                            value: value.ID_TIPO_ACTIVIDAD_DS,
                                            text: value.DESCRIPCION
                                        }
                                        lObjeto.push(Objeto);
                                    });

                                    multiselect = $("#l_T_Mae_Tipo_Actividad_ds_rpt8").data("kendoComboBox");
                                    multiselect.setDataSource(lObjeto);
                                    multiselect.value([]);
                                    //console.log(lObjeto);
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
                    var lObjetoTipoActividad = [];
                    var multiselectActividad = $("#l_T_Mae_Tipo_Actividad_ds_rpt8").data("kendoComboBox");
                    multiselectActividad.setDataSource(lObjetoTipoActividad);
                    multiselectActividad.value([]);

                    var lObjetoMes = [];
                    var multiselectMes = $("#l_T_Genm_Mes_Id_rpt8").data("kendoMultiSelect");
                    multiselectMes.setDataSource(lObjetoMes);
                    multiselectMes.value([]);

                    var lObjetoInsp = [];
                    var multiselectInsp = $("#Id_Inspector_rpt8").data("kendoMultiSelect");
                    multiselectInsp.setDataSource(lObjetoInsp);
                    multiselectInsp.value([]);

                    var lObjetoGir = [];
                    var multiselectGir = $("#l_T_Genm_Giro_Id_rpt8").data("kendoComboBox");
                    multiselectGir.setDataSource(lObjetoGir);
                    multiselectGir.value([]);

                    var lObjetoHab = [];
                    var multiselectHab = $("#l_T_Genm_Habilitacion_Id_rpt8").data("kendoMultiSelect");
                    multiselectHab.setDataSource(lObjetoHab);
                    multiselectHab.value([]);
                }

            }
        }
    });


    $("#l_T_Mae_Tipo_Actividad_ds_rpt8").css("width", "100%").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function (e) {
            
            if ($.trim($("#l_T_Mae_Tipo_Actividad_ds_rpt8").data("kendoComboBox").value()) != "" && $("#l_T_Mae_Tipo_Actividad_ds_rpt8").data("kendoComboBox").value() != null) {

                $.ajax({
                    datatype: 'json',
                    url: '/PlanVigilanciaRptAdmin/GetMesesPV',
                    type: 'POST',
                    contentType: "application/json",
                    data: JSON.stringify({                        
                        Id_Plan_Vigilancia: $.trim($("#l_T_Genm_Plan_Vigilancia_Id_rpt8").data("kendoComboBox").value()),
                        Id_Tipo_Actividad: $("#l_T_Mae_Tipo_Actividad_ds_rpt8").data("kendoComboBox").value()
                    }),
                    beforeSend: function () {
                        bloquoteObject();
                    },
                    success: function (data) {

                        if (!data.rpta) {
                            errorAddModelo("divErrorReporte8", "ulListaErrorReporte8", data.errores);
                        } else {

                            var l_T_Mae_Mes = data.data;
                            var cant = l_T_Mae_Mes.length;
                            //console.log(l_T_Mae_Mes.length);
                            
                            var lObjetoMes = [];
                            var multiselectMes = $("#l_T_Genm_Mes_Id_rpt8").data("kendoMultiSelect");
                            multiselectMes.setDataSource(lObjetoMes);
                            multiselectMes.value([]);

                            var lObjetoInsp = [];
                            var multiselectInsp = $("#Id_Inspector_rpt8").data("kendoMultiSelect");
                            multiselectInsp.setDataSource(lObjetoInsp);
                            multiselectInsp.value([]);

                            var lObjetoGir = [];
                            var multiselectGir = $("#l_T_Genm_Giro_Id_rpt8").data("kendoComboBox");
                            multiselectGir.setDataSource(lObjetoGir);
                            multiselectGir.value([]);

                            var lObjetoHab = [];
                            var multiselectHab = $("#l_T_Genm_Habilitacion_Id_rpt8").data("kendoMultiSelect");
                            multiselectHab.setDataSource(lObjetoHab);
                            multiselectHab.value([]);

                            if (cant > 0) {

                                lObjetoMes.push({
                                    value: 0,
                                    text: "TODOS"
                                });
                                $.each(l_T_Mae_Mes, function (index, value) {
                                    var Objeto = {
                                        value: value.ID_MES,
                                        text: value.DESCRIPCION
                                    }
                                    lObjetoMes.push(Objeto);
                                });

                                multiselect = $("#l_T_Genm_Mes_Id_rpt7").data("kendoMultiSelect");
                                multiselect.setDataSource(lObjetoMes);
                                multiselect.value([]);
                                //console.log(lObjetoMes);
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
                var lObjetoMes = [];
                var multiselectMes = $("#l_T_Genm_Mes_Id_rpt8").data("kendoMultiSelect");
                multiselectMes.setDataSource(lObjetoMes);
                multiselectMes.value([]);

                var lObjetoInsp = [];
                var multiselectInsp = $("#Id_Inspector_rpt8").data("kendoMultiSelect");
                multiselectInsp.setDataSource(lObjetoInsp);
                multiselectInsp.value([]);

                var lObjetoGir = [];
                var multiselectGir = $("#l_T_Genm_Giro_Id_rpt8").data("kendoComboBox");
                multiselectGir.setDataSource(lObjetoGir);
                multiselectGir.value([]);

                var lObjetoHab = [];
                var multiselectHab = $("#l_T_Genm_Habilitacion_Id_rpt8").data("kendoMultiSelect");
                multiselectHab.setDataSource(lObjetoHab);
                multiselectHab.value([]);
            }

        }
    });

    $("#l_T_Genm_Mes_Id_rpt8").kendoMultiSelect({
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function (e) {
            if ($("#l_T_Genm_Mes_Id_rpt8").data("kendoMultiSelect").value().indexOf(0) >= 0) {
                this.value([0]);


            }

            if ($.trim($("#l_T_Genm_Mes_Id_rpt8").data("kendoMultiSelect").value()) != "" && $("#l_T_Genm_Mes_Id_rpt8").data("kendoMultiSelect").value() != null) {

                $.ajax({
                    datatype: 'json',
                    url: '/PlanVigilanciaRptAdmin/GetGiroPVigi',
                    type: 'POST',
                    contentType: "application/json",
                    data: JSON.stringify({
                        Id_Coordinacion_Tecnica: $.trim($("#l_T_Genm_Coordinacion_Tecnica_8").data("kendoComboBox").value()),
                        Id_Plan_Vigilancia: $.trim($("#l_T_Genm_Plan_Vigilancia_Id_rpt8").data("kendoComboBox").value()),
                        Id_Tipo_Actividad: $("#l_T_Mae_Tipo_Actividad_ds_rpt8").data("kendoComboBox").value(),
                        Id_Mes: $("#l_T_Genm_Mes_Id_rpt8").data("kendoMultiSelect").value().join()
                    }),
                    beforeSend: function () {
                        bloquoteObject();
                    },
                    success: function (data) {

                        if (!data.rpta) {
                            errorAddModelo("divErrorReporte8", "ulListaErrorReporte8", data.errores);
                        } else {

                            var l_T_GENM_GIRO = data.l_T_GENM_GIRO;
                            
                            var lObjetoGir = [];
                            var multiselectGir = $("#l_T_Genm_Giro_Id_rpt8").data("kendoComboBox");
                            multiselectGir.setDataSource(lObjetoGir);
                            multiselectGir.value([]);

                            var lObjetoHab = [];
                            var multiselectHab = $("#l_T_Genm_Habilitacion_Id_rpt8").data("kendoMultiSelect");
                            multiselectHab.setDataSource(lObjetoHab);
                            multiselectHab.value([]);

                            var lObjetoInsp = [];
                            var multiselectInsp = $("#Id_Inspector_rpt8").data("kendoMultiSelect");
                            multiselectInsp.setDataSource(lObjetoInsp);
                            multiselectInsp.value([]);

                            $.each(l_T_GENM_GIRO, function (index, value) {
                                var Objeto = {
                                    value: value.XGIRO,
                                    text: value.DESCRIPCION
                                }
                                lObjetoGir.push(Objeto);
                            });
                            var multiselect = $("#l_T_Genm_Giro_Id_rpt8").data("kendoComboBox");
                            multiselect.setDataSource(lObjetoGir);

                        }
                        desbloqObject();
                    }
                }).fail(function (jqxhr, textStatus, error) {
                    var err = textStatus + ', ' + error;
                    desbloqObject();
                });


            }
            else {
                var lObjetoGir = [];
                var multiselectGir = $("#l_T_Genm_Giro_Id_rpt8").data("kendoComboBox");
                multiselectGir.setDataSource(lObjetoGir);
                multiselectGir.value([]);

                var lObjetoHab = [];
                var multiselectHab = $("#l_T_Genm_Habilitacion_Id_rpt8").data("kendoMultiSelect");
                multiselectHab.setDataSource(lObjetoHab);
                multiselectHab.value([]);

                var lObjetoInsp = [];
                var multiselectInsp = $("#Id_Inspector_rpt8").data("kendoMultiSelect");
                multiselectInsp.setDataSource(lObjetoInsp);
                multiselectInsp.value([]);
            }

        }
    });


    $("#l_T_Genm_Giro_Id_rpt8").css("width", "100%").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            } else {

                if ($.trim($("#l_T_Genm_Giro_Id_rpt8").data("kendoComboBox").value()) != "" && $("#l_T_Genm_Giro_Id_rpt8").data("kendoComboBox").value() != null) {

                    $.ajax({
                        datatype: 'json',
                        url: '/PlanVigilanciaRptAdmin/GetHabilitacionPV',
                        type: 'POST',
                        contentType: "application/json",
                        data: JSON.stringify({                            
                            Id_Plan_Vigilancia: $.trim($("#l_T_Genm_Plan_Vigilancia_Id_rpt8").data("kendoComboBox").value()),
                            Id_Tipo_Actividad: $("#l_T_Mae_Tipo_Actividad_ds_rpt8").data("kendoComboBox").value(),
                            Id_Mes: $("#l_T_Genm_Mes_Id_rpt8").data("kendoMultiSelect").value().join(),
                            Id_Giro: $.trim($("#l_T_Genm_Giro_Id_rpt8").data("kendoComboBox").value())

                        }),
                        beforeSend: function () {
                            bloquoteObject();
                        },
                        success: function (data) {

                            if (!data.rpta) {
                                errorAddModelo("divErrorReporte8", "ulListaErrorReporte8", data.errores);
                            } else {
                                var l_T_GENM_HABILITACION = data.l_T_GENM_HABILITACION;
                                var cant = l_T_GENM_HABILITACION.length;

                                var lObjetoHab = [];
                                var multiselectHab = $("#l_T_Genm_Habilitacion_Id_rpt8").data("kendoMultiSelect");
                                multiselectHab.setDataSource(lObjetoHab);
                                multiselectHab.value([]);

                                var lObjetoInsp = [];
                                var multiselectInsp = $("#Id_Inspector_rpt8").data("kendoMultiSelect");
                                multiselectInsp.setDataSource(lObjetoInsp);
                                multiselectInsp.value([]);


                                if (cant > 0) {
                                    lObjetoHab.push({
                                        value: 0,
                                        text: "TODOS"
                                    });

                                    $.each(l_T_GENM_HABILITACION, function (index, value) {
                                        var Objeto = {
                                            value: value.ID_HABILITACION,
                                            text: value.DESCRIPCION
                                        }
                                        lObjetoHab.push(Objeto);
                                    });
                                    var multiselect = $("#l_T_Genm_Habilitacion_Id_rpt8").data("kendoMultiSelect");
                                    multiselect.setDataSource(lObjetoHab);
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
                    var lObjetoHab = [];
                    var multiselectHab = $("#l_T_Genm_Habilitacion_Id_rpt8").data("kendoMultiSelect");
                    multiselectHab.setDataSource(lObjetoHab);
                    multiselectHab.value([]);

                    var lObjetoInsp = [];
                    var multiselectInsp = $("#Id_Inspector_rpt8").data("kendoMultiSelect");
                    multiselectInsp.setDataSource(lObjetoInsp);
                    multiselectInsp.value([]);
                }

            }
        }
    });

    $("#l_T_Genm_Habilitacion_Id_rpt8").kendoMultiSelect({
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function (e) {

            //console.log($("#l_T_Genm_Habilitacion_Id_rpt8").data("kendoMultiSelect").value().indexOf(0));
            if ($("#l_T_Genm_Habilitacion_Id_rpt8").data("kendoMultiSelect").value().indexOf(0) >= 0) {
                this.value([0]);
            }

            if ($.trim($("#l_T_Genm_Habilitacion_Id_rpt8").data("kendoMultiSelect").value()) != "" && $("#l_T_Genm_Habilitacion_Id_rpt8").data("kendoMultiSelect").value() != null) {

                $.ajax({
                    datatype: 'json',
                    url: '/PlanVigilanciaRptAdmin/GetInspectorPV',
                    type: 'POST',
                    contentType: "application/json",
                    data: JSON.stringify({
                        Id_Plan_Vigilancia: $.trim($("#l_T_Genm_Plan_Vigilancia_Id_rpt8").data("kendoComboBox").value()),
                        Id_Tipo_Actividad: $("#l_T_Mae_Tipo_Actividad_ds_rpt8").data("kendoComboBox").value(),
                        Id_Mes: $("#l_T_Genm_Mes_Id_rpt8").data("kendoMultiSelect").value().join(),
                        Id_Giro: $.trim($("#l_T_Genm_Giro_Id_rpt8").data("kendoComboBox").value()),
                        Id_Habilitacion: $("#l_T_Genm_Habilitacion_Id_rpt8").data("kendoMultiSelect").value().join()
                    }),
                    beforeSend: function () {
                        bloquoteObject();
                    },
                    success: function (data) {

                        if (!data.rpta) {
                            errorAddModelo("divErrorReporte8", "ulListaErrorReporte8", data.errores);
                        } else {
                            var l_T_Genm_Inspector = data.data;
                            var cant = l_T_Genm_Inspector.length;
                            //console.log(l_T_Genm_Inspector.length);

                            var lObjetoInsp = [];
                            var multiselectInsp = $("#Id_Inspector_rpt8").data("kendoMultiSelect");
                            multiselectInsp.setDataSource(lObjetoInsp);
                            multiselectInsp.value([]);

                            if (cant > 0) {

                                lObjetoInsp.push({
                                    value: 0,
                                    text: "TODOS"
                                });
                                $.each(l_T_Genm_Inspector, function (index, value) {
                                    var Objeto = {
                                        value: value.ID_USUARIO,
                                        text: value.FULLNAME_PERSONA_NATURAL
                                    }
                                    lObjetoInsp.push(Objeto);
                                });

                                multiselect = $("#Id_Inspector_rpt8").data("kendoMultiSelect");
                                multiselect.setDataSource(lObjetoInsp);
                                multiselect.value([]);
                                //console.log(lObjetoInsp);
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

                var lObjetoInsp = [];
                var multiselectInsp = $("#Id_Inspector_rpt8").data("kendoMultiSelect");
                multiselectInsp.setDataSource(lObjetoInsp);
                multiselectInsp.value([]);

            }


        }
    });

    $("#Id_Inspector_rpt8").kendoMultiSelect({
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function (e) {
            if ($("#Id_Inspector_rpt8").data("kendoMultiSelect").value().indexOf(0) >= 0) {
                this.value([0]);
            }

        }
    });

    
    /* 9 */
    $("#l_T_Genm_Coordinacion_Tecnica_9").css("width", "100%").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            } else {
                if ($.trim($("#l_T_Genm_Coordinacion_Tecnica_9").data("kendoComboBox").value()) != "" && $("#l_T_Genm_Coordinacion_Tecnica_9").data("kendoComboBox").value() != null) {

                    $.ajax({
                        datatype: 'json',
                        url: '/PlanVigilanciaRptAdmin/GetPlanVigilancia',
                        type: 'POST',
                        contentType: "application/json",
                        data: JSON.stringify({
                            Id_Coordinacion_Tecnica: $.trim($("#l_T_Genm_Coordinacion_Tecnica_9").data("kendoComboBox").value())
                        }),
                        beforeSend: function () {
                            bloquoteObject();
                        },
                        success: function (data) {

                            if (!data.rpta) {
                                errorAddModelo("divErrorReporte9", "ulListaErrorReporte9", data.errores);
                            } else {
                                var l_T_GENM_PLAN_VIGILANCIA_dS = data.l_T_GENM_PLAN_VIGILANCIA_dS;

                                var lObjetoPV = [];
                                var multiselectPV = $("#l_T_Genm_Plan_Vigilancia_Id_rpt9").data("kendoComboBox");
                                multiselectPV.setDataSource(lObjetoPV);
                                multiselectPV.value([]);

                                var lObjetoTipoActividad = [];
                                var multiselectActividad = $("#l_T_Mae_Tipo_Actividad_ds_rpt9").data("kendoMultiSelect");
                                multiselectActividad.setDataSource(lObjetoTipoActividad);
                                multiselectActividad.value([]);

                                var lObjetoMes = [];
                                var multiselectMes = $("#l_T_Genm_Mes_Id_rpt9").data("kendoMultiSelect");
                                multiselectMes.setDataSource(lObjetoMes);
                                multiselectMes.value([]);

                                var lObjetoGir = [];
                                var multiselectGir = $("#l_T_Genm_Giro_Id_rpt9").data("kendoMultiSelect");
                                multiselectGir.setDataSource(lObjetoGir);
                                multiselectGir.value([]);

                                var lObjetoHab = [];
                                var multiselectHab = $("#l_T_Genm_Habilitacion_Id_rpt9").data("kendoMultiSelect");
                                multiselectHab.setDataSource(lObjetoHab);
                                multiselectHab.value([]);

                                var lObjetoPJ = [];
                                var multiselectPJ = $("#l_T_Genm_Persona_Juridica_Id_rpt9").data("kendoMultiSelect");
                                multiselectPJ.setDataSource(lObjetoPJ);
                                multiselectPJ.value([]);

                                var lObjetoInsp = [];
                                var multiselectInsp = $("#Id_Inspector_rpt9").data("kendoMultiSelect");
                                multiselectInsp.setDataSource(lObjetoInsp);
                                multiselectInsp.value([]);

                                var lObjeto = [];
                                lObjeto.push({
                                    value: "",
                                    text: "[SELECCIONE]"
                                });
                                $.each(l_T_GENM_PLAN_VIGILANCIA_dS, function (index, value) {
                                    var Objeto = {
                                        value: value.XID_PLAN_VIGILANCIA_DS,
                                        text: value.DESCRIPCION_ANO
                                    }
                                    lObjeto.push(Objeto);
                                });
                                var multiselect = $("#l_T_Genm_Plan_Vigilancia_Id_rpt9").data("kendoComboBox");
                                multiselect.setDataSource(lObjeto);
                            }
                            desbloqObject();
                        }
                    }).fail(function (jqxhr, textStatus, error) {
                        var err = textStatus + ', ' + error;
                        desbloqObject();
                    });

                }
                else {

                    var lObjetoPV = [];
                    var multiselectPV = $("#l_T_Genm_Plan_Vigilancia_Id_rpt9").data("kendoComboBox");
                    multiselectPV.setDataSource(lObjetoPV);
                    multiselectPV.value([]);

                    var lObjetoTipoActividad = [];
                    var multiselectActividad = $("#l_T_Mae_Tipo_Actividad_ds_rpt9").data("kendoMultiSelect");
                    multiselectActividad.setDataSource(lObjetoTipoActividad);
                    multiselectActividad.value([]);

                    var lObjetoMes = [];
                    var multiselectMes = $("#l_T_Genm_Mes_Id_rpt9").data("kendoMultiSelect");
                    multiselectMes.setDataSource(lObjetoMes);
                    multiselectMes.value([]);

                    var lObjetoGir = [];
                    var multiselectGir = $("#l_T_Genm_Giro_Id_rpt9").data("kendoMultiSelect");
                    multiselectGir.setDataSource(lObjetoGir);
                    multiselectGir.value([]);

                    var lObjetoHab = [];
                    var multiselectHab = $("#l_T_Genm_Habilitacion_Id_rpt9").data("kendoMultiSelect");
                    multiselectHab.setDataSource(lObjetoHab);
                    multiselectHab.value([]);

                    var lObjetoPJ = [];
                    var multiselectPJ = $("#l_T_Genm_Persona_Juridica_Id_rpt9").data("kendoMultiSelect");
                    multiselectPJ.setDataSource(lObjetoPJ);
                    multiselectPJ.value([]);

                    var lObjetoInsp = [];
                    var multiselectInsp = $("#Id_Inspector_rpt9").data("kendoMultiSelect");
                    multiselectInsp.setDataSource(lObjetoInsp);
                    multiselectInsp.value([]);

                }


            }
        }
    });

    $("#l_T_Genm_Plan_Vigilancia_Id_rpt9").css("width", "100%").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            } else {

                if ($.trim($("#l_T_Genm_Plan_Vigilancia_Id_rpt9").data("kendoComboBox").value()) != "" && $("#l_T_Genm_Plan_Vigilancia_Id_rpt9").data("kendoComboBox").value() != null) {

                    $.ajax({
                        datatype: 'json',
                        url: '/PlanVigilanciaRptAdmin/GetTipoActividadPV',
                        type: 'POST',
                        contentType: "application/json",
                        data: JSON.stringify({
                            Id_Plan_Vigilancia: $.trim($("#l_T_Genm_Plan_Vigilancia_Id_rpt9").data("kendoComboBox").value())
                        }),
                        beforeSend: function () {
                            bloquoteObject();
                        },
                        success: function (data) {

                            if (!data.rpta) {
                                errorAddModelo("divErrorReporte9", "ulListaErrorReporte9", data.errores);
                            } else {
                                var l_T_MAE_TIPO_ACTIVIDAD = data.data;
                                var cant = l_T_MAE_TIPO_ACTIVIDAD.length;
                                //console.log(l_T_MAE_TIPO_ACTIVIDAD.length);

                                var lObjetoTipoActividad = [];
                                var multiselectActividad = $("#l_T_Mae_Tipo_Actividad_ds_rpt9").data("kendoMultiSelect");
                                multiselectActividad.setDataSource(lObjetoTipoActividad);
                                multiselectActividad.value([]);

                                var lObjetoMes = [];
                                var multiselectMes = $("#l_T_Genm_Mes_Id_rpt9").data("kendoMultiSelect");
                                multiselectMes.setDataSource(lObjetoMes);
                                multiselectMes.value([]);

                                var lObjetoGir = [];
                                var multiselectGir = $("#l_T_Genm_Giro_Id_rpt9").data("kendoMultiSelect");
                                multiselectGir.setDataSource(lObjetoGir);
                                multiselectGir.value([]);

                                var lObjetoHab = [];
                                var multiselectHab = $("#l_T_Genm_Habilitacion_Id_rpt9").data("kendoMultiSelect");
                                multiselectHab.setDataSource(lObjetoHab);
                                multiselectHab.value([]);

                                var lObjetoPJ = [];
                                var multiselectPJ = $("#l_T_Genm_Persona_Juridica_Id_rpt9").data("kendoMultiSelect");
                                multiselectPJ.setDataSource(lObjetoPJ);
                                multiselectPJ.value([]);

                                var lObjetoInsp = [];
                                var multiselectInsp = $("#Id_Inspector_rpt9").data("kendoMultiSelect");
                                multiselectInsp.setDataSource(lObjetoInsp);
                                multiselectInsp.value([]);

                                if (cant > 0) {
                                    var lObjeto = [];                                    
                                    /*lObjeto.push({
                                        value: 0,
                                        text: "TODOS"
                                    });*/
                                    $.each(l_T_MAE_TIPO_ACTIVIDAD, function (index, value) {
                                        var Objeto = {
                                            value: value.ID_TIPO_ACTIVIDAD_DS,
                                            text: value.DESCRIPCION
                                        }
                                        lObjeto.push(Objeto);
                                    });

                                    //console.log(lObjeto);
                                    lObjeto.splice(2, 1);//borra opcion NO COMPLEMENTARIA
                                    

                                    multiselect = $("#l_T_Mae_Tipo_Actividad_ds_rpt9").data("kendoMultiSelect");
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


                    var lObjetoTipoActividad = [];
                    var multiselectActividad = $("#l_T_Mae_Tipo_Actividad_ds_rpt9").data("kendoMultiSelect");
                    multiselectActividad.setDataSource(lObjetoTipoActividad);
                    multiselectActividad.value([]);

                    var lObjetoMes = [];
                    var multiselectMes = $("#l_T_Genm_Mes_Id_rpt9").data("kendoMultiSelect");
                    multiselectMes.setDataSource(lObjetoMes);
                    multiselectMes.value([]);

                    var lObjetoGir = [];
                    var multiselectGir = $("#l_T_Genm_Giro_Id_rpt9").data("kendoMultiSelect");
                    multiselectGir.setDataSource(lObjetoGir);
                    multiselectGir.value([]);

                    var lObjetoHab = [];
                    var multiselectHab = $("#l_T_Genm_Habilitacion_Id_rpt9").data("kendoMultiSelect");
                    multiselectHab.setDataSource(lObjetoHab);
                    multiselectHab.value([]);

                    var lObjetoPJ = [];
                    var multiselectPJ = $("#l_T_Genm_Persona_Juridica_Id_rpt9").data("kendoMultiSelect");
                    multiselectPJ.setDataSource(lObjetoPJ);
                    multiselectPJ.value([]);

                    var lObjetoInsp = [];
                    var multiselectInsp = $("#Id_Inspector_rpt9").data("kendoMultiSelect");
                    multiselectInsp.setDataSource(lObjetoInsp);
                    multiselectInsp.value([]);


                }

            }
        }
    });

    $("#l_T_Mae_Tipo_Actividad_ds_rpt9").kendoMultiSelect({
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function (e) {

            if ($("#l_T_Mae_Tipo_Actividad_ds_rpt9").data("kendoMultiSelect").value().indexOf(0) >= 0) {
                this.value([0]);


            }

            if ($.trim($("#l_T_Mae_Tipo_Actividad_ds_rpt9").data("kendoMultiSelect").value()) != "" && $("#l_T_Mae_Tipo_Actividad_ds_rpt9").data("kendoMultiSelect").value() != null) {

                $.ajax({
                    datatype: 'json',
                    url: '/PlanVigilanciaRptAdmin/GetMesesPV',
                    type: 'POST',
                    contentType: "application/json",
                    data: JSON.stringify({
                        Id_Plan_Vigilancia: $.trim($("#l_T_Genm_Plan_Vigilancia_Id_rpt9").data("kendoComboBox").value()),
                        Id_Tipo_Actividad: $("#l_T_Mae_Tipo_Actividad_ds_rpt9").data("kendoMultiSelect").value().join()
                    }),
                    beforeSend: function () {
                        bloquoteObject();
                    },
                    success: function (data) {

                        if (!data.rpta) {
                            errorAddModelo("divErrorReporte9", "ulListaErrorReporte9", data.errores);
                        } else {

                            var l_T_Mae_Mes = data.data;
                            var cant = l_T_Mae_Mes.length;
                            //console.log(l_T_Mae_Mes.length);

                            var lObjetoMes = [];
                            var multiselectMes = $("#l_T_Genm_Mes_Id_rpt9").data("kendoMultiSelect");
                            multiselectMes.setDataSource(lObjetoMes);
                            multiselectMes.value([]);

                            var lObjetoGir = [];
                            var multiselectGir = $("#l_T_Genm_Giro_Id_rpt9").data("kendoMultiSelect");
                            multiselectGir.setDataSource(lObjetoGir);
                            multiselectGir.value([]);

                            var lObjetoHab = [];
                            var multiselectHab = $("#l_T_Genm_Habilitacion_Id_rpt9").data("kendoMultiSelect");
                            multiselectHab.setDataSource(lObjetoHab);
                            multiselectHab.value([]);

                            var lObjetoPJ = [];
                            var multiselectPJ = $("#l_T_Genm_Persona_Juridica_Id_rpt9").data("kendoMultiSelect");
                            multiselectPJ.setDataSource(lObjetoPJ);
                            multiselectPJ.value([]);

                            var lObjetoInsp = [];
                            var multiselectInsp = $("#Id_Inspector_rpt9").data("kendoMultiSelect");
                            multiselectInsp.setDataSource(lObjetoInsp);
                            multiselectInsp.value([]);


                            if (cant > 0) {
                                
                                lObjetoMes.push({
                                    value: 0,
                                    text: "TODOS"
                                });
                                $.each(l_T_Mae_Mes, function (index, value) {
                                    var Objeto = {
                                        value: value.ID_MES,
                                        text: value.DESCRIPCION
                                    }
                                    lObjetoMes.push(Objeto);
                                });

                                multiselect = $("#l_T_Genm_Mes_Id_rpt9").data("kendoMultiSelect");
                                multiselect.setDataSource(lObjetoMes);
                                multiselect.value([]);
                                //console.log(lObjetoMes);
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

                var lObjetoMes = [];
                var multiselectMes = $("#l_T_Genm_Mes_Id_rpt9").data("kendoMultiSelect");
                multiselectMes.setDataSource(lObjetoMes);
                multiselectMes.value([]);

                var lObjetoGir = [];
                var multiselectGir = $("#l_T_Genm_Giro_Id_rpt9").data("kendoMultiSelect");
                multiselectGir.setDataSource(lObjetoGir);
                multiselectGir.value([]);

                var lObjetoHab = [];
                var multiselectHab = $("#l_T_Genm_Habilitacion_Id_rpt9").data("kendoMultiSelect");
                multiselectHab.setDataSource(lObjetoHab);
                multiselectHab.value([]);

                var lObjetoPJ = [];
                var multiselectPJ = $("#l_T_Genm_Persona_Juridica_Id_rpt9").data("kendoMultiSelect");
                multiselectPJ.setDataSource(lObjetoPJ);
                multiselectPJ.value([]);

                var lObjetoInsp = [];
                var multiselectInsp = $("#Id_Inspector_rpt9").data("kendoMultiSelect");
                multiselectInsp.setDataSource(lObjetoInsp);
                multiselectInsp.value([]);
            }

        }
    });

    $("#l_T_Genm_Mes_Id_rpt9").kendoMultiSelect({
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function (e) {
            if ($("#l_T_Genm_Mes_Id_rpt9").data("kendoMultiSelect").value().indexOf(0) >= 0) {
                this.value([0]);


            }

            if ($.trim($("#l_T_Genm_Mes_Id_rpt9").data("kendoMultiSelect").value()) != "" && $("#l_T_Genm_Mes_Id_rpt9").data("kendoMultiSelect").value() != null) {

                $.ajax({
                    datatype: 'json',
                    url: '/PlanVigilanciaRptAdmin/GetGiroPVigi',
                    type: 'POST',
                    contentType: "application/json",
                    data: JSON.stringify({
                        Id_Coordinacion_Tecnica: $.trim($("#l_T_Genm_Coordinacion_Tecnica_9").data("kendoComboBox").value()),
                        Id_Plan_Vigilancia: $.trim($("#l_T_Genm_Plan_Vigilancia_Id_rpt9").data("kendoComboBox").value()),
                        Id_Tipo_Actividad: $("#l_T_Mae_Tipo_Actividad_ds_rpt9").data("kendoMultiSelect").value().join(),
                        Id_Mes: $("#l_T_Genm_Mes_Id_rpt9").data("kendoMultiSelect").value().join()
                    }),
                    beforeSend: function () {
                        bloquoteObject();
                    },
                    success: function (data) {

                        if (!data.rpta) {
                            errorAddModelo("divErrorReporte9", "ulListaErrorReporte9", data.errores);
                        } else {
                            var l_T_GENM_GIRO = data.l_T_GENM_GIRO;


                            var lObjetoGir = [];
                            var multiselectGir = $("#l_T_Genm_Giro_Id_rpt9").data("kendoMultiSelect");
                            multiselectGir.setDataSource(lObjetoGir);
                            multiselectGir.value([]);

                            var lObjetoHab = [];
                            var multiselectHab = $("#l_T_Genm_Habilitacion_Id_rpt9").data("kendoMultiSelect");
                            multiselectHab.setDataSource(lObjetoHab);
                            multiselectHab.value([]);

                            var lObjetoPJ = [];
                            var multiselectPJ = $("#l_T_Genm_Persona_Juridica_Id_rpt9").data("kendoMultiSelect");
                            multiselectPJ.setDataSource(lObjetoPJ);
                            multiselectPJ.value([]);

                            var lObjetoInsp = [];
                            var multiselectInsp = $("#Id_Inspector_rpt9").data("kendoMultiSelect");
                            multiselectInsp.setDataSource(lObjetoInsp);
                            multiselectInsp.value([]);


                            lObjetoGir.push({
                                value: 0,
                                text: "TODOS"
                            });

                            $.each(l_T_GENM_GIRO, function (index, value) {
                                var Objeto = {
                                    value: value.ID_GIRO,
                                    text: value.DESCRIPCION
                                }
                                lObjetoGir.push(Objeto);
                            });
                            var multiselect = $("#l_T_Genm_Giro_Id_rpt9").data("kendoMultiSelect");
                            multiselect.setDataSource(lObjetoGir);
                            multiselect.value([]);


                        }
                        desbloqObject();
                    }
                }).fail(function (jqxhr, textStatus, error) {
                    var err = textStatus + ', ' + error;
                    desbloqObject();
                });


            }
            else {

                var lObjetoGir = [];
                var multiselectGir = $("#l_T_Genm_Giro_Id_rpt9").data("kendoMultiSelect");
                multiselectGir.setDataSource(lObjetoGir);
                multiselectGir.value([]);

                var lObjetoHab = [];
                var multiselectHab = $("#l_T_Genm_Habilitacion_Id_rpt9").data("kendoMultiSelect");
                multiselectHab.setDataSource(lObjetoHab);
                multiselectHab.value([]);

                var lObjetoPJ = [];
                var multiselectPJ = $("#l_T_Genm_Persona_Juridica_Id_rpt9").data("kendoMultiSelect");
                multiselectPJ.setDataSource(lObjetoPJ);
                multiselectPJ.value([]);

                var lObjetoInsp = [];
                var multiselectInsp = $("#Id_Inspector_rpt9").data("kendoMultiSelect");
                multiselectInsp.setDataSource(lObjetoInsp);
                multiselectInsp.value([]);

            }

        }
    });

    $("#l_T_Genm_Giro_Id_rpt9").kendoMultiSelect({
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {

            if ($("#l_T_Genm_Giro_Id_rpt9").data("kendoMultiSelect").value().indexOf(0) >= 0) {
                this.value([0]);


            }

            if ($.trim($("#l_T_Genm_Giro_Id_rpt9").data("kendoMultiSelect").value()) != "" && $("#l_T_Genm_Giro_Id_rpt9").data("kendoMultiSelect").value() != null) {

                $.ajax({
                    datatype: 'json',
                    url: '/PlanVigilanciaRptAdmin/GetHabilAirOpePV',
                    type: 'POST',
                    contentType: "application/json",
                    data: JSON.stringify({
                        Id_Plan_Vigilancia: $.trim($("#l_T_Genm_Plan_Vigilancia_Id_rpt9").data("kendoComboBox").value()),
                        Id_Tipo_Actividad: $("#l_T_Mae_Tipo_Actividad_ds_rpt9").data("kendoMultiSelect").value().join(),
                        Id_Mes: $("#l_T_Genm_Mes_Id_rpt9").data("kendoMultiSelect").value().join(),
                        Id_Giro: $("#l_T_Genm_Giro_Id_rpt9").data("kendoMultiSelect").value().join()

                    }),
                    beforeSend: function () {
                        bloquoteObject();
                    },
                    success: function (data) {

                        if (!data.rpta) {
                            errorAddModelo("divErrorReporte9", "ulListaErrorReporte9", data.errores);
                        } else {
                            var l_T_GENM_HABILITACION = data.l_T_GENM_HABILITACION;
                            var cant = l_T_GENM_HABILITACION.length;

                            var lObjetoHab = [];
                            var multiselectHab = $("#l_T_Genm_Habilitacion_Id_rpt9").data("kendoMultiSelect");
                            multiselectHab.setDataSource(lObjetoHab);
                            multiselectHab.value([]);

                            var lObjetoPJ = [];
                            var multiselectPJ = $("#l_T_Genm_Persona_Juridica_Id_rpt9").data("kendoMultiSelect");
                            multiselectPJ.setDataSource(lObjetoPJ);
                            multiselectPJ.value([]);

                            var lObjetoInsp = [];
                            var multiselectInsp = $("#Id_Inspector_rpt9").data("kendoMultiSelect");
                            multiselectInsp.setDataSource(lObjetoInsp);
                            multiselectInsp.value([]);


                            lObjetoHab.push({
                                value: 0,
                                text: "TODOS"
                            });

                            $.each(l_T_GENM_HABILITACION, function (index, value) {
                                var Objeto = {
                                    value: value.ID_HABILITACION,
                                    text: value.DESCRIPCION
                                }
                                lObjetoHab.push(Objeto);
                            });
                            var multiselect = $("#l_T_Genm_Habilitacion_Id_rpt9").data("kendoMultiSelect");
                            multiselect.setDataSource(lObjetoHab);
                            multiselect.value([]);



                        }
                        desbloqObject();
                    }
                }).fail(function (jqxhr, textStatus, error) {
                    var err = textStatus + ', ' + error;
                    desbloqObject();
                });


            }
            else {

                var lObjetoHab = [];
                var multiselectHab = $("#l_T_Genm_Habilitacion_Id_rpt9").data("kendoMultiSelect");
                multiselectHab.setDataSource(lObjetoHab);
                multiselectHab.value([]);

                var lObjetoPJ = [];
                var multiselectPJ = $("#l_T_Genm_Persona_Juridica_Id_rpt9").data("kendoMultiSelect");
                multiselectPJ.setDataSource(lObjetoPJ);
                multiselectPJ.value([]);

                var lObjetoInsp = [];
                var multiselectInsp = $("#Id_Inspector_rpt9").data("kendoMultiSelect");
                multiselectInsp.setDataSource(lObjetoInsp);
                multiselectInsp.value([]);

            }


        }
    });

    $("#l_T_Genm_Habilitacion_Id_rpt9").kendoMultiSelect({
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function (e) {

            //console.log($("#l_T_Genm_Habilitacion_Id_rpt9").data("kendoMultiSelect").value().indexOf(0));
            if ($("#l_T_Genm_Habilitacion_Id_rpt9").data("kendoMultiSelect").value().indexOf(0) >= 0) {
                this.value([0]);
            }

            if ($.trim($("#l_T_Genm_Habilitacion_Id_rpt9").data("kendoMultiSelect").value()) != "" && $("#l_T_Genm_Habilitacion_Id_rpt9").data("kendoMultiSelect").value() != null) {

                $.ajax({
                    datatype: 'json',
                    url: '/PlanVigilanciaRptAdmin/GetJuridAirOpePV',
                    type: 'POST',
                    contentType: "application/json",
                    data: JSON.stringify({
                        Id_Plan_Vigilancia: $.trim($("#l_T_Genm_Plan_Vigilancia_Id_rpt9").data("kendoComboBox").value()),
                        Id_Tipo_Actividad: $("#l_T_Mae_Tipo_Actividad_ds_rpt9").data("kendoMultiSelect").value().join(),
                        Id_Mes: $("#l_T_Genm_Mes_Id_rpt9").data("kendoMultiSelect").value().join(),
                        Id_Giro: $("#l_T_Genm_Giro_Id_rpt9").data("kendoMultiSelect").value().join(),
                        Id_Habilitacion: $("#l_T_Genm_Habilitacion_Id_rpt9").data("kendoMultiSelect").value().join()
                    }),
                    beforeSend: function () {
                        bloquoteObject();
                    },
                    success: function (data) {

                        if (!data.rpta) {
                            errorAddModelo("divErrorReporte9", "ulListaErrorReporte9", data.errores);
                        } else {
                            var l_T_GENM_PERSONA_JURIDICA = data.l_T_GENM_PERSONA_JURIDICA;

                            var lObjetoPJ = [];
                            var multiselectPJ = $("#l_T_Genm_Persona_Juridica_Id_rpt9").data("kendoMultiSelect");
                            multiselectPJ.setDataSource(lObjetoPJ);
                            multiselectPJ.value([]);

                            var lObjetoInsp = [];
                            var multiselectInsp = $("#Id_Inspector_rpt9").data("kendoMultiSelect");
                            multiselectInsp.setDataSource(lObjetoInsp);
                            multiselectInsp.value([]);


                            lObjetoPJ.push({
                                value: 0,
                                text: "TODOS"
                            });

                            $.each(l_T_GENM_PERSONA_JURIDICA, function (index, value) {
                                var Objeto = {
                                    value: value.ID_PERSONA_JURIDICA,
                                    text: value.RAZON_SOCIAL
                                }
                                lObjetoPJ.push(Objeto);
                            });
                            var multiselect = $("#l_T_Genm_Persona_Juridica_Id_rpt9").data("kendoMultiSelect");
                            multiselect.setDataSource(lObjetoPJ);
                            multiselect.value([]);


                        }
                        desbloqObject();
                    }
                }).fail(function (jqxhr, textStatus, error) {
                    var err = textStatus + ', ' + error;
                    desbloqObject();
                });


            }
            else {

                var lObjetoPJ = [];
                var multiselectPJ = $("#l_T_Genm_Persona_Juridica_Id_rpt9").data("kendoMultiSelect");
                multiselectPJ.setDataSource(lObjetoPJ);
                multiselectPJ.value([]);

                var lObjetoInsp = [];
                var multiselectInsp = $("#Id_Inspector_rpt9").data("kendoMultiSelect");
                multiselectInsp.setDataSource(lObjetoInsp);
                multiselectInsp.value([]);

            }


        }
    });

    $("#l_T_Genm_Persona_Juridica_Id_rpt9").kendoMultiSelect({
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function (e) {
            if ($("#l_T_Genm_Persona_Juridica_Id_rpt9").data("kendoMultiSelect").value().indexOf(0) >= 0) {
                this.value([0]);


            }

            if ($.trim($("#l_T_Genm_Persona_Juridica_Id_rpt9").data("kendoMultiSelect").value()) != "" && $("#l_T_Genm_Persona_Juridica_Id_rpt9").data("kendoMultiSelect").value() != null) {

                $.ajax({
                    datatype: 'json',
                    url: '/PlanVigilanciaRptAdmin/GetInspectorAirOpePV',
                    type: 'POST',
                    contentType: "application/json",
                    data: JSON.stringify({
                        Id_Plan_Vigilancia: $.trim($("#l_T_Genm_Plan_Vigilancia_Id_rpt9").data("kendoComboBox").value()),
                        Id_Tipo_Actividad: $("#l_T_Mae_Tipo_Actividad_ds_rpt9").data("kendoMultiSelect").value().join(),
                        Id_Mes: $("#l_T_Genm_Mes_Id_rpt9").data("kendoMultiSelect").value().join(),
                        Id_Giro: $("#l_T_Genm_Giro_Id_rpt9").data("kendoMultiSelect").value().join(),
                        Id_Habilitacion: $("#l_T_Genm_Habilitacion_Id_rpt9").data("kendoMultiSelect").value().join(),
                        Id_Persona_Juridica: $("#l_T_Genm_Persona_Juridica_Id_rpt9").data("kendoMultiSelect").value().join()
                    }),
                    beforeSend: function () {
                        bloquoteObject();
                    },
                    success: function (data) {

                        if (!data.rpta) {
                            errorAddModelo("divErrorReporte9", "ulListaErrorReporte9", data.errores);
                        } else {

                            var l_T_Genm_Inspector = data.data;
                            var cant = l_T_Genm_Inspector.length;
                            //console.log(l_T_Genm_Inspector.length);

                            var lObjetoInsp = [];
                            var multiselectInsp = $("#Id_Inspector_rpt9").data("kendoMultiSelect");
                            multiselectInsp.setDataSource(lObjetoInsp);
                            multiselectInsp.value([]);

                            if (cant > 0) {

                                lObjetoInsp.push({
                                    value: 0,
                                    text: "TODOS"
                                });
                                $.each(l_T_Genm_Inspector, function (index, value) {
                                    var Objeto = {
                                        value: value.ID_INSPECTOR,
                                        text: value.XNOMBRECOMPLETO
                                    }
                                    lObjetoInsp.push(Objeto);
                                });

                                multiselect = $("#Id_Inspector_rpt9").data("kendoMultiSelect");
                                multiselect.setDataSource(lObjetoInsp);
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


                var lObjetoInsp = [];
                var multiselectInsp = $("#Id_Inspector_rpt9").data("kendoMultiSelect");
                multiselectInsp.setDataSource(lObjetoInsp);
                multiselectInsp.value([]);

            }

        }
    });

    $("#Id_Inspector_rpt9").kendoMultiSelect({
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function (e) {
            if ($("#Id_Inspector_rpt9").data("kendoMultiSelect").value().indexOf(0) >= 0) {
                this.value([0]);
            }

        }
    });


    /**/

    /*10*/

    $("#l_T_Genm_Coordinacion_Tecnica_10").css("width", "100%").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            } else {
                if ($.trim($("#l_T_Genm_Coordinacion_Tecnica_10").data("kendoComboBox").value()) != "" && $("#l_T_Genm_Coordinacion_Tecnica_10").data("kendoComboBox").value() != null) {

                    $.ajax({
                        datatype: 'json',
                        url: '/PlanVigilanciaRptAdmin/GetPlanVigilancia',
                        type: 'POST',
                        contentType: "application/json",
                        data: JSON.stringify({
                            Id_Coordinacion_Tecnica: $.trim($("#l_T_Genm_Coordinacion_Tecnica_10").data("kendoComboBox").value())
                        }),
                        beforeSend: function () {
                            bloquoteObject();
                        },
                        success: function (data) {

                            if (!data.rpta) {
                                errorAddModelo("divErrorReporte1", "ulListaErrorReporte1", data.errores);
                            } else {
                                var l_T_GENM_PLAN_VIGILANCIA_dS = data.l_T_GENM_PLAN_VIGILANCIA_dS;

                                var lObjetoPV = [];
                                var multiselectPV = $("#l_T_Genm_Plan_Vigilancia_Id_rpt10").data("kendoComboBox");
                                multiselectPV.setDataSource(lObjetoPV);
                                multiselectPV.value([]);

                                var lObjetoMes = [];
                                var multiselectMes = $("#l_T_Genm_Mes_Id_rpt10").data("kendoMultiSelect");
                                multiselectMes.setDataSource(lObjetoMes);
                                multiselectMes.value([]);

                                var lObjetoGir = [];
                                var multiselectGir = $("#l_T_Genm_Giro_Id_rpt10").data("kendoMultiSelect");
                                multiselectGir.setDataSource(lObjetoGir);
                                multiselectGir.value([]);

                                var lObjetoHab = [];
                                var multiselectHab = $("#l_T_Genm_Habilitacion_Id_rpt10").data("kendoMultiSelect");
                                multiselectHab.setDataSource(lObjetoHab);
                                multiselectHab.value([]);

                                var lObjetoTipInsp = [];
                                var multiselectTipInsp = $("#l_T_Genm_Tipo_Inspeccion_rpt10").data("kendoMultiSelect");
                                multiselectTipInsp.setDataSource(lObjetoTipInsp);
                                multiselectTipInsp.value([]);

                                var lObjetoEstado = [];
                                var multiselectEstado = $("#l_T_Estado_Id_rpt10").data("kendoComboBox");
                                multiselectEstado.setDataSource(lObjetoEstado);
                                multiselectEstado.value([]);

                                var lObjetoInsp = [];
                                var multiselectInsp = $("#Id_Inspector_rpt10").data("kendoMultiSelect");
                                multiselectInsp.setDataSource(lObjetoInsp);
                                multiselectInsp.value([]);


                                var lObjeto = [];
                                lObjeto.push({
                                    value: "",
                                    text: "[SELECCIONE]"
                                });
                                $.each(l_T_GENM_PLAN_VIGILANCIA_dS, function (index, value) {
                                    var Objeto = {
                                        value: value.XID_PLAN_VIGILANCIA_DS,
                                        text: value.DESCRIPCION_ANO
                                    }
                                    lObjeto.push(Objeto);
                                });
                                var multiselect = $("#l_T_Genm_Plan_Vigilancia_Id_rpt10").data("kendoComboBox");
                                multiselect.setDataSource(lObjeto);
                            }
                            desbloqObject();
                        }
                    }).fail(function (jqxhr, textStatus, error) {
                        var err = textStatus + ', ' + error;
                        desbloqObject();
                    });

                } else {
                    var lObjetoPV = [];
                    var multiselectPV = $("#l_T_Genm_Plan_Vigilancia_Id_rpt10").data("kendoComboBox");
                    multiselectPV.setDataSource(lObjetoPV);
                    multiselectPV.value([]);

                    var lObjetoMes = [];
                    var multiselectMes = $("#l_T_Genm_Mes_Id_rpt10").data("kendoMultiSelect");
                    multiselectMes.setDataSource(lObjetoMes);
                    multiselectMes.value([]);

                    var lObjetoGir = [];
                    var multiselectGir = $("#l_T_Genm_Giro_Id_rpt10").data("kendoMultiSelect");
                    multiselectGir.setDataSource(lObjetoGir);
                    multiselectGir.value([]);

                    var lObjetoHab = [];
                    var multiselectHab = $("#l_T_Genm_Habilitacion_Id_rpt10").data("kendoMultiSelect");
                    multiselectHab.setDataSource(lObjetoHab);
                    multiselectHab.value([]);

                    var lObjetoTipInsp = [];
                    var multiselectTipInsp = $("#l_T_Genm_Tipo_Inspeccion_rpt10").data("kendoMultiSelect");
                    multiselectTipInsp.setDataSource(lObjetoTipInsp);
                    multiselectTipInsp.value([]);

                    var lObjetoEstado = [];
                    var multiselectEstado = $("#l_T_Estado_Id_rpt10").data("kendoComboBox");
                    multiselectEstado.setDataSource(lObjetoEstado);
                    multiselectEstado.value([]);

                    var lObjetoInsp = [];
                    var multiselectInsp = $("#Id_Inspector_rpt10").data("kendoMultiSelect");
                    multiselectInsp.setDataSource(lObjetoInsp);
                    multiselectInsp.value([]);

                }


            }
        }
    });

    $("#l_T_Genm_Plan_Vigilancia_Id_rpt10").css("width", "100%").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            } else {

                if ($.trim($("#l_T_Genm_Plan_Vigilancia_Id_rpt10").data("kendoComboBox").value()) != "" && $("#l_T_Genm_Plan_Vigilancia_Id_rpt10").data("kendoComboBox").value() != null) {

                    $.ajax({
                        datatype: 'json',
                        url: '/PlanVigilanciaRptAdmin/GetMesPV',
                        type: 'POST',
                        contentType: "application/json",
                        data: JSON.stringify({
                            Id_Coordinacion_Tecnica: $.trim($("#l_T_Genm_Coordinacion_Tecnica_10").data("kendoComboBox").value()),
                            Id_Plan_Vigilancia: $.trim($("#l_T_Genm_Plan_Vigilancia_Id_rpt10").data("kendoComboBox").value())
                        }),
                        beforeSend: function () {
                            bloquoteObject();
                        },
                        success: function (data) {

                            if (!data.rpta) {
                                errorAddModelo("divErrorReporte10", "ulListaErrorReporte10", data.errores);
                            } else {
                                var l_T_Mae_Mes = data.data;
                                var cant = l_T_Mae_Mes.length;
                                //console.log(l_T_Mae_Mes.length);


                                var lObjetoMes = [];
                                var multiselectMes = $("#l_T_Genm_Mes_Id_rpt10").data("kendoMultiSelect");
                                multiselectMes.setDataSource(lObjetoMes);
                                multiselectMes.value([]);

                                var lObjetoGir = [];
                                var multiselectGir = $("#l_T_Genm_Giro_Id_rpt10").data("kendoMultiSelect");
                                multiselectGir.setDataSource(lObjetoGir);
                                multiselectGir.value([]);

                                var lObjetoHab = [];
                                var multiselectHab = $("#l_T_Genm_Habilitacion_Id_rpt10").data("kendoMultiSelect");
                                multiselectHab.setDataSource(lObjetoHab);
                                multiselectHab.value([]);

                                var lObjetoTipInsp = [];
                                var multiselectTipInsp = $("#l_T_Genm_Tipo_Inspeccion_rpt10").data("kendoMultiSelect");
                                multiselectTipInsp.setDataSource(lObjetoTipInsp);
                                multiselectTipInsp.value([]);

                                var lObjetoEstado = [];
                                var multiselectEstado = $("#l_T_Estado_Id_rpt10").data("kendoComboBox");
                                multiselectEstado.setDataSource(lObjetoEstado);
                                multiselectEstado.value([]);

                                var lObjetoInsp = [];
                                var multiselectInsp = $("#Id_Inspector_rpt10").data("kendoMultiSelect");
                                multiselectInsp.setDataSource(lObjetoInsp);
                                multiselectInsp.value([]);

                                if (cant > 0) {

                                    lObjetoMes.push({
                                        value: 0,
                                        text: "TODOS"
                                    });
                                    $.each(l_T_Mae_Mes, function (index, value) {
                                        var Objeto = {
                                            value: value.ID_MES,
                                            text: value.DESCRIPCION
                                        }
                                        lObjetoMes.push(Objeto);
                                    });

                                    multiselect = $("#l_T_Genm_Mes_Id_rpt10").data("kendoMultiSelect");
                                    multiselect.setDataSource(lObjetoMes);
                                    multiselect.value([]);
                                    //console.log(lObjetoMes);
                                }
                            }
                            desbloqObject();
                        }
                    }).fail(function (jqxhr, textStatus, error) {
                        var err = textStatus + ', ' + error;
                        desbloqObject();
                    });


                } else {
                    var lObjetoMes = [];
                    var multiselectMes = $("#l_T_Genm_Mes_Id_rpt10").data("kendoMultiSelect");
                    multiselectMes.setDataSource(lObjetoMes);
                    multiselectMes.value([]);

                    var lObjetoGir = [];
                    var multiselectGir = $("#l_T_Genm_Giro_Id_rpt10").data("kendoMultiSelect");
                    multiselectGir.setDataSource(lObjetoGir);
                    multiselectGir.value([]);

                    var lObjetoHab = [];
                    var multiselectHab = $("#l_T_Genm_Habilitacion_Id_rpt10").data("kendoMultiSelect");
                    multiselectHab.setDataSource(lObjetoHab);
                    multiselectHab.value([]);

                    var lObjetoTipInsp = [];
                    var multiselectTipInsp = $("#l_T_Genm_Tipo_Inspeccion_rpt10").data("kendoMultiSelect");
                    multiselectTipInsp.setDataSource(lObjetoTipInsp);
                    multiselectTipInsp.value([]);

                    var lObjetoEstado = [];
                    var multiselectEstado = $("#l_T_Estado_Id_rpt10").data("kendoComboBox");
                    multiselectEstado.setDataSource(lObjetoEstado);
                    multiselectEstado.value([]);

                    var lObjetoInsp = [];
                    var multiselectInsp = $("#Id_Inspector_rpt10").data("kendoMultiSelect");
                    multiselectInsp.setDataSource(lObjetoInsp);
                    multiselectInsp.value([]);
                }

            }
        }
    });

    $("#l_T_Genm_Mes_Id_rpt10").kendoMultiSelect({
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function (e) {
            if ($("#l_T_Genm_Mes_Id_rpt10").data("kendoMultiSelect").value().indexOf(0) >= 0) {
                this.value([0]);

            }

            if ($.trim($("#l_T_Genm_Mes_Id_rpt10").data("kendoMultiSelect").value()) != "" && $("#l_T_Genm_Mes_Id_rpt10").data("kendoMultiSelect").value() != null) {

                $.ajax({
                    datatype: 'json',
                    url: '/PlanVigilanciaRptAdmin/GetGiroPVPlanifi',
                    type: 'POST',
                    contentType: "application/json",
                    data: JSON.stringify({
                        Id_Coordinacion_Tecnica: $.trim($("#l_T_Genm_Coordinacion_Tecnica_10").data("kendoComboBox").value()),
                        Id_Plan_Vigilancia: $.trim($("#l_T_Genm_Plan_Vigilancia_Id_rpt10").data("kendoComboBox").value()),
                        Id_Mes: $("#l_T_Genm_Mes_Id_rpt10").data("kendoMultiSelect").value().join()
                    }),
                    beforeSend: function () {
                        bloquoteObject();
                    },
                    success: function (data) {

                        if (!data.rpta) {
                            errorAddModelo("divErrorReporte10", "ulListaErrorReporte10", data.errores);
                        } else {
                            var l_T_GENM_GIRO = data.l_T_GENM_GIRO;
                            var cant = l_T_GENM_GIRO.length;
                            //console.log(l_T_GENM_GIRO.length);

                            var lObjetoGir = [];
                            var multiselectGir = $("#l_T_Genm_Giro_Id_rpt10").data("kendoMultiSelect");
                            multiselectGir.setDataSource(lObjetoGir);
                            multiselectGir.value([]);

                            var lObjetoHab = [];
                            var multiselectHab = $("#l_T_Genm_Habilitacion_Id_rpt10").data("kendoMultiSelect");
                            multiselectHab.setDataSource(lObjetoHab);
                            multiselectHab.value([]);

                            var lObjetoTipInsp = [];
                            var multiselectTipInsp = $("#l_T_Genm_Tipo_Inspeccion_rpt10").data("kendoMultiSelect");
                            multiselectTipInsp.setDataSource(lObjetoTipInsp);
                            multiselectTipInsp.value([]);

                            var lObjetoEstado = [];
                            var multiselectEstado = $("#l_T_Estado_Id_rpt10").data("kendoComboBox");
                            multiselectEstado.setDataSource(lObjetoEstado);
                            multiselectEstado.value([]);

                            var lObjetoInsp = [];
                            var multiselectInsp = $("#Id_Inspector_rpt10").data("kendoMultiSelect");
                            multiselectInsp.setDataSource(lObjetoInsp);
                            multiselectInsp.value([]);

                            if (cant > 0) {

                                lObjetoGir.push({
                                    value: 0,
                                    text: "TODOS"
                                });
                                $.each(l_T_GENM_GIRO, function (index, value) {
                                    var Objeto = {
                                        value: value.ID_GIRO,
                                        text: value.DESCRIPCION
                                    }
                                    lObjetoGir.push(Objeto);
                                });

                                multiselect = $("#l_T_Genm_Giro_Id_rpt10").data("kendoMultiSelect");
                                multiselect.setDataSource(lObjetoGir);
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

                var lObjetoGir = [];
                var multiselectGir = $("#l_T_Genm_Giro_Id_rpt10").data("kendoMultiSelect");
                multiselectGir.setDataSource(lObjetoGir);
                multiselectGir.value([]);

                var lObjetoHab = [];
                var multiselectHab = $("#l_T_Genm_Habilitacion_Id_rpt10").data("kendoMultiSelect");
                multiselectHab.setDataSource(lObjetoHab);
                multiselectHab.value([]);

                var lObjetoTipInsp = [];
                var multiselectTipInsp = $("#l_T_Genm_Tipo_Inspeccion_rpt10").data("kendoMultiSelect");
                multiselectTipInsp.setDataSource(lObjetoTipInsp);
                multiselectTipInsp.value([]);

                var lObjetoEstado = [];
                var multiselectEstado = $("#l_T_Estado_Id_rpt10").data("kendoComboBox");
                multiselectEstado.setDataSource(lObjetoEstado);
                multiselectEstado.value([]);

                var lObjetoInsp = [];
                var multiselectInsp = $("#Id_Inspector_rpt10").data("kendoMultiSelect");
                multiselectInsp.setDataSource(lObjetoInsp);
                multiselectInsp.value([]);

            }

        }
    });

    $("#l_T_Genm_Giro_Id_rpt10").kendoMultiSelect({
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            //console.log('1');
            if ($("#l_T_Genm_Giro_Id_rpt10").data("kendoMultiSelect").value().indexOf(0) >= 0) {
                this.value([0]);

            }

            if ($.trim($("#l_T_Genm_Giro_Id_rpt10").data("kendoMultiSelect").value()) != "" && $("#l_T_Genm_Giro_Id_rpt10").data("kendoMultiSelect").value() != null) {

                $.ajax({
                    datatype: 'json',
                    url: '/PlanVigilanciaRptAdmin/GetHabiliPVPlanifi',
                    type: 'POST',
                    contentType: "application/json",
                    data: JSON.stringify({
                        Id_Giro: $("#l_T_Genm_Giro_Id_rpt10").data("kendoMultiSelect").value().join(),
                        Id_Plan_Vigilancia: $.trim($("#l_T_Genm_Plan_Vigilancia_Id_rpt10").data("kendoComboBox").value()),
                        Id_Mes: $("#l_T_Genm_Mes_Id_rpt10").data("kendoMultiSelect").value().join()
                    }),
                    beforeSend: function () {
                        bloquoteObject();
                    },
                    success: function (data) {

                        if (!data.rpta) {
                            errorAddModelo("divErrorReporte10", "ulListaErrorReporte10", data.errores);
                        } else {
                            var l_T_GENM_HABILITACION = data.l_T_GENM_HABILITACION;
                            var cant = l_T_GENM_HABILITACION.length;

                            var lObjetoHab = [];
                            var multiselectHab = $("#l_T_Genm_Habilitacion_Id_rpt10").data("kendoMultiSelect");
                            multiselectHab.setDataSource(lObjetoHab);
                            multiselectHab.value([]);

                            var lObjetoTipInsp = [];
                            var multiselectTipInsp = $("#l_T_Genm_Tipo_Inspeccion_rpt10").data("kendoMultiSelect");
                            multiselectTipInsp.setDataSource(lObjetoTipInsp);
                            multiselectTipInsp.value([]);

                            var lObjetoEstado = [];
                            var multiselectEstado = $("#l_T_Estado_Id_rpt10").data("kendoComboBox");
                            multiselectEstado.setDataSource(lObjetoEstado);
                            multiselectEstado.value([]);

                            var lObjetoInsp = [];
                            var multiselectInsp = $("#Id_Inspector_rpt10").data("kendoMultiSelect");
                            multiselectInsp.setDataSource(lObjetoInsp);
                            multiselectInsp.value([]);

                            if (cant > 0) {
                                lObjetoHab.push({
                                    value: 0,
                                    text: "TODOS"
                                });

                                $.each(l_T_GENM_HABILITACION, function (index, value) {
                                    var Objeto = {
                                        value: value.ID_HABILITACION,
                                        text: value.DESCRIPCION
                                    }
                                    lObjetoHab.push(Objeto);
                                });
                                var multiselect = $("#l_T_Genm_Habilitacion_Id_rpt10").data("kendoMultiSelect");
                                multiselect.setDataSource(lObjetoHab);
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
                var lObjetoHab = [];
                var multiselectHab = $("#l_T_Genm_Habilitacion_Id_rpt10").data("kendoMultiSelect");
                multiselectHab.setDataSource(lObjetoHab);
                multiselectHab.value([]);

                var lObjetoTipInsp = [];
                var multiselectTipInsp = $("#l_T_Genm_Tipo_Inspeccion_rpt10").data("kendoMultiSelect");
                multiselectTipInsp.setDataSource(lObjetoTipInsp);
                multiselectTipInsp.value([]);

                var lObjetoEstado = [];
                var multiselectEstado = $("#l_T_Estado_Id_rpt10").data("kendoComboBox");
                multiselectEstado.setDataSource(lObjetoEstado);
                multiselectEstado.value([]);

                var lObjetoInsp = [];
                var multiselectInsp = $("#Id_Inspector_rpt10").data("kendoMultiSelect");
                multiselectInsp.setDataSource(lObjetoInsp);
                multiselectInsp.value([]);
            }


        }
    });

    $("#l_T_Genm_Habilitacion_Id_rpt10").kendoMultiSelect({
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function (e) {

            //console.log($("#l_T_Genm_Habilitacion_Id_rpt10").data("kendoMultiSelect").value().indexOf(0));
            if ($("#l_T_Genm_Habilitacion_Id_rpt10").data("kendoMultiSelect").value().indexOf(0) >= 0) {
                this.value([0]);
            }

            if ($.trim($("#l_T_Genm_Habilitacion_Id_rpt10").data("kendoMultiSelect").value()) != "" && $("#l_T_Genm_Habilitacion_Id_rpt10").data("kendoMultiSelect").value() != null) {

                $.ajax({
                    datatype: 'json',
                    url: '/PlanVigilanciaRptAdmin/GetTipoInspectionPVPlanif',
                    type: 'POST',
                    contentType: "application/json",
                    data: JSON.stringify({
                        Id_Plan_Vigilancia: $.trim($("#l_T_Genm_Plan_Vigilancia_Id_rpt10").data("kendoComboBox").value()),
                        Id_Mes: $("#l_T_Genm_Mes_Id_rpt10").data("kendoMultiSelect").value().join(),
                        Id_Giro: $("#l_T_Genm_Giro_Id_rpt10").data("kendoMultiSelect").value().join(),
                        Id_Habilitacion: $("#l_T_Genm_Habilitacion_Id_rpt10").data("kendoMultiSelect").value().join()
                    }),
                    beforeSend: function () {
                        bloquoteObject();
                    },
                    success: function (data) {

                        if (!data.rpta) {
                            errorAddModelo("divErrorReporte10", "ulListaErrorReporte10", data.errores);
                        } else {
                            var l_T_MAE_TIPO_INSPECCION_PV = data.l_T_MAE_TIPO_INSPECCION_PV;

                            var lObjetoTipInsp = [];
                            var multiselectTipInsp = $("#l_T_Genm_Tipo_Inspeccion_rpt10").data("kendoMultiSelect");
                            multiselectTipInsp.setDataSource(lObjetoTipInsp);
                            multiselectTipInsp.value([]);

                            var lObjetoEstado = [];
                            var multiselectEstado = $("#l_T_Estado_Id_rpt10").data("kendoComboBox");
                            multiselectEstado.setDataSource(lObjetoEstado);
                            multiselectEstado.value([]);

                            var lObjetoInsp = [];
                            var multiselectInsp = $("#Id_Inspector_rpt10").data("kendoMultiSelect");
                            multiselectInsp.setDataSource(lObjetoInsp);
                            multiselectInsp.value([]);
                                                       
                            lObjetoTipInsp.push({
                                value: 0,
                                text: "TODOS"
                            });
                            $.each(l_T_MAE_TIPO_INSPECCION_PV, function (index, value) {
                                var Objeto = {
                                    value: value.ID_TIPO_INSPECCION,
                                    text: value.DESCRIPCION
                                }
                                lObjetoTipInsp.push(Objeto);
                            });
                            var multiselect = $("#l_T_Genm_Tipo_Inspeccion_rpt10").data("kendoMultiSelect");
                            multiselect.setDataSource(lObjetoTipInsp);

                        }
                        desbloqObject();
                    }
                }).fail(function (jqxhr, textStatus, error) {
                    var err = textStatus + ', ' + error;
                    desbloqObject();
                });


            } else {

                var lObjetoTipInsp = [];
                var multiselectTipInsp = $("#l_T_Genm_Tipo_Inspeccion_rpt10").data("kendoMultiSelect");
                multiselectTipInsp.setDataSource(lObjetoTipInsp);
                multiselectTipInsp.value([]);

                var lObjetoEstado = [];
                var multiselectEstado = $("#l_T_Estado_Id_rpt10").data("kendoComboBox");
                multiselectEstado.setDataSource(lObjetoEstado);
                multiselectEstado.value([]);

                var lObjetoInsp = [];
                var multiselectInsp = $("#Id_Inspector_rpt10").data("kendoMultiSelect");
                multiselectInsp.setDataSource(lObjetoInsp);
                multiselectInsp.value([]);

            }


        }
    });

    $("#l_T_Genm_Tipo_Inspeccion_rpt10").kendoMultiSelect({
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function (e) {
                        
            if ($("#l_T_Genm_Tipo_Inspeccion_rpt10").data("kendoMultiSelect").value().indexOf(0) >= 0) {
                this.value([0]);
            }

            if ($.trim($("#l_T_Genm_Tipo_Inspeccion_rpt10").data("kendoMultiSelect").value()) != "" && $("#l_T_Genm_Tipo_Inspeccion_rpt10").data("kendoMultiSelect").value() != null) {

                $.ajax({
                    datatype: 'json',
                    url: '/PlanVigilanciaRptAdmin/GetEstadoTipInspPVPlanifi',
                    type: 'POST',
                    contentType: "application/json",
                    data: JSON.stringify({
                        Id_Plan_Vigilancia: $.trim($("#l_T_Genm_Plan_Vigilancia_Id_rpt10").data("kendoComboBox").value()),
                        Id_Mes: $("#l_T_Genm_Mes_Id_rpt10").data("kendoMultiSelect").value().join(),
                        Id_Giro: $("#l_T_Genm_Giro_Id_rpt10").data("kendoMultiSelect").value().join(),
                        Id_Habilitacion: $("#l_T_Genm_Habilitacion_Id_rpt10").data("kendoMultiSelect").value().join(),
                        Id_Tipo_Inspeccion: $("#l_T_Genm_Tipo_Inspeccion_rpt10").data("kendoMultiSelect").value().join()
                    }),
                    beforeSend: function () {
                        bloquoteObject();
                    },
                    success: function (data) {

                        if (!data.rpta) {
                            errorAddModelo("divErrorReporte10", "ulListaErrorReporte10", data.errores);
                        } else {
                            var l_T_MAE_ESTADP_PV = data.data;


                            var lObjetoEstado = [];
                            var multiselectEstado = $("#l_T_Estado_Id_rpt10").data("kendoComboBox");
                            multiselectEstado.setDataSource(lObjetoEstado);
                            multiselectEstado.value([]);

                            var lObjetoInsp = [];
                            var multiselectInsp = $("#Id_Inspector_rpt10").data("kendoMultiSelect");
                            multiselectInsp.setDataSource(lObjetoInsp);
                            multiselectInsp.value([]);

                            lObjetoEstado.push({
                                value: "",
                                text: "[SELECCIONE]"
                            });
                            $.each(l_T_MAE_ESTADP_PV, function (index, value) {
                                var Objeto = {
                                    value: value.XESTADO_PLAN_VIGI_ANUALDS,
                                    text: value.DESCRIPCION
                                }
                                lObjetoEstado.push(Objeto);
                            });
                            var multiselect = $("#l_T_Estado_Id_rpt10").data("kendoComboBox");
                            multiselect.setDataSource(lObjetoEstado);

                        }
                        desbloqObject();
                    }
                }).fail(function (jqxhr, textStatus, error) {
                    var err = textStatus + ', ' + error;
                    desbloqObject();
                });


            } else {

                var lObjetoEstado = [];
                var multiselectEstado = $("#l_T_Estado_Id_rpt10").data("kendoComboBox");
                multiselectEstado.setDataSource(lObjetoEstado);
                multiselectEstado.value([]);

                var lObjetoInsp = [];
                var multiselectInsp = $("#Id_Inspector_rpt10").data("kendoMultiSelect");
                multiselectInsp.setDataSource(lObjetoInsp);
                multiselectInsp.value([]);

            }


        }
    });

    $("#l_T_Estado_Id_rpt10").css("width", "100%").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            } else {
                if ($.trim($("#l_T_Estado_Id_rpt10").data("kendoComboBox").value()) != "" && $("#l_T_Estado_Id_rpt10").data("kendoComboBox").value() != null) {
                    $.ajax({
                        datatype: 'json',
                        url: '/PlanVigilanciaRptAdmin/GetInspectorAirOpeTipInspPV',
                        type: 'POST',
                        contentType: "application/json",
                        data: JSON.stringify({
                            Id_Plan_Vigilancia: $.trim($("#l_T_Genm_Plan_Vigilancia_Id_rpt10").data("kendoComboBox").value()),
                            Id_Mes: $("#l_T_Genm_Mes_Id_rpt10").data("kendoMultiSelect").value().join(),
                            Id_Giro: $("#l_T_Genm_Giro_Id_rpt10").data("kendoMultiSelect").value().join(),
                            Id_Habilitacion: $("#l_T_Genm_Habilitacion_Id_rpt10").data("kendoMultiSelect").value().join(),
                            Id_Estado_Plan_Vigilancia_DS: $.trim($("#l_T_Estado_Id_rpt10").data("kendoComboBox").value()),
                            Id_Tipo_Inspeccion: $("#l_T_Genm_Tipo_Inspeccion_rpt10").data("kendoMultiSelect").value().join()
                        }),
                        beforeSend: function () {
                            bloquoteObject();
                        },
                        success: function (data) {

                            if (!data.rpta) {
                                errorAddModelo("divErrorReporte10", "ulListaErrorReporte10", data.errores);
                            } else {
                                var l_T_Genm_Inspector = data.data;
                                var cant = l_T_Genm_Inspector.length;


                                var lObjetoInsp = [];
                                var multiselectInsp = $("#Id_Inspector_rpt10").data("kendoMultiSelect");
                                multiselectInsp.setDataSource(lObjetoInsp);
                                multiselectInsp.value([]);

                                if (cant > 0) {
                                    lObjetoInsp.push({
                                        value: 0,
                                        text: "TODOS"
                                    });

                                    $.each(l_T_Genm_Inspector, function (index, value) {
                                        var Objeto = {
                                            value: value.ID_INSPECTOR,
                                            text: value.XNOMBRECOMPLETO
                                        }
                                        lObjetoInsp.push(Objeto);
                                    });
                                    var multiselect = $("#Id_Inspector_rpt10").data("kendoMultiSelect");
                                    multiselect.setDataSource(lObjetoInsp);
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
                    var lObjetoInsp = [];
                    var multiselectInsp = $("#Id_Inspector_rpt10").data("kendoMultiSelect");
                    multiselectInsp.setDataSource(lObjetoInsp);
                    multiselectInsp.value([]);
                }

            }
        }
    });



    $("#Id_Inspector_rpt10").kendoMultiSelect({
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function (e) {
            if ($("#Id_Inspector_rpt10").data("kendoMultiSelect").value().indexOf(0) >= 0) {
                this.value([0]);
            }


        }
    });

    /*10*/
    
    /*11*/

    $("#l_T_Mae_Ano_Idx_11").css("width", "100%").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            } else {
                if ($.trim($("#l_T_Mae_Ano_Idx_11").data("kendoComboBox").value()) != "" && $("#l_T_Mae_Ano_Idx_11").data("kendoComboBox").value() != null) {

                    $.ajax({
                        datatype: 'json',
                        url: '/RptCoordinacionTecnicaBI/GetCTPV',
                        type: 'POST',
                        contentType: "application/json",
                        data: JSON.stringify({
                            Id_Ano: $.trim($("#l_T_Mae_Ano_Idx_11").data("kendoComboBox").value())
                        }),
                        beforeSend: function () {
                            bloquoteObject();
                        },
                        success: function (data) {

                            if (!data.rpta) {
                                errorAddModelo("divErrorReporte11", "ulListaErrorReporte11", data.errores);
                            } else {
                                var l_T_GENM_CT = data.data;
                                var cant = l_T_GENM_CT.length;

                                var lObjetoCT = [];
                                var multiselectCT = $("#l_T_Genm_Coordinacion_Tecnica_rpt11").data("kendoMultiSelect");
                                multiselectCT.setDataSource(lObjetoCT);
                                multiselectCT.value([]);

                                var lObjetoTipoActividad = [];
                                var multiselectActividad = $("#l_T_Mae_Tipo_Actividad_ds_rpt11").data("kendoMultiSelect");
                                multiselectActividad.setDataSource(lObjetoTipoActividad);
                                multiselectActividad.value([]);


                                if (cant > 0) {

                                    lObjetoCT.push({
                                        value: 0,
                                        text: "TODOS"
                                    });
                                    $.each(l_T_GENM_CT, function (index, value) {
                                        var Objeto = {
                                            value: value.ID_COORDINACION_TECNICA,
                                            text: value.DESCRIPCION
                                        }
                                        lObjetoCT.push(Objeto);
                                    });

                                    multiselect = $("#l_T_Genm_Coordinacion_Tecnica_rpt11").data("kendoMultiSelect");
                                    multiselect.setDataSource(lObjetoCT);
                                    multiselect.value([]);
                                    //console.log(lObjetoCT);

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

                    var lObjetoCT = [];
                    var multiselectCT = $("#l_T_Genm_Coordinacion_Tecnica_rpt11").data("kendoMultiSelect");
                    multiselectCT.setDataSource(lObjetoCT);
                    multiselectCT.value([]);

                    var lObjetoTipoActividad = [];
                    var multiselectActividad = $("#l_T_Mae_Tipo_Actividad_ds_rpt11").data("kendoMultiSelect");
                    multiselectActividad.setDataSource(lObjetoTipoActividad);
                    multiselectActividad.value([]);

                }


            }
        }
    });

    $("#l_T_Genm_Coordinacion_Tecnica_rpt11").kendoMultiSelect({
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function (e) {
            if ($("#l_T_Genm_Coordinacion_Tecnica_rpt11").data("kendoMultiSelect").value().indexOf(0) >= 0) {
                this.value([0]);
            }

            if ($.trim($("#l_T_Genm_Coordinacion_Tecnica_rpt11").data("kendoMultiSelect").value()) != "" && $("#l_T_Genm_Coordinacion_Tecnica_rpt11").data("kendoMultiSelect").value() != null) {

                $.ajax({
                    datatype: 'json',
                    url: '/RptCoordinacionTecnicaBI/GetTipoActividadPVMeta',
                    type: 'POST',
                    contentType: "application/json",
                    data: JSON.stringify({
                        Id_Coordinacion_Tecnica: $.trim($("#l_T_Genm_Coordinacion_Tecnica_rpt11").data("kendoMultiSelect").value().join()),
                        Id_Ano: $.trim($("#l_T_Mae_Ano_Idx_11").data("kendoComboBox").value())
                    }),
                    beforeSend: function () {
                        bloquoteObject();
                    },
                    success: function (data) {

                        if (!data.rpta) {
                            errorAddModelo("divErrorReporte11", "ulListaErrorReporte11", data.errores);
                        } else {

                            var l_T_MAE_TIPO_ACTIVIDAD = data.data;
                            var cant = l_T_MAE_TIPO_ACTIVIDAD.length;
                            console.log(l_T_MAE_TIPO_ACTIVIDAD.length);

                            var lObjetoTipoActividad = [];
                            var multiselectActividad = $("#l_T_Mae_Tipo_Actividad_ds_rpt11").data("kendoMultiSelect");
                            multiselectActividad.setDataSource(lObjetoTipoActividad);
                            multiselectActividad.value([]);


                            if (cant > 0) {
                                var lObjeto = [];

                                $.each(l_T_MAE_TIPO_ACTIVIDAD, function (index, value) {
                                    var Objeto = {
                                        value: value.XTIPO_ACTIVIDAD_DS,
                                        text: value.DESCRIPCION
                                    }
                                    lObjeto.push(Objeto);
                                });

                                multiselect = $("#l_T_Mae_Tipo_Actividad_ds_rpt11").data("kendoMultiSelect");
                                multiselect.setDataSource(lObjeto);
                                multiselect.value([]);
                                console.log(lObjeto);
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

                var lObjetoTipoActividad = [];
                var multiselectActividad = $("#l_T_Mae_Tipo_Actividad_ds_rpt11").data("kendoMultiSelect");
                multiselectActividad.setDataSource(lObjetoTipoActividad);
                multiselectActividad.value([]);

            }

        }
    });

    $("#l_T_Mae_Tipo_Actividad_ds_rpt11").kendoMultiSelect({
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

    $("#l_T_Genm_Mes_Id_Inicio_11").css("width", "100%").kendoComboBox({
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

    $("#l_T_Genm_Mes_Id_Fin_11").css("width", "100%").kendoComboBox({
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

    var anio = $("#l_T_Mae_Ano_Idx_11").data("kendoComboBox");
    anio.trigger("change");

    /**/

    /*12*/
    //$("#l_T_Genm_Coordinacion_Tecnica_12").css("width", "100%").kendoComboBox({
    //    placeholder: "[SELECCIONE]",
    //    dataTextField: "text",
    //    dataValueField: "value",
    //    filter: "contains",
    //    change: function () {
    //        var cmb = this;
    //        if (cmb.selectedIndex < 0) {
    //            cmb.value('');
    //        } else {
    //            if ($.trim($("#l_T_Genm_Coordinacion_Tecnica_12").data("kendoComboBox").value()) != "" && $("#l_T_Genm_Coordinacion_Tecnica_12").data("kendoComboBox").value() != null) {

    //                $.ajax({
    //                    datatype: 'json',
    //                    url: '/PlanVigilanciaRptAdmin/GetPlanVigilancia',
    //                    type: 'POST',
    //                    contentType: "application/json",
    //                    data: JSON.stringify({
    //                        Id_Coordinacion_Tecnica: $.trim($("#l_T_Genm_Coordinacion_Tecnica_12").data("kendoComboBox").value())
    //                    }),
    //                    beforeSend: function () {
    //                        bloquoteObject();
    //                    },
    //                    success: function (data) {

    //                        if (!data.rpta) {
    //                            errorAddModelo("divErrorReporte12", "ulListaErrorReporte12", data.errores);
    //                        } else {
    //                            var l_T_GENM_PLAN_VIGILANCIA_dS = data.l_T_GENM_PLAN_VIGILANCIA_dS;

    //                            var lObjetoPV = [];
    //                            var multiselectPV = $("#l_T_Genm_Plan_Vigilancia_Id_rpt12").data("kendoComboBox");
    //                            multiselectPV.setDataSource(lObjetoPV);
    //                            multiselectPV.value([]);

    //                            var lObjetoTipoActividad = [];
    //                            var multiselectActividad = $("#l_T_Mae_Tipo_Actividad_ds_rpt12").data("kendoComboBox");
    //                            multiselectActividad.setDataSource(lObjetoTipoActividad);
    //                            multiselectActividad.value([]);

    //                            var lObjetoMes = [];
    //                            var multiselectMes = $("#l_T_Genm_Mes_Id_rpt12").data("kendoMultiSelect");
    //                            multiselectMes.setDataSource(lObjetoMes);
    //                            multiselectMes.value([]);

    //                            var lObjetoGir = [];
    //                            var multiselectGir = $("#l_T_Genm_Giro_Id_rpt12").data("kendoMultiSelect");
    //                            multiselectGir.setDataSource(lObjetoGir);
    //                            multiselectGir.value([]);

    //                            var lObjetoHab = [];
    //                            var multiselectHab = $("#l_T_Genm_Habilitacion_Id_rpt12").data("kendoMultiSelect");
    //                            multiselectHab.setDataSource(lObjetoHab);
    //                            multiselectHab.value([]);

    //                            var lObjetoPJ = [];
    //                            var multiselectPJ = $("#l_T_Genm_Persona_Juridica_Id_rpt12").data("kendoMultiSelect");
    //                            multiselectPJ.setDataSource(lObjetoPJ);
    //                            multiselectPJ.value([]);

    //                            var lObjetoInsp = [];
    //                            var multiselectInsp = $("#Id_Inspector_rpt12").data("kendoMultiSelect");
    //                            multiselectInsp.setDataSource(lObjetoInsp);
    //                            multiselectInsp.value([]);

    //                            var lObjeto = [];
    //                            lObjeto.push({
    //                                value: "",
    //                                text: "[SELECCIONE]"
    //                            });
    //                            $.each(l_T_GENM_PLAN_VIGILANCIA_dS, function (index, value) {
    //                                var Objeto = {
    //                                    value: value.XID_PLAN_VIGILANCIA_DS,
    //                                    text: value.DESCRIPCION_ANO
    //                                }
    //                                lObjeto.push(Objeto);
    //                            });
    //                            var multiselect = $("#l_T_Genm_Plan_Vigilancia_Id_rpt12").data("kendoComboBox");
    //                            multiselect.setDataSource(lObjeto);
    //                        }
    //                        desbloqObject();
    //                    }
    //                }).fail(function (jqxhr, textStatus, error) {
    //                    var err = textStatus + ', ' + error;
    //                    desbloqObject();
    //                });

    //            }
    //            else {

    //                var lObjetoPV = [];
    //                var multiselectPV = $("#l_T_Genm_Plan_Vigilancia_Id_rpt12").data("kendoComboBox");
    //                multiselectPV.setDataSource(lObjetoPV);
    //                multiselectPV.value([]);

    //                var lObjetoTipoActividad = [];
    //                var multiselectActividad = $("#l_T_Mae_Tipo_Actividad_ds_rpt12").data("kendoComboBox");
    //                multiselectActividad.setDataSource(lObjetoTipoActividad);
    //                multiselectActividad.value([]);

    //                var lObjetoMes = [];
    //                var multiselectMes = $("#l_T_Genm_Mes_Id_rpt12").data("kendoMultiSelect");
    //                multiselectMes.setDataSource(lObjetoMes);
    //                multiselectMes.value([]);

    //                var lObjetoGir = [];
    //                var multiselectGir = $("#l_T_Genm_Giro_Id_rpt12").data("kendoMultiSelect");
    //                multiselectGir.setDataSource(lObjetoGir);
    //                multiselectGir.value([]);

    //                var lObjetoHab = [];
    //                var multiselectHab = $("#l_T_Genm_Habilitacion_Id_rpt12").data("kendoMultiSelect");
    //                multiselectHab.setDataSource(lObjetoHab);
    //                multiselectHab.value([]);

    //                var lObjetoPJ = [];
    //                var multiselectPJ = $("#l_T_Genm_Persona_Juridica_Id_rpt12").data("kendoMultiSelect");
    //                multiselectPJ.setDataSource(lObjetoPJ);
    //                multiselectPJ.value([]);

    //                var lObjetoInsp = [];
    //                var multiselectInsp = $("#Id_Inspector_rpt12").data("kendoMultiSelect");
    //                multiselectInsp.setDataSource(lObjetoInsp);
    //                multiselectInsp.value([]);

    //            }


    //        }
    //    }
    //});

    //$("#l_T_Genm_Plan_Vigilancia_Id_rpt12").css("width", "100%").kendoComboBox({
    //    placeholder: "[SELECCIONE]",
    //    dataTextField: "text",
    //    dataValueField: "value",
    //    filter: "contains",
    //    change: function () {
    //        var cmb = this;
    //        if (cmb.selectedIndex < 0) {
    //            cmb.value('');
    //        } else {

    //            if ($.trim($("#l_T_Genm_Plan_Vigilancia_Id_rpt12").data("kendoComboBox").value()) != "" && $("#l_T_Genm_Plan_Vigilancia_Id_rpt12").data("kendoComboBox").value() != null) {

    //                $.ajax({
    //                    datatype: 'json',
    //                    url: '/PlanVigilanciaRptAdmin/GetTipoActividadPV',
    //                    type: 'POST',
    //                    contentType: "application/json",
    //                    data: JSON.stringify({
    //                        Id_Plan_Vigilancia: $.trim($("#l_T_Genm_Plan_Vigilancia_Id_rpt12").data("kendoComboBox").value())
    //                    }),
    //                    beforeSend: function () {
    //                        bloquoteObject();
    //                    },
    //                    success: function (data) {

    //                        if (!data.rpta) {
    //                            errorAddModelo("divErrorReporte12", "ulListaErrorReporte12", data.errores);
    //                        } else {
    //                            var l_T_MAE_TIPO_ACTIVIDAD = data.data;
    //                            var cant = l_T_MAE_TIPO_ACTIVIDAD.length;
    //                            console.log(l_T_MAE_TIPO_ACTIVIDAD.length);

    //                            var lObjetoTipoActividad = [];
    //                            var multiselectActividad = $("#l_T_Mae_Tipo_Actividad_ds_rpt12").data("kendoComboBox");
    //                            multiselectActividad.setDataSource(lObjetoTipoActividad);
    //                            multiselectActividad.value([]);

    //                            var lObjetoMes = [];
    //                            var multiselectMes = $("#l_T_Genm_Mes_Id_rpt12").data("kendoMultiSelect");
    //                            multiselectMes.setDataSource(lObjetoMes);
    //                            multiselectMes.value([]);

    //                            var lObjetoGir = [];
    //                            var multiselectGir = $("#l_T_Genm_Giro_Id_rpt12").data("kendoMultiSelect");
    //                            multiselectGir.setDataSource(lObjetoGir);
    //                            multiselectGir.value([]);

    //                            var lObjetoHab = [];
    //                            var multiselectHab = $("#l_T_Genm_Habilitacion_Id_rpt12").data("kendoMultiSelect");
    //                            multiselectHab.setDataSource(lObjetoHab);
    //                            multiselectHab.value([]);

    //                            var lObjetoPJ = [];
    //                            var multiselectPJ = $("#l_T_Genm_Persona_Juridica_Id_rpt12").data("kendoMultiSelect");
    //                            multiselectPJ.setDataSource(lObjetoPJ);
    //                            multiselectPJ.value([]);

    //                            var lObjetoInsp = [];
    //                            var multiselectInsp = $("#Id_Inspector_rpt12").data("kendoMultiSelect");
    //                            multiselectInsp.setDataSource(lObjetoInsp);
    //                            multiselectInsp.value([]);

    //                            if (cant > 0) {
    //                                var lObjeto = [];
    //                                lObjeto.push({
    //                                    value: "",
    //                                    text: ""
    //                                });
    //                                $.each(l_T_MAE_TIPO_ACTIVIDAD, function (index, value) {
    //                                    var Objeto = {
    //                                        value: value.ID_TIPO_ACTIVIDAD_DS,
    //                                        text: value.DESCRIPCION
    //                                    }
    //                                    lObjeto.push(Objeto);
    //                                });

    //                                multiselect = $("#l_T_Mae_Tipo_Actividad_ds_rpt12").data("kendoComboBox");
    //                                multiselect.setDataSource(lObjeto);
    //                                multiselect.value([]);
    //                                console.log(lObjeto);
    //                            }

    //                        }
    //                        desbloqObject();
    //                    }
    //                }).fail(function (jqxhr, textStatus, error) {
    //                    var err = textStatus + ', ' + error;
    //                    desbloqObject();
    //                });


    //            }
    //            else {


    //                var lObjetoTipoActividad = [];
    //                var multiselectActividad = $("#l_T_Mae_Tipo_Actividad_ds_rpt12").data("kendoComboBox");
    //                multiselectActividad.setDataSource(lObjetoTipoActividad);
    //                multiselectActividad.value([]);

    //                var lObjetoMes = [];
    //                var multiselectMes = $("#l_T_Genm_Mes_Id_rpt12").data("kendoMultiSelect");
    //                multiselectMes.setDataSource(lObjetoMes);
    //                multiselectMes.value([]);

    //                var lObjetoGir = [];
    //                var multiselectGir = $("#l_T_Genm_Giro_Id_rpt12").data("kendoMultiSelect");
    //                multiselectGir.setDataSource(lObjetoGir);
    //                multiselectGir.value([]);

    //                var lObjetoHab = [];
    //                var multiselectHab = $("#l_T_Genm_Habilitacion_Id_rpt12").data("kendoMultiSelect");
    //                multiselectHab.setDataSource(lObjetoHab);
    //                multiselectHab.value([]);

    //                var lObjetoPJ = [];
    //                var multiselectPJ = $("#l_T_Genm_Persona_Juridica_Id_rpt12").data("kendoMultiSelect");
    //                multiselectPJ.setDataSource(lObjetoPJ);
    //                multiselectPJ.value([]);

    //                var lObjetoInsp = [];
    //                var multiselectInsp = $("#Id_Inspector_rpt12").data("kendoMultiSelect");
    //                multiselectInsp.setDataSource(lObjetoInsp);
    //                multiselectInsp.value([]);


    //            }

    //        }
    //    }
    //});

    //$("#l_T_Mae_Tipo_Actividad_ds_rpt12").css("width", "100%").kendoComboBox({
    //    placeholder: "[SELECCIONE]",
    //    dataTextField: "text",
    //    dataValueField: "value",
    //    filter: "contains",
    //    change: function (e) {

    //        if ($.trim($("#l_T_Mae_Tipo_Actividad_ds_rpt12").data("kendoComboBox").value()) != "" && $("#l_T_Mae_Tipo_Actividad_ds_rpt12").data("kendoComboBox").value() != null) {

    //            $.ajax({
    //                datatype: 'json',
    //                url: '/PlanVigilanciaRptAdmin/GetMesesPV',
    //                type: 'POST',
    //                contentType: "application/json",
    //                data: JSON.stringify({
    //                    Id_Plan_Vigilancia: $.trim($("#l_T_Genm_Plan_Vigilancia_Id_rpt12").data("kendoComboBox").value()),
    //                    Id_Tipo_Actividad: $("#l_T_Mae_Tipo_Actividad_ds_rpt12").data("kendoComboBox").value()
    //                }),
    //                beforeSend: function () {
    //                    bloquoteObject();
    //                },
    //                success: function (data) {

    //                    if (!data.rpta) {
    //                        errorAddModelo("divErrorReporte12", "ulListaErrorReporte12", data.errores);
    //                    } else {

    //                        var l_T_Mae_Mes = data.data;
    //                        var cant = l_T_Mae_Mes.length;
    //                        console.log(l_T_Mae_Mes.length);

    //                        var lObjetoMes = [];
    //                        var multiselectMes = $("#l_T_Genm_Mes_Id_rpt12").data("kendoMultiSelect");
    //                        multiselectMes.setDataSource(lObjetoMes);
    //                        multiselectMes.value([]);

    //                        var lObjetoGir = [];
    //                        var multiselectGir = $("#l_T_Genm_Giro_Id_rpt12").data("kendoMultiSelect");
    //                        multiselectGir.setDataSource(lObjetoGir);
    //                        multiselectGir.value([]);

    //                        var lObjetoHab = [];
    //                        var multiselectHab = $("#l_T_Genm_Habilitacion_Id_rpt12").data("kendoMultiSelect");
    //                        multiselectHab.setDataSource(lObjetoHab);
    //                        multiselectHab.value([]);

    //                        var lObjetoPJ = [];
    //                        var multiselectPJ = $("#l_T_Genm_Persona_Juridica_Id_rpt12").data("kendoMultiSelect");
    //                        multiselectPJ.setDataSource(lObjetoPJ);
    //                        multiselectPJ.value([]);

    //                        var lObjetoInsp = [];
    //                        var multiselectInsp = $("#Id_Inspector_rpt12").data("kendoMultiSelect");
    //                        multiselectInsp.setDataSource(lObjetoInsp);
    //                        multiselectInsp.value([]);


    //                        if (cant > 0) {

    //                            lObjetoMes.push({
    //                                value: 0,
    //                                text: "TODOS"
    //                            });
    //                            $.each(l_T_Mae_Mes, function (index, value) {
    //                                var Objeto = {
    //                                    value: value.ID_MES,
    //                                    text: value.DESCRIPCION
    //                                }
    //                                lObjetoMes.push(Objeto);
    //                            });

    //                            multiselect = $("#l_T_Genm_Mes_Id_rpt12").data("kendoMultiSelect");
    //                            multiselect.setDataSource(lObjetoMes);
    //                            multiselect.value([]);
    //                            console.log(lObjetoMes);
    //                        }

    //                    }
    //                    desbloqObject();
    //                }
    //            }).fail(function (jqxhr, textStatus, error) {
    //                var err = textStatus + ', ' + error;
    //                desbloqObject();
    //            });


    //        }
    //        else {

    //            var lObjetoMes = [];
    //            var multiselectMes = $("#l_T_Genm_Mes_Id_rpt12").data("kendoMultiSelect");
    //            multiselectMes.setDataSource(lObjetoMes);
    //            multiselectMes.value([]);

    //            var lObjetoGir = [];
    //            var multiselectGir = $("#l_T_Genm_Giro_Id_rpt12").data("kendoMultiSelect");
    //            multiselectGir.setDataSource(lObjetoGir);
    //            multiselectGir.value([]);

    //            var lObjetoHab = [];
    //            var multiselectHab = $("#l_T_Genm_Habilitacion_Id_rpt12").data("kendoMultiSelect");
    //            multiselectHab.setDataSource(lObjetoHab);
    //            multiselectHab.value([]);

    //            var lObjetoPJ = [];
    //            var multiselectPJ = $("#l_T_Genm_Persona_Juridica_Id_rpt12").data("kendoMultiSelect");
    //            multiselectPJ.setDataSource(lObjetoPJ);
    //            multiselectPJ.value([]);

    //            var lObjetoInsp = [];
    //            var multiselectInsp = $("#Id_Inspector_rpt12").data("kendoMultiSelect");
    //            multiselectInsp.setDataSource(lObjetoInsp);
    //            multiselectInsp.value([]);
    //        }

    //    }
    //});

    //$("#l_T_Genm_Mes_Id_rpt12").kendoMultiSelect({
    //    dataTextField: "text",
    //    dataValueField: "value",
    //    filter: "contains",
    //    change: function (e) {
    //        if ($("#l_T_Genm_Mes_Id_rpt12").data("kendoMultiSelect").value().indexOf(0) >= 0) {
    //            this.value([0]);


    //        }

    //        if ($.trim($("#l_T_Genm_Mes_Id_rpt12").data("kendoMultiSelect").value()) != "" && $("#l_T_Genm_Mes_Id_rpt12").data("kendoMultiSelect").value() != null) {

    //            $.ajax({
    //                datatype: 'json',
    //                url: '/PlanVigilanciaRptAdmin/GetGiroPVigi',
    //                type: 'POST',
    //                contentType: "application/json",
    //                data: JSON.stringify({
    //                    Id_Coordinacion_Tecnica: $.trim($("#l_T_Genm_Coordinacion_Tecnica_12").data("kendoComboBox").value()),
    //                    Id_Plan_Vigilancia: $.trim($("#l_T_Genm_Plan_Vigilancia_Id_rpt12").data("kendoComboBox").value()),
    //                    Id_Tipo_Actividad: $("#l_T_Mae_Tipo_Actividad_ds_rpt12").data("kendoComboBox").value(),
    //                    Id_Mes: $("#l_T_Genm_Mes_Id_rpt12").data("kendoMultiSelect").value().join()
    //                }),
    //                beforeSend: function () {
    //                    bloquoteObject();
    //                },
    //                success: function (data) {

    //                    if (!data.rpta) {
    //                        errorAddModelo("divErrorReporte12", "ulListaErrorReporte12", data.errores);
    //                    } else {
    //                        var l_T_GENM_GIRO = data.l_T_GENM_GIRO;


    //                        var lObjetoGir = [];
    //                        var multiselectGir = $("#l_T_Genm_Giro_Id_rpt12").data("kendoMultiSelect");
    //                        multiselectGir.setDataSource(lObjetoGir);
    //                        multiselectGir.value([]);

    //                        var lObjetoHab = [];
    //                        var multiselectHab = $("#l_T_Genm_Habilitacion_Id_rpt12").data("kendoMultiSelect");
    //                        multiselectHab.setDataSource(lObjetoHab);
    //                        multiselectHab.value([]);

    //                        var lObjetoPJ = [];
    //                        var multiselectPJ = $("#l_T_Genm_Persona_Juridica_Id_rpt12").data("kendoMultiSelect");
    //                        multiselectPJ.setDataSource(lObjetoPJ);
    //                        multiselectPJ.value([]);

    //                        var lObjetoInsp = [];
    //                        var multiselectInsp = $("#Id_Inspector_rpt12").data("kendoMultiSelect");
    //                        multiselectInsp.setDataSource(lObjetoInsp);
    //                        multiselectInsp.value([]);


    //                        lObjetoGir.push({
    //                            value: 0,
    //                            text: "TODOS"
    //                        });

    //                        $.each(l_T_GENM_GIRO, function (index, value) {
    //                            var Objeto = {
    //                                value: value.ID_GIRO,
    //                                text: value.DESCRIPCION
    //                            }
    //                            lObjetoGir.push(Objeto);
    //                        });
    //                        var multiselect = $("#l_T_Genm_Giro_Id_rpt12").data("kendoMultiSelect");
    //                        multiselect.setDataSource(lObjetoGir);
    //                        multiselect.value([]);


    //                    }
    //                    desbloqObject();
    //                }
    //            }).fail(function (jqxhr, textStatus, error) {
    //                var err = textStatus + ', ' + error;
    //                desbloqObject();
    //            });


    //        }
    //        else {

    //            var lObjetoGir = [];
    //            var multiselectGir = $("#l_T_Genm_Giro_Id_rpt12").data("kendoMultiSelect");
    //            multiselectGir.setDataSource(lObjetoGir);
    //            multiselectGir.value([]);

    //            var lObjetoHab = [];
    //            var multiselectHab = $("#l_T_Genm_Habilitacion_Id_rpt12").data("kendoMultiSelect");
    //            multiselectHab.setDataSource(lObjetoHab);
    //            multiselectHab.value([]);

    //            var lObjetoPJ = [];
    //            var multiselectPJ = $("#l_T_Genm_Persona_Juridica_Id_rpt12").data("kendoMultiSelect");
    //            multiselectPJ.setDataSource(lObjetoPJ);
    //            multiselectPJ.value([]);

    //            var lObjetoInsp = [];
    //            var multiselectInsp = $("#Id_Inspector_rpt12").data("kendoMultiSelect");
    //            multiselectInsp.setDataSource(lObjetoInsp);
    //            multiselectInsp.value([]);

    //        }

    //    }
    //});

    //$("#l_T_Genm_Giro_Id_rpt12").kendoMultiSelect({
    //    dataTextField: "text",
    //    dataValueField: "value",
    //    filter: "contains",
    //    change: function () {

    //        if ($("#l_T_Genm_Giro_Id_rpt12").data("kendoMultiSelect").value().indexOf(0) >= 0) {
    //            this.value([0]);


    //        }

    //        if ($.trim($("#l_T_Genm_Giro_Id_rpt12").data("kendoMultiSelect").value()) != "" && $("#l_T_Genm_Giro_Id_rpt12").data("kendoMultiSelect").value() != null) {

    //            $.ajax({
    //                datatype: 'json',
    //                url: '/PlanVigilanciaRptAdmin/GetHabilAirOpePV',
    //                type: 'POST',
    //                contentType: "application/json",
    //                data: JSON.stringify({
    //                    Id_Plan_Vigilancia: $.trim($("#l_T_Genm_Plan_Vigilancia_Id_rpt12").data("kendoComboBox").value()),
    //                    Id_Tipo_Actividad: $("#l_T_Mae_Tipo_Actividad_ds_rpt12").data("kendoComboBox").value(),
    //                    Id_Mes: $("#l_T_Genm_Mes_Id_rpt12").data("kendoMultiSelect").value().join(),
    //                    Id_Giro: $("#l_T_Genm_Giro_Id_rpt12").data("kendoMultiSelect").value().join()

    //                }),
    //                beforeSend: function () {
    //                    bloquoteObject();
    //                },
    //                success: function (data) {

    //                    if (!data.rpta) {
    //                        errorAddModelo("divErrorReporte12", "ulListaErrorReporte12", data.errores);
    //                    } else {
    //                        var l_T_GENM_HABILITACION = data.l_T_GENM_HABILITACION;
    //                        var cant = l_T_GENM_HABILITACION.length;

    //                        var lObjetoHab = [];
    //                        var multiselectHab = $("#l_T_Genm_Habilitacion_Id_rpt12").data("kendoMultiSelect");
    //                        multiselectHab.setDataSource(lObjetoHab);
    //                        multiselectHab.value([]);

    //                        var lObjetoPJ = [];
    //                        var multiselectPJ = $("#l_T_Genm_Persona_Juridica_Id_rpt12").data("kendoMultiSelect");
    //                        multiselectPJ.setDataSource(lObjetoPJ);
    //                        multiselectPJ.value([]);

    //                        var lObjetoInsp = [];
    //                        var multiselectInsp = $("#Id_Inspector_rpt12").data("kendoMultiSelect");
    //                        multiselectInsp.setDataSource(lObjetoInsp);
    //                        multiselectInsp.value([]);


    //                        lObjetoHab.push({
    //                            value: 0,
    //                            text: "TODOS"
    //                        });

    //                        $.each(l_T_GENM_HABILITACION, function (index, value) {
    //                            var Objeto = {
    //                                value: value.ID_HABILITACION,
    //                                text: value.DESCRIPCION
    //                            }
    //                            lObjetoHab.push(Objeto);
    //                        });
    //                        var multiselect = $("#l_T_Genm_Habilitacion_Id_rpt12").data("kendoMultiSelect");
    //                        multiselect.setDataSource(lObjetoHab);
    //                        multiselect.value([]);



    //                    }
    //                    desbloqObject();
    //                }
    //            }).fail(function (jqxhr, textStatus, error) {
    //                var err = textStatus + ', ' + error;
    //                desbloqObject();
    //            });


    //        }
    //        else {

    //            var lObjetoHab = [];
    //            var multiselectHab = $("#l_T_Genm_Habilitacion_Id_rpt12").data("kendoMultiSelect");
    //            multiselectHab.setDataSource(lObjetoHab);
    //            multiselectHab.value([]);

    //            var lObjetoPJ = [];
    //            var multiselectPJ = $("#l_T_Genm_Persona_Juridica_Id_rpt12").data("kendoMultiSelect");
    //            multiselectPJ.setDataSource(lObjetoPJ);
    //            multiselectPJ.value([]);

    //            var lObjetoInsp = [];
    //            var multiselectInsp = $("#Id_Inspector_rpt12").data("kendoMultiSelect");
    //            multiselectInsp.setDataSource(lObjetoInsp);
    //            multiselectInsp.value([]);

    //        }


    //    }
    //});

    //$("#l_T_Genm_Habilitacion_Id_rpt12").kendoMultiSelect({
    //    dataTextField: "text",
    //    dataValueField: "value",
    //    filter: "contains",
    //    change: function (e) {

    //        console.log($("#l_T_Genm_Habilitacion_Id_rpt12").data("kendoMultiSelect").value().indexOf(0));
    //        if ($("#l_T_Genm_Habilitacion_Id_rpt12").data("kendoMultiSelect").value().indexOf(0) >= 0) {
    //            this.value([0]);
    //        }

    //        if ($.trim($("#l_T_Genm_Habilitacion_Id_rpt12").data("kendoMultiSelect").value()) != "" && $("#l_T_Genm_Habilitacion_Id_rpt12").data("kendoMultiSelect").value() != null) {

    //            $.ajax({
    //                datatype: 'json',
    //                url: '/PlanVigilanciaRptAdmin/GetJuridAirOpePV',
    //                type: 'POST',
    //                contentType: "application/json",
    //                data: JSON.stringify({
    //                    Id_Plan_Vigilancia: $.trim($("#l_T_Genm_Plan_Vigilancia_Id_rpt12").data("kendoComboBox").value()),
    //                    Id_Tipo_Actividad: $("#l_T_Mae_Tipo_Actividad_ds_rpt12").data("kendoComboBox").value(),
    //                    Id_Mes: $("#l_T_Genm_Mes_Id_rpt12").data("kendoMultiSelect").value().join(),
    //                    Id_Giro: $("#l_T_Genm_Giro_Id_rpt12").data("kendoMultiSelect").value().join(),
    //                    Id_Habilitacion: $("#l_T_Genm_Habilitacion_Id_rpt12").data("kendoMultiSelect").value().join()
    //                }),
    //                beforeSend: function () {
    //                    bloquoteObject();
    //                },
    //                success: function (data) {

    //                    if (!data.rpta) {
    //                        errorAddModelo("divErrorReporte12", "ulListaErrorReporte12", data.errores);
    //                    } else {
    //                        var l_T_GENM_PERSONA_JURIDICA = data.l_T_GENM_PERSONA_JURIDICA;

    //                        var lObjetoPJ = [];
    //                        var multiselectPJ = $("#l_T_Genm_Persona_Juridica_Id_rpt12").data("kendoMultiSelect");
    //                        multiselectPJ.setDataSource(lObjetoPJ);
    //                        multiselectPJ.value([]);

    //                        var lObjetoInsp = [];
    //                        var multiselectInsp = $("#Id_Inspector_rpt12").data("kendoMultiSelect");
    //                        multiselectInsp.setDataSource(lObjetoInsp);
    //                        multiselectInsp.value([]);


    //                        lObjetoPJ.push({
    //                            value: 0,
    //                            text: "TODOS"
    //                        });

    //                        $.each(l_T_GENM_PERSONA_JURIDICA, function (index, value) {
    //                            var Objeto = {
    //                                value: value.ID_PERSONA_JURIDICA,
    //                                text: value.RAZON_SOCIAL
    //                            }
    //                            lObjetoPJ.push(Objeto);
    //                        });
    //                        var multiselect = $("#l_T_Genm_Persona_Juridica_Id_rpt12").data("kendoMultiSelect");
    //                        multiselect.setDataSource(lObjetoPJ);
    //                        multiselect.value([]);


    //                    }
    //                    desbloqObject();
    //                }
    //            }).fail(function (jqxhr, textStatus, error) {
    //                var err = textStatus + ', ' + error;
    //                desbloqObject();
    //            });


    //        }
    //        else {

    //            var lObjetoPJ = [];
    //            var multiselectPJ = $("#l_T_Genm_Persona_Juridica_Id_rpt12").data("kendoMultiSelect");
    //            multiselectPJ.setDataSource(lObjetoPJ);
    //            multiselectPJ.value([]);

    //            var lObjetoInsp = [];
    //            var multiselectInsp = $("#Id_Inspector_rpt12").data("kendoMultiSelect");
    //            multiselectInsp.setDataSource(lObjetoInsp);
    //            multiselectInsp.value([]);

    //        }


    //    }
    //});

    //$("#l_T_Genm_Persona_Juridica_Id_rpt12").kendoMultiSelect({
    //    dataTextField: "text",
    //    dataValueField: "value",
    //    filter: "contains",
    //    change: function (e) {
    //        if ($("#l_T_Genm_Persona_Juridica_Id_rpt12").data("kendoMultiSelect").value().indexOf(0) >= 0) {
    //            this.value([0]);


    //        }

    //        if ($.trim($("#l_T_Genm_Persona_Juridica_Id_rpt12").data("kendoMultiSelect").value()) != "" && $("#l_T_Genm_Persona_Juridica_Id_rpt12").data("kendoMultiSelect").value() != null) {

    //            $.ajax({
    //                datatype: 'json',
    //                url: '/PlanVigilanciaRptAdmin/GetInspectorRegAirOpePV',
    //                type: 'POST',
    //                contentType: "application/json",
    //                data: JSON.stringify({
    //                    Id_Plan_Vigilancia: $.trim($("#l_T_Genm_Plan_Vigilancia_Id_rpt12").data("kendoComboBox").value()),
    //                    Id_Tipo_Actividad: $("#l_T_Mae_Tipo_Actividad_ds_rpt12").data("kendoComboBox").value(),
    //                    Id_Mes: $("#l_T_Genm_Mes_Id_rpt12").data("kendoMultiSelect").value().join(),
    //                    Id_Giro: $("#l_T_Genm_Giro_Id_rpt12").data("kendoMultiSelect").value().join(),
    //                    Id_Habilitacion: $("#l_T_Genm_Habilitacion_Id_rpt12").data("kendoMultiSelect").value().join(),
    //                    Id_Persona_Juridica: $("#l_T_Genm_Persona_Juridica_Id_rpt12").data("kendoMultiSelect").value().join()
    //                }),
    //                beforeSend: function () {
    //                    bloquoteObject();
    //                },
    //                success: function (data) {

    //                    if (!data.rpta) {
    //                        errorAddModelo("divErrorReporte12", "ulListaErrorReporte12", data.errores);
    //                    } else {

    //                        var l_T_Genm_Inspector = data.data;
    //                        var cant = l_T_Genm_Inspector.length;
    //                        console.log(l_T_Genm_Inspector.length);

    //                        var lObjetoInsp = [];
    //                        var multiselectInsp = $("#Id_Inspector_rpt12").data("kendoMultiSelect");
    //                        multiselectInsp.setDataSource(lObjetoInsp);
    //                        multiselectInsp.value([]);

    //                        if (cant > 0) {

    //                            lObjetoInsp.push({
    //                                value: 0,
    //                                text: "TODOS"
    //                            });
    //                            $.each(l_T_Genm_Inspector, function (index, value) {
    //                                var Objeto = {
    //                                    value: value.ID_INSPECTOR,
    //                                    text: value.XNOMBRECOMPLETO
    //                                }
    //                                lObjetoInsp.push(Objeto);
    //                            });

    //                            multiselect = $("#Id_Inspector_rpt12").data("kendoMultiSelect");
    //                            multiselect.setDataSource(lObjetoInsp);
    //                            multiselect.value([]);
    //                        }

    //                    }
    //                    desbloqObject();
    //                }
    //            }).fail(function (jqxhr, textStatus, error) {
    //                var err = textStatus + ', ' + error;
    //                desbloqObject();
    //            });


    //        }
    //        else {


    //            var lObjetoInsp = [];
    //            var multiselectInsp = $("#Id_Inspector_rpt12").data("kendoMultiSelect");
    //            multiselectInsp.setDataSource(lObjetoInsp);
    //            multiselectInsp.value([]);

    //        }

    //    }
    //});

    //$("#Id_Inspector_rpt12").kendoMultiSelect({
    //    dataTextField: "text",
    //    dataValueField: "value",
    //    filter: "contains",
    //    change: function (e) {
    //        if ($("#Id_Inspector_rpt12").data("kendoMultiSelect").value().indexOf(0) >= 0) {
    //            this.value([0]);
    //        }

    //    }
    //});

    $("#l_T_Genm_Coordinacion_Tecnica_12").css("width", "100%").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            } else {
                if ($.trim($("#l_T_Genm_Coordinacion_Tecnica_12").data("kendoComboBox").value()) != "" && $("#l_T_Genm_Coordinacion_Tecnica_12").data("kendoComboBox").value() != null) {

                    $.ajax({
                        datatype: 'json',
                        url: '/PlanVigilanciaRptAdmin/GetPlanVigilancia',
                        type: 'POST',
                        contentType: "application/json",
                        data: JSON.stringify({
                            Id_Coordinacion_Tecnica: $.trim($("#l_T_Genm_Coordinacion_Tecnica_12").data("kendoComboBox").value())
                        }),
                        beforeSend: function () {
                            bloquoteObject();
                        },
                        success: function (data) {

                            if (!data.rpta) {
                                errorAddModelo("divErrorReporte12", "ulListaErrorReporte12", data.errores);
                            } else {
                                var l_T_GENM_PLAN_VIGILANCIA_dS = data.l_T_GENM_PLAN_VIGILANCIA_dS;

                                var lObjetoPV = [];
                                var multiselectPV = $("#l_T_Genm_Plan_Vigilancia_Id_rpt12").data("kendoComboBox");
                                multiselectPV.setDataSource(lObjetoPV);
                                multiselectPV.value([]);

                                var lObjetoTipoActividad = [];
                                var multiselectActividad = $("#l_T_Mae_Tipo_Actividad_ds_rpt12").data("kendoComboBox");
                                multiselectActividad.setDataSource(lObjetoTipoActividad);
                                multiselectActividad.value([]);

                                var lObjetoMes = [];
                                var multiselectMes = $("#l_T_Genm_Mes_Id_rpt12").data("kendoMultiSelect");
                                multiselectMes.setDataSource(lObjetoMes);
                                multiselectMes.value([]);

                                var lObjetoGir = [];
                                var multiselectGir = $("#l_T_Genm_Giro_Id_rpt12").data("kendoMultiSelect");
                                multiselectGir.setDataSource(lObjetoGir);
                                multiselectGir.value([]);

                                var lObjetoHab = [];
                                var multiselectHab = $("#l_T_Genm_Habilitacion_Id_rpt12").data("kendoMultiSelect");
                                multiselectHab.setDataSource(lObjetoHab);
                                multiselectHab.value([]);

                                var lObjetoPJ = [];
                                var multiselectPJ = $("#l_T_Genm_Persona_Juridica_Id_rpt12").data("kendoMultiSelect");
                                multiselectPJ.setDataSource(lObjetoPJ);
                                multiselectPJ.value([]);

                                var lObjetoTI = [];
                                var multiselectPV = $("#Id_Tipo_Inspector_rpt12").data("kendoComboBox");
                                multiselectPV.setDataSource(lObjetoTI);
                                multiselectPV.value([]);

                                var lObjetoInsp = [];
                                var multiselectInsp = $("#Id_Inspector_rpt12").data("kendoMultiSelect");
                                multiselectInsp.setDataSource(lObjetoInsp);
                                multiselectInsp.value([]);

                                var lObjeto = [];
                                lObjeto.push({
                                    value: "",
                                    text: "[SELECCIONE]"
                                });
                                $.each(l_T_GENM_PLAN_VIGILANCIA_dS, function (index, value) {
                                    var Objeto = {
                                        value: value.XID_PLAN_VIGILANCIA_DS,
                                        text: value.DESCRIPCION_ANO
                                    }
                                    lObjeto.push(Objeto);
                                });
                                var multiselect = $("#l_T_Genm_Plan_Vigilancia_Id_rpt12").data("kendoComboBox");
                                multiselect.setDataSource(lObjeto);
                            }
                            desbloqObject();
                        }
                    }).fail(function (jqxhr, textStatus, error) {
                        var err = textStatus + ', ' + error;
                        desbloqObject();
                    });

                }
                else {

                    var lObjetoPV = [];
                    var multiselectPV = $("#l_T_Genm_Plan_Vigilancia_Id_rpt12").data("kendoComboBox");
                    multiselectPV.setDataSource(lObjetoPV);
                    multiselectPV.value([]);

                    var lObjetoTipoActividad = [];
                    var multiselectActividad = $("#l_T_Mae_Tipo_Actividad_ds_rpt12").data("kendoComboBox");
                    multiselectActividad.setDataSource(lObjetoTipoActividad);
                    multiselectActividad.value([]);

                    var lObjetoMes = [];
                    var multiselectMes = $("#l_T_Genm_Mes_Id_rpt12").data("kendoMultiSelect");
                    multiselectMes.setDataSource(lObjetoMes);
                    multiselectMes.value([]);

                    var lObjetoGir = [];
                    var multiselectGir = $("#l_T_Genm_Giro_Id_rpt12").data("kendoMultiSelect");
                    multiselectGir.setDataSource(lObjetoGir);
                    multiselectGir.value([]);

                    var lObjetoHab = [];
                    var multiselectHab = $("#l_T_Genm_Habilitacion_Id_rpt12").data("kendoMultiSelect");
                    multiselectHab.setDataSource(lObjetoHab);
                    multiselectHab.value([]);

                    var lObjetoPJ = [];
                    var multiselectPJ = $("#l_T_Genm_Persona_Juridica_Id_rpt12").data("kendoMultiSelect");
                    multiselectPJ.setDataSource(lObjetoPJ);
                    multiselectPJ.value([]);

                    var lObjetoTI = [];
                    var multiselectPV = $("#Id_Tipo_Inspector_rpt12").data("kendoComboBox");
                    multiselectPV.setDataSource(lObjetoTI);
                    multiselectPV.value([]);

                    var lObjetoInsp = [];
                    var multiselectInsp = $("#Id_Inspector_rpt12").data("kendoMultiSelect");
                    multiselectInsp.setDataSource(lObjetoInsp);
                    multiselectInsp.value([]);

                }


            }
        }
    });


    $("#l_T_Genm_Plan_Vigilancia_Id_rpt12").css("width", "100%").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            } else {

                if ($.trim($("#l_T_Genm_Plan_Vigilancia_Id_rpt12").data("kendoComboBox").value()) != "" && $("#l_T_Genm_Plan_Vigilancia_Id_rpt12").data("kendoComboBox").value() != null) {

                    $.ajax({
                        datatype: 'json',
                        url: '/PlanVigilanciaRptAdmin/GetTipoActividadPV',
                        type: 'POST',
                        contentType: "application/json",
                        data: JSON.stringify({
                            Id_Plan_Vigilancia: $.trim($("#l_T_Genm_Plan_Vigilancia_Id_rpt12").data("kendoComboBox").value())
                        }),
                        beforeSend: function () {
                            bloquoteObject();
                        },
                        success: function (data) {

                            if (!data.rpta) {
                                errorAddModelo("divErrorReporte12", "ulListaErrorReporte12", data.errores);
                            } else {
                                var l_T_MAE_TIPO_ACTIVIDAD = data.data;
                                var cant = l_T_MAE_TIPO_ACTIVIDAD.length;
                                //console.log(l_T_MAE_TIPO_ACTIVIDAD);

                                var lObjetoTipoActividad = [];
                                var multiselectActividad = $("#l_T_Mae_Tipo_Actividad_ds_rpt12").data("kendoComboBox");
                                multiselectActividad.setDataSource(lObjetoTipoActividad);
                                multiselectActividad.value([]);

                                var lObjetoMes = [];
                                var multiselectMes = $("#l_T_Genm_Mes_Id_rpt12").data("kendoMultiSelect");
                                multiselectMes.setDataSource(lObjetoMes);
                                multiselectMes.value([]);

                                var lObjetoGir = [];
                                var multiselectGir = $("#l_T_Genm_Giro_Id_rpt12").data("kendoMultiSelect");
                                multiselectGir.setDataSource(lObjetoGir);
                                multiselectGir.value([]);

                                var lObjetoHab = [];
                                var multiselectHab = $("#l_T_Genm_Habilitacion_Id_rpt12").data("kendoMultiSelect");
                                multiselectHab.setDataSource(lObjetoHab);
                                multiselectHab.value([]);

                                var lObjetoPJ = [];
                                var multiselectPJ = $("#l_T_Genm_Persona_Juridica_Id_rpt12").data("kendoMultiSelect");
                                multiselectPJ.setDataSource(lObjetoPJ);
                                multiselectPJ.value([]);

                                var lObjetoTI = [];
                                var multiselectPV = $("#Id_Tipo_Inspector_rpt12").data("kendoComboBox");
                                multiselectPV.setDataSource(lObjetoTI);
                                multiselectPV.value([]);

                                var lObjetoInsp = [];
                                var multiselectInsp = $("#Id_Inspector_rpt12").data("kendoMultiSelect");
                                multiselectInsp.setDataSource(lObjetoInsp);
                                multiselectInsp.value([]);

                                if (cant > 0) {
                                    var lObjeto = [];
                                    lObjeto.push({
                                        value: "",
                                        text: ""
                                    });
                                    $.each(l_T_MAE_TIPO_ACTIVIDAD, function (index, value) {
                                        //console.log(index);
                                        //console.log(value);
                                        if (value.ID_TIPO_ACTIVIDAD_DS == 881) {
                                            var Objeto = {
                                                value: value.ID_TIPO_ACTIVIDAD_DS,
                                                text: value.DESCRIPCION
                                            }
                                            lObjeto.push(Objeto);
                                        }

                                    });

                                    multiselect = $("#l_T_Mae_Tipo_Actividad_ds_rpt12").data("kendoComboBox");
                                    multiselect.setDataSource(lObjeto);
                                    multiselect.value([]);
                                    //console.log(lObjeto);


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


                    var lObjetoTipoActividad = [];
                    var multiselectActividad = $("#l_T_Mae_Tipo_Actividad_ds_rpt12").data("kendoComboBox");
                    multiselectActividad.setDataSource(lObjetoTipoActividad);
                    multiselectActividad.value([]);

                    var lObjetoMes = [];
                    var multiselectMes = $("#l_T_Genm_Mes_Id_rpt12").data("kendoMultiSelect");
                    multiselectMes.setDataSource(lObjetoMes);
                    multiselectMes.value([]);

                    var lObjetoGir = [];
                    var multiselectGir = $("#l_T_Genm_Giro_Id_rpt12").data("kendoMultiSelect");
                    multiselectGir.setDataSource(lObjetoGir);
                    multiselectGir.value([]);

                    var lObjetoHab = [];
                    var multiselectHab = $("#l_T_Genm_Habilitacion_Id_rpt12").data("kendoMultiSelect");
                    multiselectHab.setDataSource(lObjetoHab);
                    multiselectHab.value([]);

                    var lObjetoPJ = [];
                    var multiselectPJ = $("#l_T_Genm_Persona_Juridica_Id_rpt12").data("kendoMultiSelect");
                    multiselectPJ.setDataSource(lObjetoPJ);
                    multiselectPJ.value([]);

                    var lObjetoTI = [];
                    var multiselectPV = $("#Id_Tipo_Inspector_rpt12").data("kendoComboBox");
                    multiselectPV.setDataSource(lObjetoTI);
                    multiselectPV.value([]);

                    var lObjetoInsp = [];
                    var multiselectInsp = $("#Id_Inspector_rpt12").data("kendoMultiSelect");
                    multiselectInsp.setDataSource(lObjetoInsp);
                    multiselectInsp.value([]);


                }

            }
        }
    });

    $("#l_T_Mae_Tipo_Actividad_ds_rpt12").css("width", "100%").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function (e) {

            if ($.trim($("#l_T_Mae_Tipo_Actividad_ds_rpt12").data("kendoComboBox").value()) != "" && $("#l_T_Mae_Tipo_Actividad_ds_rpt12").data("kendoComboBox").value() != null) {

                $.ajax({
                    datatype: 'json',
                    url: '/PlanVigilanciaRptAdmin/GetMesesPV',
                    type: 'POST',
                    contentType: "application/json",
                    data: JSON.stringify({
                        Id_Plan_Vigilancia: $.trim($("#l_T_Genm_Plan_Vigilancia_Id_rpt12").data("kendoComboBox").value()),
                        Id_Tipo_Actividad: $("#l_T_Mae_Tipo_Actividad_ds_rpt12").data("kendoComboBox").value()
                    }),
                    beforeSend: function () {
                        bloquoteObject();
                    },
                    success: function (data) {

                        if (!data.rpta) {
                            errorAddModelo("divErrorReporte12", "ulListaErrorReporte12", data.errores);
                        } else {

                            var l_T_Mae_Mes = data.data;
                            var cant = l_T_Mae_Mes.length;
                            //console.log(l_T_Mae_Mes.length);

                            var lObjetoMes = [];
                            var multiselectMes = $("#l_T_Genm_Mes_Id_rpt12").data("kendoMultiSelect");
                            multiselectMes.setDataSource(lObjetoMes);
                            multiselectMes.value([]);

                            var lObjetoGir = [];
                            var multiselectGir = $("#l_T_Genm_Giro_Id_rpt12").data("kendoMultiSelect");
                            multiselectGir.setDataSource(lObjetoGir);
                            multiselectGir.value([]);

                            var lObjetoHab = [];
                            var multiselectHab = $("#l_T_Genm_Habilitacion_Id_rpt12").data("kendoMultiSelect");
                            multiselectHab.setDataSource(lObjetoHab);
                            multiselectHab.value([]);

                            var lObjetoPJ = [];
                            var multiselectPJ = $("#l_T_Genm_Persona_Juridica_Id_rpt12").data("kendoMultiSelect");
                            multiselectPJ.setDataSource(lObjetoPJ);
                            multiselectPJ.value([]);

                            var lObjetoTI = [];
                            var multiselectPV = $("#Id_Tipo_Inspector_rpt12").data("kendoComboBox");
                            multiselectPV.setDataSource(lObjetoTI);
                            multiselectPV.value([]);

                            var lObjetoInsp = [];
                            var multiselectInsp = $("#Id_Inspector_rpt12").data("kendoMultiSelect");
                            multiselectInsp.setDataSource(lObjetoInsp);
                            multiselectInsp.value([]);


                            if (cant > 0) {

                                lObjetoMes.push({
                                    value: 0,
                                    text: "TODOS"
                                });
                                $.each(l_T_Mae_Mes, function (index, value) {
                                    var Objeto = {
                                        value: value.ID_MES,
                                        text: value.DESCRIPCION
                                    }
                                    lObjetoMes.push(Objeto);
                                });

                                multiselect = $("#l_T_Genm_Mes_Id_rpt12").data("kendoMultiSelect");
                                multiselect.setDataSource(lObjetoMes);
                                multiselect.value([]);
                                //console.log(lObjetoMes);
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

                var lObjetoMes = [];
                var multiselectMes = $("#l_T_Genm_Mes_Id_rpt12").data("kendoMultiSelect");
                multiselectMes.setDataSource(lObjetoMes);
                multiselectMes.value([]);

                var lObjetoGir = [];
                var multiselectGir = $("#l_T_Genm_Giro_Id_rpt12").data("kendoMultiSelect");
                multiselectGir.setDataSource(lObjetoGir);
                multiselectGir.value([]);

                var lObjetoHab = [];
                var multiselectHab = $("#l_T_Genm_Habilitacion_Id_rpt12").data("kendoMultiSelect");
                multiselectHab.setDataSource(lObjetoHab);
                multiselectHab.value([]);

                var lObjetoPJ = [];
                var multiselectPJ = $("#l_T_Genm_Persona_Juridica_Id_rpt12").data("kendoMultiSelect");
                multiselectPJ.setDataSource(lObjetoPJ);
                multiselectPJ.value([]);

                var lObjetoTI = [];
                var multiselectPV = $("#Id_Tipo_Inspector_rpt12").data("kendoComboBox");
                multiselectPV.setDataSource(lObjetoTI);
                multiselectPV.value([]);

                var lObjetoInsp = [];
                var multiselectInsp = $("#Id_Inspector_rpt12").data("kendoMultiSelect");
                multiselectInsp.setDataSource(lObjetoInsp);
                multiselectInsp.value([]);
            }

        }
    });



    $("#l_T_Genm_Mes_Id_rpt12").kendoMultiSelect({
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function (e) {
            if ($("#l_T_Genm_Mes_Id_rpt12").data("kendoMultiSelect").value().indexOf(0) >= 0) {
                this.value([0]);


            }

            if ($.trim($("#l_T_Genm_Mes_Id_rpt12").data("kendoMultiSelect").value()) != "" && $("#l_T_Genm_Mes_Id_rpt12").data("kendoMultiSelect").value() != null) {

                $.ajax({
                    datatype: 'json',
                    url: '/PlanVigilanciaRptAdmin/GetGiroPVigi',
                    type: 'POST',
                    contentType: "application/json",
                    data: JSON.stringify({
                        Id_Coordinacion_Tecnica: $.trim($("#l_T_Genm_Coordinacion_Tecnica_12").data("kendoComboBox").value()),
                        Id_Plan_Vigilancia: $.trim($("#l_T_Genm_Plan_Vigilancia_Id_rpt12").data("kendoComboBox").value()),
                        Id_Tipo_Actividad: $("#l_T_Mae_Tipo_Actividad_ds_rpt12").data("kendoComboBox").value(),
                        Id_Mes: $("#l_T_Genm_Mes_Id_rpt12").data("kendoMultiSelect").value().join()
                    }),
                    beforeSend: function () {
                        bloquoteObject();
                    },
                    success: function (data) {

                        if (!data.rpta) {
                            errorAddModelo("divErrorReporte12", "ulListaErrorReporte12", data.errores);
                        } else {
                            var l_T_GENM_GIRO = data.l_T_GENM_GIRO;


                            var lObjetoGir = [];
                            var multiselectGir = $("#l_T_Genm_Giro_Id_rpt12").data("kendoMultiSelect");
                            multiselectGir.setDataSource(lObjetoGir);
                            multiselectGir.value([]);

                            var lObjetoHab = [];
                            var multiselectHab = $("#l_T_Genm_Habilitacion_Id_rpt12").data("kendoMultiSelect");
                            multiselectHab.setDataSource(lObjetoHab);
                            multiselectHab.value([]);

                            var lObjetoPJ = [];
                            var multiselectPJ = $("#l_T_Genm_Persona_Juridica_Id_rpt12").data("kendoMultiSelect");
                            multiselectPJ.setDataSource(lObjetoPJ);
                            multiselectPJ.value([]);

                            var lObjetoTI = [];
                            var multiselectPV = $("#Id_Tipo_Inspector_rpt12").data("kendoComboBox");
                            multiselectPV.setDataSource(lObjetoTI);
                            multiselectPV.value([]);

                            var lObjetoInsp = [];
                            var multiselectInsp = $("#Id_Inspector_rpt12").data("kendoMultiSelect");
                            multiselectInsp.setDataSource(lObjetoInsp);
                            multiselectInsp.value([]);


                            lObjetoGir.push({
                                value: 0,
                                text: "TODOS"
                            });

                            $.each(l_T_GENM_GIRO, function (index, value) {
                                var Objeto = {
                                    value: value.ID_GIRO,
                                    text: value.DESCRIPCION
                                }
                                lObjetoGir.push(Objeto);
                            });
                            var multiselect = $("#l_T_Genm_Giro_Id_rpt12").data("kendoMultiSelect");
                            multiselect.setDataSource(lObjetoGir);
                            multiselect.value([]);


                        }
                        desbloqObject();
                    }
                }).fail(function (jqxhr, textStatus, error) {
                    var err = textStatus + ', ' + error;
                    desbloqObject();
                });


            }
            else {

                var lObjetoGir = [];
                var multiselectGir = $("#l_T_Genm_Giro_Id_rpt12").data("kendoMultiSelect");
                multiselectGir.setDataSource(lObjetoGir);
                multiselectGir.value([]);

                var lObjetoHab = [];
                var multiselectHab = $("#l_T_Genm_Habilitacion_Id_rpt12").data("kendoMultiSelect");
                multiselectHab.setDataSource(lObjetoHab);
                multiselectHab.value([]);

                var lObjetoPJ = [];
                var multiselectPJ = $("#l_T_Genm_Persona_Juridica_Id_rpt12").data("kendoMultiSelect");
                multiselectPJ.setDataSource(lObjetoPJ);
                multiselectPJ.value([]);

                var lObjetoTI = [];
                var multiselectPV = $("#Id_Tipo_Inspector_rpt12").data("kendoComboBox");
                multiselectPV.setDataSource(lObjetoTI);
                multiselectPV.value([]);

                var lObjetoInsp = [];
                var multiselectInsp = $("#Id_Inspector_rpt12").data("kendoMultiSelect");
                multiselectInsp.setDataSource(lObjetoInsp);
                multiselectInsp.value([]);

            }

        }
    });

    $("#l_T_Genm_Giro_Id_rpt12").kendoMultiSelect({
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {

            if ($("#l_T_Genm_Giro_Id_rpt12").data("kendoMultiSelect").value().indexOf(0) >= 0) {
                this.value([0]);


            }

            if ($.trim($("#l_T_Genm_Giro_Id_rpt12").data("kendoMultiSelect").value()) != "" && $("#l_T_Genm_Giro_Id_rpt12").data("kendoMultiSelect").value() != null) {

                $.ajax({
                    datatype: 'json',
                    url: '/PlanVigilanciaRptAdmin/GetHabilAirOpePV',
                    type: 'POST',
                    contentType: "application/json",
                    data: JSON.stringify({
                        Id_Plan_Vigilancia: $.trim($("#l_T_Genm_Plan_Vigilancia_Id_rpt12").data("kendoComboBox").value()),
                        Id_Tipo_Actividad: $("#l_T_Mae_Tipo_Actividad_ds_rpt12").data("kendoComboBox").value(),
                        Id_Mes: $("#l_T_Genm_Mes_Id_rpt12").data("kendoMultiSelect").value().join(),
                        Id_Giro: $("#l_T_Genm_Giro_Id_rpt12").data("kendoMultiSelect").value().join()

                    }),
                    beforeSend: function () {
                        bloquoteObject();
                    },
                    success: function (data) {

                        if (!data.rpta) {
                            errorAddModelo("divErrorReporte12", "ulListaErrorReporte12", data.errores);
                        } else {
                            var l_T_GENM_HABILITACION = data.l_T_GENM_HABILITACION;
                            var cant = l_T_GENM_HABILITACION.length;

                            var lObjetoHab = [];
                            var multiselectHab = $("#l_T_Genm_Habilitacion_Id_rpt12").data("kendoMultiSelect");
                            multiselectHab.setDataSource(lObjetoHab);
                            multiselectHab.value([]);

                            var lObjetoPJ = [];
                            var multiselectPJ = $("#l_T_Genm_Persona_Juridica_Id_rpt12").data("kendoMultiSelect");
                            multiselectPJ.setDataSource(lObjetoPJ);
                            multiselectPJ.value([]);

                            var lObjetoTI = [];
                            var multiselectPV = $("#Id_Tipo_Inspector_rpt12").data("kendoComboBox");
                            multiselectPV.setDataSource(lObjetoTI);
                            multiselectPV.value([]);

                            var lObjetoInsp = [];
                            var multiselectInsp = $("#Id_Inspector_rpt12").data("kendoMultiSelect");
                            multiselectInsp.setDataSource(lObjetoInsp);
                            multiselectInsp.value([]);


                            lObjetoHab.push({
                                value: 0,
                                text: "TODOS"
                            });

                            $.each(l_T_GENM_HABILITACION, function (index, value) {
                                var Objeto = {
                                    value: value.ID_HABILITACION,
                                    text: value.DESCRIPCION
                                }
                                lObjetoHab.push(Objeto);
                            });
                            var multiselect = $("#l_T_Genm_Habilitacion_Id_rpt12").data("kendoMultiSelect");
                            multiselect.setDataSource(lObjetoHab);
                            multiselect.value([]);



                        }
                        desbloqObject();
                    }
                }).fail(function (jqxhr, textStatus, error) {
                    var err = textStatus + ', ' + error;
                    desbloqObject();
                });


            }
            else {

                var lObjetoHab = [];
                var multiselectHab = $("#l_T_Genm_Habilitacion_Id_rpt12").data("kendoMultiSelect");
                multiselectHab.setDataSource(lObjetoHab);
                multiselectHab.value([]);

                var lObjetoPJ = [];
                var multiselectPJ = $("#l_T_Genm_Persona_Juridica_Id_rpt12").data("kendoMultiSelect");
                multiselectPJ.setDataSource(lObjetoPJ);
                multiselectPJ.value([]);

                var lObjetoTI = [];
                var multiselectPV = $("#Id_Tipo_Inspector_rpt12").data("kendoComboBox");
                multiselectPV.setDataSource(lObjetoTI);
                multiselectPV.value([]);

                var lObjetoInsp = [];
                var multiselectInsp = $("#Id_Inspector_rpt12").data("kendoMultiSelect");
                multiselectInsp.setDataSource(lObjetoInsp);
                multiselectInsp.value([]);

            }


        }
    });

    $("#l_T_Genm_Habilitacion_Id_rpt12").kendoMultiSelect({
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function (e) {

            //console.log($("#l_T_Genm_Habilitacion_Id_rpt12").data("kendoMultiSelect").value().indexOf(0));
            if ($("#l_T_Genm_Habilitacion_Id_rpt12").data("kendoMultiSelect").value().indexOf(0) >= 0) {
                this.value([0]);
            }

            if ($.trim($("#l_T_Genm_Habilitacion_Id_rpt12").data("kendoMultiSelect").value()) != "" && $("#l_T_Genm_Habilitacion_Id_rpt12").data("kendoMultiSelect").value() != null) {

                $.ajax({
                    datatype: 'json',
                    url: '/PlanVigilanciaRptAdmin/GetJuridAirOpePV',
                    type: 'POST',
                    contentType: "application/json",
                    data: JSON.stringify({
                        Id_Plan_Vigilancia: $.trim($("#l_T_Genm_Plan_Vigilancia_Id_rpt12").data("kendoComboBox").value()),
                        Id_Tipo_Actividad: $("#l_T_Mae_Tipo_Actividad_ds_rpt12").data("kendoComboBox").value(),
                        Id_Mes: $("#l_T_Genm_Mes_Id_rpt12").data("kendoMultiSelect").value().join(),
                        Id_Giro: $("#l_T_Genm_Giro_Id_rpt12").data("kendoMultiSelect").value().join(),
                        Id_Habilitacion: $("#l_T_Genm_Habilitacion_Id_rpt12").data("kendoMultiSelect").value().join()
                    }),
                    beforeSend: function () {
                        bloquoteObject();
                    },
                    success: function (data) {

                        if (!data.rpta) {
                            errorAddModelo("divErrorReporte12", "ulListaErrorReporte12", data.errores);
                        } else {
                            var l_T_GENM_PERSONA_JURIDICA = data.l_T_GENM_PERSONA_JURIDICA;

                            var lObjetoPJ = [];
                            var multiselectPJ = $("#l_T_Genm_Persona_Juridica_Id_rpt12").data("kendoMultiSelect");
                            multiselectPJ.setDataSource(lObjetoPJ);
                            multiselectPJ.value([]);

                            var lObjetoTI = [];
                            var multiselectPV = $("#Id_Tipo_Inspector_rpt12").data("kendoComboBox");
                            multiselectPV.setDataSource(lObjetoTI);
                            multiselectPV.value([]);

                            var lObjetoInsp = [];
                            var multiselectInsp = $("#Id_Inspector_rpt12").data("kendoMultiSelect");
                            multiselectInsp.setDataSource(lObjetoInsp);
                            multiselectInsp.value([]);


                            lObjetoPJ.push({
                                value: 0,
                                text: "TODOS"
                            });

                            $.each(l_T_GENM_PERSONA_JURIDICA, function (index, value) {
                                var Objeto = {
                                    value: value.ID_PERSONA_JURIDICA,
                                    text: value.RAZON_SOCIAL
                                }
                                lObjetoPJ.push(Objeto);
                            });
                            var multiselect = $("#l_T_Genm_Persona_Juridica_Id_rpt12").data("kendoMultiSelect");
                            multiselect.setDataSource(lObjetoPJ);
                            multiselect.value([]);


                        }
                        desbloqObject();
                    }
                }).fail(function (jqxhr, textStatus, error) {
                    var err = textStatus + ', ' + error;
                    desbloqObject();
                });


            }
            else {

                var lObjetoPJ = [];
                var multiselectPJ = $("#l_T_Genm_Persona_Juridica_Id_rpt12").data("kendoMultiSelect");
                multiselectPJ.setDataSource(lObjetoPJ);
                multiselectPJ.value([]);

                var lObjetoTI = [];
                var multiselectPV = $("#Id_Tipo_Inspector_rpt12").data("kendoComboBox");
                multiselectPV.setDataSource(lObjetoTI);
                multiselectPV.value([]);

                var lObjetoInsp = [];
                var multiselectInsp = $("#Id_Inspector_rpt12").data("kendoMultiSelect");
                multiselectInsp.setDataSource(lObjetoInsp);
                multiselectInsp.value([]);

            }


        }
    });

    $("#l_T_Genm_Persona_Juridica_Id_rpt12").kendoMultiSelect({
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function (e) {
            if ($("#l_T_Genm_Persona_Juridica_Id_rpt12").data("kendoMultiSelect").value().indexOf(0) >= 0) {
                this.value([0]);

            }

            if ($.trim($("#l_T_Genm_Persona_Juridica_Id_rpt12").data("kendoMultiSelect").value()) != "" && $("#l_T_Genm_Persona_Juridica_Id_rpt12").data("kendoMultiSelect").value() != null) {

                $.ajax({
                    datatype: 'json',
                    url: '/PlanVigilanciaRptAdmin/GetTipoInspector',
                    type: 'POST',
                    contentType: "application/json",
                    data: JSON.stringify({
                        Id_Coordinacion_Tecnica: $.trim($("#l_T_Genm_Coordinacion_Tecnica_12").data("kendoComboBox").value())
                    }),
                    beforeSend: function () {
                        bloquoteObject();
                    },
                    success: function (data) {

                        if (!data.rpta) {
                            errorAddModelo("divErrorReporte12", "ulListaErrorReporte12", data.errores);
                        } else {

                            var l_T_MAE_TIPO_INSPECTOR = data.data;

                            var lObjeto = [];
                            var multiselectPV = $("#Id_Tipo_Inspector_rpt12").data("kendoComboBox");
                            multiselectPV.setDataSource(lObjeto);
                            multiselectPV.value([]);

                            var lObjetoInsp = [];
                            var multiselectInsp = $("#Id_Inspector_rpt12").data("kendoMultiSelect");
                            multiselectInsp.setDataSource(lObjetoInsp);
                            multiselectInsp.value([]);


                            $.each(l_T_MAE_TIPO_INSPECTOR, function (index, value) {
                                var Objeto = {
                                    value: value.ID_TIPO_INSPECTOR,
                                    text: value.DESC_CORTA
                                }
                                lObjeto.push(Objeto);
                            });

                            multiselect = $("#Id_Tipo_Inspector_rpt12").data("kendoComboBox");
                            multiselect.setDataSource(lObjeto);
                            multiselect.value([]);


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
                var multiselectPV = $("#Id_Tipo_Inspector_rpt12").data("kendoComboBox");
                multiselectPV.setDataSource(lObjeto);
                multiselectPV.value([]);

                var lObjetoInsp = [];
                var multiselectInsp = $("#Id_Inspector_rpt12").data("kendoMultiSelect");
                multiselectInsp.setDataSource(lObjetoInsp);
                multiselectInsp.value([]);

            }

        }
    });

    $("#Id_Tipo_Inspector_rpt12").css("width", "100%").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function (e) {

            if ($.trim($("#Id_Tipo_Inspector_rpt12").data("kendoComboBox").value()) != "" && $("#Id_Tipo_Inspector_rpt12").data("kendoComboBox").value() != null) {

                $.ajax({
                    datatype: 'json',
                    url: '/PlanVigilanciaRptAdmin/GetInspectorxTipoInspectorPV',
                    type: 'POST',
                    contentType: "application/json",
                    data: JSON.stringify({
                        Id_Plan_Vigilancia: $.trim($("#l_T_Genm_Plan_Vigilancia_Id_rpt12").data("kendoComboBox").value()),
                        Id_Tipo_Actividad: $("#l_T_Mae_Tipo_Actividad_ds_rpt12").data("kendoComboBox").value(),
                        Id_Mes: $("#l_T_Genm_Mes_Id_rpt12").data("kendoMultiSelect").value().join(),
                        Id_Giro: $("#l_T_Genm_Giro_Id_rpt12").data("kendoMultiSelect").value().join(),
                        Id_Habilitacion: $("#l_T_Genm_Habilitacion_Id_rpt12").data("kendoMultiSelect").value().join(),
                        Id_Persona_Juridica: $("#l_T_Genm_Persona_Juridica_Id_rpt12").data("kendoMultiSelect").value().join(),
                        Id_Tipo_Inspector: $.trim($("#Id_Tipo_Inspector_rpt12").data("kendoComboBox").value()),
                    }),
                    beforeSend: function () {
                        bloquoteObject();
                    },
                    success: function (data) {

                        if (!data.rpta) {
                            errorAddModelo("divErrorReporte12", "ulListaErrorReporte12", data.errores);
                        } else {

                            var l_T_Genm_Inspector = data.data;
                            var cant = l_T_Genm_Inspector.length;
                            //console.log(l_T_Genm_Inspector.length);

                            var lObjetoInsp = [];
                            var multiselectInsp = $("#Id_Inspector_rpt12").data("kendoMultiSelect");
                            multiselectInsp.setDataSource(lObjetoInsp);
                            multiselectInsp.value([]);

                            if (cant > 0) {

                                //lObjetoInsp.push({
                                //    value: 0,
                                //    text: "TODOS"
                                //});
                                $.each(l_T_Genm_Inspector, function (index, value) {
                                    var Objeto = {
                                        value: value.ID_INSPECTOR,
                                        text: value.XNOMBRECOMPLETO
                                    }
                                    lObjetoInsp.push(Objeto);
                                });

                                multiselect = $("#Id_Inspector_rpt12").data("kendoMultiSelect");
                                multiselect.setDataSource(lObjetoInsp);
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


                var lObjetoInsp = [];
                var multiselectInsp = $("#Id_Inspector_rpt12").data("kendoMultiSelect");
                multiselectInsp.setDataSource(lObjetoInsp);
                multiselectInsp.value([]);

            }

        }
    });

    $("#Id_Inspector_rpt12").kendoMultiSelect({
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function (e) {
            if ($("#Id_Inspector_rpt12").data("kendoMultiSelect").value().indexOf(0) >= 0) {
                this.value([0]);
            }

        }
    });


    /**/


    $("#btnGenerarReporte1").click(function () {
        fn_MostrarReporteAdmin1();
    });

    $("#btnExportarReporte1").click(function () {
        fn_ExportarReporteAdmin1();
    });

    $("#btnGenerarReportePVFAnual5").click(function () {
        fn_GenerarReporteGeneralRptPVAnual();
    });

    $("#btnGenerarMostrarReporte5").click(function () {
        fn_MostrarReporteGeneral5();
    });

    $("#btnGenerarMostrarReporte2").click(function () {
        fn_MostrarReporteGeneral2();
    });

    $("#btnGenerarReportePDFAnual2").click(function () {
        fn_MostrarReporteGeneral2Excel();
    });

    $("#btnGenerarMostrarReporte3").click(function () {
        fn_MostrarReporteGeneral3();
    });

    $("#btnGenerarReportePVFAnual3").click(function () {
        fn_MostrarReporteGeneral3Excel();
    });

    $("#btnGenerarMostrarReporte7").click(function () {
        fn_MostrarReporteGeneral7();
    });

    $("#btnGenerarReportePVFAnual7").click(function () {
        fn_MostrarReporteGeneral7Excel();
    });

    $("#btnGenerarMostrarReporte8").click(function () {
        fn_MostrarReporteGeneral8();
    });

    $("#btnGenerarReportePVFAnual8").click(function () {
        fn_MostrarReporteGeneral8Excel();
    });

    $("#btnGenerarMostrarReporte9").click(function () {
        fn_MostrarReporteGeneral9();
    });

    $("#btnGenerarReportePVFAnual9").click(function () {
        fn_MostrarReporteGeneral9Excel();
    });


    $("#btnGenerarReportePVFAnual10").click(function () {
        fn_GenerarReporteGeneralRptPVAnual10();
    });

    $("#btnGenerarMostrarReporte10").click(function () {
        fn_MostrarReporteGeneral10();
    });

    $("#btnGenerarReportePVFAnual11").click(function () {
        fn_GenerarReporteGeneralRptPVAnual11();
    });

    $("#btnGenerarMostrarReporte11").click(function () {
        fn_MostrarReporteGeneral11();
    });

    $("#btnGenerarMostrarReporte12").click(function () {
        fn_MostrarReporteGeneral12();
    });

    $("#btnGenerarReportePVFAnual12").click(function () {
        fn_ExportarExcel12();
    });
});

function fn_ExportarReporteAdmin1() {
    if (validaReporteAdmin11()) {
        var Id_Coordinacion_Tecnica = $.trim($("#l_T_Genm_Coordinacion_Tecnica_rpt1").data("kendoComboBox").value());
        var Id_Plan_Vigi_Anual_ds = $.trim($("#l_T_Genm_Plan_Vigilancia_Id_rpt1").data("kendoComboBox").value());
        var Id_Tipo_Actividad_Anual_ds = $.trim($("#l_T_Mae_Tipo_Actividad_ds_rpt1").data("kendoMultiSelect").value().join());
        var Id_Mes = $.trim($("#l_T_Genm_Mes_rpt1").data("kendoMultiSelect").value().join());
        var Id_Inspector = $.trim($("#l_T_Genm_Inspector_rpt1").data("kendoMultiSelect").value().join());
        var Id_Giro = $.trim($("#l_T_Genm_Giro_rpt1").data("kendoComboBox").value());
        var Id_habilitacion = $.trim($("#l_T_Genm_Habilitacion_rpt1").data("kendoMultiSelect").value().join());


        var strRuta = "/RptVigilanciaAdmin/ExportReportAdmin1?"

        strRuta += "Id_Coordinacion_Tecnica=" + Id_Coordinacion_Tecnica;
        strRuta += "&Id_Plan_Vigi_Anual_ds=" + Id_Plan_Vigi_Anual_ds;
        strRuta += "&Id_Tipo_Actividad_Anual_ds=" + Id_Tipo_Actividad_Anual_ds;
        strRuta += "&Id_Mes=" + Id_Mes;
        strRuta += "&Id_Inspector=" + Id_Inspector;
        strRuta += "&Id_Giro=" + Id_Giro;
        strRuta += "&Id_habilitacion=" + Id_habilitacion;
        //console.log(strRuta);
        window.open(strRuta);
    }
}

function fn_MostrarReporteAdmin1() {
    $("#div_Report1").html('');
    if (validaReporteAdmin11()) {
        var Id_Coordinacion_Tecnica = $.trim($("#l_T_Genm_Coordinacion_Tecnica_rpt1").data("kendoComboBox").value());
        var Id_Plan_Vigi_Anual_ds = $.trim($("#l_T_Genm_Plan_Vigilancia_Id_rpt1").data("kendoComboBox").value());
        var Id_Tipo_Actividad_Anual_ds = $.trim($("#l_T_Mae_Tipo_Actividad_ds_rpt1").data("kendoMultiSelect").value().join());
        var Id_Mes = $.trim($("#l_T_Genm_Mes_rpt1").data("kendoMultiSelect").value().join());
        var Id_Inspector = $.trim($("#l_T_Genm_Inspector_rpt1").data("kendoMultiSelect").value().join());
        var Id_Giro = $.trim($("#l_T_Genm_Giro_rpt1").data("kendoComboBox").value());
        var Id_habilitacion = $.trim($("#l_T_Genm_Habilitacion_rpt1").data("kendoMultiSelect").value().join());

        var STr_Ruta = "MostrarReportAdmin1?";

        $.ajax({
            datatype: 'json',
            url: STr_Ruta,
            type: 'POST',
            contentType: "application/json",
            data: JSON.stringify({
                Id_Coordinacion_Tecnica: Id_Coordinacion_Tecnica
                , Id_Plan_Vigi_Anual_ds: Id_Plan_Vigi_Anual_ds
                , Id_Tipo_Actividad_Anual_ds: Id_Tipo_Actividad_Anual_ds
                , Id_Mes: Id_Mes
                , Id_Inspector: Id_Inspector
                , Id_Giro: Id_Giro
                , Id_habilitacion: Id_habilitacion
            }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                //console.log(data);
                $("#div_Report1").html(data.resultado);

                desbloqObject();
            }

        }).fail(function (jqxhr, textStatus, error) {
            var err = textStatus + ', ' + error;
            desbloqObject();
        });

    }
}

function validaReporteAdmin11() {

    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($("#l_T_Genm_Coordinacion_Tecnica_rpt1").data("kendoComboBox").value() == null || $("#l_T_Genm_Coordinacion_Tecnica_rpt1").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="l_T_Genm_Coordinacion_Tecnica_rpt1_listbox"]').parents("span").addClass("valError");
        objData.push({ "l_T_Genm_Coordinacion_Tecnica_rpt1": [{ ErrorMessage: "Debe seleccionar una coordinacion tecnica" }] })
    }

    if ($("#l_T_Genm_Plan_Vigilancia_Id_rpt1").data("kendoComboBox").value() == null || $("#l_T_Genm_Plan_Vigilancia_Id_rpt1").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="l_T_Genm_Plan_Vigilancia_Id_rpt1_listbox"]').parents("span").addClass("valError");
        objData.push({ "l_T_Genm_Plan_Vigilancia_Id_rpt1": [{ ErrorMessage: "Debe seleccionar un plan de Vigilancia" }] })
    }

    if ($("#l_T_Mae_Tipo_Actividad_ds_rpt1").data("kendoMultiSelect").value() == null || $("#l_T_Mae_Tipo_Actividad_ds_rpt1").data("kendoMultiSelect").value() == "") {
        flg = false;
        $('[aria-owns="l_T_Mae_Tipo_Actividad_ds_rpt1_taglist l_T_Mae_Tipo_Actividad_ds_rpt1_listbox"]').parent("div").addClass("valError");
        objData.push({ "l_T_Mae_Tipo_Actividad_ds_rpt1": [{ ErrorMessage: "Debe seleccionar tipo inspeccion" }] })
    }

    if ($("#l_T_Genm_Mes_rpt1").data("kendoMultiSelect").value() == null || $("#l_T_Genm_Mes_rpt1").data("kendoMultiSelect").value() == "") {
        flg = false;
        $('[aria-owns="l_T_Genm_Mes_rpt1_taglist l_T_Genm_Mes_rpt1_listbox"]').parent("div").addClass("valError");
        objData.push({ "l_T_Genm_Mes_rpt1": [{ ErrorMessage: "Debe seleccionar un mes de ejecucion" }] })
    }

    if ($("#l_T_Genm_Inspector_rpt1").data("kendoMultiSelect").value() == null || $("#l_T_Genm_Inspector_rpt1").data("kendoMultiSelect").value() == "") {
        flg = false;
        $('[aria-owns="l_T_Genm_Inspector_rpt1_taglist l_T_Genm_Inspector_rpt1_listbox"]').parent("div").addClass("valError");
        objData.push({ "l_T_Genm_Inspector_rpt1": [{ ErrorMessage: "Debe seleccionar el inspector" }] })
    }
    if ($("#l_T_Genm_Giro_rpt1").data("kendoComboBox").value() == null || $("#l_T_Genm_Giro_rpt1").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="l_T_Genm_Giro_rpt1_listbox"]').parents("span").addClass("valError");
        objData.push({ "l_T_Genm_Giro_rpt1": [{ ErrorMessage: "Debe seleccionar un giro" }] })
    }

    if ($("#l_T_Genm_Habilitacion_rpt1").data("kendoMultiSelect").value() == null || $("#l_T_Genm_Habilitacion_rpt1").data("kendoMultiSelect").value() == "") {
        flg = false;
        $('[aria-owns="l_T_Genm_Habilitacion_rpt1_taglist l_T_Genm_Habilitacion_rpt1_listbox"]').parent("div").addClass("valError");
        objData.push({ "l_T_Genm_Habilitacion_rpt1": [{ ErrorMessage: "Debe seleccionar la habilitacion" }] })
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

//Reporte Plan Vigilancia Aprobar

function fn_MostrarReporteGeneral5() {

    $("#div_Report5").html('');

    if (validaReporteGeneralRptPVAnual()) {

        var planvigilancia = $("#l_T_Genm_Plan_Vigilancia_Id_rpt5").data("kendoComboBox").value();
        var mes = $("#l_T_Genm_Mes_Id_rpt5").data("kendoMultiSelect").value().join();
        var inspector = $("#Id_Inspector_rpt5").data("kendoMultiSelect").value().join();
        var giro = $("#l_T_Genm_Giro_Id_rpt5").data("kendoMultiSelect").value().join();
        var habilitacion = $("#l_T_Genm_Habilitacion_Id_rpt5").data("kendoMultiSelect").value().join();
        var estado = $("#l_T_Estado_Id_rpt5").data("kendoComboBox").value();


        $.ajax({
            datatype: 'json',
            url: '/PlanVigilanciaRptAdmin/MostrarToExcelPlanVig',
            type: 'POST',
            contentType: "application/json",
            data: JSON.stringify({
                Id_Plan_Vigilancia_DS: planvigilancia
                , Id_Mes: mes
                , Id_Inspector: inspector
                , Id_Giro: giro
                , Id_Habilitacion: habilitacion
                , Id_Estado: estado
            }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                //console.log(data);
                $("#div_Report5").html(data.resultado);

                desbloqObject();
            }

        }).fail(function (jqxhr, textStatus, error) {
            var err = textStatus + ', ' + error;
            desbloqObject();
        });


    }
}

function fn_MostrarReporteGeneral10() {

    $("#div_Report10").html('');

    if (validaReporteGeneralRptPVAnual10()) {

        var planvigilancia = $("#l_T_Genm_Plan_Vigilancia_Id_rpt10").data("kendoComboBox").value();
        var mes = $("#l_T_Genm_Mes_Id_rpt10").data("kendoMultiSelect").value().join();
        var inspector = $("#Id_Inspector_rpt10").data("kendoMultiSelect").value().join();
        var giro = $("#l_T_Genm_Giro_Id_rpt10").data("kendoMultiSelect").value().join();
        var habilitacion = $("#l_T_Genm_Habilitacion_Id_rpt10").data("kendoMultiSelect").value().join();        
        var estado = $("#l_T_Estado_Id_rpt10").data("kendoComboBox").value();
        var tipo_inspeccion = $("#l_T_Genm_Tipo_Inspeccion_rpt10").data("kendoMultiSelect").value().join();



        $.ajax({
            datatype: 'json',
            url: '/PlanVigilanciaRptAdmin/MostrarToExcelPlanVigxTipoInsp',
            type: 'POST',
            contentType: "application/json",
            data: JSON.stringify({
                Id_Plan_Vigilancia_DS: planvigilancia
                , Id_Mes: mes
                , Id_Inspector: inspector
                , Id_Giro: giro
                , Id_Habilitacion: habilitacion
                , Id_Estado: estado
                , Id_Tipo_Inspeccion: tipo_inspeccion
            }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                //console.log(data);
                $("#div_Report10").html(data.resultado);

                desbloqObject();
            }

        }).fail(function (jqxhr, textStatus, error) {
            var err = textStatus + ', ' + error;
            desbloqObject();
        });


    }
}

function fn_GenerarReporteGeneralRptPVAnual10() {
    if (validaReporteGeneralRptPVAnual10()) {
        var planvigilancia = $("#l_T_Genm_Plan_Vigilancia_Id_rpt10").data("kendoComboBox").value();
        var mes = $("#l_T_Genm_Mes_Id_rpt10").data("kendoMultiSelect").value();
        var inspector = $("#Id_Inspector_rpt10").data("kendoMultiSelect").value();
        var giro = $("#l_T_Genm_Giro_Id_rpt10").data("kendoMultiSelect").value();
        var habilitacion = $("#l_T_Genm_Habilitacion_Id_rpt10").data("kendoMultiSelect").value();
        var estado = $("#l_T_Estado_Id_rpt10").data("kendoComboBox").value();
        var tipo_inspeccion = $("#l_T_Genm_Tipo_Inspeccion_rpt10").data("kendoMultiSelect").value();




        var strRuta = "/PlanVigilanciaRptAdmin/ExportToExcelAirOpePVTipoInsp?"
        strRuta += "Id_Plan_Vigilancia_DS=" + planvigilancia;
        strRuta += "&Id_Mes=" + mes.join();
        strRuta += "&Id_Inspector=" + inspector.join();
        strRuta += "&Id_Giro=" + giro.join();
        strRuta += "&Id_Habilitacion=" + habilitacion.join();
        strRuta += "&Id_Estado=" + estado;
        strRuta += "&Id_Tipo_Inspeccion=" + tipo_inspeccion.join();
        //console.log(strRuta);
        window.open(strRuta);

    }
}

function fn_MostrarReporteGeneral7() {

    $("#div_Report7").html('');

    if (validaReporteGeneralRptPVCumplimiento()) {

        var coordinacion = $("#l_T_Genm_Coordinacion_Tecnica_7").data("kendoComboBox").value();
        var planvigilancia = $("#l_T_Genm_Plan_Vigilancia_Id_rpt7").data("kendoComboBox").value();
        var tipoactividad = $("#l_T_Mae_Tipo_Actividad_ds_rpt7").data("kendoComboBox").value();
        var mes = $("#l_T_Genm_Mes_Id_rpt7").data("kendoMultiSelect").value().join();
        var giro = $("#l_T_Genm_Giro_Id_rpt7").data("kendoMultiSelect").value().join();
        var habilitacion = $("#l_T_Genm_Habilitacion_Id_rpt7").data("kendoMultiSelect").value().join();
        var persona_juridica = $("#l_T_Genm_Persona_Juridica_Id_rpt7").data("kendoMultiSelect").value().join();
        var inspector = $("#Id_Inspector_rpt7").data("kendoMultiSelect").value().join();

        $.ajax({
            datatype: 'json',
            url: '/PlanVigilanciaRptAdmin/MostrarToExcelPVCumpliAirOpe',
            type: 'POST',
            contentType: "application/json",
            data: JSON.stringify({
                Id_Coordinacion_Tecnica: coordinacion
                , Id_Plan_Vigilancia_DS: planvigilancia
                , Id_Tipo_Actividad: tipoactividad
                , Id_Mes: mes
                , Id_Giro: giro
                , Id_Habilitacion: habilitacion
                , Id_Persona_Juridica: persona_juridica
                , Id_Inspector: inspector
                
            }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                //console.log(data);
                $("#div_Report7").html(data.resultado);

                desbloqObject();
            }

        }).fail(function (jqxhr, textStatus, error) {
            var err = textStatus + ', ' + error;
            desbloqObject();
        });


    }

}

function fn_MostrarReporteGeneral11() {

    $("#div_Report11").html('');

    if (validaReporteGeneralRptPVAnual11()) {

        var anio = $("#l_T_Mae_Ano_Idx_11").data("kendoComboBox").value();
        var coordinacion_tecnica = $("#l_T_Genm_Coordinacion_Tecnica_rpt11").data("kendoMultiSelect").value().join();
        var tipo_actividad = $("#l_T_Mae_Tipo_Actividad_ds_rpt11").data("kendoMultiSelect").value().join();
        var mes_inicio = $("#l_T_Genm_Mes_Id_Inicio_11").data("kendoComboBox").value();
        var mes_fin = $("#l_T_Genm_Mes_Id_Fin_11").data("kendoComboBox").value();
        var tipo_reporte = $("#TIPOREPORTE").val();

        $.ajax({
            datatype: 'json',
            url: '/PlanVigilanciaRptAdmin/MostrarToExcelMetaPV',
            type: 'POST',
            contentType: "application/json",
            data: JSON.stringify({
                Id_Anio: anio
                , Id_Coordinacion_Tecnica: coordinacion_tecnica
                , Id_Tipo_Actividad: tipo_actividad
                , Id_Mes_Inicio: mes_inicio
                , Id_Mes_Fin: mes_fin
                , Id_Tipo_Reporte: tipo_reporte
            }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                //console.log(data);
                $("#div_Report11").html(data.resultado);

                desbloqObject();
            }

        }).fail(function (jqxhr, textStatus, error) {
            var err = textStatus + ', ' + error;
            desbloqObject();
        });


    }
}

function fn_GenerarReporteGeneralRptPVAnual11() {
    if (validaReporteGeneralRptPVAnual11()) {
        var anio = $("#l_T_Mae_Ano_Idx_11").data("kendoComboBox").value();
        var coordinacion_tecnica = $("#l_T_Genm_Coordinacion_Tecnica_rpt11").data("kendoMultiSelect").value().join();
        var tipo_actividad = $("#l_T_Mae_Tipo_Actividad_ds_rpt11").data("kendoMultiSelect").value().join();
        var mes_inicio = $("#l_T_Genm_Mes_Id_Inicio_11").data("kendoComboBox").value();
        var mes_fin = $("#l_T_Genm_Mes_Id_Fin_11").data("kendoComboBox").value();
        var tipo_reporte = $("#TIPOREPORTE").val();

        var strRuta = "/PlanVigilanciaRptAdmin/ExportToExcelMetaPV?"
        strRuta += "Id_Anio=" + anio;
        strRuta += "&Id_Coordinacion_Tecnica=" + coordinacion_tecnica;
        strRuta += "&Id_Tipo_Actividad=" + tipo_actividad;
        strRuta += "&Id_Mes_Inicio=" + mes_inicio;
        strRuta += "&Id_Mes_Fin=" + mes_fin;
        strRuta += "&Id_Tipo_Reporte=" + tipo_reporte;
        //console.log(strRuta);
        window.open(strRuta);

    }
}

function fn_MostrarReporteGeneral7Excel() {



    if (validaReporteGeneralRptPVCumplimiento()) {

        var coordinacion = $("#l_T_Genm_Coordinacion_Tecnica_7").data("kendoComboBox").value();
        var planvigilancia = $("#l_T_Genm_Plan_Vigilancia_Id_rpt7").data("kendoComboBox").value();
        var tipoactividad = $("#l_T_Mae_Tipo_Actividad_ds_rpt7").data("kendoComboBox").value();
        var mes = $("#l_T_Genm_Mes_Id_rpt7").data("kendoMultiSelect").value().join();
        var giro = $("#l_T_Genm_Giro_Id_rpt7").data("kendoMultiSelect").value().join();
        var habilitacion = $("#l_T_Genm_Habilitacion_Id_rpt7").data("kendoMultiSelect").value().join();
        var persona_juridica = $("#l_T_Genm_Persona_Juridica_Id_rpt7").data("kendoMultiSelect").value().join();
        var inspector = $("#Id_Inspector_rpt7").data("kendoMultiSelect").value().join();

    
        var strRuta = "/PlanVigilanciaRptAdmin/ExportToExcelCumplInspAirOpe?"
        strRuta += "Id_Coordinacion_Tecnica=" + coordinacion;
        strRuta += "&Id_Plan_Vigilancia_DS=" + planvigilancia;
        strRuta += "&Id_Tipo_Actividad=" + tipoactividad;
        strRuta += "&Id_Mes=" + mes;
        strRuta += "&Id_Giro=" + giro;
        strRuta += "&Id_Habilitacion=" + habilitacion;
        strRuta += "&Id_Persona_Juridica=" + persona_juridica;
        strRuta += "&Id_Inspector=" + inspector;        
        //console.log(strRuta);
        window.open(strRuta);

    }
}

function fn_MostrarReporteGeneral8() {

    $("#div_Report8").html('');

    if (validaReporteGeneralRptPVCumplimiento8()) {

        var coordinacion = $("#l_T_Genm_Coordinacion_Tecnica_8").data("kendoComboBox").value();
        var planvigilancia = $("#l_T_Genm_Plan_Vigilancia_Id_rpt8").data("kendoComboBox").value();
        var tipo_actividad = $("#l_T_Mae_Tipo_Actividad_ds_rpt8").data("kendoComboBox").value();
        var mes = $("#l_T_Genm_Mes_Id_rpt8").data("kendoMultiSelect").value().join();
        var inspector = $("#Id_Inspector_rpt8").data("kendoMultiSelect").value().join();
        var giro = $("#l_T_Genm_Giro_Id_rpt8").data("kendoComboBox").value();
        var habilitacion = $("#l_T_Genm_Habilitacion_Id_rpt8").data("kendoMultiSelect").value().join();


        $.ajax({
            datatype: 'json',
            url: '/PlanVigilanciaRptAdmin/MostrarToExcelPVTotalizado',
            type: 'POST',
            contentType: "application/json",
            data: JSON.stringify({
                Id_Coordinacion_Tecnica: coordinacion
                , Id_Plan_Vigilancia_DS: planvigilancia
                , Id_Tipo_Actividad_DS: tipo_actividad
                , Id_Mes: mes
                , Id_Inspector: inspector
                , Id_Giro: giro
                , Id_Habilitacion: habilitacion
            }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                //console.log(data);
                $("#div_Report8").html(data.resultado);

                desbloqObject();
            }

        }).fail(function (jqxhr, textStatus, error) {
            var err = textStatus + ', ' + error;
            desbloqObject();
        });


    }

}

function fn_MostrarReporteGeneral8Excel() {


    if (validaReporteGeneralRptPVCumplimiento8()) {

        var coordinacion = $("#l_T_Genm_Coordinacion_Tecnica_8").data("kendoComboBox").value();
        var planvigilancia = $("#l_T_Genm_Plan_Vigilancia_Id_rpt8").data("kendoComboBox").value();
        var tipo_actividad = $("#l_T_Mae_Tipo_Actividad_ds_rpt8").data("kendoComboBox").value();
        var mes = $("#l_T_Genm_Mes_Id_rpt8").data("kendoMultiSelect").value().join();
        var inspector = $("#Id_Inspector_rpt8").data("kendoMultiSelect").value().join();
        var giro = $("#l_T_Genm_Giro_Id_rpt8").data("kendoComboBox").value();
        var habilitacion = $("#l_T_Genm_Habilitacion_Id_rpt8").data("kendoMultiSelect").value().join();

        var strRuta = "/PlanVigilanciaRptAdmin/ExportToExcelPVTotalAirOpe?"
        strRuta += "Id_Coordinacion_Tecnica=" + coordinacion;
        strRuta += "&Id_Plan_Vigilancia_DS=" + planvigilancia;
        strRuta += "&Id_Tipo_Actividad_DS=" + tipo_actividad;
        strRuta += "&Id_Mes=" + mes;
        strRuta += "&Id_Inspector=" + inspector;
        strRuta += "&Id_Giro=" + giro;
        strRuta += "&Id_Habilitacion=" + habilitacion;
        //console.log(strRuta);
        window.open(strRuta);

    }
}


function fn_MostrarReporteGeneral2Excel() {

    

    if (validaReporteGeneralRptPVAnual2()) {

        var Id_Coordinacion_Tecnica = $("#l_T_Genm_Coordinacion_Tecnica_2").data("kendoComboBox").value();
        var planvigilancia = $("#l_T_Genm_Plan_Vigilancia_Id_rpt2").data("kendoComboBox").value();
        var mes = $("#l_T_Genm_Mes_Id_rpt2").data("kendoMultiSelect").value().join();
        var inspector = $("#Id_Inspector_rpt2").data("kendoMultiSelect").value().join();
        var giro = $("#l_T_Genm_Giro_Id_rpt2").data("kendoMultiSelect").value().join();
        var habilitacion = $("#l_T_Genm_Habilitacion_Id_rpt2").data("kendoMultiSelect").value().join();
        var Tipo_Inspeccion = $("#l_T_Genm_Tipo_Inspeccion_rpt2").data("kendoMultiSelect").value().join();
        var estado = $("#l_T_Estado_Id_rpt2").data("kendoComboBox").value();


        var strRuta = "/PlanVigilanciaRptAdmin/ExportToExcelAirOpePV2?"
        strRuta += "Id_Coordinacion_Tecnica=" + Id_Coordinacion_Tecnica;
        strRuta += "&Id_Plan_Vigilancia_DS=" + planvigilancia;
        strRuta += "&Id_Mes=" + mes;
        strRuta += "&Id_Inspector=" + inspector;
        strRuta += "&Id_Giro=" + giro;
        strRuta += "&Id_Habilitacion=" + habilitacion;
        strRuta += "&Id_Tip_Inspeccion=" + Tipo_Inspeccion;
        strRuta += "&Id_Estado=" + estado;
        //console.log(strRuta);
        window.open(strRuta);

    }
}

function fn_MostrarReporteGeneral9() {

    $("#div_Report9").html('');

    if (validaReporteGeneralRptPVDetCumplimiento()) {

        var coordinacion = $("#l_T_Genm_Coordinacion_Tecnica_9").data("kendoComboBox").value();
        var planvigilancia = $("#l_T_Genm_Plan_Vigilancia_Id_rpt9").data("kendoComboBox").value();
        var tipoactividad = $("#l_T_Mae_Tipo_Actividad_ds_rpt9").data("kendoMultiSelect").value().join();
        var mes = $("#l_T_Genm_Mes_Id_rpt9").data("kendoMultiSelect").value().join();
        var giro = $("#l_T_Genm_Giro_Id_rpt9").data("kendoMultiSelect").value().join();
        var habilitacion = $("#l_T_Genm_Habilitacion_Id_rpt9").data("kendoMultiSelect").value().join();
        var persona_juridica = $("#l_T_Genm_Persona_Juridica_Id_rpt9").data("kendoMultiSelect").value().join();
        var inspector = $("#Id_Inspector_rpt9").data("kendoMultiSelect").value().join();

        $.ajax({
            datatype: 'json',
            url: '/PlanVigilanciaRptAdmin/MostrarToExcelPVCumpliDetAirOpeDS',
            type: 'POST',
            contentType: "application/json",
            data: JSON.stringify({
                Id_Coordinacion_Tecnica: coordinacion
                , Id_Plan_Vigilancia_DS: planvigilancia
                , Id_Tipo_Actividad: tipoactividad
                , Id_Mes: mes
                , Id_Giro: giro
                , Id_Habilitacion: habilitacion
                , Id_Persona_Juridica: persona_juridica
                , Id_Inspector: inspector

            }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                //console.log(data);
                $("#div_Report9").html(data.resultado);

                desbloqObject();
            }

        }).fail(function (jqxhr, textStatus, error) {
            var err = textStatus + ', ' + error;
            desbloqObject();
        });


    }

}

function fn_MostrarReporteGeneral9Excel() {



    if (validaReporteGeneralRptPVDetCumplimiento()) {

        var coordinacion = $("#l_T_Genm_Coordinacion_Tecnica_9").data("kendoComboBox").value();
        var planvigilancia = $("#l_T_Genm_Plan_Vigilancia_Id_rpt9").data("kendoComboBox").value();
        var tipoactividad = $("#l_T_Mae_Tipo_Actividad_ds_rpt9").data("kendoMultiSelect").value().join();
        var mes = $("#l_T_Genm_Mes_Id_rpt9").data("kendoMultiSelect").value().join();
        var giro = $("#l_T_Genm_Giro_Id_rpt9").data("kendoMultiSelect").value().join();
        var habilitacion = $("#l_T_Genm_Habilitacion_Id_rpt9").data("kendoMultiSelect").value().join();
        var persona_juridica = $("#l_T_Genm_Persona_Juridica_Id_rpt9").data("kendoMultiSelect").value().join();
        var inspector = $("#Id_Inspector_rpt9").data("kendoMultiSelect").value().join();


        var strRuta = "/PlanVigilanciaRptAdmin/ExportToExcelCumplDetAirOpeDS?"
        strRuta += "Id_Coordinacion_Tecnica=" + coordinacion;
        strRuta += "&Id_Plan_Vigilancia_DS=" + planvigilancia;
        strRuta += "&Id_Tipo_Actividad=" + tipoactividad;
        strRuta += "&Id_Mes=" + mes;
        strRuta += "&Id_Giro=" + giro;
        strRuta += "&Id_Habilitacion=" + habilitacion;
        strRuta += "&Id_Persona_Juridica=" + persona_juridica;
        strRuta += "&Id_Inspector=" + inspector;
        //console.log(strRuta);
        window.open(strRuta);

    }
}

function fn_MostrarReporteGeneral2() {

    $("#div_Report2").html('');

    if (validaReporteGeneralRptPVAnual2()) {
        var Id_Coordinacion_Tecnica = $("#l_T_Genm_Coordinacion_Tecnica_2").data("kendoComboBox").value();
        var planvigilancia = $("#l_T_Genm_Plan_Vigilancia_Id_rpt2").data("kendoComboBox").value();
        var mes = $("#l_T_Genm_Mes_Id_rpt2").data("kendoMultiSelect").value().join();
        var inspector = $("#Id_Inspector_rpt2").data("kendoMultiSelect").value().join();
        var giro = $("#l_T_Genm_Giro_Id_rpt2").data("kendoMultiSelect").value().join();
        var habilitacion = $("#l_T_Genm_Habilitacion_Id_rpt2").data("kendoMultiSelect").value().join();
        var Tipo_Inspeccion = $("#l_T_Genm_Tipo_Inspeccion_rpt2").data("kendoMultiSelect").value().join();
        var estado = $("#l_T_Estado_Id_rpt2").data("kendoComboBox").value();

        //console.log(planvigilancia);
        //console.log(mes);
        //console.log(inspector);
        //console.log(giro);
        //console.log(habilitacion);
        //console.log(Tipo_Inspeccion);
        //console.log(estado);

        
        $.ajax({
            datatype: 'json',
            url: '/PlanVigilanciaRptAdmin/MostrarToExcelPlanVig2',
            type: 'POST',
            contentType: "application/json",
            data: JSON.stringify({
                Id_Coordinacion_Tecnica: Id_Coordinacion_Tecnica
                ,Id_Plan_Vigilancia_DS: planvigilancia
                , Id_Mes: mes
                , Id_Inspector: inspector
                , Id_Giro: giro
                , Id_Habilitacion: habilitacion
                , Id_Tip_Inspeccion: Tipo_Inspeccion
                , Id_Estado: estado
            }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                //console.log(data);
                $("#div_Report2").html(data.resultado);

                desbloqObject();
            }

        }).fail(function (jqxhr, textStatus, error) {
            var err = textStatus + ', ' + error;
            desbloqObject();
        });

       
    }
}

function fn_GenerarReporteGeneralRptPVAnual() {
    if (validaReporteGeneralRptPVAnual()) {
        var planvigilancia = $("#l_T_Genm_Plan_Vigilancia_Id_rpt5").data("kendoComboBox").value();
        var mes = $("#l_T_Genm_Mes_Id_rpt5").data("kendoMultiSelect").value();
        var inspector = $("#Id_Inspector_rpt5").data("kendoMultiSelect").value();
        var giro = $("#l_T_Genm_Giro_Id_rpt5").data("kendoMultiSelect").value();
        var habilitacion = $("#l_T_Genm_Habilitacion_Id_rpt5").data("kendoMultiSelect").value();
        var estado = $("#l_T_Estado_Id_rpt5").data("kendoComboBox").value();




        var strRuta = "/PlanVigilanciaRptAdmin/ExportToExcelAirOpePV?"
        strRuta += "Id_Plan_Vigilancia_DS=" + planvigilancia;
        strRuta += "&Id_Mes=" + mes.join();
        strRuta += "&Id_Inspector=" + inspector.join();
        strRuta += "&Id_Giro=" + giro.join();
        strRuta += "&Id_Habilitacion=" + habilitacion.join();
        strRuta += "&Id_Estado=" + estado;
        //console.log(strRuta);
        window.open(strRuta);

    }
}

function fn_GenerarReporteGeneralPVCumplir() {
    if (validaReporteGeneralRptPVCumplimiento()) {
        var planvigilancia = $("#l_T_Genm_Plan_Vigilancia_Id_rpt7").data("kendoComboBox").value();
        var mes = $("#l_T_Genm_Mes_Id_rpt7").data("kendoMultiSelect").value();
        var inspector = $("#Id_Inspector_rpt7").data("kendoMultiSelect").value();
        var giro = $("#l_T_Genm_Giro_Id_rpt7").data("kendoComboBox").value();
        var habilitacion = $("#l_T_Genm_Habilitacion_Id_rpt7").data("kendoMultiSelect").value();

        var strRuta = "/PlanVigilanciaRptAdmin/ExportToExcelAirOpePVCumpli?"
        strRuta += "Id_Plan_Vigilancia_DS=" + planvigilancia;
        strRuta += "&Id_Mes=" + mes.join();
        strRuta += "&Id_Inspector=" + inspector.join();
        strRuta += "&Id_Giro=" + giro;
        strRuta += "&Id_Habilitacion=" + habilitacion.join();
        //console.log(strRuta);
        window.open(strRuta);

    }
}



function fn_MostrarReporteGeneral3() {
    $("#div_Report3").html('');
    if (validaReporteGeneralRpt3()) {

        var planvigilancia = $("#l_T_Genm_Plan_Vigilancia_Id_rpt3").data("kendoComboBox").value();
        
        $.ajax({
            datatype: 'json',
            url: '/PlanVigilanciaRptAdmin/MostrarToExcelPlanVigReprog',
            type: 'POST',
            contentType: "application/json",
            data: JSON.stringify({
                Id_Plan_Vigilancia_DS: planvigilancia
            }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                //console.log(data);
                $("#div_Report3").html(data.resultado);

                desbloqObject();
            }

        }).fail(function (jqxhr, textStatus, error) {
            var err = textStatus + ', ' + error;
            desbloqObject();
        });


    }
}

function fn_MostrarReporteGeneral3Excel() {

    if (validaReporteGeneralRpt3()) {

        var planvigilancia = $("#l_T_Genm_Plan_Vigilancia_Id_rpt3").data("kendoComboBox").value();

        var strRuta = "/PlanVigilanciaRptAdmin/ExportToExcelPlanVigReprog?"
        strRuta += "Id_Plan_Vigilancia_DS=" + planvigilancia;
        //console.log(strRuta);
        window.open(strRuta);

    }
}

//function fn_MostrarReporteGeneral12() {

//    $("#div_Report12").html('');

//    if (validaReporteGeneralRptPVCumplimiento12()) {

//        var coordinacion = $("#l_T_Genm_Coordinacion_Tecnica_12").data("kendoComboBox").value();
//        var planvigilancia = $("#l_T_Genm_Plan_Vigilancia_Id_rpt12").data("kendoComboBox").value();
//        var tipoactividad = $("#l_T_Mae_Tipo_Actividad_ds_rpt12").data("kendoComboBox").value();
//        var mes = $("#l_T_Genm_Mes_Id_rpt12").data("kendoMultiSelect").value().join();
//        var giro = $("#l_T_Genm_Giro_Id_rpt12").data("kendoMultiSelect").value().join();
//        var habilitacion = $("#l_T_Genm_Habilitacion_Id_rpt12").data("kendoMultiSelect").value().join();
//        var persona_juridica = $("#l_T_Genm_Persona_Juridica_Id_rpt12").data("kendoMultiSelect").value().join();
//        var inspector = $("#Id_Inspector_rpt12").data("kendoMultiSelect").value().join();

//        $.ajax({
//            datatype: 'json',
//            url: '/PlanVigilanciaRptAdmin/MostrarToExcelPVCumpliRegAirOpe',
//            type: 'POST',
//            contentType: "application/json",
//            data: JSON.stringify({
//                Id_Coordinacion_Tecnica: coordinacion
//                , Id_Plan_Vigilancia_DS: planvigilancia
//                , Id_Tipo_Actividad: tipoactividad
//                , Id_Mes: mes
//                , Id_Giro: giro
//                , Id_Habilitacion: habilitacion
//                , Id_Persona_Juridica: persona_juridica
//                , Id_Inspector: inspector

//            }),
//            beforeSend: function () {
//                bloquoteObject();
//            },
//            success: function (data) {
//                console.log(data);
//                $("#div_Report12").html(data.resultado);

//                desbloqObject();
//            }

//        }).fail(function (jqxhr, textStatus, error) {
//            var err = textStatus + ', ' + error;
//            desbloqObject();
//        });


//    }

//}

function fn_MostrarReporteGeneral12() {

    $("#div_Report12").html('');

    if (validaReporteGeneralRptPVCumplimiento12()) {

        var coordinacion = $("#l_T_Genm_Coordinacion_Tecnica_12").data("kendoComboBox").value();
        var planvigilancia = $("#l_T_Genm_Plan_Vigilancia_Id_rpt12").data("kendoComboBox").value();
        var tipoactividad = $("#l_T_Mae_Tipo_Actividad_ds_rpt12").data("kendoComboBox").value();
        var mes = $("#l_T_Genm_Mes_Id_rpt12").data("kendoMultiSelect").value().join();
        var giro = $("#l_T_Genm_Giro_Id_rpt12").data("kendoMultiSelect").value().join();
        var habilitacion = $("#l_T_Genm_Habilitacion_Id_rpt12").data("kendoMultiSelect").value().join();
        var persona_juridica = $("#l_T_Genm_Persona_Juridica_Id_rpt12").data("kendoMultiSelect").value().join();
        var inspector = $("#Id_Inspector_rpt12").data("kendoMultiSelect").value().join();
        var tipoinspector = $("#Id_Tipo_Inspector_rpt12").data("kendoComboBox").text();

        var inspectores = "";
        if (inspector == 0) {
            var listainspector = $('#Id_Inspector_rpt12').data('kendoMultiSelect').dataSource.view();
            $.each(listainspector, function (index, value) {
                if (value.value != 0) {
                    inspectores += value.value + ',';
                }

            });
            inspectores = inspectores.substring(0, inspectores.length - 1);

        } else {
            inspectores = $("#Id_Inspector_rpt12").data("kendoMultiSelect").value().join();
        }

        $.ajax({
            datatype: 'json',
            url: '/PlanVigilanciaRptAdmin/MostrarInspectorAirOpe',
            type: 'POST',
            contentType: "application/json",
            data: JSON.stringify({
                Id_Coordinacion_Tecnica: coordinacion
                , Id_Plan_Vigilancia_DS: planvigilancia
                , Id_Tipo_Actividad: tipoactividad
                , Id_Mes: mes
                , Id_Giro: giro
                , Id_Habilitacion: habilitacion
                , Id_Persona_Juridica: persona_juridica
                , Id_Inspector: inspectores
                , Id_Tipo_Inspector: tipoinspector

            }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                //console.log(data);
                if (!data.rpta) {
                    bootbox.alert("Error");
                } else {
                    $("#div_Report12").html(data.resultado);
                }

                desbloqObject();
            }

        }).fail(function (jqxhr, textStatus, error) {
            var err = textStatus + ', ' + error;
            console.log(err);
            desbloqObject();
        });


    }

}

function fn_ExportarExcel12() {

    if (validaReporteGeneralRptPVCumplimiento12()) {

        var coordinacion = $("#l_T_Genm_Coordinacion_Tecnica_12").data("kendoComboBox").value();
        var planvigilancia = $("#l_T_Genm_Plan_Vigilancia_Id_rpt12").data("kendoComboBox").value();
        var tipoactividad = $("#l_T_Mae_Tipo_Actividad_ds_rpt12").data("kendoComboBox").value();
        var mes = $("#l_T_Genm_Mes_Id_rpt12").data("kendoMultiSelect").value().join();
        var giro = $("#l_T_Genm_Giro_Id_rpt12").data("kendoMultiSelect").value().join();
        var habilitacion = $("#l_T_Genm_Habilitacion_Id_rpt12").data("kendoMultiSelect").value().join();
        var persona_juridica = $("#l_T_Genm_Persona_Juridica_Id_rpt12").data("kendoMultiSelect").value().join();
        var inspector = $("#Id_Inspector_rpt12").data("kendoMultiSelect").value().join();
        var tipoinspector = $("#Id_Tipo_Inspector_rpt12").data("kendoComboBox").text();

        var inspectores = "";
        if (inspector == 0) {
            var listainspector = $('#Id_Inspector_rpt12').data('kendoMultiSelect').dataSource.view();
            $.each(listainspector, function (index, value) {
                if (value.value != 0) {
                    inspectores += value.value + ',';
                }

            });
            inspectores = inspectores.substring(0, inspectores.length - 1);

        } else {
            inspectores = $("#Id_Inspector_rpt12").data("kendoMultiSelect").value().join();
        }

        var strRuta = "/PlanVigilanciaRptAdmin/ExportToExcelInspectorAirOpe?"
        strRuta += "Id_Coordinacion_Tecnica=" + coordinacion;
        strRuta += "&Id_Plan_Vigilancia_DS=" + planvigilancia;
        strRuta += "&Id_Tipo_Actividad=" + tipoactividad;
        strRuta += "&Id_Mes=" + mes;
        strRuta += "&Id_Giro=" + giro;
        strRuta += "&Id_Habilitacion=" + habilitacion;
        strRuta += "&Id_Persona_Juridica=" + persona_juridica;
        strRuta += "&Id_Inspector=" + inspectores;
        strRuta += "&Id_Tipo_Inspector=" + tipoinspector;
        //console.log(strRuta);
        window.open(strRuta);

    }
}

function validaReporteGeneralRptPVAnual2() {

    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($("#l_T_Genm_Coordinacion_Tecnica_2").data("kendoComboBox").value() == null || $("#l_T_Genm_Coordinacion_Tecnica_2").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="l_T_Genm_Coordinacion_Tecnica_2_listbox"]').parents("span").addClass("valError");
        objData.push({ "l_T_Genm_Coordinacion_Tecnica_2": [{ ErrorMessage: "Debe seleccionar la coordinación técnica" }] })
    }
    if ($("#l_T_Genm_Plan_Vigilancia_Id_rpt2").data("kendoComboBox").value() == null || $("#l_T_Genm_Plan_Vigilancia_Id_rpt2").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="l_T_Genm_Plan_Vigilancia_Id_rpt2_listbox"]').parents("span").addClass("valError");
        objData.push({ "l_T_Genm_Plan_Vigilancia_Id_rpt2": [{ ErrorMessage: "Debe seleccionar el plan de vigilancia" }] })
    }
    if ($("#l_T_Genm_Mes_Id_rpt2").data("kendoMultiSelect").value() == null || $("#l_T_Genm_Mes_Id_rpt2").data("kendoMultiSelect").value() == "") {
        flg = false;
        $('[aria-owns="l_T_Genm_Mes_Id_rpt2_taglist l_T_Genm_Mes_Id_rpt2_listbox"]').parent("div").addClass("valError");
        objData.push({ "l_T_Genm_Mes_Id_rpt2": [{ ErrorMessage: "Debe seleccionar una mes como mínimo" }] })
    }
    if ($("#Id_Inspector_rpt2").data("kendoMultiSelect").value() == null || $("#Id_Inspector_rpt2").data("kendoMultiSelect").value() == "") {
        flg = false;
        $('[aria-owns="Id_Inspector_rpt2_taglist Id_Inspector_rpt2_listbox"]').parent("div").addClass("valError");
        objData.push({ "Id_Inspector_rpt2": [{ ErrorMessage: "Debe seleccionar un inspector como mínimo" }] })
    }

    if ($("#l_T_Genm_Giro_Id_rpt2").data("kendoMultiSelect").value() == null || $("#l_T_Genm_Giro_Id_rpt2").data("kendoMultiSelect").value() == "") {
        flg = false;
        $('[aria-owns="l_T_Genm_Giro_Id_rpt2_taglist l_T_Genm_Giro_Id_rpt2_listbox"]').parent("div").addClass("valError");
        objData.push({ "l_T_Genm_Giro_Id_rpt2": [{ ErrorMessage: "Debe seleccionar Giro como mínimo" }] })
    }

    if ($("#l_T_Genm_Habilitacion_Id_rpt2").data("kendoMultiSelect").value() == null || $("#l_T_Genm_Habilitacion_Id_rpt2").data("kendoMultiSelect").value() == "") {
        flg = false;
        $('[aria-owns="l_T_Genm_Habilitacion_Id_rpt2_taglist l_T_Genm_Habilitacion_Id_rpt2_listbox"]').parent("div").addClass("valError");
        objData.push({ "l_T_Genm_Habilitacion_Id_rpt2": [{ ErrorMessage: "Debe seleccionar una habilitación como mínimo" }] })
    }

    if ($("#l_T_Genm_Tipo_Inspeccion_rpt2").data("kendoMultiSelect").value() == null || $("#l_T_Genm_Tipo_Inspeccion_rpt2").data("kendoMultiSelect").value() == "") {
        flg = false;
        $('[aria-owns="l_T_Genm_Tipo_Inspeccion_rpt2_taglist l_T_Genm_Tipo_Inspeccion_rpt2_listbox"]').parent("div").addClass("valError");
        objData.push({ "l_T_Genm_Tipo_Inspeccion_rpt2": [{ ErrorMessage: "Debe seleccionar un tipo de inspeccion" }] })
    }

    if ($("#l_T_Estado_Id_rpt2").data("kendoComboBox").value() == null || $("#l_T_Estado_Id_rpt2").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="l_T_Estado_Id_rpt2_listbox"]').parents("span").addClass("valError");
        objData.push({ "l_T_Estado_Id_rpt2": [{ ErrorMessage: "Debe seleccionar el estado" }] })
    }


    if (flg) {
        $("#divErrorReporte2").hide();
    }
    else {
        $("#divErrorReporte2").html('<strong>No se puede grabar</strong><ul id="ulListaErrorReporte2"></ul>');
        errorAddJS("divErrorReporte2", "ulListaErrorReporte2", objData)
    }

    return flg;

}
   
function validaReporteGeneralRpt3() {

    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($("#l_T_Genm_Coordinacion_Tecnica_rpt3").data("kendoComboBox").value() == null || $("#l_T_Genm_Coordinacion_Tecnica_rpt3").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="l_T_Genm_Coordinacion_Tecnica_rpt3_listbox"]').parents("span").addClass("valError");
        objData.push({ "l_T_Genm_Coordinacion_Tecnica_rpt3": [{ ErrorMessage: "Debe seleccionar la coordinación técnica" }] })
    }
    if ($("#l_T_Genm_Plan_Vigilancia_Id_rpt3").data("kendoComboBox").value() == null || $("#l_T_Genm_Plan_Vigilancia_Id_rpt3").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="l_T_Genm_Plan_Vigilancia_Id_rpt3_listbox"]').parents("span").addClass("valError");
        objData.push({ "l_T_Genm_Plan_Vigilancia_Id_rpt3": [{ ErrorMessage: "Debe seleccionar el plan de vigilancia" }] })
    }
    

    if (flg) {
        $("#divErrorReporte3").hide();
    }
    else {
        $("#divErrorReporte3").html('<strong>No se puede grabar</strong><ul id="ulListaErrorReporte3"></ul>');
        errorAddJS("divErrorReporte3", "ulListaErrorReporte3", objData)
    }

    return flg;

}

function validaReporteGeneralRptPVAnual() {

    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($("#l_T_Genm_Coordinacion_Tecnica_5").data("kendoComboBox").value() == null || $("#l_T_Genm_Coordinacion_Tecnica_5").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="l_T_Genm_Coordinacion_Tecnica_5_listbox"]').parents("span").addClass("valError");
        objData.push({ "l_T_Genm_Coordinacion_Tecnica_5": [{ ErrorMessage: "Debe seleccionar la coordinación técnica" }] })
    }
    if ($("#l_T_Genm_Plan_Vigilancia_Id_rpt5").data("kendoComboBox").value() == null || $("#l_T_Genm_Plan_Vigilancia_Id_rpt5").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="l_T_Genm_Plan_Vigilancia_Id_rpt5_listbox"]').parents("span").addClass("valError");
        objData.push({ "l_T_Genm_Plan_Vigilancia_Id_rpt5": [{ ErrorMessage: "Debe seleccionar el plan de vigilancia" }] })
    }
    if ($("#l_T_Genm_Mes_Id_rpt5").data("kendoMultiSelect").value() == null || $("#l_T_Genm_Mes_Id_rpt5").data("kendoMultiSelect").value() == "") {
        flg = false;
        $('[aria-owns="l_T_Genm_Mes_Id_rpt5_taglist l_T_Genm_Mes_Id_rpt5_listbox"]').parent("div").addClass("valError");
        objData.push({ "l_T_Genm_Mes_Id_rpt5": [{ ErrorMessage: "Debe seleccionar una mes como mínimo" }] })
    }    
    if ($("#l_T_Genm_Giro_Id_rpt5").data("kendoMultiSelect").value() == null || $("#l_T_Genm_Giro_Id_rpt5").data("kendoMultiSelect").value() == "") {
        flg = false;
        $('[aria-owns="l_T_Genm_Giro_Id_rpt5_taglist l_T_Genm_Giro_Id_rpt5_listbox"]').parent("div").addClass("valError");
        objData.push({ "l_T_Genm_Giro_Id_rpt5": [{ ErrorMessage: "Debe seleccionar un giro como mínimo" }] })
    }
    if ($("#l_T_Genm_Habilitacion_Id_rpt5").data("kendoMultiSelect").value() == null || $("#l_T_Genm_Habilitacion_Id_rpt5").data("kendoMultiSelect").value() == "") {
        flg = false;
        $('[aria-owns="l_T_Genm_Habilitacion_Id_rpt5_taglist l_T_Genm_Habilitacion_Id_rpt5_listbox"]').parent("div").addClass("valError");
        objData.push({ "l_T_Genm_Habilitacion_Id_rpt5": [{ ErrorMessage: "Debe seleccionar una habilitación como mínimo" }] })
    }
    if ($("#l_T_Estado_Id_rpt5").data("kendoComboBox").value() == null || $("#l_T_Estado_Id_rpt5").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="l_T_Estado_Id_rpt5_listbox"]').parents("span").addClass("valError");
        objData.push({ "l_T_Estado_Id_rpt5": [{ ErrorMessage: "Debe seleccionar el estado" }] })
    }
    if ($("#Id_Inspector_rpt5").data("kendoMultiSelect").value() == null || $("#Id_Inspector_rpt5").data("kendoMultiSelect").value() == "") {
        flg = false;
        $('[aria-owns="Id_Inspector_rpt5_taglist Id_Inspector_rpt5_listbox"]').parent("div").addClass("valError");
        objData.push({ "Id_Inspector_rpt5": [{ ErrorMessage: "Debe seleccionar un inspector como mínimo" }] })
    }


    if (flg) {
        $("#divErrorReporte5").hide();
    }
    else {
        $("#divErrorReporte5").html('<strong>No se puede grabar</strong><ul id="ulListaErrorReporte5"></ul>');
        errorAddJS("divErrorReporte5", "ulListaErrorReporte5", objData)
    }

    return flg;

}



function validaReporteGeneralRptPVCumplimiento() {

    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($("#l_T_Genm_Coordinacion_Tecnica_7").data("kendoComboBox").value() == null || $("#l_T_Genm_Coordinacion_Tecnica_7").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="l_T_Genm_Coordinacion_Tecnica_7_listbox"]').parents("span").addClass("valError");
        objData.push({ "l_T_Genm_Coordinacion_Tecnica_7": [{ ErrorMessage: "Debe seleccionar la coordinación técnica" }] })
    }
    if ($("#l_T_Genm_Plan_Vigilancia_Id_rpt7").data("kendoComboBox").value() == null || $("#l_T_Genm_Plan_Vigilancia_Id_rpt7").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="l_T_Genm_Plan_Vigilancia_Id_rpt7_listbox"]').parents("span").addClass("valError");
        objData.push({ "l_T_Genm_Plan_Vigilancia_Id_rpt7": [{ ErrorMessage: "Debe seleccionar el plan de vigilancia" }] })
    }
    if ($("#l_T_Mae_Tipo_Actividad_ds_rpt7").data("kendoComboBox").value() == null || $("#l_T_Mae_Tipo_Actividad_ds_rpt7").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="l_T_Mae_Tipo_Actividad_ds_rpt7_listbox"]').parents("span").addClass("valError");
        objData.push({ "l_T_Mae_Tipo_Actividad_ds_rpt7": [{ ErrorMessage: "Debe seleccionar un tipo de actividad" }] })
    }
    if ($("#l_T_Genm_Mes_Id_rpt7").data("kendoMultiSelect").value() == null || $("#l_T_Genm_Mes_Id_rpt7").data("kendoMultiSelect").value() == "") {
        flg = false;
        $('[aria-owns="l_T_Genm_Mes_Id_rpt7_taglist l_T_Genm_Mes_Id_rpt7_listbox"]').parent("div").addClass("valError");
        objData.push({ "l_T_Genm_Mes_Id_rpt7": [{ ErrorMessage: "Debe seleccionar una mes como mínimo" }] })
    }    
    if ($("#l_T_Genm_Giro_Id_rpt7").data("kendoMultiSelect").value() == null || $("#l_T_Genm_Giro_Id_rpt7").data("kendoMultiSelect").value() == "") {
        flg = false;
        $('[aria-owns="l_T_Genm_Giro_Id_rpt7_taglist l_T_Genm_Giro_Id_rpt7_listbox"]').parent("div").addClass("valError");
        objData.push({ "l_T_Genm_Giro_Id_rpt7": [{ ErrorMessage: "Debe seleccionar un giro como mínimo" }] })
    }
    if ($("#l_T_Genm_Habilitacion_Id_rpt7").data("kendoMultiSelect").value() == null || $("#l_T_Genm_Habilitacion_Id_rpt7").data("kendoMultiSelect").value() == "") {
        flg = false;
        $('[aria-owns="l_T_Genm_Habilitacion_Id_rpt7_taglist l_T_Genm_Habilitacion_Id_rpt7_listbox"]').parent("div").addClass("valError");
        objData.push({ "l_T_Genm_Habilitacion_Id_rpt7": [{ ErrorMessage: "Debe seleccionar una habilitación como mínimo" }] })
    }
    if ($("#l_T_Genm_Persona_Juridica_Id_rpt7").data("kendoMultiSelect").value() == null || $("#l_T_Genm_Persona_Juridica_Id_rpt7").data("kendoMultiSelect").value() == "") {
        flg = false;
        $('[aria-owns="l_T_Genm_Persona_Juridica_Id_rpt7_taglist l_T_Genm_Persona_Juridica_Id_rpt7_listbox"]').parent("div").addClass("valError");
        objData.push({ "l_T_Genm_Persona_Juridica_Id_rpt7": [{ ErrorMessage: "Debe seleccionar una empresa como mínimo" }] })
    }
    if ($("#Id_Inspector_rpt7").data("kendoMultiSelect").value() == null || $("#Id_Inspector_rpt7").data("kendoMultiSelect").value() == "") {
        flg = false;
        $('[aria-owns="Id_Inspector_rpt7_taglist Id_Inspector_rpt7_listbox"]').parent("div").addClass("valError");
        objData.push({ "Id_Inspector_rpt7": [{ ErrorMessage: "Debe seleccionar un inspector como mínimo" }] })
    }

    if (flg) {
        $("#divErrorReporte7").hide();
    }
    else {
        $("#divErrorReporte7").html('<strong>No se puede grabar</strong><ul id="ulListaErrorReporte7"></ul>');
        errorAddJS("divErrorReporte7", "ulListaErrorReporte7", objData)
    }

    return flg;

}

function validaReporteGeneralRptPVDetCumplimiento() {

    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($("#l_T_Genm_Coordinacion_Tecnica_9").data("kendoComboBox").value() == null || $("#l_T_Genm_Coordinacion_Tecnica_9").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="l_T_Genm_Coordinacion_Tecnica_9_listbox"]').parents("span").addClass("valError");
        objData.push({ "l_T_Genm_Coordinacion_Tecnica_9": [{ ErrorMessage: "Debe seleccionar la coordinación técnica" }] })
    }
    if ($("#l_T_Genm_Plan_Vigilancia_Id_rpt9").data("kendoComboBox").value() == null || $("#l_T_Genm_Plan_Vigilancia_Id_rpt9").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="l_T_Genm_Plan_Vigilancia_Id_rpt9_listbox"]').parents("span").addClass("valError");
        objData.push({ "l_T_Genm_Plan_Vigilancia_Id_rpt9": [{ ErrorMessage: "Debe seleccionar el plan de vigilancia" }] })
    }
    if ($("#l_T_Mae_Tipo_Actividad_ds_rpt9").data("kendoMultiSelect").value() == null || $("#l_T_Mae_Tipo_Actividad_ds_rpt9").data("kendoMultiSelect").value() == "") {
        flg = false;
        $('[aria-owns="l_T_Mae_Tipo_Actividad_ds_rpt9_taglist l_T_Mae_Tipo_Actividad_ds_rpt9_listbox"]').parent("div").addClass("valError");
        objData.push({ "l_T_Mae_Tipo_Actividad_ds_rpt9": [{ ErrorMessage: "Debe seleccionar un tipo de actividad como mínimo" }] })
    }
    if ($("#l_T_Genm_Mes_Id_rpt9").data("kendoMultiSelect").value() == null || $("#l_T_Genm_Mes_Id_rpt9").data("kendoMultiSelect").value() == "") {
        flg = false;
        $('[aria-owns="l_T_Genm_Mes_Id_rpt9_taglist l_T_Genm_Mes_Id_rpt9_listbox"]').parent("div").addClass("valError");
        objData.push({ "l_T_Genm_Mes_Id_rpt9": [{ ErrorMessage: "Debe seleccionar un mes como mínimo" }] })
    }
    if ($("#l_T_Genm_Giro_Id_rpt9").data("kendoMultiSelect").value() == null || $("#l_T_Genm_Giro_Id_rpt9").data("kendoMultiSelect").value() == "") {
        flg = false;
        $('[aria-owns="l_T_Genm_Giro_Id_rpt9_taglist l_T_Genm_Giro_Id_rpt9_listbox"]').parent("div").addClass("valError");
        objData.push({ "l_T_Genm_Giro_Id_rpt9": [{ ErrorMessage: "Debe seleccionar un giro como mínimo" }] })
    }
    if ($("#l_T_Genm_Habilitacion_Id_rpt9").data("kendoMultiSelect").value() == null || $("#l_T_Genm_Habilitacion_Id_rpt9").data("kendoMultiSelect").value() == "") {
        flg = false;
        $('[aria-owns="l_T_Genm_Habilitacion_Id_rpt9_taglist l_T_Genm_Habilitacion_Id_rpt9_listbox"]').parent("div").addClass("valError");
        objData.push({ "l_T_Genm_Habilitacion_Id_rpt9": [{ ErrorMessage: "Debe seleccionar una habilitación como mínimo" }] })
    }
    if ($("#l_T_Genm_Persona_Juridica_Id_rpt9").data("kendoMultiSelect").value() == null || $("#l_T_Genm_Persona_Juridica_Id_rpt9").data("kendoMultiSelect").value() == "") {
        flg = false;
        $('[aria-owns="l_T_Genm_Persona_Juridica_Id_rpt9_taglist l_T_Genm_Persona_Juridica_Id_rpt9_listbox"]').parent("div").addClass("valError");
        objData.push({ "l_T_Genm_Persona_Juridica_Id_rpt9": [{ ErrorMessage: "Debe seleccionar una empresa como mínimo" }] })
    }
    /*
    if ($("#Id_Inspector_rpt9").data("kendoMultiSelect").value() == null || $("#Id_Inspector_rpt9").data("kendoMultiSelect").value() == "") {
        flg = false;
        $('[aria-owns="Id_Inspector_rpt9_taglist Id_Inspector_rpt9_listbox"]').parent("div").addClass("valError");
        objData.push({ "Id_Inspector_rpt9": [{ ErrorMessage: "Debe seleccionar un inspector como mínimo" }] })
    }
    */

    if (flg) {
        $("#divErrorReporte9").hide();
    }
    else {
        $("#divErrorReporte9").html('<strong>No se puede grabar</strong><ul id="ulListaErrorReporte9"></ul>');
        errorAddJS("divErrorReporte9", "ulListaErrorReporte9", objData)
    }

    return flg;

}

function validaReporteGeneralRptPVCumplimiento8() {

    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($("#l_T_Genm_Coordinacion_Tecnica_8").data("kendoComboBox").value() == null || $("#l_T_Genm_Coordinacion_Tecnica_8").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="l_T_Genm_Coordinacion_Tecnica_8_listbox"]').parents("span").addClass("valError");
        objData.push({ "l_T_Genm_Coordinacion_Tecnica_8": [{ ErrorMessage: "Debe seleccionar la coordinación técnica" }] })
    }
    if ($("#l_T_Genm_Plan_Vigilancia_Id_rpt8").data("kendoComboBox").value() == null || $("#l_T_Genm_Plan_Vigilancia_Id_rpt8").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="l_T_Genm_Plan_Vigilancia_Id_rpt8_listbox"]').parents("span").addClass("valError");
        objData.push({ "l_T_Genm_Plan_Vigilancia_Id_rpt8": [{ ErrorMessage: "Debe seleccionar el plan de vigilancia" }] })
    }
    if ($("#l_T_Mae_Tipo_Actividad_ds_rpt8").data("kendoComboBox").value() == null || $("#l_T_Mae_Tipo_Actividad_ds_rpt8").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="l_T_Mae_Tipo_Actividad_ds_rpt8_listbox"]').parents("span").addClass("valError");
        objData.push({ "l_T_Mae_Tipo_Actividad_ds_rpt8": [{ ErrorMessage: "Debe seleccionar un tipo de actividad como mínimo" }] })
    }
    if ($("#l_T_Genm_Mes_Id_rpt8").data("kendoMultiSelect").value() == null || $("#l_T_Genm_Mes_Id_rpt8").data("kendoMultiSelect").value() == "") {
        flg = false;
        $('[aria-owns="l_T_Genm_Mes_Id_rpt8_taglist l_T_Genm_Mes_Id_rpt8_listbox"]').parent("div").addClass("valError");
        objData.push({ "l_T_Genm_Mes_Id_rpt8": [{ ErrorMessage: "Debe seleccionar una mes como mínimo" }] })
    }
    if ($("#Id_Inspector_rpt8").data("kendoMultiSelect").value() == null || $("#Id_Inspector_rpt8").data("kendoMultiSelect").value() == "") {
        flg = false;
        $('[aria-owns="Id_Inspector_rpt8_taglist Id_Inspector_rpt8_listbox"]').parent("div").addClass("valError");
        objData.push({ "Id_Inspector_rpt8": [{ ErrorMessage: "Debe seleccionar un inspector como mínimo" }] })
    }
    if ($("#l_T_Genm_Giro_Id_rpt8").data("kendoComboBox").value() == null || $("#l_T_Genm_Giro_Id_rpt8").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="l_T_Genm_Giro_Id_rpt8_listbox"]').parents("span").addClass("valError");
        objData.push({ "l_T_Genm_Giro_Id_rpt8": [{ ErrorMessage: "Debe seleccionar el mes" }] })
    }
    if ($("#l_T_Genm_Habilitacion_Id_rpt8").data("kendoMultiSelect").value() == null || $("#l_T_Genm_Habilitacion_Id_rpt8").data("kendoMultiSelect").value() == "") {
        flg = false;
        $('[aria-owns="l_T_Genm_Habilitacion_Id_rpt8_taglist l_T_Genm_Habilitacion_Id_rpt8_listbox"]').parent("div").addClass("valError");
        objData.push({ "l_T_Genm_Habilitacion_Id_rpt8": [{ ErrorMessage: "Debe seleccionar una habilitación como mínimo" }] })
    }


    if (flg) {
        $("#divErrorReporte8").hide();
    }
    else {
        $("#divErrorReporte8").html('<strong>No se puede grabar</strong><ul id="ulListaErrorReporte8"></ul>');
        errorAddJS("divErrorReporte8", "ulListaErrorReporte8", objData)
    }

    return flg;

}

function validaReporteGeneralRptPVAnual10() {

    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($("#l_T_Genm_Coordinacion_Tecnica_10").data("kendoComboBox").value() == null || $("#l_T_Genm_Coordinacion_Tecnica_10").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="l_T_Genm_Coordinacion_Tecnica_10_listbox"]').parents("span").addClass("valError");
        objData.push({ "l_T_Genm_Coordinacion_Tecnica_10": [{ ErrorMessage: "Debe seleccionar la coordinación técnica" }] })
    }
    if ($("#l_T_Genm_Plan_Vigilancia_Id_rpt10").data("kendoComboBox").value() == null || $("#l_T_Genm_Plan_Vigilancia_Id_rpt10").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="l_T_Genm_Plan_Vigilancia_Id_rpt10_listbox"]').parents("span").addClass("valError");
        objData.push({ "l_T_Genm_Plan_Vigilancia_Id_rpt10": [{ ErrorMessage: "Debe seleccionar el plan de vigilancia" }] })
    }
    if ($("#l_T_Genm_Mes_Id_rpt10").data("kendoMultiSelect").value() == null || $("#l_T_Genm_Mes_Id_rpt10").data("kendoMultiSelect").value() == "") {
        flg = false;
        $('[aria-owns="l_T_Genm_Mes_Id_rpt10_taglist l_T_Genm_Mes_Id_rpt10_listbox"]').parent("div").addClass("valError");
        objData.push({ "l_T_Genm_Mes_Id_rpt10": [{ ErrorMessage: "Debe seleccionar una mes como mínimo" }] })
    }
    if ($("#l_T_Genm_Giro_Id_rpt10").data("kendoMultiSelect").value() == null || $("#l_T_Genm_Giro_Id_rpt10").data("kendoMultiSelect").value() == "") {
        flg = false;
        $('[aria-owns="l_T_Genm_Giro_Id_rpt10_taglist l_T_Genm_Giro_Id_rpt10_listbox"]').parent("div").addClass("valError");
        objData.push({ "l_T_Genm_Giro_Id_rpt10": [{ ErrorMessage: "Debe seleccionar un giro como mínimo" }] })
    }
    if ($("#l_T_Genm_Habilitacion_Id_rpt10").data("kendoMultiSelect").value() == null || $("#l_T_Genm_Habilitacion_Id_rpt10").data("kendoMultiSelect").value() == "") {
        flg = false;
        $('[aria-owns="l_T_Genm_Habilitacion_Id_rpt10_taglist l_T_Genm_Habilitacion_Id_rpt10_listbox"]').parent("div").addClass("valError");
        objData.push({ "l_T_Genm_Habilitacion_Id_rpt10": [{ ErrorMessage: "Debe seleccionar una habilitación como mínimo" }] })
    }
    if ($("#l_T_Genm_Tipo_Inspeccion_rpt10").data("kendoMultiSelect").value() == null || $("#l_T_Genm_Tipo_Inspeccion_rpt10").data("kendoMultiSelect").value() == "") {
        flg = false;
        $('[aria-owns="l_T_Genm_Tipo_Inspeccion_rpt10_taglist l_T_Genm_Tipo_Inspeccion_rpt10_listbox"]').parent("div").addClass("valError");
        objData.push({ "l_T_Genm_Tipo_Inspeccion_rpt10": [{ ErrorMessage: "Debe seleccionar un tipo de inspección como mínimo" }] })
    }
    if ($("#l_T_Estado_Id_rpt10").data("kendoComboBox").value() == null || $("#l_T_Estado_Id_rpt10").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="l_T_Estado_Id_rpt10_listbox"]').parents("span").addClass("valError");
        objData.push({ "l_T_Estado_Id_rpt10": [{ ErrorMessage: "Debe seleccionar el estado" }] })
    }
    if ($("#Id_Inspector_rpt10").data("kendoMultiSelect").value() == null || $("#Id_Inspector_rpt10").data("kendoMultiSelect").value() == "") {
        flg = false;
        $('[aria-owns="Id_Inspector_rpt10_taglist Id_Inspector_rpt10_listbox"]').parent("div").addClass("valError");
        objData.push({ "Id_Inspector_rpt10": [{ ErrorMessage: "Debe seleccionar un inspector como mínimo" }] })
    }


    if (flg) {
        $("#divErrorReporte10").hide();
    }
    else {
        $("#divErrorReporte10").html('<strong>No se puede grabar</strong><ul id="ulListaErrorReporte10"></ul>');
        errorAddJS("divErrorReporte10", "ulListaErrorReporte10", objData)
    }

    return flg;

}

function validaReporteGeneralRptPVAnual11() {

    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($("#l_T_Mae_Ano_Idx_11").data("kendoComboBox").value() == null || $("#l_T_Mae_Ano_Idx_11").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="l_T_Mae_Ano_Idx_11_listbox"]').parents("span").addClass("valError");
        objData.push({ "l_T_Mae_Ano_Idx_11": [{ ErrorMessage: "Debe seleccionar el año" }] })
    }
    if ($("#l_T_Genm_Coordinacion_Tecnica_rpt11").data("kendoMultiSelect").value() == null || $("#l_T_Genm_Coordinacion_Tecnica_rpt11").data("kendoMultiSelect").value() == "") {
        flg = false;
        $('[aria-owns="l_T_Genm_Coordinacion_Tecnica_rpt11_taglist l_T_Genm_Coordinacion_Tecnica_rpt11_listbox"]').parent("div").addClass("valError");
        objData.push({ "l_T_Genm_Coordinacion_Tecnica_rpt11": [{ ErrorMessage: "Debe seleccionar al menos una coordinacion tecnica" }] })
    }
    if ($("#l_T_Mae_Tipo_Actividad_ds_rpt11").data("kendoMultiSelect").value() == null || $("#l_T_Mae_Tipo_Actividad_ds_rpt11").data("kendoMultiSelect").value() == "") {
        flg = false;
        $('[aria-owns="l_T_Mae_Tipo_Actividad_ds_rpt11_taglist l_T_Mae_Tipo_Actividad_ds_rpt11_listbox"]').parent("div").addClass("valError");
        objData.push({ "l_T_Mae_Tipo_Actividad_ds_rpt11": [{ ErrorMessage: "Debe seleccionar el tipo de actividad" }] })
    }
    if ($("#l_T_Genm_Mes_Id_Inicio_11").data("kendoComboBox").value() == null || $("#l_T_Genm_Mes_Id_Inicio_11").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="l_T_Genm_Mes_Id_Inicio_11_listbox"]').parents("span").addClass("valError");
        objData.push({ "l_T_Genm_Mes_Id_Inicio_11": [{ ErrorMessage: "Debe seleccionar el mes de inicio" }] })
    }
    if ($("#l_T_Genm_Mes_Id_Fin_11").data("kendoComboBox").value() == null || $("#l_T_Genm_Mes_Id_Fin_11").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="l_T_Genm_Mes_Id_Fin_11_listbox"]').parents("span").addClass("valError");
        objData.push({ "l_T_Genm_Mes_Id_Fin_11": [{ ErrorMessage: "Debe seleccionar el mes de fin" }] })
    }


    if (flg) {
        $("#divErrorReporte11").hide();
    }
    else {
        $("#divErrorReporte11").html('<strong>No se puede grabar</strong><ul id="ulListaErrorReporte11"></ul>');
        errorAddJS("divErrorReporte11", "ulListaErrorReporte11", objData)
    }

    return flg;

}

//function validaReporteGeneralRptPVCumplimiento12() {

//    $(".valError").removeClass("valError");
//    var objData = [];
//    var flg = true;

//    if ($("#l_T_Genm_Coordinacion_Tecnica_12").data("kendoComboBox").value() == null || $("#l_T_Genm_Coordinacion_Tecnica_12").data("kendoComboBox").value() == "") {
//        flg = false;
//        $('[aria-owns="l_T_Genm_Coordinacion_Tecnica_12_listbox"]').parents("span").addClass("valError");
//        objData.push({ "l_T_Genm_Coordinacion_Tecnica_12": [{ ErrorMessage: "Debe seleccionar la coordinación técnica" }] })
//    }
//    if ($("#l_T_Genm_Plan_Vigilancia_Id_rpt12").data("kendoComboBox").value() == null || $("#l_T_Genm_Plan_Vigilancia_Id_rpt12").data("kendoComboBox").value() == "") {
//        flg = false;
//        $('[aria-owns="l_T_Genm_Plan_Vigilancia_Id_rpt12_listbox"]').parents("span").addClass("valError");
//        objData.push({ "l_T_Genm_Plan_Vigilancia_Id_rpt12": [{ ErrorMessage: "Debe seleccionar el plan de vigilancia" }] })
//    }
//    if ($("#l_T_Mae_Tipo_Actividad_ds_rpt12").data("kendoComboBox").value() == null || $("#l_T_Mae_Tipo_Actividad_ds_rpt12").data("kendoComboBox").value() == "") {
//        flg = false;
//        $('[aria-owns="l_T_Mae_Tipo_Actividad_ds_rpt12_listbox"]').parents("span").addClass("valError");
//        objData.push({ "l_T_Mae_Tipo_Actividad_ds_rpt12": [{ ErrorMessage: "Debe seleccionar un tipo de actividad" }] })
//    }
//    if ($("#l_T_Genm_Mes_Id_rpt12").data("kendoMultiSelect").value() == null || $("#l_T_Genm_Mes_Id_rpt12").data("kendoMultiSelect").value() == "") {
//        flg = false;
//        $('[aria-owns="l_T_Genm_Mes_Id_rpt12_taglist l_T_Genm_Mes_Id_rpt12_listbox"]').parent("div").addClass("valError");
//        objData.push({ "l_T_Genm_Mes_Id_rpt12": [{ ErrorMessage: "Debe seleccionar una mes como mínimo" }] })
//    }
//    if ($("#l_T_Genm_Giro_Id_rpt12").data("kendoMultiSelect").value() == null || $("#l_T_Genm_Giro_Id_rpt12").data("kendoMultiSelect").value() == "") {
//        flg = false;
//        $('[aria-owns="l_T_Genm_Giro_Id_rpt12_taglist l_T_Genm_Giro_Id_rpt12_listbox"]').parent("div").addClass("valError");
//        objData.push({ "l_T_Genm_Giro_Id_rpt12": [{ ErrorMessage: "Debe seleccionar un giro como mínimo" }] })
//    }
//    if ($("#l_T_Genm_Habilitacion_Id_rpt12").data("kendoMultiSelect").value() == null || $("#l_T_Genm_Habilitacion_Id_rpt12").data("kendoMultiSelect").value() == "") {
//        flg = false;
//        $('[aria-owns="l_T_Genm_Habilitacion_Id_rpt12_taglist l_T_Genm_Habilitacion_Id_rpt12_listbox"]').parent("div").addClass("valError");
//        objData.push({ "l_T_Genm_Habilitacion_Id_rpt12": [{ ErrorMessage: "Debe seleccionar una habilitación como mínimo" }] })
//    }
//    if ($("#l_T_Genm_Persona_Juridica_Id_rpt12").data("kendoMultiSelect").value() == null || $("#l_T_Genm_Persona_Juridica_Id_rpt12").data("kendoMultiSelect").value() == "") {
//        flg = false;
//        $('[aria-owns="l_T_Genm_Persona_Juridica_Id_rpt12_taglist l_T_Genm_Persona_Juridica_Id_rpt12_listbox"]').parent("div").addClass("valError");
//        objData.push({ "l_T_Genm_Persona_Juridica_Id_rpt12": [{ ErrorMessage: "Debe seleccionar una empresa como mínimo" }] })
//    }
//    if ($("#Id_Inspector_rpt12").data("kendoMultiSelect").value() == null || $("#Id_Inspector_rpt12").data("kendoMultiSelect").value() == "") {
//        flg = false;
//        $('[aria-owns="Id_Inspector_rpt12_taglist Id_Inspector_rpt12_listbox"]').parent("div").addClass("valError");
//        objData.push({ "Id_Inspector_rpt12": [{ ErrorMessage: "Debe seleccionar un inspector como mínimo" }] })
//    }

//    if (flg) {
//        $("#divErrorReporte12").hide();
//    }
//    else {
//        $("#divErrorReporte12").html('<strong>No se puede grabar</strong><ul id="ulListaErrorReporte12"></ul>');
//        errorAddJS("divErrorReporte12", "ulListaErrorReporte12", objData)
//    }

//    return flg;

//}

function validaReporteGeneralRptPVCumplimiento12() {

    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($("#l_T_Genm_Coordinacion_Tecnica_12").data("kendoComboBox").value() == null || $("#l_T_Genm_Coordinacion_Tecnica_12").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="l_T_Genm_Coordinacion_Tecnica_12_listbox"]').parents("span").addClass("valError");
        objData.push({ "l_T_Genm_Coordinacion_Tecnica_12": [{ ErrorMessage: "Debe seleccionar la coordinación técnica" }] })
    }
    if ($("#l_T_Genm_Plan_Vigilancia_Id_rpt12").data("kendoComboBox").value() == null || $("#l_T_Genm_Plan_Vigilancia_Id_rpt12").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="l_T_Genm_Plan_Vigilancia_Id_rpt12_listbox"]').parents("span").addClass("valError");
        objData.push({ "l_T_Genm_Plan_Vigilancia_Id_rpt12": [{ ErrorMessage: "Debe seleccionar el plan de vigilancia" }] })
    }
    if ($("#l_T_Mae_Tipo_Actividad_ds_rpt12").data("kendoComboBox").value() == null || $("#l_T_Mae_Tipo_Actividad_ds_rpt12").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="l_T_Mae_Tipo_Actividad_ds_rpt12_listbox"]').parents("span").addClass("valError");
        objData.push({ "l_T_Mae_Tipo_Actividad_ds_rpt12": [{ ErrorMessage: "Debe seleccionar un tipo de actividad" }] })
    }
    if ($("#l_T_Genm_Mes_Id_rpt12").data("kendoMultiSelect").value() == null || $("#l_T_Genm_Mes_Id_rpt12").data("kendoMultiSelect").value() == "") {
        flg = false;
        $('[aria-owns="l_T_Genm_Mes_Id_rpt12_taglist l_T_Genm_Mes_Id_rpt12_listbox"]').parent("div").addClass("valError");
        objData.push({ "l_T_Genm_Mes_Id_rpt12": [{ ErrorMessage: "Debe seleccionar una mes como mínimo" }] })
    }
    if ($("#l_T_Genm_Giro_Id_rpt12").data("kendoMultiSelect").value() == null || $("#l_T_Genm_Giro_Id_rpt12").data("kendoMultiSelect").value() == "") {
        flg = false;
        $('[aria-owns="l_T_Genm_Giro_Id_rpt12_taglist l_T_Genm_Giro_Id_rpt12_listbox"]').parent("div").addClass("valError");
        objData.push({ "l_T_Genm_Giro_Id_rpt12": [{ ErrorMessage: "Debe seleccionar un giro como mínimo" }] })
    }
    if ($("#l_T_Genm_Habilitacion_Id_rpt12").data("kendoMultiSelect").value() == null || $("#l_T_Genm_Habilitacion_Id_rpt12").data("kendoMultiSelect").value() == "") {
        flg = false;
        $('[aria-owns="l_T_Genm_Habilitacion_Id_rpt12_taglist l_T_Genm_Habilitacion_Id_rpt12_listbox"]').parent("div").addClass("valError");
        objData.push({ "l_T_Genm_Habilitacion_Id_rpt12": [{ ErrorMessage: "Debe seleccionar una habilitación como mínimo" }] })
    }
    if ($("#l_T_Genm_Persona_Juridica_Id_rpt12").data("kendoMultiSelect").value() == null || $("#l_T_Genm_Persona_Juridica_Id_rpt12").data("kendoMultiSelect").value() == "") {
        flg = false;
        $('[aria-owns="l_T_Genm_Persona_Juridica_Id_rpt12_taglist l_T_Genm_Persona_Juridica_Id_rpt12_listbox"]').parent("div").addClass("valError");
        objData.push({ "l_T_Genm_Persona_Juridica_Id_rpt12": [{ ErrorMessage: "Debe seleccionar una empresa como mínimo" }] })
    }
    if ($("#Id_Tipo_Inspector_rpt12").data("kendoComboBox").value() == null || $("#Id_Tipo_Inspector_rpt12").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="Id_Tipo_Inspector_rpt12_listbox"]').parents("span").addClass("valError");
        objData.push({ "Id_Tipo_Inspector_rpt12": [{ ErrorMessage: "Debe seleccionar un tipo de inspector" }] })
    }
    if ($("#Id_Inspector_rpt12").data("kendoMultiSelect").value() == null || $("#Id_Inspector_rpt12").data("kendoMultiSelect").value() == "") {
        flg = false;
        $('[aria-owns="Id_Inspector_rpt12_taglist Id_Inspector_rpt12_listbox"]').parent("div").addClass("valError");
        objData.push({ "Id_Inspector_rpt12": [{ ErrorMessage: "Debe seleccionar un inspector como mínimo" }] })
    }

    if (flg) {
        $("#divErrorReporte12").hide();
    }
    else {
        $("#divErrorReporte12").html('<strong>No se puede grabar</strong><ul id="ulListaErrorReporte12"></ul>');
        errorAddJS("divErrorReporte12", "ulListaErrorReporte12", objData)
    }

    return flg;

}