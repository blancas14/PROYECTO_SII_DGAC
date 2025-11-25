$(document).ready(function () {

    $("#l_T_Genm_Coordinacion_Tecnica_Id_rpt1").css("width", "100%").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            } else {
                if ($.trim($("#l_T_Genm_Coordinacion_Tecnica_Id_rpt1").data("kendoComboBox").value()) != "" && $("#l_T_Genm_Coordinacion_Tecnica_Id_rpt1").data("kendoComboBox").value() != null) {

                    $.ajax({
                        datatype: 'json',
                        url: '/SeguimientoInspeccion/GetPlanVigilancia',
                        type: 'POST',
                        contentType: "application/json",
                        data: JSON.stringify({
                            Id_Coordinacion_Tecnica: $.trim($("#l_T_Genm_Coordinacion_Tecnica_Id_rpt1").data("kendoComboBox").value())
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

    $("#l_T_Genm_Plan_Vigilancia_Id_rpt1").css("width", "100%").kendoComboBox({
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

    $("#l_l_T_Mae_Estado_Discrepancia_Id_rpt1").kendoMultiSelect({
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function (e) {
            if ($("#l_l_T_Mae_Estado_Discrepancia_Id_rpt1").data("kendoMultiSelect").value().indexOf(0) >= 0) {
                this.value([0]);

            }

        }
    });

    var cordinacion = $("#l_T_Genm_Coordinacion_Tecnica_Id_rpt1").data("kendoComboBox");
    cordinacion.trigger("change");

    $("#btnGenerar").click(function () {

        obtenerInspeccion();

    });

    $("#btnExportar").click(function () {
        fn_MostrarReporteGeneral1Excel();
    });

});


function obtenerInspeccion() {
    if (validaReporte1()) {
        var o_Datos = {
            XID_PLAN_VIGILANCIA_DS: $.trim($("#l_T_Genm_Plan_Vigilancia_Id_rpt1").data("kendoComboBox").value()),
            XID_ESTADO_PLANVIGILANCIA_DS: $.trim($("#l_l_T_Mae_Estado_Discrepancia_Id_rpt1").data("kendoMultiSelect").value().join())
        }

        $.ajax({
            type: 'GET',
            url: '/RptDiscrepancia/VerDiscrepancia',
            data: o_Datos,
            datatype: "html",
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                $('#divInspeccion').html(data);
                desbloqObject();


                initCalendario();
            },
            error: function (request, status, error) {
                alert('error');
                desbloqObject();
            }
        });

    }
    
}

function validaReporte1() {

    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;



    if ($("#l_T_Genm_Coordinacion_Tecnica_Id_rpt1").data("kendoComboBox").value() == null || $("#l_T_Genm_Coordinacion_Tecnica_Id_rpt1").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="l_T_Genm_Coordinacion_Tecnica_Id_rpt1_listbox"]').parents("span").addClass("valError");
        objData.push({ "l_T_Genm_Coordinacion_Tecnica_Id_rpt1": [{ ErrorMessage: "Debe seleccionar la coordinación técnica" }] })
    }
    if ($("#l_T_Genm_Plan_Vigilancia_Id_rpt1").data("kendoComboBox").value() == null || $("#l_T_Genm_Plan_Vigilancia_Id_rpt1").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="l_T_Genm_Plan_Vigilancia_Id_rpt1_listbox"]').parents("span").addClass("valError");
        objData.push({ "l_T_Genm_Plan_Vigilancia_Id_rpt1": [{ ErrorMessage: "Debe seleccionar el plan de vigilancia" }] })

    }
    if ($("#l_l_T_Mae_Estado_Discrepancia_Id_rpt1").data("kendoMultiSelect").value() == null || $("#l_l_T_Mae_Estado_Discrepancia_Id_rpt1").data("kendoMultiSelect").value() == "") {
        flg = false;
        $('[aria-owns="l_l_T_Mae_Estado_Discrepancia_Id_rpt1_taglist l_l_T_Mae_Estado_Discrepancia_Id_rpt1_listbox"]').parent("div").addClass("valError");
        objData.push({ "l_l_T_Mae_Estado_Discrepancia_Id_rpt1": [{ ErrorMessage: "Debe seleccionar un estado como mínimo" }] })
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

function fn_MostrarReporteGeneral1Excel() {

    if (validaReporte1()) {

        Id_Plan_Vigilancia_DS = $.trim($("#l_T_Genm_Plan_Vigilancia_Id_rpt1").data("kendoComboBox").value());
        Id_Estado = $.trim($("#l_l_T_Mae_Estado_Discrepancia_Id_rpt1").data("kendoMultiSelect").value().join());

        var strRuta = "/RptDiscrepancia/DescargarNotificacionNav?"
        strRuta += "Id_Plan_Vigilancia_DS=" + Id_Plan_Vigilancia_DS;
        strRuta += "&Id_Estado=" + Id_Estado;
        console.log(strRuta);
        window.open(strRuta);

    }
}