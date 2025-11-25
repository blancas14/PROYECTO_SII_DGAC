$(document).ready(function () {
    $(window).load(function () {

       
        $("#l_T_Genm_Coordinacion_Tecnica_rpt1").kendoComboBox({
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
                    if ($.trim($("#l_T_Genm_Coordinacion_Tecnica_rpt1").data("kendoComboBox").value()) != "" && $("#l_T_Genm_Coordinacion_Tecnica_rpt1").data("kendoComboBox").value() != null) {
                        
                        $.ajax({
                            datatype: 'json',
                            url: '/IndiceCumplimiento/GetPlanVigilancia',
                            type: 'POST',
                            contentType: "application/json",
                            data: JSON.stringify({
                                Id_Coordinacion_Tecnica: $.trim($("#l_T_Genm_Coordinacion_Tecnica_rpt1").data("kendoComboBox").value())
                            }),
                            beforeSend: function () {
                                bloquoteObject();
                            },
                            success: function (data) {
                                $("#div_Indice_Cumplimiento").html('');

                                if (!data.rpta) {
                                    errorAddModelo("divErrorReporte1", "ulListaErrorReporte1", data.errores);
                                } else {
                                    var l_T_GENM_PLAN_VIGILANCIA_dS = data.l_T_GENM_PLAN_VIGILANCIA_dS;
                                                                        
                                    var lObjetoPV = [];
                                    var multiselectPV = $("#l_T_Genm_Plan_Vigilancia_Id_rpt1").data("kendoComboBox");
                                    multiselectPV.setDataSource(lObjetoPV);
                                    multiselectPV.value([]);

                                    var lObjetoGiro = [];
                                    var multiselectGiro = $("#l_T_Genm_Giro_Id_rpt1").data("kendoMultiSelect");
                                    multiselectGiro.setDataSource(lObjetoGiro);
                                    multiselectGiro.value([]);

                                    var lObjetoPJ = [];
                                    var multiselectPJ = $("#l_T_Genm_Persona_Juridica_Id_rpt1").data("kendoMultiSelect");
                                    multiselectPJ.setDataSource(lObjetoPJ);
                                    multiselectPJ.value([]);
                                    
                                    lObjetoPV.push({
                                        value: "",
                                        text: ""
                                    });
                                    $.each(l_T_GENM_PLAN_VIGILANCIA_dS, function (index, value) {
                                        var Objeto = {
                                            value: value.XID_PLAN_VIGILANCIA_DS,
                                            text: value.DESCRIPCION_ANO
                                        }
                                        lObjetoPV.push(Objeto);
                                    });
                                    var multiselect = $("#l_T_Genm_Plan_Vigilancia_Id_rpt1").data("kendoComboBox");
                                    multiselect.setDataSource(lObjetoPV);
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
                        
                        var lObjetoPV = [];
                        var multiselectPV = $("#l_T_Genm_Plan_Vigilancia_Id_rpt1").data("kendoComboBox");
                        multiselectPV.setDataSource(lObjetoPV);
                        multiselectPV.value([]);

                        var lObjetoGiro = [];
                        var multiselectGiro = $("#l_T_Genm_Giro_Id_rpt1").data("kendoMultiSelect");
                        multiselectGiro.setDataSource(lObjetoGiro);
                        multiselectGiro.value([]);

                        var lObjetoPJ = [];
                        var multiselectPJ = $("#l_T_Genm_Persona_Juridica_Id_rpt1").data("kendoMultiSelect");
                        multiselectPJ.setDataSource(lObjetoPJ);
                        multiselectPJ.value([]);

                    }
                }
            }
        });

        $("#l_T_Genm_Plan_Vigilancia_Id_rpt1").kendoComboBox({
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
                    if ($.trim($("#l_T_Genm_Plan_Vigilancia_Id_rpt1").data("kendoComboBox").value()) != "" && $("#l_T_Genm_Plan_Vigilancia_Id_rpt1").data("kendoComboBox").value() != null) {

                        $.ajax({
                            datatype: 'json',
                            url: '/IndiceCumplimiento/GetGiros',
                            type: 'POST',
                            contentType: "application/json",
                            data: JSON.stringify({
                                Id_Plan_Vigilancia: $.trim($("#l_T_Genm_Plan_Vigilancia_Id_rpt1").data("kendoComboBox").value())
                            }),
                            beforeSend: function () {
                                bloquoteObject();
                            },
                            success: function (data) {
                                $("#div_Indice_Cumplimiento").html('');

                                if (!data.rpta) {
                                    errorAddModelo("divErrorReporte1", "ulListaErrorReporte1", data.errores);
                                } else {
                                    var l_T_GENM_GIRO = data.l_T_GENM_GIRO;

                                    var lObjetoGiro = [];
                                    var multiselectGiro = $("#l_T_Genm_Giro_Id_rpt1").data("kendoMultiSelect");
                                    multiselectGiro.setDataSource(lObjetoGiro);
                                    multiselectGiro.value([]);

                                    var lObjetoPJ = [];
                                    var multiselectPJ = $("#l_T_Genm_Persona_Juridica_Id_rpt1").data("kendoMultiSelect");
                                    multiselectPJ.setDataSource(lObjetoPJ);
                                    multiselectPJ.value([]);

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
                                    var multiselect = $("#l_T_Genm_Giro_Id_rpt1").data("kendoMultiSelect");
                                    multiselect.setDataSource(lObjetoGiro);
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

                        var lObjetoGiro = [];
                        var multiselectGiro = $("#l_T_Genm_Giro_Id_rpt1").data("kendoMultiSelect");
                        multiselectGiro.setDataSource(lObjetoGiro);
                        multiselectGiro.value([]);

                        var lObjetoPJ = [];
                        var multiselectPJ = $("#l_T_Genm_Persona_Juridica_Id_rpt1").data("kendoMultiSelect");
                        multiselectPJ.setDataSource(lObjetoPJ);
                        multiselectPJ.value([]);

                    }
                }
            }
        });

        $("#l_T_Genm_Giro_Id_rpt1").kendoMultiSelect({
            dataTextField: "text",
            dataValueField: "value",
            filter: "contains",
            change: function () {
                $("#div_Indice_Cumplimiento").html('');

                if ($("#l_T_Genm_Giro_Id_rpt1").data("kendoMultiSelect").value().indexOf(0) >= 0) {
                    this.value([0]);


                }

                if ($.trim($("#l_T_Genm_Giro_Id_rpt1").data("kendoMultiSelect").value()) != "" && $("#l_T_Genm_Giro_Id_rpt1").data("kendoMultiSelect").value() != null) {

                    $.ajax({
                        datatype: 'json',
                        url: '/IndiceCumplimiento/GetPersonaJuridica',
                        type: 'POST',
                        contentType: "application/json",
                        data: JSON.stringify({
                            Id_Plan_Vigilancia: $.trim($("#l_T_Genm_Plan_Vigilancia_Id_rpt1").data("kendoComboBox").value()),
                            Id_Giro: $("#l_T_Genm_Giro_Id_rpt1").data("kendoMultiSelect").value().join()

                        }),
                        beforeSend: function () {
                            bloquoteObject();
                        },
                        success: function (data) {

                            if (!data.rpta) {
                                errorAddModelo("divErrorReporte1", "ulListaErrorReporte1", data.errores);
                            } else {
                                var l_T_GENM_PERSONA_JURIDICA = data.l_T_GENM_PERSONA_JURIDICA;
                                
                                var lObjetoPJ = [];
                                var multiselectPJ = $("#l_T_Genm_Persona_Juridica_Id_rpt1").data("kendoMultiSelect");
                                multiselectPJ.setDataSource(lObjetoPJ);
                                multiselectPJ.value([]);
                                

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
                                var multiselect = $("#l_T_Genm_Persona_Juridica_Id_rpt1").data("kendoMultiSelect");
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
                    var multiselectPJ = $("#l_T_Genm_Persona_Juridica_Id_rpt1").data("kendoMultiSelect");
                    multiselectPJ.setDataSource(lObjetoPJ);
                    multiselectPJ.value([]);

                }


            }
        });

        $("#l_T_Genm_Persona_Juridica_Id_rpt1").kendoMultiSelect({
            dataTextField: "text",
            dataValueField: "value",
            filter: "contains",
            change: function (e) {
                if ($("#l_T_Genm_Persona_Juridica_Id_rpt1").data("kendoMultiSelect").value().indexOf(0) >= 0) {
                    this.value([0]);
                    
                }

            }
        });

        /**/
        $("#l_T_Genm_Coordinacion_Tecnica_rpt2").kendoComboBox({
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
                    if ($.trim($("#l_T_Genm_Coordinacion_Tecnica_rpt2").data("kendoComboBox").value()) != "" && $("#l_T_Genm_Coordinacion_Tecnica_rpt2").data("kendoComboBox").value() != null) {

                        $.ajax({
                            datatype: 'json',
                            url: '/IndiceCumplimiento/GetGirosCT',
                            type: 'POST',
                            contentType: "application/json",
                            data: JSON.stringify({
                                Id_Coordinacion_Tecnica: $.trim($("#l_T_Genm_Coordinacion_Tecnica_rpt2").data("kendoComboBox").value())
                            }),
                            beforeSend: function () {
                                bloquoteObject();
                            },
                            success: function (data) {
                                $("#gridGrafico").html('');
                                $("#btnExport").hide();

                                if (!data.rpta) {
                                    errorAddModelo("divErrorReporte2", "ulListaErrorReporte2", data.errores);
                                } else {
                                    $("#gridGrafico").html("");

                                    var l_T_GENM_GIRO = data.l_T_GENM_GIRO;
                                    
                                    var lObjetoGiro = [];
                                    var multiselectGiro = $("#l_T_Genm_Giro_Id_rpt2").data("kendoComboBox");
                                    multiselectGiro.setDataSource(lObjetoGiro);
                                    multiselectGiro.value([]);

                                    var lObjetoPJ = [];
                                    var multiselectPJ = $("#l_T_Genm_Persona_Juridica_Id_rpt2").data("kendoMultiSelect");
                                    multiselectPJ.setDataSource(lObjetoPJ);
                                    multiselectPJ.value([]);

                                    lObjetoGiro.push({
                                        value: "",
                                        text: ""
                                    });
                                    $.each(l_T_GENM_GIRO, function (index, value) {
                                        var Objeto = {
                                            value: value.XGIRO,
                                            text: value.DESCRIPCION
                                        }
                                        lObjetoGiro.push(Objeto);
                                    });
                                    var multiselect = $("#l_T_Genm_Giro_Id_rpt2").data("kendoComboBox");
                                    multiselect.setDataSource(lObjetoGiro);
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

                        
                        var lObjetoGiro = [];
                        var multiselectGiro = $("#l_T_Genm_Giro_Id_rpt2").data("kendoComboBox");
                        multiselectGiro.setDataSource(lObjetoGiro);
                        multiselectGiro.value([]);

                        var lObjetoPJ = [];
                        var multiselectPJ = $("#l_T_Genm_Persona_Juridica_Id_rpt2").data("kendoMultiSelect");
                        multiselectPJ.setDataSource(lObjetoPJ);
                        multiselectPJ.value([]);

                    }
                }
            }
        });

        $("#l_T_Genm_Giro_Id_rpt2").kendoComboBox({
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
                    if ($.trim($("#l_T_Genm_Giro_Id_rpt2").data("kendoComboBox").value()) != "" && $("#l_T_Genm_Giro_Id_rpt2").data("kendoComboBox").value() != null) {

                        $.ajax({
                            datatype: 'json',
                            url: '/IndiceCumplimiento/GetGiroPJ',
                            type: 'POST',
                            contentType: "application/json",
                            data: JSON.stringify({
                                Id_Coordinacion_Tecnica: $.trim($("#l_T_Genm_Coordinacion_Tecnica_rpt2").data("kendoComboBox").value()),
                                Id_Giro: $.trim($("#l_T_Genm_Giro_Id_rpt2").data("kendoComboBox").value())
                            }),
                            beforeSend: function () {
                                bloquoteObject();
                            },
                            success: function (data) {
                                $("#gridGrafico").html('');
                                $("#btnExport").hide();

                                if (!data.rpta) {
                                    errorAddModelo("divErrorReporte2", "ulListaErrorReporte2", data.errores);
                                } else {
                                    $("#gridGrafico").html("");
                                    var l_T_GENM_PERSONA_JURIDICA = data.l_T_GENM_PERSONA_JURIDICA;

                                    var lObjetoPJ = [];
                                    var multiselectPJ = $("#l_T_Genm_Persona_Juridica_Id_rpt2").data("kendoMultiSelect");
                                    multiselectPJ.setDataSource(lObjetoPJ);
                                    multiselectPJ.value([]);

                                    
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
                                    var multiselect = $("#l_T_Genm_Persona_Juridica_Id_rpt2").data("kendoMultiSelect");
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
                        var multiselectPJ = $("#l_T_Genm_Persona_Juridica_Id_rpt2").data("kendoMultiSelect");
                        multiselectPJ.setDataSource(lObjetoPJ);
                        multiselectPJ.value([]);

                    }
                }
            }
        });

        $("#l_T_Genm_Persona_Juridica_Id_rpt2").kendoMultiSelect({
            dataTextField: "text",
            dataValueField: "value",
            filter: "contains",
            change: function (e) {
                if ($("#l_T_Genm_Persona_Juridica_Id_rpt2").data("kendoMultiSelect").value().indexOf(0) >= 0) {
                    this.value([0]);

                }

            }
        });

        $("#btnGenerarIndiceCumpl").click(function () {
            fn_Generar_Indice();
        });

        $("#btnExportarIndiceCumpl").click(function () {
            fn_Exportar_Indice();
        });

        $("#btnGenerarGrafico").click(function () {
            fn_Generar_Grafico();
        });

        $(".export-pdf").click(function () {
            $("#gridGrafico").getKendoChart().saveAsPDF();
        });

        $("#formRpt1").on("click", ".btnIdNivel", function () {
        

            var divModal = $(this).attr('data-div');
            var divContenedor = $(this).attr('data-contenedor');
            var Index = $(this).attr('data-pv') + '^'
                        + $(this).attr('data-giro') + '^'
                        + $(this).attr('data-personajuridica');
            var seccionModal = ".seccionModal";
            var seccionContenedor = ".contenedor";

            if (divModal) {
                seccionModal = "#" + divModal;
            }

            if (divContenedor) {
                seccionContenedor = "#" + divContenedor;
            }

            $.ajax({
                url: '/IndiceCumplimiento/ListarCumplimiento?Index=' + Index,
                beforeSend: function () {
                    bloquoteObject();
                },
                success: function (data) {
                    desbloqObject();
                    $(seccionModal).html(data);
                    $(seccionContenedor).modal('show');
                }
            });

        });
                

    });
});



function fn_Generar_Indice() {
    $("#div_Indice_Cumplimiento").html('');

    if (validaIndice()) {
        $.ajax({
            datatype: 'json',
            url: '/IndiceCumplimiento/GetIndiceCumplimiento',
            type: 'POST',
            contentType: "application/json",
            data: JSON.stringify({
                Id_Plan_Vigilancia: $.trim($("#l_T_Genm_Plan_Vigilancia_Id_rpt1").data("kendoComboBox").value()),
                Id_Giro: $.trim($("#l_T_Genm_Giro_Id_rpt1").data("kendoMultiSelect").value().join()),
                Id_Persona_Juridica: $.trim($("#l_T_Genm_Persona_Juridica_Id_rpt1").data("kendoMultiSelect").value().join())
            }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {

                if (!data.rpta) {
                    bootbox.alert(data.message);
                } else {
                    $("#div_Indice_Cumplimiento").html(data.Str);
                    $("#div_Indice_Cumplimiento").show();
                }
                desbloqObject();
            }
        }).fail(function (jqxhr, textStatus, error) {
            var err = textStatus + ', ' + error;
            desbloqObject();
        });
    }

}

function fn_Exportar_Indice() {

    $("#div_Indice_Cumplimiento").html('');

    if (validaIndice()) {
        var Id_Plan_Vigilancia = $("#l_T_Genm_Plan_Vigilancia_Id_rpt1").data("kendoComboBox").value();
        var Id_Giro = $("#l_T_Genm_Giro_Id_rpt1").data("kendoMultiSelect").value();
        var Id_Persona_Juridica = $("#l_T_Genm_Persona_Juridica_Id_rpt1").data("kendoMultiSelect").value();
        var flg_export = true

        var strRuta = "/IndiceCumplimiento/ExcelIndiceCumplimiento?"
        strRuta += "Id_Plan_Vigilancia=" + Id_Plan_Vigilancia;
        strRuta += "&Id_Giro=" + Id_Giro.join();
        strRuta += "&Id_Persona_Juridica=" + Id_Persona_Juridica.join();
        strRuta += "&flg_export=" + flg_export;
        window.open(strRuta);
        
    }
}

function fn_Generar_Grafico() {
    
    if (validaGrafico()) {

        $.ajax({
            datatype: 'json',
            url: '/IndiceCumplimiento/GetGrafico',
            type: 'POST',
            contentType: "application/json",
            data: JSON.stringify({
                Id_Coordinacion_Tecnica: $.trim($("#l_T_Genm_Coordinacion_Tecnica_rpt2").data("kendoComboBox").value()),
                Id_Giro: $.trim($("#l_T_Genm_Giro_Id_rpt2").data("kendoComboBox").value()),
                Id_Persona_Juridica: $.trim($("#l_T_Genm_Persona_Juridica_Id_rpt2").data("kendoMultiSelect").value().join())
            }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {

                if (!data.rpta) {
                    bootbox.alert(data.message);
                } else {
                    var grillaCumplimiento = data.l_Genm_Indice_Cumplimiento;
                    var text_giro = $("#l_T_Genm_Giro_Id_rpt2").data("kendoComboBox").text();
                    

                    gridGrafico(grillaCumplimiento, text_giro);
                    $("#btnExport").show();
                }
                desbloqObject();
            }
        }).fail(function (jqxhr, textStatus, error) {
            var err = textStatus + ', ' + error;
            desbloqObject();
        });


    }

}

function validaIndice() {

    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;
        
    if ($("#l_T_Genm_Coordinacion_Tecnica_rpt1").data("kendoComboBox").value() == null || $("#l_T_Genm_Coordinacion_Tecnica_rpt1").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="l_T_Genm_Coordinacion_Tecnica_rpt1_listbox"]').parents("span").addClass("valError");
        objData.push({ "l_T_Genm_Coordinacion_Tecnica_rpt1": [{ ErrorMessage: "Debe seleccionar la coordinación técnica" }] })
    }
    if ($("#l_T_Genm_Plan_Vigilancia_Id_rpt1").data("kendoComboBox").value() == null || $("#l_T_Genm_Plan_Vigilancia_Id_rpt1").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="l_T_Genm_Plan_Vigilancia_Id_rpt1_listbox"]').parents("span").addClass("valError");
        objData.push({ "l_T_Genm_Plan_Vigilancia_Id_rpt1": [{ ErrorMessage: "Debe seleccionar el plan de vigilancia" }] })
    }
    if ($("#l_T_Genm_Giro_Id_rpt1").data("kendoMultiSelect").value() == null || $("#l_T_Genm_Giro_Id_rpt1").data("kendoMultiSelect").value() == "") {
        flg = false;
        $('[aria-owns="l_T_Genm_Giro_Id_rpt1_taglist l_T_Genm_Giro_Id_rpt1_listbox"]').parent("div").addClass("valError");
        objData.push({ "l_T_Genm_Giro_Id_rpt1": [{ ErrorMessage: "Debe seleccionar un giro como mínimo" }] })
    }
    if ($("#l_T_Genm_Persona_Juridica_Id_rpt1").data("kendoMultiSelect").value() == null || $("#l_T_Genm_Persona_Juridica_Id_rpt1").data("kendoMultiSelect").value() == "") {
        flg = false;
        $('[aria-owns="l_T_Genm_Persona_Juridica_Id_rpt1_taglist l_T_Genm_Persona_Juridica_Id_rpt1_listbox"]').parent("div").addClass("valError");
        objData.push({ "l_T_Genm_Persona_Juridica_Id_rpt1": [{ ErrorMessage: "Debe seleccionar una razón social como mínimo" }] })
    }


    if (flg) {
        $("#divErrorReporte1").hide();
    }
    else {
        $("#divErrorReporte1").html('<strong>Por favor:</strong><ul id="ulListaErrorReporte1"></ul>');
        errorAddJS("divErrorReporte1", "ulListaErrorReporte1", objData)
    }

    return flg;

}

function validaGrafico() {

    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($("#l_T_Genm_Coordinacion_Tecnica_rpt2").data("kendoComboBox").value() == null || $("#l_T_Genm_Coordinacion_Tecnica_rpt2").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="l_T_Genm_Coordinacion_Tecnica_rpt2_listbox"]').parents("span").addClass("valError");
        objData.push({ "l_T_Genm_Coordinacion_Tecnica_rpt2": [{ ErrorMessage: "Debe seleccionar la coordinación técnica" }] })
    }
    if ($("#l_T_Genm_Giro_Id_rpt2").data("kendoComboBox").value() == null || $("#l_T_Genm_Giro_Id_rpt2").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="l_T_Genm_Giro_Id_rpt2_listbox"]').parents("span").addClass("valError");
        objData.push({ "l_T_Genm_Giro_Id_rpt2": [{ ErrorMessage: "Debe seleccionar el giro" }] })
    }
    if ($("#l_T_Genm_Persona_Juridica_Id_rpt2").data("kendoMultiSelect").value() == null || $("#l_T_Genm_Persona_Juridica_Id_rpt2").data("kendoMultiSelect").value() == "") {
        flg = false;
        $('[aria-owns="l_T_Genm_Persona_Juridica_Id_rpt2_taglist l_T_Genm_Persona_Juridica_Id_rpt2_listbox"]').parent("div").addClass("valError");
        objData.push({ "l_T_Genm_Persona_Juridica_Id_rpt2": [{ ErrorMessage: "Debe seleccionar una razón social como mínimo" }] })
    }


    if (flg) {
        $("#divErrorReporte2").hide();
    }
    else {
        
        $("#gridGrafico").html('');
        $("#btnExport").hide();

        $("#divErrorReporte2").html('<strong>Por favor:</strong><ul id="ulListaErrorReporte2"></ul>');
        errorAddJS("divErrorReporte2", "ulListaErrorReporte2", objData)
    }

    return flg;

}


//Funcion grilla motor
function gridGrafico(dataCumplimiento, text_giro) {
    //console.log(dataCumplimiento);

    $("#gridGrafico").html("");
    
    $("#gridGrafico").kendoChart({
        //theme: "Bootstrap (v3)",
        title: {
            text: "ÍNDICE DE CUMPLIMIENTO - " + text_giro,
            color: "#000000"
        },
        legend: {
            position: "bottom"
        },
        dataSource: {
            data: dataCumplimiento,
            group: {
                field: "RAZON_SOCIAL"
            },
            sort: {
                field: "DES_ANO",
                dir: "asc"
            }
        },
        series: [{
            type: "line",
            field: "INDICE_CUMPLE",
            categoryField: "DES_ANO"
        }],       
        tooltip: {
            visible: true,
            template: "${category}  - ${dataItem.RAZON_SOCIAL} - ${value}"
        }
    });


    

}

