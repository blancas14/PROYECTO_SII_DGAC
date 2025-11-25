$(document).ready(function () {

    $("#l_T_Genm_Coordinacion_Tecnica_Id").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            } else {
                if ($.trim($("#l_T_Genm_Coordinacion_Tecnica_Id").data("kendoComboBox").value()) != "" && $("#l_T_Genm_Coordinacion_Tecnica_Id").data("kendoComboBox").value() != null)
                {
                    $.ajax({
                        datatype: 'json',
                        url: '/PlanVigilanciaRptAdmin/GetPlanVigilancia',
                        type: 'POST',
                        contentType: "application/json",
                        data: JSON.stringify({
                            Id_Coordinacion_Tecnica: $.trim($("#l_T_Genm_Coordinacion_Tecnica_Id").data("kendoComboBox").value())
                        }),
                        beforeSend: function () {
                            bloquoteObject();
                        },
                        success: function (data) {

                            if (!data.rpta) {
                                errorAddModelo("divErrorReporte1", "ulListaErrorReporte1", data.errores);
                            } else {
                                var l_T_GENM_PLAN_VIGILANCIA_dS = data.l_T_GENM_PLAN_VIGILANCIA_dS;
                                
                                var lPV = [];
                                var multiselect = $("#l_T_Genm_Plan_Vigilancia_Id").data("kendoComboBox");
                                multiselect.setDataSource(lPV);
                                multiselect.value([]);

                                var lPJ = [];
                                var multiselect = $("#l_T_Genm_Persona_Juridica_Id_String").data("kendoMultiSelect");
                                multiselect.setDataSource(lPJ);
                                multiselect.value([]);
                 
                                lPV.push({
                                    value: "",
                                    text: "[SELECCIONE]"
                                });
                                $.each(l_T_GENM_PLAN_VIGILANCIA_dS, function (index, value) {
                                    var Objeto = {
                                        value: value.XID_PLAN_VIGILANCIA_DS,
                                        text: value.DESCRIPCION_ANO
                                    }
                                    lPV.push(Objeto);
                                });
                                var multiselect = $("#l_T_Genm_Plan_Vigilancia_Id").data("kendoComboBox");
                                multiselect.setDataSource(lPV);
                                multiselect.value([]);
                            }
                            desbloqObject();
                        }
                    }).fail(function (jqxhr, textStatus, error) {
                        var err = textStatus + ', ' + error;
                        desbloqObject();
                    });

                } else {
                    var lPV = [];
                    var multiselect = $("#l_T_Genm_Plan_Vigilancia_Id").data("kendoComboBox");
                    multiselect.setDataSource(lPV);
                    multiselect.value([]);

                    var lPJ = [];
                    var multiselect = $("#l_T_Genm_Persona_Juridica_Id_String").data("kendoMultiSelect");
                    multiselect.setDataSource(lPJ);
                    multiselect.value([]);
                }


            }
        }
    });

    $("#l_T_Genm_Plan_Vigilancia_Id").kendoComboBox({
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

                if ($.trim($("#l_T_Genm_Plan_Vigilancia_Id").data("kendoComboBox").value()) != "" && $("#l_T_Genm_Plan_Vigilancia_Id").data("kendoComboBox").value() != null) {
                    $.ajax({
                        datatype: 'json',
                        url: '/PlanVigilanciaRptAdmin/GetPersonaJuridicaCT',
                        type: 'POST',
                        contentType: "application/json",
                        data: JSON.stringify({
                            Id_Coordinacion_Tecnica: $.trim($("#l_T_Genm_Coordinacion_Tecnica_Id").data("kendoComboBox").value()),
                            Id_Plan_Vigilancia_DS: $.trim($("#l_T_Genm_Plan_Vigilancia_Id").data("kendoComboBox").value())
                        }),
                        beforeSend: function () {
                            bloquoteObject();
                        },
                        success: function (data) {

                            if (!data.rpta) {
                                errorAddModelo("divErrorReporte1", "ulListaErrorReporte1", data.errores);
                            } else {
                                var l_T_Genm_Persona_Juridica = data.l_T_Genm_Persona_Juridica;
                                console.log(l_T_Genm_Persona_Juridica);
                                var lPJ = [];
                                var multiselect = $("#l_T_Genm_Persona_Juridica_Id_String").data("kendoMultiSelect");
                                multiselect.setDataSource(lPJ);
                                multiselect.value([]);

                                /*lPV.push({
                                    value: "",
                                    text: "[SELECCIONE]"
                                });*/
                                $.each(l_T_Genm_Persona_Juridica, function (index, value) {
                                    var Objeto = {
                                        value: value.XPERSONAJURIDICA,
                                        text: value.RAZON_SOCIAL
                                    }
                                    lPJ.push(Objeto);
                                });
                                var multiselect = $("#l_T_Genm_Persona_Juridica_Id_String").data("kendoMultiSelect");
                                multiselect.setDataSource(lPJ);
                                multiselect.value([]);
                            }
                            desbloqObject();
                        }
                    }).fail(function (jqxhr, textStatus, error) {
                        var err = textStatus + ', ' + error;
                        desbloqObject();
                    });

                } else {
                    var lPJ = [];
                    var multiselect = $("#l_T_Genm_Persona_Juridica_Id_String").data("kendoMultiSelect");
                    multiselect.setDataSource(lPJ);
                    multiselect.value([]);
                }

            }
        }
    });

    $("#l_T_Genm_Persona_Juridica_Id_String").kendoMultiSelect({
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function (e) {
            console.log($("#l_T_Genm_Persona_Juridica_Id_String").data("kendoMultiSelect").value().indexOf('0'));
            if ($("#l_T_Genm_Persona_Juridica_Id_String").data("kendoMultiSelect").value().indexOf('0') >= 0) {
                this.value([0]);
            }
        }
    });
    
    $("#l_T_Mae_Estado_Plan_Vigi_Anual_Id").kendoComboBox({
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

    $("#btnGenerarReporteGeneral").click(function () {
        fn_GenerarReporteGeneral();
    });

});

function fn_GenerarReporteGeneral() {
    if (validaReporteGeneral()) {
        var ct = $("#l_T_Genm_Coordinacion_Tecnica_Id").data("kendoComboBox").value();
        var planVigilancia = $("#l_T_Genm_Plan_Vigilancia_Id").data("kendoComboBox").value();
        var personaJuridica = $("#l_T_Genm_Persona_Juridica_Id_String").data("kendoMultiSelect").value();
        var estadoPlanAnual = $("#l_T_Mae_Estado_Plan_Vigi_Anual_Id").data("kendoComboBox").value();



        var strRuta = "/PlanVigilanciaRptAdmin/ExportToExcel?"
        strRuta += "Id_CT=" + ct;
        strRuta += "&Id_Plan_Vigilancia_DS=" + planVigilancia;
        strRuta += "&Id_Persona_Juridica=" + personaJuridica.join();
        strRuta += "&Id_Estado_Plan_Vigilancia_DS=" + estadoPlanAnual;
        console.log(strRuta);
        window.open(strRuta);
    }
}

function validaReporteGeneral() {

    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($("#l_T_Genm_Coordinacion_Tecnica_Id").data("kendoComboBox").value() == null || $("#l_T_Genm_Coordinacion_Tecnica_Id").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="l_T_Genm_Coordinacion_Tecnica_Id_listbox"]').parents("span").addClass("valError");
        objData.push({ "l_T_Genm_Coordinacion_Tecnica_Id": [{ ErrorMessage: "Debe seleccionar la coordinación técnica" }] })
    }

    if ($("#l_T_Genm_Plan_Vigilancia_Id").data("kendoComboBox").value() == null || $("#l_T_Genm_Plan_Vigilancia_Id").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="l_T_Genm_Plan_Vigilancia_Id_listbox"]').parents("span").addClass("valError");
        objData.push({ "l_T_Genm_Plan_Vigilancia_Id": [{ ErrorMessage: "Debe seleccionar el plan de vigilancia" }] })
    }

    if ($("#l_T_Genm_Persona_Juridica_Id_String").data("kendoMultiSelect").value() == null || $("#l_T_Genm_Persona_Juridica_Id_String").data("kendoMultiSelect").value() == "") {
        flg = false;
        $('[aria-owns="l_T_Genm_Persona_Juridica_Id_String_taglist l_T_Genm_Persona_Juridica_Id_String_listbox"]').parent("div").addClass("valError");
        objData.push({ "l_T_Genm_Persona_Juridica_Id_String": [{ ErrorMessage: "Debe seleccionar una empresa como mínimo" }] })
    }


    if ($("#l_T_Mae_Estado_Plan_Vigi_Anual_Id").data("kendoComboBox").value() == null || $("#l_T_Mae_Estado_Plan_Vigi_Anual_Id").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="l_T_Mae_Estado_Plan_Vigi_Anual_Id_listbox"]').parents("span").addClass("valError");
        objData.push({ "l_T_Mae_Estado_Plan_Vigi_Anual_Id": [{ ErrorMessage: "Debe seleccionar el  estado del plan de vigilancia" }] })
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