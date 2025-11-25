$(function () {

    $("#l_T_Genm_Coordinacion_Tecnica_rpt1").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            $("#divReportes").html('');
            var cmb = this;
            // selectedIndex of -1 indicates custom value
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            } else {
                if ($.trim($("#l_T_Genm_Coordinacion_Tecnica_rpt1").data("kendoComboBox").value()) != "" && $("#l_T_Genm_Coordinacion_Tecnica_rpt1").data("kendoComboBox").value() != null) {

                    $.ajax({
                        datatype: 'json',
                        url: '/AprobarMasivaPV/GetPlanVigilancia',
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

                                var lObjetoPV = [];
                                var multiselectPV = $("#l_T_Genm_Plan_Vigilancia_Id_rpt1").data("kendoComboBox");
                                multiselectPV.setDataSource(lObjetoPV);
                                multiselectPV.value([]);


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
            $("#divReportes").html('');
            var cmb = this;
            // selectedIndex of -1 indicates custom value
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
        }
    });


    $("#l_T_Genm_Mes_Id_rpt1").kendoMultiSelect({
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function (e) {
            $("#divReportes").html('');

            if ($("#l_T_Genm_Mes_Id_rpt1").data("kendoMultiSelect").value().indexOf("0") >= 0) {
                this.value([0]);

            }


        }
    });


    $("#btnExportar").click(function () {

        if (validarReporte1()) {

            var Id_CT = $.trim($("#l_T_Genm_Coordinacion_Tecnica_rpt1").data("kendoComboBox").value());
            var Id_Plan_Vigilancia_DS = $.trim($("#l_T_Genm_Plan_Vigilancia_Id_rpt1").data("kendoComboBox").value());
            var Id_Mes = $.trim($("#l_T_Genm_Mes_Id_rpt1").data("kendoMultiSelect").value().join());

            var strRuta = "/Grafico/ExportarPV?"
            strRuta += "Id_CT=" + Id_CT;
            strRuta += "&Id_Pla_Vigilancia_DS=" + Id_Plan_Vigilancia_DS;
            strRuta += "&Id_Mes=" + Id_Mes;
        
            window.open(strRuta);
        }
    });
    
    $("#btnGenerar").click(function () {

        if (validarReporte1()) {

            var Id_CT = $.trim($("#l_T_Genm_Coordinacion_Tecnica_rpt1").data("kendoComboBox").value());
            var Id_Plan_Vigilancia_DS = $.trim($("#l_T_Genm_Plan_Vigilancia_Id_rpt1").data("kendoComboBox").value());
            var Id_Mes = $.trim($("#l_T_Genm_Mes_Id_rpt1").data("kendoMultiSelect").value().join());


            $.ajax({
                type: 'GET',
                url: '/Grafico/Reporte?Id_CT=' + Id_CT + '&In_Id_Plan_Vigilancia=' + Id_Plan_Vigilancia_DS + '&In_Id_Mes=' + Id_Mes,
                datatype: "html",
                beforeSend: function () {
                    bloquoteObject();
                },
                success: function (data) {
                    $('#divReportes').html(data);
                    desbloqObject();
                },
                error: function (request, status, error) {
                    alert('error');
                    desbloqObject();
                }
            });

        }
        
    });
    
    

});




function validarReporte1() {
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
    if ($("#l_T_Genm_Mes_Id_rpt1").data("kendoMultiSelect").value() == null || $("#l_T_Genm_Mes_Id_rpt1").data("kendoMultiSelect").value() == "") {
        flg = false;
        $('[aria-owns="l_T_Genm_Mes_Id_rpt1_taglist l_T_Genm_Mes_Id_rpt1_listbox"]').parent("div").addClass("valError");
        objData.push({ "l_T_Genm_Mes_Id_rpt1": [{ ErrorMessage: "Debe seleccionar al menos un mes" }] })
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