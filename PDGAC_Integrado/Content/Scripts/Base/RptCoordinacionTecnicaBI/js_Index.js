$(document).ready(function () {

    $(window).load(function () {

       

    });

    /* 1 */

    $("#l_T_Mae_Ano_Idx_1").css("width", "100%").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            } else {
                if ($.trim($("#l_T_Mae_Ano_Idx_1").data("kendoComboBox").value()) != "" && $("#l_T_Mae_Ano_Idx_1").data("kendoComboBox").value() != null) {

                    $.ajax({
                        datatype: 'json',
                        url: '/RptCoordinacionTecnicaBI/GetCTPV',
                        type: 'POST',
                        contentType: "application/json",
                        data: JSON.stringify({
                            Id_Ano: $.trim($("#l_T_Mae_Ano_Idx_1").data("kendoComboBox").value())
                        }),
                        beforeSend: function () {
                            bloquoteObject();
                        },
                        success: function (data) {

                            if (!data.rpta) {
                                errorAddModelo("divErrorReporte1", "ulListaErrorReporte1", data.errores);
                            } else {
                                var l_T_GENM_CT = data.data;
                                var cant = l_T_GENM_CT.length;

                                var lObjetoCT = [];
                                var multiselectCT = $("#l_T_Genm_Coordinacion_Tecnica_rpt1").data("kendoMultiSelect");
                                multiselectCT.setDataSource(lObjetoCT);
                                multiselectCT.value([]);

                                var lObjetoTipoActividad = [];
                                var multiselectActividad = $("#l_T_Mae_Tipo_Actividad_ds_rpt1").data("kendoComboBox");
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

                                    multiselect = $("#l_T_Genm_Coordinacion_Tecnica_rpt1").data("kendoMultiSelect");
                                    multiselect.setDataSource(lObjetoCT);
                                    multiselect.value([]);
                                    console.log(lObjetoCT);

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
                    var multiselectCT = $("#l_T_Genm_Coordinacion_Tecnica_rpt1").data("kendoMultiSelect");
                    multiselectCT.setDataSource(lObjetoCT);
                    multiselectCT.value([]);

                    var lObjetoTipoActividad = [];
                    var multiselectActividad = $("#l_T_Mae_Tipo_Actividad_ds_rpt1").data("kendoComboBox");
                    multiselectActividad.setDataSource(lObjetoTipoActividad);
                    multiselectActividad.value([]);

                }


            }
        }
    });

    $("#l_T_Genm_Coordinacion_Tecnica_rpt1").kendoMultiSelect({
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function (e) {
            if ($("#l_T_Genm_Coordinacion_Tecnica_rpt1").data("kendoMultiSelect").value().indexOf(0) >= 0) {
                this.value([0]);
            }

            if ($.trim($("#l_T_Genm_Coordinacion_Tecnica_rpt1").data("kendoMultiSelect").value()) != "" && $("#l_T_Genm_Coordinacion_Tecnica_rpt1").data("kendoMultiSelect").value() != null) {

                $.ajax({
                    datatype: 'json',
                    url: '/RptCoordinacionTecnicaBI/GetTipoActividadPV',
                    type: 'POST',
                    contentType: "application/json",
                    data: JSON.stringify({
                        Id_Coordinacion_Tecnica: $.trim($("#l_T_Genm_Coordinacion_Tecnica_rpt1").data("kendoMultiSelect").value().join())
                    }),
                    beforeSend: function () {
                        bloquoteObject();
                    },
                    success: function (data) {

                        if (!data.rpta) {
                            errorAddModelo("divErrorReporte1", "ulListaErrorReporte1", data.errores);
                        } else {

                            var l_T_MAE_TIPO_ACTIVIDAD = data.data;
                            var cant = l_T_MAE_TIPO_ACTIVIDAD.length;
                            console.log(l_T_MAE_TIPO_ACTIVIDAD.length);

                            var lObjetoTipoActividad = [];
                            var multiselectActividad = $("#l_T_Mae_Tipo_Actividad_ds_rpt1").data("kendoComboBox");
                            multiselectActividad.setDataSource(lObjetoTipoActividad);
                            multiselectActividad.value([]);


                            if (cant > 0) {
                                var lObjeto = [];
                                lObjeto.push({
                                    value: "",
                                    text: ""
                                });
                                $.each(l_T_MAE_TIPO_ACTIVIDAD, function (index, value) {
                                    var Objeto = {
                                        value: value.XTIPO_ACTIVIDAD_DS,
                                        text: value.DESCRIPCION
                                    }
                                    lObjeto.push(Objeto);
                                });

                                multiselect = $("#l_T_Mae_Tipo_Actividad_ds_rpt1").data("kendoComboBox");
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
                var multiselectActividad = $("#l_T_Mae_Tipo_Actividad_ds_rpt1").data("kendoComboBox");
                multiselectActividad.setDataSource(lObjetoTipoActividad);
                multiselectActividad.value([]);

            }

        }
    });

    $("#l_T_Mae_Tipo_Actividad_ds_rpt1").css("width", "100%").kendoComboBox({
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

    $("#l_T_Genm_Mes_Id_Inicio").css("width", "100%").kendoComboBox({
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

    $("#l_T_Genm_Mes_Id_Fin").css("width", "100%").kendoComboBox({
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

    var anio = $("#l_T_Mae_Ano_Idx_1").data("kendoComboBox");
    anio.trigger("change");

    /* */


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
                                console.log(l_T_MAE_TIPO_ACTIVIDAD.length);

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
                            console.log(l_T_Mae_Mes.length);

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
                                console.log(lObjetoMes);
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

            console.log($("#l_T_Genm_Habilitacion_Id_rpt7").data("kendoMultiSelect").value().indexOf(0));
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
                            console.log(l_T_Genm_Inspector.length);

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


    $("#btnGenerarMostrarReporte7").click(function () {
        fn_MostrarReporteGeneral7();
    });

    $("#btnGenerarReportePVFAnual7").click(function () {
        fn_MostrarReporteGeneral7Excel();
    });

    $("#btnGenerarGraficosPVFAnual7").click(function () {
        fn_GraficosGeneral7Excel();
    });

    $("#btnGenerarGraficosPVFAnual1").click(function () {
        fn_GraficosGeneral1Excel();
    });


});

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
                console.log(data);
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
        console.log(strRuta);
        window.open(strRuta);

    }
}


function fn_GraficosGeneral7Excel() {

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
            url: '/RptCoordinacionTecnicaBI/RptBIPVAirOpe',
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
                console.log(data);

                if (!data.rpta) {
                    errorAddModelo("divErrorReporte7", "ulListaErrorReporte7", data.errores);

                } else {
                    $("#ajaxDiv7").html("<iframe src='/Content/Reporte/rptInterface.aspx?NOMREPORT=" + data.beReporte + "' style='width: 100%; height: 100vh; border: thin;'></iframe>");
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

function fn_GraficosGeneral1Excel() {

    if (validaReporteGeneralRptPVCumplimiento1()) {

        var anioplan = $("#l_T_Mae_Ano_Idx_1").data("kendoComboBox").value();
        var coordinacion = $("#l_T_Genm_Coordinacion_Tecnica_rpt1").data("kendoMultiSelect").value().join();            
        var tipoactividad = $("#l_T_Mae_Tipo_Actividad_ds_rpt1").data("kendoComboBox").value();
        var mes_inicio = $("#l_T_Genm_Mes_Id_Inicio").data("kendoComboBox").value();
        var mes_fin = $("#l_T_Genm_Mes_Id_Fin").data("kendoComboBox").value();
        
        $.ajax({
            datatype: 'json',
            url: '/RptCoordinacionTecnicaBI/RptBIPVCT',
            type: 'POST',
            contentType: "application/json",
            data: JSON.stringify({
                Id_Anio_PV: anioplan
                , Id_Coordinacion_Tecnica: coordinacion
                , Id_Tipo_Actividad: tipoactividad
                , Id_Mes_Inicio: mes_inicio
                , Id_Mes_Fin: mes_fin
            }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                console.log(data);

                if (!data.rpta) {
                    errorAddModelo("divErrorReporte7", "ulListaErrorReporte7", data.errores);

                } else {
                    $("#ajaxDiv1").html("<iframe src='/Content/Reporte/rptInterface.aspx?NOMREPORT=" + data.beReporte + "' style='width: 100%; height: 100vh; border: thin;'></iframe>");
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

function validaReporteGeneralRptPVCumplimiento1() {

    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($("#l_T_Mae_Ano_Idx_1").data("kendoComboBox").value() == null || $("#l_T_Mae_Ano_Idx_1").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="l_T_Mae_Ano_Idx_1_listbox"]').parents("span").addClass("valError");
        objData.push({ "l_T_Mae_Ano_Idx_1": [{ ErrorMessage: "Debe seleccionar el año del plan" }] })
    }
    if ($("#l_T_Genm_Coordinacion_Tecnica_rpt1").data("kendoMultiSelect").value() == null || $("#l_T_Genm_Coordinacion_Tecnica_rpt1").data("kendoMultiSelect").value() == "") {
        flg = false;
        $('[aria-owns="l_T_Genm_Coordinacion_Tecnica_rpt1_taglist l_T_Genm_Coordinacion_Tecnica_rpt1_listbox"]').parent("div").addClass("valError");
        objData.push({ "l_T_Genm_Coordinacion_Tecnica_rpt1": [{ ErrorMessage: "Debe seleccionar al menos una coordinacion tecnica" }] })
    }
    if ($("#l_T_Mae_Tipo_Actividad_ds_rpt1").data("kendoComboBox").value() == null || $("#l_T_Mae_Tipo_Actividad_ds_rpt1").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="l_T_Mae_Tipo_Actividad_ds_rpt1_listbox"]').parents("span").addClass("valError");
        objData.push({ "l_T_Mae_Tipo_Actividad_ds_rpt1": [{ ErrorMessage: "Debe seleccionar el tipo de actividad" }] })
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