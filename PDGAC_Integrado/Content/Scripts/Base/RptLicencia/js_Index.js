$(document).ready(function () {

   
    var aaaa = $("#Anio").val();
    var mm = $("#Mes").val();

    $("#txtFechaIni").css("width", "100%").kendoDatePicker({
        min: new Date(aaaa, parseInt(mm) - 1, 1),
        change: function (e) {
            var dt = e.sender;
            var value = dt.value();
            if (value === null) {
                value = kendo.parseDate(dt.element.val(), dt.options.parseFormats);
            }

            if (value < dt.min()) {
                dt.value(dt.min());
            } else if (value > dt.max()) {
                dt.value(dt.max());
            }
        }
    });

    $("#l_T_Mae_Tipo_Licencia_rpt1").kendoMultiSelect({
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function (e) {
            if ($("#l_T_Mae_Tipo_Licencia_rpt1").data("kendoMultiSelect").value().indexOf(0) >= 0) {
                this.value([0]);


            }

        }
    });

    $("#btnDescargar").on("click", function () {
        
        if (validDatos()) {
            var Id_Tipo_Licencia = $.trim($("#l_T_Mae_Tipo_Licencia_rpt1").data("kendoMultiSelect").value());
            var str_fec_ini = $('#txtFechaIni').val();
            console.log(Id_Tipo_Licencia);

            var strRuta = "/RptLicencia/RptLicencia?"
            strRuta += "Id_Tipo_Licencia=" + Id_Tipo_Licencia;
            strRuta += "&str_fec_ini=" + str_fec_ini;

            window.open(strRuta);
        }
        
        
    });


});

function validDatos() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($("#l_T_Mae_Tipo_Licencia_rpt1").data("kendoMultiSelect").value() == null || $("#l_T_Mae_Tipo_Licencia_rpt1").data("kendoMultiSelect").value() == "") {
        flg = false;
        $('[aria-owns="l_T_Mae_Tipo_Licencia_rpt1_taglist l_T_Mae_Tipo_Licencia_rpt1_listbox"]').parent("div").addClass("valError");
        objData.push({ "l_T_Mae_Tipo_Licencia_rpt1": [{ ErrorMessage: "Debe seleccionar un tipo de licencia como mínimo" }] })
    }
    if ($("#txtFechaIni").data("kendoDatePicker").value() == null) {
        flg = false;
        $("#txtFechaIni").parents("span").addClass("valError");
        objData.push({ "txtFechaIni": [{ ErrorMessage: "Debe ingresar una fecha valida" }] })
    }

    if (flg) {
        $("#divError").hide();
    }
    else {
        $("#divError").html('<strong>No se puede grabar</strong><ul id="ulListaError"></ul>');
        errorAddJS("divError", "ulListaError", objData)
    }

    return flg;
}
