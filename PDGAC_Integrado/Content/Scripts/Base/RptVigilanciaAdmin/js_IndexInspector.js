$(document).ready(function () {

    $(window).load(function () {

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
                        //url: '/PlanVigilanciaRptAdmin/GetPlanVigilancia',
                        url: '/RptVigilanciaAdmin/GetPlanVigilanciaInspetor',
                        type: 'POST',
                        contentType: "application/json",
                        data: JSON.stringify({
                            Id_Coordinacion_Tecnica: $.trim($("#l_T_Genm_Coordinacion_Tecnica_rpt1").data("kendoComboBox").value())
                            , Id_id_Inspector: $("#XID_INSPECTOR").val()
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

                else {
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
                        //url: '/RptVigilanciaAdmin/GetTipoActividad',
                        url: '/RptVigilanciaAdmin/GetTipoActividadInspector',
                        type: 'POST',
                        contentType: "application/json",
                        data: JSON.stringify({
                            Id_Coordinacion_Tecnica: $.trim($("#l_T_Genm_Coordinacion_Tecnica_rpt1").data("kendoComboBox").value())
                            , Id_Plan_Vigi_Anual_ds: $.trim($("#l_T_Genm_Plan_Vigilancia_Id_rpt1").data("kendoComboBox").value())
                            , Id_id_Inspector: $("#XID_INSPECTOR").val()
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

            //Habilitacion
            var lObjetoHabilitacion = [];
            var multiselecthabilitacion = $("#l_T_Genm_Habilitacion_rpt1").data("kendoMultiSelect");
            multiselecthabilitacion.setDataSource(lObjetoHabilitacion);
            multiselecthabilitacion.value([]);

            if ($("#l_T_Mae_Tipo_Actividad_ds_rpt1").data("kendoMultiSelect").value().indexOf(0) >= 0) {
                this.value([0]);
            }

            if ($("#l_T_Mae_Tipo_Actividad_ds_rpt1").data("kendoMultiSelect").value().length > 0) {
                //console.log('manuel');

                $.ajax({
                    datatype: 'json',
                    url: '/RptVigilanciaAdmin/GetMesActividadInspector',
                    type: 'POST',
                    contentType: "application/json",
                    data: JSON.stringify({
                        Id_Coordinacion_Tecnica: $.trim($("#l_T_Genm_Coordinacion_Tecnica_rpt1").data("kendoComboBox").value())
                        , Id_Plan_Vigi_Anual_ds: $.trim($("#l_T_Genm_Plan_Vigilancia_Id_rpt1").data("kendoComboBox").value())
                        , Id_Tipo_Actividad_Anual_ds: $.trim($("#l_T_Mae_Tipo_Actividad_ds_rpt1").data("kendoMultiSelect").value().join())
                        , Id_id_Inspector: $("#XID_INSPECTOR").val()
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
        change: function (e) {

            $("#div_Report1").html('');

            if ($("#l_T_Genm_Mes_rpt1").data("kendoMultiSelect").value().indexOf(0) >= 0) {
                this.value([0]);
            }

            if ($("#l_T_Genm_Mes_rpt1").data("kendoMultiSelect").value().length > 0) {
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
                        , Id_Inspector: $("#XID_INSPECTOR").val()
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
                            , Id_Inspector: $("#XID_INSPECTOR").val()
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
        change: function (e) {

            $("#div_Report1").html('');

            //console.log($("#l_T_Genm_Habilitacion_rpt1").data("kendoMultiSelect").value().indexOf(0));
            if ($("#l_T_Genm_Habilitacion_rpt1").data("kendoMultiSelect").value().indexOf(0) >= 0) {
                this.value([0]);
            }
        }
    });



    $("#btnGenerarReporte1").click(function () {
        fn_MostrarReporteAdmin1();
    });

    $("#btnExportarReporte1").click(function () {
        fn_ExportarReporteAdmin1();
    });

    $("#btnGenerarReportePVFAnual5Insp").click(function () {
        fn_GenerarReporteGeneralRptPVAnual();
    });

    $("#btnGenerarMostrarReporte5Insp").click(function () {
        fn_MostrarReporteGeneral5();
    });

    $("#btnGenerarMostrarReporte7").click(function () {
        fn_MostrarReporteGeneral7();
    });

    $("#btnGenerarReportePVFAnual7").click(function () {
        fn_MostrarReporteGeneral7Excel();
    });

    $("#btnGenerarMostrarReporte12").click(function () {
        fn_MostrarReporteGeneral12();
    });

    $("#btnGenerarReportePVFAnual12").click(function () {
        fn_ExportarExcel12();
    });

    /*5*/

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
                if ($.trim($("#l_T_Genm_Coordinacion_Tecnica_5").data("kendoComboBox").value()) != "" && $("#l_T_Genm_Coordinacion_Tecnica_5").data("kendoComboBox").value() != null) {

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

                if ($.trim($("#l_T_Genm_Plan_Vigilancia_Id_rpt5").data("kendoComboBox").value()) != "" && $("#l_T_Genm_Plan_Vigilancia_Id_rpt5").data("kendoComboBox").value() != null) {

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

            if ($.trim($("#l_T_Genm_Mes_Id_rpt5").data("kendoMultiSelect").value()) != "" && $("#l_T_Genm_Mes_Id_rpt5").data("kendoMultiSelect").value() != null) {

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

            if ($.trim($("#l_T_Genm_Giro_Id_rpt5").data("kendoMultiSelect").value()) != "" && $("#l_T_Genm_Giro_Id_rpt5").data("kendoMultiSelect").value() != null) {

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

            if ($.trim($("#l_T_Genm_Habilitacion_Id_rpt5").data("kendoMultiSelect").value()) != "" && $("#l_T_Genm_Habilitacion_Id_rpt5").data("kendoMultiSelect").value() != null) {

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
                if ($.trim($("#l_T_Estado_Id_rpt5").data("kendoComboBox").value()) != "" && $("#l_T_Estado_Id_rpt5").data("kendoComboBox").value() != null) {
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
                else {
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

    /**/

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

            if ($.trim($("#l_T_Genm_Giro_Id_rpt7").data("kendoMultiSelect").value()) != "" && $("#l_T_Genm_Giro_Id_rpt7").data("kendoMultiSelect").value() != null) {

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

            if ($.trim($("#l_T_Genm_Persona_Juridica_Id_rpt7").data("kendoMultiSelect").value()) != "" && $("#l_T_Genm_Persona_Juridica_Id_rpt7").data("kendoMultiSelect").value() != null) {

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
                var multiselectInsp = $("#Id_Inspector_rpt3").data("kendoMultiSelect");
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
    /*12*/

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

});

function fn_ExportarReporteAdmin1() {
    if (validaReporteAdmin11()) {
        var Id_Coordinacion_Tecnica = $.trim($("#l_T_Genm_Coordinacion_Tecnica_rpt1").data("kendoComboBox").value());
        var Id_Plan_Vigi_Anual_ds = $.trim($("#l_T_Genm_Plan_Vigilancia_Id_rpt1").data("kendoComboBox").value());
        var Id_Tipo_Actividad_Anual_ds = $.trim($("#l_T_Mae_Tipo_Actividad_ds_rpt1").data("kendoMultiSelect").value().join());
        var Id_Mes = $.trim($("#l_T_Genm_Mes_rpt1").data("kendoMultiSelect").value().join());
        var Id_Inspector = $("#XID_INSPECTOR").val();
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
        var Id_Inspector = $("#XID_INSPECTOR").val();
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
        if (inspector == 0)
        {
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