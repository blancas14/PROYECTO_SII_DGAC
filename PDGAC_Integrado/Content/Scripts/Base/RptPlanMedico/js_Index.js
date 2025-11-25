$(document).ready(function () {

    $("#XID_PLAN_MEDICO").css("width", "100%").kendoComboBox({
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


    $("#btnRptPlanAnual").click(function () {
        fn_MostrarRptPlanAnual();
    });

    $("#btnRptSeguimiento").click(function () {
        fn_MostrarRptInspeccion();
    });



});

function fn_MostrarRptPlanAnual() {
    
    if (validaReporte()) {
        $("#divErrorReporte").hide();

        var Index = $.trim($("#XID_PLAN_MEDICO").data("kendoComboBox").value());

        var strRuta = "/RptPlanMedico/rptExcelPlanMedico?"
        strRuta += "Index=" + Index;

        window.open(strRuta);
    }

}

function validaReporte() {

    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;


    if ($("#XID_PLAN_MEDICO").data("kendoComboBox").value() == null || $("#XID_PLAN_MEDICO").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="XID_PLAN_MEDICO_listbox"]').parents("span").addClass("valError");
        objData.push({ "XID_PLAN_MEDICO": [{ ErrorMessage: "Debe seleccionar el año" }] })
    }

    if (flg) {
        $("#divErrorReporte").hide();
    }
    else {
        $("#divErrorReporte").html('<strong>No se puede grabar</strong><ul id="ulListaErrorReporte"></ul>');
        errorAddJS("divErrorReporte", "ulListaErrorReporte", objData)
    }

    return flg;

}

function fn_MostrarRptInspeccion() {

    if (validaReporte()) {
        $("#divErrorReporte").hide();

        var Index = $.trim($("#XID_PLAN_MEDICO").data("kendoComboBox").value());

        var strRuta = "/RptPlanMedico/rptExcelInspeccion?"
        strRuta += "Index=" + Index;

        window.open(strRuta);
    }

}